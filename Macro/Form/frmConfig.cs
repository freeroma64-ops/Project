using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using System.Windows.Forms;

namespace Macro
{
    public partial class frmConfig : Form
    {
        Label[] lbl;
        Button[] btn;
        RadioButton[] rdo;
        TabPage[] tp;
        CheckBox[] chk;

        public frmConfig()
        {
            InitializeComponent();

            lbl = new Label[] { lbl_0, lbl_1, lbl_2, lbl_3, lbl_4, lbl_5, lbl_6, lbl_7, lbl_8, lbl_9,
                                lbl_10, lbl_11, lbl_12, lbl_13, lbl_14, lbl_15, lbl_16, lbl_17, lbl_18, lbl_19,
                                lbl_20, lbl_21, lbl_22,lbl_23,lbl_24,lbl_25,lbl_27};

            btn = new Button[] { btn_Save, btn_Return, btn_Delete_MarkedDataStorage,
                                btn_RS232PortOpen_0, btn_RS232PortOpen_2, btn_RS232PortOpen_3,
                                btn_RS232PortClose_0, btn_RS232PortClose_2, btn_RS232PortClose_3,
                                btn_CamOpen_0, btn_CamOpen_1,
                                btn_CamClose_0, btn_CamClose_1,
                                btn_OpenLASLogFolder, btn_OpenLASImageFolder};

            rdo = new RadioButton[] { rdo_SaveNGImage_0, rdo_SaveNGImage_1 };

            tp = new TabPage[] { tabPage_Run, tabPage_Stop, tabPage_Error, tabPage_Initial, tabPage_LotEnd,
                                tabPage_TCP_0, tabPage_TCP_1,
                                tabPage_Cam_0, tabPage_Cam_1,
                                tabPage_RS232_0, tabPage_RS232_1, tabPage_RS232_2};

            chk = new CheckBox[] {chk_Use_LogStandardization,
                                chk_Use_LASImage,
                                chk_Use_LASLog,
                                chk_Use_LASDoorLog,
                                chk_Use_PushBar,
                                chk_Use_SensorShuttleTray,
                                chk_Use_SensorPushBarBType,
                                chk_Use_SaveImage,
                                chk_Use_SaveOriginImage,
                                chk_Use_MarkedDataCheck,
                                chk_Use_Door,
                                chk_Use_DryRun,
                                chk_Use_InlineMode,
                                chk_Use_IdleReason,
                                chk_Use_IdleReasonCase_ErrorRun,
                                chk_Use_IdleReasonCase_IdleErrorRun,
                                chk_Use_IdleReasonCase_ErrorIdleRun,
                                chk_Use_EEEERCodeCompare,
                                chk_Use_NewLightController,
                                chk_Use_AutoRunLotIDCompare,
                                chk_Use_CheckCTQ,
                                chk_Use_RemoveCoverTray,
                                chk_Use_NeckInlineReceivePopup,
                                chk_Use_NeckInlineDataSend,
                                chk_Use_EQPStateReportNew,
                                chk_UseMBOMCheck
                                };
        }

        private void btn_Return_Click(object sender, EventArgs e)
        {
            FormClose();
        }

        private void frmConfig_Load(object sender, EventArgs e)
        {
            FormInitialize();
            LoadLanguage(gMC.Language);
        }

        public void FormInitialize()
        {
            this.KeyPreview = true;
            gMC.Window = WindowID.ID_CONFIG;

            LoadData();

            tab_Tower.SelectedIndex = 0;
            TowerDisplay(0);
            btn_SetUp.Visible = gMC.WorkLevel > 2 ? true : false;
            btn_Mbom.Visible = (gMC.WorkLevel >= 1 && gUse.MBOMCheck) ? true : false;
            chk_UseMBOMCheck.Enabled = gMC.WorkLevel >= 1 ? true : false;

            gData.SaveLog("[Window] Config Window");
        }
        public void FormClose()
        {
            this.KeyPreview = false;
            this.SendToBack();
            gFrm.Main.KeyPreview = true;
            gMC.Window = WindowID.ID_MAIN;
            gData.SaveHMErrorLOG(eHMErrorEvent.MAIN);
        }
        private void frmConfig_KeyDown(object sender, KeyEventArgs e)
        {
            if (gMC.WorkLevel != 0 && e.Alt && e.KeyCode == Keys.S && gMC.CurrMode == CurrModeID.ID_MANUAL)
            {
                gUtil.MsgBox("Save Language?", 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);

                if (gMsg.MsgOk)
                {
                    SaveLanguage(gMC.Language);
                }
            }
            if (gMC.WorkLevel != 0 && e.Alt && e.KeyCode == Keys.L && gMC.CurrMode == CurrModeID.ID_MANUAL)
            {
                gUtil.MsgBox("Load Language?", 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);

                if (gMsg.MsgOk)
                {
                    LoadLanguage(gMC.Language);
                }
            }
        }
        private void btn_SetUp_Click(object sender, EventArgs e)
        {
            if (gFrm.AxisSetting != null)
            {
                gFrm.AxisSetting.BringToFront();
                return;
            }

            gFrm.AxisSetting = new frmAxisSetting();
            gFrm.AxisSetting.Show();
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            if (gMC.Language == eLanguage.Korean)
                gUtil.MsgBox("[환경설정] 저장 하시겠습니까?", 0, TitleType.MsgCaution, FormType.Modal, BtnType.YesNo);
            else
                gUtil.MsgBox("[Config] Do you want to save?", 0, TitleType.MsgCaution, FormType.Modal, BtnType.YesNo);

            if (!gMsg.MsgOk) return;

            SaveData();
        }

        private void btn_TowerRed_On_Click(object sender, EventArgs e)
        {
            btn_TowerRed_On.BackColor = Color.DodgerBlue;
            btn_TowerRed_Blink.BackColor = Color.White;
            btn_TowerRed_Off.BackColor = Color.White;
            if (tab_Tower.SelectedIndex == 0)
            {
                TowerLamp.Instance.m_sRun = ("0" + TowerLamp.Instance.m_sRun.Substring(1, 3));
            }
            else if (tab_Tower.SelectedIndex == 1)
            {
                TowerLamp.Instance.m_sStop = ("0" + TowerLamp.Instance.m_sStop.Substring(1, 3));
            }
            else if (tab_Tower.SelectedIndex == 2)
            {
                TowerLamp.Instance.m_sError = ("0" + TowerLamp.Instance.m_sError.Substring(1, 3));
            }
            else if (tab_Tower.SelectedIndex == 3)
            {
                TowerLamp.Instance.m_sInitial = ("0" + TowerLamp.Instance.m_sInitial.Substring(1, 3));
            }
            else if (tab_Tower.SelectedIndex == 4)
            {
                TowerLamp.Instance.m_sLotEnd = ("0" + TowerLamp.Instance.m_sLotEnd.Substring(1, 3));
            }
            TowerLamp.Instance.SaveTower();
        }

        private void btn_TowerRed_Blink_Click(object sender, EventArgs e)
        {
            btn_TowerRed_On.BackColor = Color.White;
            btn_TowerRed_Blink.BackColor = Color.DodgerBlue;
            btn_TowerRed_Off.BackColor = Color.White;
            if (tab_Tower.SelectedIndex == 0)
            {
                TowerLamp.Instance.m_sRun = ("1" + TowerLamp.Instance.m_sRun.Substring(1, 3));
            }
            else if (tab_Tower.SelectedIndex == 1)
            {
                TowerLamp.Instance.m_sStop = ("1" + TowerLamp.Instance.m_sStop.Substring(1, 3));
            }
            else if (tab_Tower.SelectedIndex == 2)
            {
                TowerLamp.Instance.m_sError = ("1" + TowerLamp.Instance.m_sError.Substring(1, 3));
            }
            else if (tab_Tower.SelectedIndex == 3)
            {
                TowerLamp.Instance.m_sInitial = ("1" + TowerLamp.Instance.m_sInitial.Substring(1, 3));
            }
            else if (tab_Tower.SelectedIndex == 4)
            {
                TowerLamp.Instance.m_sLotEnd = ("1" + TowerLamp.Instance.m_sLotEnd.Substring(1, 3));
            }
            TowerLamp.Instance.SaveTower();
        }

        private void btn_TowerRed_Off_Click(object sender, EventArgs e)
        {
            btn_TowerRed_On.BackColor = Color.White;
            btn_TowerRed_Blink.BackColor = Color.White;
            btn_TowerRed_Off.BackColor = Color.DodgerBlue;
            if (tab_Tower.SelectedIndex == 0)
            {
                TowerLamp.Instance.m_sRun = ("2" + TowerLamp.Instance.m_sRun.Substring(1, 3));
            }
            else if (tab_Tower.SelectedIndex == 1)
            {
                TowerLamp.Instance.m_sStop = ("2" + TowerLamp.Instance.m_sStop.Substring(1, 3));
            }
            else if (tab_Tower.SelectedIndex == 2)
            {
                TowerLamp.Instance.m_sError = ("2" + TowerLamp.Instance.m_sError.Substring(1, 3));
            }
            else if (tab_Tower.SelectedIndex == 3)
            {
                TowerLamp.Instance.m_sInitial = ("2" + TowerLamp.Instance.m_sInitial.Substring(1, 3));
            }
            else if (tab_Tower.SelectedIndex == 4)
            {
                TowerLamp.Instance.m_sLotEnd = ("2" + TowerLamp.Instance.m_sLotEnd.Substring(1, 3));
            }
            TowerLamp.Instance.SaveTower();
        }

        private void btn_TowerYellow_On_Click(object sender, EventArgs e)
        {
            btn_TowerYellow_On.BackColor = Color.DodgerBlue;
            btn_TowerYellow_Blink.BackColor = Color.White;
            btn_TowerYellow_Off.BackColor = Color.White;
            if (tab_Tower.SelectedIndex == 0)
            {
                TowerLamp.Instance.m_sRun = (TowerLamp.Instance.m_sRun.Substring(0, 1) + ("0" + TowerLamp.Instance.m_sRun.Substring(2, 2)));
            }
            else if (tab_Tower.SelectedIndex == 1)
            {
                TowerLamp.Instance.m_sStop = (TowerLamp.Instance.m_sStop.Substring(0, 1) + ("0" + TowerLamp.Instance.m_sStop.Substring(2, 2)));
            }
            else if (tab_Tower.SelectedIndex == 2)
            {
                TowerLamp.Instance.m_sError = (TowerLamp.Instance.m_sError.Substring(0, 1) + ("0" + TowerLamp.Instance.m_sError.Substring(2, 2)));
            }
            else if (tab_Tower.SelectedIndex == 3)
            {
                TowerLamp.Instance.m_sInitial = (TowerLamp.Instance.m_sInitial.Substring(0, 1) + ("0" + TowerLamp.Instance.m_sInitial.Substring(2, 2)));
            }
            else if (tab_Tower.SelectedIndex == 4)
            {
                TowerLamp.Instance.m_sLotEnd = (TowerLamp.Instance.m_sLotEnd.Substring(0, 1) + ("0" + TowerLamp.Instance.m_sLotEnd.Substring(2, 2)));
            }
            TowerLamp.Instance.SaveTower();
        }

        private void btn_TowerYellow_Blink_Click(object sender, EventArgs e)
        {
            btn_TowerYellow_On.BackColor = Color.White;
            btn_TowerYellow_Blink.BackColor = Color.DodgerBlue;
            btn_TowerYellow_Off.BackColor = Color.White;

            if (tab_Tower.SelectedIndex == 0)
            {
                TowerLamp.Instance.m_sRun = (TowerLamp.Instance.m_sRun.Substring(0, 1) + ("1" + TowerLamp.Instance.m_sRun.Substring(2, 2)));
            }
            else if (tab_Tower.SelectedIndex == 1)
            {
                TowerLamp.Instance.m_sStop = (TowerLamp.Instance.m_sStop.Substring(0, 1) + ("1" + TowerLamp.Instance.m_sStop.Substring(2, 2)));
            }
            else if (tab_Tower.SelectedIndex == 2)
            {
                TowerLamp.Instance.m_sError = (TowerLamp.Instance.m_sError.Substring(0, 1) + ("1" + TowerLamp.Instance.m_sError.Substring(2, 2)));
            }
            else if (tab_Tower.SelectedIndex == 3)
            {
                TowerLamp.Instance.m_sInitial = (TowerLamp.Instance.m_sInitial.Substring(0, 1) + ("1" + TowerLamp.Instance.m_sInitial.Substring(2, 2)));
            }
            else if (tab_Tower.SelectedIndex == 4)
            {
                TowerLamp.Instance.m_sLotEnd = (TowerLamp.Instance.m_sLotEnd.Substring(0, 1) + ("1" + TowerLamp.Instance.m_sLotEnd.Substring(2, 2)));
            }
            TowerLamp.Instance.SaveTower();
        }

        private void btn_TowerYellow_Off_Click(object sender, EventArgs e)
        {
            btn_TowerYellow_On.BackColor = Color.White;
            btn_TowerYellow_Blink.BackColor = Color.White;
            btn_TowerYellow_Off.BackColor = Color.DodgerBlue;
            if (tab_Tower.SelectedIndex == 0)
            {
                TowerLamp.Instance.m_sRun = (TowerLamp.Instance.m_sRun.Substring(0, 1) + ("2" + TowerLamp.Instance.m_sRun.Substring(2, 2)));
            }
            else if (tab_Tower.SelectedIndex == 1)
            {
                TowerLamp.Instance.m_sStop = (TowerLamp.Instance.m_sStop.Substring(0, 1) + ("2" + TowerLamp.Instance.m_sStop.Substring(2, 2)));
            }
            else if (tab_Tower.SelectedIndex == 2)
            {
                TowerLamp.Instance.m_sError = (TowerLamp.Instance.m_sError.Substring(0, 1) + ("2" + TowerLamp.Instance.m_sError.Substring(2, 2)));
            }
            else if (tab_Tower.SelectedIndex == 3)
            {
                TowerLamp.Instance.m_sInitial = (TowerLamp.Instance.m_sInitial.Substring(0, 1) + ("2" + TowerLamp.Instance.m_sInitial.Substring(2, 2)));
            }
            else if (tab_Tower.SelectedIndex == 4)
            {
                TowerLamp.Instance.m_sLotEnd = (TowerLamp.Instance.m_sLotEnd.Substring(0, 1) + ("2" + TowerLamp.Instance.m_sLotEnd.Substring(2, 2)));
            }
            TowerLamp.Instance.SaveTower();

        }

        private void btn_TowerGreen_On_Click(object sender, EventArgs e)
        {
            btn_TowerGreen_On.BackColor = Color.DodgerBlue;
            btn_TowerGreen_Blink.BackColor = Color.White;
            btn_TowerGreen_Off.BackColor = Color.White;
            if (tab_Tower.SelectedIndex == 0)
            {
                TowerLamp.Instance.m_sRun = (TowerLamp.Instance.m_sRun.Substring(0, 2) + ("0" + TowerLamp.Instance.m_sRun.Substring(3, 1)));
            }
            else if (tab_Tower.SelectedIndex == 1)
            {
                TowerLamp.Instance.m_sStop = (TowerLamp.Instance.m_sStop.Substring(0, 2) + ("0" + TowerLamp.Instance.m_sStop.Substring(3, 1)));
            }
            else if (tab_Tower.SelectedIndex == 2)
            {
                TowerLamp.Instance.m_sError = (TowerLamp.Instance.m_sError.Substring(0, 2) + ("0" + TowerLamp.Instance.m_sError.Substring(3, 1)));
            }
            else if (tab_Tower.SelectedIndex == 3)
            {
                TowerLamp.Instance.m_sInitial = (TowerLamp.Instance.m_sInitial.Substring(0, 2) + ("0" + TowerLamp.Instance.m_sInitial.Substring(3, 1)));
            }
            else if (tab_Tower.SelectedIndex == 4)
            {
                TowerLamp.Instance.m_sLotEnd = (TowerLamp.Instance.m_sLotEnd.Substring(0, 2) + ("0" + TowerLamp.Instance.m_sLotEnd.Substring(3, 1)));
            }
            TowerLamp.Instance.SaveTower();
        }

        private void btn_TowerGreen_Blink_Click(object sender, EventArgs e)
        {
            btn_TowerGreen_On.BackColor = Color.White;
            btn_TowerGreen_Blink.BackColor = Color.DodgerBlue;
            btn_TowerGreen_Off.BackColor = Color.White;
            if (tab_Tower.SelectedIndex == 0)
            {
                TowerLamp.Instance.m_sRun = (TowerLamp.Instance.m_sRun.Substring(0, 2) + ("1" + TowerLamp.Instance.m_sRun.Substring(3, 1)));
            }
            else if (tab_Tower.SelectedIndex == 1)
            {
                TowerLamp.Instance.m_sStop = (TowerLamp.Instance.m_sStop.Substring(0, 2) + ("1" + TowerLamp.Instance.m_sStop.Substring(3, 1)));
            }
            else if (tab_Tower.SelectedIndex == 2)
            {
                TowerLamp.Instance.m_sError = (TowerLamp.Instance.m_sError.Substring(0, 2) + ("1" + TowerLamp.Instance.m_sError.Substring(3, 1)));
            }
            else if (tab_Tower.SelectedIndex == 3)
            {
                TowerLamp.Instance.m_sInitial = (TowerLamp.Instance.m_sInitial.Substring(0, 2) + ("1" + TowerLamp.Instance.m_sInitial.Substring(3, 1)));
            }
            else if (tab_Tower.SelectedIndex == 4)
            {
                TowerLamp.Instance.m_sLotEnd = (TowerLamp.Instance.m_sLotEnd.Substring(0, 2) + ("1" + TowerLamp.Instance.m_sLotEnd.Substring(3, 1)));
            }
            TowerLamp.Instance.SaveTower();
        }

        private void btn_TowerGreen_Off_Click(object sender, EventArgs e)
        {
            btn_TowerGreen_On.BackColor = Color.White;
            btn_TowerGreen_Blink.BackColor = Color.White;
            btn_TowerGreen_Off.BackColor = Color.DodgerBlue;
            if (tab_Tower.SelectedIndex == 0)
            {
                TowerLamp.Instance.m_sRun = (TowerLamp.Instance.m_sRun.Substring(0, 2) + ("2" + TowerLamp.Instance.m_sRun.Substring(3, 1)));
            }
            else if (tab_Tower.SelectedIndex == 1)
            {
                TowerLamp.Instance.m_sStop = (TowerLamp.Instance.m_sStop.Substring(0, 2) + ("2" + TowerLamp.Instance.m_sStop.Substring(3, 1)));
            }
            else if (tab_Tower.SelectedIndex == 2)
            {
                TowerLamp.Instance.m_sError = (TowerLamp.Instance.m_sError.Substring(0, 2) + ("2" + TowerLamp.Instance.m_sError.Substring(3, 1)));
            }
            else if (tab_Tower.SelectedIndex == 3)
            {
                TowerLamp.Instance.m_sInitial = (TowerLamp.Instance.m_sInitial.Substring(0, 2) + ("2" + TowerLamp.Instance.m_sInitial.Substring(3, 1)));
            }
            else if (tab_Tower.SelectedIndex == 4)
            {
                TowerLamp.Instance.m_sLotEnd = (TowerLamp.Instance.m_sLotEnd.Substring(0, 2) + ("2" + TowerLamp.Instance.m_sLotEnd.Substring(3, 1)));
            }
            TowerLamp.Instance.SaveTower();
        }

        private void btn_TowerBuzzer1_On_Click(object sender, EventArgs e)
        {
            btn_TowerBuzzer1_On.BackColor = Color.DodgerBlue;
            btn_TowerBuzzer1_Off.BackColor = Color.White;
            if (tab_Tower.SelectedIndex == 0)
            {
                TowerLamp.Instance.m_sRun = (TowerLamp.Instance.m_sRun.Substring(0, 3) + "0");
            }
            else if (tab_Tower.SelectedIndex == 1)
            {
                TowerLamp.Instance.m_sStop = (TowerLamp.Instance.m_sStop.Substring(0, 3) + "0");
            }
            else if (tab_Tower.SelectedIndex == 2)
            {
                TowerLamp.Instance.m_sError = (TowerLamp.Instance.m_sError.Substring(0, 3) + "0");
            }
            else if (tab_Tower.SelectedIndex == 3)
            {
                TowerLamp.Instance.m_sInitial = (TowerLamp.Instance.m_sInitial.Substring(0, 3) + "0");
            }
            else if (tab_Tower.SelectedIndex == 4)
            {
                TowerLamp.Instance.m_sLotEnd = (TowerLamp.Instance.m_sLotEnd.Substring(0, 3) + "0");
            }
            TowerLamp.Instance.SaveTower();
        }

        private void btn_TowerBuzzer1_Off_Click(object sender, EventArgs e)
        {
            btn_TowerBuzzer1_On.BackColor = Color.White;
            btn_TowerBuzzer1_Off.BackColor = Color.DodgerBlue;
            if (tab_Tower.SelectedIndex == 0)
            {
                TowerLamp.Instance.m_sRun = (TowerLamp.Instance.m_sRun.Substring(0, 3) + "1");
            }
            else if (tab_Tower.SelectedIndex == 1)
            {
                TowerLamp.Instance.m_sStop = (TowerLamp.Instance.m_sStop.Substring(0, 3) + "1");
            }
            else if (tab_Tower.SelectedIndex == 2)
            {
                TowerLamp.Instance.m_sError = (TowerLamp.Instance.m_sError.Substring(0, 3) + "1");
            }
            else if (tab_Tower.SelectedIndex == 3)
            {
                TowerLamp.Instance.m_sInitial = (TowerLamp.Instance.m_sInitial.Substring(0, 3) + "1");
            }
            else if (tab_Tower.SelectedIndex == 4)
            {
                TowerLamp.Instance.m_sLotEnd = (TowerLamp.Instance.m_sLotEnd.Substring(0, 3) + "1");
            }
            TowerLamp.Instance.SaveTower();
        }

        private void TowerDisplay(int mMode)
        {
            switch (mMode)
            {
                case 0:
                    // run mode
                    btn_TowerRed_On.BackColor = (TowerLamp.Instance.m_sRun.Substring(0, 1) == "0") ? Color.DodgerBlue : Color.White;
                    btn_TowerRed_Blink.BackColor = (TowerLamp.Instance.m_sRun.Substring(0, 1) == "1") ? Color.DodgerBlue : Color.White;
                    btn_TowerRed_Off.BackColor = (TowerLamp.Instance.m_sRun.Substring(0, 1) == "2") ? Color.DodgerBlue : Color.White;
                    btn_TowerYellow_On.BackColor = (TowerLamp.Instance.m_sRun.Substring(1, 1) == "0") ? Color.DodgerBlue : Color.White;
                    btn_TowerYellow_Blink.BackColor = (TowerLamp.Instance.m_sRun.Substring(1, 1) == "1") ? Color.DodgerBlue : Color.White;
                    btn_TowerYellow_Off.BackColor = (TowerLamp.Instance.m_sRun.Substring(1, 1) == "2") ? Color.DodgerBlue : Color.White;
                    btn_TowerGreen_On.BackColor = (TowerLamp.Instance.m_sRun.Substring(2, 1) == "0") ? Color.DodgerBlue : Color.White;
                    btn_TowerGreen_Blink.BackColor = (TowerLamp.Instance.m_sRun.Substring(2, 1) == "1") ? Color.DodgerBlue : Color.White;
                    btn_TowerGreen_Off.BackColor = (TowerLamp.Instance.m_sRun.Substring(2, 1) == "2") ? Color.DodgerBlue : Color.White;
                    btn_TowerBuzzer1_On.BackColor = (TowerLamp.Instance.m_sRun.Substring(3, 1) == "0") ? Color.DodgerBlue : Color.White;
                    btn_TowerBuzzer1_Off.BackColor = (TowerLamp.Instance.m_sRun.Substring(3, 1) == "1") ? Color.DodgerBlue : Color.White;

                    break;
                case 1:
                    // stop mode
                    btn_TowerRed_On.BackColor = (TowerLamp.Instance.m_sStop.Substring(0, 1) == "0") ? Color.DodgerBlue : Color.White;
                    btn_TowerRed_Blink.BackColor = (TowerLamp.Instance.m_sStop.Substring(0, 1) == "1") ? Color.DodgerBlue : Color.White;
                    btn_TowerRed_Off.BackColor = (TowerLamp.Instance.m_sStop.Substring(0, 1) == "2") ? Color.DodgerBlue : Color.White;
                    btn_TowerYellow_On.BackColor = (TowerLamp.Instance.m_sStop.Substring(1, 1) == "0") ? Color.DodgerBlue : Color.White;
                    btn_TowerYellow_Blink.BackColor = (TowerLamp.Instance.m_sStop.Substring(1, 1) == "1") ? Color.DodgerBlue : Color.White;
                    btn_TowerYellow_Off.BackColor = (TowerLamp.Instance.m_sStop.Substring(1, 1) == "2") ? Color.DodgerBlue : Color.White;
                    btn_TowerGreen_On.BackColor = (TowerLamp.Instance.m_sStop.Substring(2, 1) == "0") ? Color.DodgerBlue : Color.White;
                    btn_TowerGreen_Blink.BackColor = (TowerLamp.Instance.m_sStop.Substring(2, 1) == "1") ? Color.DodgerBlue : Color.White;
                    btn_TowerGreen_Off.BackColor = (TowerLamp.Instance.m_sStop.Substring(2, 1) == "2") ? Color.DodgerBlue : Color.White;
                    btn_TowerBuzzer1_On.BackColor = (TowerLamp.Instance.m_sStop.Substring(3, 1) == "0") ? Color.DodgerBlue : Color.White;
                    btn_TowerBuzzer1_Off.BackColor = (TowerLamp.Instance.m_sStop.Substring(3, 1) == "1") ? Color.DodgerBlue : Color.White;

                    break;
                case 2:
                    // error mode
                    btn_TowerRed_On.BackColor = (TowerLamp.Instance.m_sError.Substring(0, 1) == "0") ? Color.DodgerBlue : Color.White;
                    btn_TowerRed_Blink.BackColor = (TowerLamp.Instance.m_sError.Substring(0, 1) == "1") ? Color.DodgerBlue : Color.White;
                    btn_TowerRed_Off.BackColor = (TowerLamp.Instance.m_sError.Substring(0, 1) == "2") ? Color.DodgerBlue : Color.White;
                    btn_TowerYellow_On.BackColor = (TowerLamp.Instance.m_sError.Substring(1, 1) == "0") ? Color.DodgerBlue : Color.White;
                    btn_TowerYellow_Blink.BackColor = (TowerLamp.Instance.m_sError.Substring(1, 1) == "1") ? Color.DodgerBlue : Color.White;
                    btn_TowerYellow_Off.BackColor = (TowerLamp.Instance.m_sError.Substring(1, 1) == "2") ? Color.DodgerBlue : Color.White;
                    btn_TowerGreen_On.BackColor = (TowerLamp.Instance.m_sError.Substring(2, 1) == "0") ? Color.DodgerBlue : Color.White;
                    btn_TowerGreen_Blink.BackColor = (TowerLamp.Instance.m_sError.Substring(2, 1) == "1") ? Color.DodgerBlue : Color.White;
                    btn_TowerGreen_Off.BackColor = (TowerLamp.Instance.m_sError.Substring(2, 1) == "2") ? Color.DodgerBlue : Color.White;
                    btn_TowerBuzzer1_On.BackColor = (TowerLamp.Instance.m_sError.Substring(3, 1) == "0") ? Color.DodgerBlue : Color.White;
                    btn_TowerBuzzer1_Off.BackColor = (TowerLamp.Instance.m_sError.Substring(3, 1) == "1") ? Color.DodgerBlue : Color.White;

                    break;
                case 3:
                    // initial mode
                    btn_TowerRed_On.BackColor = (TowerLamp.Instance.m_sInitial.Substring(0, 1) == "0") ? Color.DodgerBlue : Color.White;
                    btn_TowerRed_Blink.BackColor = (TowerLamp.Instance.m_sInitial.Substring(0, 1) == "1") ? Color.DodgerBlue : Color.White;
                    btn_TowerRed_Off.BackColor = (TowerLamp.Instance.m_sInitial.Substring(0, 1) == "2") ? Color.DodgerBlue : Color.White;
                    btn_TowerYellow_On.BackColor = (TowerLamp.Instance.m_sInitial.Substring(1, 1) == "0") ? Color.DodgerBlue : Color.White;
                    btn_TowerYellow_Blink.BackColor = (TowerLamp.Instance.m_sInitial.Substring(1, 1) == "1") ? Color.DodgerBlue : Color.White;
                    btn_TowerYellow_Off.BackColor = (TowerLamp.Instance.m_sInitial.Substring(1, 1) == "2") ? Color.DodgerBlue : Color.White;
                    btn_TowerGreen_On.BackColor = (TowerLamp.Instance.m_sInitial.Substring(2, 1) == "0") ? Color.DodgerBlue : Color.White;
                    btn_TowerGreen_Blink.BackColor = (TowerLamp.Instance.m_sInitial.Substring(2, 1) == "1") ? Color.DodgerBlue : Color.White;
                    btn_TowerGreen_Off.BackColor = (TowerLamp.Instance.m_sInitial.Substring(2, 1) == "2") ? Color.DodgerBlue : Color.White;
                    btn_TowerBuzzer1_On.BackColor = (TowerLamp.Instance.m_sInitial.Substring(3, 1) == "0") ? Color.DodgerBlue : Color.White;
                    btn_TowerBuzzer1_Off.BackColor = (TowerLamp.Instance.m_sInitial.Substring(3, 1) == "1") ? Color.DodgerBlue : Color.White;

                    break;
                case 4:
                    // lot end mode
                    btn_TowerRed_On.BackColor = (TowerLamp.Instance.m_sLotEnd.Substring(0, 1) == "0") ? Color.DodgerBlue : Color.White;
                    btn_TowerRed_Blink.BackColor = (TowerLamp.Instance.m_sLotEnd.Substring(0, 1) == "1") ? Color.DodgerBlue : Color.White;
                    btn_TowerRed_Off.BackColor = (TowerLamp.Instance.m_sLotEnd.Substring(0, 1) == "2") ? Color.DodgerBlue : Color.White;
                    btn_TowerYellow_On.BackColor = (TowerLamp.Instance.m_sLotEnd.Substring(1, 1) == "0") ? Color.DodgerBlue : Color.White;
                    btn_TowerYellow_Blink.BackColor = (TowerLamp.Instance.m_sLotEnd.Substring(1, 1) == "1") ? Color.DodgerBlue : Color.White;
                    btn_TowerYellow_Off.BackColor = (TowerLamp.Instance.m_sLotEnd.Substring(1, 1) == "2") ? Color.DodgerBlue : Color.White;
                    btn_TowerGreen_On.BackColor = (TowerLamp.Instance.m_sLotEnd.Substring(2, 1) == "0") ? Color.DodgerBlue : Color.White;
                    btn_TowerGreen_Blink.BackColor = (TowerLamp.Instance.m_sLotEnd.Substring(2, 1) == "1") ? Color.DodgerBlue : Color.White;
                    btn_TowerGreen_Off.BackColor = (TowerLamp.Instance.m_sLotEnd.Substring(2, 1) == "2") ? Color.DodgerBlue : Color.White;
                    btn_TowerBuzzer1_On.BackColor = (TowerLamp.Instance.m_sLotEnd.Substring(3, 1) == "0") ? Color.DodgerBlue : Color.White;
                    btn_TowerBuzzer1_Off.BackColor = (TowerLamp.Instance.m_sLotEnd.Substring(3, 1) == "1") ? Color.DodgerBlue : Color.White;

                    break;
            }
        }

        private void LoadData()
        {
            txt_TcpAdd_0.Text = gTCPIP.ServerAdd;
            txt_TcpPort_0.Text = gTCPIP.ServerPort;
            rad_TcpMode_Server_0.Checked = (gTCPIP.ServerMode == 0) ? true : false;
            rad_TcpMode_Client_0.Checked = (gTCPIP.ServerMode == 1) ? true : false;

            txt_TcpAdd_1.Text = gTCPIP.LaserAdd[0];
            cbo_LaserType.SelectedIndex = (int)gTCPIP.LaserType;
            txt_TcpPort_1.Text = gTCPIP.LaserPort[0];
            txt_TcpPort_1.Visible = (gTCPIP.LaserType == LaserType.Keyence);

            cobSerialPort_0.Text = gSerial.Light_Port[0].ToString();
            txt_SerialBaudrate_0.Text = gSerial.Light_Baudrate[0].ToString();
            cobSerialPort_3.Text = gSerial.InlineNeck_Port.ToString();

            chk_Use_Door.Checked = gUse.Door;
            chk_Use_SaveImage.Checked = gUse.SaveImage;
            chk_Use_SaveOriginImage.Checked = gUse.SaveOriginImage;
            rdo_SaveNGImage_0.Checked = gUse.SaveNGImage;
            rdo_SaveNGImage_1.Checked = !gUse.SaveNGImage;
            chk_Use_DryRun.Checked = gUse.DryRun;
            chk_Use_MarkedDataCheck.Checked = gUse.MarkedDataCheck;
            chk_Use_LogStandardization.Checked = gUse.LogStandardization;
            chk_Use_LASImage.Checked = gUse.LASImage;
            chk_Use_LASLog.Checked = gUse.LASLog;
            chk_Use_LASDoorLog.Checked = gUse.LASDoorLog;
            chk_Use_PushBar.Checked = gUse.PushBar;
            chk_Use_SensorShuttleTray.Checked = gUse.SensorShuttleTray;
            chk_Use_SensorPushBarBType.Checked = gUse.SensorPushBarBType;
            chk_Use_InlineMode.Checked = gUse.InlineMode;
            chk_Use_NewLightController.Checked = gUse.NewLightController;
            chk_Use_EEEERCodeCompare.Checked = gUse.CodeCompare;
            chk_Use_AutoRunLotIDCompare.Checked = gUse.AutoRunLotIDCompare;
            chk_Use_IdleReason.Checked = gUse.IdleReason;
            chk_Use_IdleReasonCase_ErrorRun.Checked = gUse.IdleReasonCase_ErrorRun;
            chk_Use_IdleReasonCase_ErrorIdleRun.Checked = gUse.IdleReasonCase_ErrorIdleRun;
            chk_Use_IdleReasonCase_IdleErrorRun.Checked = gUse.IdleReasonCase_IdleErrorRun;
            chk_Use_CheckCTQ.Checked = gUse.CheckCTQ;
            chk_Use_NeckInlineDataSend.Checked = gUse.NeckInlineDataSend;
            chk_Use_NeckInlineReceivePopup.Checked = gUse.ShowReceivePopup;
            chk_Use_RemoveCoverTray.Checked = gUse.RemoveCoverTray;
            chk_Use_EQPStateReportNew.Checked = gUse.EQPStateReportNew;
            chk_UseMBOMCheck.Checked = gUse.MBOMCheck;

            txt_Delay_Laser.Text = gDelay.Laser.ToString();
            txt_Delay_MES.Text = gDelay.MES.ToString();
            txt_Delay_ShuttleAlign.Text = gDelay.ShuttleAlign.ToString();
            txt_Delay_LaserMove.Text = gDelay.LaserMove.ToString();
            txt_Delay_CamMove.Text = gDelay.CamMove.ToString();
            txt_Delay_AutoLvlDown.Text = gDelay.AutoLvlDown.ToString();
            txt_Delay_IdleReasonCase_ErrorRun.Text = (gDelay.IdleReasonCase_ErrorRun / 1000).ToString();
            txt_Delay_IdleReasonCase_ErrorIdleRun.Text = (gDelay.IdleReasonCase_ErrorIdleRun / 1000).ToString();
            txt_Delay_IdleReasonCase_IdleErrorRun.Text = (gDelay.IdleReasonCase_IdleErrorRun / 1000).ToString();
            txt_Delay_AutoEnableDoor.Text = gDelay.AutoEnableDoor.ToString();
            txt_Delay_NeckAck.Text = gDelay.NeckAck.ToString();
            txt_Delay_PushBar.Text = gDelay.PushBarDown.ToString();
            txt_Delay_ModuleDetect.Text = gDelay.ModuleDetect.ToString();
            txt_Delay_NeckDataAck.Text = gDelay.NeckDataAck.ToString();

            txt_EQPID.Text = gMC.EQPID;

            txt_Retry_Vision.Text = gSet.Retry_Vision.ToString();
            txt_Retry_MES.Text = gSet.Retry_MES.ToString();

            txt_MarkedDataStorageCnt.Text = gSet.MarkedDataStorageCnt.ToString();

            txt_ProcessName.Text = gSet.ProcessName;
            txt_PCName.Text = gSet.PCName;
            txt_LineID.Text = gSet.LineID;
            txt_LASStation.Text = gSet.LASStation;
            txt_LASSite.Text = gSet.LASSite;
            txt_LASLogDir.Text = gDir.LASLOG;
            txt_LASImageDir.Text = gDir.LASImage;

            cob_Language.SelectedIndex = (int)gMC.Language;

            txt_CamSerial_0.Text = gVis.CamInfo[0].Serial;
            txt_CamResX_0.Text = gVis.CamInfo[0].ResolutionX.ToString();
            txt_CamResY_0.Text = gVis.CamInfo[0].ResolutionY.ToString();
            txt_CamWidth_0.Text = gVis.CamInfo[0].Width.ToString();
            txt_CamHeight_0.Text = gVis.CamInfo[0].Height.ToString();

            txt_CamSerial_1.Text = gVis.CamInfo[1].Serial;
            txt_CamResX_1.Text = gVis.CamInfo[1].ResolutionX.ToString();
            txt_CamResY_1.Text = gVis.CamInfo[1].ResolutionY.ToString();
            txt_CamWidth_1.Text = gVis.CamInfo[1].Width.ToString();
            txt_CamHeight_1.Text = gVis.CamInfo[1].Height.ToString();
        }

        private void SaveData()
        {
            try
            {
                LogMachineParameterChanges();

                if (Convert.ToInt32(txt_MarkedDataStorageCnt.Text) > 1000000)
                {
                    if (gMC.Language == eLanguage.Korean)
                        gUtil.MsgBox("중복 마킹 검사 갯수 초과 100000");
                    else
                        gUtil.MsgBox("Duplicate marking Count over  Max : 100000");
                    return;
                }
                if (chk_Use_LASDoorLog.Checked && gUse.Door && !chk_Use_Door.Checked)
                {
                    gData.SaveLASDoorLOG(2);
                }

                if (gUse.Door != chk_Use_Door.Checked)
                {
                    if (chk_Use_Door.Checked)
                        gData.SaveHMErrorLOG(eHMErrorEvent.DOOR_LOCK);
                    else
                        gData.SaveHMErrorLOG(eHMErrorEvent.DOOR_UNLOCK);
                }
                gTCPIP.ServerAdd = txt_TcpAdd_0.Text;
                gTCPIP.ServerPort = txt_TcpPort_0.Text;
                gTCPIP.ServerMode = (rad_TcpMode_Server_0.Checked ? 0 : 1);

                gTCPIP.LaserAdd[0] = txt_TcpAdd_1.Text;
                gTCPIP.LaserType = (LaserType)cbo_LaserType.SelectedIndex;
                gTCPIP.LaserPort[0] = txt_TcpPort_1.Text;

                gSerial.Light_Port[0] = cobSerialPort_0.Text;
                gSerial.Light_Baudrate[0] = Convert.ToInt32(txt_SerialBaudrate_0.Text);
                gSerial.InlineNeck_Port = cobSerialPort_3.Text;

                gUse.Door = chk_Use_Door.Checked;
                gUse.SaveImage = chk_Use_SaveImage.Checked;
                gUse.SaveOriginImage = chk_Use_SaveOriginImage.Checked;
                gUse.SaveNGImage = rdo_SaveNGImage_0.Checked;
                gUse.DryRun = chk_Use_DryRun.Checked;
                gUse.MarkedDataCheck = chk_Use_MarkedDataCheck.Checked;
                gUse.LogStandardization = chk_Use_LogStandardization.Checked;
                gUse.LASImage = chk_Use_LASImage.Checked;
                gUse.LASLog = chk_Use_LASLog.Checked;
                gUse.LASDoorLog = chk_Use_LASDoorLog.Checked;
                gUse.PushBar = chk_Use_PushBar.Checked;
                gUse.SensorShuttleTray = chk_Use_SensorShuttleTray.Checked;
                gUse.SensorPushBarBType = chk_Use_SensorPushBarBType.Checked;
                gUse.IdleReason = chk_Use_IdleReason.Checked;
                gUse.IdleReasonCase_ErrorRun = chk_Use_IdleReasonCase_ErrorRun.Checked;
                gUse.IdleReasonCase_ErrorIdleRun = chk_Use_IdleReasonCase_ErrorIdleRun.Checked;
                gUse.IdleReasonCase_IdleErrorRun = chk_Use_IdleReasonCase_IdleErrorRun.Checked;
                gUse.InlineMode = chk_Use_InlineMode.Checked;
                gUse.NewLightController = chk_Use_NewLightController.Checked;
                gUse.CodeCompare = chk_Use_EEEERCodeCompare.Checked;
                gUse.AutoRunLotIDCompare = chk_Use_AutoRunLotIDCompare.Checked;
                gUse.CheckCTQ = chk_Use_CheckCTQ.Checked;
                gUse.NeckInlineDataSend = chk_Use_NeckInlineDataSend.Checked;
                gUse.ShowReceivePopup = chk_Use_NeckInlineReceivePopup.Checked;
                gUse.RemoveCoverTray = chk_Use_RemoveCoverTray.Checked;
                gUse.EQPStateReportNew = chk_Use_EQPStateReportNew.Checked;
                gUse.MBOMCheck = chk_UseMBOMCheck.Checked;

                gDelay.Laser = Convert.ToInt64(txt_Delay_Laser.Text);
                gDelay.MES = Convert.ToInt64(txt_Delay_MES.Text);
                gDelay.ShuttleAlign = Convert.ToInt64(txt_Delay_ShuttleAlign.Text);
                gDelay.LaserMove = Convert.ToInt64(txt_Delay_LaserMove.Text);
                gDelay.CamMove = Convert.ToInt64(txt_Delay_CamMove.Text);
                gDelay.AutoLvlDown = Convert.ToInt64(txt_Delay_AutoLvlDown.Text);
                gDelay.IdleReasonCase_ErrorRun = Convert.ToInt64(txt_Delay_IdleReasonCase_ErrorRun.Text) * 1000;
                gDelay.IdleReasonCase_ErrorIdleRun = Convert.ToInt64(txt_Delay_IdleReasonCase_ErrorIdleRun.Text) * 1000;
                gDelay.IdleReasonCase_IdleErrorRun = Convert.ToInt64(txt_Delay_IdleReasonCase_IdleErrorRun.Text) * 1000;
                gDelay.AutoEnableDoor = Convert.ToInt64(txt_Delay_AutoEnableDoor.Text);
                gDelay.NeckAck = Convert.ToInt64(txt_Delay_NeckAck.Text);
                gDelay.PushBarDown = Convert.ToInt64(txt_Delay_PushBar.Text);
                gDelay.ModuleDetect = Convert.ToInt64(txt_Delay_ModuleDetect.Text);
                gDelay.NeckDataAck = Convert.ToInt64(txt_Delay_NeckDataAck.Text);

                gMC.EQPID = txt_EQPID.Text;
                gSet.Retry_Vision = Convert.ToInt32(txt_Retry_Vision.Text);
                gSet.Retry_MES = Convert.ToInt32(txt_Retry_MES.Text);

                gSet.MarkedDataStorageCnt = Convert.ToInt32(txt_MarkedDataStorageCnt.Text);

                gSet.ProcessName = txt_ProcessName.Text;
                gSet.PCName = txt_PCName.Text;
                gSet.LineID = txt_LineID.Text;
                gSet.LASStation = txt_LASStation.Text;
                gSet.LASSite = txt_LASSite.Text;
                gDir.LASLOG = txt_LASLogDir.Text;
                gDir.LASImage = txt_LASImageDir.Text;

                gVis.CamInfo[0].Serial = txt_CamSerial_0.Text;
                gVis.CamInfo[0].ResolutionX = Convert.ToDouble(txt_CamResX_0.Text);
                gVis.CamInfo[0].ResolutionY = Convert.ToDouble(txt_CamResY_0.Text);
                gVis.CamInfo[0].Width = Convert.ToInt32(txt_CamWidth_0.Text);
                gVis.CamInfo[0].Height = Convert.ToInt32(txt_CamHeight_0.Text);

                gVis.CamInfo[1].Serial = txt_CamSerial_1.Text;
                gVis.CamInfo[1].ResolutionX = Convert.ToDouble(txt_CamResX_1.Text);
                gVis.CamInfo[1].ResolutionY = Convert.ToDouble(txt_CamResY_1.Text);
                gVis.CamInfo[1].Width = Convert.ToInt32(txt_CamWidth_1.Text);
                gVis.CamInfo[1].Height = Convert.ToInt32(txt_CamHeight_1.Text);

                if (gMC.Language != (eLanguage)cob_Language.SelectedIndex)
                {
                    gMC.Language = (eLanguage)cob_Language.SelectedIndex;

                    if (gMC.Language == eLanguage.English)
                    {
                        LoadLanguage();
                        gFrm.Main.LoadLanguage();

                        if (gFrm.Teach != null)
                            gFrm.Teach.LoadLanguage();

                        if (gFrm.CamView != null)
                            gFrm.CamView.LoadLanguage();

                        gErr.DataLoad();
                    }
                    else
                    {
                        gUtil.MsgBox("한글 변경은 프로그램 재시작 후 적용 됩니다.");
                    }
                }

                gData.SaveConfigData();
                gFrm.Main.DisplaySetting();

                gData.SaveLog("[SETUP SCREEN] Data Saved");
            }
            catch
            {

            }
        }


        private void tab_Tower_Selected(object sender, TabControlEventArgs e)
        {
            TowerDisplay(tab_Tower.SelectedIndex);
        }

        private void Panel_Paint(object sender, PaintEventArgs e)
        {
            Color startColor = Color.FromArgb(0, 0, 0);
            Color middleColor = Color.Gray;
            Color endColor = Color.FromArgb(0, 0, 0);

            Panel m_sender = (Panel)sender;
            Rectangle rect = new Rectangle(0, 0, m_sender.Width, m_sender.Height);

            using (LinearGradientBrush br = new LinearGradientBrush(rect, Color.Black, Color.Black, 0, false))
            using (Pen pen = new Pen(Color.White, 2))
            {
                ColorBlend cb = new ColorBlend();
                cb.Positions = new[] { 0f, 0.5f, 1f };
                cb.Colors = new[] { startColor, middleColor, endColor };
                br.InterpolationColors = cb;

                e.Graphics.FillRectangle(br, rect);
                e.Graphics.DrawRectangle(pen, 0, 0, m_sender.Width - 2, m_sender.Height - 2);
            }
        }

        private void Label_Paint(object sender, PaintEventArgs e)
        {
            Label m_Sender = (Label)sender;
            Rectangle rect = new Rectangle(0, 0, m_Sender.Width, m_Sender.Height);

            using (LinearGradientBrush bshBack = new LinearGradientBrush(rect, Color.DimGray, Color.Black, LinearGradientMode.Horizontal))
            using (Pen borderPen = new Pen(Color.White, 1))
            using (StringFormat sf = new StringFormat())
            {
                e.Graphics.FillRectangle(bshBack, rect);

                e.Graphics.DrawRectangle(borderPen, 0, 0, m_Sender.Width - 1, m_Sender.Height - 1);

                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;

                e.Graphics.DrawString(m_Sender.Text, m_Sender.Font, Brushes.White, rect, sf);
            }
        }

        private void btn_RS232PortOpen_0_Click(object sender, EventArgs e)
        {

            Button btnSender = (Button)sender;
            string sBtnName = btnSender.Name.ToString();
            int nIndex = Convert.ToInt32(sBtnName.Substring(sBtnName.Length - 1, 1));

            switch (nIndex)
            {
                case 0:
                    gVis.LightCtrl.PortOpen(gSerial.Light_Port[0], gSerial.Light_Baudrate[0]);
                    break;
                case 3:
                    InlineNeck.Instance.PortOpen(gSerial.InlineNeck_Port, gSerial.InlineNeck_Baudrate);   
                    break;
            }

        }

        private void btn_RS232PortClose_0_Click(object sender, EventArgs e)
        {
            Button btnSender = (Button)sender;
            string sBtnName = btnSender.Name.ToString();
            int nIndex = Convert.ToInt32(sBtnName.Substring(sBtnName.Length - 1, 1));

            switch (nIndex)
            {
                case 0:
                    gVis.LightCtrl.PortClose();
                    break;
                case 3:
                    InlineNeck.Instance.PortClose();
                    break;
            }
        }

        private void btn_CamOpen_0_Click(object sender, EventArgs e)
        {
            Button btnSender = (Button)sender;
            string sBtnName = btnSender.Name.ToString();
            int nIndex = Convert.ToInt32(sBtnName.Substring(sBtnName.Length - 1, 1));

            gVis.Cam[nIndex].Initial();
        }

        private void btn_CamClose_0_Click(object sender, EventArgs e)
        {
            Button btnSender = (Button)sender;
            string sBtnName = btnSender.Name.ToString();
            int nIndex = Convert.ToInt32(sBtnName.Substring(sBtnName.Length - 1, 1));

            gVis.Cam[nIndex].Dispose();
        }

        private void btn_Delete_MarkedDataStorage_Click(object sender, EventArgs e)
        {
            if (gMC.Language == eLanguage.Korean)
                gUtil.MsgBox("중복 마킹 데이터를 삭제 하시겠습니까?", 0, TitleType.MsgCaution, FormType.Modal, BtnType.YesNo);
            else
                gUtil.MsgBox("Do you want to delete duplicate marking data?", 0, TitleType.MsgCaution, FormType.Modal, BtnType.YesNo);

            if (!gMsg.MsgOk) return;

            MarkedData.Instance.ClearMarkedData();
        }

        public void LoadLanguage(eLanguage nLanguage = 0)
        {
            string FilePath = gDir.Language + @"\Config";

            if (gMC.Language == eLanguage.Korean)
                FilePath += "_Ko.dat";
            else if (gMC.Language == eLanguage.English)
                FilePath += "_Eng.dat";

            if (!System.IO.File.Exists(FilePath)) return;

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
                for (int i = 0; i < rdo.Length; i++)
                {
                    int nLen = gData.GetPrivateProfileString("Language File", rdo[i].Name.ToString(), rdo[i].Text, sParamsString, 80, FilePath);
                    rdo[i].Text = sParamsString.ToString();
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
            try
            {
                for (int i = 0; i < chk.Length; i++)
                {
                    int nLen = gData.GetPrivateProfileString("Language File", chk[i].Name.ToString(), chk[i].Text, sParamsString, 80, FilePath);
                    chk[i].Text = sParamsString.ToString();
                }
            }
            catch
            {

            }
        }

        public void SaveLanguage(eLanguage nLanguage = 0)
        {
            string FilePath = gDir.Language + @"\Config";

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
                for (int i = 0; i < rdo.Length; i++)
                {
                    gData.WritePrivateProfileString("Language File", rdo[i].Name.ToString(), rdo[i].Text, FilePath);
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
            try
            {
                for (int i = 0; i < chk.Length; i++)
                {
                    gData.WritePrivateProfileString("Language File", chk[i].Name.ToString(), chk[i].Text, FilePath);
                }
            }
            catch
            {

            }
        }

        private void btn_OpenLASLogFolder_Click(object sender, EventArgs e)
        {
            try
            {
                if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
                {
                    txt_LASLogDir.Text = folderBrowserDialog1.SelectedPath;
                }
                else
                {
                    return;
                }
            }
            catch
            {

            }
        }
        private void btn_OpenLASImageFolder_Click(object sender, EventArgs e)
        {
            try
            {
                if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
                {
                    txt_LASImageDir.Text = folderBrowserDialog1.SelectedPath;
                }
                else
                {
                    return;
                }
            }
            catch
            {

            }
        }

        private void cbo_LaserType_SelectedIndexChanged(object sender, EventArgs e)
        {
            txt_TcpPort_1.Visible = (cbo_LaserType.SelectedIndex == (int)LaserType.Keyence);
        }

        private void btn_Mbom_Click(object sender, EventArgs e)
        {
            try
            {
                var mbomForm = new frmMBOM();
                mbomForm.ShowDialog();
            }
            catch (Exception ex)
            {
                gUtil.MsgBox($"MBOM Load Fail: {ex.Message}", 0, TitleType.MsgCaution, FormType.Modal, BtnType.OkOnly);
            }
        }

        private void chk_UseMBOMCheck_CheckedChanged(object sender, EventArgs e)
        {
            btn_Mbom.Visible = (gMC.WorkLevel >= 1 && chk_UseMBOMCheck.Checked) ? true : false;
        }

        /// <summary>
        /// Machine Parameter 변경사항을 로그로 기록
        /// </summary>
        private void LogMachineParameterChanges()
        {
            try
            {
                // ******************************************************
                //  Delay 파라미터
                // ******************************************************
                if (gDelay.Laser != Convert.ToInt64(txt_Delay_Laser.Text))
                    gData.SaveParameterChangeLog($"[Config] Delay_Laser : {gDelay.Laser} -> {txt_Delay_Laser.Text}", eParameterType.Machine);

                if (gDelay.MES != Convert.ToInt64(txt_Delay_MES.Text))
                    gData.SaveParameterChangeLog($"[Config] Delay_MES : {gDelay.MES} -> {txt_Delay_MES.Text}", eParameterType.Machine);

                if (gDelay.ShuttleAlign != Convert.ToInt64(txt_Delay_ShuttleAlign.Text))
                    gData.SaveParameterChangeLog($"[Config] Delay_ShuttleAlign : {gDelay.ShuttleAlign} -> {txt_Delay_ShuttleAlign.Text}", eParameterType.Machine);

                if (gDelay.LaserMove != Convert.ToInt64(txt_Delay_LaserMove.Text))
                    gData.SaveParameterChangeLog($"[Config] Delay_LaserMove : {gDelay.LaserMove} -> {txt_Delay_LaserMove.Text}", eParameterType.Machine);

                if (gDelay.CamMove != Convert.ToInt64(txt_Delay_CamMove.Text))
                    gData.SaveParameterChangeLog($"[Config] Delay_CamMove : {gDelay.CamMove} -> {txt_Delay_CamMove.Text}", eParameterType.Machine);

                if (gDelay.PushBarDown != Convert.ToInt64(txt_Delay_PushBar.Text))
                    gData.SaveParameterChangeLog($"[Config] Delay_PushBar : {gDelay.PushBarDown} -> {txt_Delay_PushBar.Text}", eParameterType.Machine);

                if (gDelay.AutoLvlDown != Convert.ToInt64(txt_Delay_AutoLvlDown.Text))
                    gData.SaveParameterChangeLog($"[Config] Delay_AutoLvlDown : {gDelay.AutoLvlDown} -> {txt_Delay_AutoLvlDown.Text}", eParameterType.Machine);

                if (gDelay.IdleReasonCase_ErrorRun != Convert.ToInt64(txt_Delay_IdleReasonCase_ErrorRun.Text) * 1000)
                    gData.SaveParameterChangeLog($"[Config] Delay_IdleReasonCase_ErrorRun : {gDelay.IdleReasonCase_ErrorRun} -> {Convert.ToInt64(txt_Delay_IdleReasonCase_ErrorRun.Text) * 1000}", eParameterType.Machine);

                if (gDelay.IdleReasonCase_ErrorIdleRun != Convert.ToInt64(txt_Delay_IdleReasonCase_ErrorIdleRun.Text) * 1000)
                    gData.SaveParameterChangeLog($"[Config] Delay_IdleReasonCase_ErrorIdleRun : {gDelay.IdleReasonCase_ErrorIdleRun} -> {Convert.ToInt64(txt_Delay_IdleReasonCase_ErrorIdleRun.Text) * 1000}", eParameterType.Machine);

                if (gDelay.IdleReasonCase_IdleErrorRun != Convert.ToInt64(txt_Delay_IdleReasonCase_IdleErrorRun.Text) * 1000)
                    gData.SaveParameterChangeLog($"[Config] Delay_IdleReasonCase_IdleErrorRun : {gDelay.IdleReasonCase_IdleErrorRun} -> {Convert.ToInt64(txt_Delay_IdleReasonCase_IdleErrorRun.Text) * 1000}", eParameterType.Machine);

                if (gDelay.AutoEnableDoor != Convert.ToInt64(txt_Delay_AutoEnableDoor.Text))
                    gData.SaveParameterChangeLog($"[Config] Delay_AutoEnableDoor : {gDelay.AutoEnableDoor} -> {txt_Delay_AutoEnableDoor.Text}", eParameterType.Machine);

                if (gDelay.NeckAck != Convert.ToInt64(txt_Delay_NeckAck.Text))
                    gData.SaveParameterChangeLog($"[Config] Delay_NeckAck : {gDelay.NeckAck} -> {txt_Delay_NeckAck.Text}", eParameterType.Machine);

                if (gDelay.ModuleDetect != Convert.ToInt64(txt_Delay_ModuleDetect.Text))
                    gData.SaveParameterChangeLog($"[Config] Delay_ModuleDetect : {gDelay.ModuleDetect} -> {txt_Delay_ModuleDetect.Text}", eParameterType.Machine);

                if (gDelay.NeckDataAck != Convert.ToInt64(txt_Delay_NeckDataAck.Text))
                    gData.SaveParameterChangeLog($"[Config] Delay_NeckDataAck : {gDelay.NeckDataAck} -> {txt_Delay_NeckDataAck.Text}", eParameterType.Machine);

                // ******************************************************
                //  Retry 파라미터
                // ******************************************************
                if (gSet.Retry_Vision != Convert.ToInt32(txt_Retry_Vision.Text))
                    gData.SaveParameterChangeLog($"[Config] Retry_Vision : {gSet.Retry_Vision} -> {txt_Retry_Vision.Text}", eParameterType.Machine);

                if (gSet.Retry_MES != Convert.ToInt32(txt_Retry_MES.Text))
                    gData.SaveParameterChangeLog($"[Config] Retry_MES : {gSet.Retry_MES} -> {txt_Retry_MES.Text}", eParameterType.Machine);

                // ******************************************************
                //  Use 옵션
                // ******************************************************
                if (gUse.Door != chk_Use_Door.Checked)
                    gData.SaveParameterChangeLog($"[Config] Use_Door : {gUse.Door} -> {chk_Use_Door.Checked}", eParameterType.Machine);

                if (gUse.SaveImage != chk_Use_SaveImage.Checked)
                    gData.SaveParameterChangeLog($"[Config] Use_SaveImage : {gUse.SaveImage} -> {chk_Use_SaveImage.Checked}", eParameterType.Machine);

                if (gUse.DryRun != chk_Use_DryRun.Checked)
                    gData.SaveParameterChangeLog($"[Config] Use_DryRun : {gUse.DryRun} -> {chk_Use_DryRun.Checked}", eParameterType.Machine);

                if (gUse.MarkedDataCheck != chk_Use_MarkedDataCheck.Checked)
                    gData.SaveParameterChangeLog($"[Config] Use_MarkedDataCheck : {gUse.MarkedDataCheck} -> {chk_Use_MarkedDataCheck.Checked}", eParameterType.Machine);

                if (gUse.PushBar != chk_Use_PushBar.Checked)
                    gData.SaveParameterChangeLog($"[Config] Use_PushBar : {gUse.PushBar} -> {chk_Use_PushBar.Checked}", eParameterType.Machine);

                if (gUse.InlineMode != chk_Use_InlineMode.Checked)
                    gData.SaveParameterChangeLog($"[Config] Use_InlineMode : {gUse.InlineMode} -> {chk_Use_InlineMode.Checked}", eParameterType.Machine);

                if (gUse.MBOMCheck != chk_UseMBOMCheck.Checked)
                    gData.SaveParameterChangeLog($"[Config] Use_MBOMCheck : {gUse.MBOMCheck} -> {chk_UseMBOMCheck.Checked}", eParameterType.Machine);

                if (gUse.SaveOriginImage != chk_Use_SaveOriginImage.Checked)
                    gData.SaveParameterChangeLog($"[Config] Use_SaveOriginImage : {gUse.SaveOriginImage} -> {chk_Use_SaveOriginImage.Checked}", eParameterType.Machine);

                if (gUse.SaveNGImage != rdo_SaveNGImage_0.Checked)
                    gData.SaveParameterChangeLog($"[Config] Use_SaveNGImage : {gUse.SaveNGImage} -> {rdo_SaveNGImage_0.Checked}", eParameterType.Machine);

                if (gUse.LogStandardization != chk_Use_LogStandardization.Checked)
                    gData.SaveParameterChangeLog($"[Config] Use_LogStandardization : {gUse.LogStandardization} -> {chk_Use_LogStandardization.Checked}", eParameterType.Machine);

                if (gUse.LASImage != chk_Use_LASImage.Checked)
                    gData.SaveParameterChangeLog($"[Config] Use_LASImage : {gUse.LASImage} -> {chk_Use_LASImage.Checked}", eParameterType.Machine);

                if (gUse.LASLog != chk_Use_LASLog.Checked)
                    gData.SaveParameterChangeLog($"[Config] Use_LASLog : {gUse.LASLog} -> {chk_Use_LASLog.Checked}", eParameterType.Machine);

                if (gUse.LASDoorLog != chk_Use_LASDoorLog.Checked)
                    gData.SaveParameterChangeLog($"[Config] Use_LASDoorLog : {gUse.LASDoorLog} -> {chk_Use_LASDoorLog.Checked}", eParameterType.Machine);

                if (gUse.SensorShuttleTray != chk_Use_SensorShuttleTray.Checked)
                    gData.SaveParameterChangeLog($"[Config] Use_SensorShuttleTray : {gUse.SensorShuttleTray} -> {chk_Use_SensorShuttleTray.Checked}", eParameterType.Machine);

                if (gUse.SensorPushBarBType != chk_Use_SensorPushBarBType.Checked)
                    gData.SaveParameterChangeLog($"[Config] Use_SensorPushBarBType : {gUse.SensorPushBarBType} -> {chk_Use_SensorPushBarBType.Checked}", eParameterType.Machine);

                if (gUse.IdleReason != chk_Use_IdleReason.Checked)
                    gData.SaveParameterChangeLog($"[Config] Use_IdleReason : {gUse.IdleReason} -> {chk_Use_IdleReason.Checked}", eParameterType.Machine);

                if (gUse.IdleReasonCase_ErrorRun != chk_Use_IdleReasonCase_ErrorRun.Checked)
                    gData.SaveParameterChangeLog($"[Config] Use_IdleReasonCase_ErrorRun : {gUse.IdleReasonCase_ErrorRun} -> {chk_Use_IdleReasonCase_ErrorRun.Checked}", eParameterType.Machine);

                if (gUse.IdleReasonCase_ErrorIdleRun != chk_Use_IdleReasonCase_ErrorIdleRun.Checked)
                    gData.SaveParameterChangeLog($"[Config] Use_IdleReasonCase_ErrorIdleRun : {gUse.IdleReasonCase_ErrorIdleRun} -> {chk_Use_IdleReasonCase_ErrorIdleRun.Checked}", eParameterType.Machine);

                if (gUse.IdleReasonCase_IdleErrorRun != chk_Use_IdleReasonCase_IdleErrorRun.Checked)
                    gData.SaveParameterChangeLog($"[Config] Use_IdleReasonCase_IdleErrorRun : {gUse.IdleReasonCase_IdleErrorRun} -> {chk_Use_IdleReasonCase_IdleErrorRun.Checked}", eParameterType.Machine);

                if (gUse.NewLightController != chk_Use_NewLightController.Checked)
                    gData.SaveParameterChangeLog($"[Config] Use_NewLightController : {gUse.NewLightController} -> {chk_Use_NewLightController.Checked}", eParameterType.Machine);

                if (gUse.CodeCompare != chk_Use_EEEERCodeCompare.Checked)
                    gData.SaveParameterChangeLog($"[Config] Use_EEEERCodeCompare : {gUse.CodeCompare} -> {chk_Use_EEEERCodeCompare.Checked}", eParameterType.Machine);

                if (gUse.AutoRunLotIDCompare != chk_Use_AutoRunLotIDCompare.Checked)
                    gData.SaveParameterChangeLog($"[Config] Use_AutoRunLotIDCompare : {gUse.AutoRunLotIDCompare} -> {chk_Use_AutoRunLotIDCompare.Checked}", eParameterType.Machine);

                if (gUse.CheckCTQ != chk_Use_CheckCTQ.Checked)
                    gData.SaveParameterChangeLog($"[Config] Use_CheckCTQ : {gUse.CheckCTQ} -> {chk_Use_CheckCTQ.Checked}", eParameterType.Machine);

                if (gUse.NeckInlineDataSend != chk_Use_NeckInlineDataSend.Checked)
                    gData.SaveParameterChangeLog($"[Config] Use_NeckInlineDataSend : {gUse.NeckInlineDataSend} -> {chk_Use_NeckInlineDataSend.Checked}", eParameterType.Machine);

                if (gUse.ShowReceivePopup != chk_Use_NeckInlineReceivePopup.Checked)
                    gData.SaveParameterChangeLog($"[Config] Use_NeckInlineReceivePopup : {gUse.ShowReceivePopup} -> {chk_Use_NeckInlineReceivePopup.Checked}", eParameterType.Machine);

                if (gUse.RemoveCoverTray != chk_Use_RemoveCoverTray.Checked)
                    gData.SaveParameterChangeLog($"[Config] Use_RemoveCoverTray : {gUse.RemoveCoverTray} -> {chk_Use_RemoveCoverTray.Checked}", eParameterType.Machine);

                if (gUse.EQPStateReportNew != chk_Use_EQPStateReportNew.Checked)
                    gData.SaveParameterChangeLog($"[Config] Use_EQPStateReportNew : {gUse.EQPStateReportNew} -> {chk_Use_EQPStateReportNew.Checked}", eParameterType.Machine);

                // ******************************************************
                //  TCP/IP 설정
                // ******************************************************
                if (gTCPIP.ServerAdd != txt_TcpAdd_0.Text)
                    gData.SaveParameterChangeLog($"[Config] ServerAdd : {gTCPIP.ServerAdd} -> {txt_TcpAdd_0.Text}", eParameterType.Machine);

                if (gTCPIP.ServerPort != txt_TcpPort_0.Text)
                    gData.SaveParameterChangeLog($"[Config] ServerPort : {gTCPIP.ServerPort} -> {txt_TcpPort_0.Text}", eParameterType.Machine);

                if (gTCPIP.LaserAdd[0] != txt_TcpAdd_1.Text)
                    gData.SaveParameterChangeLog($"[Config] LaserAdd : {gTCPIP.LaserAdd[0]} -> {txt_TcpAdd_1.Text}", eParameterType.Machine);

                if (gTCPIP.LaserType != (LaserType)cbo_LaserType.SelectedIndex)
                    gData.SaveParameterChangeLog($"[Config] LaserType : {gTCPIP.LaserType} -> {(LaserType)cbo_LaserType.SelectedIndex}", eParameterType.Machine);

                if (gTCPIP.ServerMode != (rad_TcpMode_Server_0.Checked ? 0 : 1))
                    gData.SaveParameterChangeLog($"[Config] ServerMode : {gTCPIP.ServerMode} -> {(rad_TcpMode_Server_0.Checked ? 0 : 1)}", eParameterType.Machine);

                if (gTCPIP.LaserPort[0] != txt_TcpPort_1.Text)
                    gData.SaveParameterChangeLog($"[Config] LaserPort : {gTCPIP.LaserPort[0]} -> {txt_TcpPort_1.Text}", eParameterType.Machine);

                // ******************************************************
                //  Serial 설정
                // ******************************************************
                if (gSerial.Light_Port[0] != cobSerialPort_0.Text)
                    gData.SaveParameterChangeLog($"[Config] Light_Port : {gSerial.Light_Port[0]} -> {cobSerialPort_0.Text}", eParameterType.Machine);

                if (gSerial.Light_Baudrate[0] != Convert.ToInt32(txt_SerialBaudrate_0.Text))
                    gData.SaveParameterChangeLog($"[Config] Light_Baudrate : {gSerial.Light_Baudrate[0]} -> {txt_SerialBaudrate_0.Text}", eParameterType.Machine);

                if (gSerial.InlineNeck_Port != cobSerialPort_3.Text)
                    gData.SaveParameterChangeLog($"[Config] InlineNeck_Port : {gSerial.InlineNeck_Port} -> {cobSerialPort_3.Text}", eParameterType.Machine);

                // ******************************************************
                //  기타 설정
                // ******************************************************
                if (gMC.EQPID != txt_EQPID.Text)
                    gData.SaveParameterChangeLog($"[Config] EQPID : {gMC.EQPID} -> {txt_EQPID.Text}", eParameterType.Machine);

                if (gSet.MarkedDataStorageCnt != Convert.ToInt32(txt_MarkedDataStorageCnt.Text))
                    gData.SaveParameterChangeLog($"[Config] MarkedDataStorageCnt : {gSet.MarkedDataStorageCnt} -> {txt_MarkedDataStorageCnt.Text}", eParameterType.Machine);

                if (gSet.ProcessName != txt_ProcessName.Text)
                    gData.SaveParameterChangeLog($"[Config] ProcessName : {gSet.ProcessName} -> {txt_ProcessName.Text}", eParameterType.Machine);

                if (gSet.PCName != txt_PCName.Text)
                    gData.SaveParameterChangeLog($"[Config] PCName : {gSet.PCName} -> {txt_PCName.Text}", eParameterType.Machine);

                if (gSet.LineID != txt_LineID.Text)
                    gData.SaveParameterChangeLog($"[Config] LineID : {gSet.LineID} -> {txt_LineID.Text}", eParameterType.Machine);

                if (gSet.LASStation != txt_LASStation.Text)
                    gData.SaveParameterChangeLog($"[Config] LASStation : {gSet.LASStation} -> {txt_LASStation.Text}", eParameterType.Machine);

                if (gSet.LASSite != txt_LASSite.Text)
                    gData.SaveParameterChangeLog($"[Config] LASSite : {gSet.LASSite} -> {txt_LASSite.Text}", eParameterType.Machine);

                if (gDir.LASLOG != txt_LASLogDir.Text)
                    gData.SaveParameterChangeLog($"[Config] LASLogDir : {gDir.LASLOG} -> {txt_LASLogDir.Text}", eParameterType.Machine);

                if (gDir.LASImage != txt_LASImageDir.Text)
                    gData.SaveParameterChangeLog($"[Config] LASImageDir : {gDir.LASImage} -> {txt_LASImageDir.Text}", eParameterType.Machine);

                // ******************************************************
                //  Camera 설정
                // ******************************************************
                if (gVis.CamInfo[0].Serial != txt_CamSerial_0.Text)
                    gData.SaveParameterChangeLog($"[Config] Cam0_Serial : {gVis.CamInfo[0].Serial} -> {txt_CamSerial_0.Text}", eParameterType.Machine);

                if (gVis.CamInfo[0].ResolutionX != Convert.ToDouble(txt_CamResX_0.Text))
                    gData.SaveParameterChangeLog($"[Config] Cam0_ResolutionX : {gVis.CamInfo[0].ResolutionX} -> {txt_CamResX_0.Text}", eParameterType.Machine);

                if (gVis.CamInfo[0].ResolutionY != Convert.ToDouble(txt_CamResY_0.Text))
                    gData.SaveParameterChangeLog($"[Config] Cam0_ResolutionY : {gVis.CamInfo[0].ResolutionY} -> {txt_CamResY_0.Text}", eParameterType.Machine);

                if (gVis.CamInfo[0].Width != Convert.ToInt32(txt_CamWidth_0.Text))
                    gData.SaveParameterChangeLog($"[Config] Cam0_Width : {gVis.CamInfo[0].Width} -> {txt_CamWidth_0.Text}", eParameterType.Machine);

                if (gVis.CamInfo[0].Height != Convert.ToInt32(txt_CamHeight_0.Text))
                    gData.SaveParameterChangeLog($"[Config] Cam0_Height : {gVis.CamInfo[0].Height} -> {txt_CamHeight_0.Text}", eParameterType.Machine);

                if (gVis.CamInfo[1].Serial != txt_CamSerial_1.Text)
                    gData.SaveParameterChangeLog($"[Config] Cam1_Serial : {gVis.CamInfo[1].Serial} -> {txt_CamSerial_1.Text}", eParameterType.Machine);

                if (gVis.CamInfo[1].ResolutionX != Convert.ToDouble(txt_CamResX_1.Text))
                    gData.SaveParameterChangeLog($"[Config] Cam1_ResolutionX : {gVis.CamInfo[1].ResolutionX} -> {txt_CamResX_1.Text}", eParameterType.Machine);

                if (gVis.CamInfo[1].ResolutionY != Convert.ToDouble(txt_CamResY_1.Text))
                    gData.SaveParameterChangeLog($"[Config] Cam1_ResolutionY : {gVis.CamInfo[1].ResolutionY} -> {txt_CamResY_1.Text}", eParameterType.Machine);

                if (gVis.CamInfo[1].Width != Convert.ToInt32(txt_CamWidth_1.Text))
                    gData.SaveParameterChangeLog($"[Config] Cam1_Width : {gVis.CamInfo[1].Width} -> {txt_CamWidth_1.Text}", eParameterType.Machine);

                if (gVis.CamInfo[1].Height != Convert.ToInt32(txt_CamHeight_1.Text))
                    gData.SaveParameterChangeLog($"[Config] Cam1_Height : {gVis.CamInfo[1].Height} -> {txt_CamHeight_1.Text}", eParameterType.Machine);
            }
            catch (Exception ex)
            {
                gData.SaveLog($"[Error] LogMachineParameterChanges failed: {ex.Message}");
            }
        }
    }
}
