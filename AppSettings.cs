using System.Text.Json;

namespace FirstPCPanel
{
    /// <summary>
    /// User-editable configuration, persisted to %APPDATA%\NfcEdgePanel\settings.json.
    /// </summary>
    internal sealed class AppSettings
    {
        public const string DefaultAob = "FF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 ?? ?? ?? ?? 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 ?? ?? ?? ?? 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? 00 00 00 00 ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? ?? 00 00 00 00 00 00 00 00 00 00 00 00 00 00 A5 43";

        public static readonly string[] DefaultEmulators =
        {
            "HD-Player", "MEmu", "Nox", "LdVBoxHeadless", "SmartGaga", "MSI-AppPlayer", "aow_exe"
        };

        public string AobPattern { get; set; } = DefaultAob;

        public List<string> EmulatorProcesses { get; set; } = DefaultEmulators.ToList();

        /// <summary>Offset (from the scanned base address) per feature. 0 means "not configured".</summary>
        public Dictionary<string, long> FeatureOffsets { get; set; } = new()
        {
            ["AimHead"] = 0,
            ["MagicBullet"] = 0,
            ["Esp"] = 0
        };

        public long TeleportOffset { get; set; }

        public static string SettingsDirectory =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "NfcEdgePanel");

        public static string SettingsPath => Path.Combine(SettingsDirectory, "settings.json");

        public static AppSettings Load()
        {
            try
            {
                if (File.Exists(SettingsPath))
                {
                    AppSettings? loaded = JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(SettingsPath));
                    if (loaded != null)
                    {
                        loaded.Normalize();
                        return loaded;
                    }
                }
            }
            catch
            {
                // Unreadable or corrupt settings fall back to defaults.
            }

            return new AppSettings();
        }

        public void Save()
        {
            Directory.CreateDirectory(SettingsDirectory);
            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(SettingsPath, JsonSerializer.Serialize(this, options));
        }

        public long GetOffset(string feature) =>
            FeatureOffsets.TryGetValue(feature, out long value) ? value : 0;

        private void Normalize()
        {
            if (string.IsNullOrWhiteSpace(AobPattern))
            {
                AobPattern = DefaultAob;
            }

            EmulatorProcesses ??= new List<string>();
            EmulatorProcesses = EmulatorProcesses
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .Select(name => name.Trim())
                .Distinct()
                .ToList();

            if (EmulatorProcesses.Count == 0)
            {
                EmulatorProcesses = DefaultEmulators.ToList();
            }

            FeatureOffsets ??= new Dictionary<string, long>();
            foreach (string key in new[] { "AimHead", "MagicBullet", "Esp" })
            {
                if (!FeatureOffsets.ContainsKey(key))
                {
                    FeatureOffsets[key] = 0;
                }
            }
        }
    }
}
