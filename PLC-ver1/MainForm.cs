using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using Ping9719.IoT;
using Ping9719.IoT.PLC;
using System.Data;
using static PLC_ver1.Program;

namespace PLC_ver1
{
    public partial class MainForm : Form
    {
        //publib宣告程式中常用的變數
        public static MitsubishiMcClient client;
        public TaskInfo _taskInfo = null;
        public TaskInfo _taskInfo2 = null;
        public string plcIp;
        public int plcPort;
        public int loopInterval;
        public string userId;
        public string compid;
        public string siteid;
        public int plcAction;
        public int errorLoopInterval;
        public bool pcUsing = false;
        public LogHelper log = new LogHelper();

        public string testMsg = "";

        // UI 日誌管理器
        private UILogger debugLogger;      // 用於 tbTestMsg (除錯追蹤)
        private SimpleUILogger countLogger; // 用於 tbCount (作業進度)

        //資料庫連線
        private SqlConnection conn;
        public MainForm()
        {
            InitializeComponent();

            // 初始化 UI Logger (需要在 InitializeComponent 之後)
            debugLogger = new UILogger(tbTestMsg, maxLines: 1000, showTimestamp: true);
            countLogger = new SimpleUILogger(tbCount, maxLines: 500);

            //config中的參數設定
            plcIp = ConfigurationHelper.GetPLCIP();
            plcPort = ConfigurationHelper.GetPLCPort();
            loopInterval = ConfigurationHelper.GetLoopInterval();
            userId = ConfigurationHelper.GetUserId();
            compid = ConfigurationHelper.GetCompId();
            siteid = ConfigurationHelper.GetSiteId();
            errorLoopInterval = ConfigurationHelper.GetErrorLoopInterval();
            plcAction = 0; //先讓"PLC目前動作" 為"非1"(沒有在吸盤作用)

            //PLC連線
            client = new MitsubishiMcClient(MitsubishiVersion.A_1E, plcIp, plcPort, 3000);

            //根據連接字串連線資料庫並開啟
            string connStr = ConfigurationHelper.GetConnectionString();
            conn = new SqlConnection(connStr);
            conn.Open();

            //嘗試連線PLC
            IoTResult result = client.Open();
            if (result.IsSucceed)
            {                           
                getAllPLCData();
                pcUsing = client.ReadBoolean("M4000").Value;
                //主流程Timer設定
                ioTimer.Interval = loopInterval; //每"指定時間"讀一次
                ioTimer.Tick += PLCRead; //綁定事件
                ioTimer.Start();  //啟動 Timer

                //吸盤Timer設定
                suckerTimer.Interval = loopInterval; //每"指定時間"讀一次
                suckerTimer.Tick += SuckerRead; //綁定事件

                //讀取error的Timer設定
                errorTimer.Interval = errorLoopInterval; //每"指定時間"讀一次
                errorTimer.Tick += ErrorRead;
                errorTimer.Start();
            }

        }
        public void PLCRead(object sender, EventArgs e)
        {                  
            getAllPLCData();
            bool error = client.ReadBoolean("M150").Value;
            bool onSiteActioning = client.ReadBoolean("M4013").Value; // 看是否現場人員操作中
            if (error)
            {
                var errors = PlcErrorMessages.ReadAllError();
                HandlePlcError(errors);
                return;
            }
            else if (onSiteActioning)
            {
                HandleOnSiteActioning();
                return;
            }
            else
            {
                try
                {
                    HandlePlcNormal_Start();
                    HandlePlcNormal();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("錯誤：" + ex.Message);
                }
            }

        }
     
        public bool suckerWorking = false; //吸盤是否正在作業用的flag(避免重複寫入)
        public bool parCheck = false; // 是否平行檢查旗標
        public bool car1WorkingLogged = false; // 車一動作中是否已記錄
        public bool car2WorkingLogged = false; // 車二動作中是否已記錄
        public bool suckerWorkingLogged = false; // 吸盤動作中是否已記錄

        public void SuckerRead(object sender, EventArgs e)
        {
            debugLogger.Debug("在吸盤事件中剛開始");
            var suckerAddress = MappingManager.suckerConfig;
            getAllPLCData();
            //在吸盤事件中一樣要注意有沒有錯誤發生。
            bool error = client.ReadBoolean("M150").Value;
            bool suckerReady = client.ReadBoolean(suckerAddress.suckerReady).Value;
            bool onSiteActioning = client.ReadBoolean("M4013").Value; // 看是否現場人員操作中
            bool isStop = CheckUIStop(); // 2025/12/26 Alan : 多判斷一個是不是緊急停止，因為現場有按了之後該次片數會算的錯誤，我猜是因為剛好tick跑到這裡然後沒有應對
            
            if (error)
            {
                var errors = PlcErrorMessages.ReadAllError();
                HandlePlcError(errors);
                return;
            }
            else if (onSiteActioning)
            {
                HandleOnSiteActioning();
                return;
            }
            else if(!suckerReady || isStop)
            {
                ResetCustomFlag();
                return;
            }
            else
            {
                //手動單的情況(傑群基本不會跑到這裡，因為他們手動單不跑自動吸盤)
                if (_taskInfo.asrstype == "0" && _taskInfo.alrqty != _taskInfo.qty)
                {
                    //根據車輛來啟動吸盤到車吸料
                    if (_taskInfo.agvid == "car1" && !suckerWorking)
                    {
                        debugLogger.Info("啟動吸盤M1410");
                        ConfirmActivate(suckerAddress.oneToThree); //確保啟動吸盤到車一吸料
                        plcAction = 1; //PLC動作變為1(吸盤做動)                     
                    }
                    else if (_taskInfo.agvid == "car2" && !suckerWorking)
                    {
                        debugLogger.Info("啟動吸盤M1411");
                        ConfirmActivate(suckerAddress.twoToThree); //確保啟動吸盤到車二吸料
                        plcAction = 1; //PLC動作變為1(吸盤做動)
                    }
                    
                    //看是否完成來執行邏輯
                    bool finishOnce = client.ReadBoolean(suckerAddress.finishOnce).Value;
                    if (finishOnce)
                    {
                        suckerTimer.Stop(); //停用吸盤事件，因為要回主Loop
                        _taskInfo.alrqty++; //完成數量+1

                        countLogger.Append($"吸盤完成動作!    已完成數量 : {_taskInfo.alrqty} {(_taskInfo.movetype == 1 ? "入庫數量" : "出庫數量")} {(_taskInfo.alrqty == _taskInfo.qty ? "完成" : "未完成")}\r\n");
                        suckerWorking = false; //吸盤完成所以把此變數變為false，才有辦法再下啟動吸盤
                        suckerWorkingLogged = false; // 重置吸盤動作中記錄flag
                        // 如果是自動單且沒有平行運作的情況，也重置 flag
                        if (_taskInfo.asrstype == "1" && !parCheck)
                        {
                            taskRunningA = false;
                        }

                        //若還沒達到這單需要的數量的情況
                        if (_taskInfo.alrqty != _taskInfo.qty)
                        {
                            UpdateOrderAlrqty(_taskInfo.qty, _taskInfo.alrqty, _taskInfo.wcstono, _taskInfo.wcstosno, _taskInfo.movetype.Value); //更新Order表的資訊
                            ioTimer.Start(); //重啟主事件
                            return;
                        }
                        //已經完成這單所需數量的情況
                        else if (_taskInfo.alrqty == _taskInfo.qty)
                        {
                            UpdateOrderAlrqty(_taskInfo.qty, _taskInfo.alrqty, _taskInfo.wcstono, _taskInfo.wcstosno, _taskInfo.movetype.Value); //更新Order表的資訊
                            Reset();
                            plcAction = 0; //把PLC目前動作變回0(非吸盤動作)
                            ioTimer.Start(); //重回主事件。
                        }
                    }
                }
                //自動單的情況
                else if (_taskInfo.asrstype == "1" && _taskInfo.alrqty != _taskInfo.qty)
                {
                    #region --- 根據車輛來啟動吸盤 ---

                    client.Write("D930", int.Parse(_taskInfo.PLCthickness)); //啟動吸盤前先給板厚，觀望一下直接用_taskInfo會不會通
                    //車一到車二
                    if (_taskInfo.agvid == "car1" && _taskInfo.agvidin == "car2" && !suckerWorking)
                    {
                        debugLogger.Info($"啟動吸盤{suckerAddress.oneToTwo}");
                        ConfirmActivate(suckerAddress.oneToTwo); //啟動吸盤
                        log.WriteWCSLog(_taskInfo, conn, "吸盤啟動");
                        plcAction = 1; //PLC動作變為1(吸盤做動)
                        suckerWorking = true;
                    }
                    //車二到車一
                    else if (_taskInfo.agvid == "car2" && _taskInfo.agvidin == "car1" && !suckerWorking)
                    {
                        debugLogger.Info($"啟動吸盤{suckerAddress.twoToOne}");
                        ConfirmActivate(suckerAddress.twoToOne); //啟動吸盤
                        log.WriteWCSLog(_taskInfo, conn, "吸盤啟動");
                        plcAction = 1; //PLC動作變為1(吸盤做動)
                        suckerWorking = true;
                    }
                    //車一到車三
                    else if (_taskInfo.agvid == "car1" && _taskInfo.agvidin == "car3" && !suckerWorking)
                    {
                        debugLogger.Info($"啟動吸盤{suckerAddress.oneToThree}");
                        ConfirmActivate(suckerAddress.oneToThree);
                        log.WriteWCSLog(_taskInfo, conn, "吸盤啟動");
                        parCheck = true;                     
                        plcAction = 1; //PLC動作變為1(吸盤做動)
                        suckerWorking = true;
                    }
                    //車二到車三
                    else if (_taskInfo.agvid == "car2" && _taskInfo.agvidin == "car3" && !suckerWorking)
                    {
                        debugLogger.Info($"啟動吸盤{suckerAddress.twoToThree}");
                        ConfirmActivate(suckerAddress.twoToThree);
                        log.WriteWCSLog(_taskInfo, conn, "吸盤啟動");
                        parCheck = true;
                        plcAction = 1; //PLC動作變為1(吸盤做動)
                        suckerWorking = true;
                    }
                    // 只有移到車三時可以讓一車二車平行運作
                    if (parCheck)
                    {
                        if(CallOtherAGV_Auto())
                        {
                            parCheck = false;
                            taskRunningA = false; // 2026/2/2 Alan : 平行回傳成功後才可把旗標降下
                        }
                    }
                    #endregion --- 根據車輛來啟動吸盤 ---

                    // 檢查吸盤是否正在動作中並記錄一次
                    bool suckerActive = client.ReadBoolean(suckerAddress.isWorking).Value;
                    if (suckerActive && !suckerWorkingLogged)
                    {
                        log.WriteWCSLog(_taskInfo, conn, "吸盤動作中");
                        suckerWorkingLogged = true;
                    }

                    bool finishOnce = client.ReadBoolean(suckerAddress.finishOnce).Value;
                    debugLogger.Debug($"在檢查吸盤是否完成: {(finishOnce ? "是" : "否")}");
                    if (finishOnce)
                    {
                        suckerTimer.Stop(); //停用吸盤事件，因為要回主Loop
                        _taskInfo.alrqty++; //完成數量+1
                        log.WriteWCSLog(_taskInfo, conn, "吸盤完成一次"); // 吸盤完成後要寫一次log
                        countLogger.Append($"吸盤完成動作!    {_taskInfo.wcstono}已完成數量 : {_taskInfo.alrqty} {(_taskInfo.movetype == 1 ? "入庫數量" : "出庫數量")} {(_taskInfo.alrqty == _taskInfo.qty ? "完成" : "未完成")}\r\n");
                        suckerWorking = false; //吸盤完成所以把此變數變為false，才有辦法再下啟動吸盤
                        suckerWorkingLogged = false; // 重置吸盤動作中記錄flag
                        //若還沒達到這單需要的數量的情況
                        if (_taskInfo.alrqty != _taskInfo.qty)
                        {
                            UpdateOrderAlrqty(_taskInfo.qty, _taskInfo.alrqty, _taskInfo.wcstono, _taskInfo.wcstosno, _taskInfo.movetype.Value); //更新Order表的資訊
                            ioTimer.Start(); //重啟主事件
                            return;
                        }
                        //已經完成這單所需數量的情況
                        else if (_taskInfo.alrqty == _taskInfo.qty)
                        {
                            log.WriteWCSLog(_taskInfo, conn, "工單完成"); // 工單完成後要寫一次log
                            UpdateOrderAlrqty(_taskInfo.qty, _taskInfo.alrqty, _taskInfo.wcstono, _taskInfo.wcstosno, _taskInfo.movetype.Value); //更新Order表的資訊
                            Reset(); //把一些IO寫回預設狀況
                            countLogger.Clear(); // 數量完成後把tb清空
                            debugLogger.Clear(); // 數量完成後把tb清空
                            plcAction = 0; //把PLC目前動作變回0(非吸盤動作)
                            ioTimer.Start(); //重回主事件。
                        }
                    }
                }
            }
        }

        public void ErrorRead(object sender, EventArgs e)
        {
            bool error = client.ReadBoolean("M150").Value;
            bool onSiteActioning = client.ReadBoolean("M4013").Value; // 看是否現場人員操作中
            if (error)
            {
                var errors = PlcErrorMessages.ReadAllError();
                HandlePlcError(errors);
                return;
            }
            else if (onSiteActioning)
            {
                HandleOnSiteActioning();
                return;
            }
            // 2025/12/22 Alan : 沒檢查到錯誤時，如果Timer是關著的要再啟動
            else
            {
                if(!ioTimer.Enabled && !suckerTimer.Enabled)
                {
                    debugLogger.Info("主流程重啟");
                    ioTimer.Start();
                }                
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(_taskInfo.agvid == "car1")
            {
                client.Write("M4001", true);
            }
            else
            {
                client.Write("M4002", true);
            }                
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //shouldRefreshDGV = true;
            client.Write("M4003", true);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (_taskInfo.agvid == "car1")
            {
                client.Write("M4004", true);
            }
            else if (_taskInfo.agvid == "car2")
            {
                client.Write("M4005", true);
            }
        }

        private void btn_PLCRead_Click(object sender, EventArgs e)
        {
            getAllPLCData();
        }
    }
}
