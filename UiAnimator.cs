using System.Diagnostics;

namespace FirstPCPanel
{
    /// <summary>
    /// Small timer-driven animations (no external dependencies).
    /// </summary>
    internal static class UiAnimator
    {
        private const int FrameIntervalMs = 15;

        // One animation per control at a time (UI thread only).
        private static readonly Dictionary<Control, System.Windows.Forms.Timer> RunningTimers = new();

        public static double EaseOutCubic(double t) => 1 - Math.Pow(1 - t, 3);

        private static void StopRunning(Control control)
        {
            if (RunningTimers.TryGetValue(control, out System.Windows.Forms.Timer? running))
            {
                running.Stop();
                running.Dispose();
                RunningTimers.Remove(control);
            }
        }

        private static void Track(Control control, System.Windows.Forms.Timer timer)
        {
            StopRunning(control);
            RunningTimers[control] = timer;
        }

        private static void Release(Control control, System.Windows.Forms.Timer timer)
        {
            timer.Stop();
            timer.Dispose();

            if (RunningTimers.TryGetValue(control, out System.Windows.Forms.Timer? current) && current == timer)
            {
                RunningTimers.Remove(control);
            }
        }

        /// <summary>Slides a form in from the right edge of its screen while fading it in.</summary>
        public static void SlideInFromRight(Form form, int durationMs = 380)
        {
            if (form.IsDisposed || form.WindowState != FormWindowState.Normal)
            {
                return;
            }

            Rectangle area = Screen.FromControl(form).WorkingArea;
            int targetX = area.Left + (area.Width - form.Width) / 2;
            int targetY = area.Top + (area.Height - form.Height) / 2;
            int startX = area.Right + 24;

            form.StartPosition = FormStartPosition.Manual;
            form.Location = new Point(startX, targetY);
            form.Opacity = 0.0;

            var timer = new System.Windows.Forms.Timer { Interval = FrameIntervalMs };
            var watch = Stopwatch.StartNew();
            Track(form, timer);

            timer.Tick += (s, e) =>
            {
                if (form.IsDisposed || form.Disposing)
                {
                    Release(form, timer);
                    return;
                }

                double t = Math.Min(1.0, watch.Elapsed.TotalMilliseconds / durationMs);
                double k = EaseOutCubic(t);
                form.Location = new Point((int)(startX + (targetX - startX) * k), targetY);
                form.Opacity = k;

                if (t >= 1.0)
                {
                    form.Opacity = 1.0;
                    form.Location = new Point(targetX, targetY);
                    Release(form, timer);
                }
            };

            timer.Start();
        }

        /// <summary>Slides a page panel horizontally into place.</summary>
        public static void SlidePage(Control page, bool fromRight, int durationMs = 240)
        {
            int width = page.Width;
            int start = fromRight ? width : -width;

            page.Left = start;

            var timer = new System.Windows.Forms.Timer { Interval = FrameIntervalMs };
            var watch = Stopwatch.StartNew();
            Track(page, timer);

            timer.Tick += (s, e) =>
            {
                if (page.IsDisposed || page.Disposing)
                {
                    Release(page, timer);
                    return;
                }

                double t = Math.Min(1.0, watch.Elapsed.TotalMilliseconds / durationMs);
                double k = EaseOutCubic(t);
                page.Left = (int)(start * (1 - k));

                if (t >= 1.0)
                {
                    page.Left = 0;
                    Release(page, timer);
                }
            };

            timer.Start();
        }

        /// <summary>Moves a control to a target location with easing.</summary>
        public static void SlideTo(Control control, Point target, int durationMs = 180)
        {
            Point start = control.Location;

            var timer = new System.Windows.Forms.Timer { Interval = FrameIntervalMs };
            var watch = Stopwatch.StartNew();
            Track(control, timer);

            timer.Tick += (s, e) =>
            {
                if (control.IsDisposed || control.Disposing)
                {
                    Release(control, timer);
                    return;
                }

                double t = Math.Min(1.0, watch.Elapsed.TotalMilliseconds / durationMs);
                double k = EaseOutCubic(t);
                control.Location = new Point(
                    (int)(start.X + (target.X - start.X) * k),
                    (int)(start.Y + (target.Y - start.Y) * k));

                if (t >= 1.0)
                {
                    control.Location = target;
                    Release(control, timer);
                }
            };

            timer.Start();
        }
    }
}
