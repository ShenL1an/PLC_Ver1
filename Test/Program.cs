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
            MitsubishiMcClient client = new MitsubishiMcClient(MitsubishiVersion.A_1E, "192.168.1.99", 4999, 3000);

            IoTResult result = client.Open();
            if (result.IsSucceed)
            {
                Console.WriteLine("連線成功");
                //client.Read<Int16>("D2000");//读
                Console.WriteLine(client.Read<Int16>("M1001").Value); //值用Int16讀
                Console.WriteLine(client.ReadBoolean("M1001").Value); //IO用bool讀
                Console.WriteLine(client.ReadBoolean("M1002").Value); //IO用bool讀
                Console.WriteLine(client.ReadBoolean("M1556").Value); //IO用bool讀
                Console.WriteLine(client.ReadBoolean("M1557").Value); //IO用bool讀
                Console.WriteLine(client.ReadBoolean("M1411").Value); //IO用bool讀
                Console.WriteLine(client.ReadBoolean("M4000").Value); //IO用bool讀
            }
            else
            {
                Console.WriteLine("連線失敗");
                Console.WriteLine(result.ErrorText.ToString());
            }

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