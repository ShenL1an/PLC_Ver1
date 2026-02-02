using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static PLC_ver1.Program;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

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

        //所有PLC的狀態
        private void getAllPLCData()
        {
            var result = new StringBuilder();
            var carOneAdrs = MappingManager.carConfigs["car1"];
            var carTwoAdrs = MappingManager.carConfigs["car2"];
            var suckerAdrs = MappingManager.suckerConfig;
            result.AppendLine("取出列(一):    " + client.ReadInt16(carOneAdrs.aisleAddress_Out).Value.ToString());
            result.AppendLine("取出行(一):    " + client.ReadInt16(carOneAdrs.bayAddress_Out).Value.ToString());
            result.AppendLine("取出層(一):    " + client.ReadInt16(carOneAdrs.levelAddress_Out).Value.ToString());

            result.AppendLine("存入列(一):    " + client.ReadInt16(carOneAdrs.aisleAddress_In_R).Value.ToString());
            result.AppendLine("存入行(一):    " + client.ReadInt16(carOneAdrs.bayAddress_In_R).Value.ToString());
            result.AppendLine("存入層(一):    " + client.ReadInt16(carOneAdrs.levelAddress_In_R).Value.ToString());

            result.AppendLine("取出列(二):    " + client.ReadInt16(carTwoAdrs.aisleAddress_Out).Value.ToString());
            result.AppendLine("取出行(二):    " + client.ReadInt16(carTwoAdrs.bayAddress_Out).Value.ToString());
            result.AppendLine("取出層(二):    " + client.ReadInt16(carTwoAdrs.levelAddress_Out).Value.ToString());

            result.AppendLine("存入列(二):    " + client.ReadInt16(carTwoAdrs.aisleAddress_In_R).Value.ToString());
            result.AppendLine("存入行(二):    " + client.ReadInt16(carTwoAdrs.bayAddress_In_R).Value.ToString());
            result.AppendLine("存入層(二):    " + client.ReadInt16(carTwoAdrs.levelAddress_In_R).Value.ToString());

            result.AppendLine("板厚:    " + client.ReadInt16("D930").Value.ToString());

            result.AppendLine("異常:    " + (client.ReadBoolean("M150").Value ? "異常中" : "沒有異常"));

            result.AppendLine("運輸車(一):    " + (client.ReadBoolean(carOneAdrs.carActive).Value ? "啟用" : "關閉"));
            result.AppendLine("運輸車(二):    " + (client.ReadBoolean(carTwoAdrs.carActive).Value ? "啟用" : "關閉"));

            result.AppendLine("吸盤到車(一)吸料中:    " + (client.ReadBoolean(suckerAdrs.oneToThree).Value ? "到車(一)吸料中" : "無"));
            result.AppendLine("吸盤到車(二)吸料中:    " + (client.ReadBoolean(suckerAdrs.twoToThree).Value ? "到車(二)吸料中" : "無"));

            result.AppendLine("運輸車(一):    " + (client.ReadBoolean(carOneAdrs.carWorking).Value ? "動作中" : "閒置中"));
            result.AppendLine("運輸車(二):    " + (client.ReadBoolean(carTwoAdrs.carWorking).Value ? "動作中" : "閒置中"));

            result.AppendLine("板材4*8:    " + (client.ReadBoolean("M1556").Value ? "4*8啟用中" : "無"));
            result.AppendLine("板材5*10:    " + (client.ReadBoolean("M1557").Value ? "5*10啟用中" : "無"));

            result.AppendLine("PC使用中:    " + (client.ReadBoolean("M4000").Value ? "PC使用中" : "無  "));
            result.AppendLine("現場人員操作中:    " + (client.ReadBoolean("M4013").Value ? "現場使用中" : "無"));

            result.AppendLine("車(一)到達:    " + (client.ReadBoolean(carOneAdrs.carArriveMid).Value ? "車(一)抵達吸盤位置" : "無"));
            result.AppendLine("車(二)到達:    " + (client.ReadBoolean(carTwoAdrs.carArriveMid).Value ? "車(二)抵達吸盤位置" : "無"));

            result.AppendLine("車(一)有無棧板:    " + (client.ReadBoolean(carOneAdrs.havePlate).Value ? "有" : "無"));
            result.AppendLine("車(二)有無棧板:    " + (client.ReadBoolean(carTwoAdrs.havePlate).Value ? "無" : "無"));

            result.AppendLine("車(一)在後定位:    " + (client.ReadBoolean(carOneAdrs.carArriveBack).Value ? "是" : "否"));
            result.AppendLine("車(二)在後定位:    " + (client.ReadBoolean(carTwoAdrs.carArriveBack).Value ? "是" : "否"));
            result.AppendLine("車(一)在前定位:    " + (client.ReadBoolean(carOneAdrs.carArriveFront).Value ? "是" : "否"));
            result.AppendLine("車(二)在前定位:    " + (client.ReadBoolean(carTwoAdrs.carArriveFront).Value ? "是" : "否"));

            result.AppendLine("吸盤完成一次動作:    " + (client.ReadBoolean(suckerAdrs.finishOnce).Value ? "已完成該次動作" : "無"));
            result.AppendLine("主流程的Timer:   " + (ioTimer.Enabled ? "啟動中" : "關閉中"));
            result.AppendLine("吸盤流程的Timer:   " + (suckerTimer.Enabled ? "啟動中" : "關閉中"));
            result.AppendLine("讀取錯誤的Timer:   " + (errorTimer.Enabled ? "啟動中" : "關閉中"));

            tbShow.Text = result.ToString();
        }

        //關閉時把PC使用中欄位改為false
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // 通知 PLC：不再使用中
            client.Write("M4000", false);

            // 呼叫基底類別邏輯（必要）
            base.OnFormClosing(e);
        }

        // 現場人員操作中時的處理
        private void HandleOnSiteActioning()
        {
            ResetCustomFlag(); // 重置flag (觀望一下)

            string updateSql = @"
                    UPDATE WCS_PLC_Status
                    SET plcstatue = @plcstatue
                    WHERE compid = @compid AND siteid = @siteid AND plcstatue != 'HW'";

            using (SqlCommand updateCmd = new SqlCommand(updateSql, conn))
            {
                updateCmd.Parameters.AddWithValue("@plcstatue", "HW");
                updateCmd.Parameters.AddWithValue("@compid", compid);
                updateCmd.Parameters.AddWithValue("@siteid", siteid);
                updateCmd.ExecuteNonQuery();
            }
            // 接著更新 WCS_Task 全部欄位
            string updateTaskSql = "UPDATE WCS_Task SET plcstatus = 1, PLCstart = '', dstatus = '1' where PLCstart != ''";
            using (SqlCommand cmd = new SqlCommand(updateTaskSql, conn))
            {
                cmd.ExecuteNonQuery();
            }
        }
        //錯誤發生時的處理
        private void HandlePlcError(Dictionary<string, string> errorList)
        {
            // 先停下Timer避免重複讀取導致錯誤
            ioTimer.Stop();
            suckerTimer.Stop();
            ResetCustomFlag(); // 重置flag

            //PC使用中off掉
            client.Write("M4000", false);

            // 設定 PLC 動作為 0
            plcAction = 0;

            // 串接所有錯誤點位，用逗號隔開
            string er_code = string.Join(",", errorList.Keys);

            // 串接所有錯誤訊息
            string er_msg = string.Join("\n", errorList.Values);

            // 檢查目前是否為錯誤狀態(避免重複寫Log跟頻繁呼叫DB)
            string checkSql = "SELECT plcstatue FROM WCS_PLC_Status WHERE plcstatue != 'E' AND compid = @compid AND siteid = @siteid";
            using (SqlCommand checkCmd = new SqlCommand(checkSql, conn))
            {
                checkCmd.Parameters.AddWithValue("@compid", compid);
                checkCmd.Parameters.AddWithValue("@siteid", siteid);
                var result = checkCmd.ExecuteScalar();

                // 若目前狀態不為 'E' 才需要動作
                if (result != null)
                {
                    // 發生錯誤時要寫log
                    log.WriteWCSLog(_taskInfo, conn, "錯誤", er_msg);

                    string sql = @"
                    UPDATE WCS_PLC_Status
                    SET plcstatue = @plcstatue,
                        er_code = @er_code
                    WHERE compid = @compid and siteid = @siteid"; // 加條件 if needed

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@plcstatue", "E");
                        cmd.Parameters.AddWithValue("@er_code", er_code);
                        cmd.Parameters.AddWithValue("@compid", compid);
                        cmd.Parameters.AddWithValue("@siteid", siteid);

                        cmd.ExecuteNonQuery();
                    }
                }
            }

            // 先找出目前 WCS_Task 中 dstatus = 2 的項目
            string select3Sql = "SELECT wcstono, wcstosno FROM WCS_Task WHERE dstatus = '2'";
            var list = new List<(string no, string sno)>();

            using (var cmd = new SqlCommand(select3Sql, conn))
            using (var reader = cmd.ExecuteReader()) //Reader會一次讀一行
            {
                while (reader.Read())
                {
                    list.Add((reader["wcstono"].ToString(), reader["wcstosno"].ToString()));
                }
            }

            // 接著更新 WCS_Task 全部欄位
            string updateTaskSql = "UPDATE WCS_Task SET plcstatus = 1, PLCstart = 'N', dstatus = '1'";
            using (SqlCommand cmd = new SqlCommand(updateTaskSql, conn))
            {
                cmd.ExecuteNonQuery();
            }

            // 再回去更新 WCS_TransOrder_d
            foreach (var (no, sno) in list)
            {
                string updateTransSql = @"
                    UPDATE WCS_TransOrder_d 
                    SET dstatus = 1 
                    WHERE wcsmno = @wcstono AND wcssno = @wcstosno";

                using (var updateCmd = new SqlCommand(updateTransSql, conn))
                {
                    updateCmd.Parameters.AddWithValue("@wcstono", no);
                    updateCmd.Parameters.AddWithValue("@wcstosno", sno);
                    updateCmd.ExecuteNonQuery();
                }

                //call sp FNWcs_WcsMStatus來依身檔更新頭檔資訊
                using (SqlCommand cmd = new SqlCommand("FNWcs_WcsMStatus", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@compid", compid);
                    cmd.Parameters.AddWithValue("@siteid", siteid);
                    cmd.Parameters.AddWithValue("@wcsmno", no);

                    cmd.ExecuteNonQuery(); // 因為 SP 是處理型，不需要結果回傳
                }
            }
            //MessageBox.Show("PLC讀取到異常!!!" + er_msg);
        }

        //沒有異常的前置處理(有錯誤要寫回沒錯誤的狀態)
        private void HandlePlcNormal_Start()
        {

            // 檢查目前是否為異常狀態
            string checkSql = "SELECT plcstatue FROM WCS_PLC_Status WHERE plcstatue = 'E'";
            using (SqlCommand checkCmd = new SqlCommand(checkSql, conn))
            {
                var result = checkCmd.ExecuteScalar();

                // 若目前為 'E' 才需要更新為 ''
                if (result != null)
                {
                    string updateSql = @"
                        UPDATE WCS_PLC_Status
                        SET plcstatue = @plcstatue,
                            er_code = @er_code";

                    using (SqlCommand updateCmd = new SqlCommand(updateSql, conn))
                    {
                        updateCmd.Parameters.AddWithValue("@plcstatue", "");
                        updateCmd.Parameters.AddWithValue("@er_code", "");
                        updateCmd.ExecuteNonQuery();
                    }
                }
            }
            // 檢查目前是否為人機操作狀態
            string checkSql2 = "SELECT plcstatue FROM WCS_PLC_Status WHERE plcstatue = 'HW'";
            using (SqlCommand checkCmd = new SqlCommand(checkSql2, conn))
            {
                var result = checkCmd.ExecuteScalar();

                // 若目前為 'HW' 才需要更新為 ''
                if (result != null)
                {
                    string updateSql = @"
                        UPDATE WCS_PLC_Status
                        SET plcstatue = @plcstatue";

                    using (SqlCommand updateCmd = new SqlCommand(updateSql, conn))
                    {
                        updateCmd.Parameters.AddWithValue("@plcstatue", "");
                        updateCmd.ExecuteNonQuery();
                    }
                }
            }
        }

        public bool taskRunningM = false;
        public bool taskRunningA = false;
        public int count = 0;
        //沒有異常時的處理
        private void HandlePlcNormal()
        {
            #region --- 看是否緊急停止 ---
            bool isStop = CheckUIStop();
            if (isStop)
            {
                return;
            }
            #endregion --- 看是否緊急停止 ---

            #region --- 讀Task資料 ---
            string sql = @"
                SELECT TOP 1 *
                FROM WCS_Task
                ORDER BY allseq";

            //讀這單的資訊
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                //上面的sql有select到才會有read
                if (reader.Read())
                {
                    _taskInfo = new TaskInfo
                    {
                        compid = reader["compid"]?.ToString() ?? "",
                        siteid = reader["siteid"]?.ToString() ?? "",
                        wcstono = reader["wcstono"]?.ToString() ?? "",
                        wcstosno = Convert.ToInt32(reader["wcstosno"]),
                        materid = reader["materid"]?.ToString() ?? "",
                        aisleno = Convert.ToInt32(reader["aisleno"]),
                        bayno = Convert.ToInt32(reader["bayno"]),
                        levelno = Convert.ToInt32(reader["levelno"]),
                        qty = Convert.ToDecimal(reader["qty"]),
                        alrqty = Convert.ToDecimal(reader["alrqty"]),
                        agvid = reader["agvid"]?.ToString() ?? "",
                        movetype = Convert.ToInt32(reader["movetype"]),
                        asrstype = reader["asrstype"]?.ToString() ?? "",
                        PLCstart = reader["PLCstart"]?.ToString() ?? "",
                        PLCPlate = reader["PLCPlate"]?.ToString() ?? "",
                        PLCthickness = Math.Round(Convert.ToDecimal(reader["PLCthickness"]) * 10,
                                                  MidpointRounding.AwayFromZero).ToString(),
                        createdate = reader["createdate"] != DBNull.Value
                            ? (DateTime?)reader["createdate"]
                            : null,
                        agvidin = reader["agvidin"]?.ToString() ?? "",
                        maisleno = Convert.ToInt32(reader["maisleno"]),
                        mbayno = Convert.ToInt32(reader["mbayno"]),
                        mlevelno = Convert.ToInt32(reader["mlevelno"]),
                        mPLCPlate = reader["mPLCPlate"]?.ToString() ?? ""
                    };
                }
                // 2025/10/17 Alan : read()沒有資料時就直接還M4000然後return，不然他根據上一次的_taskInfo可能會繼續往下跑
                else
                {
                    client.Write("M4000", false);
                    return;
                }
            }
            #endregion

            #region --- 需要跟PLC溝通(PLCstart是Y或C) ---

            //有讀到資料且該單已經是需要跟PLC溝通的狀態(針對這單做處理)
            if (_taskInfo != null && (_taskInfo.PLCstart == "Y" || _taskInfo.PLCstart == "C"))
            {
                #region --- 事前判斷 ---
                pcUsing = client.ReadBoolean("M4000").Value;
                if (!pcUsing)
                {
                    client.Write("M4000", true);
                }
                testMsg += "進來自動化了\r\n";
                tbTestMsg.Text = testMsg;

                bool isManual = _taskInfo.asrstype == "0"; // 手動單
                bool car1Active = client.ReadBoolean("M301").Value; // 車一是否正在動作中
                bool car2Active = client.ReadBoolean("M601").Value; // 車二是否正在動作中

                // 當車輛「沒有在動作中」（即 false）才算可以用
                bool car1CanUse = _taskInfo.agvid == "car1" && !car1Active;
                bool car2CanUse = _taskInfo.agvid == "car2" && !car2Active;

                // 手動單條件：任務是手動單，且指定的車輛沒有在動作中
                bool isManualCanExecute = isManual && (car1CanUse || car2CanUse);

                // 自動單條件：任務不是手動單，且兩台車都沒有在動作中
                bool isAutoCanExecute = !isManual && !car1Active && !car2Active;

                int lastAisleno = 0;
                int lastBayno = 0;
                int lastLevelno = 0;
                #endregion

                #region --- 手動單 ---

                //手動單的情況
                if (isManualCanExecute || taskRunningM)
                {
                    taskRunningM = true;

                    testMsg = "進來可以執行手動單了\r\n";
                    tbTestMsg.Text = testMsg;

                    // 判斷存入數字合不合理，不合理直接return，手動單只要傳agvid進去就好
                    bool numberLegit = CheckNumberLegit(_taskInfo.agvid);
                    if (!numberLegit)
                    {
                        return;
                    }

                    //更新Order的頭身檔
                    UpdateOrderStatus(compid, siteid, _taskInfo.wcstono, _taskInfo.wcstosno);

                    //判斷車是否抵達，手動單只要指定車輛到達就好
                    bool carDoneWork = false;

                    //用車一執行
                    if (_taskInfo.agvid == "car1")
                    {
                        testMsg += "進來car1的情況了\r\n";
                        tbTestMsg.Text = testMsg;

                        // 手動單只會用到agvid，所以move都直接給out就好
                        carDoneWork = CarWorkCheck(_taskInfo.agvid, "out", _taskInfo);

                        // CarWorkCheck回傳true的話，車上的棧板應該要是目標棧板且已經到達吸盤位置，只有PLCstart是Y的情況要跑吸盤(手動單理論上不可能進來這裡)
                        if (carDoneWork && _taskInfo.PLCstart == "Y")
                        {
                            testMsg += "準備好要進吸盤了\r\n";
                            tbTestMsg.Text = testMsg;
                            taskRunningM = false;
                            ioTimer.Stop(); //停止主流程的Timer
                            suckerTimer.Start(); //啟用吸盤作業專屬的Timer(也有專屬的Tick事件)
                        }
                        // 如果是要用手動吸盤，就顯示個訊息
                        else if (carDoneWork && _taskInfo.PLCstart == "C")
                        {
                            testMsg += "此單為C，現場人員作業中\r\n";
                            // 2026/1/26 Alan : 實作平行運行的東東
                            // 檢查是否需要平行運行
                            bool parOpeFinish = CallOtherAGV(); 
                            // 平行運行結束才可以把這個flag清除，不然只會執行一次沒辦法檢查
                            if(parOpeFinish)
                            {
                                taskRunningM = false;
                            }                           
                            tbTestMsg.Text = testMsg;
                        }
                        else
                        {
                            return; // 其他狀況都不會作業那我們就直接return再讀取
                        }
                    }

                    //用車二執行
                    else if (_taskInfo.agvid == "car2")
                    {
                        testMsg += "進來car2的情況了\r\n";
                        tbTestMsg.Text = testMsg;

                        // 手動單只會用到agvid，所以move都直接給out就好
                        carDoneWork = CarWorkCheck(_taskInfo.agvid, "out", _taskInfo);

                        // CarWorkCheck回傳true的話，車上的棧板應該要是目標棧板且已經到達吸盤位置，只有PLCstart是Y的情況要跑吸盤(理論上手動單不可能進這裡)
                        if (carDoneWork && _taskInfo.PLCstart == "Y")
                        {
                            testMsg += "準備好要進吸盤了\r\n";
                            tbTestMsg.Text = testMsg;
                            taskRunningM = false;
                            ioTimer.Stop(); //停止主流程的Timer
                            suckerTimer.Start(); //啟用吸盤作業專屬的Timer(也有專屬的Tick事件)
                        }
                        // 如果是要用手動吸盤，就顯示個訊息
                        else if (carDoneWork && _taskInfo.PLCstart == "C")
                        {
                            testMsg += "此單為C，現場人員作業中\r\n";
                            // 2026/1/26 Alan : 實作平行運行的東東
                            // 檢查是否需要平行運行
                            bool parOpeFinish = CallOtherAGV();
                            // 平行運行結束才可以把這個flag清除，不然只會執行一次沒辦法檢查
                            if (parOpeFinish)
                            {
                                taskRunningM = false;
                            }
                            tbTestMsg.Text = testMsg;                            
                        }
                        else
                        {
                            return; // 其他狀況都不會作業那我們就直接return再讀取
                        }

                    }
                }
                #endregion

                #region --- 自動單 ---

                //自動單的情況
                else if (isAutoCanExecute || taskRunningA)
                {
                    taskRunningA = true;

                    testMsg = "進來可以執行自動單了\r\n";
                    tbTestMsg.Text = testMsg;
                    // 檢查數字是否合理，不合理直接return，自動單兩台車的數字都要檢查
                    bool numberLegit = CheckNumberLegit(_taskInfo.agvid) && CheckNumberLegit(_taskInfo.agvidin);
                    if (!numberLegit)
                    {
                        return;
                    }

                    //更新Order的頭身檔
                    UpdateOrderStatus(compid, siteid, _taskInfo.wcstono, _taskInfo.wcstosno);

                    //判斷車是否抵達，自動單要兩輛車都拿到各自需要的棧板
                    bool car1DoneWork = false;
                    bool car2DoneWork = false;

                    if (_taskInfo.agvid == "car1")
                    {
                        // 檢查車一作業(agvid)
                        car1DoneWork = CarWorkCheck(_taskInfo.agvid, "out", _taskInfo);

                        // 既然agvid已經是car1了，那agvidin一定是另一台，注意，只有當一台車確定結束作業下一台車才可以啟動
                        if (car1DoneWork && _taskInfo.agvidin == "car2")
                        {
                            car2DoneWork = CarWorkCheck(_taskInfo.agvidin, "in", _taskInfo);
                        }
                        // 2025/10/16 Alan : agvidin還有car3的情況，但他不會做事，為了方便我們直接把car2DoneWork變成true來進吸盤
                        else if (car1DoneWork && _taskInfo.agvidin == "car3")
                        {
                            car2DoneWork = true;
                        }

                        //當車一和車二都完成作業才可以往下，只有PLCstart是Y的情況要跑吸盤
                        if (car1DoneWork && car2DoneWork && _taskInfo.PLCstart == "Y")
                        {
                            testMsg += "準備好要進吸盤了\r\n";
                            tbTestMsg.Text = testMsg;
                            taskRunningA = false;
                            ioTimer.Stop(); //停止主流程的Timer
                            suckerTimer.Start(); //啟用吸盤作業專屬的Timer(也有專屬的Tick事件)
                        }
                        // 如果是要用手動吸盤，就顯示個訊息
                        else if (car1DoneWork && car2DoneWork && _taskInfo.PLCstart == "C")
                        {
                            testMsg += "此單為C，現場人員作業中\r\n";
                            tbTestMsg.Text = testMsg;
                        }
                        else
                        {
                            return; // 其他狀況都不會作業那我們就直接return再讀取
                        }
                    }
                    else if (_taskInfo.agvid == "car2")
                    {
                        // 檢查車二作業(agvid)
                        car2DoneWork = CarWorkCheck(_taskInfo.agvid, "out", _taskInfo);

                        // 既然agvid已經是car2了，那agvidin一定是另一台，注意，只有當一台車確定結束作業下一台車才可以啟動
                        if (car2DoneWork && _taskInfo.agvidin == "car1")
                        {
                            car1DoneWork = CarWorkCheck(_taskInfo.agvidin, "in", _taskInfo);
                        }
                        // 2025/10/16 Alan : agvidin還有car3的情況，但他不會做事，為了方便我們直接把car1DoneWork變成true來進吸盤
                        else if (car2DoneWork && _taskInfo.agvidin == "car3")
                        {
                            car1DoneWork = true;
                        }

                        //當車一和車二都完成作業才可以往下，只有PLCstart是Y的情況要跑吸盤，只有PLCstart是Y的情況要跑吸盤
                        if (car2DoneWork && car1DoneWork && _taskInfo.PLCstart == "Y")
                        {
                            testMsg += "準備好要進吸盤了\r\n";
                            tbTestMsg.Text = testMsg;
                            taskRunningA = false;
                            ioTimer.Stop(); //停止主流程的Timer
                            suckerTimer.Start(); //啟用吸盤作業專屬的Timer(也有專屬的Tick事件)
                        }
                        // 如果是要用手動吸盤，就顯示個訊息
                        else if (car2DoneWork && car1DoneWork && _taskInfo.PLCstart == "C")
                        {
                            testMsg += "此單為C，現場人員作業中\r\n";
                            tbTestMsg.Text = testMsg;
                        }
                        else
                        {
                            return; // 其他狀況都不會作業那我們就直接return再讀取
                        }
                    }
                }
                #endregion

                //還不能執行先return，讓Tick讀下一次
                else
                {
                    return;
                }
            }
            #endregion

            #region --- 還不需要跟PLC溝通 ---

            //這單還不需要跟PLC溝通的時候先解鎖面板+return判斷下一次
            else
            {
                client.Write("M4000", false);
                return;
            }
            #endregion

        }

        private void UpdateOrderStatus(string compid, string siteid, string wcsmno, int wcsmsno)
        {
            // 更新 WCS_Task
            string updateTaskSql = @"
                UPDATE WCS_Task
                SET dstatus = '2',
                    starttime = ISNULL(starttime, GETDATE())
                WHERE wcstono = @wcsmno and compid = @compid and siteid = @siteid";

            using (SqlCommand cmd = new SqlCommand(updateTaskSql, conn))
            {
                cmd.Parameters.AddWithValue("@wcsmno", wcsmno);
                cmd.Parameters.AddWithValue("@compid", compid);
                cmd.Parameters.AddWithValue("@siteid", siteid);
                cmd.ExecuteNonQuery();
            }

            // 更新 WCS_TransOrder_d
            string updateDetailSql = @"
                UPDATE WCS_TransOrder_d
                SET dstatus = '2',
                    starttime = ISNULL(starttime, GETDATE())
                WHERE wcsmno = @wcstono AND wcssno = @wcstosno and compid = @compid and siteid = @siteid";

            using (SqlCommand cmd = new SqlCommand(updateDetailSql, conn))
            {
                cmd.Parameters.AddWithValue("@wcstono", wcsmno);
                cmd.Parameters.AddWithValue("@wcstosno", wcsmsno);
                cmd.Parameters.AddWithValue("@compid", compid);
                cmd.Parameters.AddWithValue("@siteid", siteid);
                cmd.ExecuteNonQuery();
            }

            // 呼叫 FNWcs_WcsMStatus
            using (SqlCommand cmd = new SqlCommand("FNWcs_WcsMStatus", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@compid", compid);
                cmd.Parameters.AddWithValue("@siteid", siteid);
                cmd.Parameters.AddWithValue("@wcsmno", wcsmno);
                cmd.ExecuteNonQuery();
            }
        }

        private void UpdateOrderAlrqty(decimal qty, decimal alrqty, string wcstono, int wcstosno, int movetype)
        {
            #region --- 數量尚未達成的情況 ---
            //數量尚未達成的情況
            if (alrqty != qty)
            {
                //更新Task檔
                string updateTaskSql = @"
                UPDATE WCS_Task
                SET alrqty = @alrqty
                WHERE compid = @compid AND siteid = @siteid AND wcstono = @wcstono AND wcstosno = @wcstosno";

                using (SqlCommand cmd = new SqlCommand(updateTaskSql, conn))
                {
                    //加入輸入參數
                    cmd.Parameters.AddWithValue("@compid", compid);
                    cmd.Parameters.AddWithValue("@siteid", siteid);
                    cmd.Parameters.AddWithValue("@wcstono", wcstono);
                    cmd.Parameters.AddWithValue("@wcstosno", wcstosno);
                    cmd.Parameters.AddWithValue("@alrqty", alrqty);
                    cmd.ExecuteNonQuery();
                }

                //更新WCS_TransOrder_d
                string updateDetailSql = @"
                UPDATE WCS_TransOrder_d
                SET alrqty = @alrqty
                WHERE compid = @compid AND siteid = @siteid AND wcsmno = @wcstono AND wcssno = @wcstosno";

                using (SqlCommand cmd = new SqlCommand(updateDetailSql, conn))
                {
                    //加入輸入參數
                    cmd.Parameters.AddWithValue("@compid", compid);
                    cmd.Parameters.AddWithValue("@siteid", siteid);
                    cmd.Parameters.AddWithValue("@wcstono", wcstono);
                    cmd.Parameters.AddWithValue("@wcstosno", wcstosno);
                    cmd.Parameters.AddWithValue("@alrqty", alrqty);
                    cmd.ExecuteNonQuery();
                }
            }
            #endregion

            #region --- 數量達成的情況 ---
            //數量達成的情況
            else if (alrqty == qty)
            {
                //刪除 WCS_Task
                string deleteTaskSql = @"
                    DELETE FROM WCS_Task
                    WHERE compid = @compid AND siteid = @siteid AND wcstono = @wcstono AND wcstosno = @wcstosno";

                using (SqlCommand cmd = new SqlCommand(deleteTaskSql, conn))
                {
                    //加入輸入參數
                    cmd.Parameters.AddWithValue("@compid", compid);
                    cmd.Parameters.AddWithValue("@siteid", siteid);
                    cmd.Parameters.AddWithValue("@wcstono", wcstono);
                    cmd.Parameters.AddWithValue("@wcstosno", wcstosno);
                    cmd.ExecuteNonQuery();
                }

                //更新 WCS_TransOrder_d 狀態與結束時間
                string finishDetailSql = @"
                    UPDATE WCS_TransOrder_d
                    SET dstatus = '3',
                        endtime = GETDATE(),
                        alrqty = @alrqty
                    WHERE compid = @compid AND siteid = @siteid AND wcsmno = @wcstono AND wcssno = @wcstosno";

                using (SqlCommand cmd = new SqlCommand(finishDetailSql, conn))
                {
                    //加入輸入參數
                    cmd.Parameters.AddWithValue("@compid", compid);
                    cmd.Parameters.AddWithValue("@siteid", siteid);
                    cmd.Parameters.AddWithValue("@wcstono", wcstono);
                    cmd.Parameters.AddWithValue("@wcstosno", wcstosno);
                    cmd.Parameters.AddWithValue("@alrqty", alrqty);
                    cmd.ExecuteNonQuery();
                }

                //呼叫SP更新頭檔
                using (SqlCommand cmd = new SqlCommand("FNWcs_WcsMStatus", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@compid", compid);
                    cmd.Parameters.AddWithValue("@siteid", siteid);
                    cmd.Parameters.AddWithValue("@wcsmno", wcstono);
                    cmd.ExecuteNonQuery();
                }
                //是自動單的話要額外做一些動作
                if (_taskInfo.asrstype == "1")
                {
                    //更新目前同單號的 alrtotalqty + 1
                    string updateCurrentQtySql = @"
                    UPDATE WCS_Task
                    SET alrtotalqty = ISNULL(alrtotalqty, 0) + 1
                    WHERE compid = @compid AND siteid = @siteid AND wcstono = @wcstono";

                    using (SqlCommand cmd = new SqlCommand(updateCurrentQtySql, conn))
                    {
                        cmd.Parameters.AddWithValue("@compid", compid);
                        cmd.Parameters.AddWithValue("@siteid", siteid);
                        cmd.Parameters.AddWithValue("@wcstono", wcstono);
                        cmd.ExecuteNonQuery();
                    }

                    //取得下一筆 Task（照 allseq 最早）
                    string selectNextTaskSql = @"
                    SELECT TOP 1 *
                    FROM WCS_Task
                    ORDER BY allseq";

                    string nextAsrsType = "";
                    string nextWcstono = "";
                    string nextPLCstart = "";
                    int nextWcstosno = 0;

                    using (SqlCommand cmd = new SqlCommand(selectNextTaskSql, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                nextAsrsType = reader["asrstype"].ToString();
                                nextWcstono = reader["wcstono"].ToString();
                                nextPLCstart = reader["PLCstart"].ToString();
                                nextWcstosno = Convert.ToInt32(reader["wcstosno"]);
                            }
                        }
                    }
                    // 判斷是否是自動單
                    if (nextAsrsType == "1")
                    {
                        // 更新該筆 PLCstart = 'Y'
                        string updateNextStartSql = @"
                                    UPDATE WCS_Task
                                    SET PLCstart = 'Y'
                                    WHERE wcstono = @wcstono AND wcstosno = @wcstosno";

                        using (SqlCommand updateCmd = new SqlCommand(updateNextStartSql, conn))
                        {
                            updateCmd.Parameters.AddWithValue("@wcstono", nextWcstono);
                            updateCmd.Parameters.AddWithValue("@wcstosno", nextWcstosno);
                            updateCmd.ExecuteNonQuery();
                        }
                    }
                    // 下一筆是手動單且是C2的時候(代表他在吸盤那邊被平行處理把下一筆PLCstart變成C2了)
                    else if(nextAsrsType == "0" && nextPLCstart == "C2")
                    {
                        // 更新該筆 PLCstart = 'C'
                        string updateNextStartSql = @"
                                    UPDATE WCS_Task
                                    SET PLCstart = 'C'
                                    WHERE wcstono = @wcstono AND wcstosno = @wcstosno";

                        using (SqlCommand updateCmd = new SqlCommand(updateNextStartSql, conn))
                        {
                            updateCmd.Parameters.AddWithValue("@wcstono", nextWcstono);
                            updateCmd.Parameters.AddWithValue("@wcstosno", nextWcstosno);
                            updateCmd.ExecuteNonQuery();
                        }
                    }

                }
            }
            #endregion

            #region --- 呼叫sp處理庫存 ---
            //只要有完成就要call處理庫存的sp
            using (SqlCommand cmd = new SqlCommand("FNInv_Handle_WCS_TransOrder_d", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                string billID = movetype == 1 ? "W1" : "W2";

                //加入輸入參數
                cmd.Parameters.AddWithValue("@compid", compid);
                cmd.Parameters.AddWithValue("@siteid", siteid);
                cmd.Parameters.AddWithValue("@billid", billID);
                cmd.Parameters.AddWithValue("@sourceid", wcstono);
                cmd.Parameters.AddWithValue("@sno", wcstosno);
                cmd.Parameters.AddWithValue("@dkey", wcstosno.ToString());
                cmd.Parameters.AddWithValue("@date", _taskInfo.createdate.Value.ToString("yyyyMMdd")); // 例如：20250630
                cmd.Parameters.AddWithValue("@flag", "Update"); // 或 "Del"

                //輸出參數
                var resultParam = new SqlParameter("@result", SqlDbType.Bit)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(resultParam);

                var msgParam = new SqlParameter("@msg", SqlDbType.NVarChar, 1000)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(msgParam);

                // 執行
                cmd.ExecuteNonQuery();

                // 拿回 OUTPUT 值
                bool result = (bool)resultParam.Value;
                string msg = msgParam.Value.ToString();
                if (!result)
                {
                    MessageBox.Show("錯誤訊息為: " + msg);
                }
            }
            #endregion
        }
        /// <summary>
        /// 確保指定的序號欄位被啟動，並在知道啟動後再手動關掉
        /// </summary>
        /// <param name="address">點位</param>
        private void ConfirmActivate(string address)
        {
            var car1Address = MappingManager.carConfigs["car1"];
            var car2Address = MappingManager.carConfigs["car2"];
            var suckerAddress = MappingManager.suckerConfig;
            //車一
            if (address == car1Address.carActive)
            {
                while (client.ReadBoolean(car1Address.carWorking).Value == false)
                {
                    client.Write(car1Address.carActive, true);
                    Thread.Sleep(500); //讓系統停一下預防傳到PLC有延遲會讀不到改值

                    //有啟動的話車會工作，這時候再把M1011關掉
                    if (client.ReadBoolean(car1Address.carWorking).Value == true)
                    {
                        client.Write(car1Address.carActive, false);
                        client.Write("M4008", false); // 勝泰說在這裡把"是否可以寫入存入"的筏關掉
                        return;
                    }
                }
            }
            //車二
            else if (address == car2Address.carActive)
            {
                while (client.ReadBoolean(car2Address.carWorking).Value == false)
                {
                    client.Write(car2Address.carActive, true);
                    Thread.Sleep(500); //讓系統停一下預防傳到PLC有延遲會讀不到改值

                    //有啟動的話車會工作，這時候再把M1021關掉
                    if (client.ReadBoolean(car2Address.carWorking).Value == true)
                    {
                        client.Write(car2Address.carActive, false);
                        client.Write("M4008", false); // 勝泰說在這裡把"是否可以寫入存入"的筏關掉
                        return;
                    }
                }
            }
            //移動車一到外面
            else if (address == car1Address.moveToBack)
            {
                while (client.ReadBoolean(car1Address.carWorking).Value == false)
                {
                    client.Write(car1Address.moveToBack, true);
                    Thread.Sleep(500); //讓系統停一下預防傳到PLC有延遲會讀不到改值

                    //有啟動的話車會工作，這時候再把M4016關掉
                    if (client.ReadBoolean(car1Address.carWorking).Value == true)
                    {
                        client.Write(car1Address.moveToBack, false);
                        return;
                    }
                }
            }
            //移動車一到中間位置
            else if (address == car1Address.moveToMiddle)
            {
                while (client.ReadBoolean(car1Address.carWorking).Value == false)
                {
                    client.Write(car1Address.moveToMiddle, true);
                    Thread.Sleep(500); //讓系統停一下預防傳到PLC有延遲會讀不到改值

                    //有啟動的話車會工作，這時候再把M4015關掉
                    if (client.ReadBoolean(car1Address.carWorking).Value == true)
                    {
                        client.Write(car1Address.moveToMiddle, false);
                        return;
                    }
                }
            }
            //移動車二到外面位置
            else if (address == car2Address.moveToBack)
            {
                while (client.ReadBoolean(car2Address.carWorking).Value == false)
                {
                    client.Write(car2Address.moveToBack, true);
                    Thread.Sleep(500); //讓系統停一下預防傳到PLC有延遲會讀不到改值

                    //有啟動的話車會工作，這時候再把M4017關掉
                    if (client.ReadBoolean(car2Address.carWorking).Value == true)
                    {
                        client.Write(car2Address.moveToBack, false);
                        return;
                    }
                }
            }
            //移動車二到中間位置
            else if (address == car2Address.moveToMiddle)
            {
                while (client.ReadBoolean(car2Address.carWorking).Value == false)
                {
                    client.Write(car2Address.moveToMiddle, true);
                    Thread.Sleep(500); //讓系統停一下預防傳到PLC有延遲會讀不到改值

                    //有啟動的話車會工作，這時候再把M4015關掉
                    if (client.ReadBoolean(car2Address.carWorking).Value == true)
                    {
                        client.Write(car2Address.moveToMiddle, false);
                        return;
                    }
                }
            }
            //吸盤車一到車三
            else if (address == suckerAddress.oneToThree)
            {
                while (client.ReadBoolean(suckerAddress.isWorking).Value == false)
                {
                    client.Write(suckerAddress.oneToThree, true);
                    Thread.Sleep(500); //讓系統停一下預防傳到PLC有延遲會讀不到改值

                    //有啟動的話吸盤動作中會變true，這時候再把M1410關掉
                    if (client.ReadBoolean(suckerAddress.isWorking).Value == true)
                    {
                        client.Write(suckerAddress.oneToThree, false);
                        suckerWorking = true;
                        return;
                    }
                }
            }
            //吸盤車二到車三
            else if (address == suckerAddress.twoToThree)
            {
                while (client.ReadBoolean(suckerAddress.isWorking).Value == false)
                {
                    client.Write(suckerAddress.twoToThree, true);
                    Thread.Sleep(500); //讓系統停一下預防傳到PLC有延遲會讀不到改值

                    //有啟動的話吸盤動作中會變true，這時候再把M1411關掉
                    if (client.ReadBoolean(suckerAddress.isWorking).Value == true)
                    {
                        client.Write(suckerAddress.twoToThree, false);
                        suckerWorking = true;
                        return;
                    }
                }
            }
            //吸盤車一到車二
            else if (address == suckerAddress.oneToTwo)
            {
                while (client.ReadBoolean(suckerAddress.isWorking).Value == false)
                {
                    client.Write(suckerAddress.oneToTwo, true);
                    Thread.Sleep(500); //讓系統停一下預防傳到PLC有延遲會讀不到改值

                    //有啟動的話吸盤動作中會變true，這時候再把M1003關掉
                    if (client.ReadBoolean(suckerAddress.isWorking).Value == true)
                    {
                        client.Write(suckerAddress.oneToTwo, false);
                        suckerWorking = true;
                        return;
                    }
                }
            }
            //吸盤車二到車一
            else if (address == suckerAddress.twoToOne)
            {
                while (client.ReadBoolean(suckerAddress.isWorking).Value == false)
                {
                    client.Write(suckerAddress.twoToOne, true);
                    Thread.Sleep(500); //讓系統停一下預防傳到PLC有延遲會讀不到改值

                    //有啟動的話吸盤動作中會變true，這時候再把M1004關掉
                    if (client.ReadBoolean(suckerAddress.isWorking).Value == true)
                    {
                        client.Write(suckerAddress.twoToOne, false);
                        suckerWorking = true;
                        return;
                    }
                }
            }

        }

        /// <summary>
        /// 檢查車的棧板是否為要的棧板，不是的話要下指令指定車輛去指定位置取。
        /// </summary>
        /// <param name="carid">要檢查的ID</param>
        /// <param name="move">如果carid傳入的是agvid請填out，agvidin請填in</param>
        /// <returns>當車取到指定棧板且到達吸盤位置時回傳true</returns>
        private bool CarWorkCheck(string carid, string move, TaskInfo _taskInfo)
        {
            //判斷車上的棧板是否為目標要的
            bool SameLocation = false;

            //判斷車上是否有棧板
            bool havePlate = false;

            //判斷棧板是不是跟上次同位置
            bool sameLocation = false;

            // 車是否正在動作中
            bool carActive = false;

            // 車是否抵達外面
            bool carArriveBack = false;

            // 車是否抵達中間
            bool carArriveMid = false;

            // 車是否抵達(想要的位置)
            bool carArrive = false;

            //存入數字合不合理
            bool numberLegit = false;

            //能不能寫入存入
            bool canWriteIn = false;

            var carAddress = MappingManager.carConfigs[carid];

            int aislenoIn = 0;
            int baynoIn = 0;
            int levelnoIn = 0;
            int lastAisleno = 0;
            int lastBayno = 0;
            int lastLevelno = 0;

            //板材要傳的信息要先看PLCstart // 2025/10/9 Alan : 太多地方要用板材，不管怎樣檢查車完成作業時都再啟用 
            if (_taskInfo.PLCstart.StartsWith("C"))
            {
                client.Write("M1556", false);
                client.Write("M1557", false);
            }
            else if (_taskInfo.PLCstart.StartsWith("Y"))
            {
                string plateToUse = move == "in" ? _taskInfo.mPLCPlate : _taskInfo.PLCPlate;
                //根據Plate來寫入要啟用哪個板材
                if (plateToUse == "1")
                {
                    client.Write("M1556", true);
                    client.Write("M1557", false);
                }
                else if (plateToUse == "2")
                {
                    client.Write("M1557", true);
                    client.Write("M1556", false);
                }
            }

            // agvid是一車的時候
            if (carid == "car1" && move == "out")
            {

                // 判斷車上是否有棧板
                havePlate = client.ReadBoolean(carAddress.havePlate).Value;

                // 車是否正在動作中
                carActive = client.ReadBoolean(carAddress.carWorking).Value;

                // 車是否抵達吸盤位置
                carArriveMid = client.ReadBoolean(carAddress.carArriveMid).Value;

                // 車是否抵達外面位置
                carArriveBack = client.ReadBoolean(carAddress.carArriveBack).Value;

                // 車是否抵達(想要的位置)
                carArrive = _taskInfo.asrstype == "1" ? carArriveMid : carArriveBack;

                //有的話
                if (havePlate)
                {
                    //根據車輛讀取上次取出位置
                    lastAisleno = client.Read<Int16>(carAddress.lastAisleAddress_Out).Value;
                    lastBayno = client.Read<Int16>(carAddress.lastBayAddress_Out).Value;
                    lastLevelno = client.Read<Int16>(carAddress.lastLevelAddress_Out).Value;

                    //判斷是否為同位置
                    sameLocation = _taskInfo.aisleno == lastAisleno &&
                                    _taskInfo.bayno == lastBayno &&
                                    _taskInfo.levelno == lastLevelno;
                }
                //不同位置或是車上沒棧板都要下指令叫車去拿
                if ((!sameLocation || !havePlate) && !carActive)
                {
                    client.Write(carAddress.aisleAddress_Out, _taskInfo.aisleno);  // 列
                    client.Write(carAddress.bayAddress_Out, _taskInfo.bayno);    // 行
                    client.Write(carAddress.levelAddress_Out, _taskInfo.levelno);  // 層
                    client.Write("D930", int.Parse(_taskInfo.PLCthickness)); //板厚

                    Thread.Sleep(1000); //怕寫太快有問題，這邊sleep一下讓上面的資訊能確實進去
                    ConfirmActivate(carAddress.carActive); //確保啟動車一
                    log.WriteWCSLog(_taskInfo, conn, "啟動車"); // 啟動車後要寫log
                    return false;
                }
                // 車抵達想要位置且車上有棧板且棧板是我們需要的就回傳true
                else if (havePlate && sameLocation && carArrive)
                {
                    return true;
                }
                // 車有想要的棧板且沒有在動作(代表他在外面)，而且他沒有在上面被return True，代表他停錯位置了，要移動他到對的位置
                else if (havePlate && sameLocation && !carActive && _taskInfo.asrstype == "1")
                {
                    ConfirmActivate(carAddress.moveToMiddle);
                    return false;
                }
                // 車有想要的棧板且沒有在動作(代表他在外面)，而且他沒有在上面被return True，代表他停錯位置了，要移動他到對的位置
                else if (havePlate && sameLocation && !carActive && _taskInfo.asrstype == "0")
                {
                    ConfirmActivate(carAddress.moveToBack);
                    return false;
                }
                // 其他情況全當還未完成
                else
                {
                    return false;
                }
            }

            // agvidin是二車的時候
            else if (carid == "car2" && move == "in")
            {
                //判斷車上是否有棧板
                havePlate = client.ReadBoolean(carAddress.havePlate).Value;

                // 車是否正在動作中
                carActive = client.ReadBoolean(carAddress.carWorking).Value;

                // 車是否抵達吸盤位置
                carArriveMid = client.ReadBoolean(carAddress.carArriveMid).Value;

                // 車是否抵達外面位置
                carArriveBack = client.ReadBoolean(carAddress.carArriveBack).Value;

                // 車是否抵達(想要的位置)
                carArrive = _taskInfo.asrstype == "1" ? carArriveMid : carArriveBack;

                //有的話
                if (havePlate)
                {
                    //根據車輛讀取上次取出位置
                    lastAisleno = client.Read<Int16>(carAddress.lastAisleAddress_Out).Value;
                    lastBayno = client.Read<Int16>(carAddress.lastBayAddress_Out).Value;
                    lastLevelno = client.Read<Int16>(carAddress.lastLevelAddress_Out).Value;

                    //判斷是否為同位置
                    sameLocation = _taskInfo.maisleno == lastAisleno &&
                                    _taskInfo.mbayno == lastBayno &&
                                    _taskInfo.mlevelno == lastLevelno;
                }
                //不同位置或是車上沒棧板都要下指令叫車去拿
                if ((!sameLocation || !havePlate) && !carActive)
                {
                    client.Write(carAddress.aisleAddress_Out, _taskInfo.maisleno);  // 列
                    client.Write(carAddress.bayAddress_Out, _taskInfo.mbayno);    // 行
                    client.Write(carAddress.levelAddress_Out, _taskInfo.mlevelno);  // 層

                    Thread.Sleep(1000); //怕寫太快有問題，這邊sleep一下讓上面的資訊能確實進去
                    ConfirmActivate(carAddress.carActive); //確保啟動車二
                    log.WriteWCSLog(_taskInfo, conn, "啟動車"); // 啟動車後要寫log
                    return false;
                }
                // 車抵達想要位置且車上有棧板且棧板是我們需要的就回傳true
                else if (havePlate && sameLocation && carArrive)
                {
                    return true;
                }
                // 車有想要的棧板且沒有在動作(代表他在外面)，而且他沒有在上面被return True，代表他停錯位置了，要移動他到對的位置
                else if (havePlate && sameLocation && !carActive && _taskInfo.asrstype == "1")
                {
                    ConfirmActivate(carAddress.moveToMiddle);
                    return false;
                }
                // 車有想要的棧板且沒有在動作(代表他在外面)，而且他沒有在上面被return True，代表他停錯位置了，要移動他到對的位置
                else if (havePlate && sameLocation && !carActive && _taskInfo.asrstype == "0")
                {
                    ConfirmActivate(carAddress.moveToBack);
                    return false;
                }
                // 其他情況全當未完成
                else
                {
                    return false;
                }
            }

            // agvidin是一車的時候
            else if (carid == "car1" && move == "in")
            {
                // 判斷車上是否有棧板
                havePlate = client.ReadBoolean(carAddress.havePlate).Value;

                // 車是否正在動作中
                carActive = client.ReadBoolean(carAddress.carWorking).Value;

                // 車是否抵達吸盤位置
                carArriveMid = client.ReadBoolean(carAddress.carArriveMid).Value;

                // 車是否抵達外面位置
                carArriveBack = client.ReadBoolean(carAddress.carArriveBack).Value;

                // 車是否抵達(想要的位置)
                carArrive = _taskInfo.asrstype == "1" ? carArriveMid : carArriveBack;

                //有的話
                if (havePlate)
                {
                    //根據車輛讀取上次取出位置
                    lastAisleno = client.Read<Int16>(carAddress.lastAisleAddress_Out).Value;
                    lastBayno = client.Read<Int16>(carAddress.lastBayAddress_Out).Value;
                    lastLevelno = client.Read<Int16>(carAddress.lastLevelAddress_Out).Value;

                    //判斷是否為同位置
                    sameLocation = _taskInfo.maisleno == lastAisleno &&
                                    _taskInfo.mbayno == lastBayno &&
                                    _taskInfo.mlevelno == lastLevelno;
                }
                //不同位置或是車上沒棧板都要下指令叫車去拿
                if ((!sameLocation || !havePlate) && !carActive)
                {
                    client.Write(carAddress.aisleAddress_Out, _taskInfo.maisleno);  // 列
                    client.Write(carAddress.bayAddress_Out, _taskInfo.mbayno);    // 行
                    client.Write(carAddress.levelAddress_Out, _taskInfo.mlevelno);  // 層

                    Thread.Sleep(1000); //怕寫太快有問題，這邊sleep一下讓上面的資訊能確實進去
                    ConfirmActivate(carAddress.carActive); //確保啟動車一
                    log.WriteWCSLog(_taskInfo, conn, "啟動車"); // 啟動車後要寫log
                    return false;
                }
                // 車抵達想要位置且車上有棧板且棧板是我們需要的就回傳true
                else if (havePlate && sameLocation && carArrive)
                {
                    return true;
                }
                // 車有想要的棧板且沒有在動作(代表他在外面)，而且他沒有在上面被return True，代表他停錯位置了，要移動他到對的位置
                else if (havePlate && sameLocation && !carActive && _taskInfo.asrstype == "1")
                {
                    ConfirmActivate(carAddress.moveToMiddle);
                    return false;
                }
                // 車有想要的棧板且沒有在動作(代表他在外面)，而且他沒有在上面被return True，代表他停錯位置了，要移動他到對的位置
                else if (havePlate && sameLocation && !carActive && _taskInfo.asrstype == "0")
                {
                    ConfirmActivate(carAddress.moveToBack);
                    return false;
                }
                // 其他情況全當還未完成
                else
                {
                    return false;
                }
            }

            // agvid是二車的時候
            else if (carid == "car2" && move == "out")
            {
                //判斷車上是否有棧板
                havePlate = client.ReadBoolean(carAddress.havePlate).Value;

                // 車是否抵達吸盤位置
                carArriveMid = client.ReadBoolean(carAddress.carArriveMid).Value;

                // 車是否抵達外面位置
                carArriveBack = client.ReadBoolean(carAddress.carArriveBack).Value;

                // 車是否抵達(想要的位置)
                carArrive = _taskInfo.asrstype == "1" ? carArriveMid : carArriveBack;

                // 車是否抵達位置
                carArriveMid = client.ReadBoolean(carAddress.carArriveMid).Value;

                //有的話
                if (havePlate)
                {
                    //根據車輛讀取上次取出位置
                    lastAisleno = client.Read<Int16>(carAddress.lastAisleAddress_Out).Value;
                    lastBayno = client.Read<Int16>(carAddress.lastBayAddress_Out).Value;
                    lastLevelno = client.Read<Int16>(carAddress.lastLevelAddress_Out).Value;

                    //判斷是否為同位置
                    sameLocation = _taskInfo.aisleno == lastAisleno &&
                                    _taskInfo.bayno == lastBayno &&
                                    _taskInfo.levelno == lastLevelno;
                }
                //不同位置或是車上沒棧板都要下指令叫車去拿
                if ((!sameLocation || !havePlate) && !carActive)
                {
                    client.Write(carAddress.aisleAddress_Out, _taskInfo.aisleno);  // 列
                    client.Write(carAddress.bayAddress_Out, _taskInfo.bayno);    // 行
                    client.Write(carAddress.levelAddress_Out, _taskInfo.levelno);  // 層
                    client.Write("D930", int.Parse(_taskInfo.PLCthickness)); //板厚

                    Thread.Sleep(1000); //怕寫太快有問題，這邊sleep一下讓上面的資訊能確實進去
                    ConfirmActivate(carAddress.carActive); //確保啟動車二
                    log.WriteWCSLog(_taskInfo, conn, "啟動車"); // 啟動車後要寫log
                    return false;
                }
                // 車抵達想要位置且車上有棧板且棧板是我們需要的就回傳true
                else if (havePlate && sameLocation && carArrive)
                {
                    return true;
                }
                // 車有想要的棧板且沒有在動作(代表他在外面)，而且他沒有在上面被return True，代表他停錯位置了，要移動他到對的位置
                else if (havePlate && sameLocation && !carActive && _taskInfo.asrstype == "1")
                {
                    ConfirmActivate(carAddress.moveToMiddle);
                    return false;
                }
                // 車有想要的棧板且沒有在動作(代表他在外面)，而且他沒有在上面被return True，代表他停錯位置了，要移動他到對的位置
                else if (havePlate && sameLocation && !carActive && _taskInfo.asrstype == "0")
                {
                    ConfirmActivate(carAddress.moveToBack);
                    return false;
                }
                // 其他情況全當未完成
                else
                {
                    return false;
                }
            }

            return false;
        }

        /// <summary>
        /// 幫勝泰判斷存入值合不合理，不合理時會改寫
        /// </summary>
        /// <param name="agvid">根據當單是手動單還是自動單手動傳入car1或car2</param>
        /// <returns>只有當存入數字合理而且M4008是false時才會回傳true</returns>
        private bool CheckNumberLegit(string agvid)
        {
            int aislenoIn = 0;
            int baynoIn = 0;
            int levelnoIn = 0;
            int lastAisleno = 0;
            int lastBayno = 0;
            int lastLevelno = 0;
            bool canWriteIn = false;
            bool numberLegit = false;
            bool lastNumberLegit = false;
            bool havePlate = false;

            // 幫勝泰判斷存入值合不合理
            if (agvid == "car1")
            {
                var carAddress = MappingManager.carConfigs[agvid];
                aislenoIn = client.Read<Int16>(carAddress.aisleAddress_In_R).Value;
                baynoIn = client.Read<Int16>(carAddress.bayAddress_In_R).Value;
                levelnoIn = client.Read<Int16>(carAddress.levelAddress_In_R).Value;
                canWriteIn = client.ReadBoolean("M4008").Value;
                // 2025/11/19 Alan : 有棧板的時候才需要判斷存入數字合不合理
                havePlate = client.ReadBoolean(carAddress.havePlate).Value;
                tbTestMsg.Text += $"{agvid} 現在存入 = {aislenoIn}, {baynoIn}, {levelnoIn}, {(canWriteIn ? "能" : "不能")} 寫入\r\n";

                numberLegit = aislenoIn != 0 && baynoIn != 0 && levelnoIn != 0;
                if (!numberLegit && havePlate)
                {
                    tbTestMsg.Text += $"{agvid}存入數字不合理!\r\n";
                    if (!canWriteIn)
                    {
                        tbTestMsg.Text += "啟動M4008\r\n";
                        client.Write("M4008", true);
                        return false;
                    }
                    else
                    {
                        //根據車輛讀取上次取出位置
                        lastAisleno = client.Read<Int16>(carAddress.lastAisleAddress_Out).Value;
                        lastBayno = client.Read<Int16>(carAddress.lastBayAddress_Out).Value;
                        lastLevelno = client.Read<Int16>(carAddress.lastLevelAddress_Out).Value;
                        tbTestMsg.Text += $"{agvid}上次存入 = {lastAisleno} , {lastBayno}, {lastLevelno}\r\n";

                        lastNumberLegit = lastAisleno != 0 && lastBayno != 0 && lastLevelno != 0;
                        if (!lastNumberLegit)
                        {
                            tbTestMsg.Text += "上次存入數字不合理!\r\n";
                            return false;
                        }
                        else
                        {
                            tbTestMsg.Text += "把上次取出寫入存入中\r\n";
                            //把上次取出寫入存入
                            client.Write(carAddress.aisleAddress_In_W, lastAisleno);
                            client.Write(carAddress.bayAddress_In_W, lastBayno);
                            client.Write(carAddress.levelAddress_In_W, lastLevelno);
                        }
                    }
                }
                else if (numberLegit || !havePlate) // 2025/12/22 Alan : 沒棧板時不用判斷合不合理
                {
                    return true;
                }
            }
            else if (agvid == "car2")
            {
                var carAddress = MappingManager.carConfigs[agvid];
                aislenoIn = client.Read<Int16>(carAddress.aisleAddress_In_R).Value;
                baynoIn = client.Read<Int16>(carAddress.bayAddress_In_R).Value;
                levelnoIn = client.Read<Int16>(carAddress.levelAddress_In_R).Value;
                canWriteIn = client.ReadBoolean("M4008").Value;
                // 2025/11/19 Alan : 有棧板的時候才需要判斷存入數字合不合理
                havePlate = client.ReadBoolean(carAddress.havePlate).Value;
                tbTestMsg.Text += $"{agvid} 現在存入 = {aislenoIn}, {baynoIn}, {levelnoIn}, {(canWriteIn ? "能" : "不能")} 寫入\r\n";

                numberLegit = aislenoIn != 0 && baynoIn != 0 && levelnoIn != 0;
                if (!numberLegit && havePlate)
                {
                    tbTestMsg.Text += $"{agvid}存入數字不合理!\r\n";
                    if (!canWriteIn)
                    {
                        tbTestMsg.Text += "啟動M4008\r\n";
                        client.Write("M4008", true);
                        return false;
                    }
                    else
                    {
                        //根據車輛讀取上次取出位置
                        lastAisleno = client.Read<Int16>(carAddress.lastAisleAddress_Out).Value;
                        lastBayno = client.Read<Int16>(carAddress.lastBayAddress_Out).Value;
                        lastLevelno = client.Read<Int16>(carAddress.lastLevelAddress_Out).Value;
                        tbTestMsg.Text += $"{agvid}上次存入 = {lastAisleno} , {lastBayno}, {lastLevelno}\r\n";

                        lastNumberLegit = lastAisleno != 0 && lastBayno != 0 && lastLevelno != 0;
                        if (!lastNumberLegit)
                        {
                            tbTestMsg.Text += "上次存入數字不合理!\r\n";
                            return false;
                        }
                        else
                        {
                            tbTestMsg.Text += "把上次取出寫入存入中\r\n";
                            //把上次取出寫入存入
                            client.Write(carAddress.aisleAddress_In_W, lastAisleno);
                            client.Write(carAddress.bayAddress_In_W, lastBayno);
                            client.Write(carAddress.levelAddress_In_W, lastLevelno);
                        }
                    }
                }
                else if (numberLegit || !havePlate) // 2025/12/22 Alan : 沒棧板時不用判斷合不合理
                {
                    return true;
                }
            }
            // 傑群車三不會需要判斷數字合理，直接回傳true給他
            else if (agvid == "car3")
            {
                return true;
            }
            return false;
        }

        private bool CheckUIStop()
        {
            string checkSql = @"
                SELECT TOP 1 *
                FROM WCS_PLC_Status
                where compid = @compid AND siteid = @siteid AND webstatus = 'P'";
            using (SqlCommand cmd = new SqlCommand(checkSql, conn))
            {
                // 加入參數
                cmd.Parameters.AddWithValue("@compid", compid);
                cmd.Parameters.AddWithValue("@siteid", siteid);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        client.Write("M4000", false);
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
        }
        // 2026/1/6 Alan : 在錯誤或是不該執行timer主邏輯時(會被return的狀況的function中)都把自訂的flag設成false
        private void ResetCustomFlag()
        {
            suckerWorking = false;
            taskRunningA = false;
            taskRunningM = false;
        }
        /// <summary>
        /// 判斷是否有需要平行運作的資料，有的話會下令工作
        /// </summary>
        /// <returns>沒需要平行運作回傳true，有的話車完成前都是回傳false</returns>
        private bool CallOtherAGV()
        {
            string checkSql = @"
                SELECT TOP 1 *
                FROM WCS_Task
                where compid = @compid AND siteid = @siteid AND PLCstart = 'C2'";
            using (SqlCommand cmd = new SqlCommand(checkSql, conn))
            {
                // 加入參數
                cmd.Parameters.AddWithValue("@compid", compid);
                cmd.Parameters.AddWithValue("@siteid", siteid);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        _taskInfo2 = new TaskInfo
                        {
                            compid = reader["compid"]?.ToString() ?? "",
                            siteid = reader["siteid"]?.ToString() ?? "",
                            wcstono = reader["wcstono"]?.ToString() ?? "",
                            wcstosno = Convert.ToInt32(reader["wcstosno"]),
                            materid = reader["materid"]?.ToString() ?? "",
                            aisleno = Convert.ToInt32(reader["aisleno"]),
                            bayno = Convert.ToInt32(reader["bayno"]),
                            levelno = Convert.ToInt32(reader["levelno"]),
                            qty = Convert.ToDecimal(reader["qty"]),
                            alrqty = Convert.ToDecimal(reader["alrqty"]),
                            agvid = reader["agvid"]?.ToString() ?? "",
                            movetype = Convert.ToInt32(reader["movetype"]),
                            asrstype = reader["asrstype"]?.ToString() ?? "",
                            PLCstart = reader["PLCstart"]?.ToString() ?? "",
                            PLCPlate = reader["PLCPlate"]?.ToString() ?? "",
                            PLCthickness = Math.Round(Convert.ToDecimal(reader["PLCthickness"]) * 10,
                                                  MidpointRounding.AwayFromZero).ToString(),
                            createdate = reader["createdate"] != DBNull.Value
                            ? (DateTime?)reader["createdate"]
                            : null,
                            agvidin = reader["agvidin"]?.ToString() ?? "",
                            maisleno = Convert.ToInt32(reader["maisleno"]),
                            mbayno = Convert.ToInt32(reader["mbayno"]),
                            mlevelno = Convert.ToInt32(reader["mlevelno"]),
                            mPLCPlate = reader["mPLCPlate"]?.ToString() ?? ""
                        };
                        // 有讀到資料的話要更新狀態
                        UpdateOrderStatus(compid, siteid, _taskInfo2.wcstono, _taskInfo2.wcstosno);
                    }
                    else
                    {
                        return true; // 沒有讀到資料 = 不需要平行運行 = 平行運行已完成
                    }
                }                
            }
            if (_taskInfo2 != null)
            {
                bool numberLegit = CheckNumberLegit(_taskInfo2.agvid);
                if (!numberLegit)
                {
                    return false;
                }
                bool carDoneWork = CarWorkCheck(_taskInfo2.agvid, "out", _taskInfo2);
                if (!carDoneWork)
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// 自動單的平行運作，會先判斷有沒有需要平行運作(理論上只能用在1 -> 3 跟 2 -> 3)
        /// </summary>
        private bool CallOtherAGV_Auto()
        {
            string checkSql = @"
                    SELECT TOP 1 *
                    FROM WCS_Task
                    WHERE compid = @compid
                      AND siteid = @siteid
                      AND NOT (wcstono = @wcstono AND wcstosno = @wcstosno)
                    ORDER BY allseq ASC";
            using (SqlCommand cmd = new SqlCommand(checkSql, conn))
            {
                // 加入參數
                cmd.Parameters.AddWithValue("@compid", compid);
                cmd.Parameters.AddWithValue("@siteid", siteid);
                cmd.Parameters.AddWithValue("@wcstono", _taskInfo.wcstono);
                cmd.Parameters.AddWithValue("@wcstosno", _taskInfo.wcstosno);

                // 讀資料
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        _taskInfo2 = new TaskInfo
                        {
                            compid = reader["compid"]?.ToString() ?? "",
                            siteid = reader["siteid"]?.ToString() ?? "",
                            wcstono = reader["wcstono"]?.ToString() ?? "",
                            wcstosno = Convert.ToInt32(reader["wcstosno"]),
                            materid = reader["materid"]?.ToString() ?? "",
                            aisleno = Convert.ToInt32(reader["aisleno"]),
                            bayno = Convert.ToInt32(reader["bayno"]),
                            levelno = Convert.ToInt32(reader["levelno"]),
                            qty = Convert.ToDecimal(reader["qty"]),
                            alrqty = Convert.ToDecimal(reader["alrqty"]),
                            agvid = reader["agvid"]?.ToString() ?? "",
                            movetype = Convert.ToInt32(reader["movetype"]),
                            asrstype = reader["asrstype"]?.ToString() ?? "",
                            PLCstart = reader["PLCstart"]?.ToString() ?? "",
                            PLCPlate = reader["PLCPlate"]?.ToString() ?? "",
                            PLCthickness = Math.Round(Convert.ToDecimal(reader["PLCthickness"]) * 10,
                                                  MidpointRounding.AwayFromZero).ToString(),
                            createdate = reader["createdate"] != DBNull.Value
                            ? (DateTime?)reader["createdate"]
                            : null,
                            agvidin = reader["agvidin"]?.ToString() ?? "",
                            maisleno = Convert.ToInt32(reader["maisleno"]),
                            mbayno = Convert.ToInt32(reader["mbayno"]),
                            mlevelno = Convert.ToInt32(reader["mlevelno"]),
                            mPLCPlate = reader["mPLCPlate"]?.ToString() ?? ""
                        };
                    }
                    else
                    {
                        tbPar.Text += "沒讀到資料";
                        return true; // 沒有讀到資料 = 不需要平行運行
                    }
                }                
            }
            // 有讀到資料的話要更新狀態
            if(_taskInfo2 != null)
            {
                tbPar.Text += "有讀到資料";
                UpdateOrderStatus(compid, siteid, _taskInfo2.wcstono, _taskInfo2.wcstosno);
            }
            // 自動單要平行分兩種，一種就是同一個調撥單的下一個項目，一個是不同工單
            // 若是下一筆還是同個調撥單號的話
            if (_taskInfo2 != null && _taskInfo2.wcstono == _taskInfo.wcstono)
            {                
                _taskInfo2.agvid = _taskInfo.agvid == "car1" ? "car2" : "car1"; // 要把車變成相反邊
                tbPar.Text += $"自動單平行{_taskInfo2.agvid}";
                UpdateAgvId(compid, siteid, _taskInfo2.wcstono, _taskInfo2.wcstosno, _taskInfo2.agvid); // 更新同筆調撥單下一個項目的agvid欄位
                bool numberLegit = CheckNumberLegit(_taskInfo2.agvid);
                if (!numberLegit)
                {
                    return false;
                }
                bool carDoneWork = CarWorkCheck(_taskInfo2.agvid, "out", _taskInfo2);
                if (!carDoneWork)
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
            // 不同調撥單的情況
            else if (_taskInfo2 != null && _taskInfo2.wcstono != _taskInfo.wcstono)
            {
                // 就要先看下一個調撥單的出庫車指定是不是相反邊
                // 兩台車用一樣的 -> 不作業
                if (_taskInfo2.agvid == _taskInfo.agvid)
                {
                    return true;
                }
                string nextPLCstart = _taskInfo2.asrstype == "0" ? "C2" : "Y2";
                // 更新 WCS_Task，主要更新PLCstart(可觀望有無必要)
                string updateNextStartSql = @"
                                    UPDATE WCS_Task
                                    SET PLCstart = @nextPLCstart
                                    WHERE compid = @compid AND siteid = @siteid AND wcstono = @wcstono AND wcstosno = @wcstosno";

                using (SqlCommand updateCmd = new SqlCommand(updateNextStartSql, conn))
                {
                    updateCmd.Parameters.AddWithValue("@nextPLCstart", nextPLCstart);
                    updateCmd.Parameters.AddWithValue("@compid", compid);
                    updateCmd.Parameters.AddWithValue("@siteid", siteid);
                    updateCmd.Parameters.AddWithValue("@wcstono", _taskInfo2.wcstono);
                    updateCmd.Parameters.AddWithValue("@wcstosno", _taskInfo2.wcstosno);
                    updateCmd.ExecuteNonQuery();
                }
                // 開始跑車運作的流程
                bool numberLegit = CheckNumberLegit(_taskInfo2.agvid);
                if (!numberLegit)
                {
                    return false;
                }
                bool carDoneWork = CarWorkCheck(_taskInfo2.agvid, "out", _taskInfo2);
                if (!carDoneWork)
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
            tbPar.Text += "啥都沒做就return";
            return false;
        }
        /// <summary>
        /// 更新WCS_Task的agvid欄位，for自動單平行運作
        /// </summary>
        /// <param name="compid">公司ID</param>
        /// <param name="siteid">廠別ID</param>
        /// <param name="wcstono">調撥單號</param>
        /// <param name="wcstosno">調撥序號</param>
        /// <param name="agvid">車號</param>
        void UpdateAgvId(string compid, string siteid, string wcstono, int wcstosno, string agvid)
        {
            string sql = @"
                UPDATE WCS_Task
                SET agvid = @agvid,
                    PLCstart = @PLCstart
                WHERE compid = @compid
                  AND siteid = @siteid
                  AND wcstono = @wcstono
                  AND wcstosno = @wcstosno";

            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@agvid", agvid);
                cmd.Parameters.AddWithValue("@PLCstart", "Y2");
                cmd.Parameters.AddWithValue("@compid", compid);
                cmd.Parameters.AddWithValue("@siteid", siteid);
                cmd.Parameters.AddWithValue("@wcstono", wcstono);
                cmd.Parameters.AddWithValue("@wcstosno", wcstosno);

                cmd.ExecuteNonQuery();
            }
        }

    }
}
