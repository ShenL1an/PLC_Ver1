using Microsoft.Extensions.Configuration;
using System.Configuration;

namespace PLC_test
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

            // 讀取 appsettings.json 設定檔
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory()) // 確保正確路徑
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);

            Configuration = builder.Build();
            ApplicationConfiguration.Initialize();

            // 建立兩個表單
            Form1 form1 = new Form1();
            Form2 form2 = new Form2();

            // 顯示 Form2
            form2.Show();

            // 啟動應用程式，以 Form1 為主表單
            Application.Run(form1);
        }
    }
}