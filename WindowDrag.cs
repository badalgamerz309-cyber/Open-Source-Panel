using System.Runtime.InteropServices;

namespace FirstPCPanel
{
    /// <summary>
    /// Lets a borderless window be dragged by its background and labels.
    /// </summary>
    internal static class WindowDrag
    {
        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HTCAPTION = 0x2;

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        public static void Enable(Form form, params Control[] handles)
        {
            foreach (Control handle in handles)
            {
                handle.MouseDown += (s, e) =>
                {
                    if (e.Button != MouseButtons.Left)
                    {
                        return;
                    }

                    ReleaseCapture();
                    SendMessage(form.Handle, WM_NCLBUTTONDOWN, (IntPtr)HTCAPTION, IntPtr.Zero);
                };
            }
        }
    }
}
