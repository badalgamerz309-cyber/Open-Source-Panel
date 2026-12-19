using Guna.UI2.WinForms;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace FirstPCPanel
{
    public partial class LoginForm : Form
    {
        // Local panel credentials (kept hardcoded on purpose).
        private const string ValidUsername = "ASDFG";
        private const string ValidPassword = "QWERTY";

        private readonly System.Windows.Forms.Timer vfxTimer;

        public LoginForm()
        {
            InitializeComponent();
            DoubleBuffered = true;
            WindowDrag.Enable(this, this, TitleLbl, SubtitleLbl, HintLbl, LogoPic);

            vfxTimer = new System.Windows.Forms.Timer { Interval = 33 };
            vfxTimer.Tick += (s, e) =>
            {
                if (Visible)
                {
                    Invalidate();
                }
            };
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            BackgroundVfx.Paint(e.Graphics, ClientSize, BackgroundVfx.Time);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            vfxTimer.Stop();
            vfxTimer.Dispose();
            base.OnFormClosed(e);
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            txtUsername.Focus();
            UpdateStatus();
            vfxTimer.Start();
            UiAnimator.SlideInFromRight(this);
        }

        private bool CredentialsValid =>
            txtUsername.Text == ValidUsername && txtPassword.Text == ValidPassword;

        private void UpdateStatus()
        {
            if (txtUsername.Text.Length == 0 && txtPassword.Text.Length == 0)
            {
                SetStatus(Theme.TextSecondary, "Enter credentials");
            }
            else if (CredentialsValid)
            {
                SetStatus(Theme.Success, "Credentials valid");
            }
            else
            {
                SetStatus(Theme.Error, "Invalid credentials");
            }
        }

        private void SetStatus(Color color, string text)
        {
            StatusDot.ForeColor = color;
            StatusLbl.ForeColor = color;
            StatusLbl.Text = text;
        }

        private void CredentialTextChanged(object sender, EventArgs e)
        {
            UpdateStatus();
        }

        private void LoginInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
            {
                return;
            }

            e.SuppressKeyPress = true;
            SignIn();
        }

        private void SignBtn_Click(object sender, EventArgs e)
        {
            SignIn();
        }

        private void SignIn()
        {
            if (!CredentialsValid)
            {
                txtPassword.Clear();
                txtPassword.Focus();
                UpdateStatus();
                return;
            }

            MainForm main = new MainForm();
            main.Show();
            Hide();
        }

        private void CloseBtn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
