namespace FirstPCPanel
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            borderlessForm = new Guna.UI2.WinForms.Guna2BorderlessForm(components);
            SidebarPanel = new Guna.UI2.WinForms.Guna2Panel();
            LogoPic = new Guna.UI2.WinForms.Guna2PictureBox();
            BrandLbl = new Label();
            SubBrandLbl = new Label();
            SidebarDivider = new Guna.UI2.WinForms.Guna2Panel();
            NavDashboard = new Guna.UI2.WinForms.Guna2Button();
            NavMain = new Guna.UI2.WinForms.Guna2Button();
            NavEsp = new Guna.UI2.WinForms.Guna2Button();
            NavTeleport = new Guna.UI2.WinForms.Guna2Button();
            NavPlayerId = new Guna.UI2.WinForms.Guna2Button();
            NavSettings = new Guna.UI2.WinForms.Guna2Button();
            NavIndicator = new Guna.UI2.WinForms.Guna2Panel();
            SidebarFooterLbl = new Label();
            HeaderPanel = new Guna.UI2.WinForms.Guna2Panel();
            PageTitleLbl = new Label();
            CloseBtn = new Guna.UI2.WinForms.Guna2Button();
            HeaderAccent = new Guna.UI2.WinForms.Guna2Panel();
            ContentHost = new Guna.UI2.WinForms.Guna2Panel();
            SidebarEdge = new Guna.UI2.WinForms.Guna2Panel();
            ((System.ComponentModel.ISupportInitialize)LogoPic).BeginInit();
            SidebarPanel.SuspendLayout();
            HeaderPanel.SuspendLayout();
            SuspendLayout();
            // 
            // borderlessForm
            // 
            borderlessForm.AnimateWindow = true;
            borderlessForm.BorderRadius = 20;
            borderlessForm.ContainerControl = this;
            borderlessForm.DockIndicatorTransparencyValue = 0.6D;
            borderlessForm.ResizeForm = true;
            borderlessForm.ShadowColor = Theme.Accent;
            borderlessForm.TransparentWhileDrag = true;
            // 
            // SidebarPanel
            // 
            SidebarPanel.BackColor = Theme.Sidebar;
            SidebarPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            SidebarPanel.Controls.Add(LogoPic);
            SidebarPanel.Controls.Add(BrandLbl);
            SidebarPanel.Controls.Add(SubBrandLbl);
            SidebarPanel.Controls.Add(SidebarDivider);
            SidebarPanel.Controls.Add(NavIndicator);
            SidebarPanel.Controls.Add(NavDashboard);
            SidebarPanel.Controls.Add(NavMain);
            SidebarPanel.Controls.Add(NavEsp);
            SidebarPanel.Controls.Add(NavTeleport);
            SidebarPanel.Controls.Add(NavPlayerId);
            SidebarPanel.Controls.Add(NavSettings);
            SidebarPanel.Controls.Add(SidebarFooterLbl);
            SidebarPanel.Location = new Point(0, 0);
            SidebarPanel.Name = "SidebarPanel";
            SidebarPanel.Size = new Size(224, 620);
            SidebarPanel.TabIndex = 0;
            // 
            // LogoPic
            // 
            LogoPic.FillColor = Color.Transparent;
            LogoPic.Image = Properties.Resources.wmremove_transformed_removebg_preview;
            LogoPic.ImageRotate = 0F;
            LogoPic.Location = new Point(20, 22);
            LogoPic.Name = "LogoPic";
            LogoPic.Size = new Size(44, 44);
            LogoPic.SizeMode = PictureBoxSizeMode.Zoom;
            LogoPic.TabIndex = 0;
            LogoPic.TabStop = false;
            // 
            // BrandLbl
            // 
            BrandLbl.AutoSize = false;
            BrandLbl.Font = Theme.BrandSmall;
            BrandLbl.ForeColor = Theme.Accent;
            BrandLbl.Location = new Point(74, 22);
            BrandLbl.Name = "BrandLbl";
            BrandLbl.Size = new Size(140, 24);
            BrandLbl.TabIndex = 1;
            BrandLbl.Text = "NFC EDGE";
            BrandLbl.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // SubBrandLbl
            // 
            SubBrandLbl.AutoSize = false;
            SubBrandLbl.Font = Theme.Caption;
            SubBrandLbl.ForeColor = Theme.TextSecondary;
            SubBrandLbl.Location = new Point(76, 46);
            SubBrandLbl.Name = "SubBrandLbl";
            SubBrandLbl.Size = new Size(140, 16);
            SubBrandLbl.TabIndex = 2;
            SubBrandLbl.Text = "PANEL · V2";
            SubBrandLbl.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // SidebarDivider
            // 
            SidebarDivider.BackColor = Theme.Border;
            SidebarDivider.Location = new Point(24, 96);
            SidebarDivider.Name = "SidebarDivider";
            SidebarDivider.Size = new Size(176, 1);
            SidebarDivider.TabIndex = 3;
            // 
            // NavDashboard
            // 
            Theme.StyleNavButton(NavDashboard);
            NavDashboard.Location = new Point(20, 116);
            NavDashboard.Name = "NavDashboard";
            NavDashboard.Size = new Size(184, 40);
            NavDashboard.TabIndex = 4;
            NavDashboard.Text = "Dashboard";
            // 
            // NavMain
            // 
            Theme.StyleNavButton(NavMain);
            NavMain.Location = new Point(20, 164);
            NavMain.Name = "NavMain";
            NavMain.Size = new Size(184, 40);
            NavMain.TabIndex = 5;
            NavMain.Text = "Main";
            // 
            // NavEsp
            // 
            Theme.StyleNavButton(NavEsp);
            NavEsp.Location = new Point(20, 212);
            NavEsp.Name = "NavEsp";
            NavEsp.Size = new Size(184, 40);
            NavEsp.TabIndex = 6;
            NavEsp.Text = "ESP";
            // 
            // NavTeleport
            // 
            Theme.StyleNavButton(NavTeleport);
            NavTeleport.Location = new Point(20, 260);
            NavTeleport.Name = "NavTeleport";
            NavTeleport.Size = new Size(184, 40);
            NavTeleport.TabIndex = 7;
            NavTeleport.Text = "Teleport";
            // 
            // NavPlayerId
            // 
            Theme.StyleNavButton(NavPlayerId);
            NavPlayerId.Location = new Point(20, 308);
            NavPlayerId.Name = "NavPlayerId";
            NavPlayerId.Size = new Size(184, 40);
            NavPlayerId.TabIndex = 8;
            NavPlayerId.Text = "Player ID";
            // 
            // NavSettings
            // 
            Theme.StyleNavButton(NavSettings);
            NavSettings.Location = new Point(20, 356);
            NavSettings.Name = "NavSettings";
            NavSettings.Size = new Size(184, 40);
            NavSettings.TabIndex = 9;
            NavSettings.Text = "Settings";
            // 
            // NavIndicator
            // 
            NavIndicator.BackColor = Theme.Accent;
            NavIndicator.BorderRadius = 2;
            NavIndicator.Location = new Point(8, 125);
            NavIndicator.Name = "NavIndicator";
            NavIndicator.Size = new Size(3, 22);
            NavIndicator.TabIndex = 10;
            // 
            // SidebarFooterLbl
            // 
            SidebarFooterLbl.AutoSize = false;
            SidebarFooterLbl.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            SidebarFooterLbl.Font = Theme.Caption;
            SidebarFooterLbl.ForeColor = Theme.TextMuted;
            SidebarFooterLbl.Location = new Point(20, 584);
            SidebarFooterLbl.Name = "SidebarFooterLbl";
            SidebarFooterLbl.Size = new Size(184, 16);
            SidebarFooterLbl.TabIndex = 11;
            SidebarFooterLbl.Text = "V2.0 · RED / BLACK";
            // 
            // HeaderPanel
            // 
            HeaderPanel.BackColor = Theme.Background;
            HeaderPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            HeaderPanel.Controls.Add(PageTitleLbl);
            HeaderPanel.Controls.Add(CloseBtn);
            HeaderPanel.Controls.Add(HeaderAccent);
            HeaderPanel.Location = new Point(224, 0);
            HeaderPanel.Name = "HeaderPanel";
            HeaderPanel.Size = new Size(776, 72);
            HeaderPanel.TabIndex = 1;
            // 
            // PageTitleLbl
            // 
            PageTitleLbl.AutoSize = true;
            PageTitleLbl.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            PageTitleLbl.Font = Theme.PageTitle;
            PageTitleLbl.ForeColor = Theme.TextPrimary;
            PageTitleLbl.Location = new Point(24, 24);
            PageTitleLbl.Name = "PageTitleLbl";
            PageTitleLbl.TabIndex = 0;
            PageTitleLbl.Text = "Dashboard";
            // 
            // CloseBtn
            // 
            Theme.StyleCloseButton(CloseBtn);
            CloseBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            CloseBtn.Location = new Point(724, 22);
            CloseBtn.Name = "CloseBtn";
            CloseBtn.Size = new Size(40, 28);
            CloseBtn.TabIndex = 1;
            CloseBtn.Text = "X";
            CloseBtn.Click += CloseBtn_Click;
            // 
            // HeaderAccent
            // 
            HeaderAccent.BackColor = Theme.Border;
            HeaderAccent.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            HeaderAccent.Location = new Point(0, 71);
            HeaderAccent.Name = "HeaderAccent";
            HeaderAccent.Size = new Size(776, 1);
            HeaderAccent.TabIndex = 2;
            // 
            // ContentHost
            // 
            ContentHost.BackColor = Theme.Background;
            ContentHost.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ContentHost.Location = new Point(224, 72);
            ContentHost.Name = "ContentHost";
            ContentHost.Size = new Size(776, 548);
            ContentHost.TabIndex = 2;
            // 
            // SidebarEdge
            // 
            SidebarEdge.BackColor = Theme.Border;
            SidebarEdge.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            SidebarEdge.Location = new Point(223, 0);
            SidebarEdge.Name = "SidebarEdge";
            SidebarEdge.Size = new Size(1, 620);
            SidebarEdge.TabIndex = 3;
            // 
            // MainForm
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Theme.Background;
            ClientSize = new Size(1000, 620);
            Controls.Add(SidebarEdge);
            Controls.Add(ContentHost);
            Controls.Add(HeaderPanel);
            Controls.Add(SidebarPanel);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            MinimumSize = new Size(900, 540);
            Name = "MainForm";
            Text = "NFC Edge Panel";
            FormClosed += MainForm_FormClosed;
            Load += MainForm_Load;
            ((System.ComponentModel.ISupportInitialize)LogoPic).EndInit();
            SidebarPanel.ResumeLayout(false);
            HeaderPanel.ResumeLayout(false);
            HeaderPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2BorderlessForm borderlessForm;
        private Guna.UI2.WinForms.Guna2Panel SidebarPanel;
        private Guna.UI2.WinForms.Guna2PictureBox LogoPic;
        private Label BrandLbl;
        private Label SubBrandLbl;
        private Guna.UI2.WinForms.Guna2Panel SidebarDivider;
        private Guna.UI2.WinForms.Guna2Button NavDashboard;
        private Guna.UI2.WinForms.Guna2Button NavMain;
        private Guna.UI2.WinForms.Guna2Button NavEsp;
        private Guna.UI2.WinForms.Guna2Button NavTeleport;
        private Guna.UI2.WinForms.Guna2Button NavPlayerId;
        private Guna.UI2.WinForms.Guna2Button NavSettings;
        private Guna.UI2.WinForms.Guna2Panel NavIndicator;
        private Label SidebarFooterLbl;
        private Guna.UI2.WinForms.Guna2Panel HeaderPanel;
        private Label PageTitleLbl;
        private Guna.UI2.WinForms.Guna2Button CloseBtn;
        private Guna.UI2.WinForms.Guna2Panel HeaderAccent;
        private Guna.UI2.WinForms.Guna2Panel ContentHost;
        private Guna.UI2.WinForms.Guna2Panel SidebarEdge;
    }
}
