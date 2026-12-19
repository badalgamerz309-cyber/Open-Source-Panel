using System;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using TALHA_CHEATS;

namespace FirstPCPanel
{
    public partial class MainForm : Form
    {
        // Initialize the memory class
        readonly Talha TALHA_CHEATS = new Talha();

        AppSettings settings = AppSettings.Load();

        // Save the base address here after injection so the toggles can use it
        long aimbotBaseAddress = 0;

        Guna2Panel[] pages = null!;
        Guna2Button[] navButtons = null!;
        int currentPageIndex = -1;

        readonly Stopwatch sessionWatch = Stopwatch.StartNew();
        System.Windows.Forms.Timer? uptimeTimer;
        System.Windows.Forms.Timer? pulseTimer;
        bool pulseState;

        // Original bytes of every patch currently applied, keyed by feature.
        readonly Dictionary<string, AppliedPatch> appliedPatches = new();
        bool suppressToggleEvents;
        CancellationTokenSource? injectionCts;

        private sealed record AppliedPatch(long Address, byte[] OriginalBytes);

        public MainForm()
        {
            InitializeComponent();
            BuildPages();
            SetupNavigation();
            LoadSettingsIntoUi();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            WindowDrag.Enable(this, this, HeaderPanel, PageTitleLbl, SidebarPanel, BrandLbl, SubBrandLbl, SidebarFooterLbl, LogoPic);
            ContentHost.SizeChanged += (s, args) => SyncPageSizes();

            // Keep pages exactly the size of the content area (DPI-safe).
            SyncPageSizes();

            NavigateTo(0, false);
            StartUptimeTimer();
            UpdateFeatureCount();
            UpdatePlayerPage();
            Log("Panel ready.");
            UiAnimator.SlideInFromRight(this);
        }

        private void SyncPageSizes()
        {
            if (pages == null)
            {
                return;
            }

            foreach (Guna2Panel page in pages)
            {
                page.Size = ContentHost.ClientSize;
            }
        }

        private void MainForm_FormClosed(object? sender, FormClosedEventArgs e)
        {
            injectionCts?.Cancel();
            injectionCts?.Dispose();

            uptimeTimer?.Stop();
            uptimeTimer?.Dispose();
            pulseTimer?.Stop();
            pulseTimer?.Dispose();

            RestoreAllPatches();
            TALHA_CHEATS.CloseProcess();
            Application.Exit();
        }

        private void CloseBtn_Click(object? sender, EventArgs e)
        {
            Application.Exit();
        }

        // ========================================================================
        // Navigation
        // ========================================================================
        private void SetupNavigation()
        {
            pages = new[] { DashboardPage, MainPage, EspPage, TeleportPage, PlayerIdPage, SettingsPage };
            navButtons = new[] { NavDashboard, NavMain, NavEsp, NavTeleport, NavPlayerId, NavSettings };

            for (int i = 0; i < navButtons.Length; i++)
            {
                int index = i;
                navButtons[i].Click += (s, e) => NavigateTo(index, true);
            }
        }

        private void NavigateTo(int index, bool animate)
        {
            if (index < 0 || index >= pages.Length)
            {
                return;
            }

            if (currentPageIndex == index && pages[index].Visible)
            {
                return;
            }

            int previous = currentPageIndex;
            currentPageIndex = index;

            foreach (Guna2Panel page in pages)
            {
                page.Visible = false;
            }

            Guna2Panel target = pages[index];
            target.Visible = true;
            target.BringToFront();

            PageTitleLbl.Text = navButtons[index].Text;

            for (int i = 0; i < navButtons.Length; i++)
            {
                bool selected = i == index;
                navButtons[i].FillColor = selected ? Theme.AccentSoft : Color.Transparent;
                navButtons[i].ForeColor = selected ? Color.White : Theme.TextSecondary;
            }

            int indicatorY = navButtons[index].Top + (navButtons[index].Height - NavIndicator.Height) / 2;
            if (animate)
            {
                UiAnimator.SlideTo(NavIndicator, new Point(NavIndicator.Left, indicatorY));
            }
            else
            {
                NavIndicator.Top = indicatorY;
            }

            // Refresh dynamic pages as they come into view.
            if (index == 4)
            {
                UpdatePlayerPage();
            }
            else if (index == 5)
            {
                LoadSettingsIntoUi();
            }

            if (animate)
            {
                UiAnimator.SlidePage(target, index >= previous);
            }
            else
            {
                target.Left = 0;
            }
        }

        // ========================================================================
        // Injection
        // ========================================================================
        private Process? FindEmulatorTarget()
        {
            foreach (string emulator in settings.EmulatorProcesses)
            {
                Process[] processes = Process.GetProcessesByName(emulator);
                if (processes.Length > 0)
                {
                    return processes[0];
                }
            }

            return null;
        }

        private async void InjectBtn_Click(object? sender, EventArgs e)
        {
            Process? targetEmulator = FindEmulatorTarget();

            if (targetEmulator == null)
            {
                SetInjectionStatus(Theme.Error, "Injection failed", "No supported emulator found");
                Log("Injection failed: no supported emulator is running.");
                MessageBox.Show("No supported emulator found! Please open Bluestacks, MSI, or MuMu.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int targetPid = targetEmulator.Id;
            string targetName = targetEmulator.ProcessName;
            targetEmulator.Dispose();

            try
            {
                // Re-injecting: undo old patches and toggle state before switching.
                if (TALHA_CHEATS.pHandle != IntPtr.Zero)
                {
                    RestoreAllPatches();
                    ResetFeatureToggles();
                }

                TALHA_CHEATS.CloseProcess();

                SetInjectionStatus(Theme.Warning, "Scanning memory...", $"Target: {targetName} (PID {targetPid})");
                StartStatusPulse();
                InjectBtn.Enabled = false;
                InjectBtn.Text = "Scanning...";

                if (!TALHA_CHEATS.OpenProcess(targetPid))
                {
                    SetInjectionStatus(Theme.Error, "Injection failed", "Could not open the emulator process");
                    Log($"Injection failed: could not open {targetName} (PID {targetPid}).");
                    MessageBox.Show("Failed to open process. Make sure you are running this panel as Admin!", "Error");
                    return;
                }

                Log($"Attached to {targetName} (PID {targetPid}).");
                UpdatePlayerPage();

                injectionCts?.Cancel();
                injectionCts?.Dispose();
                injectionCts = new CancellationTokenSource();
                CancellationToken token = injectionCts.Token;

                var result = await TALHA_CHEATS.AoBScan(0L, long.MaxValue, settings.AobPattern, true, true, "", token);

                if (token.IsCancellationRequested)
                {
                    Log("Injection cancelled.");
                    return;
                }

                if (result.Any())
                {
                    aimbotBaseAddress = result.First();

                    SetInjectionStatus(Theme.Success, "Injected successfully", $"Target: {targetName} (PID {targetPid})");
                    BaseAddressLbl.Text = $"BASE 0x{aimbotBaseAddress:X}";
                    UpdatePlayerPage();
                    Log($"AOB found - base address 0x{aimbotBaseAddress:X}.");
                    MessageBox.Show($"Aimbot Injected successfully into {targetName}!\nFound Base Address: 0x{aimbotBaseAddress:X}", "Success");
                }
                else
                {
                    SetInjectionStatus(Theme.Error, "Pattern not found", $"Target: {targetName} (PID {targetPid})");
                    Log("Injection failed: AOB pattern was not found.");
                    MessageBox.Show("AOB Pattern not found. Is the game fully loaded in the emulator?", "Scan Failed");
                }
            }
            catch (Exception ex)
            {
                SetInjectionStatus(Theme.Error, "Injection error");
                Log($"Injection error: {ex.Message}");
                MessageBox.Show("Error: " + ex.Message, "Injection Error");
            }
            finally
            {
                InjectBtn.Text = "Inject Emulator";
                InjectBtn.Enabled = true; // Re-enable button
            }
        }

        private void SetInjectionStatus(Color color, string status, string? target = null)
        {
            StopStatusPulse();

            if (StatusDotLbl != null)
            {
                StatusDotLbl.ForeColor = color;
            }

            if (InjectStatusLbl != null)
            {
                InjectStatusLbl.ForeColor = color;
                InjectStatusLbl.Text = status;
            }

            if (target != null && TargetLbl != null)
            {
                TargetLbl.Text = target;
            }
        }

        private void StartStatusPulse()
        {
            StopStatusPulse();
            pulseState = false;

            pulseTimer = new System.Windows.Forms.Timer { Interval = 320 };
            pulseTimer.Tick += (s, e) =>
            {
                pulseState = !pulseState;
                if (StatusDotLbl != null)
                {
                    StatusDotLbl.ForeColor = pulseState ? Theme.Warning : Color.FromArgb(110, 84, 4);
                }
            };
            pulseTimer.Start();
        }

        private void StopStatusPulse()
        {
            pulseTimer?.Stop();
            pulseTimer?.Dispose();
            pulseTimer = null;
        }

        // ========================================================================
        // Feature toggles
        // ========================================================================
        private void AimBotTgl_CheckedChanged(object? sender, EventArgs e)
        {
            if (suppressToggleEvents)
            {
                return;
            }

            long writeAddress = aimbotBaseAddress + 0xB5;

            if (!AimBotTgl.Checked)
            {
                AimBotTgl.CheckedState.FillColor = Theme.Accent;
                RestorePatch("Aimbot");
                UpdateFeatureCount();
                return;
            }

            if (aimbotBaseAddress == 0)
            {
                MessageBox.Show("Please Inject first before turning on Aimbot!", "Error");
                RevertToggle(AimBotTgl);
                return;
            }

            // Read Address uses 0xF5, Write Address uses 0xB5
            long readAddress = aimbotBaseAddress + 0xF5;

            // Read 4 bytes from the read address
            byte[]? bytes = TALHA_CHEATS.readMemory(readAddress.ToString("X"), 4);

            if (bytes == null || bytes.Length != 4)
            {
                Log("Aimbot: could not read the base value from memory.");
                RevertToggle(AimBotTgl);
                return;
            }

            int currentValue = BitConverter.ToInt32(bytes, 0);

            // Copy the value from 0xF5 to 0xB5 to activate it
            if (ApplyPatch("Aimbot", writeAddress, BitConverter.GetBytes(currentValue)))
            {
                AimBotTgl.CheckedState.FillColor = Theme.Error;
                Log($"Aimbot enabled - value {currentValue} written to 0x{writeAddress:X}.");
            }
            else
            {
                RevertToggle(AimBotTgl);
            }

            UpdateFeatureCount();
        }

        private void HandleGenericToggle(string feature, Guna2ToggleSwitch toggle)
        {
            if (suppressToggleEvents)
            {
                return;
            }

            long offset = settings.GetOffset(feature);
            long address = aimbotBaseAddress == 0 || offset == 0 ? 0 : aimbotBaseAddress + offset;

            if (!toggle.Checked)
            {
                toggle.CheckedState.FillColor = Theme.Accent;
                RestorePatch(feature);
                UpdateFeatureCount();
                return;
            }

            if (aimbotBaseAddress == 0)
            {
                MessageBox.Show("Please Inject first before enabling this feature!", "Error");
                RevertToggle(toggle);
                return;
            }

            if (offset == 0)
            {
                MessageBox.Show($"No offset configured for {feature}.\nSet it in Settings → Feature Offsets.", "Not configured");
                RevertToggle(toggle);
                return;
            }

            if (ApplyPatch(feature, address, BitConverter.GetBytes(1)))
            {
                toggle.CheckedState.FillColor = Theme.Error;
                Log($"{feature} enabled at 0x{address:X}.");
            }
            else
            {
                RevertToggle(toggle);
            }

            UpdateFeatureCount();
        }

        private void AimHeadTgl_CheckedChanged(object? sender, EventArgs e) => HandleGenericToggle("AimHead", AimHeadTgl);

        private void MagicBulletTgl_CheckedChanged(object? sender, EventArgs e) => HandleGenericToggle("MagicBullet", MagicBulletTgl);

        private void EspTgl_CheckedChanged(object? sender, EventArgs e) => HandleGenericToggle("Esp", EspTgl);

        // Reads the original bytes, then writes the patch. Returns false on failure.
        private bool ApplyPatch(string feature, long address, byte[] bytes)
        {
            byte[]? original = TALHA_CHEATS.readMemory(address.ToString("X"), bytes.Length);
            if (original == null || original.Length != bytes.Length)
            {
                Log($"{feature}: failed to read the original bytes at 0x{address:X}.");
                return false;
            }

            if (appliedPatches.ContainsKey(feature))
            {
                RestorePatch(feature);
            }

            bool written = TALHA_CHEATS.WriteMemory(address.ToString("X"), "bytes", FormatBytes(bytes));
            if (written)
            {
                appliedPatches[feature] = new AppliedPatch(address, original);
            }

            return written;
        }

        // Restores the bytes saved when the patch was applied.
        private void RestorePatch(string feature)
        {
            if (!appliedPatches.TryGetValue(feature, out AppliedPatch patch))
            {
                return;
            }

            bool restored = TALHA_CHEATS.WriteMemory(patch.Address.ToString("X"), "bytes", FormatBytes(patch.OriginalBytes));
            Log($"{feature} disabled - 0x{patch.Address:X} {(restored ? "restored" : "restore failed")}.");

            appliedPatches.Remove(feature);
        }

        private void RestoreAllPatches()
        {
            foreach (var entry in appliedPatches)
            {
                TALHA_CHEATS.WriteMemory(entry.Value.Address.ToString("X"), "bytes", FormatBytes(entry.Value.OriginalBytes));
            }

            appliedPatches.Clear();
        }

        private static string FormatBytes(byte[] bytes) => string.Join(" ", bytes.Select(b => b.ToString("X2")));

        private void RevertToggle(Guna2ToggleSwitch toggle)
        {
            suppressToggleEvents = true;
            toggle.Checked = false;
            suppressToggleEvents = false;
            toggle.CheckedState.FillColor = Theme.Accent;
            UpdateFeatureCount();
        }

        private void ResetFeatureToggles()
        {
            suppressToggleEvents = true;
            foreach (Guna2ToggleSwitch toggle in new[] { AimBotTgl, AimHeadTgl, MagicBulletTgl, EspTgl })
            {
                toggle.Checked = false;
                toggle.CheckedState.FillColor = Theme.Accent;
            }
            suppressToggleEvents = false;
            UpdateFeatureCount();
        }

        private void UpdateFeatureCount()
        {
            var toggles = new[] { AimBotTgl, AimHeadTgl, MagicBulletTgl, EspTgl };
            if (FeaturesCountLbl != null)
            {
                FeaturesCountLbl.Text = $"{toggles.Count(t => t.Checked)} / {toggles.Length}";
            }
        }

        // ========================================================================
        // Teleport
        // ========================================================================
        private void TeleportBtn_Click(object? sender, EventArgs e)
        {
            if (aimbotBaseAddress == 0)
            {
                MessageBox.Show("Please Inject first before teleporting!", "Error");
                return;
            }

            if (settings.TeleportOffset == 0)
            {
                MessageBox.Show("No Teleport offset configured.\nSet it in Settings → Feature Offsets.", "Not configured");
                return;
            }

            if (!TryParseCoordinate(TeleportXBox.Text, out float x) ||
                !TryParseCoordinate(TeleportYBox.Text, out float y) ||
                !TryParseCoordinate(TeleportZBox.Text, out float z))
            {
                MessageBox.Show("Coordinates must be numbers (for example 12.5).", "Invalid input");
                return;
            }

            long address = aimbotBaseAddress + settings.TeleportOffset;
            TALHA_CHEATS.WriteMemory(address.ToString("X"), "float", x.ToString(CultureInfo.CurrentCulture));
            TALHA_CHEATS.WriteMemory((address + 4).ToString("X"), "float", y.ToString(CultureInfo.CurrentCulture));
            TALHA_CHEATS.WriteMemory((address + 8).ToString("X"), "float", z.ToString(CultureInfo.CurrentCulture));

            Log($"Teleport written to 0x{address:X} ({x}, {y}, {z}).");
        }

        private static bool TryParseCoordinate(string text, out float value)
        {
            return float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value)
                || float.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out value);
        }

        // ========================================================================
        // Player info
        // ========================================================================
        private void UpdatePlayerPage()
        {
            if (ProcessNameLbl == null)
            {
                return;
            }

            Process? process = TALHA_CHEATS.theProc;
            ProcessNameLbl.Text = process?.ProcessName ?? "Not attached";
            PidLbl.Text = process != null ? process.Id.ToString(CultureInfo.InvariantCulture) : "-";
            HandleLbl.Text = TALHA_CHEATS.pHandle != IntPtr.Zero ? $"0x{TALHA_CHEATS.pHandle:X}" : "-";
            ArchLbl.Text = TALHA_CHEATS.pHandle != IntPtr.Zero ? (TALHA_CHEATS.Is64Bit ? "x64" : "x86") : "-";
            PlayerBaseLbl.Text = aimbotBaseAddress != 0 ? $"0x{aimbotBaseAddress:X}" : "-";
        }

        private void RefreshPlayerBtn_Click(object? sender, EventArgs e)
        {
            UpdatePlayerPage();
            Log("Player info refreshed.");
        }

        // ========================================================================
        // Settings
        // ========================================================================
        private void LoadSettingsIntoUi()
        {
            if (AobBox == null)
            {
                return;
            }

            AobBox.Text = settings.AobPattern;
            EmulatorBox.Lines = settings.EmulatorProcesses.ToArray();
            OffsetAimHeadBox.Text = FormatOffset(settings.GetOffset("AimHead"));
            OffsetMagicBox.Text = FormatOffset(settings.GetOffset("MagicBullet"));
            OffsetEspBox.Text = FormatOffset(settings.GetOffset("Esp"));
            OffsetTeleportBox.Text = FormatOffset(settings.TeleportOffset);
            SettingsPathLbl.Text = "Settings file: " + AppSettings.SettingsPath;
            UpdateOffsetLabels();
        }

        private void SaveSettingsBtn_Click(object? sender, EventArgs e)
        {
            string aob = AobBox.Text.Trim();
            if (!IsValidAob(aob))
            {
                MessageBox.Show("The scan pattern must be hex bytes separated by spaces (for example: FF 00 ?? A5).", "Invalid pattern");
                return;
            }

            if (!TryParseOffset(OffsetAimHeadBox.Text, out long aimHeadOffset) ||
                !TryParseOffset(OffsetMagicBox.Text, out long magicOffset) ||
                !TryParseOffset(OffsetEspBox.Text, out long espOffset) ||
                !TryParseOffset(OffsetTeleportBox.Text, out long teleportOffset))
            {
                MessageBox.Show("Offsets must be hex values (for example: 1A2B or 0x1A2B).", "Invalid offset");
                return;
            }

            settings.AobPattern = aob;
            settings.EmulatorProcesses = EmulatorBox.Lines
                .Where(line => !string.IsNullOrWhiteSpace(line))
                .Select(line => line.Trim())
                .Distinct()
                .ToList();

            if (settings.EmulatorProcesses.Count == 0)
            {
                settings.EmulatorProcesses = AppSettings.DefaultEmulators.ToList();
            }

            settings.FeatureOffsets["AimHead"] = aimHeadOffset;
            settings.FeatureOffsets["MagicBullet"] = magicOffset;
            settings.FeatureOffsets["Esp"] = espOffset;
            settings.TeleportOffset = teleportOffset;

            settings.Save();
            LoadSettingsIntoUi();
            Log("Settings saved.");
        }

        private void ResetSettingsBtn_Click(object? sender, EventArgs e)
        {
            if (MessageBox.Show("Reset all settings to defaults?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            settings = new AppSettings();
            settings.Save();
            LoadSettingsIntoUi();
            Log("Settings reset to defaults.");
        }

        private void UpdateOffsetLabels()
        {
            if (EspOffsetLbl == null)
            {
                return;
            }

            long espOffset = settings.GetOffset("Esp");
            EspOffsetLbl.Text = espOffset == 0 ? "Offset: not configured" : $"Offset: 0x{espOffset:X}";
        }

        private static string FormatOffset(long value) => value == 0 ? string.Empty : value.ToString("X");

        private static bool TryParseOffset(string text, out long value)
        {
            text = (text ?? string.Empty).Trim();
            if (text.Length == 0)
            {
                value = 0;
                return true;
            }

            if (text.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
            {
                text = text.Substring(2);
            }

            return long.TryParse(text, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value);
        }

        private static bool IsValidAob(string pattern)
        {
            string[] parts = pattern.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0)
            {
                return false;
            }

            foreach (string part in parts)
            {
                if (part == "??" || part == "!!")
                {
                    continue;
                }

                if (part.Length != 2 ||
                    !byte.TryParse(part, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out _))
                {
                    return false;
                }
            }

            return true;
        }

        // ========================================================================
        // Misc
        // ========================================================================
        private void StartUptimeTimer()
        {
            uptimeTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            uptimeTimer.Tick += (s, e) =>
            {
                if (UptimeLbl != null)
                {
                    UptimeLbl.Text = sessionWatch.Elapsed.ToString(@"mm\:ss");
                }
            };
            uptimeTimer.Start();
        }

        private void Log(string message)
        {
            if (LogBox == null || LogBox.IsDisposed)
            {
                return;
            }

            LogBox.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}{Environment.NewLine}");
            LogBox.SelectionStart = LogBox.TextLength;
            LogBox.ScrollToCaret();
        }
    }
}
