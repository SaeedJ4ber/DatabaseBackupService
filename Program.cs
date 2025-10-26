using System;
using System.ServiceProcess;
using System.Text;

namespace DatabaseBackupWinService
{
    static class Program
    {
        static void Main()
        {
            if (Environment.UserInteractive)
            {
                var service = new DatabaseBackupWinService();
                service.StartInConsole();

                Console.WriteLine("Service running in console mode. Press any key to stop...");
                Console.ReadKey();

                service.StopInConsole();
            }
            else
            {
                ServiceBase.Run(new DatabaseBackupWinService());
            }
        }
    }
}
