using Ping9719.IoT;
using Ping9719.IoT.PLC;
using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;

namespace PLC_test
{
    public partial class Form1 : Form
    {
        #region --- 連線 ---
        public MitsubishiMcClient client = new MitsubishiMcClient(MitsubishiVersion.A_1E, "192.168.1.99", 4999, 3000);
        string car = "";
        string mat = "";
        bool arrive = false;
        public Form1()
        {
            InitializeComponent();
            IoTResult result = client.Open();
            if (result.IsSucceed)
            {
                Console.WriteLine("連線成功");
                //Reset();
                getAllPLCData();
                #region --- PC使用中 ---          
                client.Write("M4000", true);
                bool pcUsing = client.ReadBoolean("M4000").Value;
                if (pcUsing)
                {
                    labPcUsing.BackColor = Color.Green;
                }
                #endregion

                #region --- 設定timer ---
                ioTimer.Interval = 1000;         // 每秒讀一次
                ioTimer.Tick += PLCRead;    // 綁定事件
                ioTimer.Start();                 // 啟動 Timer
                #endregion
            }
            else
            {
                Console.WriteLine("連線失敗");
                Console.WriteLine(result.ErrorText.ToString());
            }

        }
        #endregion

        #region --- 執行按鈕 ---
        private void execute_Click(object sender, EventArgs e)
        {
            userInput.Enabled = false; //按執行後先把整個區域鎖起來避免使用者再輸入
            #region --- out和in的宣告 ---
            var outAddress = new
            {
                Row = outRow.Text,
                Column = outColumn.Text,
                Level = outLevel.Text
            };

            var inAddress = new
            {
                Row = inRow.Text,
                Column = inColumn.Text,
                Level = inLevel.Text
            };

            #endregion

            #region --- 寫 ---
            car = GetCheckedRadioButton(gbCar);
            mat = GetCheckedRadioButton(gbMat);
            //欄位全填才可以作用
            if (AllPropsNotEmpty(outAddress) && /*AllPropsNotEmpty(inAddress) &&*/ car != "0" && mat != "0")
            {
                //抓車
                if (car == "rabCar1") //指定車一做
                {
                    //設燈號
                    labCar1Active.BackColor = Color.Red;
                    labCar2Active.BackColor = default;

                    //寫資料
                    client.Write("D3011", int.Parse(outAddress.Row.Trim())); //列
                    client.Write("D3012", int.Parse(outAddress.Column.Trim())); //行
                    client.Write("D3013", int.Parse(outAddress.Level.Trim())); //層
                    client.Write("D930", int.Parse(mThickness.Text.Trim())); //板厚
                    client.Write("M1001", true); //車(一)啟動
                    //寫回上次取出
                    //client.Write("D3031", int.Parse(outAddress.Row.Trim()));
                    //client.Write("D3032", int.Parse(outAddress.Column.Trim()));
                    //client.Write("D3033", int.Parse(outAddress.Level.Trim()));
                    //抓板材
                    if (mat == "rabMat1") // 4*8
                    {
                        client.Write("M1556", true);
                    }
                    else if (mat == "rabMat2") // 5*10
                    {
                        client.Write("M1557", true);
                    }
                }
                else if (car == "rabCar2") //指定車二做
                {
                    //設燈號
                    labCar2Active.BackColor = Color.Red;
                    labCar1Active.BackColor = default;

                    //寫資料
                    client.Write("D3021", int.Parse(outAddress.Row.Trim())); //列
                    client.Write("D3022", int.Parse(outAddress.Column.Trim())); //行
                    client.Write("D3023", int.Parse(outAddress.Level.Trim())); //層
                    client.Write("D930", int.Parse(mThickness.Text.Trim())); //板厚
                    client.Write("M1002", true); //車(一)啟動
                    //寫回上次取出
                    //client.Write("D3041", int.Parse(outAddress.Row.Trim()));
                    //client.Write("D3042", int.Parse(outAddress.Column.Trim()));
                    //client.Write("D3043", int.Parse(outAddress.Level.Trim()));
                    if (mat == "rabMat1") // 4*8
                    {
                        client.Write("M1556", true);
                    }
                    else if (mat == "rabMat2") // 5*10
                    {
                        client.Write("M1557", true);
                    }
                }
            }
            else
            {
                MessageBox.Show("請確認所有必填欄位皆已填寫完整！", "欄位未填", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            #endregion

        }
        #endregion

        #region --- PLC讀取 ---
        public void PLCRead(object sender, EventArgs e)
        {
            //有連線上才讀
            if (client != null && client.IsConnected)
            {
                #region --- 有錯誤發生 ---
                bool error = client.ReadBoolean("M150").Value;
                if (error)
                {
                    labError.BackColor = Color.Red;
                    ioTimer.Stop(); //停止Timer
                    userInput.Enabled = false; //禁止使用者再輸入值到PLC
                    return;
                }
                else
                {
                    getAllPLCData(); //讀所有PLC的值放到UI上給使用者看
                    labError.BackColor = default;
                }
                #endregion

                #region --- 車是否抵達 ---
                //看車到定位了沒
                if (car == "rabCar1")
                {
                    arrive = client.ReadBoolean("M4001").Value;
                    //設燈號
                    if (arrive)
                    {
                        labCar1Arrive.BackColor = Color.Red;
                        labCar2Arrive.BackColor = default;
                        //之後若要不用"吸料"按鈕才開始吸料從這裡改
                        btnSuckerStart.Enabled = true; //車抵達了才開按鈕
                    }
                    else
                    {
                        btnSuckerStart.Enabled = false;
                    }
                }
                else if (car == "rabCar2")
                {
                    arrive = client.ReadBoolean("M4002").Value;
                    //設燈號
                    if (arrive)
                    {
                        labCar2Arrive.BackColor = Color.Red;
                        labCar1Arrive.BackColor = default;
                        //之後若要不用"吸料"按鈕才開始吸料從這裡改
                        btnSuckerStart.Enabled = true; //車抵達了才開按鈕
                    }
                    else
                    {
                        btnSuckerStart.Enabled = false;
                    }
                }
                #endregion

                #region --- 欄位讀取 ---
                //讀一些記憶欄位
                tbLastOut1Row.Text = client.Read<Int16>("D3031").Value.ToString();
                tbLastOut1Column.Text = client.Read<Int16>("D3032").Value.ToString();
                tbLastOut1Level.Text = client.Read<Int16>("D3033").Value.ToString();

                tbLastOut2Row.Text = client.Read<Int16>("D3041").Value.ToString();
                tbLastOut2Column.Text = client.Read<Int16>("D3042").Value.ToString();
                tbLastOut2Level.Text = client.Read<Int16>("D3043").Value.ToString();
                #endregion

            }
        }
        #endregion

        #region --- 讓TextBox只能輸入數字 ---
        private void input_OnlyNumberCheck(object sender, KeyPressEventArgs e)
        {
            // 允許控制鍵（例如刪除鍵）
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // 阻止非數字鍵輸入
            }
        }
        #endregion

        #region --- 把取出同步到存入(目前停用) ---
        /*private void textBox_Leave(object sender, EventArgs e)
        {
            TextBox sourceTextBox = sender as TextBox;
            if (sourceTextBox.Name == "outRow")
            {
                inRow.Text = sourceTextBox.Text.ToString();
            }
            else if (sourceTextBox.Name == "outColumn")
            {
                inColumn.Text = sourceTextBox.Text.ToString();
            }
            else if (sourceTextBox.Name == "outLevel")
            {
                inLevel.Text = sourceTextBox.Text.ToString();
            }
        }*/
        #endregion

        #region --- 吸盤 ---
        private void btnSuckerStart_Click(object sender, EventArgs e)
        {
            //判斷現在是哪台車在運作
            if (car == "rabCar1")
            {
                client.Write("M1410", true); //寫值到相對的地方
            }
            else if (car == "rabCar2")
            {
                client.Write("M1411", true); //寫值到相對的地方
            }

            //讓隱藏的元件顯現
            labFinish.Visible = true;
            labSucking.Visible = true;
            client.Write("M4003", false); //把"吸盤完成一次動作"欄位先變成0
            //設定吸盤timer的資訊並開啟
            suckerTimer.Interval = 2500;
            suckerTimer.Tick += SuckerTimer_Tick;
            suckerTimer.Start();
        }
        #endregion

        #region --- 吸盤監聽 ---
        int count = 0; //吸盤完成數量
        int target = 5; //先假設目標要5個(這之後會從調撥單來)
        private void SuckerTimer_Tick(object sender, EventArgs e)
        {
            bool finishOnce = client.ReadBoolean("M4003").Value; //監聽"吸盤完成一次動作"的欄位
            if (finishOnce)
            {
                count++; //完成數量加一
                labFinish.Text = "已完成:   " + count + "片";
                client.Write("M4003", false); //把"吸盤完成一次動作"欄位變為0(代表又在作業中)(這部分要確認要不要我們改)
                if (count == target) //當吸完目標數量
                {
                    MessageBox.Show("吸盤作業已完成，總共" + count + "片");
                    suckerTimer.Stop(); //停止吸盤Timer
                    Reset(); //重置一些元件和PLC欄位的位置值(PLC的部分也要確認)
                }
            }
        }
        #endregion



        //測試完要刪掉
        private void btnTest1_Click(object sender, EventArgs e)
        {
            if (car == "rabCar1")
            {
                client.Write("M4001", true);
                labCar1Arrive.BackColor = Color.Red;
            }
            else if (car == "rabCar2")
            {
                client.Write("M4002", true);
                labCar2Arrive.BackColor = Color.Red;
            }
        }

        //測試完要刪掉
        private void btnTest2_Click(object sender, EventArgs e)
        {
            client.Write("M4003", true);
        }

        #region --- 確認按鈕事件 ---
        private void btnConfirm_Click(object sender, EventArgs e)
        {
            // 明細訊息
            string resultMsg = "";
            resultMsg += "取出列:    " + outRow.Text.ToString() + "\n";
            resultMsg += "取出行:    " + outColumn.Text.ToString() + "\n";
            resultMsg += "取出層:    " + outLevel.Text.ToString() + "\n";
            resultMsg += "啟用車輛:    " + (GetCheckedRadioButton(gbCar).ToString() == "rabCar1" ? "車(一)" : "車(二)") + "\n";
            resultMsg += "板材尺寸:    " + (GetCheckedRadioButton(gbMat).ToString() == "rabMat1" ? "4*8" : "5*10") + "\n";
            resultMsg += "板厚:    " + mThickness.Text.ToString() + "\n";
            // 防呆確認對話框
            DialogResult result = MessageBox.Show(
                resultMsg + "確認後將啟用執行按鈕。",
                "操作確認",
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.OK)
            {
                btnExecute.Enabled = true; // 啟用執行按鈕
            }
            else
            {
                MessageBox.Show("取消操作，請重新確認", "取消", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        #endregion
       
    }
}
