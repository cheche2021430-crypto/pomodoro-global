using System;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using Microsoft.Win32;

namespace PomodoroGlobal
{
    public sealed class AppSettings
    {
        public int FocusMinutes = 25;
        public int BreakMinutes = 5;
        public bool SoundEnabled = true;
        public bool TopMost = true;
        public UiLang Language = UiLang.Hans;
        public int WindowX = int.MinValue;
        public int WindowY = int.MinValue;
    }

    public static class SettingsStore
    {
        private static readonly string DirectoryPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "PomodoroGlobal");

        private static readonly string FilePath = Path.Combine(DirectoryPath, "settings.ini");

        public static AppSettings Load()
        {
            AppSettings settings = new AppSettings();
            try
            {
                if (File.Exists(FilePath))
                {
                    string[] lines = File.ReadAllLines(FilePath);
                    for (int i = 0; i < lines.Length; i++)
                    {
                        string line = lines[i];
                        int split = line.IndexOf('=');
                        if (split <= 0)
                        {
                            continue;
                        }
                        string key = line.Substring(0, split).Trim();
                        string value = line.Substring(split + 1).Trim();
                        if (key == "focus")
                        {
                            int parsed;
                            if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out parsed))
                            {
                                settings.FocusMinutes = parsed;
                            }
                        }
                        else if (key == "break")
                        {
                            int parsed;
                            if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out parsed))
                            {
                                settings.BreakMinutes = parsed;
                            }
                        }
                        else if (key == "sound")
                        {
                            settings.SoundEnabled = value == "1" || string.Equals(value, "true", StringComparison.OrdinalIgnoreCase);
                        }
                        else if (key == "topmost")
                        {
                            settings.TopMost = value == "1" || string.Equals(value, "true", StringComparison.OrdinalIgnoreCase);
                        }
                        else if (key == "lang")
                        {
                            settings.Language = string.Equals(value, "zh-Hant", StringComparison.OrdinalIgnoreCase)
                                || string.Equals(value, "hant", StringComparison.OrdinalIgnoreCase)
                                || string.Equals(value, "tw", StringComparison.OrdinalIgnoreCase)
                                ? UiLang.Hant
                                : UiLang.Hans;
                        }
                        else if (key == "x")
                        {
                            int parsed;
                            if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out parsed))
                            {
                                settings.WindowX = parsed;
                            }
                        }
                        else if (key == "y")
                        {
                            int parsed;
                            if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out parsed))
                            {
                                settings.WindowY = parsed;
                            }
                        }
                    }
                }
            }
            catch
            {
                settings = new AppSettings();
            }

            settings.FocusMinutes = Math.Max(1, Math.Min(180, settings.FocusMinutes));
            settings.BreakMinutes = Math.Max(1, Math.Min(60, settings.BreakMinutes));
            return settings;
        }

        public static void Save(AppSettings settings)
        {
            try
            {
                Directory.CreateDirectory(DirectoryPath);
                string[] lines = new string[]
                {
                    "focus=" + settings.FocusMinutes.ToString(CultureInfo.InvariantCulture),
                    "break=" + settings.BreakMinutes.ToString(CultureInfo.InvariantCulture),
                    "sound=" + (settings.SoundEnabled ? "1" : "0"),
                    "topmost=" + (settings.TopMost ? "1" : "0"),
                    "lang=" + (settings.Language == UiLang.Hant ? "zh-Hant" : "zh-Hans"),
                    "x=" + settings.WindowX.ToString(CultureInfo.InvariantCulture),
                    "y=" + settings.WindowY.ToString(CultureInfo.InvariantCulture)
                };
                File.WriteAllLines(FilePath, lines);
            }
            catch
            {
            }
        }
    }

    public static class StartupManager
    {
        private const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string ValueName = "PomodoroGlobal";

        public static bool IsEnabled()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RunKeyPath, false))
                {
                    if (key == null)
                    {
                        return false;
                    }
                    return key.GetValue(ValueName) != null;
                }
            }
            catch
            {
                return false;
            }
        }

        public static void SetEnabled(bool enabled)
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.CreateSubKey(RunKeyPath))
                {
                    if (key == null)
                    {
                        return;
                    }
                    if (enabled)
                    {
                        key.SetValue(ValueName, "\"" + Application.ExecutablePath + "\"");
                    }
                    else
                    {
                        key.DeleteValue(ValueName, false);
                    }
                }
            }
            catch
            {
            }
        }
    }
}
