using System;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.ServiceProcess;
using System.Timers;

namespace DatabaseBackupWinService
{
    public partial class DatabaseBackupWinService : ServiceBase
    {
        private Timer _backupTimer;
        private string _connectionString;
        private string _backupFolder;
        private string _logFolder;
        private int _backupIntervalMinutes;
        private bool _isConsoleMode = false;

        public DatabaseBackupWinService()
        {
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
            LoadConfiguration();
            EnsureFoldersExist();
            InitializeTimer();
            LogInfo("Service Started.");
        }

        protected override void OnStop()
        {
            _backupTimer?.Stop();
            _backupTimer?.Dispose();
            LogInfo("Service Stopped.");
        }

        public void StartInConsole()
        {
            _isConsoleMode = true;
            OnStart(null);
        }

        public void StopInConsole()
        {
            OnStop();
        }

        private void LoadConfiguration()
        {
            _connectionString = ConfigurationManager.AppSettings["ConnectionString"];
            _backupFolder = ConfigurationManager.AppSettings["BackupFolder"];
            _logFolder = ConfigurationManager.AppSettings["LogFolder"];
            _backupIntervalMinutes = int.Parse(ConfigurationManager.AppSettings["BackupIntervalMinutes"]);
        }

        private void EnsureFoldersExist()
        {
            Directory.CreateDirectory(_backupFolder);
            Directory.CreateDirectory(_logFolder);
        }

        private void InitializeTimer()
        {
            _backupTimer = new Timer(_backupIntervalMinutes * 60 * 1000);
            _backupTimer.Elapsed += (s, e) => PerformBackup();
            _backupTimer.AutoReset = true;
            _backupTimer.Start();
        }

        private void PerformBackup()
        {
            try
            {
                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string backupFile = Path.Combine(_backupFolder, $"Backup_{timestamp}.bak");

                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string sql = $"BACKUP DATABASE [{conn.Database}] TO DISK = '{backupFile}' WITH INIT";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }

                LogInfo($"Database backup successful: {backupFile}");
            }
            catch (Exception ex)
            {
                LogError("Error during backup", ex);
            }
        }

        private void LogInfo(string message)
        {
            WriteLog("INFO", message);
        }

        private void LogError(string message, Exception ex)
        {
            WriteLog("ERROR", $"{message}: {ex.Message}");
        }

        private void WriteLog(string level, string message)
        {
            string logLine = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}";
            if (_isConsoleMode) Console.WriteLine(logLine);

            string logFile = Path.Combine(_logFolder, $"Log_{DateTime.Now:yyyyMMdd}.txt");
            using (StreamWriter writer = new StreamWriter(logFile, true))
            {
                writer.WriteLine(logLine);
            }
        }
    }
}
