using Ping9719.IoT.PLC;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PLC_test
{
    public partial class Form2 : Form
    {
        public MitsubishiMcClient client = new MitsubishiMcClient(MitsubishiVersion.A_1E, "192.168.1.99", 4999, 3000);
        public Form2()
        {
            InitializeComponent();
            client.Open();
        }

        private void btn_Read_Click(object sender, EventArgs e)
        {
            string result = "";
            result += "取出列(一):    " + client.ReadInt16("D3011").Value.ToString() + "\r\n";
            result += "取出行(一):    " + client.ReadInt16("D3012").Value.ToString() + "\r\n";
            result += "取出層(一):    " + client.ReadInt16("D3013").Value.ToString() + "\r\n";

            result += "存入列(一):    " + client.ReadInt16("D3015").Value.ToString() + "\r\n";
            result += "存入行(一):    " + client.ReadInt16("D3016").Value.ToString() + "\r\n";
            result += "存入層(一):    " + client.ReadInt16("D3017").Value.ToString() + "\r\n";

            result += "取出列(二):    " + client.ReadInt16("D3021").Value.ToString() + "\r\n";
            result += "取出行(二):    " + client.ReadInt16("D3022").Value.ToString() + "\r\n";
            result += "取出層(二):    " + client.ReadInt16("D3023").Value.ToString() + "\r\n";

            result += "存入列(二):    " + client.ReadInt16("D3025").Value.ToString() + "\r\n";
            result += "存入行(二):    " + client.ReadInt16("D3026").Value.ToString() + "\r\n";
            result += "存入層(二):    " + client.ReadInt16("D3027").Value.ToString() + "\r\n";

            result += "板厚:    " + client.ReadInt16("D930").Value.ToString() + "\r\n";

            result += "異常:    " + (client.ReadBoolean("M150").Value ? "異常中" : "沒有異常") + "\r\n";

            result += "運輸車(一):    " + (client.ReadBoolean("M1001").Value ? "啟用" : "關閉") + "\r\n";
            result += "運輸車(二):    " + (client.ReadBoolean("M1002").Value ? "啟用" : "關閉") + "\r\n";

            result += "吸盤到車(一)吸料中:    " + (client.ReadBoolean("M1410").Value ? "到車(一)吸料中" : "無") + "\r\n";
            result += "吸盤到車(二)吸料中:    " + (client.ReadBoolean("M1411").Value ? "到車(二)吸料中" : "無") + "\r\n";

            result += "板材4*8:    " + (client.ReadBoolean("M1556").Value ? "4*8啟用中" : "無") + "\r\n";
            result += "板材5*10:    " + (client.ReadBoolean("M1557").Value ? "5*10啟用中" : "無") + "\r\n";

            result += "PC使用中:    " + (client.ReadBoolean("M4000").Value ? "PC使用中" : "無  ") + "\r\n";

            result += "車(一)到達:    " + (client.ReadBoolean("M4001").Value ? "車(一)抵達吸盤位置" : "無") + "\r\n";
            result += "車(二)到達:    " + (client.ReadBoolean("M4002").Value ? "車(二)抵達吸盤位置" : "無") + "\r\n";

            result += "吸盤完成一次動作:    " + (client.ReadBoolean("M4003").Value ? "已完成該次動作" : "無") + "\r\n";

            tbShow.Text = result;
        }
    }
}
