using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PLC_ver1
{
    public partial class MainForm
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
        string GetCheckedRadioButton(GroupBox groupBox)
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
            client.Write("M1556", false); //板材也都先false，等使用者在送
            client.Write("M1557", false); //板材也都先false，等使用者在送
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
