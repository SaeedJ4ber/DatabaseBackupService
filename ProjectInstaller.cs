using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration.Install;
using System.Linq;
using System.ServiceProcess;
using System.Threading.Tasks;

namespace DatabaseBackupWinService
{
    [RunInstaller(true)]
    public partial class ProjectInstaller: Installer
    {

        private ServiceProcessInstaller serviceProcessInstaller;
        private ServiceInstaller serviceInstaller;

        public ProjectInstaller()
        {
            InitializeComponent();

            serviceProcessInstaller = new ServiceProcessInstaller
            {
                Account = ServiceAccount.LocalSystem
            };

            serviceInstaller = new ServiceInstaller
            {
                ServiceName = "DatabaseBackupWinService",
                DisplayName = "Certain SQL Server Database Backup Service",
                StartType = ServiceStartMode.Manual,

                 ServicesDependedOn = new string[]
                {
                "MSSQLSERVER",
                "RpcSs",
                "EventLog"
                }
            }; 

           

            Installers.Add(serviceProcessInstaller);
            Installers.Add(serviceInstaller);
        }
    }
}
