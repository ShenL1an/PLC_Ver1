using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PLC_test
{
    public partial class Form1
    {
        //檢查欄位是否填寫完整
        bool AllPropsNotEmpty(object obj)
        {
            return obj.GetType()
                .GetProperties()
                .Select(p => p.GetValue(obj)?.ToString()) //?是安全呼叫，如果getValue是null的話就不會ToString
                .All(val => !string.IsNullOrWhiteSpace(val)); //只要有任何一個屬性是null或空白就是false
        }

        //拿RadioButton選取到的值
        String GetCheckedRadioButton(GroupBox groupBox)
        {
            foreach (Control control in groupBox.Controls)
            {
                if (control is RadioButton radio && radio.Checked)
                {
                    return radio.Name; // 找到被選取的 RadioButton
                }
            }
            return "0"; // 沒有選取任何 RadioButton
        }

        //重設元件
        private void Reset()
        {
            client.Write("M4001", false); //抵達吸盤回到false
            client.Write("M4002", false); //抵達吸盤回到false
            client.Write("M4003", true); //吸盤完成動作先回到true

            client.Write("M1001", false); //運輸車都先待命false
            client.Write("M1002", false); //運輸車都先待命false

            client.Write("M1556", false); //板材也都先false，等使用者在送
            client.Write("M1557", false); //板材也都先false，等使用者在送

            client.Write("M1410", false); //吸盤到車吸料也先false
            client.Write("M1411", false); //吸盤到車吸料也先false

            ResetGroupControls(carStatus); //重設Group內元件的狀態
            ResetGroupControls(userInput); //重設Group內元件的狀態

            //Group內比較特別的抓出來弄
            labSucking.Visible = false;
            labFinish.Visible = false;
            labFinish.Text = "";
            userInput.Enabled = true;
            btnExecute.Enabled = false;

            //完成數量歸零(這個要釐清一些事情但暫定先這樣)
            count = 0;
        }

        //重設群組內元件
        private void ResetGroupControls(GroupBox group)
        {
            foreach (Control ctrl in group.Controls)
            {
                if (ctrl is TextBox textBox)
                {
                    textBox.Text = string.Empty;
                }
                else if (ctrl is ComboBox comboBox)
                {
                    comboBox.SelectedIndex = -1;
                }
                else if (ctrl is CheckBox checkBox)
                {
                    checkBox.Checked = false;
                }
                else if (ctrl is RadioButton radioButton)
                {
                    radioButton.Checked = false;
                }
                else if (ctrl is Label label)
                {
                    label.BackColor = default;
                }
                else if (ctrl is NumericUpDown numericUpDown)
                {
                    numericUpDown.Value = numericUpDown.Minimum;
                }
                else if (ctrl is DateTimePicker dateTimePicker)
                {
                    dateTimePicker.Value = DateTime.Now;
                }
                // 如果有巢狀群組，遞迴處理
                else if (ctrl is GroupBox nestedGroup)
                {
                    ResetGroupControls(nestedGroup);
                }
            }
        }

        //所有PLC的狀態
        private void getAllPLCData()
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

        //關閉時把PC使用中欄位改為false
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // 通知 PLC：不再使用中
            client.Write("M4000", false);

            // 呼叫基底類別邏輯（必要）
            base.OnFormClosing(e);
        }
    }
}
