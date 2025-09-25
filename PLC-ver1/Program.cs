using Microsoft.Extensions.Configuration;
using System.Configuration;

namespace PLC_ver1
{
    internal static class Program
    {
        public static IConfiguration Configuration;
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.            
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }

        public static class ConfigurationHelper
        {
            private static IConfigurationRoot config;

            static ConfigurationHelper()
            {
                var builder = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);

                config = builder.Build();
            }

            public static string GetConnectionString() =>
                config.GetConnectionString("DBConnectionString");

            public static string GetPLCIP() =>
                config["PLCSettings:Ip"];

            public static int GetPLCPort() =>
                int.Parse(config["PLCSettings:Port"]);

            public static int GetLoopInterval() =>
                int.Parse(config["PLCSettings:LoopInterval"]);

            public static int GetCurrentAction() =>
                int.Parse(config["PLCSettings:CurrentAction"]);

            public static string GetUserId() =>
                config["SystemSettings:UserId"];

            public static string GetCompId() =>
                config["SystemSettings:CompId"];

            public static string GetSiteId() =>
                config["SystemSettings:SiteId"];
            public static int GetErrorLoopInterval() =>
                int.Parse(config["PLCSettings:ErrorLoopInterval"]);
        }
    }
}