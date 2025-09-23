using DrawDisplayLib;
using Macro;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Macro
{
    public partial class frmMain : Form
    {
        public delegate void FormDelegate(SendMsg nMode, string nMsg);
        public FormDelegate SendMessage = new FormDelegate(FormMessage);
        public static Thread m_Thread = new Thread(new ThreadStart(ThreadProcess));
        public bool bDebug;
        public bool bDisplayAlarmList;
        public Stopwatch nRunTime = new Stopwatch();
        Stopwatch nStopTime = new Stopwatch();
        Stopwatch nErrTime = new Stopwatch();
        CurrModeID LastCurrMode = CurrModeID.ID_LOADING;
        public Stopwatch nCycleTime = new Stopwatch();
        bool bIdleTimeCheck;
        int nIdleCurrModeSet = -1;
        int nIdleTimeSet = 0;
        int nErrorIdleTimeSet = 0;
        public int nIdleTime = 0;
        public int nErrIdleTime = 0;
        public List<double> ListCycle = new List<double>();
        int nTimer = 0;
        long nStopTimer = 0;
        int m_nSocketStep = 0;
        Stopwatch m_nSocketTime = new Stopwatch();
        public Panel[] pan_Cam;
        public DrawDisplay[] m_CamView = new DrawDisplay[(int)eCam.Count];
        Label[] lbl;
        Button[] btn;
        TabPage[] tp;
        AreaIndex[] m_UnitArea = new AreaIndex[300];
        public float fUnitWidth = 0;
        public float fUnitHeight = 0;
        public static void ThreadProcess()
        {
            gMC.IniRun = true;
            gMC.WorkLevel = 0;

            while (gMC.Exit == false)
            {
                gProcess.MainThread();
                Thread.Sleep(1);
                Application.DoEvents();
            }
        }
        public static void FormMessage(SendMsg nMode, string nMsg = "")
        {
            try
            {
                switch (nMode)
                {
                    case SendMsg.FrameFormMove:
                        if (gMC.FormLeft)
                            gFrm.Main.MdiParent.Left = -8;
                        else
                            gFrm.Main.MdiParent.Left = 1280;

                        gFrm.Main.FormInitialize();
                        break;

                    case SendMsg.ErrorMsg:  //Error Message
                        if (nMsg == "0")
                        {
                            if (gFrm.Error != null)
                            {
                                gFrm.Error.Close();
                                gFrm.Error = null;
                            }
                        }
                        else if (nMsg == "1")
                        {
                            gFrm.Error = new frmError();
                            gFrm.Error.Show();

                            gFrm.Main.AddAlarmList();
                        }
                        else if (nMsg == "2")
                        {
                            frmError newForm = new frmError();
                            newForm.Show();
                        }
                        break;

                    case SendMsg.MsgBox:  //Msg Box
                        if (gMsg.FormType == FormType.Normal)
                        {
                            gFrm.Msg = new frmMsg();
                            gFrm.Msg.Show();
                        }
                        else
                        {
                            gFrm.Msg = new frmMsg();
                            gFrm.Msg.ShowDialog();
                        }

                        break;

                    case SendMsg.MainList:  //Main List Log
                        try
                        {
                            gFrm.Main.lst_Log.Items.Add(nMsg);
                            gFrm.Main.lst_Log.TopIndex = gFrm.Main.lst_Log.Items.Count - 1;

                            if (gFrm.Main.lst_Log.Items.Count > 1000)
                            {
                                gFrm.Main.lst_Log.Items.Clear();
                            }
                        }
                        catch
                        {

                        }
                        break;

                    case SendMsg.UpdateDisplay:  //Update Control
                        if (gMC.Window == WindowID.ID_TEACHING)
                        {
                            if (nMsg == "0")
                            {
                            }
                        }
                        gFrm.Main.UserLevelSetting();
                        gFrm.Main.DisplaySetting();
                        break;

                    case SendMsg.BringToFront:
                        if (gMC.CurrMode == CurrModeID.ID_ERROR)
                        {
                            if (gFrm.Error != null)
                            {
                                gFrm.Error.BringToFront();
                            }
                        }
                        if (gFrm.Msg != null)
                        {
                            gFrm.Msg.BringToFront();
                        }
                        if (gFrm.IdleReason != null)
                        {
                            gFrm.IdleReason.BringToFront();
                        }
                        if (gFrm.IdleReason != null)
                        {
                            gFrm.IdleReason.BringToFront();
                        }
                        if (gFrm.ManualInput != null)
                        {
                            gFrm.ManualInput.BringToFront();
                            return;
                        }
                        break;

                    case SendMsg.ServerMsg:
                        if (gFrm.ServerMsg == null)
                        {
                            gFrm.ServerMsg = new frmServerMsg();
                            gFrm.ServerMsg.Show();
                        }

                        gFrm.ServerMsg.BringToFront();
                        gFrm.ServerMsg.FormInitialize();
                        gFrm.ServerMsg.AddTerminalMsgList();
                        break;

                    case SendMsg.IniProgress:
                        if (gMC.CurrMode == CurrModeID.ID_ORIGIN)
                        {
                            if (gFrm.Main.progressBar_Ini.Visible == false)
                            {
                                gFrm.Main.progressBar_Ini.Value = 0;
                                gFrm.Main.progressBar_Ini.Visible = true;
                            }
                            else
                            {
                                if (gFrm.Main.progressBar_Ini.Value < gFrm.Main.progressBar_Ini.Maximum)
                                    gFrm.Main.progressBar_Ini.Value++;
                                break;
                            }
                        }
                        else
                        {
                            gFrm.Main.progressBar_Ini.Visible = false;
                        }
                        break;


                    case SendMsg.UpdateCycleTime:  //Update CycleTime
                        try
                        {
                            int nTrayCnt = 0;
                            int nUnitUnloadCnt = 0;

                            if (gUse.DryRun)
                            {
                                nTrayCnt = (int)gMC.QtyTrayOut;
                                nUnitUnloadCnt = (int)gMC.QtyOut;
                            }
                            else
                            {
                                nTrayCnt = (int)gMC.Lot.QtyTrayOut;
                                nUnitUnloadCnt = (int)gMC.Lot.QtyOut;
                            }

                            if (gFrm.Main.nRunTime.ElapsedMilliseconds != 0 && nUnitUnloadCnt != 0)
                                gFrm.Main.lbl_Dgt_UPH.Text = gMC.LotUPH_RT = string.Format("{0:f1}", Convert.ToDouble(3600) * Convert.ToDouble(nUnitUnloadCnt) / (gFrm.Main.nRunTime.ElapsedMilliseconds / 1000));

                            if (nTrayCnt > 0)
                            {
                                int nULDDeviceCnt = Convert.ToInt32(nMsg);
                                double dCycle = ((int)gFrm.Main.nCycleTime.ElapsedMilliseconds / nULDDeviceCnt) / 1000.0;

                                if (gFrm.Main.ListCycle == null)
                                    gFrm.Main.ListCycle = new List<double>();

                                gFrm.Main.ListCycle.Add(dCycle);

                                double dCycleAvg = gFrm.Main.ListCycle.Average();
                                gFrm.Main.lbl_Dgt_Cycle.Text = ((double)gFrm.Main.nCycleTime.ElapsedMilliseconds / 1000).ToString("F1");

                                gFrm.Main.lst_Cycle.Items.Insert(0, ((double)gFrm.Main.nCycleTime.ElapsedMilliseconds / 1000).ToString("F1"));

                                gFrm.Main.lbl_Dgt_UPH_Cycle.Text = gMC.LotUPH = string.Format("{0:F1}", 3600 / (dCycleAvg));

                                gData.SaveLog(string.Format("[Cycle Time] {0}", gFrm.Main.lbl_Dgt_Cycle.Text));
                                gData.SaveSequenceLog(eSequencePart.CYCLE_TIME, "Tray Unloading Cycle", (int)(dCycleAvg * 1000));
                            }

                            gFrm.Main.CycleTimeReset();
                        }
                        catch
                        {

                        }
                        break;

                    case SendMsg.LotStart:
                        gFrm.Main.ListCycle = new List<double>();
                        gFrm.Main.TimeReset();

                        gFrm.Main.txt_HandBarcode.Text = "";
                        break;

                    case SendMsg.HandBarcode:
                        try
                        {
                            gFrm.Main.txt_HandBarcode.Text = nMsg;

                            if (gUse.EQPStateReportNew && !gMC.Lot.Loaded && gMC.CurrMode == CurrModeID.ID_MANUAL)
                            {
                                gMES.SetNewEquipmentStateChange(eEQPStateNew.IdleStarved);
                            }
                        }
                        catch
                        {

                        }
                        break;

                    case SendMsg.UpdateMarkResult:
                        try
                        {
                            if (gMC.Window == WindowID.ID_TEACHING)
                            {
                                gFrm.Teach.SetMarkResult();
                            }
                        }
                        catch
                        {

                        }
                        break;

                    case SendMsg.ViewStrip:
                        try
                        {
                            gFrm.Main.ViewStrip();
                        }
                        catch
                        {

                        }
                        break;

                    case SendMsg.ShowTransmissionMessage:
                        if (string.IsNullOrEmpty(nMsg))
                        {
                            if (gFrm.Msg != null && gFrm.Msg.Visible)
                            {
                                if (gFrm.Msg.InvokeRequired)
                                {
                                    gFrm.Msg.Invoke(new Action(() => {
                                        gFrm.Msg.Close();
                                        gFrm.Msg = null;
                                    }));
                                }
                                else
                                {
                                    gFrm.Msg.Close();
                                    gFrm.Msg = null;
                                }
                            }
                        }
                        else
                        {
                            if (gFrm.Msg != null && gFrm.Msg.Visible)
                            {
                                if (gFrm.Msg.InvokeRequired)
                                {
                                    gFrm.Msg.Invoke(new Action(() => {
                                        gFrm.Msg.lbl_Msg.Text = nMsg;
                                        gFrm.Msg.BringToFront();
                                    }));
                                }
                                else
                                {
                                    gFrm.Msg.lbl_Msg.Text = nMsg;
                                    gFrm.Msg.BringToFront();
                                }
                            }
                            else
                            {
                                gMsg.Title = gMC.Language == eLanguage.Korean ? "데이터 전송 상태" : "Data Transmission Status";
                                gMsg.Msg = nMsg;
                                gMsg.BtnMode = -1;  // 버튼 없음
                                gMsg.FormType = FormType.Normal;
                                gMsg.FormLoad = true;

                                gData.SaveLog(string.Format("[Transmission] {0}", nMsg));

                                if (gFrm.Main.InvokeRequired)
                                {
                                    gFrm.Main.Invoke(new Action(() => {
                                        gFrm.Msg = new frmMsg();
                                        gFrm.Msg.Show();
                                    }));
                                }
                                else
                                {
                                    gFrm.Msg = new frmMsg();
                                    gFrm.Msg.Show();
                                }
                            }
                        }
                        break;
                }
            }
            catch
            {
            }
        }

        private void btn_Test_1_Click(object sender, EventArgs e)
        {
            gMC.HomeFinish = true;

            for (int i = 0; i < 20; i++)
            {
                gMC.Home[i] = true;
            }
        }

        private void btn_Test_2_Click(object sender, EventArgs e)
        {
            gSt.Shuttle = new TrayInfo();
            gSt.Shuttle.StartTime = DateTime.Now;
            gSt.Shuttle.Unit = new UnitInfo[(int)gDevice.XTray * (int)gDevice.YTray];

            if (!gUse.DryRun && !gManu.MarkingTest)
            {
                gSt.Shuttle.LotID = gMC.Lot.LotID;
            }
            else if (gUse.DryRun || gManu.MarkingTest)
            {
                if (gSeq.Manual.m_bMarkingTestUseLotMarkingData)
                    gSt.Shuttle.LotID = gMC.Lot.LotID;
                else
                    gSt.Shuttle.LotID = string.Format("TEST{0}", DateTime.Now.ToString("yyHHmmss"));
            }

            int i = 0;

            for (int y = 0; y < (int)gDevice.YTray; y++)
            {
                for (int x = 0; x < (int)gDevice.XTray; x++)
                {
                    if (!gUse.DryRun)
                        gSt.Shuttle.Unit[i].LotID = gSt.Shuttle.LotID;

                    gSt.Shuttle.Unit[i].PocketID = gData.DirectionPocketID(i, PocketDir.RightTopY, (int)gDevice.XTray, (int)gDevice.YTray);
                    gSt.Shuttle.Unit[i].DeviceNo = i;

                    if (gManu.Remaining && gManu.RemainingMap.Length == (gDevice.XTray * gDevice.YTray))
                    {
                        if (gManu.RemainingMap.Substring(i, 1) == "1")
                        {
                            gSt.Shuttle.Unit[i].On = 1;
                            gSt.Shuttle.Map += "1";
                        }
                        else
                        {
                            gSt.Shuttle.Unit[i].On = 0;
                            gSt.Shuttle.Map += "0";
                        }
                    }
                    else
                    {
                        gSt.Shuttle.Map += "1";
                        gSt.Shuttle.Unit[i].On = 1;
                    }

                    i++;
                }
            }
            gFrm.Main.UpdateViewStrip();
        }

        private void btn_Test_3_Click(object sender, EventArgs e)
        {
            gErr.ErrorMessage(41);
            gUtil.MsgBox(gMC.ErrorCode.ToString() + " - " + gMC.ErrorName[gMC.ErrorCode], 11, TitleType.MsgChoice, FormType.Normal, BtnType.YesNo, "재시도", "트레이 배출");

        }


        private void btn_MBOMTest_Click(object sender, EventArgs e)
        {
            try
            {
                if (gMBOM.Items == null || gMBOM.Items.Count == 0)
                {
                    MessageBox.Show("MBOM 데이터가 없습니다.\nMBOM 관리에서 데이터를 추가하세요.", "MBOM Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                LotInfo tempLot = new LotInfo();
                tempLot.ConfigCode = txt_MBOMTestConfig.Text.Trim();
                tempLot.LENSID = txt_MBOMTestLENS1.Text.Trim();
                tempLot.VCMID = txt_MBOMTestVCM1.Text.Trim();
                tempLot.FILTERID = txt_MBOMTestFILTER1.Text.Trim();
                tempLot.FLEXID = txt_MBOMTestFLEX1.Text.Trim();
                tempLot.STIFFENERID = txt_MBOMTestSTIFFENER1.Text.Trim();

                LotInfo originalLot = gSeq.LD.m_LotStartLot;
                gSeq.LD.m_LotStartLot = tempLot;

                bool bResult = gSeq.LD.CheckLotMBOM();

                gSeq.LD.m_LotStartLot = originalLot;

                string sResult = bResult
                    ? string.Format("PASS\n{0}", tempLot.ConfigCode)
                    : string.Format("FAIL\n{0}", tempLot.ConfigCode);

                MessageBox.Show(sResult, "MBOM Test", MessageBoxButtons.OK,
                    bResult ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        public frmMain()
        {
            InitializeComponent();

            tab_Main.DrawMode = TabDrawMode.OwnerDrawFixed;
            tab_Camera.DrawMode = TabDrawMode.OwnerDrawFixed;

            lbl = new Label[] { lbl_0, lbl_1, lbl_2, lbl_3, lbl_4, lbl_5, lbl_6, lbl_7, lbl_8, lbl_9,
                                lbl_10, lbl_11, lbl_12, lbl_13, lbl_14, lbl_15, lbl_16, lbl_17, lbl_18, lbl_19,
                                lbl_20};

            btn = new Button[] {btn_OPStart, btn_OPStop, btn_OPInitial, btn_CycleStop,
                btn_Config, btn_Teaching, btn_IO, btn_Error, btn_Job, btn_History, btn_User, btn_Exit,
                btn_Reset_Time, btn_Reset_TotalCnt, btn_ResetAlarmHistory, btn_Reset_LotComplete, btn_Reset_InlineMode,
                btn_Manu_0, btn_Manu_1, btn_Manu_2,
                btn_IdleReason, btn_HostMsg, btn_LotReceive, btn_LotAbort, btn_LotComplete};

            tp = new TabPage[] { tabPage0, tabPage1, tabPage2, tabPage3 };
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            pan_Main.BringToFront();
            gMC.WorkLevel = 0;

            Assembly assemObj = Assembly.GetExecutingAssembly();
            m_Thread.Start();

            if (gFrm.Msg != null && gFrm.Msg.Visible)
            {
                gFrm.Msg.BringToFront();
            }

            this.KeyPreview = true;
        }

        public void FormInitialize()
        {
            pan_Cam = new Panel[] { pan_Cam_0, pan_Cam_1 };

            for (int i = 0; i < (int)eCam.Count; i++)
            {
                m_CamView[i] = new DrawDisplay(pan_Cam[i], false);

                m_CamView[i].ZoomRatioX = (float)pan_Cam[i].Width / (float)gVis.CamInfo[i].Width;
                m_CamView[i].ZoomRatioY = (float)pan_Cam[i].Height / (float)gVis.CamInfo[i].Height;
            }

            Assembly assemObj = Assembly.GetExecutingAssembly();
            lbl_Build.Text = assemObj.GetName().Version.Build.ToString();

            LoadLanguage(gMC.Language);

            DisplayAlarmList();
            DisplayLotInfo();
            DisplayLotCompleteInfo();
            UpdateDriveInfo("C", progressBarC, labelC);
            UpdateDriveInfo("D", progressBarD, labelD);
            ConfigureDataGridViewForCopy(dgv_LotInfo);
        }

        private void frmMain_KeyDown(object sender, KeyEventArgs e)
        {
            if (gMC.WorkLevel == 3 && e.Alt && e.KeyCode == Keys.S && gMC.CurrMode == CurrModeID.ID_MANUAL)
            {
                gUtil.MsgBox("Save Language?", 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);

                if (gMsg.MsgOk)
                {
                    SaveLanguage(gMC.Language);
                }
            }
            if (gMC.WorkLevel == 3 && e.Alt && e.KeyCode == Keys.L && gMC.CurrMode == CurrModeID.ID_MANUAL)
            {
                gUtil.MsgBox("Load Language?", 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);

                if (gMsg.MsgOk)
                {
                    LoadLanguage(gMC.Language);
                }
            }
        }

        private void btn_OPStart_Click(object sender, EventArgs e)
        {
            try
            {
                gDelay.DryRun_VisionAlign = Convert.ToInt64(txt_DryDelay_Align.Text);
                gDelay.DryRun_Marking = Convert.ToInt64(txt_DryDelay_Marking.Text);
                gDelay.DryRun_VisionDecode = Convert.ToInt64(txt_DryDelay_Decode.Text);
            }
            catch
            {

            }

            gOP.SetStart();
        }

        private void btn_OPStop_Click(object sender, EventArgs e)
        {
            gOP.SetStop();
        }

        private void btn_OPReset_Click(object sender, EventArgs e)
        {
            gOP.SetReset();
        }

        private void btn_OPInitial_Click(object sender, EventArgs e)
        {
            if (gMC.CurrMode == CurrModeID.ID_AUTO) return;

            if (gMC.Language == eLanguage.Korean)
                gUtil.MsgBox("전체 원점 복귀 하시겠습니까?", 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);
            else
                gUtil.MsgBox("Do you want to Origin?", 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);

            if (gMsg.MsgOk)
            {
                gOP.SetInitial();
            }
        }

        private void btn_Error_Click(object sender, EventArgs e)
        {
            if (gMC.IniRun) return;
            if (gMC.CurrMode == CurrModeID.ID_AUTO || gMC.CurrMode == CurrModeID.ID_ORIGIN) return;

            if (gFrm.Error != null)
            {
                gFrm.Error.BringToFront();
                return;
            }

            gFrm.Error = new frmError();
            gFrm.Error.Show();
        }

        private void btn_History_Click(object sender, EventArgs e)
        {
            if (gMC.IniRun) return;
            if (gMC.CurrMode == CurrModeID.ID_AUTO || gMC.CurrMode == CurrModeID.ID_ORIGIN) return;

            this.KeyPreview = false;

            frmHistory form = new frmHistory();

            form.MdiParent = this.MdiParent;
            form.Show();

            gData.SaveHMErrorLOG(eHMErrorEvent.HISTORY);
        }
        private void btn_Config_Click(object sender, EventArgs e)
        {
            if (gMC.IniRun) return;
            if (gMC.CurrMode == CurrModeID.ID_AUTO || gMC.CurrMode == CurrModeID.ID_ORIGIN) return;

            this.KeyPreview = false;

            if (gFrm.Config == null)
            {
                gFrm.Config = new frmConfig();

                gFrm.Config.MdiParent = this.MdiParent;
                gFrm.Config.Show();
            }
            else
            {
                gFrm.Config.BringToFront();
                gFrm.Config.FormInitialize();
            }
            gMC.Window = WindowID.ID_CONFIG;

            gData.SaveHMErrorLOG(eHMErrorEvent.CONFIG);
        }
        private void btn_Teaching_Click(object sender, EventArgs e)
        {
            if (gMC.IniRun) return;
            if (gMC.CurrMode == CurrModeID.ID_AUTO || gMC.CurrMode == CurrModeID.ID_ORIGIN) return;

            this.KeyPreview = false;

            if (gFrm.Teach == null)
            {
                gFrm.Teach = new frmTeach();

                gFrm.Teach.MdiParent = this.MdiParent;
                gFrm.Teach.Show();
            }
            else
            {
                gFrm.Teach.BringToFront();
                gFrm.Teach.FormInitialize();
            }

            gMC.Window = WindowID.ID_TEACHING;

            gData.SaveHMErrorLOG(eHMErrorEvent.TEACHING);
        }

        private void btn_IO_Click(object sender, EventArgs e)
        {
            if (gMC.IniRun) return;
            if (gMC.CurrMode == CurrModeID.ID_AUTO || gMC.CurrMode == CurrModeID.ID_ORIGIN) return;

            this.KeyPreview = false;

            gFrm.IO = new frmIO();

            gFrm.IO.MdiParent = this.MdiParent;
            gFrm.IO.Show();

            gData.SaveHMErrorLOG(eHMErrorEvent.IO);
        }

        private void btn_Job_Click(object sender, EventArgs e)
        {
            if (gMC.IniRun) return;
            if (gMC.CurrMode == CurrModeID.ID_AUTO || gMC.CurrMode == CurrModeID.ID_ORIGIN) return;

            if (gFrm.Job != null)
            {
                gFrm.Job.BringToFront();
                return;
            }

            gFrm.Job = new frmJob();
            gFrm.Job.Show();

            gData.SaveHMErrorLOG(eHMErrorEvent.MODEL);
        }
        private void btn_User_Click(object sender, EventArgs e)
        {
            if (gMC.IniRun) return;
            if (gMC.CurrMode == CurrModeID.ID_AUTO || gMC.CurrMode == CurrModeID.ID_ORIGIN) return;

            if (gFrm.User != null)
            {
                gFrm.User.BringToFront();
                return;
            }

            gFrm.User = new frmUser();
            gFrm.User.Show();

            gData.SaveHMErrorLOG(eHMErrorEvent.USER);
        }

        private void btn_Exit_Click(object sender, EventArgs e)
        {
            if (gMC.CurrMode == CurrModeID.ID_AUTO || gMC.CurrMode == CurrModeID.ID_ORIGIN) return;
            if (gMC.IniRun) return;

            if (gMC.Language == eLanguage.Korean)
                gUtil.MsgBox("종료 하시겠습니까?", 1, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);
            else
                gUtil.MsgBox("Do you want to exit program?", 1, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);

            if (!gMsg.MsgOk) return;

            try
            {
                gData.SaveLotInfo();
                gData.SaveCompletedLotInfo();
                gData.SaveDeviceInfo();
                gData.SaveConfigData();
                MarkedData.Instance.SaveData();
                gMC.adoConn.Close();
                gData.SaveHMErrorLOG(eHMErrorEvent.EXIT);
            }
            catch { }

            gIO.O_LampOn = false;

            if (gVis.LightCtrl.m_bOpened)
                gVis.LightCtrl.SetAllOff();

            for (int nCamNo = 0; nCamNo < (int)eCam.Count; nCamNo++)
            {
                try
                {
                    gVis.Cam[nCamNo].Dispose();
                }
                catch
                {
                }
            }

            VisionProcessCtrl.Instance.Dispose();
            Thread.Sleep(500);

            if (!gMC.BoardFail)
            {
                gAxis.Close();
            }

            if (gScan.m_Thread.IsAlive)
                gScan.m_Thread.Abort();

            if (m_Thread.IsAlive)
                m_Thread.Abort();

            Application.Exit();
            Process.GetCurrentProcess().Kill();
        }

        public void UserLevelSetting()
        {
            btn_History.Enabled = ((gLvl.MainHistory > gMC.WorkLevel) ? false : true);
            btn_Config.Enabled = ((gLvl.MainSetUp > gMC.WorkLevel) ? false : true);
            btn_Teaching.Enabled = ((gLvl.MainTeach > gMC.WorkLevel) ? false : true);
            btn_IO.Enabled = ((gLvl.MainIO > gMC.WorkLevel) ? false : true);
            btn_Job.Enabled = ((gLvl.MainJob > gMC.WorkLevel) ? false : true);
            btn_Exit.Enabled = ((gLvl.MainExit > gMC.WorkLevel) ? false : true);

            DisplaySetting();
        }

        private void Timer_Scan_Tick(object sender, EventArgs e)
        {
            if (Environment.TickCount > nTimer || nTimer == 0)
            {
                nTimer = Environment.TickCount + 500;
                gMC.Blink = !gMC.Blink;
            }
            if (gMC.IniRun) return;

            if (gMC.Window == WindowID.ID_CONFIG && gFrm.Config != null)
                gFrm.Config.BringToFront();
            else if (gMC.Window == WindowID.ID_TEACHING && gFrm.Teach != null)
                gFrm.Teach.BringToFront();
            else if (gMC.Window == WindowID.ID_CAMERA && gFrm.CamView != null)
                gFrm.CamView.BringToFront();

            TotalTimeCheck();
            CycleTime();
            IdleTime();
            DisDebugScreen();
            DisMainScreen();
            SocketStatus();
        }

        public void DisplaySetting()
        {
            //lbl_Use_Laser.Text = gUse.Laser ? "USE" : "SKIP";
            //lbl_Use_Laser.BackColor = gUse.Laser ? Color.Lime : Color.Red;
        }

        public void TimeReset()
        {
            LastCurrMode = CurrModeID.ID_LOADING;
            nRunTime = new Stopwatch();
            nStopTime = new Stopwatch();
            nErrTime = new Stopwatch();

            gFrm.Main.ListCycle = new List<double>();

            lbl_Dgt_UPH.Text = "0";
            lbl_Dgt_Cycle.Text = "0";
            lbl_Dgt_UPH.Text = "0";
            lst_Cycle.Items.Clear();
        }

        private void TotalTimeCheck()
        {
            try
            {
                if (gMC.CurrMode == CurrModeID.ID_ORIGIN)
                {
                    LastCurrMode = gMC.CurrMode;
                    nRunTime.Stop();
                    nErrTime.Stop();
                    nStopTime.Stop();
                }
                else if (gMC.CurrMode == CurrModeID.ID_AUTO && LastCurrMode != gMC.CurrMode)
                {
                    LastCurrMode = gMC.CurrMode;
                    nRunTime.Start();
                    nErrTime.Stop();
                    nStopTime.Stop();
                }
                else if (gMC.CurrMode == CurrModeID.ID_ERROR && LastCurrMode != gMC.CurrMode)
                {
                    LastCurrMode = gMC.CurrMode;
                    nRunTime.Stop();
                    nErrTime.Start();
                    nStopTime.Stop();
                }
                else if (gMC.CurrMode == CurrModeID.ID_MANUAL && LastCurrMode != gMC.CurrMode)
                {
                    LastCurrMode = gMC.CurrMode;
                    nRunTime.Stop();
                    nErrTime.Stop();
                    nStopTime.Start();
                }

                TimeSpan timeSpan = new TimeSpan();

                timeSpan = nRunTime.Elapsed;
                lbl_Total_Run.Text = gMC.LotRunTime = $"{timeSpan.Hours:D3}:{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}";
                timeSpan = nErrTime.Elapsed;
                lbl_Total_Error.Text = gMC.LotErrorTime = $"{timeSpan.Hours:D3}:{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}";
                timeSpan = nStopTime.Elapsed;
                lbl_Total_Idle.Text = gMC.LotStopTime = $"{timeSpan.Hours:D3}:{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}";

                timeSpan = gMC.LASDoorOpenTime.Elapsed;
                lbl_DoorOpen.Text = $"{timeSpan.Hours:D3}:{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}";


                if (gUse.DryRun && nStopTimer > 0 && gMC.CurrMode == CurrModeID.ID_AUTO)
                {
                    timeSpan = nRunTime.Elapsed;
                    if (timeSpan.Seconds >= nStopTimer)
                    {
                        nStopTimer = 0;
                        gOP.SetStop();
                    }
                }
            }
            catch
            {
                LastCurrMode = CurrModeID.ID_LOADING;
                nRunTime = new Stopwatch();
                nStopTime = new Stopwatch();
                nErrTime = new Stopwatch();
            }
        }

        public void CycleTimeReset()
        {
            nCycleTime = new Stopwatch();
        }
        private void CycleTime()
        {
            if (gMC.CurrMode == CurrModeID.ID_AUTO)
            {
                if (!nCycleTime.IsRunning)
                    nCycleTime.Start();
            }
            else
            {
                if (nCycleTime.IsRunning)
                    nCycleTime.Stop();
            }
        }

        public void IdleTimeReset()
        {
            gMC.IdleReported = false;
            gMC.IdleTimeChecked = false;
            gMC.IdleSelected = false;
            nIdleCurrModeSet = -1;
            bIdleTimeCheck = false;
            nIdleTime = nErrIdleTime = 0;
            nIdleTimeSet = nErrorIdleTimeSet = 0;
        }
        private void IdleTime()
        {
            try
            {
                if (gUse.IdleReason)
                {
                    if (gMC.CurrMode == CurrModeID.ID_ORIGIN) return;

                    if (gMC.CurrMode == CurrModeID.ID_AUTO)
                    {
                        if (nIdleCurrModeSet != (int)gMC.CurrMode)
                        {
                            nIdleTimeSet = nErrorIdleTimeSet = 0;
                            nIdleTime = nErrIdleTime = 0;
                            nIdleCurrModeSet = (int)gMC.CurrMode;
                            bIdleTimeCheck = false;
                        }
                    }
                    else if (gMC.CurrMode == CurrModeID.ID_ERROR)
                    {
                        if (nIdleCurrModeSet != (int)gMC.CurrMode)
                        {
                            nIdleCurrModeSet = (int)gMC.CurrMode;
                            nErrorIdleTimeSet = Environment.TickCount - nErrIdleTime;

                            if (!bIdleTimeCheck && (gUse.IdleReasonCase_ErrorRun || gUse.IdleReasonCase_ErrorIdleRun))
                            {
                                gMC.IdleStart = DateTime.Now;
                                bIdleTimeCheck = true;
                            }
                        }
                        else
                        {
                            nErrIdleTime = Environment.TickCount - nErrorIdleTimeSet;
                        }
                    }
                    else if (gMC.CurrMode == CurrModeID.ID_MANUAL)
                    {
                        if (nIdleCurrModeSet != (int)gMC.CurrMode)
                        {
                            nIdleCurrModeSet = (int)gMC.CurrMode;
                            nIdleTimeSet = Environment.TickCount - nIdleTime;

                            if (!bIdleTimeCheck && gUse.IdleReasonCase_IdleErrorRun)
                            {
                                gMC.IdleStart = DateTime.Now;
                                bIdleTimeCheck = true;
                            }
                        }
                        else
                        {
                            nIdleTime = Environment.TickCount - nIdleTimeSet;
                        }
                    }

                    bool bIdleTimeChecked = false;

                    if (gUse.IdleReasonCase_ErrorRun && nErrIdleTime > gDelay.IdleReasonCase_ErrorRun) bIdleTimeChecked = true;
                    if (gUse.IdleReasonCase_ErrorIdleRun && nIdleTime > 0 && nErrIdleTime + nIdleTime > gDelay.IdleReasonCase_ErrorIdleRun) bIdleTimeChecked = true;
                    if (gUse.IdleReasonCase_IdleErrorRun && nErrIdleTime > 0 && nIdleTime + nErrIdleTime > gDelay.IdleReasonCase_IdleErrorRun) bIdleTimeChecked = true;

                    if (gUse.MES
                        && gFrm.Msg == null
                        && !gMC.IdleTimeChecked
                        && !gMC.IdleSelected
                        && gMES.nControlState == eControlState.Online
                        && bIdleTimeChecked
                        && gMC.CurrMode == CurrModeID.ID_MANUAL)
                    {
                        gMC.IdleTimeChecked = true;
                    }

                    lbl_Error.Text = string.Format("{0:D3}:{1:D2}:{2:D2}", nErrIdleTime / 1000 / 3600, (nErrIdleTime / 1000 % 3600) / 60, (nErrIdleTime / 1000 % 3600) % 60);
                    lbl_Idle.Text = string.Format("{0:D3}:{1:D2}:{2:D2}", nIdleTime / 1000 / 3600, (nIdleTime / 1000 % 3600) / 60, (nIdleTime / 1000 % 3600) % 60);
                }
            }
            catch
            {

            }

        }
        private void DisMainScreen()
        {
            try
            {
                if (gMC.IniRun) return;

                if (gMES.nControlState == eControlState.Offline)
                {
                    lbl_Mes_ControlState.BackColor = Color.Red;
                    lbl_Mes_ControlState.ForeColor = Color.Yellow;
                }
                else
                {
                    lbl_Mes_ControlState.BackColor = Color.Lime;
                    lbl_Mes_ControlState.ForeColor = Color.Red;
                }

                lbl_Mes_ControlState.Text = gMES.nControlState.ToString().ToUpper();

                btn_CycleStop.BackColor = gManu.CycleStop && gMC.Blink ? Color.White : Color.Magenta;

                btn_Manu_0.BackColor = gManu.LDStop ? Color.Yellow : Color.White;
                btn_Manu_2.BackColor = gManu.Remaining ? Color.Yellow : Color.White;
                btn_Manu_1.BackColor = gManu.TrayOut ? Color.Yellow : Color.White;

                try
                {
                    if (gMC.Lot.Loaded)
                    {
                        dgv_LotInfo.Rows[0].Cells[0].Value = gMC.Lot.LotID;
                        dgv_LotInfo.Rows[0].Cells[1].Value = gMC.Lot.CompanyCode;
                        dgv_LotInfo.Rows[0].Cells[2].Value = string.IsNullOrEmpty(gMC.Lot.ConfigCode) ? "" : gMC.Lot.ConfigCode;
                        dgv_LotInfo.Rows[0].Cells[3].Value = gMC.Lot.EEEERCode;
                        dgv_LotInfo.Rows[0].Cells[4].Value = gMC.Lot.QtyTotal.ToString();
                        dgv_LotInfo.Rows[0].Cells[5].Value = gMC.Lot.QtyMarking.ToString();
                        dgv_LotInfo.Rows[0].Cells[6].Value = gMC.Lot.QtyNG.ToString();
                    }
                    else
                    {
                        dgv_LotInfo.Rows[0].Cells[0].Value = string.Empty;
                        dgv_LotInfo.Rows[0].Cells[1].Value = string.Empty;
                        dgv_LotInfo.Rows[0].Cells[2].Value = string.Empty;
                        dgv_LotInfo.Rows[0].Cells[3].Value = string.Empty;
                        dgv_LotInfo.Rows[0].Cells[4].Value = string.Empty;
                        dgv_LotInfo.Rows[0].Cells[5].Value = string.Empty;
                        dgv_LotInfo.Rows[0].Cells[6].Value = string.Empty;
                    }
                }
                catch
                {

                }

                lbl_Count_Out.Text = gMC.QtyOut.ToString();
                lbl_Count_Reject.Text = gMC.QtyNG.ToString();
                lbl_Count_TrayIn.Text = gMC.QtyTrayIn.ToString();
                lbl_Count_TrayOut.Text = gMC.QtyTrayOut.ToString();

                lbl_Shuttle.Text = $"TRAY ID : {gSt.Shuttle.TrayID}";

                if (gUse.Door)
                    lbl_Use_Door.Text = gMC.Language == eLanguage.Korean ? "DOOR LOCK 설정" : "Use Door Interlock";
                else
                    lbl_Use_Door.Text = gMC.Language == eLanguage.Korean ? "DOOR LOCK 해제" : "Skip Door Interlock";

                lbl_Use_Door.BackColor = gUse.Door ? Color.Lime : (gMC.Blink ? Color.Red : Color.DarkRed);
                lbl_Use_Door.ForeColor = gUse.Door ? Color.Blue : Color.Yellow;

                if (gVis.Cam[0] != null)
                {
                    lbl_Cam_0.BackColor = gVis.Cam[0].m_bOpened ? Color.Lime : Color.Red;
                    lbl_Cam_0.Text = gVis.Cam[0].m_bOpened ? "OPEN" : "CLOSE";
                }
                if (gVis.Cam[1] != null)
                {
                    lbl_Cam_1.BackColor = gVis.Cam[1].m_bOpened ? Color.Lime : Color.Red;
                    lbl_Cam_1.Text = gVis.Cam[1].m_bOpened ? "OPEN" : "CLOSE";
                }

                lbl_Serial_Light.BackColor = gVis.LightCtrl.m_bOpened ? Color.Lime : Color.Red;
                lbl_Serial_Light.Text = gVis.LightCtrl.m_bOpened ? "OPEN" : "CLOSE";

                lbl_Serial_HandBarcode.BackColor = gMC.HandBarcode.m_bOpened ? Color.Lime : Color.Red;
                lbl_Serial_HandBarcode.Text = gMC.HandBarcode.m_bOpened ? "OPEN" : "CLOSE";

                pan_InlineMode.Visible = gUse.InlineMode;

                if (gUse.InlineMode)
                {
                    lbl_InlineMode_LotID.Text = gMC.Lot.InlineLotID;
                    lbl_InlineMode_QtyTray.Text = gMC.Lot.InlineQtyTray.ToString();
                    lbl_InlineMode_BundleStatus.Text = gMC.Lot.InlineBundleStatus.ToString();

                    if (InlineNeck.Instance != null)
                    {
                        lbl_Serial_InlineNeck.BackColor = InlineNeck.Instance.m_bOpened ? Color.Lime : Color.Red;
                        lbl_Serial_InlineNeck.Text = InlineNeck.Instance.m_bOpened ? "OPEN" : "CLOSE";
                    }
                }

                lbl_MarkingData.Text = gSeq.Laser.m_sMarkingData;

                if (gTCPIP.LaserType == LaserType.Rayxion)
                {
                    lbl_Tcp_Laser.Visible = false;
                    lbl_22.Visible = false;
                }
                else
                {
                    lbl_Tcp_Laser.Visible = true;
                    lbl_22.Visible = true;
                }

                switch (gMC.Laser.m_Status)
                {
                    case LaserResponse.NOERROR:
                        lbl_LaserStatus.Text = "NOERROR";
                        lbl_LaserStatus.ForeColor = Color.Lime;
                        break;
                    case LaserResponse.MARKINGEND:
                        lbl_LaserStatus.Text = "MARKING END";
                        lbl_LaserStatus.ForeColor = Color.Lime;
                        break;
                    case LaserResponse.MARKINGERROR:
                        lbl_LaserStatus.Text = "MARKING ERROR";
                        lbl_LaserStatus.ForeColor = Color.Red;
                        break;
                    case LaserResponse.UNKNOWNERROR:
                        lbl_LaserStatus.Text = "UNKNOWN ERROR";
                        lbl_LaserStatus.ForeColor = Color.Red;
                        break;
                    case LaserResponse.BUSY:
                        lbl_LaserStatus.Text = "BUSY";
                        lbl_LaserStatus.ForeColor = Color.Blue;
                        break;
                    case LaserResponse.FINDERROR:
                        lbl_LaserStatus.Text = "FIND ERROR";
                        lbl_LaserStatus.ForeColor = Color.Red;
                        break;
                    case LaserResponse.NODATA:
                        lbl_LaserStatus.Text = "NODATA";
                        lbl_LaserStatus.ForeColor = Color.Red;
                        break;
                    case LaserResponse.MARKINGSTART:
                        lbl_LaserStatus.Text = "MARKING START";
                        lbl_LaserStatus.ForeColor = Color.Yellow;
                        break;
                    case LaserResponse.FILENOTFOUND:
                        lbl_LaserStatus.Text = "FILE NOT FOUND";
                        lbl_LaserStatus.ForeColor = Color.Red;
                        break;
                }

                pan_IdleSummary.Visible = gUse.IdleReason && gMC.IdleSelected && gUse.MES && gMES.nControlState == eControlState.Online;

                if (pan_IdleSummary.Visible)
                {
                    try
                    {
                        if (gMC.IdleReasonCodeNo >= 0 && gMC.IdleReasonCodeNo <= 3)
                        {
                            lbl_IdleTitle.Text = "Planned Down Time";
                            pan_IdleSummary.BackColor = Color.Yellow;
                        }
                        else if (gMC.IdleReasonCodeNo == 4)
                        {
                            lbl_IdleTitle.Text = "UnPlanned Down Time";
                            pan_IdleSummary.BackColor = Color.Orange;
                        }
                        else
                        {
                            lbl_IdleTitle.Text = "Engineering";
                            pan_IdleSummary.BackColor = Color.YellowGreen;
                        }

                        if (gMC.Language == eLanguage.Korean)
                            lbl_IdleReason.Text = gMC.IdleReasonCode[gMC.IdleReasonCodeNo] + " - " + gMC.IdleReasonCodeName[gMC.IdleReasonCodeNo];
                        else
                            lbl_IdleReason.Text = gMC.IdleReasonCode[gMC.IdleReasonCodeNo] + " - " + gMC.IdleReasonCodeName_Eng[gMC.IdleReasonCodeNo];

                        lbl_IdleStartTime.Text = gMC.IdleStart.ToString("yyyy-MM-dd HH:mm:ss");
                        lbl_IdleEndTime.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                        TimeSpan span = DateTime.Now - gMC.IdleStart;

                        lbl_IdleElapseTime.Text = $"{span.Hours:D3}:{span.Minutes:D2}:{span.Seconds:D2}";
                    }
                    catch
                    {

                    }
                }
            }
            catch
            {

            }
        }

        private void DisDebugScreen()
        {
            if (!bDebug) return;

            lbl_ProcessStep_0.Text = $"{gSeq.LD.m_nStep} / {gSeq.LD.m_nLotStartStep}";
            lbl_ProcessStep_1.Text = $"{gSeq.Shuttle.m_nStep}";
            lbl_ProcessStep_2.Text = $"{gSeq.Laser.m_nStep} / {gSeq.Laser.m_nDataSetStep}";
            lbl_ProcessStep_3.Text = gSeq.ULD.m_nStep.ToString();

            lbl_HomeStep_0.Text = gSeq.LD.m_nHomeStep.ToString();
            lbl_HomeStep_1.Text = gSeq.Shuttle.m_nHomeStep.ToString();
            lbl_HomeStep_2.Text = gSeq.Laser.m_nHomeStep.ToString();
            lbl_HomeStep_3.Text = gSeq.ULD.m_nHomeStep.ToString();
        }

        private void SocketStatus()
        {
            if (gMC.IniRun) return;

            try
            {
                switch (m_nSocketStep)
                {
                    case 0:
                        if (gMES.SocketState != SocketControlLib.States.Connected)
                        {
                            gMES.Connect();

                            if (lbl_Tcp_Server.BackColor != Color.Red)
                            {
                                lbl_Tcp_Server.BackColor = Color.Red;
                            }
                        }

                        m_nSocketTime.Restart();
                        break;

                    case 1:
                        if (gMES.SocketState != SocketControlLib.States.Connected)
                        {
                            if (m_nSocketTime.ElapsedMilliseconds < 1000) return;
                        }
                        else
                        {
                            if (lbl_Tcp_Server.Text != "CONNECTED")
                            {
                                lbl_Tcp_Server.Text = "CONNECTED";
                            }
                            if (lbl_Tcp_Server.BackColor != Color.Lime)
                            {
                                lbl_Tcp_Server.BackColor = Color.Lime;
                            }
                        }
                        break;

                    case 2:
                        if (gTCPIP.LaserType == LaserType.Rayxion)
                        {
                            m_nSocketStep = 0;
                            return;
                        }

                        if (gMC.Laser.SocketState != SocketControlLib.States.Connected)
                        {
                            gMC.Laser.Connect();

                            if (gFrm.Main.lbl_Tcp_Laser.BackColor != Color.Red)
                            {
                                gFrm.Main.lbl_Tcp_Laser.BackColor = Color.Red;
                            }
                        }
                        m_nSocketTime.Restart();

                        break;

                    case 3:
                        if (gMC.Laser.SocketState != SocketControlLib.States.Connected)
                        {
                            if (m_nSocketTime.ElapsedMilliseconds < 1000) return;

                            if (gFrm.Main.lbl_Tcp_Laser.Text != "Disonnect")
                            {
                                gFrm.Main.lbl_Tcp_Laser.Text = "Disonnect";
                            }
                            if (gFrm.Main.lbl_Tcp_Laser.BackColor != Color.Red)
                            {
                                gFrm.Main.lbl_Tcp_Laser.BackColor = Color.Red;
                            }
                        }
                        else
                        {
                            if (gFrm.Main.lbl_Tcp_Laser.Text != "Connected")
                            {
                                gFrm.Main.lbl_Tcp_Laser.Text = "Connected";
                            }
                            if (gFrm.Main.lbl_Tcp_Laser.BackColor != Color.Lime)
                            {
                                gFrm.Main.lbl_Tcp_Laser.BackColor = Color.Lime;
                            }
                        }
                        break;

                    default:
                        m_nSocketStep = 0;
                        return;

                }
                m_nSocketStep++;
            }
            catch
            {
                m_nSocketStep = 0;
            }
        }
        public void UpdateViewStrip(ViewStripMode Mode = ViewStripMode.All)
        {
            if (gFrm.Main.InvokeRequired || gMC.CurrMode == CurrModeID.ID_AUTO || gMC.CurrMode == CurrModeID.ID_TEST)
            {
                Task.Factory.StartNew(() =>
                {
                    ViewStrip(Mode);

                    if (gMC.CurrMode != CurrModeID.ID_AUTO && gMC.Window == WindowID.ID_TEACHING)
                    {
                        gFrm.Teach.ViewStrip();
                    }
                });
            }
            else
            {
                ViewStrip(Mode);

                if (gMC.CurrMode != CurrModeID.ID_AUTO && gMC.Window == WindowID.ID_TEACHING)
                {
                    gFrm.Teach.ViewStrip();
                }
            }
        }
        public void ViewStrip(ViewStripMode Mode = ViewStripMode.All)
        {
            short nIndex = 0;
            float fXUnitGap = 0;
            float fYUnitGap = 0;
            float fXEmptyGap = 0;
            float fYEmptyGap = 0;
            float fXPoint = 0;
            float fYPoint = 0;
            float fXNum = 1;
            float fYNum = 1;

            fXNum = (float)gDevice.XTray;
            fYNum = (float)gDevice.YTray;

            PictureBox picStrip = new PictureBox();
            string sMap = null;

            picStrip = gFrm.Main.pic_Tray;
            TrayInfo strip = gSt.Shuttle;

            sMap = strip.Map;

            Bitmap oImage = new Bitmap(picStrip.Width, picStrip.Height);
            using (Graphics Graphics = Graphics.FromImage(oImage))
            {
                try
                {
                    fUnitWidth = (float)Math.Truncate(picStrip.Width / fXNum);
                    fXEmptyGap = (picStrip.Width % fXNum) / 2;

                    fXUnitGap = (float)(fUnitWidth * 0.05);
                    fUnitWidth = (float)(fUnitWidth - fXUnitGap);

                    fUnitHeight = (float)Math.Truncate(picStrip.Height / fYNum);
                    fYEmptyGap = (picStrip.Height % fYNum) / 2;

                    fYUnitGap = (float)(fUnitHeight * 0.05);
                    fUnitHeight = (float)(fUnitHeight - fYUnitGap);

                    nIndex = 0;

                    if (sMap == null)
                    {
                        for (int i = 0; (i < fXNum * fYNum); i++)
                            sMap += "0";
                    }

                    Font font = new Font("Segoe UI", 8.5F);

                    for (float fYUnit = 0; fYUnit < fYNum; fYUnit++)
                    {
                        for (float nXUnit = 0; nXUnit < fXNum; nXUnit++)
                        {
                            fXPoint = fXEmptyGap + ((fUnitWidth + fXUnitGap) * nXUnit);
                            fYPoint = fYEmptyGap + ((fUnitHeight + fYUnitGap) * fYUnit);

                            using (Pen pen = new Pen(Color.Black, 1))
                            {
                                Graphics.DrawRectangle(pen, fXPoint, fYPoint, Convert.ToSingle(fUnitWidth), Convert.ToSingle(fUnitHeight));
                            }

                            RectangleF rect = new RectangleF(Convert.ToSingle(fXPoint + 1), Convert.ToSingle(fYPoint + 1), Convert.ToSingle(fUnitWidth - 2), Convert.ToSingle(fUnitHeight - 2));

                            if (sMap.Substring(nIndex, 1) == "0")
                            {
                                using (Brush bsh = new LinearGradientBrush(rect, Color.Silver, Color.Silver, LinearGradientMode.Horizontal))
                                    Graphics.FillRectangle(bsh, rect);
                            }
                            else if (sMap.Substring(nIndex, 1) == "1")
                            {
                                using (Brush bsh = new LinearGradientBrush(rect, Color.Green, Color.Green, LinearGradientMode.Horizontal))
                                    Graphics.FillRectangle(bsh, rect);
                            }
                            else if (sMap.Substring(nIndex, 1) == "2")
                            {
                                using (Brush bsh = new LinearGradientBrush(rect, Color.Lime, Color.Lime, LinearGradientMode.Horizontal))
                                    Graphics.FillRectangle(bsh, rect);
                            }
                            else
                            {
                                using (Brush bsh = new LinearGradientBrush(rect, Color.Red, Color.Red, LinearGradientMode.Horizontal))
                                    Graphics.FillRectangle(bsh, rect);
                            }

                            if (strip.Unit != null)
                            {
                                Bitmap unitView = gVis.GetTrayCropImage(nIndex);

                                if (unitView != null)
                                {
                                    Graphics.DrawImage(unitView, fXPoint, fYPoint);
                                    unitView.Dispose();
                                }

                                if (strip.Unit[nIndex].On == 0)
                                {
                                    Graphics.DrawString($"Empty", font, Brushes.Lime, (fXPoint + 16), (fYPoint + 1));
                                }
                                else if (strip.Unit[nIndex].On == 2)
                                {
                                    if (strip.Unit.Length > 0 && string.IsNullOrEmpty(strip.Unit[nIndex].Barcode) == false)
                                    {
                                        string sTemp = strip.Unit[nIndex].Barcode;

                                        float fontSize = 10.0F;
                                        if (sTemp.Length > 8)
                                            fontSize = 9.0F;
                                        if (sTemp.Length > 12)
                                            fontSize = 8.0F;
                                        if (sTemp.Length > 16)
                                            fontSize = 7.0F;
                                        if (sTemp.Length > 20)
                                            fontSize = 6.0F;
                                        if (sTemp.Length > 25)
                                            fontSize = 5.0F;

                                        if (sTemp.Length > 25)
                                        {
                                            sTemp = sTemp.Substring(0, 20) + "...";
                                        }

                                        using (Font fontBarcode = new Font("Tahoma", fontSize))
                                            Graphics.DrawString(sTemp, fontBarcode, Brushes.Lime, (fXPoint + 1), (fYPoint + fUnitHeight - 15));

                                        Graphics.DrawString($"X:{strip.Unit[nIndex].Align.X:F1} Y:{strip.Unit[nIndex].Align.Y:F1} T:{strip.Unit[nIndex].Align.T:F1}",
                                            font, Brushes.Lime, (fXPoint + 16), (fYPoint + 1));
                                    }
                                }
                                else if (strip.Unit[nIndex].On == 3)
                                {
                                    Graphics.DrawString($"Align NG", font, Brushes.Red, (fXPoint + 16), (fYPoint + 1));
                                }
                                else if (strip.Unit[nIndex].On == 4)
                                {
                                    Graphics.DrawString($"Decode NG", font, Brushes.Red, (fXPoint + 16), (fYPoint + 1));
                                }
                                else if (strip.Unit[nIndex].On == 5)
                                {
                                    Graphics.DrawString($"Mark Fail", font, Brushes.Red, (fXPoint + 16), (fYPoint + 1));
                                }
                                else if (strip.Unit[nIndex].On == 6)
                                {
                                    Graphics.DrawString($"Already Mark", font, Brushes.Red, (fXPoint + 16), (fYPoint + 1));
                                }
                            }

                            int nSeqUnit = gData.DirectionPocketID(nIndex, PocketDir.RightTopYZigZag, (int)gDevice.XTray, (int)gDevice.YTray);

                            Graphics.DrawString(nSeqUnit.ToString(), font, Brushes.Magenta, (fXPoint + 1), (fYPoint + 1));

                            if (gManu.Remaining && gManu.RemainingMap.Substring(nIndex, 1) == "1")
                            {
                                using (Pen pen = new Pen(Color.Red, 3))
                                {
                                    Graphics.DrawRectangle(pen, fXPoint + 2, fYPoint + 2, Convert.ToSingle(fUnitWidth - 4), Convert.ToSingle(fUnitHeight - 4));
                                }
                            }

                            m_UnitArea[nIndex].x1 = fXPoint;
                            m_UnitArea[nIndex].x2 = fXPoint + fUnitWidth;
                            m_UnitArea[nIndex].y1 = fYPoint;
                            m_UnitArea[nIndex].y2 = fYPoint + fUnitHeight;
                            m_UnitArea[nIndex].Index = nIndex;

                            nIndex++;
                        }
                    }

                    font.Dispose();

                    if (picStrip.InvokeRequired)
                    {
                        this.Invoke(new Action(delegate ()
                        {
                            if (picStrip.Image != null)
                            {
                                var old = picStrip.Image;
                                picStrip.Image = null;
                                old.Dispose();
                            }
                            picStrip.Image = oImage;
                            picStrip.Refresh();
                        }));
                    }
                    else
                    {
                        if (picStrip.Image != null)
                        {
                            var old = picStrip.Image;
                            picStrip.Image = null;
                            old.Dispose();
                        }
                        picStrip.Image = oImage;
                        picStrip.Refresh();
                    }
                }
                catch
                {

                }
            }
        }

        private void picStrip_MouseClick(object sender, MouseEventArgs e)
        {
            if (gMC.CurrMode != CurrModeID.ID_MANUAL) return;
            if (!gManu.Remaining) return;

            int nUnitIndex = -1;

            int nXNum = 0;
            int nYNum = 0;

            nXNum = (int)gDevice.XTray;
            nYNum = (int)gDevice.YTray;

            for (int i = 0; i < nXNum * nYNum; i++)
            {
                if ((e.X >= m_UnitArea[i].x1 && e.X <= m_UnitArea[i].x2) &&
                    (e.Y >= m_UnitArea[i].y1 && e.Y <= m_UnitArea[i].y2))
                {
                    nUnitIndex = i;
                    break;
                }
            }

            if (nUnitIndex == -1) return;

            if (string.IsNullOrEmpty(gManu.RemainingMap))
            {
                int nRemainingStartNp = gData.DirectionPocketID(nUnitIndex, PocketDir.RightTopYZigZag, nXNum, nYNum);

                for (int i = 0; i < nXNum * nYNum; i++)
                {
                    int nSeqUnit = gData.DirectionPocketID(i, PocketDir.RightTopYZigZag, nXNum, nYNum);

                    if (nSeqUnit >= nRemainingStartNp)
                        gManu.RemainingMap += "1";
                    else
                        gManu.RemainingMap += "0";
                }
            }
            else
            {
                string currentState = gManu.RemainingMap.Substring(nUnitIndex, 1);
                string newState = currentState == "0" ? "1" : "0";
                gManu.RemainingMap = gData.UpdateMapData(gManu.RemainingMap, nUnitIndex, newState);
            }

            ViewStrip();
        }

        private void DisplayAlarmList()
        {
            try
            {
                listView_Alarm.BeginUpdate(); // 업데이트 시작

                if (!bDisplayAlarmList)
                {
                    // 초기화
                    listView_Alarm.Clear();

                    listView_Alarm.Columns.Add(gMC.Language == eLanguage.Korean ? "알람 발생 시간" : "Occurrence time", 330);
                    listView_Alarm.Columns.Add(gMC.Language == eLanguage.Korean ? "최근 알람 발생 내역" : "Alarm history", 590);

                    listView_Alarm.View = View.Details;
                    listView_Alarm.GridLines = true;

                    for (int i = 0; i < listView_Alarm.Columns.Count; i++)
                    {
                        listView_Alarm.Columns[i].TextAlign = HorizontalAlignment.Left;
                    }

                    bDisplayAlarmList = true;
                }
                else
                {
                    // 컬럼 텍스트를 언어에 맞게 업데이트
                    if (listView_Alarm.Columns.Count >= 2)
                    {
                        listView_Alarm.Columns[0].Text = gMC.Language == eLanguage.Korean ? "알람 발생 시간" : "Occurrence time";
                        listView_Alarm.Columns[1].Text = gMC.Language == eLanguage.Korean ? "최근 알람 발생 내역" : "Alarm history";
                    }
                }

                listView_Alarm.EndUpdate(); // 업데이트 종료 및 UI 갱신
            }
            catch
            {
                // 초기화 실패 시 처리
                listView_Alarm.Clear();
                bDisplayAlarmList = false;
            }
        }

        private void AddAlarmList()
        {
            try
            {
                if (listView_Alarm.Items.Count > 2)
                {
                    listView_Alarm.Items.RemoveAt(2);
                }

                if (!bDisplayAlarmList)
                {
                    DisplayAlarmList();
                }

                string[] arr_Alarm = new string[2];

                try
                {
                    arr_Alarm[0] = DateTime.Now.ToString("yy-MM-dd HH:mm:ss");
                    arr_Alarm[1] = gMC.ErrorName[gMC.ErrorCode];

                    ListViewItem item;
                    item = new ListViewItem(arr_Alarm);
                    for (int i = 0; i < arr_Alarm.Length; i++)
                    {
                        item.SubItems[i].ForeColor = Color.Red;
                    }
                    listView_Alarm.Items.Insert(0, item);

                }
                catch
                { }
            }
            catch
            {
                listView_Alarm.Clear();
                bDisplayAlarmList = false;
            }
        }

        public void DisplayLotInfo()
        {
            try
            {
                dgv_LotInfo.Columns.Clear();
                dgv_LotInfo.Columns.Add("", "LOT ID");
                dgv_LotInfo.Columns.Add("", "Company");
                dgv_LotInfo.Columns.Add("", "Config");
                dgv_LotInfo.Columns.Add("", "EEEER");
                dgv_LotInfo.Columns.Add("", gMC.Language == eLanguage.Korean ? "생산 수량" : "Total Count");
                dgv_LotInfo.Columns.Add("", gMC.Language == eLanguage.Korean ? "인쇄 수량" : "Good");
                dgv_LotInfo.Columns.Add("", gMC.Language == eLanguage.Korean ? "불량 수량" : "NG");

                dgv_LotInfo.Columns[0].Width = 150;
                dgv_LotInfo.Columns[1].Width = 80;
                dgv_LotInfo.Columns[2].Width = 60;
                dgv_LotInfo.Columns[3].Width = 70;
                dgv_LotInfo.Columns[4].Width = 70;
                dgv_LotInfo.Columns[5].Width = 70;
                dgv_LotInfo.Columns[6].Width = 70;

                dgv_LotInfo.RowHeadersWidth = 50;

                dgv_LotInfo.Rows.Add();
                dgv_LotInfo.Rows[0].HeaderCell.Value = string.Empty;
                dgv_LotInfo.ClearSelection();

            }
            catch
            {

            }
        }

        public void DisplayLotCompleteInfo()
        {
            try
            {
                this.Invoke(new Action(delegate ()
                {
                    listView_LotComplete.Clear();

                    listView_LotComplete.Columns.Add("No.", 50);
                    listView_LotComplete.Columns.Add("LOT ID", 150);
                    listView_LotComplete.Columns.Add("Company", 80);
                    listView_LotComplete.Columns.Add("Config", 60);
                    listView_LotComplete.Columns.Add("EEEER", 70);
                    listView_LotComplete.Columns.Add(gMC.Language == eLanguage.Korean ? "생산 수량" : "Total", 70);
                    listView_LotComplete.Columns.Add(gMC.Language == eLanguage.Korean ? "인쇄 수량" : "Good", 70);
                    listView_LotComplete.Columns.Add(gMC.Language == eLanguage.Korean ? "불량 수량" : "NG", 70);

                    listView_LotComplete.View = View.Details;
                    listView_LotComplete.GridLines = true;
                    listView_LotComplete.Refresh();

                    for (int i = 0; i < listView_LotComplete.Columns.Count; i++)
                    {
                        listView_LotComplete.Columns[i].TextAlign = HorizontalAlignment.Left;
                    }
                }));

                if (gMC.CompletedLot.Count > 0)
                {
                    if (gMC.CompletedLot.Count > 10)
                    {
                        gMC.CompletedLot.RemoveRange(10, gMC.CompletedLot.Count - 10);
                    }
                    int nIndex = 0;
                    foreach (var Lot in gMC.CompletedLot)
                    {
                        string[] arr_Lot = new string[8];

                        arr_Lot[0] = (nIndex + 1).ToString();
                        arr_Lot[1] = Lot.LotID;
                        arr_Lot[2] = Lot.CompanyCode;
                        arr_Lot[3] = Lot.ConfigCode;
                        arr_Lot[4] = Lot.EEEERCode;
                        arr_Lot[5] = Lot.QtyTotal.ToString();
                        arr_Lot[6] = Lot.QtyMarking.ToString();
                        arr_Lot[7] = Lot.QtyNG.ToString();

                        nIndex++;

                        this.Invoke(new Action(delegate ()
                        {
                            if (listView_LotComplete.Items.Count > 10)
                                listView_LotComplete.Items.RemoveAt(10);

                            ListViewItem item;
                            item = new ListViewItem(arr_Lot);

                            listView_LotComplete.Items.Add(item);
                        }));
                    }
                }
            }
            catch
            {

            }
        }

        public void AddLotCompleteInfo(LotInfo Lot)
        {
            try
            {
                gMC.CompletedLot.Insert(0, new CompletedLotInfo
                {
                    LotID = Lot.LotID,
                    CompanyCode = Lot.CompanyCode,
                    EEEERCode = Lot.EEEERCode,
                    ConfigCode = Lot.ConfigCode,
                    QtyTotal = Lot.QtyTotal,
                    QtyMarking = Lot.QtyMarking,
                    QtyNG = Lot.QtyNG,
                    StartTime = Lot.StartTime,
                    EndTime = Lot.EndTime
                });

                if (gMC.CompletedLot.Count > 10)
                    gMC.CompletedLot.RemoveAt(10);

                DisplayLotCompleteInfo();
            }
            catch
            { }
        }

        private void btn_Reset_TotalCnt_Click(object sender, EventArgs e)
        {
            if (gMC.CurrMode == CurrModeID.ID_AUTO || gMC.CurrMode == CurrModeID.ID_ORIGIN) return;

            gUtil.MsgBox("Count Reset?", 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);

            if (!gMsg.MsgOk) return;

            gMC.QtyIn = 0;
            gMC.QtyOut = 0;
            gMC.QtyNG = 0;
            gMC.QtyTrayIn = 0;
            gMC.QtyTrayOut = 0;

            DisplaySetting();
            gData.SaveDeviceInfo();
        }

        private void btn_Reset_Time_Click(object sender, EventArgs e)
        {
            if (gMC.CurrMode == CurrModeID.ID_AUTO || gMC.CurrMode == CurrModeID.ID_ORIGIN) return;

            gUtil.MsgBox("Time Reset?", 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);

            if (!gMsg.MsgOk) return;

            TimeReset();
        }

        private void Panel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void TabControl_DrawItem(object sender, DrawItemEventArgs e)
        {
            Font fntTab;
            Brush bshBack;
            Brush bshFore;

            TabControl m_tabControl = (TabControl)sender;

            if (e.Index == m_tabControl.SelectedIndex)
            {
                fntTab = new Font(e.Font, FontStyle.Bold);
                bshBack = new LinearGradientBrush(e.Bounds, Color.DodgerBlue, Color.RoyalBlue, LinearGradientMode.Horizontal);
                bshFore = Brushes.White;
            }
            else
            {
                fntTab = e.Font;
                bshBack = new SolidBrush(Color.White);
                bshFore = new SolidBrush(Color.Black);
            }

            string tabName = m_tabControl.TabPages[e.Index].Text;
            StringFormat sftTab = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            Rectangle recTab = e.Bounds;

            e.Graphics.FillRectangle(bshBack, recTab);
            e.Graphics.DrawString(tabName, fntTab, bshFore, recTab, sftTab);

            if (e.Index == m_tabControl.SelectedIndex)
            {
                fntTab.Dispose();
                bshBack.Dispose();
            }
            else
            {
                bshBack.Dispose();
                bshFore.Dispose();
            }

            sftTab.Dispose();
        }

        private void btn_Manu_0_Click(object sender, EventArgs e)
        {
            Button mBtn = (Button)sender;
            string SBtnName = mBtn.Name.ToString();
            int nIndex = Convert.ToUInt16(SBtnName.Substring(9, SBtnName.Length - 9));

            btn_Manu(nIndex, mBtn.Text);
        }
        public void btn_Manu(int nIndex, string sBtnName)
        {
            switch (nIndex)
            {
                case 0:
                    gManu.LDStop = !gManu.LDStop;
                    break;

                case 1:
                    if (gMC.CurrMode == CurrModeID.ID_AUTO) return;
                    if (!gMC.HomeFinish)
                    {
                        gUtil.MsgBox(gMC.Language == eLanguage.Korean ? "원점 복귀 해주세요..." : "Please Initialize...");
                        return;
                    }
                    if (gMC.CurrMode == CurrModeID.ID_ERROR)
                    {
                        gOP.SetReset();
                        return;
                    }
                    if (gMC.CurrMode != CurrModeID.ID_MANUAL) return;
                    if (gOP.DoorOpen() || gOP.AxisMoving()) return;
                    if (gOP.HomeCompleteCheck()) return;

                    if (gSt.Shuttle.On == 0) return;

                    if (!gManu.TrayOut)
                    {
                        if (gMC.Language == eLanguage.Korean)
                            gUtil.MsgBox("트레이를 배출 하시겠습니까?", 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);
                        else
                            gUtil.MsgBox("Tray Unloading?", 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);

                        if (!gMsg.MsgOk) return;

                        gManu.TrayOut = true;
                        gSt.Shuttle.On = 2;

                        gData.SaveHMErrorLOG(eHMErrorEvent.TRAY_OUT);
                        gOP.SetStart();
                    }
                    else
                        gManu.TrayOut = false;

                    break;

                case 2:
                    if (gMC.CurrMode == CurrModeID.ID_AUTO) return;
                    if (gSt.Shuttle.On != 0)
                    {
                        if (gMC.Language == eLanguage.Korean)
                            gUtil.MsgBox("작업 중이 트레이 가 있습니다.");
                        else
                            gUtil.MsgBox("There is a tray during operation. ");
                        return;
                    }

                    gManu.Remaining = !gManu.Remaining;
                    gManu.RemainingMap = string.Empty;
                    gFrm.Main.UpdateViewStrip();
                    break;

            }
        }
        private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            m_Thread.Abort();
        }

        private void btn_ListAlarmReset_Click(object sender, EventArgs e)
        {
            bDisplayAlarmList = false;
            DisplayAlarmList();
        }

        private void btn_LotReceive_Click(object sender, EventArgs e)
        {
            if (gUse.InlineMode)
            {
                if (gMC.Language == eLanguage.Korean)
                    gUtil.MsgBox(string.Format("Neck Inline Mode 사용 중입니다."));
                else
                    gUtil.MsgBox(string.Format("The Neck inline mode is being used.."));

                return;
            }

            LotReceive();
        }

        private void btn_LotComplete_Click(object sender, EventArgs e)
        {
            LotComplete();
        }
        private void btn_LotAbort_Click(object sender, EventArgs e)
        {
            LotAbort();
        }

        public void LotReceive()
        {
            try
            {
                string sHandBarcode = string.Empty;

                if (gMC.Lot.QtyTotal > gMC.Lot.QtyMarking)
                {
                    if (gMC.Language == eLanguage.Korean)
                        gUtil.MsgBox(string.Format("잔량이 남아 있습니다. [{0}].", gMC.Lot.QtyTotal - gMC.Lot.QtyMarking));
                    else
                        gUtil.MsgBox(string.Format("There's still some left. shortfall in quantity.[{0}].", gMC.Lot.QtyTotal - gMC.Lot.QtyMarking));

                    return;
                }

                if (gUse.MES)
                {
                    if (gMES.nControlState != eControlState.Online)
                    {
                        if (gMES.m_bAlive) return;

                        if (gMC.Language == eLanguage.Korean)
                            gUtil.MsgBox("Online 상태가 아닙니다. Online 하시겠습니까?", 0, TitleType.MsgCaution, FormType.Modal, BtnType.YesNo);
                        else
                            gUtil.MsgBox("Not Online. Change to Online?", 0, TitleType.MsgCaution, FormType.Modal, BtnType.YesNo);

                        if (gMsg.MsgOk)
                        {
                            if (!gMES.m_bAlive)
                                gMES.Alive(true);
                        }
                        return;
                    }

                    sHandBarcode = txt_HandBarcode.Text;

                    if (sHandBarcode == "") return;


                    if (gMC.Lot.Loaded) return;

                    if (gSeq.LD.m_bLotStart) return;

                    gSeq.LD.LotStart(true, sHandBarcode);
                }
                else
                {
                    if (gMC.CurrMode != CurrModeID.ID_MANUAL) return;

                    txt_HandBarcode.Text = string.Empty;

                    DirectoryInfo dir = new DirectoryInfo(gDir.Lot);

                    if (dir.GetFiles().Length > 1)
                    {
                        if (gMC.Language == eLanguage.Korean)
                            gUtil.MsgBox("Lot 파일이 1 개 이상 있습니다.");
                        else
                            gUtil.MsgBox("There is not one LOT file.");

                        return;
                    }
                    else if (dir.GetFiles().Length == 0)
                    {
                        if (gMC.Language == eLanguage.Korean)
                            gUtil.MsgBox("Lot 파일이 없습니다.");
                        else
                            gUtil.MsgBox("Can not find LOT file.");

                        return;
                    }
                    string FileName = string.Empty;

                    foreach (FileInfo File in dir.GetFiles())
                    {
                        if (File.Extension.ToLower().CompareTo(".txt") == 0)
                        {
                            FileName = File.Name;
                        }
                    }

                    if (FileName == "")
                    {
                        if (gMC.Language == eLanguage.Korean)
                            gUtil.MsgBox("Lot 파일이 없습니다.");
                        else
                            gUtil.MsgBox("Can not find LOT file.");
                        return;
                    }

                    string sLotName = FileName.Substring(0, FileName.Length - 4);

                    if (sLotName.Length < 7)
                    {
                        if (gMC.Language == eLanguage.Korean)
                            gUtil.MsgBox("Lot 파일명의 길이가 짧습니다.");
                        else
                            gUtil.MsgBox("The LOT file name is short..");
                        return;
                    }

                    string sModelCode = sLotName.Substring(gDevice.ModelCodeStartPos - 1, gDevice.ModelCodeLength);

                    if (gDevice.ModelCode != "" && sModelCode != gDevice.ModelCode)
                    {
                        if (gMC.Language == eLanguage.Korean)
                            gUtil.MsgBox("Lot 파일의 모델 Code가 상이합니다.");
                        else
                            gUtil.MsgBox("The model code of the LOT file is different.");
                        return;
                    }

                    List<string> LotData = new List<string>();

                    if (!gData.LoadLotFile(FileName, ref LotData)) return;

                    if (gUse.MarkedDataCheck)
                    {
                        foreach (var MarkData in LotData)
                        {
                            stMarkedData result = new stMarkedData();

                            if (MarkedData.Instance.FindMarkedData(MarkData, ref result))
                            {
                                if (gMC.Language == eLanguage.Korean)
                                    gUtil.MsgBox(string.Format("중복 된 마킹 데이터가 있습니다. {0} ID : {1}  Lot : {2}  마킹 일시 : {3}", Environment.NewLine, result.Barcode, result.LotID, result.Time.ToString("yyyy-MM-dd HH:mm:ss")));
                                else
                                    gUtil.MsgBox(string.Format("There's overlapping marking data. {0} ID : {1}  Lot : {2}  Date : {3}", Environment.NewLine, result.Barcode, result.LotID, result.Time.ToString("yyyy-MM-dd HH:mm:ss")));
                                return;
                            }
                            if (MarkData.Length != gDevice.LaserTextLength)
                            {
                                if (gMC.Language == eLanguage.Korean)
                                    gUtil.MsgBox(string.Format("마킹 길이가 일치 하지 않습니다 {0} ID : {1}", Environment.NewLine, result.Barcode));
                                else
                                    gUtil.MsgBox(string.Format("marking data length fail. {0} ID : {1}", Environment.NewLine, result.Barcode));
                                return;
                            }
                        }
                    }
                    if (gUse.CodeCompare)
                    {
                        foreach (var MarkData in LotData)
                        {
                            stMarkedData result = new stMarkedData();

                            if (MarkData.Length != gDevice.LaserTextLength)
                            {
                                if (gMC.Language == eLanguage.Korean)
                                    gUtil.MsgBox(string.Format("마킹 길이가 일치 하지 않습니다 {0} ID : {1}", Environment.NewLine, result.Barcode));
                                else
                                    gUtil.MsgBox(string.Format("Marking data length fail. {0} ID : {1}", Environment.NewLine, result.Barcode));
                                return;
                            }

                            string extractedEEEERCode = MarkData.Substring(gDevice.EEEERCodeStartPos - 1, gDevice.EEEERCodeLength);
                            if (extractedEEEERCode != gDevice.EEEERCode)
                            {
                                if (gMC.Language == eLanguage.Korean)
                                {
                                    gUtil.MsgBox(string.Format(
                                        "Lot 파일의 EEEER Code와 상이합니다.{0}Code: {1}{0}추출된 EEEER 코드: {2}",
                                        Environment.NewLine, gDevice.EEEERCode, extractedEEEERCode
                                    ));
                                }
                                else
                                {
                                    gUtil.MsgBox(string.Format(
                                        "The EEEER Code of the LOT File is different.{0}Code: {1}{0}Extracted EEEER Code: {2}",
                                        Environment.NewLine, gDevice.EEEERCode, extractedEEEERCode
                                    ));
                                }
                                return;
                            }

                            string extractedConfigCode = MarkData.Substring(gDevice.ConfigCodeStartPos - 1, gDevice.ConfigCodeLength);
                            if (extractedConfigCode != gDevice.ConfigCode)
                            {
                                if (gMC.Language == eLanguage.Korean)
                                {
                                    gUtil.MsgBox(string.Format(
                                        "Lot 파일의 Config Code와 상이합니다.{0}Code: {1}{0}추출된 Config 코드: {2}",
                                        Environment.NewLine, gDevice.ConfigCode, extractedConfigCode
                                    ));
                                }
                                else
                                {
                                    gUtil.MsgBox(string.Format(
                                        "The Config Code of the LOT File is different.{0}Code: {1}{0}Extracted Config Code: {2}",
                                        Environment.NewLine, gDevice.ConfigCode, extractedConfigCode
                                    ));
                                }
                                return;
                            }
                        }
                    }

                    //=> Company 코드 = 마킹 데이터 시작 부터 3 자리
                    //=> EEEER 코드 = 0 부터 시작 11 자리 ~ 5개
                    string sCompanyCode = LotData[0].Substring(gDevice.CompanyCodeStartPos - 1, gDevice.CompanyCodeLength);
                    string sEEEERCode = LotData[0].Substring(gDevice.EEEERCodeStartPos - 1, gDevice.EEEERCodeLength);
                    string sConfigCode = LotData[0].Substring(gDevice.ConfigCodeStartPos - 1, gDevice.ConfigCodeLength);

                    if (gDevice.ConfigCodeStartPos != 0)
                        sConfigCode = LotData[0].Substring(gDevice.ConfigCodeStartPos - 1, gDevice.ConfigCodeLength);

                    gMC.Lot = new LotInfo();
                    gMC.Lot.HandScan = sHandBarcode;
                    gMC.Lot.LotID = FileName.Substring(0, FileName.Length - 4);
                    gMC.Lot.QtyTotal = LotData.Count;
                    gMC.Lot.QtyIn = 0;
                    gMC.Lot.QtyOut = 0;
                    gMC.Lot.ModelCode = sModelCode;
                    gMC.Lot.CompanyCode = sCompanyCode;
                    gMC.Lot.ConfigCode = sConfigCode;
                    gMC.Lot.EEEERCode = sEEEERCode;
                    gMC.Lot.QtyMarking = 0;
                    gMC.Lot.Tray = new List<TrayInfo>();
                    gMC.Lot.LotStarted = false;
                    gMC.Lot.MarkingData = new List<string>();

                    for (int i = 0; i < LotData.Count; i++)
                    {
                        gMC.Lot.MarkingData.Add(LotData[i]);
                    }

                    gMC.Lot.Loaded = true;

                    gSt.Shuttle = new TrayInfo();
                    gVis.DeleteTrayCropImage();
                    gFrm.Main.UpdateViewStrip();

                    gData.SaveThreadLotInfo();
                    gData.SaveLog(string.Format($"LOT Receive OK  Lot ID : {gMC.Lot.LotID}  Total Qty : {gMC.Lot.QtyTotal}"));
                }
            }
            catch
            {

            }
        }

        public void LotComplete()
        {
            if (gMC.CurrMode != CurrModeID.ID_MANUAL) return;

            if (!gMC.Lot.Loaded) return;

            if (gMC.Language == eLanguage.Korean)
                gUtil.MsgBox(string.Format("LOT 완료 하시겠습니까?"), 0, TitleType.MsgCaution, FormType.Modal, BtnType.YesNo);
            else
                gUtil.MsgBox(string.Format("LOT Complete?"), 0, TitleType.MsgCaution, FormType.Modal, BtnType.YesNo);

            if (!gMsg.MsgOk) return;

            if (gMC.Lot.LotStarted)
            {
                if (gMC.Lot.QtyTrayIn > 0)
                {
                    gSt.Shuttle = new TrayInfo();

                    if (gMC.Language == eLanguage.Korean)
                        gUtil.MsgBox("투입 된 자재가 있습니다. 모두 제거 후 원점 복귀 해주세요");
                    else
                        gUtil.MsgBox("There are materials that have been put in. Please remove all of them and initialize them.");

                    gMC.HomeFinish = false;
                }

                if (gUse.MES)
                    gMES.SetLotProcessingCompleted(gMC.Lot);

                gMC.Lot.EndTime = DateTime.Now;
                gData.SaveLotResult();

                LotInfo lot = new LotInfo { LotID = gMC.Lot.LotID, StartTime = gMC.Lot.StartTime };
                Task task = Task.Run(() =>
                {
                    gData.MoveLASFile(lot);
                });

                gFrm.Main.AddLotCompleteInfo(gMC.Lot);
            }

            txt_HandBarcode.Text = string.Empty;

            gMC.Lot = new LotInfo();
            gData.SaveLotInfo();
        }
        public void LotAbort()
        {
            if (gMC.CurrMode != CurrModeID.ID_MANUAL) return;

            if (gUse.MES)
            {
                if (gSeq.LD.m_bLotStart)
                {
                    if (gMC.Language == eLanguage.Korean)
                        gUtil.MsgBox("Lot 수신 중 입니다.");
                    else
                        gUtil.MsgBox("LOT is being received..");
                    return;
                }
            }
            if (gMC.Language == eLanguage.Korean)
                gUtil.MsgBox(string.Format("LOT 취소 하시겠습니까?"), 0, TitleType.MsgCaution, FormType.Modal, BtnType.YesNo);
            else
                gUtil.MsgBox(string.Format("LOT Cancel?"), 0, TitleType.MsgCaution, FormType.Modal, BtnType.YesNo);

            if (!gMsg.MsgOk) return;

            if (gMC.Lot.Loaded)
            {
                if (gMC.Lot.QtyTrayIn > 0)
                {
                    gSt.Shuttle = new TrayInfo();

                    if (gMC.Language == eLanguage.Korean)
                        gUtil.MsgBox("투입 된 자재가 있습니다. 모두 제거 후 원점 복귀 해주세요");
                    else
                        gUtil.MsgBox("There are materials that have been put in. Please remove all of them and initialize them.");

                    gMC.HomeFinish = false;
                }
                if (gUse.MES)
                    gMES.SetCanceled(gMC.Lot.LotID, "L", "O");

                txt_HandBarcode.Text = string.Empty;
            }

            gMC.Lot = new LotInfo();
            gData.SaveLotInfo();
        }

        private void btn_HostMsg_Click(object sender, EventArgs e)
        {
            if (gFrm.ServerMsg == null)
            {
                gFrm.ServerMsg = new frmServerMsg();
                gFrm.ServerMsg.Show();
            }

            gFrm.ServerMsg.BringToFront();
            gFrm.ServerMsg.FormInitialize();
        }

        private void btn_IdleReason_Click(object sender, EventArgs e)
        {
            if (gMC.CurrMode == CurrModeID.ID_AUTO) return;

            if (!gUse.MES || gMES.nControlState != eControlState.Online)
            {
                if (gMC.Language == eLanguage.Korean)
                    gUtil.MsgBox("ONLINE 전환 후 사용 가능합니다.");
                else
                    gUtil.MsgBox("Please change the ONLINE");
                return;
            }

            if (gFrm.IdleReason != null)
            {
                gFrm.IdleReason.BringToFront();
                return;
            }

            gFrm.IdleReason = new frmIdleReason();
            var result = gFrm.IdleReason.ShowDialog();
        }


        private void lbl_Mes_ControlState_DoubleClick(object sender, EventArgs e)
        {
            if (gMC.CurrMode == CurrModeID.ID_AUTO || gMC.CurrMode == CurrModeID.ID_ORIGIN) return;
            if (gMC.IniRun) return;

            if (gMC.WorkLevel == 0)
            {
                if (gMC.Language == eLanguage.Korean)
                    gUtil.MsgBox("작업자 레벨을 변경 해주세요");
                else
                    gUtil.MsgBox("Please change the engineer level");
                return;
            }

            if (gMC.Language == eLanguage.Korean)
                gUtil.MsgBox("ON/OFFLINE 상태 변경 하시겠습니까?", 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);
            else
                gUtil.MsgBox("Change the ON/OFFLINE?", 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);

            if (!gMsg.MsgOk) return;

            if (gMES.nControlState != eControlState.Online)
            {
                if (gMES.SocketState != SocketControlLib.States.Connected)
                {
                    if (gMC.Language == eLanguage.Korean)
                        gUtil.MsgBox("서버 TCP 연결 상태가 아닙니다.");
                    else
                        gUtil.MsgBox("Server TCP disconnected");
                    return;
                }
                if (gMC.Lot.Loaded)
                {
                    LotAbort();
                }

                gUse.MES = true;

                if (!gMES.m_bAlive)
                    gMES.Alive(true);
            }
            else
            {
                gMES.SetControlStateChange(eControlState.Offline);
                gUse.MES = false;
            }

        }
        public void LoadLanguage(eLanguage nLanguage = 0)
        {
            string FilePath = gDir.Language + @"\Main";

            if (gMC.Language == eLanguage.Korean)
                FilePath += "_Ko.dat";
            else if (gMC.Language == eLanguage.English)
                FilePath += "_Eng.dat";

            if (!File.Exists(FilePath)) return;

            StringBuilder sParamsString = new StringBuilder(80);

            try
            {
                for (int i = 0; i < lbl.Length; i++)
                {
                    int nLen = gData.GetPrivateProfileString("Language File", lbl[i].Name.ToString(), lbl[i].Text, sParamsString, 80, FilePath);
                    lbl[i].Text = sParamsString.ToString();
                }
            }
            catch
            {

            }
            try
            {
                for (int i = 0; i < btn.Length; i++)
                {
                    int nLen = gData.GetPrivateProfileString("Language File", btn[i].Name.ToString(), btn[i].Text, sParamsString, 80, FilePath);
                    btn[i].Text = sParamsString.ToString();
                }
            }
            catch
            {

            }
            try
            {
                for (int i = 0; i < tp.Length; i++)
                {
                    int nLen = gData.GetPrivateProfileString("Language File", tp[i].Name.ToString(), tp[i].Text, sParamsString, 80, FilePath);
                    tp[i].Text = sParamsString.ToString();
                }
            }
            catch
            {

            }
        }

        public void SaveLanguage(eLanguage nLanguage = 0)
        {
            string FilePath = gDir.Language + @"\Main";

            if (gMC.Language == eLanguage.Korean)
                FilePath += "_Ko.dat";
            else if (gMC.Language == eLanguage.English)
                FilePath += "_Eng.dat";

            try
            {
                for (int i = 0; i < lbl.Length; i++)
                {
                    gData.WritePrivateProfileString("Language File", lbl[i].Name.ToString(), lbl[i].Text, FilePath);
                }
            }
            catch
            {

            }
            try
            {
                for (int i = 0; i < btn.Length; i++)
                {
                    gData.WritePrivateProfileString("Language File", btn[i].Name.ToString(), btn[i].Text, FilePath);
                }
            }
            catch
            {

            }
            try
            {
                for (int i = 0; i < tp.Length; i++)
                {
                    gData.WritePrivateProfileString("Language File", tp[i].Name.ToString(), tp[i].Text, FilePath);
                }
            }
            catch
            {

            }
        }

        private void btn_IdleReset_Click(object sender, EventArgs e)
        {
            if (gMC.Language == eLanguage.Korean)
                gUtil.MsgBox(string.Format("비가동 사유를 보고 하시겠습니까? {0} 코드 : {1}  사유 : {2}", Environment.NewLine, gMC.IdleReasonCode[gMC.IdleReasonCodeNo], gMC.IdleReasonCodeName[gMC.IdleReasonCodeNo]), 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);
            else
                gUtil.MsgBox(string.Format("Do you want to report Idle Reason? {0} Code : {1}  Reason : {2}", Environment.NewLine, gMC.IdleReasonCode[gMC.IdleReasonCodeNo], gMC.IdleReasonCodeName_Eng[gMC.IdleReasonCodeNo]), 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);

            if (!gMsg.MsgOk) return;

            gMES.SetIdleReasonSet(gMC.IdleReasonCode[gMC.IdleReasonCodeNo], gMC.IdleStart.ToString("yyyyMMddHHmmss"));
            gMES.SetIdleReasonReset(gMC.IdleReasonCode[gMC.IdleReasonCodeNo]);
            gFrm.Main.IdleTimeReset();
        }

        private void btn_CycleStop_Click(object sender, EventArgs e)
        {
            gManu.CycleStop = !gManu.CycleStop;

            if (gManu.CycleStop)
                gData.SaveHMErrorLOG(eHMErrorEvent.CYCLE_STOP);
        }

        private void btn_Reset_LotComplete_Click(object sender, EventArgs e)
        {
            if (gMC.CurrMode == CurrModeID.ID_AUTO || gMC.CurrMode == CurrModeID.ID_ORIGIN) return;

            if (gMC.Language == eLanguage.Korean)
                gUtil.MsgBox("작업 완료 LOT 리스트 초기화?", 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);
            else
                gUtil.MsgBox("Reset LOT Complete List?", 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);

            if (!gMsg.MsgOk) return;

            gMC.CompletedLot = new List<CompletedLotInfo>();
            DisplayLotCompleteInfo();
        }

        private void timer_CheckHarkDisk_Tick(object sender, EventArgs e)
        {
            try
            {
                UpdateDriveInfo("C", progressBarC, labelC);
                UpdateDriveInfo("D", progressBarD, labelD);
            }
            catch
            {

            }
        }

        private void UpdateDriveInfo(string driveLetter, ProgressBar progressBar, Label label)
        {
            try
            {
                Stopwatch sw = new Stopwatch();
                sw.Start();

                DriveInfo drive = new DriveInfo(driveLetter);

                if (drive.IsReady)
                {
                    // 전체 크기와 사용 가능 공간 계산
                    long totalSize = drive.TotalSize;
                    long freeSpace = drive.TotalFreeSpace;
                    long usedSpace = totalSize - freeSpace;

                    // ProgressBar 업데이트
                    progressBar.Maximum = 100;
                    progressBar.Value = (int)((usedSpace * 100) / totalSize);

                    // Label에 정보 표시
                    label.Text = $"{driveLetter}:{usedSpace / (1024 * 1024 * 1024)} GB / {totalSize / (1024 * 1024 * 1024)} GB";
                }

                sw.Stop();

                Debug.WriteLine($"UpdateDriveInfo {sw.ElapsedMilliseconds}");
            }
            catch
            {
                label.Text = "Drive check fail";
            }
        }

        private void lbl_Shuttle_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                if (gMC.WorkLevel == 0) return;
                if (gMC.CurrMode == CurrModeID.ID_AUTO) return;

                if (gMC.Language == eLanguage.Korean)
                    gUtil.MsgBox("트레이 정보를 삭제 하시겠습니까?", 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);
                else
                    gUtil.MsgBox("Do you want to delete tray infomation?", 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);

                if (gMsg.MsgOk)
                {
                    gSt.Shuttle = new TrayInfo();

                    gSeq.LD.SequenceReset();
                    gSeq.Shuttle.SequenceReset();
                    gSeq.Laser.SequenceReset();
                    gSeq.ULD.SequenceReset();

                    gData.SaveThreadDeviceInfo();
                    gFrm.Main.UpdateViewStrip();

                }
            }
            catch { }
        }

        private void btn_Reset_InlineMode_Click(object sender, EventArgs e)
        {
            try
            {
                if (gMC.WorkLevel == 0) return;
                if (gMC.CurrMode == CurrModeID.ID_AUTO) return;

                if (gMC.Language == eLanguage.Korean)
                    gUtil.MsgBox("인라인 정보를 삭제 하시겠습니까?", 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);
                else
                    gUtil.MsgBox("Do you want to delete Inline infomation?", 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);

                if (gMsg.MsgOk)
                {
                    InlineNeck.Instance.ResponseRECEIVE = new InlineNeck.Response();
                    InlineNeck.Instance.ResponseSTART = new InlineNeck.Response();
                    InlineNeck.Instance.ResponseBUNDLE = new InlineNeck.Response();

                    gMC.Lot.InlineLotID = string.Empty;
                    gMC.Lot.InlineQtyTray = 0;
                    gMC.Lot.InlineComplete = false;
                    gMC.Lot.InlineBundleStatus = BundleStatus.Wait;

                    gSeq.LD.SequenceReset();

                    gData.SaveThreadDeviceInfo();
                    gData.SaveLotInfo();
                }
            }
            catch { }
        }

        private void ConfigureDataGridViewForCopy(DataGridView dgv)
        {
            dgv.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgv.MultiSelect = false;
            dgv.DefaultCellStyle.SelectionBackColor = Color.DarkBlue;
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;

            ContextMenuStrip contextMenu = new ContextMenuStrip();
            contextMenu.Items.Add("Copy", null, (s, e) =>
            {
                if (dgv.SelectedCells.Count == 1)
                {
                    string cellValue = dgv.SelectedCells[0].Value?.ToString() ?? string.Empty;
                    Clipboard.SetText(cellValue);
                }
            });
            dgv.ContextMenuStrip = contextMenu;

            dgv.CellMouseEnter += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
                {
                    dgv.Cursor = Cursors.Hand;
                }
            };

            dgv.CellMouseLeave += (s, e) =>
            {
                dgv.Cursor = Cursors.Default;
            };
        }

        /// <summary>
        /// LOT ID 스캔 해 논 상태 인지 확인
        /// </summary>
        /// <returns></returns>
        public bool GetLotIDScaned()
        {
            try
            {
                string scanLotID = string.Empty;

                this.Invoke(new Action(delegate ()
                {
                    scanLotID = txt_HandBarcode.Text;
                }));

                if (!string.IsNullOrEmpty(scanLotID))
                    return true;
                else
                    return false;
            }
            catch
            {
                return false;
            }
        }
    }
}
