namespace FirstPCPanel
{
    partial class LoginForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            borderlessForm = new Guna.UI2.WinForms.Guna2BorderlessForm(components);
            LogoPic = new PictureBox();
            TitleLbl = new Label();
            SubtitleLbl = new Label();
            LoginCard = new Guna.UI2.WinForms.Guna2Panel();
            UserLbl = new Label();
            txtUsername = new Guna.UI2.WinForms.Guna2TextBox();
            PasswordLbl = new Label();
            txtPassword = new Guna.UI2.WinForms.Guna2TextBox();
            StatusDot = new Label();
            StatusLbl = new Label();
            SignBtn = new Guna.UI2.WinForms.Guna2Button();
            HintLbl = new Label();
            CloseBtn = new Guna.UI2.WinForms.Guna2Button();
            ((System.ComponentModel.ISupportInitialize)LogoPic).BeginInit();
            LoginCard.SuspendLayout();
            SuspendLayout();
            // 
            // borderlessForm
            // 
            borderlessForm.AnimateWindow = true;
            borderlessForm.BorderRadius = 20;
            borderlessForm.ContainerControl = this;
            borderlessForm.DockIndicatorTransparencyValue = 0.6D;
            borderlessForm.ResizeForm = false;
            borderlessForm.ShadowColor = Theme.Accent;
            borderlessForm.TransparentWhileDrag = true;
            // 
            // LogoPic
            // 
            LogoPic.BackColor = Color.Transparent;
            LogoPic.Image = Properties.Resources.wmremove_transformed_removebg_preview;
            LogoPic.Location = new Point(120, 44);
            LogoPic.Name = "LogoPic";
            LogoPic.Size = new Size(180, 150);
            LogoPic.SizeMode = PictureBoxSizeMode.Zoom;
            LogoPic.TabIndex = 0;
            LogoPic.TabStop = false;
            // 
            // TitleLbl
            // 
            TitleLbl.AutoSize = false;
            TitleLbl.BackColor = Color.Transparent;
            TitleLbl.Font = Theme.Brand;
            TitleLbl.ForeColor = Theme.Accent;
            TitleLbl.Location = new Point(0, 204);
            TitleLbl.Name = "TitleLbl";
            TitleLbl.Size = new Size(420, 34);
            TitleLbl.TabIndex = 1;
            TitleLbl.Text = "NFC EDGE PANEL";
            TitleLbl.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // SubtitleLbl
            // 
            SubtitleLbl.AutoSize = false;
            SubtitleLbl.BackColor = Color.Transparent;
            SubtitleLbl.Font = Theme.Small;
            SubtitleLbl.ForeColor = Theme.TextSecondary;
            SubtitleLbl.Location = new Point(0, 240);
            SubtitleLbl.Name = "SubtitleLbl";
            SubtitleLbl.Size = new Size(420, 18);
            SubtitleLbl.TabIndex = 2;
            SubtitleLbl.Text = "Sign in to continue";
            SubtitleLbl.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // LoginCard
            // 
            Theme.StyleCard(LoginCard);
            LoginCard.Controls.Add(UserLbl);
            LoginCard.Controls.Add(txtUsername);
            LoginCard.Controls.Add(PasswordLbl);
            LoginCard.Controls.Add(txtPassword);
            LoginCard.Controls.Add(StatusDot);
            LoginCard.Controls.Add(StatusLbl);
            LoginCard.Controls.Add(SignBtn);
            LoginCard.Location = new Point(40, 280);
            LoginCard.Name = "LoginCard";
            LoginCard.Size = new Size(340, 246);
            LoginCard.TabIndex = 3;
            // 
            // UserLbl
            // 
            UserLbl.AutoSize = true;
            UserLbl.Font = Theme.Caption;
            UserLbl.ForeColor = Theme.TextSecondary;
            UserLbl.Location = new Point(24, 18);
            UserLbl.Name = "UserLbl";
            UserLbl.TabIndex = 0;
            UserLbl.Text = "USERNAME";
            // 
            // txtUsername
            // 
            Theme.StyleTextBox(txtUsername);
            txtUsername.Location = new Point(24, 38);
            txtUsername.Margin = new Padding(3, 4, 3, 4);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "Enter username";
            txtUsername.Size = new Size(292, 40);
            txtUsername.TabIndex = 1;
            txtUsername.TextChanged += CredentialTextChanged;
            txtUsername.KeyDown += LoginInput_KeyDown;
            // 
            // PasswordLbl
            // 
            PasswordLbl.AutoSize = true;
            PasswordLbl.Font = Theme.Caption;
            PasswordLbl.ForeColor = Theme.TextSecondary;
            PasswordLbl.Location = new Point(24, 88);
            PasswordLbl.Name = "PasswordLbl";
            PasswordLbl.TabIndex = 2;
            PasswordLbl.Text = "PASSWORD";
            // 
            // txtPassword
            // 
            Theme.StyleTextBox(txtPassword);
            txtPassword.Location = new Point(24, 108);
            txtPassword.Margin = new Padding(3, 4, 3, 4);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '●';
            txtPassword.PlaceholderText = "Enter password";
            txtPassword.Size = new Size(292, 40);
            txtPassword.TabIndex = 3;
            txtPassword.TextChanged += CredentialTextChanged;
            txtPassword.KeyDown += LoginInput_KeyDown;
            // 
            // StatusDot
            // 
            StatusDot.AutoSize = true;
            StatusDot.Font = Theme.Glyph;
            StatusDot.ForeColor = Theme.TextSecondary;
            StatusDot.Location = new Point(24, 158);
            StatusDot.Name = "StatusDot";
            StatusDot.TabIndex = 4;
            StatusDot.Text = "●";
            // 
            // StatusLbl
            // 
            StatusLbl.AutoSize = true;
            StatusLbl.Font = Theme.Small;
            StatusLbl.ForeColor = Theme.TextSecondary;
            StatusLbl.Location = new Point(42, 163);
            StatusLbl.Name = "StatusLbl";
            StatusLbl.TabIndex = 5;
            StatusLbl.Text = "Enter credentials";
            // 
            // SignBtn
            // 
            Theme.StylePrimaryButton(SignBtn);
            SignBtn.Location = new Point(24, 184);
            SignBtn.Name = "SignBtn";
            SignBtn.Size = new Size(292, 40);
            SignBtn.TabIndex = 6;
            SignBtn.Text = "Sign In";
            SignBtn.Click += SignBtn_Click;
            // 
            // HintLbl
            // 
            HintLbl.AutoSize = false;
            HintLbl.BackColor = Color.Transparent;
            HintLbl.Font = Theme.Small;
            HintLbl.ForeColor = Color.FromArgb(96, 96, 104);
            HintLbl.Location = new Point(0, 542);
            HintLbl.Name = "HintLbl";
            HintLbl.Size = new Size(420, 18);
            HintLbl.TabIndex = 4;
            HintLbl.Text = "Press Enter to sign in";
            HintLbl.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // CloseBtn
            // 
            Theme.StyleCloseButton(CloseBtn);
            CloseBtn.Location = new Point(368, 12);
            CloseBtn.Name = "CloseBtn";
            CloseBtn.Size = new Size(40, 28);
            CloseBtn.TabIndex = 5;
            CloseBtn.Text = "X";
            CloseBtn.Click += CloseBtn_Click;
            // 
            // LoginForm
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Theme.Background;
            ClientSize = new Size(420, 580);
            Controls.Add(CloseBtn);
            Controls.Add(HintLbl);
            Controls.Add(LoginCard);
            Controls.Add(SubtitleLbl);
            Controls.Add(TitleLbl);
            Controls.Add(LogoPic);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "LoginForm";
            Text = "NFC Edge Panel";
            Load += LoginForm_Load;
            ((System.ComponentModel.ISupportInitialize)LogoPic).EndInit();
            LoginCard.ResumeLayout(false);
            LoginCard.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2BorderlessForm borderlessForm;
        private PictureBox LogoPic;
        private Label TitleLbl;
        private Label SubtitleLbl;
        private Guna.UI2.WinForms.Guna2Panel LoginCard;
        private Label UserLbl;
        private Guna.UI2.WinForms.Guna2TextBox txtUsername;
        private Label PasswordLbl;
        private Guna.UI2.WinForms.Guna2TextBox txtPassword;
        private Label StatusDot;
        private Label StatusLbl;
        private Guna.UI2.WinForms.Guna2Button SignBtn;
        private Label HintLbl;
        private Guna.UI2.WinForms.Guna2Button CloseBtn;
    }
}
