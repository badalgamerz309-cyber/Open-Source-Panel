using Guna.UI2.WinForms;

namespace FirstPCPanel
{
    /// <summary>
    /// A panel that paints the animated background. Only repaints while visible.
    /// </summary>
    internal class VfxPanel : Guna2Panel
    {
        private readonly System.Windows.Forms.Timer timer;

        public VfxPanel()
        {
            DoubleBuffered = true;

            timer = new System.Windows.Forms.Timer { Interval = 20 };
            timer.Tick += (s, e) =>
            {
                if (Visible && IsHandleCreated)
                {
                    Invalidate();
                }
            };

            HandleCreated += (s, e) => timer.Start();
            HandleDestroyed += (s, e) => timer.Stop();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            BackgroundVfx.Paint(e.Graphics, ClientSize, BackgroundVfx.Time);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                timer.Stop();
                timer.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
