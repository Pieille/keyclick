using System;
using System.IO;

namespace KeyClick
{
    internal static class Settings
    {
        private static string GetFolder()
        {
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            return Path.Combine(appData, "KeyClick");
        }

        private static string GetFilePath()
        {
            return Path.Combine(GetFolder(), "settings.txt");
        }

        public static string LoadSoundPath()
        {
            try
            {
                if (!File.Exists(GetFilePath()))
                {
                    return null;
                }

                foreach (string line in File.ReadAllLines(GetFilePath()))
                {
                    if (line.StartsWith("SoundPath=", StringComparison.OrdinalIgnoreCase))
                    {
                        string value = line.Substring("SoundPath=".Length);
                        return value.Length > 0 ? value : null;
                    }
                }
            }
            catch (Exception)
            {
            }

            return null;
        }

        public static void SaveSoundPath(string path)
        {
            try
            {
                Directory.CreateDirectory(GetFolder());
                string safePath = path == null ? string.Empty : path;
                File.WriteAllText(GetFilePath(), "SoundPath=" + safePath + Environment.NewLine);
            }
            catch (Exception)
            {
            }
        }

        public static bool GetStartWithWindows()
        {
            using (Microsoft.Win32.RegistryKey key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(RunKeyName()))
            {
                return key != null && key.GetValue("KeyClick") != null;
            }
        }

        public static void SetStartWithWindows(bool enabled)
        {
            using (Microsoft.Win32.RegistryKey key = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(RunKeyName()))
            {
                if (enabled)
                {
                    key.SetValue("KeyClick", "\"" + ApplicationPath() + "\"");
                }
                else if (key.GetValue("KeyClick") != null)
                {
                    key.DeleteValue("KeyClick");
                }
            }
        }

        private static string RunKeyName()
        {
            return "Software\\Microsoft\\Windows\\CurrentVersion\\Run";
        }

        private static string ApplicationPath()
        {
            return System.Reflection.Assembly.GetExecutingAssembly().Location;
        }
    }
}
