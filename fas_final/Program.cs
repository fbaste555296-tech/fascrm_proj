using System;
using System.Threading;
using System.Windows.Forms;
using fas_final.Forms;
using fas_final.Models;
using fas_final.Services;
using System.Diagnostics;
using System.IO;
using System.Net.Sockets;

namespace fas_final
{
    internal static class Program
    {
        private static Process _apiProcess;

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += OnThreadException;
            AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;
            Application.ApplicationExit += (s, e) => StopApiProcess();
            AppDomain.CurrentDomain.ProcessExit += (s, e) => StopApiProcess();
            EnsureApiProcessStarted();
            try
            {
                while (true)
                {
                    using (var login = new LoginForm())
                    {
                        if (login.ShowDialog() != DialogResult.OK)
                            break;
                    }

                    bool signOutRequested = false;
                    using (var main = new MainDashboardForm())
                    {
                        Application.Run(main);
                        signOutRequested = main.IsSigningOut;
                    }

                    if (!signOutRequested)
                        break;
                }
            }
            finally
            {
                StopApiProcess();
            }
        }

        private static void OnThreadException(object sender, ThreadExceptionEventArgs e)
        {
            HandleGlobalException(e?.Exception);
        }

        private static void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            HandleGlobalException(e?.ExceptionObject as Exception);
        }

        private static void HandleGlobalException(Exception ex)
        {
            if (ex == null) return;
            try
            {
                string actor = SessionContext.CurrentAccount?.Username ?? "system";
                string tenant = SessionContext.CurrentAccount?.TenantName ?? "MasterCrm";
                DatabaseService.LogSystemActivitySync(actor, tenant, "Application Error", ex.GetType().Name + ": " + ex.Message);
            }
            catch { }

            try
            {
                MessageBox.Show(
                    "An unexpected issue occurred while processing your request:\n\n" + ex.Message +
                    "\n\nThe error has been logged safely. You may continue working.",
                    "FAS CRM Notice",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch { }
        }

        private static void StopApiProcess()
        {
            try
            {
                if (_apiProcess != null)
                {
                    if (!_apiProcess.HasExited)
                    {
                        _apiProcess.Kill();
                        _apiProcess.WaitForExit(1000);
                    }
                    _apiProcess.Dispose();
                    _apiProcess = null;
                }
            }
            catch { }

            try
            {
                foreach (var proc in Process.GetProcessesByName("fas_final.API"))
                {
                    try
                    {
                        if (!proc.HasExited)
                        {
                            proc.Kill();
                            proc.WaitForExit(1000);
                        }
                        proc.Dispose();
                    }
                    catch { }
                }
            }
            catch { }
        }

        private static void EnsureApiProcessStarted()
        {
            try
            {
                using (var client = new TcpClient())
                {
                    var attempt = client.BeginConnect("127.0.0.1", 5015, null, null);
                    if (attempt.AsyncWaitHandle.WaitOne(300) && client.Connected) return;
                }
                var apiDirectory = Path.GetFullPath(Path.Combine(Application.StartupPath, "..", "..", "..", "Runtime", "fas_final.API", "Debug", "net10.0"));
                var apiExecutable = Path.Combine(apiDirectory, "fas_final.API.exe");
                if (!File.Exists(apiExecutable)) return;
                var startInfo = new ProcessStartInfo { FileName = apiExecutable, Arguments = "--urls http://localhost:5015", WorkingDirectory = apiDirectory, UseShellExecute = false, CreateNoWindow = true, WindowStyle = ProcessWindowStyle.Hidden };
                startInfo.EnvironmentVariables["ASPNETCORE_ENVIRONMENT"] = "Development";
                _apiProcess = Process.Start(startInfo);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Could not start the Aircon Service API: " + ex.Message);
            }
        }
    }
}
