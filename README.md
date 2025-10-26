# 🗃️ DatabaseBackupService – README

---

## 📝 Overview
**DatabaseBackupService** is a Windows Service that performs automated backups of a SQL Server database at configurable intervals.  
Backup files are saved with timestamps, and all activities are logged.  
The service supports both **Windows Service mode** and **Console mode** for debugging, and includes **service dependencies** for reliable startup.

---

## ⚙️ Configuration (App.config)

<appSettings>
  <add key="ConnectionString" value="Server=YOUR_SERVER;Database=YOUR_DATABASE;Integrated Security=True;" />
  <add key="BackupFolder" value="C:\DatabaseBackups" />
  <add key="LogFolder" value="C:\DatabaseBackups\Logs" />
  <add key="BackupIntervalMinutes" value="60" />
</appSettings>

ConnectionString: SQL Server connection string.  
BackupFolder: Folder to store `.bak` files.  
LogFolder: Folder to store log files.  
BackupIntervalMinutes: Time between backups in minutes.

---

## 🚀 How to Run

### 🧩 Console Mode (Debugging)
1. Open the project in **Visual Studio**.  
2. Set **Output type** to *Console Application*.  
3. Press **F5** to run in Console mode.  
4. Observe logs in the console.  
5. Press **Enter** to stop the service.

---

### 🖥️ Windows Service Mode
1. Build the project to generate the `.exe` file.  
2. Open **Command Prompt** as Administrator.  
3. Install the service:
InstallUtil DatabaseBackupService.exe

4. Start the service from **Services.msc**.  

5. (Optional) Uninstall the service:
InstallUtil /u DatabaseBackupService.exe

---

## 🔧 Service Installer Configuration
- Service Name: DatabaseBackupService  
- Startup Type: Automatic  
- Dependencies:  
  - MSSQLSERVER (or named instance)  
  - RpcSs (Remote Procedure Call)  
  - EventLog

---

## 🧪 Testing Scenarios
- ✅ Successful Backup: Verify `.bak` files are created in **BackupFolder** and check log entries for success messages.  
- ❌ Connection Error: Use an invalid connection string and confirm error is logged with details.  
- 🔄 Service Recovery: Stop **SQL Server** service. Start **DatabaseBackupService** → should fail due to dependency. Restart SQL Server → service should start successfully.  
- 🧪 Debugging Mode: Run in **Console mode** and confirm logs appear in console output.

---

## 📄 Sample Log Output

[2025-10-26 07:00:00] Service Started.  
[2025-10-26 08:00:00] Database backup successful: C:\DatabaseBackups\Backup_20251026_080000.bak  
[2025-10-26 09:00:00] Error during backup: Network-related or instance-specific error occurred while establishing a connection to SQL Server.  
[2025-10-26 10:00:00] Service Stopped.

---

## 🧱 Requirements & Dependencies
- **.NET Framework:** 4.8 or later  
- **Language:** C#  
- **IDE:** Visual Studio 2019 or newer  
- **Permissions:** Requires Administrator privileges when running as a Windows Service  
- **Tools:** InstallUtil.exe for service installation

---

## 🧩 Project Structure
DatabaseBackupService/
│
├── DatabaseBackupService.csproj  
├── Program.cs  
├── BackupService.cs  
├── Logger.cs  
├── App.config  
└── README.md

---

## 🧰 Key Features
- Automated SQL Server database backups at configurable intervals  
- Saves backup files with timestamps  
- Logs all service activities  
- Supports Console and Windows Service mode  
- Handles service dependencies for reliable startup  
- Auto-creation of backup and log folders if not found

---

## 💡 Note
This project is my implementation of the **Database Backup Service** idea proposed in **Course 24** on [ProgrammingAdvices.com](https://programmingadvices.com).
