using DrawDisplayLib;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
namespace Macro
{
    public partial class frmTeach : Form
    {
        TextBox[] txt_Pos;
        TextBox[] txt_Vel;
        TextBox[] txt_Acl;
        Button[] btn_Set, btn_Move;
        Label[] lbl_APos;
        Label[] lbl_Input;
        Label[] lbl_Output;
        Label[] lbl;
        Button[] btn = null;
        RadioButton[] rdo;
        TabPage[] tp;
        CheckBox[] chk;
        ToolStripMenuItem[] tm = null;
        GroupBox[] grp = null;

        int nMenuUnitIndex;
        public string m_sTrayMap;
        int nSelUnit;
        AreaIndex[] m_UnitArea = new AreaIndex[300];
        public Panel[] pan_Cam;
        public DrawDisplay[] m_CamView = new DrawDisplay[(int)eCam.Count];
        bool bBlink = false;
        int nBlinkCnt = 0;
        public List<double> ListMarkResultX = new List<double>();
        public List<double> ListMarkResultY = new List<double>();
        public List<double> ListMarkResultT = new List<double>();

        public frmTeach()
        {
            InitializeComponent();

            TabTeach.DrawMode = TabDrawMode.OwnerDrawFixed;
            tab_Manual.DrawMode = TabDrawMode.OwnerDrawFixed;
            tab_Jog.DrawMode = TabDrawMode.OwnerDrawFixed;
            tab_Device.DrawMode = TabDrawMode.OwnerDrawFixed;
            tab_IO.DrawMode = TabDrawMode.OwnerDrawFixed;
            tab_Camera.DrawMode = TabDrawMode.OwnerDrawFixed;

            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.DoubleBuffer, true);

            txt_Pos = Array.ConvertAll((GetControlsByTypeAndName(this, typeof(TextBox), "txt_Pos_")), control => (TextBox)control);
            txt_Vel = Array.ConvertAll((GetControlsByTypeAndName(this, typeof(TextBox), "txt_Vel_")), control => (TextBox)control);
            txt_Acl = Array.ConvertAll((GetControlsByTypeAndName(this, typeof(TextBox), "txt_Acl_")), control => (TextBox)control);
            btn_Set = Array.ConvertAll((GetControlsByTypeAndName(this, typeof(Button), "btn_Set_")), control => (Button)control);
            btn_Move = Array.ConvertAll((GetControlsByTypeAndName(this, typeof(Button), "btn_Move_")), control => (Button)control);
            lbl_Input = Array.ConvertAll((GetControlsByTypeAndName(this, typeof(Label), "lbl_Input_")), control => (Label)control);
            lbl_Output = Array.ConvertAll((GetControlsByTypeAndName(this, typeof(Label), "lbl_Output_")), control => (Label)control);

            txt_Pos = txt_Pos.OrderBy(textBox => extractNumber(textBox.Name, "txt_Pos_")).ToArray();
            txt_Vel = txt_Vel.OrderBy(textBox => extractNumber(textBox.Name, "txt_Vel_")).ToArray();
            txt_Acl = txt_Acl.OrderBy(textBox => extractNumber(textBox.Name, "txt_Acl_")).ToArray();
            btn_Set = btn_Set.OrderBy(Button => extractNumber(Button.Name, "btn_Set_")).ToArray();
            btn_Move = btn_Move.OrderBy(Button => extractNumber(Button.Name, "btn_Move_")).ToArray();
            lbl_Input = lbl_Input.OrderBy(Label => extractNumber(Label.Name, "lbl_Input_")).ToArray();
            lbl_Output = lbl_Output.OrderBy(Label => extractNumber(Label.Name, "lbl_Output_")).ToArray();

            lbl_APos = new Label[] { lbl_APos_0, lbl_APos_1, lbl_APos_2, lbl_APos_3 };

            for (int i = 0; i < gIO.m_nMaxOutput; i++)
            {
                lbl_Output[i].Click += new System.EventHandler(lbl_Output_Click);
                lbl_Output[i].Font = new Font("Segoe UI", 11);
            }

            for (int i = 0; i < txt_Pos.Length; i++)
            {
                txt_Pos[i].DoubleClick += new System.EventHandler(txt_DoubleClick);
                txt_Vel[i].DoubleClick += new System.EventHandler(txt_DoubleClick);
                txt_Acl[i].DoubleClick += new System.EventHandler(txt_DoubleClick);
                btn_Set[i].Click += new System.EventHandler(btn_Set_Click);
                btn_Move[i].Click += new System.EventHandler(btn_Move_Click);
            }

            lbl = new Label[] { lbl_0, lbl_1, lbl_2, lbl_3, lbl_4, lbl_5, lbl_6, lbl_7, lbl_8, lbl_9,
                                lbl_10, lbl_11, lbl_12, lbl_13, lbl_14, lbl_15, lbl_16, lbl_17, lbl_18, lbl_19,
                                lbl_20, lbl_21, lbl_22, lbl_23, lbl_24, lbl_25, lbl_26, lbl_27, lbl_28, lbl_29,
                                lbl_30, lbl_31, lbl_32, lbl_33, lbl_34, lbl_35, lbl_36, lbl_37, lbl_38, lbl_39,
                                lbl_40, lbl_41, lbl_42, lbl_43, lbl_44, lbl_45, lbl_46, lbl_47, lbl_48, lbl_49,
                                lbl_50, lbl_51, lbl_52, lbl_53, lbl_54, lbl_55, lbl_56, lbl_57, lbl_58, lbl_59,
                                lbl_60, lbl_61, lbl_62, lbl_63, lbl_64, lbl_65, lbl_66, lbl_67 };

            btn = new Button[] { btn_Save, btn_Return, btn_CamView, btn_OPStop, btn_AllStop,
                                btn_Home_0, btn_Home_1, btn_Home_2, btn_Home_3,
                                btn_Manu_0, btn_Manu_1, btn_Manu_2, btn_Manu_3, btn_Manu_10};

            rdo = new RadioButton[] { rdo_Jog_0, rdo_Jog_4, rdo_Jog_5 };

            tp = new TabPage[] { tabPage1, tabPage2, tabPage3, tabPage4, tabPage5, tabPage6, tabPage7 };

            chk = new CheckBox[] { chk_MarkingTest_UseTrayBarcode, chk_MarkingTest_UseTopVision, chk_MarkingTest_UseVisionAlign, chk_MarkingTest_UseLaser, chk_MarkingTest_UseVisionDecode, chk_MarkingTest_UseLotMarkingData };

            grp = new GroupBox[] { groupBox1, groupBox2 };

            tm = new ToolStripMenuItem[] { Menu_SelectAll, Menu_SelectRow, Menu_SelectColumn };
        }

        Func<string, string, int> extractNumber = (string input, string prefix) =>
        {
            string numberString = input.TrimStart(prefix.ToCharArray());
            return int.Parse(numberString);
        };
        public static Control[] GetControlsByTypeAndName(Control container, Type controlType, string nameContains)
        {
            List<Control> controls = new List<Control>();

            foreach (Control control in container.Controls)
            {
                if (control.GetType() == controlType && control.Name.Contains(nameContains))
                {
                    controls.Add(control);
                }

                if (control.HasChildren)
                {
                    controls.AddRange(GetControlsByTypeAndName(control, controlType, nameContains));
                }
            }

            return controls.ToArray();
        }
        private void btn_Save_Click(object sender, EventArgs e)
        {
            if (gMC.Language == eLanguage.Korean)
                gUtil.MsgBox("[티칭] 저장 하시겠습니까?", 0, TitleType.MsgCaution, FormType.Modal, BtnType.YesNo);
            else
                gUtil.MsgBox("[Teaching] Do you want to save?", 0, TitleType.MsgCaution, FormType.Modal, BtnType.YesNo);

            if (!gMsg.MsgOk) return;

            SaveData();
            gData.SaveHMErrorLOG(eHMErrorEvent.MODEL_SAVE);
        }

        private void btn_Return_Click(object sender, EventArgs e)
        {
            FormClose();
        }

        private void btn_Motion_Click(object sender, EventArgs e)
        {
            if (gFrm.AxisTest != null)
            {
                gFrm.AxisTest.BringToFront();
                return;
            }

            gFrm.AxisTest = new frmAxisTest();
            gFrm.AxisTest.Show();
        }

        private void frmTeach_Load(object sender, EventArgs e)
        {
            this.Size = new Size(1274, 875);

            FormInitialize();

            pan_Cam = new Panel[] { pan_Cam_0, pan_Cam_1 };

            for (int i = 0; i < (int)eCam.Count; i++)
            {
                m_CamView[i] = new DrawDisplay(pan_Cam[i], false);

                m_CamView[i].ZoomRatioX = (float)pan_Cam[i].Width / (float)gVis.CamInfo[i].Width;
                m_CamView[i].ZoomRatioY = (float)pan_Cam[i].Height / (float)gVis.CamInfo[i].Height;
            }

            LoadLanguage(gMC.Language);
        }

        public void FormInitialize()
        {
            if (gMC.IniRun) return;

            this.KeyPreview = true;

            gMC.Window = WindowID.ID_TEACHING;

            LoadInputName();
            LoadOutputName();
            LoadData();

            groupBox2.Height = 25;

            //for (int i = 0; i < 120; i++)
            //{
            //    txt_Pos[i].Text = i.ToString();
            //    txt_Vel[i].Text = 500 + i.ToString();
            //    txt_Acl[i].Text = 1000 + i.ToString();
            //}

            if (gMC.Language == eLanguage.English)
            {
                for (int i = 0; i < btn_Set.Length; i++)
                {
                    btn_Set[i].Text = "Set";
                    btn_Move[i].Text = "Move";
                }
            }

            if(gTCPIP.LaserType == LaserType.Keyence)
            {
                lbl_15.Visible = false;
                lbl_16.Visible = false;
                lbl_17.Visible = false;
                lbl_18.Visible = false;
                lbl_20.Visible = false;
                cob_LaserTextCnt.Visible = false;
                txt_LaserTextLength_0.Visible = false;
                txt_LaserTextLength_1.Visible = false;
                txt_LaserTextLength_2.Visible = false;
                txt_LaserTextSelect.Visible = false;
                groupBox1.Visible = false;
            }
            else
            {
                lbl_15.Visible = true;
                lbl_16.Visible = true;
                lbl_17.Visible = true;
                lbl_18.Visible = true;
                lbl_20.Visible = true;
                cob_LaserTextCnt.Visible = true;
                txt_LaserTextLength_0.Visible = true;
                txt_LaserTextLength_1.Visible = true;
                txt_LaserTextLength_2.Visible = true;
                txt_LaserTextSelect.Visible = true;
                groupBox1.Visible = true;
            }

            txt_EEEERCode.Enabled = gUse.CodeCompare;
            txt_ConfigCode.Enabled = gUse.CodeCompare;

            Timer_Scan.Enabled = true;
            btn_Motion.Visible = gMC.WorkLevel > 0;

            SetMapData();
            gData.SaveLog("[Window] Teaching Window");
        }

        public void FormClose()
        {
            Timer_Scan.Enabled = false;
            this.KeyPreview = false;
            this.SendToBack();

            gMC.Window = WindowID.ID_MAIN;

            gFrm.Main.KeyPreview = true;
            gData.SaveHMErrorLOG(eHMErrorEvent.MAIN);
        }

        private void frmTeach_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                FormClose();
            }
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

        public void LoadInputName()
        {
            for (int i = 0; i < gIO.m_nMaxInput; i++)
            {
                string[] sTemp = gMC.InputName[i].Split('-');

                if (gMC.Language == eLanguage.English)
                    sTemp = gMC.InputName[i].Split('-');

                if (sTemp.Length > 0)
                    lbl_Input[i].Text = "    " + sTemp[1];

                lbl_Input[i].ImageAlign = ContentAlignment.MiddleLeft;
            }
        }

        public void LoadOutputName()
        {
            for (int i = 0; i < gIO.m_nMaxOutput; i++)
            {
                string[] sTemp = gMC.OutputName[i].Split('-');

                if (sTemp.Length > 0)
                    lbl_Output[i].Text = "    " + sTemp[1];

                lbl_Output[i].ImageAlign = ContentAlignment.MiddleLeft;
            }
        }

        private void Timer_Scan_Tick(object sender, EventArgs e)
        {
            if (nBlinkCnt > 5)
            {
                nBlinkCnt = 0;
                bBlink = !bBlink;
            }
            else
            {
                nBlinkCnt++;
            }

            btn_Manu_1.BackColor = gManu.MarkingTest && bBlink ? Color.DodgerBlue : Color.Gray;
            btn_Manu_2.BackColor = gManu.LDTest && bBlink ? Color.DodgerBlue : Color.Gray;
            btn_Manu_3.BackColor = gManu.ULDTest && bBlink ? Color.DodgerBlue : Color.Gray;

            for (int i = 0; i < gAxis.m_nMaxAxis; i++)
            {
                lbl_APos[i].Text = gAxis.GetCPos(i).ToString();
            }
            for (int i = 0; i < gIO.m_nMaxInput; i++)
            {
                lbl_Input[i].Image = gIO.GetInPort(i) ? Properties.Resources.On : Properties.Resources.Off;
            }
            for (int i = 0; i < gIO.m_nMaxOutput; i++)
            {
                lbl_Output[i].Image = gIO.GetOutPort(i) ? Properties.Resources.Checked : Properties.Resources.Unchecked;
            }
        }

        public void LoadData()
        {
            try
            {
                txt_XSize.Text = gDevice.XSize.ToString();
                txt_YSize.Text = gDevice.YSize.ToString();

                txt_XTray.Text = gDevice.XTray.ToString();
                txt_XTrayPitch.Text = gDevice.XTrayPitch.ToString();
                txt_YTray.Text = gDevice.YTray.ToString();
                txt_YTrayPitch.Text = gDevice.YTrayPitch.ToString();

                txt_PitchMoveXVel.Text = gDevice.PitchMoveXVel.ToString();
                txt_PitchMoveYVel.Text = gDevice.PitchMoveYVel.ToString();

                txt_Laser_Recipe.Text = gDevice.LaserRecipe;

                cob_LaserTextCnt.SelectedIndex = gDevice.LaserTextCnt;
                txt_LaserTextLength.Text = gDevice.LaserTextLength.ToString();
                txt_LaserTextLength_0.Text = gDevice.LaserTextRowLength[0].ToString();
                txt_LaserTextLength_1.Text = gDevice.LaserTextRowLength[1].ToString();
                txt_LaserTextLength_2.Text = gDevice.LaserTextRowLength[2].ToString();

                txt_LaserBarcodeSelect.Text = gDevice.LaserBarcodeSelect.ToString();
                txt_LaserTextSelect.Text = gDevice.LaserTextSelect.ToString();
                txt_LaserOffset_X.Text = gDevice.LaserOffset.X.ToString();
                txt_LaserOffset_Y.Text = gDevice.LaserOffset.Y.ToString();
                txt_LaserOffset_T.Text = gDevice.LaserOffset.T.ToString();

                lbl_RecipeColor.BackColor = gDevice.RecipeColor;

                txt_ModelCode.Text = gDevice.ModelCode;
                txt_EEEERCodeStartPos.Text = gDevice.EEEERCodeStartPos.ToString();
                txt_EEEERCodeLength.Text = gDevice.EEEERCodeLength.ToString();
                txt_CompanyCodeStartPos.Text = gDevice.CompanyCodeStartPos.ToString();
                txt_CompanyCodeLength.Text = gDevice.CompanyCodeLength.ToString();
                txt_ConfigCodeStartPos.Text = gDevice.ConfigCodeStartPos.ToString();
                txt_ConfigCodeLength.Text = gDevice.ConfigCodeLength.ToString();
                txt_ModelCodeStartPos.Text = gDevice.ModelCodeStartPos.ToString();
                txt_ModelCodeLength.Text = gDevice.ModelCodeLength.ToString();
                txt_EEEERCode.Text = gDevice.EEEERCode.ToString();
                txt_ConfigCode.Text = gDevice.ConfigCode.ToString();

                txt_Pos_0.Text = gPos.LDTrayZUp.ToString();
                txt_Pos_1.Text = gPos.LDTrayZSeperate.ToString();
                txt_Pos_2.Text = gPos.LDTrayZShuttle.ToString();
                txt_Pos_3.Text = gPos.LDTrayZDown.ToString();

                txt_Pos_4.Text = gPos.ShuttleXTopCam.ToString();
                txt_Pos_5.Text = gPos.ShuttleXLD.ToString();
                txt_Pos_6.Text = gPos.ShuttleXTrayID.ToString();
                txt_Pos_7.Text = gPos.ShuttleXMarking.ToString();
                txt_Pos_8.Text = gPos.ShuttleXULD.ToString();

                txt_Pos_10.Text = gPos.TopCamYFirst.ToString();

                txt_Pos_12.Text = gPos.LaserYMarking.ToString();
                txt_Pos_13.Text = gPos.LaserYTrayID.ToString();


                txt_Vel_0.Text = gVel.LDTrayZUp.ToString();
                txt_Vel_1.Text = gVel.LDTrayZSeperate.ToString();
                txt_Vel_2.Text = gVel.LDTrayZShuttle.ToString();
                txt_Vel_3.Text = gVel.LDTrayZDown.ToString();

                txt_Vel_4.Text = gVel.ShuttleXTopCam.ToString();
                txt_Vel_5.Text = gVel.ShuttleXLD.ToString();
                txt_Vel_6.Text = gVel.ShuttleXTrayID.ToString();
                txt_Vel_7.Text = gVel.ShuttleXMarking.ToString();
                txt_Vel_8.Text = gVel.ShuttleXULD.ToString();

                txt_Vel_10.Text = gVel.TopCamYFirst.ToString();

                txt_Vel_12.Text = gVel.LaserYMarking.ToString();
                txt_Vel_13.Text = gVel.LaserYTrayID.ToString();


                txt_Acl_0.Text = gAcl.LDTrayZUp.ToString();
                txt_Acl_1.Text = gAcl.LDTrayZSeperate.ToString();
                txt_Acl_2.Text = gAcl.LDTrayZShuttle.ToString();
                txt_Acl_3.Text = gAcl.LDTrayZDown.ToString();

                txt_Acl_4.Text = gAcl.ShuttleXTopCam.ToString();
                txt_Acl_5.Text = gAcl.ShuttleXLD.ToString();
                txt_Acl_6.Text = gAcl.ShuttleXTrayID.ToString();
                txt_Acl_7.Text = gAcl.ShuttleXMarking.ToString();
                txt_Acl_8.Text = gAcl.ShuttleXULD.ToString();

                txt_Acl_10.Text = gAcl.TopCamYFirst.ToString();

                txt_Acl_12.Text = gAcl.LaserYMarking.ToString();
                txt_Acl_13.Text = gAcl.LaserYTrayID.ToString();
            }
            catch
            {
                gUtil.MsgBox("[Teaching] Save Fail..");
            }
        }
        public void SaveData()
        {
            try
            {
                ParameterChangeLog();

                gDevice.XSize = Convert.ToDouble(txt_XSize.Text);
                gDevice.YSize = Convert.ToDouble(txt_YSize.Text);

                if (gDevice.XTray != Convert.ToDouble(txt_XTray.Text) ||
                    gDevice.YTray != Convert.ToDouble(txt_YTray.Text))
                {
                    if (gSt.Shuttle.On != 0)
                    {
                        if (gMC.Language == eLanguage.Korean)
                            gUtil.MsgBox("작업 중 인 트레이가 있어 트레이 갯수를 수정 할 수 없습니다.");
                        else
                            gUtil.MsgBox("The count of trays cannot be modified because there are trays in progress.");
                        return;
                    }

                    gDevice.XTray = Convert.ToDouble(txt_XTray.Text);
                    gDevice.YTray = Convert.ToDouble(txt_YTray.Text);

                    SetMapData();
                    gFrm.Main.UpdateViewStrip();
                }

                gDevice.XTray = Convert.ToDouble(txt_XTray.Text);
                gDevice.XTrayPitch = Convert.ToDouble(txt_XTrayPitch.Text);
                gDevice.YTray = Convert.ToDouble(txt_YTray.Text);
                gDevice.YTrayPitch = Convert.ToDouble(txt_YTrayPitch.Text);

                gDevice.PitchMoveXVel = Convert.ToDouble(txt_PitchMoveXVel.Text);
                gDevice.PitchMoveYVel = Convert.ToDouble(txt_PitchMoveYVel.Text);

                gDevice.LaserRecipe = txt_Laser_Recipe.Text;

                gDevice.LaserTextCnt = cob_LaserTextCnt.SelectedIndex;
                gDevice.LaserTextLength = Convert.ToInt32(txt_LaserTextLength.Text);
                gDevice.LaserTextRowLength[0] = Convert.ToInt32(txt_LaserTextLength_0.Text);
                gDevice.LaserTextRowLength[1] = Convert.ToInt32(txt_LaserTextLength_1.Text);
                gDevice.LaserTextRowLength[2] = Convert.ToInt32(txt_LaserTextLength_2.Text);

                gDevice.LaserBarcodeSelect = txt_LaserBarcodeSelect.Text;
                gDevice.LaserTextSelect = txt_LaserTextSelect.Text;
                gDevice.LaserOffset.X = Convert.ToDouble(txt_LaserOffset_X.Text);
                gDevice.LaserOffset.Y = Convert.ToDouble(txt_LaserOffset_Y.Text);
                gDevice.LaserOffset.T = Convert.ToDouble(txt_LaserOffset_T.Text);
                gDevice.RecipeColor = lbl_RecipeColor.BackColor;

                gDevice.ModelCode = txt_ModelCode.Text;
                gDevice.EEEERCode = txt_EEEERCode.Text;
                gDevice.EEEERCodeStartPos = Convert.ToInt32(txt_EEEERCodeStartPos.Text);
                gDevice.EEEERCodeLength = Convert.ToInt32(txt_EEEERCodeLength.Text);
                gDevice.CompanyCodeStartPos = Convert.ToInt32(txt_CompanyCodeStartPos.Text);
                gDevice.CompanyCodeLength = Convert.ToInt32(txt_CompanyCodeLength.Text);
                gDevice.ConfigCodeStartPos = Convert.ToInt32(txt_ConfigCodeStartPos.Text);
                gDevice.ConfigCodeLength = Convert.ToInt32(txt_ConfigCodeLength.Text);
                gDevice.ModelCodeStartPos = Convert.ToInt32(txt_ModelCodeStartPos.Text);
                gDevice.ModelCodeLength = Convert.ToInt32(txt_ModelCodeLength.Text);
                gDevice.ConfigCode = txt_ConfigCode.Text;


                gPos.LDTrayZUp = Convert.ToDouble(txt_Pos_0.Text);
                gPos.LDTrayZSeperate = Convert.ToDouble(txt_Pos_1.Text);
                gPos.LDTrayZShuttle = Convert.ToDouble(txt_Pos_2.Text);
                gPos.LDTrayZDown = Convert.ToDouble(txt_Pos_3.Text);

                gPos.ShuttleXTopCam = Convert.ToDouble(txt_Pos_4.Text);
                gPos.ShuttleXLD = Convert.ToDouble(txt_Pos_5.Text);
                gPos.ShuttleXTrayID = Convert.ToDouble(txt_Pos_6.Text);
                gPos.ShuttleXMarking = Convert.ToDouble(txt_Pos_7.Text);
                gPos.ShuttleXULD = Convert.ToDouble(txt_Pos_8.Text);

                gPos.TopCamYFirst = Convert.ToDouble(txt_Pos_10.Text);

                gPos.LaserYMarking = Convert.ToDouble(txt_Pos_12.Text);
                gPos.LaserYTrayID = Convert.ToDouble(txt_Pos_13.Text);


                gVel.LDTrayZUp = Convert.ToDouble(txt_Vel_0.Text);
                gVel.LDTrayZSeperate = Convert.ToDouble(txt_Vel_1.Text);
                gVel.LDTrayZShuttle = Convert.ToDouble(txt_Vel_2.Text);
                gVel.LDTrayZDown = Convert.ToDouble(txt_Vel_3.Text);

                gVel.ShuttleXTopCam = Convert.ToDouble(txt_Vel_4.Text);
                gVel.ShuttleXLD = Convert.ToDouble(txt_Vel_5.Text);
                gVel.ShuttleXTrayID = Convert.ToDouble(txt_Vel_6.Text);
                gVel.ShuttleXMarking = Convert.ToDouble(txt_Vel_7.Text);
                gVel.ShuttleXULD = Convert.ToDouble(txt_Vel_8.Text);

                gVel.TopCamYFirst = Convert.ToDouble(txt_Vel_10.Text);

                gVel.LaserYMarking = Convert.ToDouble(txt_Vel_12.Text);
                gVel.LaserYTrayID = Convert.ToDouble(txt_Vel_13.Text);


                gAcl.LDTrayZUp = Convert.ToDouble(txt_Acl_0.Text);
                gAcl.LDTrayZSeperate = Convert.ToDouble(txt_Acl_1.Text);
                gAcl.LDTrayZShuttle = Convert.ToDouble(txt_Acl_2.Text);
                gAcl.LDTrayZDown = Convert.ToDouble(txt_Acl_3.Text);

                gAcl.ShuttleXTopCam = Convert.ToDouble(txt_Acl_4.Text);
                gAcl.ShuttleXLD = Convert.ToDouble(txt_Acl_5.Text);
                gAcl.ShuttleXTrayID = Convert.ToDouble(txt_Acl_6.Text);
                gAcl.ShuttleXMarking = Convert.ToDouble(txt_Acl_7.Text);
                gAcl.ShuttleXULD = Convert.ToDouble(txt_Acl_8.Text);

                gAcl.TopCamYFirst = Convert.ToDouble(txt_Acl_10.Text);

                gAcl.LaserYMarking = Convert.ToDouble(txt_Acl_12.Text);
                gAcl.LaserYTrayID = Convert.ToDouble(txt_Acl_13.Text);

                gData.SaveData(gMC.LastDevice);
            }
            catch
            {
                gUtil.MsgBox("[Teaching] Save Fail..");
            }
        }

        public void ParameterChangeLog()
        {
            try
            {
                if (gDevice.XSize != Convert.ToDouble(txt_XSize.Text)) gData.SaveParameterChangeLog($"[Teaching] XSize  : {gDevice.XSize} -> {txt_XSize.Text}");
                if (gDevice.YSize != Convert.ToDouble(txt_YSize.Text)) gData.SaveParameterChangeLog($"[Teaching] YSize  : {gDevice.YSize} -> {txt_YSize.Text}");

                if (gDevice.XTray != Convert.ToDouble(txt_XTray.Text)) gData.SaveParameterChangeLog($"[Teaching] XTray  : {gDevice.XTray} -> {txt_XTray.Text}");
                if (gDevice.XTrayPitch != Convert.ToDouble(txt_XTrayPitch.Text)) gData.SaveParameterChangeLog($"[Teaching] XTrayPitch  : {gDevice.XTrayPitch} -> {txt_XTrayPitch.Text}");
                if (gDevice.YTray != Convert.ToDouble(txt_YTray.Text)) gData.SaveParameterChangeLog($"[Teaching] YTray  : {gDevice.YTray} -> {txt_YTray.Text}");
                if (gDevice.YTrayPitch != Convert.ToDouble(txt_YTrayPitch.Text)) gData.SaveParameterChangeLog($"[Teaching] YTrayPitch  : {gDevice.YTrayPitch} -> {txt_YTrayPitch.Text}");

                if (gDevice.PitchMoveXVel != Convert.ToDouble(txt_PitchMoveXVel.Text)) gData.SaveParameterChangeLog($"[Teaching] PitchMoveXVel  : {gDevice.PitchMoveXVel} -> {txt_PitchMoveXVel.Text}");
                if (gDevice.PitchMoveYVel != Convert.ToDouble(txt_PitchMoveYVel.Text)) gData.SaveParameterChangeLog($"[Teaching] PitchMoveYVel  : {gDevice.PitchMoveYVel} -> {txt_PitchMoveYVel.Text}");

                if (gDevice.LaserRecipe != txt_Laser_Recipe.Text) gData.SaveParameterChangeLog($"[Teaching] LaserRecipe  : {gDevice.LaserRecipe} -> {txt_Laser_Recipe.Text}");

                if (gDevice.LaserTextCnt != cob_LaserTextCnt.SelectedIndex) gData.SaveParameterChangeLog($"[Teaching] LaserTextCnt  : {gDevice.LaserTextCnt} -> {cob_LaserTextCnt.Text}");
                if (gDevice.LaserTextLength != Convert.ToInt32(txt_LaserTextLength.Text)) gData.SaveParameterChangeLog($"[Teaching] LaserTextLength  : {gDevice.LaserTextLength} -> {txt_LaserTextLength.Text}");
                if (gDevice.LaserTextRowLength[0] != Convert.ToInt32(txt_LaserTextLength_0.Text)) gData.SaveParameterChangeLog($"[Teaching] LaserTextRowLength[0]   : {gDevice.LaserTextRowLength[0]} -> {txt_LaserTextLength_0.Text}");
                if (gDevice.LaserTextRowLength[1] != Convert.ToInt32(txt_LaserTextLength_1.Text)) gData.SaveParameterChangeLog($"[Teaching] LaserTextRowLength[1]   : {gDevice.LaserTextRowLength[1]} -> {txt_LaserTextLength_1.Text}");
                if (gDevice.LaserTextRowLength[2] != Convert.ToInt32(txt_LaserTextLength_2.Text)) gData.SaveParameterChangeLog($"[Teaching] LaserTextRowLength[2]   : {gDevice.LaserTextRowLength[2]} -> {txt_LaserTextLength_2.Text}");

                if (gDevice.LaserBarcodeSelect != txt_LaserBarcodeSelect.Text) gData.SaveParameterChangeLog($"[Teaching] LaserBarcodeSelect  : {gDevice.LaserBarcodeSelect} -> {txt_LaserBarcodeSelect.Text}");
                if (gDevice.LaserTextSelect != txt_LaserTextSelect.Text) gData.SaveParameterChangeLog($"[Teaching] LaserTextSelect  : {gDevice.LaserTextSelect} -> {txt_LaserTextSelect.Text}");
                if (gDevice.LaserOffset.X != Convert.ToDouble(txt_LaserOffset_X.Text)) gData.SaveParameterChangeLog($"[Teaching] LaserOffset.Y  : {gDevice.LaserOffset.X} -> {txt_LaserOffset_X.Text}");
                if (gDevice.LaserOffset.Y != Convert.ToDouble(txt_LaserOffset_Y.Text)) gData.SaveParameterChangeLog($"[Teaching] LaserOffset.X  : {gDevice.LaserOffset.Y} -> {txt_LaserOffset_Y.Text}");
                if (gDevice.LaserOffset.T != Convert.ToDouble(txt_LaserOffset_T.Text)) gData.SaveParameterChangeLog($"[Teaching] LaserOffset.T  : {gDevice.LaserOffset.T} -> {txt_LaserOffset_T.Text}");
                if (gDevice.RecipeColor != lbl_RecipeColor.BackColor) gData.SaveParameterChangeLog($"[Teaching] RecipeColor  : {gDevice.RecipeColor} -> {lbl_RecipeColor.BackColor}");

                if (gDevice.ModelCode != txt_ModelCode.Text) gData.SaveParameterChangeLog($"[Teaching] ModelCode  : {gDevice.ModelCode} -> {txt_ModelCode.Text}");
                if (gDevice.EEEERCodeStartPos != Convert.ToInt32(txt_EEEERCodeStartPos.Text)) gData.SaveParameterChangeLog($"[Teaching] EEEERCodeStartPos  : {gDevice.EEEERCodeStartPos} -> {txt_EEEERCodeStartPos.Text}");
                if (gDevice.EEEERCodeLength != Convert.ToInt32(txt_EEEERCodeLength.Text)) gData.SaveParameterChangeLog($"[Teaching] EEEERCodeLength  : {gDevice.EEEERCodeLength} -> {txt_EEEERCodeLength.Text}");
                if (gDevice.CompanyCodeStartPos != Convert.ToInt32(txt_CompanyCodeStartPos.Text)) gData.SaveParameterChangeLog($"[Teaching] CompanyCodeStartPos  : {gDevice.CompanyCodeStartPos} -> {txt_CompanyCodeStartPos.Text}");
                if (gDevice.CompanyCodeLength != Convert.ToInt32(txt_CompanyCodeLength.Text)) gData.SaveParameterChangeLog($"[Teaching] CompanyCodeLength  : {gDevice.CompanyCodeLength} -> {txt_CompanyCodeLength.Text}");
                if (gDevice.ConfigCodeStartPos != Convert.ToInt32(txt_ConfigCodeStartPos.Text)) gData.SaveParameterChangeLog($"[Teaching] ConfigCodeStartPos  : {gDevice.ConfigCodeStartPos} -> {txt_ConfigCodeStartPos.Text}");
                if (gDevice.ConfigCodeLength != Convert.ToInt32(txt_ConfigCodeLength.Text)) gData.SaveParameterChangeLog($"[Teaching] ConfigCodeLength  : {gDevice.ConfigCodeLength} -> {txt_ConfigCodeLength.Text}");
                if (gDevice.ModelCodeStartPos != Convert.ToInt32(txt_ModelCodeStartPos.Text)) gData.SaveParameterChangeLog($"[Teaching] ModelCodeStartPos  : {gDevice.ModelCodeStartPos} -> {txt_ModelCodeStartPos.Text}");
                if (gDevice.ModelCodeLength != Convert.ToInt32(txt_ModelCodeLength.Text)) gData.SaveParameterChangeLog($"[Teaching] ModelCodeLength  : {gDevice.ModelCodeLength} -> {txt_ModelCodeLength.Text}");
                if (gDevice.EEEERCode != txt_EEEERCode.Text) gData.SaveParameterChangeLog($"[Teaching] EEEERCode  : {gDevice.EEEERCode} -> {txt_EEEERCode.Text}");
                if (gDevice.ConfigCode != txt_ConfigCode.Text) gData.SaveParameterChangeLog($"[Teaching] ConfigRCode  : {gDevice.ConfigCode} -> {txt_ConfigCode.Text}");


                if (gPos.LDTrayZUp != Convert.ToDouble(txt_Pos_0.Text)) gData.SaveParameterChangeLog($"[Teaching] Pos.LDTrayZUp  : {gPos.LDTrayZUp} -> {txt_Pos_0.Text}");
                if (gPos.LDTrayZSeperate != Convert.ToDouble(txt_Pos_1.Text)) gData.SaveParameterChangeLog($"[Teaching] Pos.LDTrayZSeperate  : {gPos.LDTrayZSeperate} -> {txt_Pos_1.Text}");
                if (gPos.LDTrayZShuttle != Convert.ToDouble(txt_Pos_2.Text)) gData.SaveParameterChangeLog($"[Teaching] Pos.LDTrayZShuttle  : {gPos.LDTrayZShuttle} -> {txt_Pos_2.Text}");
                if (gPos.LDTrayZDown != Convert.ToDouble(txt_Pos_3.Text)) gData.SaveParameterChangeLog($"[Teaching] Pos.LDTrayZDown  : {gPos.LDTrayZDown} -> {txt_Pos_3.Text}");

                if (gPos.ShuttleXTopCam != Convert.ToDouble(txt_Pos_4.Text)) gData.SaveParameterChangeLog($"[Teaching] Pos.ShuttleXTopCam  : {gPos.ShuttleXTopCam} -> {txt_Pos_4.Text}");
                if (gPos.ShuttleXLD != Convert.ToDouble(txt_Pos_5.Text)) gData.SaveParameterChangeLog($"[Teaching] Pos.ShuttleXLD  : {gPos.ShuttleXLD} -> {txt_Pos_5.Text}");
                if (gPos.ShuttleXTrayID != Convert.ToDouble(txt_Pos_6.Text)) gData.SaveParameterChangeLog($"[Teaching] Pos.ShuttleXTrayID  : {gPos.ShuttleXTrayID} -> {txt_Pos_6.Text}");
                if (gPos.ShuttleXMarking != Convert.ToDouble(txt_Pos_7.Text)) gData.SaveParameterChangeLog($"[Teaching] Pos.ShuttleXMarking  : {gPos.ShuttleXMarking} -> {txt_Pos_7.Text}");
                if (gPos.ShuttleXULD != Convert.ToDouble(txt_Pos_8.Text)) gData.SaveParameterChangeLog($"[Teaching] Pos.ShuttleXULD  : {gPos.ShuttleXULD} -> {txt_Pos_8.Text}");

                if (gPos.TopCamYFirst != Convert.ToDouble(txt_Pos_10.Text)) gData.SaveParameterChangeLog($"[Teaching] Pos.TopCamYFirst  : {gPos.TopCamYFirst} -> {txt_Pos_10.Text}");

                if (gPos.LaserYMarking != Convert.ToDouble(txt_Pos_12.Text)) gData.SaveParameterChangeLog($"[Teaching] Pos.LaserYMarking  : {gPos.LaserYMarking} -> {txt_Pos_12.Text}");
                if (gPos.LaserYTrayID != Convert.ToDouble(txt_Pos_13.Text)) gData.SaveParameterChangeLog($"[Teaching] Pos.LaserYTrayID  : {gPos.LaserYTrayID} -> {txt_Pos_13.Text}");


                if (gVel.LDTrayZUp != Convert.ToDouble(txt_Vel_0.Text)) gData.SaveParameterChangeLog($"[Teaching] Vel.LDTrayZUp  : {gVel.LDTrayZUp} -> {txt_Vel_0.Text}");
                if (gVel.LDTrayZSeperate != Convert.ToDouble(txt_Vel_1.Text)) gData.SaveParameterChangeLog($"[Teaching] Vel.LDTrayZSeperate  : {gVel.LDTrayZSeperate} -> {txt_Vel_1.Text}");
                if (gVel.LDTrayZShuttle != Convert.ToDouble(txt_Vel_2.Text)) gData.SaveParameterChangeLog($"[Teaching] Vel.LDTrayZShuttle  : {gVel.LDTrayZShuttle} -> {txt_Vel_2.Text}");
                if (gVel.LDTrayZDown != Convert.ToDouble(txt_Vel_3.Text)) gData.SaveParameterChangeLog($"[Teaching] Vel.LDTrayZDown  : {gVel.LDTrayZDown} -> {txt_Vel_3.Text}");

                if (gVel.ShuttleXTopCam != Convert.ToDouble(txt_Vel_4.Text)) gData.SaveParameterChangeLog($"[Teaching] Vel.ShuttleXTopCam  : {gVel.ShuttleXTopCam} -> {txt_Vel_4.Text}");
                if (gVel.ShuttleXLD != Convert.ToDouble(txt_Vel_5.Text)) gData.SaveParameterChangeLog($"[Teaching] Vel.ShuttleXLD  : {gVel.ShuttleXLD} -> {txt_Vel_5.Text}");
                if (gVel.ShuttleXTrayID != Convert.ToDouble(txt_Vel_6.Text)) gData.SaveParameterChangeLog($"[Teaching] Vel.ShuttleXTrayID  : {gVel.ShuttleXTrayID} -> {txt_Vel_6.Text}");
                if (gVel.ShuttleXMarking != Convert.ToDouble(txt_Vel_7.Text)) gData.SaveParameterChangeLog($"[Teaching] Vel.ShuttleXMarking  : {gVel.ShuttleXMarking} -> {txt_Vel_7.Text}");
                if (gVel.ShuttleXULD != Convert.ToDouble(txt_Vel_8.Text)) gData.SaveParameterChangeLog($"[Teaching] Vel.ShuttleXULD  : {gVel.ShuttleXULD} -> {txt_Vel_8.Text}");

                if (gVel.TopCamYFirst != Convert.ToDouble(txt_Vel_10.Text)) gData.SaveParameterChangeLog($"[Teaching] Vel.TopCamYFirst  : {gVel.TopCamYFirst} -> {txt_Vel_10.Text}");

                if (gVel.LaserYMarking != Convert.ToDouble(txt_Vel_12.Text)) gData.SaveParameterChangeLog($"[Teaching] Vel.LaserYMarking  : {gVel.LaserYMarking} -> {txt_Vel_12.Text}");
                if (gVel.LaserYTrayID != Convert.ToDouble(txt_Vel_13.Text)) gData.SaveParameterChangeLog($"[Teaching] Vel.LaserYTrayID  : {gVel.LaserYTrayID} -> {txt_Vel_13.Text}");


                if (gAcl.LDTrayZUp != Convert.ToDouble(txt_Acl_0.Text)) gData.SaveParameterChangeLog($"[Teaching] Acl.LDTrayZUp  : {gAcl.LDTrayZUp} -> {txt_Acl_0.Text}");
                if (gAcl.LDTrayZSeperate != Convert.ToDouble(txt_Acl_1.Text)) gData.SaveParameterChangeLog($"[Teaching] Acl.LDTrayZSeperate  : {gAcl.LDTrayZSeperate} -> {txt_Acl_1.Text}");
                if (gAcl.LDTrayZShuttle != Convert.ToDouble(txt_Acl_2.Text)) gData.SaveParameterChangeLog($"[Teaching] Acl.LDTrayZShuttle  : {gAcl.LDTrayZShuttle} -> {txt_Acl_2.Text}");
                if (gAcl.LDTrayZDown != Convert.ToDouble(txt_Acl_3.Text)) gData.SaveParameterChangeLog($"[Teaching] Acl.LDTrayZDown  : {gAcl.LDTrayZDown} -> {txt_Acl_3.Text}");

                if (gAcl.ShuttleXTopCam != Convert.ToDouble(txt_Acl_4.Text)) gData.SaveParameterChangeLog($"[Teaching] Acl.ShuttleXTopCam  : {gAcl.ShuttleXTopCam} -> {txt_Acl_4.Text}");
                if (gAcl.ShuttleXLD != Convert.ToDouble(txt_Acl_5.Text)) gData.SaveParameterChangeLog($"[Teaching] Acl.ShuttleXLD  : {gAcl.ShuttleXLD} -> {txt_Acl_5.Text}");
                if (gAcl.ShuttleXTrayID != Convert.ToDouble(txt_Acl_6.Text)) gData.SaveParameterChangeLog($"[Teaching] Acl.ShuttleXTrayID  : {gAcl.ShuttleXTrayID} -> {txt_Acl_6.Text}");
                if (gAcl.ShuttleXMarking != Convert.ToDouble(txt_Acl_7.Text)) gData.SaveParameterChangeLog($"[Teaching] Acl.ShuttleXMarking  : {gAcl.ShuttleXMarking} -> {txt_Acl_7.Text}");
                if (gAcl.ShuttleXULD != Convert.ToDouble(txt_Acl_8.Text)) gData.SaveParameterChangeLog($"[Teaching] Acl.ShuttleXULD  : {gAcl.ShuttleXULD} -> {txt_Acl_8.Text}");

                if (gAcl.TopCamYFirst != Convert.ToDouble(txt_Acl_10.Text)) gData.SaveParameterChangeLog($"[Teaching] Acl.TopCamYFirst  : {gAcl.TopCamYFirst} -> {txt_Acl_10.Text}");

                if (gAcl.LaserYMarking != Convert.ToDouble(txt_Acl_12.Text)) gData.SaveParameterChangeLog($"[Teaching] Acl.LaserYMarking  : {gAcl.LaserYMarking} -> {txt_Acl_12.Text}");
                if (gAcl.LaserYTrayID != Convert.ToDouble(txt_Acl_13.Text)) gData.SaveParameterChangeLog($"[Teaching] Acl.LaserYTrayID  : {gAcl.LaserYTrayID} -> {txt_Acl_13.Text}");


            }
            catch
            {
            }
        }
        private void btn_Set_Click(object sender, EventArgs e)
        {
            if (!gMC.HomeFinish)
            {
                gUtil.MsgBox(gMC.Language == eLanguage.Korean ? "원점 복귀 해주세요..." : "Please Initialize...");
                return;
            }

            if (gMC.CurrMode != CurrModeID.ID_MANUAL) return;

            Button btnSender = (Button)sender;
            string sBtnName = btnSender.Name.ToString();
            int nIndex = Convert.ToUInt16(sBtnName.Substring(8, sBtnName.Length - 8));

            if (nIndex >= 0 && nIndex <= 3)
            {
                txt_Pos[nIndex].Text = gAxis.GetCPos(AXIS.LD_TRAY_Z).ToString();
            }
            else if (nIndex >= 4 && nIndex <= 8)
            {
                txt_Pos[nIndex].Text = gAxis.GetCPos(AXIS.SHUTTLE_X).ToString();
            }
            else if (nIndex >= 10 && nIndex <= 10)
            {
                txt_Pos[nIndex].Text = gAxis.GetCPos(AXIS.TOPCAM_Y).ToString();
            }
            else if (nIndex >= 12 && nIndex <= 13)
            {
                txt_Pos[nIndex].Text = gAxis.GetCPos(AXIS.LASER_Y).ToString();
            }
        }

        private void btn_Move_Click(object sender, EventArgs e)
        {
            if (!gMC.HomeFinish)
            {
                gUtil.MsgBox(gMC.Language == eLanguage.Korean ? "원점 복귀 해주세요..." : "Please Initialize...");
                return;
            }

            if (gMC.CurrMode != CurrModeID.ID_MANUAL) return;

            if (gOP.DoorOpen() || AxisMoving()) return;

            gUtil.MsgBox(gMC.Language == eLanguage.Korean ? "이 축을 이동 하시겠습니까?" : "Do you want to move this axis?", 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo, "YES", "NO", "");

            if (!gMsg.MsgOk) return;

            Button btnSender = (Button)sender;
            string sBtnName = btnSender.Name.ToString();
            int nIndex = Convert.ToInt32(sBtnName.Substring(9, sBtnName.Length - 9));
            double dPos = 0;
            double dVel = 10;
            double dAcl = 200;

            try
            {
                dPos = Convert.ToDouble(txt_Pos[nIndex].Text);
                dVel = Convert.ToDouble(txt_Vel[nIndex].Text);
                dAcl = Convert.ToDouble(txt_Acl[nIndex].Text);

                if (dVel > 300) dVel = 300;
            }
            catch
            {
                return;
            }

            if (nIndex >= 0 && nIndex <= 3)
            {
                if (gSeq.LD.Interlock()) return;

                gAxis.MoveAbs(AXIS.LD_TRAY_Z, dPos, dVel, dAcl);
            }
            else if (nIndex >= 4 && nIndex <= 8)
            {
                if (gSeq.Shuttle.Interlock()) return;

                gAxis.MoveAbs(AXIS.SHUTTLE_X, dPos, dVel, dAcl);
            }
            else if (nIndex >= 10 && nIndex <= 10)
            {
                gAxis.MoveAbs(AXIS.TOPCAM_Y, dPos, dVel, dAcl);
            }
            else if (nIndex >= 12 && nIndex <= 13)
            {
                gAxis.MoveAbs(AXIS.LASER_Y, dPos, dVel, dAcl);
            }
        }

        private void btn_LD_TRAY_Z_Jog_MouseUp(object sender, MouseEventArgs e)
        {
            if (rdo_Jog_0.Checked == false) return;
            gAxis.Stop(AXIS.LD_TRAY_Z);
        }

        private void btn_LD_TRAY_Z_Jog_MouseDown(object sender, MouseEventArgs e)
        {
            if (gMC.CurrMode != CurrModeID.ID_MANUAL) return;
            if (gOP.DoorOpen()) return;

            double dPos = 0;
            double dVel = 10;
            try
            {
                if (rdo_Jog_1.Checked)
                    dPos = 0.1;
                else if (rdo_Jog_2.Checked)
                    dPos = 0.5;
                else if (rdo_Jog_3.Checked)
                    dPos = 1;
                else if (rdo_Jog_4.Checked)
                    dPos = Convert.ToDouble(txt_JogDistance.Text);
                else if (rdo_Jog_5.Checked)
                    dPos = gDevice.XTrayPitch * 2;

                dVel = Convert.ToDouble(txt_JogVel.Text);

                if (dVel > 100) dVel = 100;
            }
            catch
            {
                return;
            }
            Button btnSender = (Button)sender;
            string sBtnName = btnSender.Name.ToString();
            int nIndex = Convert.ToInt32(sBtnName.Substring(sBtnName.Length - 1, 1));

            if (dPos > 1 || rdo_Jog_0.Checked)
            {
                if (gSeq.LD.Interlock()) return;
            }
            if (rdo_Jog_0.Checked)
            {
                gAxis.Jog(AXIS.LD_TRAY_Z, nIndex, dVel, 200);
                return;
            }

            switch (nIndex)
            {
                case 0:
                    gAxis.MoveInc(AXIS.LD_TRAY_Z, -dPos, dVel, 200);
                    break;
                case 1:
                    gAxis.MoveInc(AXIS.LD_TRAY_Z, dPos, dVel, 200);
                    break;
            }
        }

        private void btn_CAM_Y_Jog_MouseUp(object sender, MouseEventArgs e)
        {
            if (rdo_Jog_0.Checked == false) return;
            gAxis.Stop(AXIS.TOPCAM_Y);
        }

        private void btn_CAM_Y_Jog_MouseDown(object sender, MouseEventArgs e)
        {
            if (gMC.CurrMode != CurrModeID.ID_MANUAL) return;
            if (gOP.DoorOpen()) return;

            double dPos = 0;
            double dVel = 10;
            try
            {
                if (rdo_Jog_1.Checked)
                    dPos = 0.1;
                else if (rdo_Jog_2.Checked)
                    dPos = 0.5;
                else if (rdo_Jog_3.Checked)
                    dPos = 1;
                else if (rdo_Jog_4.Checked)
                    dPos = Convert.ToDouble(txt_JogDistance.Text);
                else if (rdo_Jog_5.Checked)
                    dPos = gDevice.YTrayPitch;

                dVel = Convert.ToDouble(txt_JogVel.Text);

                if (dVel > 100) dVel = 100;
            }
            catch
            {
                return;
            }
            Button btnSender = (Button)sender;
            string sBtnName = btnSender.Name.ToString();
            int nIndex = Convert.ToInt32(sBtnName.Substring(sBtnName.Length - 1, 1));

            if (dPos > 1 || rdo_Jog_0.Checked)
            {
            }
            if (rdo_Jog_0.Checked)
            {
                gAxis.Jog(AXIS.TOPCAM_Y, nIndex, dVel, 200);
                return;
            }

            switch (nIndex)
            {
                case 0:
                    gAxis.MoveInc(AXIS.TOPCAM_Y, -dPos, dVel, 200);
                    break;
                case 1:
                    gAxis.MoveInc(AXIS.TOPCAM_Y, dPos, dVel, 200);
                    break;
            }
        }

        private void btn_LASER_Y_Jog_MouseUp(object sender, MouseEventArgs e)
        {
            if (rdo_Jog_0.Checked == false) return;
            gAxis.Stop(AXIS.LASER_Y);
        }

        private void btn_LASER_Y_Jog_MouseDown(object sender, MouseEventArgs e)
        {
            if (gMC.CurrMode != CurrModeID.ID_MANUAL) return;
            if (gOP.DoorOpen()) return;

            double dPos = 0;
            double dVel = 10;
            try
            {
                if (rdo_Jog_1.Checked)
                    dPos = 0.1;
                else if (rdo_Jog_2.Checked)
                    dPos = 0.5;
                else if (rdo_Jog_3.Checked)
                    dPos = 1;
                else if (rdo_Jog_4.Checked)
                    dPos = Convert.ToDouble(txt_JogDistance.Text);
                else if (rdo_Jog_5.Checked)
                    dPos = gDevice.YTrayPitch;

                dVel = Convert.ToDouble(txt_JogVel.Text);

                if (dVel > 100) dVel = 100;
            }
            catch
            {
                return;
            }
            Button btnSender = (Button)sender;
            string sBtnName = btnSender.Name.ToString();
            int nIndex = Convert.ToInt32(sBtnName.Substring(sBtnName.Length - 1, 1));

            if (dPos > 1 || rdo_Jog_0.Checked)
            {
            }
            if (rdo_Jog_0.Checked)
            {
                gAxis.Jog(AXIS.LASER_Y, nIndex, dVel, 200);
                return;
            }

            switch (nIndex)
            {
                case 0:
                    gAxis.MoveInc(AXIS.LASER_Y, -dPos, dVel, 200);
                    break;
                case 1:
                    gAxis.MoveInc(AXIS.LASER_Y, dPos, dVel, 200);
                    break;
            }
        }
        private void btn_SHUTTLE_X_Jog_MouseUp(object sender, MouseEventArgs e)
        {
            if (rdo_Jog_0.Checked == false) return;
            gAxis.Stop(AXIS.SHUTTLE_X);
        }

        private void btn_SHUTTLE_X_Jog_MouseDown(object sender, MouseEventArgs e)
        {
            if (gMC.CurrMode != CurrModeID.ID_MANUAL) return;
            if (gOP.DoorOpen()) return;

            double dPos = 0;
            double dVel = 10;
            try
            {
                if (rdo_Jog_1.Checked)
                    dPos = 0.1;
                else if (rdo_Jog_2.Checked)
                    dPos = 0.5;
                else if (rdo_Jog_3.Checked)
                    dPos = 1;
                else if (rdo_Jog_4.Checked)
                    dPos = Convert.ToDouble(txt_JogDistance.Text);
                else if (rdo_Jog_5.Checked)
                    dPos = gDevice.XTrayPitch;

                dVel = Convert.ToDouble(txt_JogVel.Text);

                if (dVel > 100) dVel = 100;
            }
            catch
            {
                return;
            }
            Button btnSender = (Button)sender;
            string sBtnName = btnSender.Name.ToString();
            int nIndex = Convert.ToInt32(sBtnName.Substring(sBtnName.Length - 1, 1));

            if (dPos > 1 || rdo_Jog_0.Checked)
            {
                if (gSeq.Shuttle.Interlock()) return;
            }
            if (rdo_Jog_0.Checked)
            {
                gAxis.Jog(AXIS.SHUTTLE_X, nIndex, dVel, 200);
                return;
            }

            switch (nIndex)
            {
                case 0:
                    gAxis.MoveInc(AXIS.SHUTTLE_X, -dPos, dVel, 200);
                    break;
                case 1:
                    gAxis.MoveInc(AXIS.SHUTTLE_X, dPos, dVel, 200);
                    break;
            }
        }

        private void btn_Home_Click(object sender, EventArgs e)
        {
            if (gMC.CurrMode == CurrModeID.ID_ERROR)
            {
                gOP.SetReset();
                return;
            }

            if (gMC.CurrMode != CurrModeID.ID_MANUAL) return;

            Button btnSender = (Button)sender;
            string sBtnName = btnSender.Name.ToString();
            int nIndex = Convert.ToInt32(sBtnName.Substring(9, sBtnName.Length - 9));

            switch (nIndex)
            {
                case 0:
                    if (gMC.Language == eLanguage.Korean)
                        gUtil.MsgBox("로더 트레이 파트 원점 복귀?", 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);
                    else
                        gUtil.MsgBox("Loader Tray Parts Initial?", 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);

                    if (gMsg.MsgOk)
                    {
                        gSeq.LD.m_nHomeStep = 0;
                        gSeq.LD.m_bSemiHome = true;
                        gMC.CurrMode = CurrModeID.ID_SEMIORIGIN;
                        gMC.Home[nIndex] = false;
                    }
                    break;
                case 1:
                    if (gMC.Language == eLanguage.Korean)
                        gUtil.MsgBox("셔틀 / 상부 카메라 파트 원점 복귀?", 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);
                    else
                        gUtil.MsgBox("Shuttle / Top Camera Parts Initial?", 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);

                    if (gMsg.MsgOk)
                    {
                        gSeq.Shuttle.m_nHomeStep = 0;
                        gSeq.Shuttle.m_bSemiHome = true;
                        gMC.CurrMode = CurrModeID.ID_SEMIORIGIN;
                        gMC.Home[nIndex] = false;
                    }
                    break;
                case 2:
                    if (gMC.Language == eLanguage.Korean)
                        gUtil.MsgBox("레이저 파트 원점 복귀?", 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);
                    else
                        gUtil.MsgBox("Laser Parts Initial?", 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);

                    if (gMsg.MsgOk)
                    {
                        gSeq.Laser.m_nHomeStep = 0;
                        gSeq.Laser.m_bSemiHome = true;
                        gMC.CurrMode = CurrModeID.ID_SEMIORIGIN;
                        gMC.Home[nIndex] = false;
                    }
                    break;
                case 3:
                    if (gMC.Language == eLanguage.Korean)
                        gUtil.MsgBox("언로더 트레이 파트 원점 복귀?", 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);
                    else
                        gUtil.MsgBox("Unloader Tray Parts Initial?", 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);

                    if (gMsg.MsgOk)
                    {
                        gSeq.ULD.m_nHomeStep = 0;
                        gSeq.ULD.m_bSemiHome = true;
                        gMC.CurrMode = CurrModeID.ID_SEMIORIGIN;
                        gMC.Home[nIndex] = false;
                    }
                    break;
            }
        }

        private void txt_DoubleClick(object sender, EventArgs e)
        {
            frmKeypad kb = new frmKeypad();

            TextBox mtxt = (TextBox)sender;
            string stxtName = mtxt.Text;

            kb.msValue = stxtName;
            kb.minValue = -2000;
            kb.maxValue = 2000;
            kb.ShowDialog();

            mtxt.Text = kb.msValue;
        }

        private void TabControl_DrawItem(object sender, DrawItemEventArgs e)
        {
            TabControl m_tabControl = (TabControl)sender;

            string tabName = m_tabControl.TabPages[e.Index].Text;
            Rectangle recTab = e.Bounds;

            using (StringFormat sftTab = new StringFormat()
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            })
            using (SolidBrush sb = new SolidBrush(Color.FromArgb(64, 64, 64)))
            {
                Font fntTab = e.Font;
                Brush bshBack;
                Brush bshFore;

                if (e.Index == m_tabControl.SelectedIndex)
                {
                    fntTab = new Font(e.Font, FontStyle.Bold);
                    bshBack = new LinearGradientBrush(e.Bounds, Color.DodgerBlue, Color.RoyalBlue, LinearGradientMode.Horizontal);
                    bshFore = Brushes.White;
                }
                else
                {
                    bshBack = new SolidBrush(Color.FromArgb(64, 64, 64));
                    bshFore = new SolidBrush(Color.White);
                }

                if (e.Index == m_tabControl.SelectedIndex)
                    e.Graphics.FillRectangle(bshBack, recTab);
                else
                    e.Graphics.FillRectangle(bshBack, recTab.X - 2, recTab.Y - 2, recTab.Width + 4, recTab.Height + 4);

                if (m_tabControl.SelectedIndex > 0)
                    e.Graphics.FillRectangle(sb, 0, 0, 2, m_tabControl.ItemSize.Height + 4);

                e.Graphics.DrawString(tabName, fntTab, bshFore, recTab, sftTab);

                Rectangle lastTabRect = m_tabControl.GetTabRect(m_tabControl.TabPages.Count - 1);
                Rectangle background = new Rectangle(lastTabRect.Right, 0, m_tabControl.Right - lastTabRect.Right, lastTabRect.Height + 1);
                e.Graphics.FillRectangle(sb, background);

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
            }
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

        private void btn_CamView_Click(object sender, EventArgs e)
        {
            this.KeyPreview = false;
            Timer_Scan.Enabled = false;

            if (gFrm.CamView == null)
            {
                gFrm.CamView = new frmCamView();

                gFrm.CamView.MdiParent = this.MdiParent;
                gFrm.CamView.Show();
            }
            else
            {
                gFrm.CamView.BringToFront();
                gFrm.CamView.FormInitialize();
            }

            gMC.Window = WindowID.ID_CAMERA;

        }

        private void btn_OPStop_Click(object sender, EventArgs e)
        {
            gOP.SetStop();
        }

        public bool AxisMoving()
        {
            for (int AxisNo = 0; AxisNo < gAxis.m_nMaxAxis; AxisNo++)
            {
                if (gAxis.MotionDone(AxisNo) == 1)
                {
                    return true;
                }
            }
            return false;
        }

        private void lbl_Output_Click(object sender, EventArgs e)
        {
            Label chksender = (Label)sender;
            string sChkBoxName = chksender.Name.ToString();
            int nIndex = Convert.ToInt32(sChkBoxName.Substring(11, sChkBoxName.Length - 11));

            gData.SaveLog(string.Format("[Teaching] Cylinder Click : {0}", nIndex));

            gIO.OutPort(nIndex, !gIO.GetOutPort(nIndex));
        }
        private void Menu_SelectAll_Click(object sender, EventArgs e)
        {
            int nUnitIndex = -1;
            bool bSelected;

            try
            {
                int nXNum = 0;
                int nYNum = 0;

                nXNum = (int)gDevice.XTray;
                nYNum = (int)gDevice.YTray;

                if (m_sTrayMap.Substring(0, 1) == "0")
                    bSelected = true;
                else
                    bSelected = false;

                for (int i = 0; i < nXNum * nYNum; i++)
                {
                    nUnitIndex = m_UnitArea[i].Index;
                    if (bSelected)
                    {
                        m_sTrayMap = gData.UpdateMapData(m_sTrayMap, nUnitIndex, "2");
                    }
                    else
                    {
                        m_sTrayMap = gData.UpdateMapData(m_sTrayMap, nUnitIndex, "0");
                    }
                }

                ViewStrip();
            }
            catch
            {

            }
        }

        private void Menu_SelectRow_Click(object sender, EventArgs e)
        {
            bool bSelected;
            int nRow = Convert.ToInt32(Math.Truncate(nSelUnit / gDevice.XTray));

            if (nSelUnit == -1) return;

            try
            {
                int nXNum = 0;
                int nYNum = 0;

                nXNum = (int)gDevice.XTray;
                nYNum = (int)gDevice.YTray;

                if (m_sTrayMap.Substring(nSelUnit, 1) == "0")
                    bSelected = true;
                else
                    bSelected = false;

                for (int i = Convert.ToInt32(nRow * nXNum); i < (nRow + 1) * nXNum; i++)
                {
                    if (bSelected)
                        m_sTrayMap = gData.UpdateMapData(m_sTrayMap, i, "2");
                    else
                        m_sTrayMap = gData.UpdateMapData(m_sTrayMap, i, "0");
                }

                ViewStrip();
            }
            catch
            {

            }
        }

        private void Menu_SelectColumn_Click(object sender, EventArgs e)
        {
            bool bSelected;
            int nColumn = Convert.ToInt32(nSelUnit % gDevice.XTray);

            if (nSelUnit == -1) return;

            try
            {
                int nXNum = 0;
                int nYNum = 0;

                nXNum = (int)gDevice.XTray;
                nYNum = (int)gDevice.YTray;

                if (m_sTrayMap.Substring(nSelUnit, 1) == "0")
                    bSelected = true;
                else
                    bSelected = false;

                for (int i = nColumn; i < nXNum * nYNum; i += nXNum)
                {
                    if (bSelected)
                        m_sTrayMap = gData.UpdateMapData(m_sTrayMap, i, "2");
                    else
                        m_sTrayMap = gData.UpdateMapData(m_sTrayMap, i, "0");
                }

                ViewStrip();
            }
            catch
            {

            }
        }

        public void SetMapData()
        {
            try
            {
                int nXNum = 0;
                int nYNum = 0;

                nXNum = (int)gDevice.XTray;
                nYNum = (int)gDevice.YTray;

                if (m_sTrayMap == null || m_sTrayMap == "" || m_sTrayMap.Length != nXNum * nYNum)
                {
                    m_sTrayMap = "";

                    for (int i = 0; i < nXNum * nYNum; i++)
                    {
                        m_sTrayMap += "2";
                        m_UnitArea[i].Index = i;
                    }
                }

                ViewStrip();
            }
            catch
            {

            }
        }

        private void picStrip_MouseClick(object sender, MouseEventArgs e)
        {
            if (gMC.CurrMode != CurrModeID.ID_MANUAL) return;
            if (gManu.MarkingTest) return;

            int nUnitIndex = -1;
            nSelUnit = -1;

            int nXNum = 0;
            int nYNum = 0;

            nXNum = (int)gDevice.XTray;
            nYNum = (int)gDevice.YTray;

            for (int i = 0; i < nXNum * nYNum; i++)
            {
                if ((e.X >= m_UnitArea[i].x1 && e.X <= m_UnitArea[i].x2) && (e.Y >= m_UnitArea[i].y1 && e.Y <= m_UnitArea[i].y2))
                {
                    nUnitIndex = m_UnitArea[i].Index;
                    nSelUnit = nUnitIndex;
                }
            }

            if (nUnitIndex == -1) return;

            if (e.Button == MouseButtons.Left)
            {
                if ((m_sTrayMap.Substring(nUnitIndex, 1) == "0"))
                {
                    m_sTrayMap = gData.UpdateMapData(m_sTrayMap, nUnitIndex, "2");
                }
                else if ((m_sTrayMap.Substring(nUnitIndex, 1) == "2"))
                {
                    m_sTrayMap = gData.UpdateMapData(m_sTrayMap, nUnitIndex, "0");
                }

                SetMapData();
            }
            else if (e.Button == MouseButtons.Right)
            {
                int MouseX = MousePosition.X;
                int MouseY = MousePosition.Y;
                ContextMenuUnit.Show(MouseX, MouseY);

                nMenuUnitIndex = nUnitIndex;
            }
        }

        public void ViewStrip()
        {
            try
            {
                short nIndex = 0;
                float fUnitWidth = 0;
                float fUnitHeight = 0;
                float fXUnitGap = 0;
                float fYUnitGap = 0;
                float fXEmptyGap = 0;
                float fYEmptyGap = 0;
                float fXPoint = 0;
                float fYPoint = 0;
                float fXNum = 0;
                float fYNum = 0;

                fXNum = (float)gDevice.XTray;
                fYNum = (float)gDevice.YTray;

                string sMap = m_sTrayMap;

                Bitmap oImage = new Bitmap(picStrip.Width, picStrip.Height);
                using (Graphics Graphics = Graphics.FromImage(oImage))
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

                    if (sMap == null || sMap == "")
                    {
                        for (int i = 0; i < fXNum * fYNum; i++)
                        {
                            sMap = sMap + "2";
                        }

                        m_sTrayMap = sMap;
                    }

                    Font font = new Font("Segoe UI", 8.5F);

                    for (float fYUnit = 0; fYUnit < fYNum; fYUnit++)
                    {
                        for (float fXUnit = 0; fXUnit < fXNum; fXUnit++)
                        {
                            fXPoint = fXEmptyGap + ((fUnitWidth + fXUnitGap) * fXUnit);
                            fYPoint = fYEmptyGap + ((fUnitHeight + fYUnitGap) * fYUnit);

                            using (Pen pen = new Pen(Color.DimGray, 1))
                            {
                                Graphics.DrawRectangle(pen, fXPoint, fYPoint, Convert.ToSingle(fUnitWidth), Convert.ToSingle(fUnitHeight));
                            }

                            RectangleF rect = new RectangleF(Convert.ToSingle(fXPoint + 1), Convert.ToSingle(fYPoint + 1), Convert.ToSingle(fUnitWidth - 2), Convert.ToSingle(fUnitHeight - 2));

                            if (sMap.Substring(nIndex, 1) == "0")
                            {
                                using (Brush bsh = new LinearGradientBrush(rect, Color.White, Color.White, LinearGradientMode.Horizontal))
                                {
                                    Graphics.FillRectangle(bsh, rect);
                                }
                            }
                            else if (sMap.Substring(nIndex, 1) == "1")
                            {
                                using (Brush bsh = new LinearGradientBrush(rect, Color.Green, Color.Green, LinearGradientMode.Horizontal))
                                {
                                    Graphics.FillRectangle(bsh, rect);
                                }
                            }
                            else if (sMap.Substring(nIndex, 1) == "2")
                            {
                                using (Brush bsh = new LinearGradientBrush(rect, Color.Lime, Color.Lime, LinearGradientMode.Horizontal))
                                {
                                    Graphics.FillRectangle(bsh, rect);
                                }
                            }
                            else
                            {
                                using (Brush bsh = new LinearGradientBrush(rect, Color.Red, Color.Red, LinearGradientMode.Horizontal))
                                {
                                    Graphics.FillRectangle(bsh, rect);
                                }
                            }

                            int nSeqUnit = gData.DirectionPocketID(nIndex, PocketDir.RightTopYZigZag, (int)gDevice.XTray, (int)gDevice.YTray);
                            Graphics.DrawString(nSeqUnit.ToString(), font, Brushes.Blue, (fXPoint + 1), (fYPoint + 1));

                            m_UnitArea[nIndex].x1 = fXPoint;
                            m_UnitArea[nIndex].x2 = fXPoint + fUnitWidth;
                            m_UnitArea[nIndex].y1 = fYPoint;
                            m_UnitArea[nIndex].y2 = fYPoint + fUnitHeight;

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
            }
            catch
            {

            }
        }

        private void btn_AllStop_Click(object sender, EventArgs e)
        {
            gAxis.AllStop();
        }

        private void lbl_RecipeColor_Click(object sender, EventArgs e)
        {
            ColorDialog MyDialog = new ColorDialog();

            MyDialog.AllowFullOpen = false;
            MyDialog.ShowHelp = true;
            MyDialog.Color = lbl_RecipeColor.BackColor;

            if (MyDialog.ShowDialog() == DialogResult.OK)
                lbl_RecipeColor.BackColor = MyDialog.Color;
        }

        private void btn_Manu_0_Click(object sender, EventArgs e)
        {
            Button btnSender = (Button)sender;
            string sBtnName = btnSender.Name.ToString();
            int nIndex = Convert.ToInt32(sBtnName.Substring(9, sBtnName.Length - 9));

            if (nIndex > 0 && nIndex < 10)
            {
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
                if (gOP.DoorOpen() || AxisMoving()) return;
                if (gOP.HomeCompleteCheck()) return;
            }

            switch (nIndex)
            {
                case 0:
                    gOP.SetStop();

                    if (gManu.MarkingTest)
                    {
                        gSt.Shuttle = new TrayInfo();
                        m_sTrayMap = gSeq.Manual.m_sMarkingTestMap;

                        gFrm.Main.UpdateViewStrip();
                        gData.SaveDeviceInfo();

                        if(gTCPIP.LaserType == LaserType.Rayxion)
                        {
                            gMC.Laser.SendData(LaserCommand.MKSTOP);
                        }

                        gSeq.LD.SequenceReset();
                        gSeq.Shuttle.SequenceReset();
                        gSeq.ULD.SequenceReset();
                    }
                    if (gManu.LDTest)
                    {
                        gSt.Shuttle = new TrayInfo();

                        gSeq.LD.SequenceReset();
                        gSeq.Shuttle.SequenceReset();

                        gData.SaveDeviceInfo();
                    }
                    if (gManu.ULDTest)
                    {
                        gSt.Shuttle = new TrayInfo();

                        gSeq.ULD.SequenceReset();
                        gSeq.Shuttle.SequenceReset();

                        gData.SaveDeviceInfo();
                    }

                    gManu.MarkingTest = false;
                    gManu.LDTest = false;
                    gManu.ULDTest = false;

                    gSeq.Manual.m_bMarkingTest = false;
                    gSeq.Manual.m_bLDTest = false;
                    gSeq.Manual.m_bULDTest = false;
                    break;

                case 1: //MarkingTest
                    if (gOP.SemiRunCheck(1)) return;

                    if (!gManu.MarkingTest)
                    {
                        if (gSt.Shuttle.On != 0)
                        {
                            if (gMC.Language == eLanguage.Korean)
                                gUtil.MsgBox("작업 중이 트레이 가 있습니다.");
                            else
                                gUtil.MsgBox("There is a tray during operation. ");
                            return;
                        }
                        if (!gIO.I_LDTray)
                        {
                            if (gMC.Language == eLanguage.Korean)
                                gUtil.MsgBox("로더 트레이 감지 실패..");
                            else
                                gUtil.MsgBox("Loader Tray Detect fail..");
                            return;
                        }
                        if (gUse.SensorShuttleTray && gIO.I_ShuttleTray)
                        {
                            if (gMC.Language == eLanguage.Korean)
                                gUtil.MsgBox("셔틀에 트레이가 감지 되었습니다..");
                            else
                                gUtil.MsgBox("A tray has been detected in the shuttle.");
                            return;
                        }
                        if (m_sTrayMap.IndexOf("2") == -1)
                        {
                            if (gMC.Language == eLanguage.Korean)
                                gUtil.MsgBox("선택된 유닛이 없습니다..");
                            else
                                gUtil.MsgBox("Please select the unit. ");
                            return;
                        }
                        if (chk_MarkingTest_UseLotMarkingData.Checked)
                        {
                            if (gUse.MES)
                            {
                                if (gMC.Language == eLanguage.Korean)
                                    gUtil.MsgBox("무전산 모드가 아닙니다...");
                                else
                                    gUtil.MsgBox("Please no use MES");
                                return;
                            }
                            if (gMC.Lot.MarkingData == null || gMC.Lot.MarkingData.Count == 0)
                            {
                                if (gMC.Language == eLanguage.Korean)
                                    gUtil.MsgBox("LOT 수신 데이터가 없습니다..");
                                else
                                    gUtil.MsgBox("Please Receive LOT Data");
                                return;
                            }

                            MatchCollection matches = Regex.Matches(m_sTrayMap, "2");

                            if (matches.Count > gMC.Lot.QtyTotal)
                            {
                                if (gMC.Language == eLanguage.Korean)
                                    gUtil.MsgBox("LOT 마킹 데이터 수량이 부족합니다...");
                                else
                                    gUtil.MsgBox("Please check the LOT Marking Count");
                                return;
                            }
                        }
                        else
                        {
                            if (gMC.Lot.LotStarted)
                            {
                                if (gMC.Language == eLanguage.Korean)
                                    gUtil.MsgBox("작업 중이 LOT 가 있습니다.");
                                else
                                    gUtil.MsgBox("There is a LOT operation. ");
                            }
                        }
                        if (gMC.Language == eLanguage.Korean)
                            gUtil.MsgBox("마킹 테스트?", 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);
                        else
                            gUtil.MsgBox("Marking Test?", 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);

                        if (gMsg.MsgOk)
                        {
                            lbl_MarkResult_X.Text = "0";
                            lbl_MarkResult_Y.Text = "0";
                            lbl_MarkResult_T.Text = "0";

                            ListMarkResultX = new List<double>();
                            ListMarkResultY = new List<double>();
                            ListMarkResultT = new List<double>();

                            gSeq.Manual.MarkingTest(true,
                                chk_MarkingTest_UseTrayBarcode.Checked,
                                chk_MarkingTest_UseTopVision.Checked,
                                chk_MarkingTest_UseVisionAlign.Checked,
                                chk_MarkingTest_UseLaser.Checked,
                                chk_MarkingTest_UseVisionDecode.Checked,
                                chk_MarkingTest_UseLotMarkingData.Checked,
                                m_sTrayMap);

                            gOP.SetSemiStart();
                        }
                    }
                    else
                    {
                        gOP.SetSemiStart();
                    }
                    break;

                // LDTest
                case 2:
                    if (gOP.SemiRunCheck(2)) return;

                    if (!gManu.LDTest)
                    {
                        if (gSt.Shuttle.On != 0)
                        {
                            if (gMC.Language == eLanguage.Korean)
                                gUtil.MsgBox("작업 중이 트레이 가 있습니다.");
                            else
                                gUtil.MsgBox("There is a tray during operation. ");
                            return;
                        }
                        if (gUse.SensorShuttleTray && gIO.I_ShuttleTray)
                        {
                            if (gMC.Language == eLanguage.Korean)
                                gUtil.MsgBox("셔틀에 트레이가 감지 되었습니다..");
                            else
                                gUtil.MsgBox("A tray has been detected in the shuttle.");
                            return;
                        }
                        if (gMC.Language == eLanguage.Korean)
                            gUtil.MsgBox("로더 트레이 투입?", 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);
                        else
                            gUtil.MsgBox("Tray Loading Test?", 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);

                        if (gMsg.MsgOk)
                        {
                            gSeq.Manual.LDTest(true);

                            gOP.SetSemiStart();
                        }
                    }
                    else
                    {
                        gOP.SetSemiStart();
                    }
                    break;

                // ULDTest
                case 3:
                    if (gOP.SemiRunCheck(3)) return;

                    if (!gManu.ULDTest)
                    {
                        if (gSt.Shuttle.On != 0)
                        {
                            if (gMC.Language == eLanguage.Korean)
                                gUtil.MsgBox("작업 중이 트레이 가 있습니다.");
                            else
                                gUtil.MsgBox("There is a tray during operation. ");
                            return;
                        }
                        if (gUse.SensorShuttleTray && !gIO.I_ShuttleTray)
                        {
                            if (gMC.Language == eLanguage.Korean)
                                gUtil.MsgBox("셔틀 트레이 감지 실패.");
                            else
                                gUtil.MsgBox("Tray Detection fail in shuttle..");
                            return;
                        }
                        if (gMC.Language == eLanguage.Korean)
                            gUtil.MsgBox("언로더 트레이 배출?", 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);
                        else
                            gUtil.MsgBox("Tray Unloading Test?", 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);

                        if (gMsg.MsgOk)
                        {
                            gSeq.Manual.ULDTest(true);

                            gOP.SetSemiStart();
                        }
                    }
                    else
                    {
                        gOP.SetSemiStart();
                    }
                    break;

                case 10:
                    if (gMC.Language == eLanguage.Korean)
                        gUtil.MsgBox("마킹 오프셋 적용 ?", 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);
                    else
                        gUtil.MsgBox("Apply Marking Offset?", 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);

                    if (!gMsg.MsgOk) return;

                    double dX = 0;
                    double dY = 0;
                    double dT = 0;
                    double dXDir = (gVis.OriginDir == eOriginDir.LeftTop || gVis.OriginDir == eOriginDir.LeftBottom) ? 1 : -1;
                    double dYDir = (gVis.OriginDir == eOriginDir.LeftBottom || gVis.OriginDir == eOriginDir.RightBottom) ? 1 : -1;

                    dX = Convert.ToDouble(lbl_MarkResult_X.Text);
                    dY = Convert.ToDouble(lbl_MarkResult_Y.Text);
                    dT = Convert.ToDouble(lbl_MarkResult_T.Text);

                    if (dX == 0 || dY == 0) return;

                    txt_LaserOffset_X.Text = (Convert.ToDouble(txt_LaserOffset_X.Text) + (gVis.TeachInfo[(int)eCam.Marking].Dimension.X - dX) * dXDir).ToString("F3");
                    txt_LaserOffset_Y.Text = (Convert.ToDouble(txt_LaserOffset_Y.Text) + (gVis.TeachInfo[(int)eCam.Marking].Dimension.Y - dY) * dYDir).ToString("F3");
                    //txt_LaserOffset_T.Text = (Convert.ToDouble(txt_LaserOffset_T.Text) + (gVis.Dimension.T - dT)).ToString("F3");

                    SaveData();
                    break;

            }
        }

        public void SetMarkResult()
        {
            try
            {
                if (ListMarkResultX == null)
                    ListMarkResultX = new List<double>();

                if (ListMarkResultY == null)
                    ListMarkResultY = new List<double>();

                if (ListMarkResultT == null)
                    ListMarkResultT = new List<double>();

                XYT xyt = new XYT();
                XYT avg = new XYT();

                if (VisionProcessCtrl.Instance.m_DecodeResult.DecodeResult.X != 0 && VisionProcessCtrl.Instance.m_DecodeResult.DecodeResult.X < 10)
                {
                    xyt.X = VisionProcessCtrl.Instance.m_DecodeResult.DecodeResult.X;
                    xyt.Y = VisionProcessCtrl.Instance.m_DecodeResult.DecodeResult.Y;
                    xyt.T = VisionProcessCtrl.Instance.m_DecodeResult.DecodeResult.T;

                    ListMarkResultX.Add(xyt.X);
                    ListMarkResultY.Add(xyt.Y);
                    ListMarkResultT.Add(xyt.T);

                    avg.X = ListMarkResultX.Average();
                    avg.Y = ListMarkResultY.Average();
                    avg.T = ListMarkResultT.Average();

                    lbl_MarkResult_X.Text = avg.X.ToString("F3");
                    lbl_MarkResult_Y.Text = avg.Y.ToString("F3");
                    lbl_MarkResult_T.Text = avg.T.ToString("F3");
                }
            }
            catch
            {

            }
        }
        public void LoadLanguage(eLanguage nLanguage = 0)
        {
            string FilePath = gDir.Language + @"\Teach";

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
            try
            {
                for (int i = 0; i < tm.Length; i++)
                {
                    int nLen = gData.GetPrivateProfileString("Language File", tm[i].Name.ToString(), tm[i].Text, sParamsString, 80, FilePath);
                    tm[i].Text = sParamsString.ToString();
                }
            }
            catch
            {

            }
            try
            {
                for (int i = 0; i < grp.Length; i++)
                {
                    int nLen = gData.GetPrivateProfileString("Language File", grp[i].Name.ToString(), grp[i].Text, sParamsString, 80, FilePath);
                    grp[i].Text = sParamsString.ToString();
                }
            }
            catch
            {

            }
        }

        private void btn_MarkingTestOption_Click(object sender, EventArgs e)
        {
            if (groupBox2.Height < 50)
                groupBox2.Height = 241;
            else
                groupBox2.Height = 25;
        }

        public void SaveLanguage(eLanguage nLanguage = 0)
        {
            string FilePath = gDir.Language + @"\Teach";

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
            try
            {
                for (int i = 0; i < tm.Length; i++)
                {
                    gData.WritePrivateProfileString("Language File", tm[i].Name.ToString(), tm[i].Text, FilePath);
                }
            }
            catch
            {

            }
            try
            {
                for (int i = 0; i < grp.Length; i++)
                {
                    gData.WritePrivateProfileString("Language File", grp[i].Name.ToString(), grp[i].Text, FilePath);
                }
            }
            catch
            {

            }
        }

    }
}
