using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace FirstPCPanel
{
    /// <summary>
    /// Animated red/black background: drifting aurora bands, layered glow,
    /// moving grid, constellation particles, scanline and a vignette.
    /// Every surface shares one clock so the motion stays in phase across panels.
    /// </summary>
    internal static class BackgroundVfx
    {
        private const int GridStep = 56;

        // The slow layers are re-rendered only every few frames; the live
        // layers (particles, scanline) are drawn every frame.
        private const int AtmosphereRefreshFrames = 10;

        private static readonly Stopwatch Clock = Stopwatch.StartNew();

        private static readonly SolidBrush[] ParticleBrushes =
            Enumerable.Range(0, 9)
                .Select(i => new SolidBrush(Color.FromArgb(30 + i * 10, 255, 96, 90)))
                .ToArray();

        private static readonly SolidBrush HaloBrush = new SolidBrush(Color.FromArgb(10, 255, 96, 90));
        private static readonly Pen ConstellationPen = new Pen(Color.FromArgb(7, 255, 96, 90));

        private static readonly Particle[] Particles = CreateParticles(36);

        private static Bitmap? atmosphere;
        private static Size atmosphereSize;
        private static int atmosphereFrame;

        private static Bitmap? vignette;
        private static Size vignetteSize;

        public static double Time => Clock.Elapsed.TotalSeconds;

        private readonly record struct Particle(double X, double Y, double Rise, double Sway, double Phase, int Size);

        private static Particle[] CreateParticles(int count)
        {
            var random = new Random(20240213);
            var particles = new Particle[count];

            for (int i = 0; i < count; i++)
            {
                particles[i] = new Particle(
                    random.NextDouble(),
                    random.NextDouble(),
                    8 + random.NextDouble() * 22,
                    0.4 + random.NextDouble() * 1.2,
                    random.NextDouble() * Math.PI * 2,
                    1 + random.Next(3));
            }

            return particles;
        }

        public static void Paint(Graphics g, Size size, double t)
        {
            if (size.Width <= 0 || size.Height <= 0)
            {
                return;
            }

            if (atmosphere == null || atmosphereSize != size)
            {
                atmosphere?.Dispose();
                atmosphere = new Bitmap(size.Width, size.Height, PixelFormat.Format32bppPArgb);
                atmosphereSize = size;
                atmosphereFrame = 0;
            }

            if (atmosphereFrame++ % AtmosphereRefreshFrames == 0)
            {
                RenderAtmosphere(size, t);
            }

            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.DrawImage(atmosphere, 0, 0);

            PaintParticles(g, size, t);
            PaintScanline(g, size, t);
        }

        // The slow, expensive layers, composited into one opaque frame.
        private static void RenderAtmosphere(Size size, double t)
        {
            using var g = Graphics.FromImage(atmosphere);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (var baseBrush = new SolidBrush(Theme.Background))
            {
                g.FillRectangle(baseBrush, 0, 0, size.Width, size.Height);
            }

            PaintAurora(g, size, t);
            PaintGlowBlob(g, size, t, 0.0, 0.30, 0.55f, 30);
            PaintGlowBlob(g, size, t, 2.4, 0.22, 0.42f, 22);
            PaintGlowBlob(g, size, t, 4.8, 0.36, 0.30f, 16);
            PaintGrid(g, size, t);
            PaintVignette(g, size);
        }

        // Slow diagonal light bands.
        private static void PaintAurora(Graphics g, Size size, double t)
        {
            for (int i = 0; i < 3; i++)
            {
                float travel = (float)((t * (7 + i * 3) + i * 320) % (size.Width + size.Height + 800)) - 400;
                var rect = new RectangleF(travel - 180, -size.Height * 0.5f, 360, size.Height * 2f);

                using var brush = new LinearGradientBrush(rect, Color.Transparent, Color.Transparent, LinearGradientMode.Horizontal);
                brush.InterpolationColors = new ColorBlend
                {
                    Colors = new[]
                    {
                        Color.FromArgb(0, Theme.Accent),
                        Color.FromArgb(7, Theme.Accent),
                        Color.FromArgb(0, Theme.Accent)
                    },
                    Positions = new[] { 0f, 0.5f, 1f }
                };

                GraphicsState state = g.Save();
                g.TranslateTransform(size.Width / 2f, size.Height / 2f);
                g.RotateTransform(-28f + i * 14f);
                g.TranslateTransform(-size.Width / 2f, -size.Height / 2f);
                g.FillRectangle(brush, rect);
                g.Restore(state);
            }
        }

        private static void PaintGlowBlob(Graphics g, Size size, double t, double phase, double orbit, float scale, int alpha)
        {
            float cx = (float)(size.Width * (0.5 + orbit * Math.Cos(t * 0.16 + phase)));
            float cy = (float)(size.Height * (0.5 + orbit * 0.8 * Math.Sin(t * 0.12 + phase * 1.7)));
            float radius = Math.Max(size.Width, size.Height) * scale;

            using var path = new GraphicsPath();
            path.AddEllipse(cx - radius, cy - radius, radius * 2, radius * 2);

            using var brush = new PathGradientBrush(path)
            {
                CenterColor = Color.FromArgb(alpha, Theme.Accent),
                SurroundColors = new[] { Color.FromArgb(0, Theme.Accent) }
            };

            g.FillEllipse(brush, cx - radius, cy - radius, radius * 2, radius * 2);
        }

        private static void PaintGrid(Graphics g, Size size, double t)
        {
            using var pen = new Pen(Color.FromArgb(11, Theme.Accent));

            float xOffset = (float)(t * 5 % GridStep);
            for (float x = -GridStep + xOffset; x < size.Width + GridStep; x += GridStep)
            {
                g.DrawLine(pen, x, 0, x, size.Height);
            }

            float yOffset = (float)(t * 3 % GridStep);
            for (float y = -GridStep + yOffset; y < size.Height + GridStep; y += GridStep)
            {
                g.DrawLine(pen, 0, y, size.Width, y);
            }
        }

        private static void PaintParticles(Graphics g, Size size, double t)
        {
            var positions = new PointF[Particles.Length];

            for (int i = 0; i < Particles.Length; i++)
            {
                Particle particle = Particles[i];

                double y = (particle.Y * size.Height - t * particle.Rise) % size.Height;
                if (y < 0)
                {
                    y += size.Height;
                }

                double x = particle.X * size.Width + Math.Sin(t * particle.Sway + particle.Phase) * 16;
                positions[i] = new PointF((float)x, (float)y);

                int alpha = (int)(45 + 40 * Math.Sin(t * 1.3 + particle.Phase));
                int brushIndex = Math.Clamp(alpha / 10, 0, ParticleBrushes.Length - 1);

                g.FillEllipse(HaloBrush, (float)x - 2, (float)y - 2, particle.Size + 4, particle.Size + 4);
                g.FillEllipse(ParticleBrushes[brushIndex], (float)x, (float)y, particle.Size, particle.Size);
            }

            // Faint links between nearby particles.
            for (int i = 0; i < positions.Length; i++)
            {
                for (int j = i + 1; j < positions.Length; j++)
                {
                    float dx = positions[i].X - positions[j].X;
                    float dy = positions[i].Y - positions[j].Y;
                    if (dx * dx + dy * dy < 100 * 100)
                    {
                        g.DrawLine(ConstellationPen, positions[i], positions[j]);
                    }
                }
            }
        }

        private static void PaintScanline(Graphics g, Size size, double t)
        {
            float y = (float)((t * 42) % (size.Height + 160) - 80);
            var rect = new RectangleF(0, y - 30, size.Width, 60);

            using var brush = new LinearGradientBrush(rect, Color.Transparent, Color.Transparent, LinearGradientMode.Vertical);
            brush.InterpolationColors = new ColorBlend
            {
                Colors = new[]
                {
                    Color.FromArgb(0, Theme.Accent),
                    Color.FromArgb(10, Theme.Accent),
                    Color.FromArgb(0, Theme.Accent)
                },
                Positions = new[] { 0f, 0.5f, 1f }
            };

            g.FillRectangle(brush, rect);

            using var corePen = new Pen(Color.FromArgb(18, Theme.Accent));
            g.DrawLine(corePen, 0, y, size.Width, y);
        }

        private static void PaintVignette(Graphics g, Size size)
        {
            if (vignette == null || vignetteSize != size)
            {
                vignette?.Dispose();
                vignette = new Bitmap(size.Width, size.Height, PixelFormat.Format32bppPArgb);

                using var vg = Graphics.FromImage(vignette);
                vg.SmoothingMode = SmoothingMode.AntiAlias;

                using var path = new GraphicsPath();
                path.AddEllipse(-size.Width * 0.12f, -size.Height * 0.18f, size.Width * 1.24f, size.Height * 1.36f);

                using var brush = new PathGradientBrush(path)
                {
                    CenterColor = Color.FromArgb(0, 0, 0, 0),
                    SurroundColors = new[] { Color.FromArgb(150, 0, 0, 0) }
                };

                vg.FillRectangle(brush, 0, 0, size.Width, size.Height);
                vignetteSize = size;
            }

            g.DrawImage(vignette, 0, 0);
        }
    }
}
