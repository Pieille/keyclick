using System;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace KeyClick
{
    internal class TrayContext : ApplicationContext
    {
        private readonly NotifyIcon trayIcon;
        private readonly KeyboardHook hook = new KeyboardHook();
        private readonly KeySound sound = new KeySound();
        private readonly ToolStripMenuItem enabledItem;
        private readonly ToolStripMenuItem startWithWindowsItem;

        private bool enabled = true;
        private bool playDefault = true;

        public TrayContext()
        {
            ContextMenuStrip menu = new ContextMenuStrip();

            enabledItem = new ToolStripMenuItem("Enabled");
            enabledItem.Checked = true;
            enabledItem.Click += delegate { ToggleEnabled(); };
            menu.Items.Add(enabledItem);

            menu.Items.Add(new ToolStripSeparator());

            ToolStripMenuItem chooseSoundItem = new ToolStripMenuItem("Choose sound (.wav)...");
            chooseSoundItem.Click += delegate { ChooseSound(); };
            menu.Items.Add(chooseSoundItem);

            ToolStripMenuItem defaultSoundItem = new ToolStripMenuItem("Use default typewriter sound");
            defaultSoundItem.Click += delegate { UseDefaultSound(); };
            menu.Items.Add(defaultSoundItem);

            menu.Items.Add(new ToolStripSeparator());

            startWithWindowsItem = new ToolStripMenuItem("Start with Windows");
            startWithWindowsItem.Checked = Settings.GetStartWithWindows();
            startWithWindowsItem.Click += delegate { ToggleStartWithWindows(); };
            menu.Items.Add(startWithWindowsItem);

            menu.Items.Add(new ToolStripSeparator());

            ToolStripMenuItem exitItem = new ToolStripMenuItem("Exit");
            exitItem.Click += delegate { ExitApp(); };
            menu.Items.Add(exitItem);

            trayIcon = new NotifyIcon();
            trayIcon.Icon = System.Drawing.SystemIcons.Application;
            trayIcon.Text = "Key Click - typing sounds";
            trayIcon.ContextMenuStrip = menu;
            trayIcon.Visible = true;
            trayIcon.DoubleClick += delegate { ToggleEnabled(); };

            string savedPath = Settings.LoadSoundPath();
            if (savedPath != null && File.Exists(savedPath))
            {
                try
                {
                    sound.LoadFile(savedPath);
                    playDefault = false;
                }
                catch (Exception)
                {
                    LoadDefaultSound();
                }
            }
            else
            {
                LoadDefaultSound();
            }

            hook.KeyPressed += delegate { sound.Play(); };
            hook.Install();
        }

        private void LoadDefaultSound()
        {
            Assembly assembly = Assembly.GetExecutingAssembly();
            using (Stream stream = assembly.GetManifestResourceStream("KeyClick.typewriter.wav"))
            {
                if (stream != null)
                {
                    sound.LoadStream(stream);
                }
            }

            playDefault = true;
        }

        private void ToggleEnabled()
        {
            enabled = !enabled;
            enabledItem.Checked = enabled;
            trayIcon.Text = enabled ? "Key Click - typing sounds (on)" : "Key Click - typing sounds (off)";

            if (enabled)
            {
                hook.Install();
            }
            else
            {
                hook.Dispose();
            }
        }

        private void ChooseSound()
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Choose a key click sound";
                dialog.Filter = "WAV files (*.wav)|*.wav|All files (*.*)|*.*";
                dialog.CheckFileExists = true;

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        sound.LoadFile(dialog.FileName);
                        playDefault = false;
                        Settings.SaveSoundPath(dialog.FileName);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Could not load that file: " + ex.Message,
                            "Key Click", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
        }

        private void UseDefaultSound()
        {
            LoadDefaultSound();
            Settings.SaveSoundPath(null);
        }

        private void ToggleStartWithWindows()
        {
            bool newValue = !Settings.GetStartWithWindows();
            try
            {
                Settings.SetStartWithWindows(newValue);
                startWithWindowsItem.Checked = newValue;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not update the startup setting: " + ex.Message,
                    "Key Click", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ExitApp()
        {
            hook.Dispose();
            sound.Dispose();
            trayIcon.Visible = false;
            trayIcon.Dispose();
            Application.Exit();
        }
    }
}
