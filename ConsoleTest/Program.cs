using Ping9719.IoT;
using Ping9719.IoT.Algorithm;
using Ping9719.IoT.Common;
using Ping9719.IoT.Communication;
using Ping9719.IoT.Device.Fct;
using Ping9719.IoT.Device.Rfid;
using Ping9719.IoT.Modbus;
using Ping9719.IoT.PLC;
using System.Text;

namespace ConsoleTest
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MitsubishiMcClient client = new MitsubishiMcClient(MitsubishiVersion.A_1E,"192.168.1.50",4997, 3000);

            IoTResult result = client.Open();
            if (result.IsSucceed)
            {
                Console.WriteLine("連線成功");
                client.Write("M4000", false);
                var test = client.Read<bool>("M4000");

                Console.WriteLine(test.Value);
                Console.WriteLine("XXXXXX");

                client.Write("M4000", true);
                var test2 = client.Read<bool>("M4000");

                Console.WriteLine(test2.Value);

                client.Close();
                //      client.Read<Int16>("D930").Value.ToString();//读
                //Console.WriteLine(client.Read<Int16>("M1001").Value);
                // client.Write("M1001", false);

            }
            else
            {
                Console.WriteLine("連線失敗");

                //client.Read<Int16>("D2000");//读

                /*client.Write("M1001", false);//写
                client.Write("M1002", true);//写
                client.Write("M1556", true);//写
                client.Write("M1557", true);//写
                client.Write("M1411", true);//写
                client.Write("M4000", true);//写*/
            }
        }
    }
}