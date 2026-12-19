using Guna.UI2.WinForms;

namespace FirstPCPanel
{
    /// <summary>
    /// Builds the content pages shown inside the main window.
    /// </summary>
    public partial class MainForm
    {
        private Guna2Panel DashboardPage = null!;
        private Guna2Panel MainPage = null!;
        private Guna2Panel EspPage = null!;
        private Guna2Panel TeleportPage = null!;
        private Guna2Panel PlayerIdPage = null!;
        private Guna2Panel SettingsPage = null!;

        // Dashboard
        private Label StatusDotLbl = null!;
        private Label InjectStatusLbl = null!;
        private Label TargetLbl = null!;
        private Label BaseAddressLbl = null!;
        private Guna2Button InjectBtn = null!;
        private Label FeaturesCountLbl = null!;
        private Label UptimeLbl = null!;
        private TextBox LogBox = null!;

        // Feature toggles
        private Guna2ToggleSwitch AimBotTgl = null!;
        private Guna2ToggleSwitch AimHeadTgl = null!;
        private Guna2ToggleSwitch MagicBulletTgl = null!;
        private Guna2ToggleSwitch EspTgl = null!;

        // ESP
        private Label EspOffsetLbl = null!;

        // Teleport
        private Guna2TextBox TeleportXBox = null!;
        private Guna2TextBox TeleportYBox = null!;
        private Guna2TextBox TeleportZBox = null!;
        private Guna2Button TeleportBtn = null!;

        // Player ID
        private Label ProcessNameLbl = null!;
        private Label PidLbl = null!;
        private Label HandleLbl = null!;
        private Label ArchLbl = null!;
        private Label PlayerBaseLbl = null!;
        private Guna2Button RefreshPlayerBtn = null!;

        // Settings
        private TextBox AobBox = null!;
        private TextBox EmulatorBox = null!;
        private Guna2TextBox OffsetAimHeadBox = null!;
        private Guna2TextBox OffsetMagicBox = null!;
        private Guna2TextBox OffsetEspBox = null!;
        private Guna2TextBox OffsetTeleportBox = null!;
        private Guna2Button SaveSettingsBtn = null!;
        private Guna2Button ResetSettingsBtn = null!;
        private Label SettingsPathLbl = null!;

        private void BuildPages()
        {
            BuildDashboardPage();
            BuildMainPage();
            BuildEspPage();
            BuildTeleportPage();
            BuildPlayerIdPage();
            BuildSettingsPage();

            ContentHost.Controls.Add(SettingsPage);
            ContentHost.Controls.Add(PlayerIdPage);
            ContentHost.Controls.Add(TeleportPage);
            ContentHost.Controls.Add(EspPage);
            ContentHost.Controls.Add(MainPage);
            ContentHost.Controls.Add(DashboardPage);
        }

        private static VfxPanel CreatePage()
        {
            return new VfxPanel
            {
                AutoScroll = true,
                BackColor = Theme.Background,
                Location = new Point(0, 0),
                Size = new Size(776, 548),
                Visible = false
            };
        }

        private static Guna2Panel CreateCard(int x, int y, int width, int height)
        {
            var card = new Guna2Panel
            {
                Location = new Point(x, y),
                Size = new Size(width, height)
            };
            Theme.StyleCard(card);
            return card;
        }

        private static Label CreateCaption(string text, int x, int y)
        {
            return new Label
            {
                AutoSize = true,
                BackColor = Color.Transparent,
                Font = Theme.Caption,
                ForeColor = Theme.TextSecondary,
                Location = new Point(x, y),
                Text = text
            };
        }

        private static Label CreateText(string text, int x, int y, Font font, Color color,
            int width = 0, int height = 22, ContentAlignment align = ContentAlignment.MiddleLeft)
        {
            var label = new Label
            {
                AutoSize = width == 0,
                BackColor = Color.Transparent,
                Font = font,
                ForeColor = color,
                Location = new Point(x, y),
                Text = text
            };

            if (width > 0)
            {
                label.Size = new Size(width, height);
                label.TextAlign = align;
            }

            return label;
        }

        private static Guna2TextBox CreateInput(int x, int y, int width)
        {
            var box = new Guna2TextBox
            {
                Location = new Point(x, y),
                Size = new Size(width, 40)
            };
            Theme.StyleTextBox(box);
            return box;
        }

        private static TextBox CreateMultilineBox(int x, int y, int width, int height)
        {
            return new TextBox
            {
                Multiline = true,
                ScrollBars = ScrollBars.None,
                BackColor = Theme.SurfaceAlt,
                ForeColor = Theme.TextPrimary,
                BorderStyle = BorderStyle.None,
                Font = Theme.Mono,
                Location = new Point(x, y),
                Size = new Size(width, height)
            };
        }

        private Guna2ToggleSwitch CreateFeatureRow(Guna2Panel page, int index, string title,
            string description, EventHandler onCheckedChanged)
        {
            Guna2Panel card = CreateCard(24, 24 + index * 92, 728, 80);
            card.Controls.Add(CreateText(title, 20, 16, Theme.Feature, Theme.TextPrimary));
            card.Controls.Add(CreateText(description, 20, 42, Theme.Small, Theme.TextSecondary));

            var toggle = new Guna2ToggleSwitch
            {
                Location = new Point(664, 28),
                Size = new Size(44, 25)
            };
            Theme.StyleToggle(toggle);
            toggle.CheckedChanged += onCheckedChanged;

            card.Controls.Add(toggle);
            page.Controls.Add(card);
            return toggle;
        }

        private void BuildDashboardPage()
        {
            DashboardPage = CreatePage();

            Guna2Panel statusCard = CreateCard(24, 16, 728, 150);
            statusCard.Controls.Add(CreateCaption("CONNECTION", 20, 14));

            StatusDotLbl = new Label
            {
                AutoSize = true,
                Font = Theme.Glyph,
                ForeColor = Theme.TextSecondary,
                Location = new Point(20, 42),
                Text = "●"
            };
            InjectStatusLbl = CreateText("Not injected", 40, 42, Theme.Status, Theme.TextSecondary);
            TargetLbl = CreateText("No supported emulator detected", 20, 74, Theme.Small, Theme.TextSecondary);
            BaseAddressLbl = CreateText("BASE 0x00000000", 20, 100, Theme.Mono, Theme.TextMuted);

            InjectBtn = new Guna2Button
            {
                Location = new Point(508, 50),
                Size = new Size(200, 50),
                Text = "Inject Emulator",
                Image = Properties.Resources.rocket,
                ImageAlign = HorizontalAlignment.Left
            };
            Theme.StylePrimaryButton(InjectBtn);
            InjectBtn.Click += InjectBtn_Click;

            statusCard.Controls.Add(StatusDotLbl);
            statusCard.Controls.Add(InjectStatusLbl);
            statusCard.Controls.Add(TargetLbl);
            statusCard.Controls.Add(BaseAddressLbl);
            statusCard.Controls.Add(InjectBtn);
            DashboardPage.Controls.Add(statusCard);

            Guna2Panel featuresCard = CreateCard(24, 182, 356, 92);
            featuresCard.Controls.Add(CreateCaption("FEATURES ACTIVE", 20, 14));
            FeaturesCountLbl = CreateText("0 / 4", 20, 38, Theme.Metric, Theme.Accent, 300, 40);
            featuresCard.Controls.Add(FeaturesCountLbl);
            DashboardPage.Controls.Add(featuresCard);

            Guna2Panel uptimeCard = CreateCard(396, 182, 356, 92);
            uptimeCard.Controls.Add(CreateCaption("SESSION UPTIME", 20, 14));
            UptimeLbl = CreateText("00:00", 20, 38, Theme.Metric, Theme.TextPrimary, 300, 40);
            uptimeCard.Controls.Add(UptimeLbl);
            DashboardPage.Controls.Add(uptimeCard);

            Guna2Panel logCard = CreateCard(24, 290, 728, 238);
            logCard.Controls.Add(CreateCaption("ACTIVITY LOG", 20, 14));
            LogBox = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.None,
                BackColor = Theme.SurfaceAlt,
                ForeColor = Theme.TextSecondary,
                BorderStyle = BorderStyle.None,
                Font = Theme.Mono,
                Location = new Point(20, 38),
                Size = new Size(688, 184),
                TabStop = false
            };
            logCard.Controls.Add(LogBox);
            DashboardPage.Controls.Add(logCard);
        }

        private void BuildMainPage()
        {
            MainPage = CreatePage();
            AimBotTgl = CreateFeatureRow(MainPage, 0, "Aimbot", "Patches aim values in memory (0xF5 → 0xB5)", AimBotTgl_CheckedChanged);
            AimHeadTgl = CreateFeatureRow(MainPage, 1, "AimHead", "Prefer head targets", AimHeadTgl_CheckedChanged);
            MagicBulletTgl = CreateFeatureRow(MainPage, 2, "MagicBullet", "Bullets always connect", MagicBulletTgl_CheckedChanged);
            MainPage.Controls.Add(CreateText("Toggles require injection. Configure offsets in Settings.", 24, 310, Theme.Small, Theme.TextMuted));
        }

        private void BuildEspPage()
        {
            EspPage = CreatePage();
            EspTgl = CreateFeatureRow(EspPage, 0, "ESP", "Highlight players through walls", EspTgl_CheckedChanged);

            Guna2Panel infoCard = CreateCard(24, 116, 728, 110);
            infoCard.Controls.Add(CreateCaption("ABOUT THIS FEATURE", 20, 14));
            infoCard.Controls.Add(CreateText("ESP applies a memory patch at the configured offset.", 20, 40, Theme.Small, Theme.TextSecondary));
            EspOffsetLbl = CreateText("Offset: not configured", 20, 66, Theme.Mono, Theme.TextMuted);
            infoCard.Controls.Add(EspOffsetLbl);
            EspPage.Controls.Add(infoCard);
        }

        private void BuildTeleportPage()
        {
            TeleportPage = CreatePage();

            Guna2Panel card = CreateCard(24, 24, 728, 220);
            card.Controls.Add(CreateCaption("TARGET COORDINATES", 20, 16));

            card.Controls.Add(CreateText("X", 20, 48, Theme.Caption, Theme.TextSecondary));
            TeleportXBox = CreateInput(20, 68, 200);
            TeleportXBox.PlaceholderText = "0.0";
            card.Controls.Add(TeleportXBox);

            card.Controls.Add(CreateText("Y", 244, 48, Theme.Caption, Theme.TextSecondary));
            TeleportYBox = CreateInput(244, 68, 200);
            TeleportYBox.PlaceholderText = "0.0";
            card.Controls.Add(TeleportYBox);

            card.Controls.Add(CreateText("Z", 468, 48, Theme.Caption, Theme.TextSecondary));
            TeleportZBox = CreateInput(468, 68, 200);
            TeleportZBox.PlaceholderText = "0.0";
            card.Controls.Add(TeleportZBox);

            TeleportBtn = new Guna2Button
            {
                Location = new Point(20, 128),
                Size = new Size(200, 44),
                Text = "Apply Teleport"
            };
            Theme.StylePrimaryButton(TeleportBtn);
            TeleportBtn.Click += TeleportBtn_Click;
            card.Controls.Add(TeleportBtn);

            card.Controls.Add(CreateText("Writes 3 floats at base + Teleport offset.", 244, 136, Theme.Small, Theme.TextMuted));

            TeleportPage.Controls.Add(card);
        }

        private void BuildPlayerIdPage()
        {
            PlayerIdPage = CreatePage();

            Guna2Panel card = CreateCard(24, 24, 728, 290);
            card.Controls.Add(CreateCaption("TARGET PROCESS", 20, 16));

            int y = 50;
            ProcessNameLbl = AddInfoRow(card, "Process", ref y);
            PidLbl = AddInfoRow(card, "PID", ref y);
            HandleLbl = AddInfoRow(card, "Handle", ref y);
            ArchLbl = AddInfoRow(card, "Architecture", ref y);
            PlayerBaseLbl = AddInfoRow(card, "Base address", ref y);

            RefreshPlayerBtn = new Guna2Button
            {
                Location = new Point(548, 240),
                Size = new Size(160, 34),
                Text = "Refresh"
            };
            Theme.StyleSecondaryButton(RefreshPlayerBtn);
            RefreshPlayerBtn.Click += RefreshPlayerBtn_Click;
            card.Controls.Add(RefreshPlayerBtn);

            PlayerIdPage.Controls.Add(card);
            PlayerIdPage.Controls.Add(CreateText("Values refresh automatically after injection.", 24, 330, Theme.Small, Theme.TextMuted));
        }

        private static Label AddInfoRow(Guna2Panel card, string caption, ref int y)
        {
            card.Controls.Add(CreateText(caption, 20, y, Theme.Small, Theme.TextSecondary));
            Label value = CreateText("-", 308, y, Theme.Body, Theme.TextPrimary, 400, 20, ContentAlignment.MiddleRight);
            card.Controls.Add(value);
            y += 36;
            return value;
        }

        private void BuildSettingsPage()
        {
            SettingsPage = CreatePage();

            Guna2Panel scanCard = CreateCard(24, 16, 728, 150);
            scanCard.Controls.Add(CreateCaption("SCAN PATTERN (AOB)", 20, 14));
            AobBox = CreateMultilineBox(20, 36, 688, 96);
            scanCard.Controls.Add(AobBox);

            Guna2Panel offsetsCard = CreateCard(24, 178, 728, 130);
            offsetsCard.Controls.Add(CreateCaption("FEATURE OFFSETS (HEX)", 20, 14));
            OffsetAimHeadBox = AddOffsetField(offsetsCard, "AimHead", 20);
            OffsetMagicBox = AddOffsetField(offsetsCard, "MagicBullet", 196);
            OffsetEspBox = AddOffsetField(offsetsCard, "Esp", 372);
            OffsetTeleportBox = AddOffsetField(offsetsCard, "Teleport", 548);

            Guna2Panel emulatorCard = CreateCard(24, 320, 728, 130);
            emulatorCard.Controls.Add(CreateCaption("EMULATOR PROCESS NAMES (ONE PER LINE)", 20, 14));
            EmulatorBox = CreateMultilineBox(20, 36, 688, 76);
            emulatorCard.Controls.Add(EmulatorBox);

            SaveSettingsBtn = new Guna2Button
            {
                Location = new Point(24, 464),
                Size = new Size(170, 42),
                Text = "Save Settings"
            };
            Theme.StylePrimaryButton(SaveSettingsBtn);
            SaveSettingsBtn.Click += SaveSettingsBtn_Click;

            ResetSettingsBtn = new Guna2Button
            {
                Location = new Point(206, 464),
                Size = new Size(170, 42),
                Text = "Reset Defaults"
            };
            Theme.StyleSecondaryButton(ResetSettingsBtn);
            ResetSettingsBtn.Click += ResetSettingsBtn_Click;

            SettingsPathLbl = CreateText(string.Empty, 24, 514, Theme.Small, Theme.TextMuted, 728, 18, ContentAlignment.MiddleLeft);

            SettingsPage.Controls.Add(scanCard);
            SettingsPage.Controls.Add(offsetsCard);
            SettingsPage.Controls.Add(emulatorCard);
            SettingsPage.Controls.Add(SaveSettingsBtn);
            SettingsPage.Controls.Add(ResetSettingsBtn);
            SettingsPage.Controls.Add(SettingsPathLbl);
        }

        private static Guna2TextBox AddOffsetField(Guna2Panel card, string label, int x)
        {
            card.Controls.Add(CreateText(label, x, 38, Theme.Small, Theme.TextSecondary));
            Guna2TextBox box = CreateInput(x, 58, 156);
            box.PlaceholderText = "0x0";
            card.Controls.Add(box);
            return box;
        }
    }
}
