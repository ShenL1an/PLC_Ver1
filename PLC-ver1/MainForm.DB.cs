using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PLC_ver1
{
    public partial class MainForm
    {
        /// <summary>
        /// 更新訂單狀態
        /// </summary>
        /// <param name="compid">公司ID</param>
        /// <param name="siteid">廠別ID</param>
        /// <param name="wcsmno">調撥單號</param>
        /// <param name="wcsmsno">調撥序號</param>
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
        /// <summary>
        /// 更新訂單已完成數量及狀態
        /// </summary>
        /// <param name="qty">目標數量</param>
        /// <param name="alrqty">以完成數量</param>
        /// <param name="wcstono">調撥單號</param>
        /// <param name="wcstosno">調撥序號</param>
        /// <param name="movetype">出庫或入庫</param>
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
                    else if (nextAsrsType == "0" && nextPLCstart == "C2")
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

        /// <summary>
        /// 檢查UI是否有按下緊急停止按鈕
        /// </summary>
        /// <returns>true等於有按，否則false</returns>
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
        /// <summary>
        /// 檢查車子是否透過主畫面上方的"呼叫車輛"被呼叫
        /// </summary>
        /// <returns>status是Call就是true反之為false</returns>
        private bool CheckCarCalling()
        {
            string checkSql = @"
                SELECT TOP 1 *
                FROM WCS_PLC_Status
                where compid = @compid AND siteid = @siteid AND webstatus = 'Call'";
            using (SqlCommand cmd = new SqlCommand(checkSql, conn))
            {
                // 加入參數
                cmd.Parameters.AddWithValue("@compid", compid);
                cmd.Parameters.AddWithValue("@siteid", siteid);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
        }
        /// <summary>
        /// 從PLC_Status把變數塞滿，有些地方可能要注意會不會出錯，但主要是要拿(用車，列、行、層)
        /// </summary>
        private void FillTaskInfoWithStatus()
        {
            string sql = @"
                SELECT TOP 1 *
                FROM WCS_PLC_Status
                WHERE compid = @compid AND siteid = @siteid";

            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@compid", compid);
                cmd.Parameters.AddWithValue("@siteid", siteid);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    //上面的sql有select到才會有read
                    if (reader.Read())
                    {
                        _taskInfo = new TaskInfo
                        {
                            compid = reader["compid"]?.ToString() ?? "",
                            siteid = reader["siteid"]?.ToString() ?? "",
                            aisleno = Convert.ToInt32(reader["aisleno"]),
                            bayno = Convert.ToInt32(reader["bayno"]),
                            levelno = Convert.ToInt32(reader["levelno"]),                            
                            agvid = reader["agvid"]?.ToString() ?? "",
                            asrstype = "0",
                            PLCstart = "C",
                            PLCPlate = "1",
                            mPLCPlate = "1",
                            createdate = reader["createdate"] != DBNull.Value
                                ? (DateTime?)reader["createdate"]
                                : null,
                        };
                    }
                }
            }
        }
        /// <summary>
        /// 車子完成呼叫後要呼叫的funcion，主要是清空狀態
        /// </summary>
        private void HandalCallCarFinish()
        {
            string sql = @"
                UPDATE WCS_PLC_Status
                SET webstatus = ''
                WHERE compid = @compid AND siteid = @siteid";
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@compid", compid);
                cmd.Parameters.AddWithValue("@siteid", siteid);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
