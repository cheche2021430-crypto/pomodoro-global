using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace PomodoroGlobal
{
    internal static class Program
    {
        [DllImport("user32.dll")]
        private static extern bool SetProcessDPIAware();

        [STAThread]
        private static void Main(string[] args)
        {
            try
            {
                SetProcessDPIAware();
            }
            catch
            {
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            if (args != null && args.Length > 0 && string.Equals(args[0], "--preview-popup", StringComparison.OrdinalIgnoreCase))
            {
                AppSettings preview = SettingsStore.Load();
                Loc.Set(preview.Language);
                Application.Run(new PopupForm(true, preview.FocusMinutes, delegate { }, delegate { }, false));
                return;
            }

            bool createdNew;
            using (Mutex mutex = new Mutex(true, "Local\\PomodoroGlobalApp", out createdNew))
            {
                if (!createdNew)
                {
                    try
                    {
                        using (EventWaitHandle showEvent = EventWaitHandle.OpenExisting("Local\\PomodoroGlobalShow"))
                        {
                            showEvent.Set();
                        }
                    }
                    catch
                    {
                    }
                    return;
                }

                using (EventWaitHandle showEvent = new EventWaitHandle(false, EventResetMode.AutoReset, "Local\\PomodoroGlobalShow"))
                {
                    TimerForm form = new TimerForm();
                    Thread thread = new Thread(delegate()
                    {
                        while (true)
                        {
                            showEvent.WaitOne();
                            if (form.IsDisposed)
                            {
                                break;
                            }
                            try
                            {
                                form.BeginInvoke(new MethodInvoker(form.ShowFromTray));
                            }
                            catch
                            {
                                break;
                            }
                        }
                    });
                    thread.IsBackground = true;
                    thread.Start();
                    Application.Run(form);
                }
            }
        }
    }
}
