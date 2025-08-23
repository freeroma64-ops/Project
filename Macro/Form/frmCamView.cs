using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using DrawDisplayLib;
using Cognex.VisionPro;
using Cognex.VisionPro.Blob;

namespace Macro
{
    public partial class frmCamView : Form
    {
        public static int nCamID = 0;
        public static int nModelID = 0;

        public bool m_bLoading = true;
        public bool m_bLive = true;
        public bool m_bImageLoad = false;
        public DrawDisplay[] m_CamView = new DrawDisplay[(int)eCam.Count];
        public Panel[] pan_Cam;
        Thread m_AcquireImageThread = new Thread(new ThreadStart(AcquireImageThread));
        public stMarkResult MarkResult = new stMarkResult();
        public stMarkResult[] m_CalResult = new stMarkResult[2];
        bool[] bUseRefPos = new bool[50];
        double[] dRefPos = new double[50];
        bool m_bResolution = false;
        int m_nStep = 0;
        Stopwatch m_Time = new Stopwatch();
        double dLastResX = 0;
        double dLastResY = 0;
        bool bDataLoading = false;
        int nSelUnit;
        AreaIndex[] m_UnitArea = new AreaIndex[300];
        public string m_sTrayMap;
        VisionProcessCtrl m_VPC = VisionProcessCtrl.Instance;
        Label[] lbl;
        Button[] btn;
        RadioButton[] rdo;
        CheckBox[] chk;
        TabPage[] tp;
        public frmCamView()
        {
            InitializeComponent();

            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.DoubleBuffer, true);

            tab_Cam.DrawMode = TabDrawMode.OwnerDrawFixed;
            tab_Teach.DrawMode = TabDrawMode.OwnerDrawFixed;
            tab_MarkingInspection.DrawMode = TabDrawMode.OwnerDrawFixed;
            tab_Align.DrawMode = TabDrawMode.OwnerDrawFixed;
            tab_TopInspection.DrawMode = TabDrawMode.OwnerDrawFixed;
            tab_Jog.DrawMode = TabDrawMode.OwnerDrawFixed;
            tab_Manual.DrawMode = TabDrawMode.OwnerDrawFixed;

            lbl = new Label[] { lbl_0, lbl_1, lbl_2, lbl_3, lbl_4, lbl_5, lbl_6, lbl_7, lbl_8, lbl_9,
                                lbl_10, lbl_11, lbl_12, lbl_13, lbl_14, lbl_15, lbl_16, lbl_17, lbl_18, lbl_19,
                                lbl_20, lbl_21, lbl_22, lbl_23, lbl_24, lbl_25, lbl_26, lbl_27, lbl_28, lbl_29,
                                lbl_30, lbl_31, lbl_32, lbl_33, lbl_34, lbl_35, lbl_36, lbl_37, lbl_38, lbl_39,
                                lbl_40, lbl_41, lbl_42, lbl_43, lbl_44, lbl_45, lbl_46, lbl_47, lbl_48, lbl_49,
                                lbl_50, lbl_51, lbl_52, lbl_53, lbl_54, lbl_55, lbl_56, lbl_57, lbl_58, lbl_59 };

            btn = new Button[] {btn_Save, btn_Return,
                                btn_Mixing_0, btn_Mixing_1, btn_Mixing_2,
                                btn_Blob_0, btn_Blob_1, btn_Blob_2, btn_Blob_3, btn_Blob_4,
                                btn_Matching_0, btn_Matching_1, btn_Matching_2, btn_Matching_3, btn_Matching_4,
                                btn_LineFind_0, btn_LineFind_1, btn_LineFind_2, btn_LineFind_3, btn_LineFind_4, btn_LineFind_5, btn_LineFind_6,
                                btn_Decode_0, btn_Decode_1, btn_Decode_2, btn_Decode_3, btn_Decode_4, btn_Decode_5,
                                btn_TrayDecode_0, btn_TrayDecode_1, btn_TrayDecode_2,
                                btn_PosMove_0, btn_PosMove_1, btn_PosMove_2, btn_PosMove_3,
                                btn_PosSet_0, btn_PosSet_1, btn_PosSet_2,
                                btn_MKSELECT, btn_MKSTART, btn_MKSTOP, btn_MKOPEN,
                                btn_AllOff, btn_SetExposureTime};

            rdo = new RadioButton[] { rdo_Jog_0, rdo_Jog_4,
                                rdo_RefModel_0, rdo_RefModel_1,
                                rdo_Line_0, rdo_Line_1, rdo_Line_2, rdo_Line_3};

            chk = new CheckBox[] { chk_Use_4DirDimensionCalc, 
                                chk_Use_DisplayResult, 
                                chk_Use_MasterROI, 
                                chk_Use_ModuleExist, 
                                chk_Use_RefMatching, 
                                chk_Use_TrayBarcode,
                                chk_Use_XY2LineResult,
                                chk_Use_DataMatrixOrientation};

            tp = new TabPage[] { tabPage_Teach_0, tabPage_Teach_1,
                                tabPage_Marking_0, tabPage_Marking_1, tabPage_Marking_2,
                                tabPage1, tabPage2, tabPage3, tabPage4, tabPage5, tabPage6, tabPage7, tabPage8 };
        }
        protected override bool ProcessCmdKey(ref Message message, Keys keys)
        {
            switch (keys)
            {
                case Keys.Control | Keys.Tab:
                    {
                        return true;
                    }
                case Keys.Control | Keys.Shift | Keys.Tab:
                    {
                        return true;
                    }
            }
            return base.ProcessCmdKey(ref message, keys);
        }
        private void frmCamView_Load(object sender, EventArgs e)
        {
            pan_Cam = new Panel[] { pan_Cam_0, pan_Cam_1 };

            for (int i = 0; i < (int)eCam.Count; i++)
            {
                m_CamView[i] = new DrawDisplay(pan_Cam[i], true);
                m_CamView[i].ZoomRatioX = (float)pan_Cam[i].Width / (float)gVis.CamInfo[i].Width;
                m_CamView[i].ZoomRatioY = (float)pan_Cam[i].Height / (float)gVis.CamInfo[i].Height;
                m_CamView[i].CamResX = (float)gVis.CamInfo[i].ResolutionX;
                m_CamView[i].CamResY = (float)gVis.CamInfo[i].ResolutionY;
                m_CamView[i].LoadImage += new DrawDisplay.EventLoadImage(CamView_LoadImage);
                m_CamView[i].SaveImage += new DrawDisplay.EventSaveImage(CamView_SaveImage);
                m_CamView[i].Info = true;
                m_CamView[i].ColorInfo = Color.Lime;
            }

            tab_MarkingInspection.Top = tab_TopInspection.Top;

            LoadLanguage();
            FormInitialize();
        }

        public void FormInitialize()
        {
            this.KeyPreview = true;
            this.Size = new Size(1274, 875);

            gMC.Window = WindowID.ID_CAMERA;


            if (gMC.Language == eLanguage.English)
            {
                cob_OriginDir.Items.Clear();
                cob_OriginDir.Items.Add("Left Top");
                cob_OriginDir.Items.Add("Right Top");
                cob_OriginDir.Items.Add("Left Bottom");
                cob_OriginDir.Items.Add("Right Bottom");
                cob_OriginDir.SelectedIndex = 0;

                cob_BlobPolarity.Items.Clear();
                cob_BlobPolarity.Items.Add("Dark");
                cob_BlobPolarity.Items.Add("Light");
                cob_BlobPolarity.SelectedIndex = 0;

                cob_FindLine_Polarity.Items.Clear();
                cob_FindLine_Polarity.Items.Add("Dark > Light");
                cob_FindLine_Polarity.Items.Add("Light > Dark");
                cob_FindLine_Polarity.SelectedIndex = 0;

                cob_FindLine_Dir.Items.Clear();
                cob_FindLine_Dir.Items.Add("Left");
                cob_FindLine_Dir.Items.Add("Right");
                cob_FindLine_Dir.Items.Add("Top");
                cob_FindLine_Dir.Items.Add("Bottom");
                cob_FindLine_Dir.SelectedIndex = 0;

                cob_Use_Mixing.Items.Clear();
                cob_Use_Mixing.Items.Add("Skip");
                cob_Use_Mixing.Items.Add("1 LOT 1EA");
                cob_Use_Mixing.Items.Add("1 TRAY 1EA");
                cob_Use_Mixing.SelectedIndex = 0;

                cob_Mixing_Polarity.Items.Clear();
                cob_Mixing_Polarity.Items.Add("Dark");
                cob_Mixing_Polarity.Items.Add("Light");
                cob_Mixing_Polarity.SelectedIndex = 0;

                cob_DataMatrixOrientation.Items.Clear();
                cob_DataMatrixOrientation.Items.Add("0° (Bottom Left)");
                cob_DataMatrixOrientation.Items.Add("90° (Top Left)");
                cob_DataMatrixOrientation.Items.Add("180° (Top Right)");
                cob_DataMatrixOrientation.Items.Add("270° (Bottom Right)");
            }

            m_bImageLoad = false;
            bDataLoading = true;
            tab_Cam.SelectedIndex = 0;
            tab_Teach.SelectedIndex = 0;
            tab_MarkingInspection.SelectedIndex = 0;
            pan_Resolution.Visible = gMC.WorkLevel > 0 ? true : false;
            rdo_RefModel_0.Checked = true;
            rdo_Line_0.Checked = true;

            LoadData();

            rdo_RefModel_1.Visible = gVis.UseXY2LineResult;
            rdo_Line_2.Visible = gVis.UseXY2LineResult;
            rdo_Line_3.Visible = gVis.UseXY2LineResult;

            lbl_L.Visible = true;
            lbl_T.Visible = true;
            lbl_R.Visible = true;
            lbl_B.Visible = true;

            if (cob_OriginDir.SelectedIndex == (int)eOriginDir.LeftTop)
                lbl_R.Visible = lbl_B.Visible = gVis.UseXY2LineResult;
            else if (cob_OriginDir.SelectedIndex == (int)eOriginDir.RightTop)
                lbl_L.Visible = lbl_B.Visible = gVis.UseXY2LineResult;
            else if (cob_OriginDir.SelectedIndex == (int)eOriginDir.LeftBottom)
                lbl_R.Visible = lbl_T.Visible = gVis.UseXY2LineResult;
            else if (cob_OriginDir.SelectedIndex == (int)eOriginDir.RightBottom)
                lbl_L.Visible = lbl_T.Visible = gVis.UseXY2LineResult;

            panIntersect.Visible = gVis.UseXY2LineResult;

            if (!m_AcquireImageThread.IsAlive)
            {
                m_AcquireImageThread = new Thread(new ThreadStart(AcquireImageThread));
                m_AcquireImageThread.Start();
            }

            bDataLoading = false;

            nSelUnit = (int)gDevice.XTray - 1;

            m_sTrayMap = string.Empty;

            for (int i = 0; i < gDevice.XTray * gDevice.YTray; i++)
            {
                m_sTrayMap += "0";
                m_UnitArea[i].Index = i;
            }

            m_sTrayMap = gData.UpdateMapData(m_sTrayMap, nSelUnit, "1");
            SetMapData();

            Timer_Scan.Enabled = true;

            lbl_IntersectPointDist.Text = Math.Sqrt(Math.Pow(gDevice.XSize, 2) + Math.Pow(gDevice.YSize, 2)).ToString("F3");

            m_bLive = true;
            gData.SaveLog("[Window] Camera Window");
        }

        public void FormClose()
        {
            Timer_Scan.Enabled = false;

            try
            {
                gFrm.CamView.m_bLive = false;
                Thread.Sleep(100);

                if (m_AcquireImageThread.IsAlive)
                    m_AcquireImageThread.Abort();

                Thread.Sleep(100);
            }
            catch
            {

            }

            gMC.Window = WindowID.ID_TEACHING;
            gFrm.CamView.KeyPreview = false;
            this.SendToBack();

            gFrm.Teach.KeyPreview = true;
            gFrm.Teach.Timer_Scan.Enabled = true;
        }

        private void frmCamView_FormClosed(object sender, FormClosedEventArgs e)
        {
            try
            {
                if (m_AcquireImageThread.IsAlive)
                    m_AcquireImageThread.Abort();
            }
            catch
            {

            }
        }

        public static void AcquireImageThread()
        {
            while (true)
            {
                int camID = nCamID;

                if (gFrm.CamView.m_bLive && gVis.Cam[camID] != null && gVis.Cam[camID].m_bOpened && !gVis.Cam[camID].m_bGrabbing && !gFrm.CamView.m_bImageLoad)
                {
                    gVis.Cam[camID].Grab();

                    Stopwatch nT = new Stopwatch();
                    nT.Start();

                    while (gVis.Cam[camID].m_bGrabbing && nT.ElapsedMilliseconds < 1000)
                    { }

                    if (!gVis.Cam[camID].m_bGrabbing)
                    {
                        gFrm.CamView.GrabImage(camID);
                    }

                    gVis.Cam[camID].m_bGrabbing = false;

                    //nT = gMC.GetTickCount() + 1000 - nT;
                    //System.Diagnostics.Debug.Print("Grab Time {0}", nT);
                }

                Thread.Sleep(100);
            }
        }

        public void GrabImage(int camID)
        {
            try
            {
                var grabResult = gVis.Cam[camID].GetGrabResult();

                m_VPC.Cognex[camID].SetImage(grabResult.buffer, grabResult.Width, grabResult.Height, (RotateFlipType)gVis.CamInfo[camID].Flip);

                gFrm.CamView.m_CamView[camID].BitmapImage = (Bitmap)m_VPC.Cognex[camID].GetBitmapImage().Clone();
                gFrm.CamView.m_CamView[camID].Update();
            }
            catch
            {

            }
        }

        public void CamView_LoadImage(DrawDisplay sender, string sPath)
        {
            m_bLive = false;
            Thread.Sleep(100);
            m_VPC.Cognex[nCamID].LoadImage(sPath);
            gFrm.CamView.m_CamView[nCamID].BitmapImage = m_VPC.Cognex[nCamID].GetBitmapImage();
            m_CamView[nCamID].Update();

            m_bImageLoad = true;
            m_bLive = true;
        }

        public void CamView_SaveImage(DrawDisplay sender, string sPath)
        {
            m_VPC.Cognex[nCamID].SaveImage(sPath);
        }

        private void btn_Return_Click(object sender, EventArgs e)
        {
            FormClose();
        }
        private void btn_Save_Click(object sender, EventArgs e)
        {
            if (gMC.Language == eLanguage.Korean)
                gUtil.MsgBox("[카메라] 저장 하시겠습니까?", 0, TitleType.MsgCaution, FormType.Modal, BtnType.YesNo);
            else
                gUtil.MsgBox("[Camera] Do you want to save?", 0, TitleType.MsgCaution, FormType.Modal, BtnType.YesNo);

            if (!gMsg.MsgOk) return;

            SaveData();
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

        private void txt_Click(object sender, EventArgs e)
        {
            frmKeypad kb = new frmKeypad();

            TextBox mtxt = (TextBox)sender;
            string stxtName = mtxt.Text;

            kb.msValue = stxtName;

            if (mtxt.Name == "txt_Light")
            {
                kb.minValue = 0;
                kb.maxValue = 1023;
                kb.ShowDialog();

                mtxt.Text = kb.msValue;

                HScroll_Light_0.Value = Convert.ToInt32(kb.msValue);
            }
            else if (mtxt.Name == "txt_PosMoveSelect")
            {
                kb.minValue = 1;
                kb.maxValue = gDevice.XTray * gDevice.YTray;
                kb.ShowDialog();

                mtxt.Text = kb.msValue;
            }
            else
            {
                kb.minValue = -2000;
                kb.maxValue = 2000;
                kb.ShowDialog();

                mtxt.Text = kb.msValue;
            }
        }

        private void Timer_Scan_Tick(object sender, EventArgs e)
        {
            this.BringToFront();

            if (gVis.Cam[nCamID] != null)
            {
                lbl_CamStatus_0.Text = gVis.Cam[nCamID].m_bOpened ? "Open" : "Closed";
                lbl_CamStatus_0.BackColor = gVis.Cam[nCamID].m_bOpened ? Color.Lime : Color.Red;
            }
            lbl_APos_SHUTTLE_X.Text = (gAxis.GetCPos(AXIS.SHUTTLE_X) - dRefPos[AXIS.SHUTTLE_X]).ToString("F3");
            lbl_APos_SHUTTLE_X.ForeColor = bUseRefPos[AXIS.SHUTTLE_X] ? Color.Red : Color.Lime;

            lbl_APos_LASER_Y.Text = (gAxis.GetCPos(AXIS.LASER_Y) - dRefPos[AXIS.LASER_Y]).ToString("F3");
            lbl_APos_LASER_Y.ForeColor = bUseRefPos[AXIS.LASER_Y] ? Color.Red : Color.Lime;

            lbl_APos_TOPCAM_Y.Text = (gAxis.GetCPos(AXIS.TOPCAM_Y) - dRefPos[AXIS.TOPCAM_Y]).ToString("F3");
            lbl_APos_TOPCAM_Y.ForeColor = bUseRefPos[AXIS.TOPCAM_Y] ? Color.Red : Color.Lime;

            if (gIO.I_PushBarDown)
            {
                btn_PosMove_3.FlatAppearance.MouseOverBackColor = Color.Yellow;
                btn_PosMove_3.ForeColor = Color.Black;
            }
            else
            {
                btn_PosMove_3.FlatAppearance.MouseOverBackColor = Color.DodgerBlue;
                btn_PosMove_3.ForeColor = Color.Black;
            }

            btn_PosMove_3.BackColor = gIO.I_PushBarDown ? Color.Yellow : Color.Gray;
            btn_PosMove_3.ForeColor = gIO.I_PushBarDown ? Color.Black : Color.White;

            txt_Resolution_X.Text = gVis.CamInfo[nCamID].ResolutionX.ToString();
            txt_Resolution_Y.Text = gVis.CamInfo[nCamID].ResolutionY.ToString();

            switch (gMC.Laser.m_Status)
            {
                case LaserResponse.NOERROR:
                    lbl_LaserStatus.Text = "NOERROR";
                    lbl_LaserStatus.ForeColor = Color.White;
                    break;
                case LaserResponse.MARKINGEND:
                    lbl_LaserStatus.Text = "MARKING END";
                    lbl_LaserStatus.ForeColor = Color.White;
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

            Resolution();
        }

        private void lbl_CamStatus_DoubleClick(object sender, EventArgs e)
        {
            if (!gVis.Cam[nCamID].m_bOpened)
                gVis.Cam[nCamID].Initial();
        }


        public void LoadData()
        {
            try
            {
                bDataLoading = true;

                nCamID = tab_Cam.SelectedIndex;

                txt_ExposureTime.Text = gVis.TeachInfo[nCamID].ExposureTime.ToString();

                chk_Use_DisplayResult.Checked = gVis.UseDisplayResult;
                picStrip.Visible = nCamID == (int)eCam.Marking;
                pan_Pos_Marking.Visible = nCamID == (int)eCam.Marking;
                pan_Pos_Top.Visible = nCamID != (int)eCam.Marking;
                tab_MarkingInspection.Visible = nCamID == (int)eCam.Marking;
                tab_TopInspection.Visible = nCamID == (int)eCam.Top;

                if (nCamID == (int)eCam.Marking)
                {
                    int nLineID = 0;
                    if (rdo_Line_0.Checked) nLineID = 0;
                    if (rdo_Line_1.Checked) nLineID = 1;
                    if (rdo_Line_2.Checked) nLineID = 2;
                    if (rdo_Line_3.Checked) nLineID = 3;

                    if (rdo_RefModel_0.Checked)
                        nModelID = 0;
                    else
                        nModelID = 1;

                    pan_Light_2.Visible = true;

                    txt_Light_Ch_0.Text = gVis.Light_Ch[(int)eLight.MarkingTop].ToString();
                    txt_Light_0.Text = gVis.Light[(int)eLight.MarkingTop, tab_MarkingInspection.SelectedIndex].ToString();
                    HScroll_Light_0.Value = gVis.Light[(int)eLight.MarkingTop, tab_MarkingInspection.SelectedIndex];

                    txt_Light_Ch_1.Text = gVis.Light_Ch[(int)eLight.MarkingBottom].ToString();
                    txt_Light_1.Text = gVis.Light[(int)eLight.MarkingBottom, tab_MarkingInspection.SelectedIndex].ToString();
                    HScroll_Light_1.Value = gVis.Light[(int)eLight.MarkingBottom, tab_MarkingInspection.SelectedIndex];

                    // ******************************************************
                    //  얼라인 - 매칭
                    // ******************************************************
                    chk_Use_RefMatching.Checked = nModelID == 0 ? gVis.UseRefMatching : gVis.UseRefMatching2;

                    txt_MatchRatio.Text = gVis.TeachInfo[nCamID].Score.ToString();
                    txt_MatchSpec_X.Text = gVis.TeachInfo[nCamID].Spec.X.ToString();
                    txt_MatchSpec_Y.Text = gVis.TeachInfo[nCamID].Spec.Y.ToString();

                    txt_OriginPos_X.Text = gVis.TeachInfo[nCamID].OriginPos[nModelID].X.ToString("F3");
                    txt_OriginPos_Y.Text = gVis.TeachInfo[nCamID].OriginPos[nModelID].Y.ToString("F3");

                    // ******************************************************
                    //  얼라인 - 라인 피팅
                    // ******************************************************
                    chk_Use_XY2LineResult.Checked = gVis.UseXY2LineResult;

                    txt_FindLine_Thresh.Text = gVis.TeachInfo[nCamID].EdgeLine[nLineID].Threshold.ToString();
                    cob_FindLine_Polarity.SelectedIndex = (int)gVis.TeachInfo[nCamID].EdgeLine[nLineID].EdgePolarity;
                    cob_FindLine_Dir.SelectedIndex = (int)gVis.TeachInfo[nCamID].EdgeLine[nLineID].EdgeDir;
                    txt_FindLine_CaliperCnt.Text = gVis.TeachInfo[nCamID].EdgeLine[nLineID].CaliperCount.ToString();
                    txt_FindLine_IgnoreCnt.Text = gVis.TeachInfo[nCamID].EdgeLine[nLineID].IgnoreEdge.ToString();
                    txt_LineOriginPos_X.Text = gVis.TeachInfo[nCamID].LineOriginPos.X.ToString("F3");
                    txt_LineOriginPos_Y.Text = gVis.TeachInfo[nCamID].LineOriginPos.Y.ToString("F3");
                    txt_LineSpec_X.Text = gVis.TeachInfo[nCamID].LineSpec.X.ToString();
                    txt_LineSpec_Y.Text = gVis.TeachInfo[nCamID].LineSpec.Y.ToString();
                    txt_LineSpec_T.Text = gVis.TeachInfo[nCamID].LineSpec.T.ToString();
                    txt_LineCompareTSpec.Text = gVis.TeachInfo[nCamID].LineCompareTSpec.ToString();
                    txt_FindLine_X0Thresh.Text = gVis.TeachInfo[nCamID].EdgeLine[nLineID].X0Thresh.ToString();
                    txt_IntersectPointDistSpec.Text = gVis.TeachInfo[nCamID].IntersectPointDistSpec.ToString();
                    cob_OriginDir.SelectedIndex = (int)gVis.OriginDir;

                    // ******************************************************
                    //  유무 검사
                    // ******************************************************
                    chk_Use_ModuleExist.Checked = gVis.UseModuleExist;

                    cob_BlobPolarity.SelectedIndex = (int)gVis.TeachInfo[nCamID].Blob.Polarity;
                    txt_BlobThreshold.Text = gVis.TeachInfo[nCamID].Blob.Threshold.ToString();
                    txt_BlobAreaMin.Text = gVis.TeachInfo[nCamID].Blob.Area_Min.ToString();

                    // ******************************************************
                    //  Tray Barcode 검사
                    // ******************************************************
                    chk_Use_TrayBarcode.Checked = gVis.UseTrayBarcode;

                    // ******************************************************
                    //  디코드 & 치수 검사
                    // ******************************************************
                    chk_Use_MasterROI.Checked = gVis.UseMasterROI;
                    chk_Use_4DirDimensionCalc.Checked = gVis.Use4DirDimensionCalc;
                    chk_Use_DataMatrixOrientation.Checked = gVis.UseDataMatrixOrientation;
                    cob_DataMatrixOrientation.SelectedIndex = (int)gVis.ExpectedDataMatrixOrientation;

                    txt_Dimension_X.Text = gVis.TeachInfo[nCamID].Dimension.X.ToString();
                    txt_Dimension_Y.Text = gVis.TeachInfo[nCamID].Dimension.Y.ToString();
                    txt_Dimension_T.Text = gVis.TeachInfo[nCamID].Dimension.T.ToString();
                    txt_DimensionSpecXLMin.Text = gVis.TeachInfo[nCamID].DimensionSpecXLMin.ToString();
                    txt_DimensionSpecXLMax.Text = gVis.TeachInfo[nCamID].DimensionSpecXLMax.ToString();
                    txt_DimensionSpecYTMin.Text = gVis.TeachInfo[nCamID].DimensionSpecYTMin.ToString();
                    txt_DimensionSpecYTMax.Text = gVis.TeachInfo[nCamID].DimensionSpecYTMax.ToString();
                    txt_DimensionSpecXRMin.Text = gVis.TeachInfo[nCamID].DimensionSpecXRMin.ToString();
                    txt_DimensionSpecXRMax.Text = gVis.TeachInfo[nCamID].DimensionSpecXRMax.ToString();
                    txt_DimensionSpecYBMin.Text = gVis.TeachInfo[nCamID].DimensionSpecYBMin.ToString();
                    txt_DimensionSpecYBMax.Text = gVis.TeachInfo[nCamID].DimensionSpecYBMax.ToString();
                    txt_DimensionSpec_T.Text = gVis.TeachInfo[nCamID].DimensionSpecT.ToString();
                    txt_DimensionResultOffset_X.Text = gVis.TeachInfo[nCamID].DimensionResultOffset.X.ToString();
                    txt_DimensionResultOffset_Y.Text = gVis.TeachInfo[nCamID].DimensionResultOffset.Y.ToString();
                    txt_DimensionResultOffset_X2.Text = gVis.TeachInfo[nCamID].DimensionResultOffset2.X.ToString();
                    txt_DimensionResultOffset_Y2.Text = gVis.TeachInfo[nCamID].DimensionResultOffset2.Y.ToString();

                    txt_BarcodeSize_X.Text = gVis.TeachInfo[nCamID].BarcodeSize.X.ToString();
                    txt_BarcodeSize_Y.Text = gVis.TeachInfo[nCamID].BarcodeSize.Y.ToString();
                    txt_BarcodeSizeSpec.Text = gVis.TeachInfo[nCamID].BarcodeSizeSpec.ToString();
                    txt_BarcodeSizeOffset_X.Text = gVis.TeachInfo[nCamID].BarcodeSizeOffset.X.ToString();
                    txt_BarcodeSizeOffset_Y.Text = gVis.TeachInfo[nCamID].BarcodeSizeOffset.Y.ToString();
                    txt_DimensionLineLength_X.Text = gVis.TeachInfo[nCamID].DimensionLineLength.X.ToString();
                    txt_DimensionLineLength_Y.Text = gVis.TeachInfo[nCamID].DimensionLineLength.Y.ToString();

                    txt_MasterROISpec_X.Text = gVis.TeachInfo[nCamID].MasterROISpec.X.ToString();
                    txt_MasterROISpec_Y.Text = gVis.TeachInfo[nCamID].MasterROISpec.Y.ToString();

                    pic_Model.Image = null;

                    if (m_VPC.Cognex[nCamID].GetMatchingModel((eModelID)nModelID) != null)
                    {
                        Bitmap t = m_VPC.Cognex[nCamID].GetMatchingModel((eModelID)nModelID);
                        Bitmap zoom = new Bitmap(t, pic_Model.Width, pic_Model.Height);

                        pic_Model.Image = zoom;
                    }
                }
                else
                {
                    // ******************************************************
                    //  혼입 검사
                    // ******************************************************
                    cob_Use_Mixing.SelectedIndex = gVis.UseMixing;

                    cob_Mixing_Polarity.SelectedIndex = (int)gVis.TeachInfo[nCamID].Blob.Polarity;
                    txt_Mixing_Threshold.Text = gVis.TeachInfo[nCamID].Blob.Threshold.ToString();
                    txt_Mixing_AreaMin.Text = gVis.TeachInfo[nCamID].Blob.Area_Min.ToString();
                    txt_Mixing_OKAreaMin.Text = gVis.TeachInfo[nCamID].Blob.OKArea_Min.ToString();
                    txt_Mixing_OKAreaMax.Text = gVis.TeachInfo[nCamID].Blob.OKArea_Max.ToString();

                    pan_Light_2.Visible = false;

                    txt_Light_Ch_0.Text = gVis.Light_Ch[(int)eLight.Top].ToString();
                    txt_Light_0.Text = gVis.Light[(int)eLight.Top, tab_TopInspection.SelectedIndex].ToString();
                    HScroll_Light_0.Value = gVis.Light[(int)eLight.Top, tab_TopInspection.SelectedIndex];
                }

                gVis.Cam[nCamID].SetExposureTime(gVis.TeachInfo[nCamID].ExposureTime);
                bDataLoading = false;
            }
            catch
            {
                bDataLoading = false;
            }
        }

        public void SaveData()
        {
            try
            {
                nCamID = tab_Cam.SelectedIndex;
                PameterChangeLog();

                gVis.UseDisplayResult = chk_Use_DisplayResult.Checked;
                gVis.TeachInfo[nCamID].ExposureTime = Convert.ToDouble(txt_ExposureTime.Text);

                if (nCamID == (int)eCam.Marking)
                {
                    int nLineID = 0;

                    if (rdo_Line_0.Checked) nLineID = 0;
                    if (rdo_Line_1.Checked) nLineID = 1;
                    if (rdo_Line_2.Checked) nLineID = 2;
                    if (rdo_Line_3.Checked) nLineID = 3;

                    gVis.Light_Ch[(int)eLight.MarkingTop] = Convert.ToInt32(txt_Light_Ch_0.Text);
                    gVis.Light[(int)eLight.MarkingTop, tab_MarkingInspection.SelectedIndex] = Convert.ToInt32(txt_Light_0.Text);

                    gVis.Light_Ch[(int)eLight.MarkingBottom] = Convert.ToInt32(txt_Light_Ch_1.Text);
                    gVis.Light[(int)eLight.MarkingBottom, tab_MarkingInspection.SelectedIndex] = Convert.ToInt32(txt_Light_1.Text);

                    // ******************************************************
                    //  얼라인 - 매칭
                    // ******************************************************
                    if (nModelID == 0)
                        gVis.UseRefMatching = chk_Use_RefMatching.Checked;
                    else
                        gVis.UseRefMatching2 = chk_Use_RefMatching.Checked;

                    gVis.TeachInfo[nCamID].Score = Convert.ToDouble(txt_MatchRatio.Text);
                    gVis.TeachInfo[nCamID].Spec.X = Convert.ToDouble(txt_MatchSpec_X.Text);
                    gVis.TeachInfo[nCamID].Spec.Y = Convert.ToDouble(txt_MatchSpec_Y.Text);
                    gVis.TeachInfo[nCamID].OriginPos[nModelID].X = Convert.ToDouble(txt_OriginPos_X.Text);
                    gVis.TeachInfo[nCamID].OriginPos[nModelID].Y = Convert.ToDouble(txt_OriginPos_Y.Text);

                    // ******************************************************
                    //  얼라인 - 라인피팅
                    // ******************************************************
                    gVis.UseXY2LineResult = chk_Use_XY2LineResult.Checked;

                    gVis.TeachInfo[nCamID].EdgeLine[nLineID].Threshold = Convert.ToInt32(txt_FindLine_Thresh.Text);
                    gVis.TeachInfo[nCamID].EdgeLine[nLineID].EdgePolarity = (eEdgePolarity)cob_FindLine_Polarity.SelectedIndex;
                    gVis.TeachInfo[nCamID].EdgeLine[nLineID].EdgeDir = (eEdgeLineDir)cob_FindLine_Dir.SelectedIndex;
                    gVis.TeachInfo[nCamID].EdgeLine[nLineID].CaliperCount = Convert.ToInt32(txt_FindLine_CaliperCnt.Text);
                    gVis.TeachInfo[nCamID].EdgeLine[nLineID].IgnoreEdge = Convert.ToInt32(txt_FindLine_IgnoreCnt.Text);
                    gVis.TeachInfo[nCamID].LineOriginPos.X = Convert.ToDouble(txt_LineOriginPos_X.Text);
                    gVis.TeachInfo[nCamID].LineOriginPos.Y = Convert.ToDouble(txt_LineOriginPos_Y.Text);
                    gVis.TeachInfo[nCamID].LineSpec.X = Convert.ToDouble(txt_LineSpec_X.Text);
                    gVis.TeachInfo[nCamID].LineSpec.Y = Convert.ToDouble(txt_LineSpec_Y.Text);
                    gVis.TeachInfo[nCamID].LineSpec.T = Convert.ToDouble(txt_LineSpec_T.Text);
                    gVis.TeachInfo[nCamID].LineCompareTSpec = Convert.ToDouble(txt_LineCompareTSpec.Text);
                    gVis.TeachInfo[nCamID].EdgeLine[nLineID].X0Thresh = Convert.ToDouble(txt_FindLine_X0Thresh.Text);
                    gVis.TeachInfo[nCamID].IntersectPointDistSpec = Convert.ToDouble(txt_IntersectPointDistSpec.Text);

                    gVis.OriginDir = (eOriginDir)cob_OriginDir.SelectedIndex;

                    // ******************************************************
                    //  유무 검사
                    // ******************************************************
                    gVis.UseModuleExist = chk_Use_ModuleExist.Checked;

                    gVis.TeachInfo[nCamID].Blob.Polarity = (eBlobPolarity)cob_BlobPolarity.SelectedIndex;
                    gVis.TeachInfo[nCamID].Blob.Threshold = Convert.ToInt32(txt_BlobThreshold.Text);
                    gVis.TeachInfo[nCamID].Blob.Area_Min = Convert.ToDouble(txt_BlobAreaMin.Text);

                    // ******************************************************
                    //  Tray Barcode 검사
                    // ******************************************************
                    gVis.UseTrayBarcode = chk_Use_TrayBarcode.Checked;

                    // ******************************************************
                    //  디코드 & 치수 검사
                    // ******************************************************
                    gVis.Use4DirDimensionCalc = chk_Use_4DirDimensionCalc.Checked;
                    gVis.UseMasterROI = chk_Use_MasterROI.Checked;
                    gVis.UseDataMatrixOrientation = chk_Use_DataMatrixOrientation.Checked;
                    gVis.ExpectedDataMatrixOrientation = (eDataMatrixOrientation)cob_DataMatrixOrientation.SelectedIndex;

                    gVis.TeachInfo[nCamID].Dimension.X = Convert.ToDouble(txt_Dimension_X.Text);
                    gVis.TeachInfo[nCamID].Dimension.Y = Convert.ToDouble(txt_Dimension_Y.Text);
                    gVis.TeachInfo[nCamID].Dimension.T = Convert.ToDouble(txt_Dimension_T.Text);
                    gVis.TeachInfo[nCamID].DimensionSpecXLMin = Convert.ToDouble(txt_DimensionSpecXLMin.Text);
                    gVis.TeachInfo[nCamID].DimensionSpecXLMax = Convert.ToDouble(txt_DimensionSpecXLMax.Text);
                    gVis.TeachInfo[nCamID].DimensionSpecYTMin = Convert.ToDouble(txt_DimensionSpecYTMin.Text);
                    gVis.TeachInfo[nCamID].DimensionSpecYTMax = Convert.ToDouble(txt_DimensionSpecYTMax.Text);
                    gVis.TeachInfo[nCamID].DimensionSpecXRMin = Convert.ToDouble(txt_DimensionSpecXRMin.Text);
                    gVis.TeachInfo[nCamID].DimensionSpecXRMax = Convert.ToDouble(txt_DimensionSpecXRMax.Text);
                    gVis.TeachInfo[nCamID].DimensionSpecYBMin = Convert.ToDouble(txt_DimensionSpecYBMin.Text);
                    gVis.TeachInfo[nCamID].DimensionSpecYBMax = Convert.ToDouble(txt_DimensionSpecYBMax.Text);
                    gVis.TeachInfo[nCamID].DimensionSpecT = Convert.ToDouble(txt_DimensionSpec_T.Text);
                    gVis.TeachInfo[nCamID].DimensionResultOffset.X = Convert.ToDouble(txt_DimensionResultOffset_X.Text);
                    gVis.TeachInfo[nCamID].DimensionResultOffset.Y = Convert.ToDouble(txt_DimensionResultOffset_Y.Text);
                    gVis.TeachInfo[nCamID].DimensionResultOffset2.X = Convert.ToDouble(txt_DimensionResultOffset_X2.Text);
                    gVis.TeachInfo[nCamID].DimensionResultOffset2.Y = Convert.ToDouble(txt_DimensionResultOffset_Y2.Text);
                    gVis.TeachInfo[nCamID].BarcodeSize.X = Convert.ToDouble(txt_BarcodeSize_X.Text);
                    gVis.TeachInfo[nCamID].BarcodeSize.Y = Convert.ToDouble(txt_BarcodeSize_Y.Text);
                    gVis.TeachInfo[nCamID].BarcodeSizeSpec = Convert.ToDouble(txt_BarcodeSizeSpec.Text);
                    gVis.TeachInfo[nCamID].BarcodeSizeOffset.X = Convert.ToDouble(txt_BarcodeSizeOffset_X.Text);
                    gVis.TeachInfo[nCamID].BarcodeSizeOffset.Y = Convert.ToDouble(txt_BarcodeSizeOffset_Y.Text);
                    gVis.TeachInfo[nCamID].DimensionLineLength.X = Convert.ToDouble(txt_DimensionLineLength_X.Text);
                    gVis.TeachInfo[nCamID].DimensionLineLength.Y = Convert.ToDouble(txt_DimensionLineLength_Y.Text);

                    gVis.TeachInfo[nCamID].MasterROISpec.X = Convert.ToDouble(txt_MasterROISpec_X.Text);
                    gVis.TeachInfo[nCamID].MasterROISpec.Y = Convert.ToDouble(txt_MasterROISpec_Y.Text);
                }
                else
                {
                    // ******************************************************
                    //  혼입 검사
                    // ******************************************************
                    gVis.UseMixing = cob_Use_Mixing.SelectedIndex;

                    gVis.TeachInfo[nCamID].Blob.Polarity = (eBlobPolarity)cob_Mixing_Polarity.SelectedIndex;
                    gVis.TeachInfo[nCamID].Blob.Threshold = Convert.ToInt32(txt_Mixing_Threshold.Text);
                    gVis.TeachInfo[nCamID].Blob.Area_Min = Convert.ToDouble(txt_Mixing_AreaMin.Text);
                    gVis.TeachInfo[nCamID].Blob.OKArea_Min = Convert.ToDouble(txt_Mixing_OKAreaMin.Text);
                    gVis.TeachInfo[nCamID].Blob.OKArea_Max = Convert.ToDouble(txt_Mixing_OKAreaMax.Text);

                    gVis.Light_Ch[(int)eLight.Top] = Convert.ToInt32(txt_Light_Ch_0.Text);
                    gVis.Light[(int)eLight.Top, tab_TopInspection.SelectedIndex] = Convert.ToInt32(txt_Light_0.Text);
                }

                gData.SaveVisionData(gMC.LastDevice);
            }
            catch
            {

            }
        }

        public void PameterChangeLog()
        {
            try
            {
                int nLineID = 0;
                string sCamInfo = $"Cam {nCamID}";
                if (gVis.TeachInfo[nCamID].ExposureTime != Convert.ToDouble(txt_ExposureTime.Text)) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} ExposureTime  : {gVis.Light_Ch[(int)eLight.MarkingTop]} -> {txt_ExposureTime.Text}");
                if (gVis.UseDisplayResult != chk_Use_DisplayResult.Checked) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} UseDisplayResult  : {gVis.UseDisplayResult} -> {chk_Use_DisplayResult.Checked}");

                if (nCamID == (int)eCam.Marking)
                {
                    if (rdo_Line_0.Checked) nLineID = 0;
                    if (rdo_Line_1.Checked) nLineID = 1;
                    if (rdo_Line_2.Checked) nLineID = 2;
                    if (rdo_Line_3.Checked) nLineID = 3;

                    sCamInfo += $"  Model {nModelID} Line {nLineID}";

                    if (gVis.Light_Ch[(int)eLight.MarkingTop] != Convert.ToInt32(txt_Light_Ch_0.Text)) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} Light_Ch MarkingTop  : {gVis.Light_Ch[(int)eLight.MarkingTop]} -> {txt_Light_Ch_0.Text}");
                    if (gVis.Light[(int)eLight.MarkingTop, tab_MarkingInspection.SelectedIndex] != Convert.ToInt32(txt_Light_0.Text)) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} Light MarkingTop  : {gVis.Light[(int)eLight.MarkingTop, tab_MarkingInspection.SelectedIndex]} -> {txt_Light_0.Text}");

                    if (gVis.Light_Ch[(int)eLight.MarkingBottom] != Convert.ToInt32(txt_Light_Ch_1.Text)) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} Light_Ch MarkingBottom : {gVis.Light_Ch[(int)eLight.MarkingBottom]} -> {txt_Light_Ch_1.Text}");
                    if (gVis.Light[(int)eLight.MarkingBottom, tab_MarkingInspection.SelectedIndex] != Convert.ToInt32(txt_Light_1.Text)) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} Light MarkingBottom : {gVis.Light[(int)eLight.MarkingBottom, tab_MarkingInspection.SelectedIndex]} -> {txt_Light_1.Text}");

                    // ******************************************************
                    //  얼라인 - 매칭
                    // ******************************************************
                    if (nModelID == 0)
                        if (gVis.UseRefMatching != chk_Use_RefMatching.Checked) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} UseRefMatching  : {gVis.UseRefMatching} -> {chk_Use_RefMatching.Checked}");
                        else
                         if (gVis.UseRefMatching2 != chk_Use_RefMatching.Checked) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} UseRefMatching2  : {gVis.UseRefMatching2} -> {chk_Use_RefMatching.Checked}");

                    if (gVis.TeachInfo[nCamID].Score != Convert.ToDouble(txt_MatchRatio.Text)) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} Score  : {gVis.TeachInfo[nCamID].Score} -> {txt_MatchRatio.Text}");
                    if (gVis.TeachInfo[nCamID].Spec.X != Convert.ToDouble(txt_MatchSpec_X.Text)) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} Spec.X  : {gVis.TeachInfo[nCamID].Spec.X} -> {txt_MatchSpec_X.Text}");
                    if (gVis.TeachInfo[nCamID].Spec.Y != Convert.ToDouble(txt_MatchSpec_Y.Text)) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} Spec.Y  : {gVis.TeachInfo[nCamID].Spec.Y} -> {txt_MatchSpec_Y.Text}");
                    if (gVis.TeachInfo[nCamID].OriginPos[nModelID].X != Convert.ToDouble(txt_OriginPos_X.Text)) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} OriginPos[nModelID].X  : {gVis.TeachInfo[nCamID].OriginPos[nModelID].X} -> {txt_OriginPos_X.Text}");
                    if (gVis.TeachInfo[nCamID].OriginPos[nModelID].Y != Convert.ToDouble(txt_OriginPos_Y.Text)) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} OriginPos[nModelID].Y  : {gVis.TeachInfo[nCamID].OriginPos[nModelID].Y} -> {txt_OriginPos_Y.Text}");

                    // ******************************************************
                    //  얼라인 - 라인피팅
                    // ******************************************************
                    if (gVis.UseXY2LineResult != chk_Use_XY2LineResult.Checked) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} UseXY2LineResult  : {gVis.UseXY2LineResult} -> {chk_Use_XY2LineResult.Checked}");

                    if (gVis.TeachInfo[nCamID].EdgeLine[nLineID].Threshold != Convert.ToInt32(txt_FindLine_Thresh.Text)) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} EdgeLine.Threshold  : {gVis.TeachInfo[nCamID].EdgeLine[nLineID].Threshold} -> {txt_FindLine_Thresh.Text}");
                    if (gVis.TeachInfo[nCamID].EdgeLine[nLineID].EdgePolarity != (eEdgePolarity)cob_FindLine_Polarity.SelectedIndex) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} EdgeLine.EdgePolarity  : {gVis.TeachInfo[nCamID].EdgeLine[nLineID].EdgePolarity} -> {cob_FindLine_Polarity.SelectedIndex}");
                    if (gVis.TeachInfo[nCamID].EdgeLine[nLineID].EdgeDir != (eEdgeLineDir)cob_FindLine_Dir.SelectedIndex) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} EdgeLine.EdgeDir  : {gVis.TeachInfo[nCamID].EdgeLine[nLineID].EdgeDir} -> {txt_FindLine_CaliperCnt.Text}");
                    if (gVis.TeachInfo[nCamID].EdgeLine[nLineID].CaliperCount != Convert.ToInt32(txt_FindLine_CaliperCnt.Text)) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} EdgeLine.CaliperCount  : {gVis.TeachInfo[nCamID].EdgeLine[nLineID].CaliperCount} -> {txt_FindLine_CaliperCnt.Text}");
                    if (gVis.TeachInfo[nCamID].EdgeLine[nLineID].IgnoreEdge != Convert.ToInt32(txt_FindLine_IgnoreCnt.Text)) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} EdgeLine.IgnoreEdge  : {gVis.TeachInfo[nCamID].EdgeLine[nLineID].IgnoreEdge} -> {txt_FindLine_IgnoreCnt.Text}");
                    if (gVis.TeachInfo[nCamID].LineOriginPos.X != Convert.ToDouble(txt_LineOriginPos_X.Text)) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} LineOriginPos.X  : {gVis.TeachInfo[nCamID].LineOriginPos.X} -> {txt_LineOriginPos_X.Text}");
                    if (gVis.TeachInfo[nCamID].LineOriginPos.Y != Convert.ToDouble(txt_LineOriginPos_Y.Text)) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} LineOriginPos.Y  : {gVis.TeachInfo[nCamID].LineOriginPos.Y} -> {txt_LineOriginPos_Y.Text}");
                    if (gVis.TeachInfo[nCamID].LineSpec.X != Convert.ToDouble(txt_LineSpec_X.Text)) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} LineSpec.X  : {gVis.TeachInfo[nCamID].LineSpec.X} -> {txt_LineSpec_X.Text}");
                    if (gVis.TeachInfo[nCamID].LineSpec.Y != Convert.ToDouble(txt_LineSpec_Y.Text)) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} LineSpec.Y  : {gVis.TeachInfo[nCamID].LineSpec.Y} -> {txt_LineSpec_Y.Text}");
                    if (gVis.TeachInfo[nCamID].LineSpec.T != Convert.ToDouble(txt_LineSpec_T.Text)) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} LineSpec.T  : {gVis.TeachInfo[nCamID].LineSpec.T} -> {txt_LineSpec_T.Text}");
                    if (gVis.TeachInfo[nCamID].LineCompareTSpec != Convert.ToDouble(txt_LineCompareTSpec.Text)) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} LineCompareTSpec  : {gVis.TeachInfo[nCamID].LineCompareTSpec} -> {txt_LineCompareTSpec.Text}");
                    if (gVis.TeachInfo[nCamID].EdgeLine[nLineID].X0Thresh != Convert.ToDouble(txt_FindLine_X0Thresh.Text)) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} EdgeLine.X0Thresh  : {gVis.TeachInfo[nCamID].EdgeLine[nLineID].X0Thresh} -> {txt_FindLine_X0Thresh.Text}");
                    if (gVis.TeachInfo[nCamID].IntersectPointDistSpec != Convert.ToDouble(txt_IntersectPointDistSpec.Text)) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} IntersectPointDistSpec  : {gVis.TeachInfo[nCamID].IntersectPointDistSpec} -> {txt_IntersectPointDistSpec.Text}");

                    if (gVis.OriginDir != (eOriginDir)cob_OriginDir.SelectedIndex) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} OriginDir  : {gVis.OriginDir} -> {cob_OriginDir.SelectedIndex}");

                    // ******************************************************
                    //  유무 검사
                    // ******************************************************
                    if (gVis.UseModuleExist != chk_Use_ModuleExist.Checked) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} UseModuleExist  : {gVis.UseModuleExist} -> {chk_Use_ModuleExist.Checked}");

                    if (gVis.TeachInfo[nCamID].Blob.Polarity != (eBlobPolarity)cob_BlobPolarity.SelectedIndex) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} Blob.Polarity  : {gVis.TeachInfo[nCamID].Blob.Polarity} -> {cob_BlobPolarity.SelectedIndex}");
                    if (gVis.TeachInfo[nCamID].Blob.Threshold != Convert.ToInt32(txt_BlobThreshold.Text)) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} Blob.Threshold  : {gVis.TeachInfo[nCamID].Blob.Threshold} -> {txt_BlobThreshold.Text}");
                    if (gVis.TeachInfo[nCamID].Blob.Area_Min != Convert.ToDouble(txt_BlobAreaMin.Text)) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} Blob.Area_Min  : {gVis.TeachInfo[nCamID].Blob.Area_Min} -> {txt_BlobAreaMin.Text}");

                    // ******************************************************
                    //  디코드 & 치수 검사
                    // ******************************************************
                    if (gVis.Use4DirDimensionCalc != chk_Use_4DirDimensionCalc.Checked) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} Use4DirDimensionCalc  : {gVis.Use4DirDimensionCalc} -> {chk_Use_4DirDimensionCalc.Checked}");
                    if (gVis.UseMasterROI != chk_Use_MasterROI.Checked) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} UseMasterROI  : {gVis.UseMasterROI} -> {chk_Use_MasterROI.Checked}");
                    if (gVis.UseDataMatrixOrientation != chk_Use_DataMatrixOrientation.Checked) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} UseDataMatrixOrientation  : {gVis.UseDataMatrixOrientation} -> {chk_Use_DataMatrixOrientation.Checked}");
                    if (gVis.ExpectedDataMatrixOrientation != (eDataMatrixOrientation)cob_DataMatrixOrientation.SelectedIndex) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} ExpectedDataMatrixOrientation  : {gVis.ExpectedDataMatrixOrientation} -> {cob_DataMatrixOrientation.SelectedIndex}");

                    if (gVis.TeachInfo[nCamID].Dimension.X != Convert.ToDouble(txt_Dimension_X.Text)) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} Dimension.X  : {gVis.TeachInfo[nCamID].Dimension.X} -> {txt_Dimension_X.Text}");
                    if (gVis.TeachInfo[nCamID].Dimension.Y != Convert.ToDouble(txt_Dimension_Y.Text)) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} Dimension.Y  : {gVis.TeachInfo[nCamID].Dimension.Y} -> {txt_Dimension_Y.Text}");
                    if (gVis.TeachInfo[nCamID].Dimension.T != Convert.ToDouble(txt_Dimension_T.Text)) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} Dimension.T  : {gVis.TeachInfo[nCamID].Dimension.T} -> {txt_Dimension_T.Text}");
                    if (gVis.TeachInfo[nCamID].DimensionSpecXLMin != Convert.ToDouble(txt_DimensionSpecXLMin.Text)) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} DimensionSpecXLMin  : {gVis.TeachInfo[nCamID].DimensionSpecXLMin} -> {txt_DimensionSpecXLMin.Text}");
                    if (gVis.TeachInfo[nCamID].DimensionSpecXLMax != Convert.ToDouble(txt_DimensionSpecXLMax.Text)) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} DimensionSpecXLMax  : {gVis.TeachInfo[nCamID].DimensionSpecXLMax} -> {txt_DimensionSpecXLMax.Text}");
                    if (gVis.TeachInfo[nCamID].DimensionSpecYTMin != Convert.ToDouble(txt_DimensionSpecYTMin.Text)) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} DimensionSpecYTMin  : {gVis.TeachInfo[nCamID].DimensionSpecYTMin} -> {txt_DimensionSpecYTMin.Text}");
                    if (gVis.TeachInfo[nCamID].DimensionSpecYTMax != Convert.ToDouble(txt_DimensionSpecYTMax.Text)) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} DimensionSpecYTMax  : {gVis.TeachInfo[nCamID].DimensionSpecYTMax} -> {txt_DimensionSpecYTMax.Text}");
                    if (gVis.TeachInfo[nCamID].DimensionSpecXRMin != Convert.ToDouble(txt_DimensionSpecXRMin.Text)) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} DimensionSpecXRMin  : {gVis.TeachInfo[nCamID].DimensionSpecXRMin} -> {txt_DimensionSpecXRMin.Text}");
                    if (gVis.TeachInfo[nCamID].DimensionSpecXRMax != Convert.ToDouble(txt_DimensionSpecXRMax.Text)) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} DimensionSpecXRMax  : {gVis.TeachInfo[nCamID].DimensionSpecXRMax} -> {txt_DimensionSpecXRMax.Text}");
                    if (gVis.TeachInfo[nCamID].DimensionSpecYBMin != Convert.ToDouble(txt_DimensionSpecYBMin.Text)) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} DimensionSpecYBMin  : {gVis.TeachInfo[nCamID].DimensionSpecYBMin} -> {txt_DimensionSpecYBMin.Text}");
                    if (gVis.TeachInfo[nCamID].DimensionSpecYBMax != Convert.ToDouble(txt_DimensionSpecYBMax.Text)) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} DimensionSpecYBMax  : {gVis.TeachInfo[nCamID].DimensionSpecYBMax} -> {txt_DimensionSpecYBMax.Text}");
                    if (gVis.TeachInfo[nCamID].DimensionSpecT != Convert.ToDouble(txt_DimensionSpec_T.Text)) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} DimensionSpecT  : {gVis.TeachInfo[nCamID].DimensionSpecT} -> {txt_DimensionSpec_T.Text}");
                    if (gVis.TeachInfo[nCamID].DimensionResultOffset.X != Convert.ToDouble(txt_DimensionResultOffset_X.Text)) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} DimensionResultOffset.X  : {gVis.TeachInfo[nCamID].DimensionResultOffset.X} -> {txt_DimensionResultOffset_X.Text}");
                    if (gVis.TeachInfo[nCamID].DimensionResultOffset.Y != Convert.ToDouble(txt_DimensionResultOffset_Y.Text)) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} DimensionResultOffset.Y  : {gVis.TeachInfo[nCamID].DimensionResultOffset.Y} -> {txt_DimensionResultOffset_Y.Text}");
                    if (gVis.TeachInfo[nCamID].DimensionResultOffset2.X != Convert.ToDouble(txt_DimensionResultOffset_X2.Text)) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} DimensionResultOffset.X2  : {gVis.TeachInfo[nCamID].DimensionResultOffset2.X} -> {txt_DimensionResultOffset_X2.Text}");
                    if (gVis.TeachInfo[nCamID].DimensionResultOffset2.Y != Convert.ToDouble(txt_DimensionResultOffset_Y2.Text)) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} DimensionResultOffset.Y2  : {gVis.TeachInfo[nCamID].DimensionResultOffset2.Y} -> {txt_DimensionResultOffset_Y2.Text}");

                    if (gVis.TeachInfo[nCamID].BarcodeSize.X != Convert.ToDouble(txt_BarcodeSize_X.Text)) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} BarcodeSize.X  : {gVis.TeachInfo[nCamID].BarcodeSize.X} -> {txt_BarcodeSize_X.Text}");
                    if (gVis.TeachInfo[nCamID].BarcodeSize.Y != Convert.ToDouble(txt_BarcodeSize_Y.Text)) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} BarcodeSize.Y  : {gVis.TeachInfo[nCamID].BarcodeSize.Y} -> {txt_BarcodeSize_Y.Text}");
                    if (gVis.TeachInfo[nCamID].BarcodeSizeSpec != Convert.ToDouble(txt_BarcodeSizeSpec.Text)) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} BarcodeSizeSpec  : {gVis.TeachInfo[nCamID].BarcodeSizeSpec} -> {txt_BarcodeSizeSpec.Text}");
                    if (gVis.TeachInfo[nCamID].BarcodeSizeOffset.X != Convert.ToDouble(txt_BarcodeSizeOffset_X.Text)) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} BarcodeSizeOffset.X  : {gVis.TeachInfo[nCamID].BarcodeSizeOffset.X} -> {txt_BarcodeSizeOffset_X.Text}");
                    if (gVis.TeachInfo[nCamID].BarcodeSizeOffset.Y != Convert.ToDouble(txt_BarcodeSizeOffset_Y.Text)) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} BarcodeSizeOffset.Y  : {gVis.TeachInfo[nCamID].BarcodeSizeOffset.Y} -> {txt_BarcodeSizeOffset_Y.Text}");

                    if (gVis.TeachInfo[nCamID].MasterROISpec.X != Convert.ToDouble(txt_MasterROISpec_X.Text)) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} MasterROISpec.X  : {gVis.TeachInfo[nCamID].MasterROISpec.X} -> {txt_MasterROISpec_X.Text}");
                    if (gVis.TeachInfo[nCamID].MasterROISpec.Y != Convert.ToDouble(txt_MasterROISpec_Y.Text)) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} MasterROISpec.Y  : {gVis.TeachInfo[nCamID].MasterROISpec.Y} -> {txt_MasterROISpec_Y.Text}");
                }
                else
                {
                    if (gVis.UseTrayBarcode != chk_Use_TrayBarcode.Checked) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} UseTrayBarcode  : {gVis.UseTrayBarcode} -> {chk_Use_TrayBarcode.Checked}");

                    // ******************************************************
                    //  혼입 검사
                    // ******************************************************
                    if (gVis.UseMixing != cob_Use_Mixing.SelectedIndex) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} UseMixing  : {gVis.UseMixing} -> {cob_Use_Mixing.SelectedIndex}");

                    if (gVis.TeachInfo[nCamID].Blob.Polarity != (eBlobPolarity)cob_Mixing_Polarity.SelectedIndex) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} Blob.Polarity  : {gVis.TeachInfo[nCamID].Blob.Polarity} -> {cob_Mixing_Polarity.SelectedIndex}");
                    if (gVis.TeachInfo[nCamID].Blob.Threshold != Convert.ToInt32(txt_Mixing_Threshold.Text)) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} Blob.Threshold  : {gVis.TeachInfo[nCamID].Blob.Threshold} -> {txt_Mixing_Threshold.Text}");
                    if (gVis.TeachInfo[nCamID].Blob.Area_Min != Convert.ToDouble(txt_Mixing_AreaMin.Text)) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} Blob.Area_Min  : {gVis.TeachInfo[nCamID].Blob.Area_Min} -> {txt_Mixing_AreaMin.Text}");
                    if (gVis.TeachInfo[nCamID].Blob.OKArea_Min != Convert.ToDouble(txt_Mixing_OKAreaMin.Text)) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} Blob.OKArea_Min  : {gVis.TeachInfo[nCamID].Blob.OKArea_Min} -> {txt_Mixing_OKAreaMin.Text}");
                    if (gVis.TeachInfo[nCamID].Blob.OKArea_Max != Convert.ToDouble(txt_Mixing_OKAreaMax.Text)) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} Blob.OKArea_Max  : {gVis.TeachInfo[nCamID].Blob.OKArea_Max} -> {txt_Mixing_OKAreaMax.Text}");

                    if (gVis.Light_Ch[(int)eLight.Top] != Convert.ToInt32(txt_Light_Ch_0.Text)) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} Light_Ch  : {gVis.Light_Ch[(int)eLight.Top]} -> {txt_Light_Ch_0.Text}");
                    if (gVis.Light[(int)eLight.Top, tab_TopInspection.SelectedIndex] != Convert.ToInt32(txt_Light_0.Text)) gData.SaveParameterChangeLog($"[Vision] {sCamInfo} Light  : {gVis.Light[(int)eLight.Top, tab_TopInspection.SelectedIndex]} -> {txt_Light_0.Text}");
                }
            }
            catch
            {
            }
        }
        private void pan_Cam_Scroll(object sender, ScrollEventArgs e)
        {
            m_CamView[nCamID].Update();
        }

        private void tab_Cam_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (bDataLoading) return;
            LoadData();
        }

        private void frmCamView_KeyDown(object sender, KeyEventArgs e)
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

        private void btn_Calibration_Click(object sender, EventArgs e)
        {
            if (m_bResolution) return;

            gUtil.MsgBox("Resolution?", 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);
            if (!gMsg.MsgOk) return;

            m_nStep = 0;
            m_bResolution = true;
        }

        public void Resolution()
        {
            if (!m_bResolution) return;

            switch (m_nStep)
            {
                case 0:
                    m_bLive = false;
                    m_Time.Restart();
                    break;

                case 1:
                    if (m_Time.ElapsedMilliseconds < 1000) return;

                    if (!gVis.Cam[nCamID].m_bGrabbing)
                    {
                        gVis.Cam[nCamID].Grab();
                        Stopwatch nT = new Stopwatch();

                        while (gVis.Cam[nCamID].m_bGrabbing && nT.ElapsedMilliseconds < 1000)
                        { }
                    }

                    if (gVis.Cam[nCamID].m_bGrabbing)  //Grab Fail
                    {
                        gUtil.MsgBox("Grab Fail");
                        m_bLive = true;
                        m_bResolution = false;
                        gVis.Cam[nCamID].m_bGrabbing = false;
                        return;
                    }
                    else
                    {
                        gFrm.CamView.GrabImage(nCamID);
                    }

                    m_CalResult = new stMarkResult[2];

                    dLastResX = gVis.CamInfo[nCamID].ResolutionX;
                    dLastResY = gVis.CamInfo[nCamID].ResolutionY;

                    gVis.CamInfo[nCamID].ResolutionX = 1;
                    gVis.CamInfo[nCamID].ResolutionY = 1;

                    m_CamView[nCamID].Clear();
                    gFrm.Main.m_CamView[nCamID].Clear();

                    m_CalResult[0] = m_VPC.ReferenceMatching(nCamID, 0);
                    m_CamView[nCamID].Update();

                    gAxis.MoveInc(AXIS.SHUTTLE_X, Convert.ToDouble(txt_CalDist_X.Text), 10, 200);
                    gAxis.MoveInc(AXIS.LASER_Y, Convert.ToDouble(txt_CalDist_Y.Text), 10, 200);

                    break;

                case 2:
                    switch (gAxis.MotionDone(AXIS.SHUTTLE_X))
                    {
                        case 0: break;
                        case 1: return;
                        case 2:
                            gVis.CamInfo[nCamID].ResolutionX = dLastResX;
                            gVis.CamInfo[nCamID].ResolutionY = dLastResY;
                            m_bLive = true;
                            m_bResolution = false;
                            gVis.Cam[nCamID].m_bGrabbing = false;
                            gErr.ErrorMessage(AXIS.SHUTTLE_X + 1);
                            return;
                    }
                    switch (gAxis.MotionDone(AXIS.LASER_Y))
                    {
                        case 0: break;
                        case 1: return;
                        case 2:
                            gVis.CamInfo[nCamID].ResolutionX = dLastResX;
                            gVis.CamInfo[nCamID].ResolutionY = dLastResY;
                            m_bLive = true;
                            m_bResolution = false;
                            gVis.Cam[nCamID].m_bGrabbing = false;
                            gErr.ErrorMessage(AXIS.LASER_Y + 1);
                            return;
                    }
                    break;

                case 3:
                    m_Time.Restart();
                    break;

                case 4:
                    if (m_Time.ElapsedMilliseconds < 1000) return;

                    if (!gVis.Cam[nCamID].m_bGrabbing)
                    {
                        gVis.Cam[nCamID].Grab();
                        Stopwatch nT = new Stopwatch();

                        while (gVis.Cam[nCamID].m_bGrabbing && nT.ElapsedMilliseconds < 1000)
                        { }
                    }

                    if (gVis.Cam[nCamID].m_bGrabbing)  //Grab Fail
                    {
                        gUtil.MsgBox("Grab Fail");
                        gVis.CamInfo[nCamID].ResolutionX = dLastResX;
                        gVis.CamInfo[nCamID].ResolutionY = dLastResY;
                        m_bLive = true;
                        m_bResolution = false;
                        gVis.Cam[nCamID].m_bGrabbing = false;
                        return;
                    }
                    else
                    {
                        gFrm.CamView.GrabImage(nCamID);
                    }
                    break;

                case 5:
                    m_Time.Restart();
                    break;

                case 6:
                    if (m_Time.ElapsedMilliseconds < 1000) return;

                    m_CamView[nCamID].Clear();
                    m_CalResult[1] = m_VPC.ReferenceMatching(nCamID, 0);
                    m_CamView[nCamID].Update();

                    m_CalResult[0].X = Convert.ToDouble(txt_CalDist_X.Text) / Math.Abs(m_CalResult[0].X - m_CalResult[1].X);
                    m_CalResult[0].Y = Convert.ToDouble(txt_CalDist_Y.Text) / Math.Abs(m_CalResult[0].Y - m_CalResult[1].Y);

                    txt_Resolution_X.Text = m_CalResult[0].X.ToString();
                    txt_Resolution_Y.Text = m_CalResult[0].Y.ToString();

                    m_bLive = true;
                    m_nStep = 10;
                    return;

                case 10:
                    gUtil.MsgBox("Save Resolution?", 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);

                    if (!gMsg.MsgOk)
                    {
                        gVis.CamInfo[nCamID].ResolutionX = dLastResX;
                        gVis.CamInfo[nCamID].ResolutionY = dLastResY;
                        m_bResolution = false;
                        return;
                    }

                    gVis.CamInfo[nCamID].ResolutionX = Math.Abs(m_CalResult[0].X);
                    gVis.CamInfo[nCamID].ResolutionY = Math.Abs(m_CalResult[0].Y);
                    gData.SaveConfigData();
                    m_bResolution = false;
                    m_nStep = 0;
                    return;
            }

            m_nStep++;
        }
        private void tab_Teach_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (bDataLoading) return;

            if (tab_Teach.SelectedIndex < 2)
                LoadData();
        }

        private void HScroll_Light_0_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                txt_Light_0.Text = HScroll_Light_0.Value.ToString();

                gVis.LightCtrl.AddLightQueue(Convert.ToInt32(txt_Light_Ch_0.Text), HScroll_Light_0.Value);
            }
            catch
            {

            }
        }

        private void txt_Light_0_TextChanged(object sender, EventArgs e)
        {
            try
            {
                HScroll_Light_0.Value = Convert.ToInt32(txt_Light_0.Text);
            }
            catch
            {

            }
        }
        private void txt_Light_1_TextChanged(object sender, EventArgs e)
        {
            if (nCamID != (int)eCam.Marking) return;
            try
            {
                HScroll_Light_1.Value = Convert.ToInt32(txt_Light_1.Text);
            }
            catch
            {

            }
        }

        private void HScroll_Light_1_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (nCamID != (int)eCam.Marking) return;
                txt_Light_1.Text = HScroll_Light_1.Value.ToString();
                gVis.LightCtrl.AddLightQueue(Convert.ToInt32(txt_Light_Ch_1.Text), HScroll_Light_1.Value);
            }
            catch
            {

            }
        }

        private void tab_Inspection_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (bDataLoading) return;

            LoadData();
        }

        private void btn_SetExposureTime_Click(object sender, EventArgs e)
        {
            if (gVis.Cam[nCamID].m_bOpened)
                gVis.Cam[nCamID].SetExposureTime(Convert.ToDouble(txt_ExposureTime.Text));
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

        private void lbl_APos_SHUTTLE_X_Click(object sender, EventArgs e)
        {
            try
            {
                bUseRefPos[AXIS.SHUTTLE_X] = !bUseRefPos[AXIS.SHUTTLE_X];

                if (bUseRefPos[AXIS.SHUTTLE_X])
                    dRefPos[AXIS.SHUTTLE_X] = gAxis.GetCPos(AXIS.SHUTTLE_X);
                else
                    dRefPos[AXIS.SHUTTLE_X] = 0;
            }
            catch
            {

            }
        }

        private void lbl_APos_LASER_Y_Click(object sender, EventArgs e)
        {
            try
            {
                bUseRefPos[AXIS.LASER_Y] = !bUseRefPos[AXIS.LASER_Y];

                if (bUseRefPos[AXIS.LASER_Y])
                    dRefPos[AXIS.LASER_Y] = gAxis.GetCPos(AXIS.LASER_Y);
                else
                    dRefPos[AXIS.LASER_Y] = 0;
            }
            catch
            {

            }
        }
        private void lbl_APos_TOPCAM_Y_Click(object sender, EventArgs e)
        {
            try
            {
                bUseRefPos[AXIS.TOPCAM_Y] = !bUseRefPos[AXIS.TOPCAM_Y];

                if (bUseRefPos[AXIS.TOPCAM_Y])
                    dRefPos[AXIS.TOPCAM_Y] = gAxis.GetCPos(AXIS.TOPCAM_Y);
                else
                    dRefPos[AXIS.TOPCAM_Y] = 0;
            }
            catch
            {

            }
        }
        private void rdo_Line_0_CheckedChanged(object sender, EventArgs e)
        {
            if (bDataLoading) return;

            LoadData();
        }

        private void btn_LineFind_0_Click(object sender, EventArgs e)
        {
            Button btnSender = (Button)sender;
            string sBtnName = btnSender.Name.ToString();
            int nIndex = Convert.ToInt32(sBtnName.Substring(sBtnName.Length - 1, 1));

            int nLineID = 0;

            if (rdo_Line_0.Checked) nLineID = 0;
            if (rdo_Line_1.Checked) nLineID = 1;
            if (rdo_Line_2.Checked) nLineID = 2;
            if (rdo_Line_3.Checked) nLineID = 3;

            RectangleF rtROI = new RectangleF();

            switch (nIndex)
            {
                case 0:  // ROI 설정
                    try
                    {
                        if (gMC.Language == eLanguage.Korean)
                            gUtil.MsgBox(string.Format("라인 검사 영역 설정 하시겠습니까?"), 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);
                        else
                            gUtil.MsgBox(string.Format("Set Line ROI?"), 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);

                        if (!gMsg.MsgOk) return;

                        rtROI = m_CamView[nCamID].ROIRect;

                        gVis.TeachInfo[nCamID].EdgeLine[nLineID].SearchROI = m_CamView[nCamID].ROIRect;
                    }
                    catch
                    {

                    }
                    break;

                case 1:  // ROI 보기
                    try
                    {
                        m_CamView[nCamID].Clear();

                        m_CamView[nCamID].DrawRect(gVis.TeachInfo[nCamID].EdgeLine[nLineID].SearchROI, Color.Magenta);
                        rtROI = new RectangleF();
                        rtROI.X = gVis.TeachInfo[nCamID].EdgeLine[nLineID].SearchROI.X * m_CamView[nCamID].ZoomRatioX;
                        rtROI.Y = gVis.TeachInfo[nCamID].EdgeLine[nLineID].SearchROI.Y * m_CamView[nCamID].ZoomRatioY;
                        rtROI.Width = gVis.TeachInfo[nCamID].EdgeLine[nLineID].SearchROI.Width * m_CamView[nCamID].ZoomRatioX;
                        rtROI.Height = gVis.TeachInfo[nCamID].EdgeLine[nLineID].SearchROI.Height * m_CamView[nCamID].ZoomRatioY;

                        m_CamView[nCamID].ROIRect = rtROI;
                        m_CamView[nCamID].Update();
                    }
                    catch
                    {

                    }
                    break;

                case 2:  // 측정 테스트
                    try
                    {
                        if (gVis.Cam[nCamID] != null)
                        {
                            m_Time.Restart();

                            while (gVis.Cam[nCamID].m_bGrabbing)
                            {
                                if (m_Time.ElapsedMilliseconds > 1000)
                                {
                                    gUtil.MsgBox("Grab Fail");
                                    return;
                                }
                            }
                        }

                        m_bLive = false;

                        Thread.Sleep(100);
                        m_CamView[nCamID].Clear();

                        stLineResult result = new stLineResult();

                        result = m_VPC.Cognex[nCamID].FindLine(
                            (eEdgeLineDir)cob_FindLine_Dir.SelectedIndex,
                            Convert.ToInt32(txt_FindLine_CaliperCnt.Text),
                            (eEdgePolarity)cob_FindLine_Polarity.SelectedIndex,
                            gVis.TeachInfo[nCamID].EdgeLine[nLineID].SearchROI,
                            Convert.ToInt32(txt_FindLine_Thresh.Text),
                            Convert.ToInt32(txt_FindLine_IgnoreCnt.Text),
                            Convert.ToDouble(txt_FindLine_X0Thresh.Text));

                        if (result.Result == 1)
                        {
                            m_CamView[nCamID].DrawLine(Color.Lime, (float)result.LineStartX, (float)result.LineStartY, (float)result.LineEndX, (float)result.LineEndY);

                            for (int i = 0; i < result.Points.Count; i++)
                            {
                                m_CamView[nCamID].DrawLine(result.Points[i].Used ? Color.Lime : Color.Red, result.Points[i].X - 2, result.Points[i].Y, result.Points[i].X + 2, result.Points[i].Y);
                                m_CamView[nCamID].DrawLine(result.Points[i].Used ? Color.Lime : Color.Red, result.Points[i].X, result.Points[i].Y - 2, result.Points[i].X, result.Points[i].Y + 2);
                            }

                            m_CamView[nCamID].Update();
                        }

                        Thread.Sleep(200);
                        m_bLive = true;
                    }
                    catch
                    {

                    }
                    break;

                case 3:  // 전체 ROI
                    try
                    {
                        m_CamView[nCamID].Clear();
                        Color[] ROIColor = new Color[] { Color.Cyan, Color.Magenta, Color.Cyan, Color.Magenta };

                        for (int nDimensionCnt = 0; nDimensionCnt < 4; nDimensionCnt++)
                        {
                            if (!gVis.UseXY2LineResult && (nDimensionCnt == 2 || nDimensionCnt == 3))
                                continue;

                            m_CamView[nCamID].DrawRect(gVis.TeachInfo[nCamID].EdgeLine[nDimensionCnt].SearchROI, ROIColor[nDimensionCnt]);
                        }

                        m_CamView[nCamID].Update();
                    }
                    catch
                    {

                    }
                    break;

                case 4:  //얼라인 측정
                    try
                    {
                        m_bLive = false;

                        Thread.Sleep(500);

                        if (gVis.Cam[nCamID] != null)
                        {
                            m_Time.Restart();

                            while (gVis.Cam[nCamID].m_bGrabbing)
                            {
                                if (m_Time.ElapsedMilliseconds > 1000)
                                {
                                    gUtil.MsgBox("Grab Fail");
                                    return;
                                }
                            }
                        }

                        m_CamView[nCamID].Clear();

                        m_VPC.EdgeAlign(nCamID);

                        m_CamView[nCamID].Update();

                        Thread.Sleep(200);

                        m_bLive = true;
                    }
                    catch
                    {

                    }
                    break;

                case 5:  // 원점 등록
                    try
                    {
                        if (gMC.Language == eLanguage.Korean)
                            gUtil.MsgBox(string.Format("얼라인 원점 등록 하시겠습니까?"), 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);
                        else
                            gUtil.MsgBox(string.Format("Set Align Origin?"), 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);

                        if (!gMsg.MsgOk) return;

                        txt_LineOriginPos_X.Text = MarkResult.X.ToString("F3");
                        txt_LineOriginPos_Y.Text = MarkResult.Y.ToString("F3");
                    }
                    catch
                    {

                    }
                    break;


                case 6:  //얼라인 측정
                    try
                    {
                        m_bLive = false;

                        Thread.Sleep(500);

                        if (gVis.Cam[nCamID] != null)
                        {
                            m_Time.Restart();

                            while (gVis.Cam[nCamID].m_bGrabbing)
                            {
                                if (m_Time.ElapsedMilliseconds > 1000)
                                {
                                    gUtil.MsgBox("Grab Fail");
                                    return;
                                }
                            }
                        }

                        m_CamView[nCamID].Clear();

                        var result = m_VPC.EdgeAlignRun(nCamID, "", true);

                        m_CamView[nCamID].Update();

                        Thread.Sleep(200);

                        m_bLive = true;
                    }
                    catch
                    {

                    }
                    break;
            }
        }

        private void btn_Matching_Click(object sender, EventArgs e)
        {
            Button btnSender = (Button)sender;
            string sBtnName = btnSender.Name.ToString();
            int nIndex = Convert.ToInt32(sBtnName.Substring(sBtnName.Length - 1, 1));
            RectangleF rtROI = new RectangleF();

            switch (nIndex)
            {
                case 0:  // 템플릿 이미지
                    try
                    {
                        if (gMC.Language == eLanguage.Korean)
                            gUtil.MsgBox(string.Format("매칭 이미지 등록 하시겠습니까?"), 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);
                        else
                            gUtil.MsgBox(string.Format("Set Matching Image?"), 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);

                        if (!gMsg.MsgOk) return;

                        RectangleF roi = new RectangleF(m_CamView[nCamID].ROIRect.X, m_CamView[nCamID].ROIRect.Y, m_CamView[nCamID].ROIRect.Width, m_CamView[nCamID].ROIRect.Height);
                        m_VPC.Cognex[nCamID].SetMatchingModel((eModelID)nModelID, roi);

                        Bitmap t = m_VPC.Cognex[nCamID].GetMatchingModel((eModelID)nModelID);
                        Bitmap zoom = new Bitmap(t, pic_Model.Width, pic_Model.Height);

                        gVis.TeachInfo[nCamID].Match_ModelROI[nModelID] = roi;
                        pic_Model.Image = zoom;

                    }
                    catch
                    {

                    }
                    break;

                case 1:  // ROI 설정
                    try
                    {
                        if (gMC.Language == eLanguage.Korean)
                            gUtil.MsgBox(string.Format("매칭 영역 설정 하시겠습니까?"), 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);
                        else
                            gUtil.MsgBox(string.Format("Set Matching ROI?"), 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);

                        if (!gMsg.MsgOk) return;

                        gVis.TeachInfo[nCamID].Match_SearchROI[nModelID] = m_CamView[nCamID].ROIRect;
                    }
                    catch
                    {

                    }
                    break;

                case 2:  // ROI 보기
                    try
                    {
                        m_CamView[nCamID].Clear();
                        m_CamView[nCamID].DrawRect(gVis.TeachInfo[nCamID].Match_SearchROI[nModelID], Color.Magenta);
                        rtROI = new RectangleF();
                        rtROI.X = gVis.TeachInfo[nCamID].Match_SearchROI[nModelID].X * m_CamView[nCamID].ZoomRatioX;
                        rtROI.Y = gVis.TeachInfo[nCamID].Match_SearchROI[nModelID].Y * m_CamView[nCamID].ZoomRatioY;
                        rtROI.Width = gVis.TeachInfo[nCamID].Match_SearchROI[nModelID].Width * m_CamView[nCamID].ZoomRatioX;
                        rtROI.Height = gVis.TeachInfo[nCamID].Match_SearchROI[nModelID].Height * m_CamView[nCamID].ZoomRatioY;
                        m_CamView[nCamID].ROIRect = rtROI;
                        m_CamView[nCamID].Update();
                    }
                    catch
                    {

                    }
                    break;

                case 3:  // 원점 등록
                    try
                    {
                        if (gMC.Language == eLanguage.Korean)
                            gUtil.MsgBox(string.Format("매칭 원점 등록 하시겠습니까?"), 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);
                        else
                            gUtil.MsgBox(string.Format("Set Matching Origin?"), 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);

                        if (!gMsg.MsgOk) return;

                        txt_OriginPos_X.Text = MarkResult.X.ToString("F3");
                        txt_OriginPos_Y.Text = MarkResult.Y.ToString("F3");
                    }
                    catch
                    {

                    }
                    break;

                case 4:  // 측정 테스트
                    try
                    {
                        m_bLive = false;

                        if (gVis.Cam[nCamID] != null)
                        {
                            m_Time.Restart();

                            while (gVis.Cam[nCamID].m_bGrabbing)
                            {
                                if (m_Time.ElapsedMilliseconds > 1000)
                                {
                                    gUtil.MsgBox("Grab Fail");
                                    return;
                                }
                            }
                        }

                        Thread.Sleep(100);

                        gFrm.Main.m_CamView[nCamID].Clear();
                        m_CamView[nCamID].Clear();
                        m_VPC.ReferenceMatching(nCamID, nModelID);

                        m_CamView[nCamID].Update();
                        m_bLive = true;
                    }
                    catch
                    {

                    }
                    break;

            }
        }

        private void btn_Decode_0_Click(object sender, EventArgs e)
        {
            Button btnSender = (Button)sender;
            string sBtnName = btnSender.Name.ToString();
            int nIndex = Convert.ToInt32(sBtnName.Substring(sBtnName.Length - 1, 1));
            RectangleF rtROI = new RectangleF();

            switch (nIndex)
            {
                case 0:  // ROI 설정
                    try
                    {
                        if (gMC.Language == eLanguage.Korean)
                            gUtil.MsgBox(string.Format("바코드 검사 설정 하시겠습니까?"), 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);
                        else
                            gUtil.MsgBox(string.Format("Set Decode ROI?"), 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);

                        if (!gMsg.MsgOk) return;

                        gVis.TeachInfo[nCamID].Decode_SearchROI = m_CamView[nCamID].ROIRect;

                        gData.SaveParameterChangeLog(string.Format("[Vision] Cam {0} Decode_SearchROI Change", nCamID));
                    }
                    catch
                    {

                    }
                    break;

                case 1:  // ROI 보기
                    try
                    {
                        m_CamView[nCamID].Clear();
                        m_CamView[nCamID].DrawRect(gVis.TeachInfo[nCamID].Decode_SearchROI, Color.Magenta);
                        rtROI = new RectangleF();
                        rtROI.X = gVis.TeachInfo[nCamID].Decode_SearchROI.X * m_CamView[nCamID].ZoomRatioX;
                        rtROI.Y = gVis.TeachInfo[nCamID].Decode_SearchROI.Y * m_CamView[nCamID].ZoomRatioY;
                        rtROI.Width = gVis.TeachInfo[nCamID].Decode_SearchROI.Width * m_CamView[nCamID].ZoomRatioX;
                        rtROI.Height = gVis.TeachInfo[nCamID].Decode_SearchROI.Height * m_CamView[nCamID].ZoomRatioY;
                        m_CamView[nCamID].ROIRect = rtROI;
                        m_CamView[nCamID].Update();
                    }
                    catch
                    {

                    }
                    break;

                case 2:  // 측정 테스트
                    try
                    {
                        m_bLive = false;

                        if (gVis.Cam[nCamID] != null)
                        {
                            m_Time.Restart();

                            while (gVis.Cam[nCamID].m_bGrabbing)
                            {
                                if (m_Time.ElapsedMilliseconds > 1000)
                                {
                                    gUtil.MsgBox("Grab Fail");
                                    return;
                                }
                            }
                        }

                        Thread.Sleep(100);

                        gFrm.Main.m_CamView[nCamID].Clear();
                        m_CamView[nCamID].Clear();

                        stIDResult result = m_VPC.Cognex[nCamID].Decode(gVis.TeachInfo[nCamID].Decode_SearchROI);

                        if (result.Result == 1)
                        {
                            double[] t = new double[4];

                            for (int i = 0; i < 4; i++)
                            {
                                var p1 = result.PolygonPoints[i];
                                var p2 = result.PolygonPoints[(i + 1) % 4];

                                t[i] = Math.Atan2(p1.Y - p2.Y, p1.X - p2.X) * gVis.RtoD;

                                while (t[i] <= -180) t[i] += 360;
                                while (t[i] > 180) t[i] -= 360;
                                while (t[i] <= -90) t[i] += 180;
                                while (t[i] > 90) t[i] -= 180;
                                while (t[i] <= -45) t[i] += 90;
                                while (t[i] > 45) t[i] -= 90;
                            }

                            var filtered = t.OrderBy(x => x).Skip(1).Take(2); // 최소, 최대 제거 후 중간 2개만 평균
                            double avgT = filtered.Average();

                            m_CamView[nCamID].DrawPoligon(Color.Lime, result.PolygonPoints);
                            m_CamView[nCamID].DrawText(result.Decode, 1, 100, 40, Color.Lime);

                            var dX = Math.Sqrt(Math.Pow(result.PolygonPoints[0].X - result.PolygonPoints[3].X, 2) + Math.Pow(result.PolygonPoints[0].Y - result.PolygonPoints[3].Y, 2)) * gVis.CamInfo[nCamID].ResolutionX;
                            var dY = Math.Sqrt(Math.Pow(result.PolygonPoints[0].X - result.PolygonPoints[1].X, 2) + Math.Pow(result.PolygonPoints[0].Y - result.PolygonPoints[1].Y, 2)) * gVis.CamInfo[nCamID].ResolutionY;

                            m_CamView[nCamID].DrawText(string.Format("X {0:F3} Y {1:F3} T {2:F2}", Math.Abs(dX), Math.Abs(dY), avgT), 1, 150, 40, Color.Lime);

                            if (gVis.UseDataMatrixOrientation)
                            {
                                result.DataMatrixOrientation = m_VPC.CalculateDataMatrixOrientation(result.T);

                                eDataMatrixOrientation detectedOrientation = (eDataMatrixOrientation)result.DataMatrixOrientation;
                                bool isOrientationCorrect = detectedOrientation == gVis.ExpectedDataMatrixOrientation;
                                Color orientationColor = isOrientationCorrect ? Color.Lime : Color.Red;

                                m_CamView[nCamID].DrawText(string.Format("L Pattern: {0}° {1}", result.DataMatrixOrientation * 90, isOrientationCorrect ? "(OK)" : "(NG)"), 1, 200, 40, orientationColor);
                            }
                        }

                        m_CamView[nCamID].Update();
                        Thread.Sleep(200);

                        m_bLive = true;
                    }
                    catch
                    {
                        m_bLive = true;
                    }
                    break;


                case 3:  // 외곽 거리 측정 테스트
                    try
                    {
                        if (gVis.Cam[nCamID] != null)
                        {
                            m_Time.Restart();

                            while (gVis.Cam[nCamID].m_bGrabbing)
                            {
                                if (m_Time.ElapsedMilliseconds > 1000)
                                {
                                    gUtil.MsgBox("Grab Fail");
                                    return;
                                }
                            }
                        }

                        m_bLive = false;

                        Thread.Sleep(100);

                        gFrm.Main.m_CamView[nCamID].Clear();
                        m_CamView[nCamID].Clear();

                        var result = m_VPC.DecodeRun(nCamID, m_VPC.m_AlignResult, "", true);

                        m_CamView[nCamID].Update();
                        Thread.Sleep(200);

                        m_bLive = true;
                    }
                    catch
                    {

                    }
                    break;

                case 4:  // Master ROI 설정
                    try
                    {
                        if (gMC.Language == eLanguage.Korean)
                            gUtil.MsgBox(string.Format("Master ROI 설정 하시겠습니까?"), 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);
                        else
                            gUtil.MsgBox(string.Format("Set Master ROI?"), 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);

                        if (!gMsg.MsgOk) return;

                        PointF centerPoint = new PointF
                        {
                            X = m_CamView[nCamID].ROIRect.Left + m_CamView[nCamID].ROIRect.Width / 2,
                            Y = m_CamView[nCamID].ROIRect.Top + m_CamView[nCamID].ROIRect.Height / 2
                        };
                        RectangleF masterROI = new RectangleF
                        {
                            X = (float)(centerPoint.X - (gVis.TeachInfo[nCamID].BarcodeSize.X + gVis.TeachInfo[nCamID].MasterROISpec.X * 2) / 2 / gVis.CamInfo[nCamID].ResolutionX),
                            Y = (float)(centerPoint.Y - (gVis.TeachInfo[nCamID].BarcodeSize.Y + gVis.TeachInfo[nCamID].MasterROISpec.Y * 2) / 2 / gVis.CamInfo[nCamID].ResolutionY),
                            Width = (float)((gVis.TeachInfo[nCamID].BarcodeSize.X + gVis.TeachInfo[nCamID].MasterROISpec.X * 2) / gVis.CamInfo[nCamID].ResolutionX),
                            Height = (float)((gVis.TeachInfo[nCamID].BarcodeSize.Y + gVis.TeachInfo[nCamID].MasterROISpec.Y * 2) / gVis.CamInfo[nCamID].ResolutionY)
                        };

                        gVis.TeachInfo[nCamID].Decode_MasterROI = masterROI;

                        gData.SaveParameterChangeLog(string.Format("[Vision] Cam {0} Decode_MasterROI Change", nCamID));
                    }
                    catch
                    {

                    }
                    break;

                case 5:  // Master ROI 보기
                    try
                    {
                        m_CamView[nCamID].Clear();
                        m_CamView[nCamID].DrawRect(gVis.TeachInfo[nCamID].Decode_MasterROI, Color.Yellow);
                        rtROI = new RectangleF();
                        rtROI.X = gVis.TeachInfo[nCamID].Decode_MasterROI.X * m_CamView[nCamID].ZoomRatioX;
                        rtROI.Y = gVis.TeachInfo[nCamID].Decode_MasterROI.Y * m_CamView[nCamID].ZoomRatioY;
                        rtROI.Width = gVis.TeachInfo[nCamID].Decode_MasterROI.Width * m_CamView[nCamID].ZoomRatioX;
                        rtROI.Height = gVis.TeachInfo[nCamID].Decode_MasterROI.Height * m_CamView[nCamID].ZoomRatioY;
                        m_CamView[nCamID].ROIRect = rtROI;
                        m_CamView[nCamID].Update();
                    }
                    catch
                    {

                    }
                    break;
            }
        }

        private void btn_Blob_0_Click(object sender, EventArgs e)
        {
            Button btnSender = (Button)sender;
            string sBtnName = btnSender.Name.ToString();
            int nIndex = Convert.ToInt32(sBtnName.Substring(9, sBtnName.Length - 9));
            var rtROI = new RectangleF();
            switch (nIndex)
            {
                case 0:  // ROI 설정
                    if (gMC.Language == eLanguage.Korean)
                        gUtil.MsgBox(string.Format("제품 유무 검사 영역 설정 하시겠습니까?"), 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);
                    else
                        gUtil.MsgBox(string.Format("Set Module Exist ROI?"), 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);

                    if (!gMsg.MsgOk) return;

                    gVis.TeachInfo[nCamID].Blob.SearchROI.X = m_CamView[nCamID].ROIRect.X;
                    gVis.TeachInfo[nCamID].Blob.SearchROI.Y = m_CamView[nCamID].ROIRect.Y;
                    gVis.TeachInfo[nCamID].Blob.SearchROI.Width = m_CamView[nCamID].ROIRect.Width;
                    gVis.TeachInfo[nCamID].Blob.SearchROI.Height = m_CamView[nCamID].ROIRect.Height;
                    break;

                case 1:  // ROI 보기
                    m_CamView[nCamID].Clear();
                    m_CamView[nCamID].DrawRect(gVis.TeachInfo[nCamID].Blob.SearchROI, Color.Magenta);
                    rtROI = new RectangleF();
                    rtROI.X = gVis.TeachInfo[nCamID].Blob.SearchROI.X * m_CamView[nCamID].ZoomRatioX;
                    rtROI.Y = gVis.TeachInfo[nCamID].Blob.SearchROI.Y * m_CamView[nCamID].ZoomRatioY;
                    rtROI.Width = gVis.TeachInfo[nCamID].Blob.SearchROI.Width * m_CamView[nCamID].ZoomRatioX;
                    rtROI.Height = gVis.TeachInfo[nCamID].Blob.SearchROI.Height * m_CamView[nCamID].ZoomRatioY;
                    m_CamView[nCamID].ROIRect = rtROI;
                    m_CamView[nCamID].Update();
                    break;

                case 2:  // 측정 테스트
                    try
                    {
                        m_bLive = false;

                        Thread.Sleep(500);

                        if (gVis.Cam[nCamID] != null)
                        {
                            m_Time.Restart();

                            while (gVis.Cam[nCamID].m_bGrabbing)
                            {
                                if (m_Time.ElapsedMilliseconds > 1000)
                                {
                                    gUtil.MsgBox("Grab Fail");
                                    return;
                                }
                            }
                        }

                        gFrm.Main.m_CamView[nCamID].Clear();
                        m_CamView[nCamID].Clear();

                        m_VPC.FindBlob(nCamID);

                        m_CamView[nCamID].Update();
                        m_bLive = true;
                    }
                    catch
                    {
                        m_bLive = false;
                    }
                    break;

                case 3:  // ROI 설정
                    if (gMC.Language == eLanguage.Korean)
                        gUtil.MsgBox(string.Format("제품 캡쳐 영역 설정 하시겠습니까?"), 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);
                    else
                        gUtil.MsgBox(string.Format("Set Product Capture ROI?"), 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);

                    if (!gMsg.MsgOk) return;

                    gVis.TeachInfo[nCamID].Model_CropROI.X = m_CamView[nCamID].ROIRect.X;
                    gVis.TeachInfo[nCamID].Model_CropROI.Y = m_CamView[nCamID].ROIRect.Y;
                    gVis.TeachInfo[nCamID].Model_CropROI.Width = m_CamView[nCamID].ROIRect.Width;
                    gVis.TeachInfo[nCamID].Model_CropROI.Height = m_CamView[nCamID].ROIRect.Height;
                    break;

                case 4:  // ROI 보기
                    m_CamView[nCamID].Clear();
                    m_CamView[nCamID].DrawRect(gVis.TeachInfo[nCamID].Model_CropROI, Color.Magenta);
                    rtROI = new RectangleF();
                    rtROI.X = gVis.TeachInfo[nCamID].Model_CropROI.X * m_CamView[nCamID].ZoomRatioX;
                    rtROI.Y = gVis.TeachInfo[nCamID].Model_CropROI.Y * m_CamView[nCamID].ZoomRatioY;
                    rtROI.Width = gVis.TeachInfo[nCamID].Model_CropROI.Width * m_CamView[nCamID].ZoomRatioX;
                    rtROI.Height = gVis.TeachInfo[nCamID].Model_CropROI.Height * m_CamView[nCamID].ZoomRatioY;
                    m_CamView[nCamID].ROIRect = rtROI;
                    m_CamView[nCamID].Update();
                    break;
            }
        }

        private void btn_Mixing_0_Click(object sender, EventArgs e)
        {
            Button btnSender = (Button)sender;
            string sBtnName = btnSender.Name.ToString();
            int nIndex = Convert.ToInt32(sBtnName.Substring(sBtnName.Length - 1, 1));

            switch (nIndex)
            {
                case 0:  // ROI 설정
                    if (gMC.Language == eLanguage.Korean)
                        gUtil.MsgBox(string.Format("혼입 검사 영역 설정 하시겠습니까?"), 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);
                    else
                        gUtil.MsgBox(string.Format("Set Mixing ROI?"), 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);

                    if (!gMsg.MsgOk) return;

                    gVis.TeachInfo[nCamID].Blob.SearchROI.X = m_CamView[nCamID].ROIRect.X;
                    gVis.TeachInfo[nCamID].Blob.SearchROI.Y = m_CamView[nCamID].ROIRect.Y;
                    gVis.TeachInfo[nCamID].Blob.SearchROI.Width = m_CamView[nCamID].ROIRect.Width;
                    gVis.TeachInfo[nCamID].Blob.SearchROI.Height = m_CamView[nCamID].ROIRect.Height;
                    break;

                case 1:  // ROI 보기
                    m_CamView[nCamID].Clear();
                    m_CamView[nCamID].DrawRect(gVis.TeachInfo[nCamID].Blob.SearchROI, Color.Magenta);
                    m_CamView[nCamID].Update();
                    break;

                case 2:  // 측정 테스트
                    try
                    {
                        m_bLive = false;

                        Thread.Sleep(500);

                        if (gVis.Cam[nCamID] != null)
                        {
                            m_Time.Restart();

                            while (gVis.Cam[nCamID].m_bGrabbing)
                            {
                                if (m_Time.ElapsedMilliseconds > 1000)
                                {
                                    gUtil.MsgBox("Grab Fail");
                                    return;
                                }
                            }
                        }

                        gFrm.Main.m_CamView[nCamID].Clear();
                        m_CamView[nCamID].Clear();

                        m_VPC.FindBlob(nCamID);

                        m_CamView[nCamID].Update();
                        m_bLive = true;
                    }
                    catch
                    {
                        m_bLive = false;
                    }
                    break;
            }
        }

        private void btn_TrayDecode_0_Click(object sender, EventArgs e)
        {
            Button btnSender = (Button)sender;
            string sBtnName = btnSender.Name.ToString();
            int nIndex = Convert.ToInt32(sBtnName.Substring(sBtnName.Length - 1, 1));
            RectangleF rtROI = new RectangleF();

            switch (nIndex)
            {
                case 0:  // ROI 설정
                    try
                    {
                        if (gMC.Language == eLanguage.Korean)
                            gUtil.MsgBox(string.Format("트레이 바코드 검사 설정 하시겠습니까?"), 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);
                        else
                            gUtil.MsgBox(string.Format("Set Tray Barocde ROI?"), 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);

                        if (!gMsg.MsgOk) return;

                        gVis.TeachInfo[nCamID].TrayID_SearchROI = m_CamView[nCamID].ROIRect;
                    }
                    catch
                    {

                    }
                    break;

                case 1:  // ROI 보기
                    try
                    {
                        m_CamView[nCamID].Clear();
                        m_CamView[nCamID].DrawRect(gVis.TeachInfo[nCamID].TrayID_SearchROI, Color.Magenta);
                        rtROI = new RectangleF();
                        rtROI.X = gVis.TeachInfo[nCamID].TrayID_SearchROI.X * m_CamView[nCamID].ZoomRatioX;
                        rtROI.Y = gVis.TeachInfo[nCamID].TrayID_SearchROI.Y * m_CamView[nCamID].ZoomRatioY;
                        rtROI.Width = gVis.TeachInfo[nCamID].TrayID_SearchROI.Width * m_CamView[nCamID].ZoomRatioX;
                        rtROI.Height = gVis.TeachInfo[nCamID].TrayID_SearchROI.Height * m_CamView[nCamID].ZoomRatioY;
                        m_CamView[nCamID].ROIRect = rtROI;
                        m_CamView[nCamID].Update();
                    }
                    catch
                    {

                    }
                    break;

                case 2:  // 측정 테스트
                    try
                    {
                        if (gVis.Cam[nCamID] != null)
                        {
                            m_Time.Restart();
                            while (gVis.Cam[nCamID].m_bGrabbing)
                            {
                                if (m_Time.ElapsedMilliseconds > 1000)
                                {
                                    gUtil.MsgBox("Grab Fail");
                                    return;
                                }
                            }
                        }

                        m_bLive = false;

                        Thread.Sleep(100);

                        gFrm.Main.m_CamView[nCamID].Clear();
                        m_CamView[nCamID].Clear();

                        var result = m_VPC.Cognex[nCamID].Decode(gVis.TeachInfo[nCamID].TrayID_SearchROI);

                        if (result.Result == 1)
                        {
                            m_CamView[nCamID].DrawPoligon(Color.Lime, result.PolygonPoints);
                            m_CamView[nCamID].DrawText(result.Decode, 1, 100, 40, Color.Lime);
                            
                            float centerX = 0, centerY = 0;
                            foreach (var point in result.PolygonPoints)
                            {
                                centerX += point.X;
                                centerY += point.Y;
                            }
                            centerX /= result.PolygonPoints.Length;
                            centerY /= result.PolygonPoints.Length;
                            
                            float minX = result.PolygonPoints[0].X, maxX = result.PolygonPoints[0].X;
                            float minY = result.PolygonPoints[0].Y, maxY = result.PolygonPoints[0].Y;
                            
                            foreach (var point in result.PolygonPoints)
                            {
                                if (point.X < minX) minX = point.X;
                                if (point.X > maxX) maxX = point.X;
                                if (point.Y < minY) minY = point.Y;
                                if (point.Y > maxY) maxY = point.Y;
                            }
                            
                            m_CamView[nCamID].DrawLine(Color.Red, minX, centerY, maxX, centerY); 
                            m_CamView[nCamID].DrawLine(Color.Red, centerX, minY, centerX, maxY); 
                            
                            var brightnesses = CalculateRegionBrightness(nCamID, minX, maxX, minY, maxY, centerX, centerY);
                            
                            // 영역 번호와 밝기 값을 바코드 위쪽에 표시
                            var textColor = Color.Yellow;
                            var brightnessColor = Color.Cyan;
                            int textSize = 16;
                            float textY_Top = minY - 25; 
                            float textY_Bottom = maxY + 10; 
                            
                            // 영역표시
                            m_CamView[nCamID].DrawText("1", minX + 5, textY_Top - 20, 18, textColor);
                            m_CamView[nCamID].DrawText($"B: {brightnesses[0]:F1}", minX + 5, textY_Top, textSize, brightnessColor);
                            
                            m_CamView[nCamID].DrawText("2", maxX - 30, textY_Top - 20, 18, textColor);
                            m_CamView[nCamID].DrawText($"B: {brightnesses[1]:F1}", maxX - 60, textY_Top, textSize, brightnessColor);
                            
                            m_CamView[nCamID].DrawText("3", minX + 5, textY_Bottom, 18, textColor);
                            m_CamView[nCamID].DrawText($"B: {brightnesses[2]:F1}", minX + 5, textY_Bottom + 20, textSize, brightnessColor);
                            
                            m_CamView[nCamID].DrawText("4", maxX - 30, textY_Bottom, 18, textColor);
                            m_CamView[nCamID].DrawText($"B: {brightnesses[3]:F1}", maxX - 60, textY_Bottom + 20, textSize, brightnessColor);
                            
                            float avgBrightness = (brightnesses[0] + brightnesses[1] + brightnesses[2] + brightnesses[3]) / 4;
                            m_CamView[nCamID].DrawText($"Avg: {avgBrightness:F1}", centerX - 30, maxY + 50, 18, Color.White);
                        }

                        m_CamView[nCamID].Update();
                        Thread.Sleep(200);

                        m_bLive = true;
                    }
                    catch
                    {

                    }
                    break;
            }
        }

        private float[] CalculateRegionBrightness(int nCamID, float minX, float maxX, float minY, float maxY, float centerX, float centerY, int percentileThreshold = 75)
        {
            float[] brightnesses = new float[4];
            
            try
            {
                var greyImage = m_VPC.Cognex[nCamID].m_Image;
                if (greyImage == null) return brightnesses;
                
                // 각 사분면의 중앙 부분만 측정 (전체의 50% 영역)
                float quarterWidth = (centerX - minX) * 0.5f;
                float quarterHeight = (centerY - minY) * 0.5f;
                float offsetX = quarterWidth * 0.25f;
                float offsetY = quarterHeight * 0.25f;
                
                // 각 영역의 중앙 부분만 측정
                brightnesses[0] = CalculateAreaBrightnessSimple(greyImage, 
                    (int)(minX + offsetX), (int)(centerX - offsetX), 
                    (int)(minY + offsetY), (int)(centerY - offsetY)); // 영역 1
                    
                brightnesses[1] = CalculateAreaBrightnessSimple(greyImage, 
                    (int)(centerX + offsetX), (int)(maxX - offsetX), 
                    (int)(minY + offsetY), (int)(centerY - offsetY)); // 영역 2
                    
                brightnesses[2] = CalculateAreaBrightnessSimple(greyImage, 
                    (int)(minX + offsetX), (int)(centerX - offsetX), 
                    (int)(centerY + offsetY), (int)(maxY - offsetY)); // 영역 3
                    
                brightnesses[3] = CalculateAreaBrightnessSimple(greyImage, 
                    (int)(centerX + offsetX), (int)(maxX - offsetX), 
                    (int)(centerY + offsetY), (int)(maxY - offsetY)); // 영역 4
            }
            catch (Exception ex)
            {
                gData.SaveLog($"[CalculateRegionBrightness] Error: {ex.Message}");
            }
            
            return brightnesses;
        }
        
        private float CalculateAreaBrightness(CogImage8Grey image, int startX, int endX, int startY, int endY, int percentileThreshold = 75)
        {
            try
            {
                // 에지 검출을 통해 데이터매트릭스 경계가 아닌 부분만 측정
                List<byte> smoothPixels = new List<byte>();
                
                for (int y = startY + 2; y < endY - 2 && y < image.Height - 2; y++)
                {
                    for (int x = startX + 2; x < endX - 2 && x < image.Width - 2; x++)
                    {
                        if (x >= 2 && y >= 2)
                        {
                            // 주변 픽셀과의 차이 계산 (간단한 에지 검출)
                            byte center = image.GetPixel(x, y);
                            byte left = image.GetPixel(x - 1, y);
                            byte right = image.GetPixel(x + 1, y);
                            byte top = image.GetPixel(x, y - 1);
                            byte bottom = image.GetPixel(x, y + 1);
                            
                            // 주변과의 최대 차이
                            int maxDiff = Math.Max(
                                Math.Max(Math.Abs(center - left), Math.Abs(center - right)),
                                Math.Max(Math.Abs(center - top), Math.Abs(center - bottom))
                            );
                            
                            // 에지가 아닌 부드러운 영역만 수집 (차이가 30 미만)
                            if (maxDiff < 30)
                            {
                                smoothPixels.Add(center);
                            }
                        }
                    }
                }
                
                if (smoothPixels.Count == 0)
                    return CalculateAreaBrightnessSimple(image, startX, endX, startY, endY);
                
                // 부드러운 영역의 평균
                long sum = 0;
                foreach (byte pixel in smoothPixels)
                {
                    sum += pixel;
                }
                
                return (float)sum / smoothPixels.Count;
            }
            catch (Exception ex)
            {
                gData.SaveLog($"[CalculateAreaBrightness] Error: {ex.Message}");
                return CalculateAreaBrightnessSimple(image, startX, endX, startY, endY);
            }
        }
        
        private float[,] CreateGaussianKernel(int size, float sigma)
        {
            float[,] kernel = new float[size, size];
            int halfSize = size / 2;
            float sum = 0;
            
            for (int y = -halfSize; y <= halfSize; y++)
            {
                for (int x = -halfSize; x <= halfSize; x++)
                {
                    float value = (float)(1 / (2 * Math.PI * sigma * sigma) * 
                                        Math.Exp(-(x * x + y * y) / (2 * sigma * sigma)));
                    kernel[y + halfSize, x + halfSize] = value;
                    sum += value;
                }
            }
            
            // 정규화
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    kernel[y, x] /= sum;
                }
            }
            
            return kernel;
        }
        
        private float ApplyGaussianKernel(CogImage8Grey image, int centerX, int centerY, float[,] kernel, int kernelSize)
        {
            float sum = 0;
            int halfSize = kernelSize / 2;
            
            for (int ky = 0; ky < kernelSize; ky++)
            {
                for (int kx = 0; kx < kernelSize; kx++)
                {
                    int pixelX = centerX + kx - halfSize;
                    int pixelY = centerY + ky - halfSize;
                    
                    if (pixelX >= 0 && pixelX < image.Width && pixelY >= 0 && pixelY < image.Height)
                    {
                        sum += image.GetPixel(pixelX, pixelY) * kernel[ky, kx];
                    }
                }
            }
            
            return sum;
        }
        
        
        private float CalculateAreaBrightnessSimple(CogImage8Grey image, int startX, int endX, int startY, int endY)
        {
            long totalBrightness = 0;
            int pixelCount = 0;
            
            try
            {
                for (int y = startY; y < endY && y < image.Height; y++)
                {
                    for (int x = startX; x < endX && x < image.Width; x++)
                    {
                        if (x >= 0 && y >= 0)
                        {
                            totalBrightness += image.GetPixel(x, y);
                            pixelCount++;
                        }
                    }
                }
                
                if (pixelCount > 0)
                    return (float)totalBrightness / pixelCount;
            }
            catch (Exception ex)
            {
                gData.SaveLog($"[CalculateAreaBrightnessSimple] Error: {ex.Message}");
            }
            
            return 0;
        }

        private void btn_MKSELECT_Click(object sender, EventArgs e)
        {
            gMC.Laser.SendData(LaserCommand.MKSELECT, gDevice.LaserBarcodeSelect);
        }
        private void btn_MKSTART_Click(object sender, EventArgs e)
        {
            gUtil.MsgBox("Marking Start?", 0, TitleType.MsgCaution, FormType.Modal, BtnType.YesNo);

            if (!gMsg.MsgOk) return;

            XYT xytOffset = new XYT();
            xytOffset.X = gDevice.LaserOffset.X + Convert.ToDouble(txt_LaserAlign_X.Text);
            xytOffset.Y = gDevice.LaserOffset.Y + Convert.ToDouble(txt_LaserAlign_Y.Text);
            xytOffset.T = gDevice.LaserOffset.T + Convert.ToDouble(txt_LaserAlign_T.Text);

            XY xyRotateRefPos = new XY();

            if (gVis.OriginDir == eOriginDir.LeftTop)
            {
                xyRotateRefPos.X = (gVis.TeachInfo[(int)eCam.Marking].BarcodeSize.X / 2 + gVis.TeachInfo[(int)eCam.Marking].Dimension.X) * -1;
                xyRotateRefPos.Y = (gVis.TeachInfo[(int)eCam.Marking].BarcodeSize.Y / 2 + gVis.TeachInfo[(int)eCam.Marking].Dimension.Y);
            }
            else if (gVis.OriginDir == eOriginDir.LeftBottom)
            {
                xyRotateRefPos.X = (gVis.TeachInfo[(int)eCam.Marking].BarcodeSize.X / 2 + gVis.TeachInfo[(int)eCam.Marking].Dimension.X) * -1;
                xyRotateRefPos.Y = (gVis.TeachInfo[(int)eCam.Marking].BarcodeSize.Y / 2 + gVis.TeachInfo[(int)eCam.Marking].Dimension.Y) * -1;
            }
            else if (gVis.OriginDir == eOriginDir.RightTop)
            {
                xyRotateRefPos.X = (gVis.TeachInfo[(int)eCam.Marking].BarcodeSize.X / 2 + gVis.TeachInfo[(int)eCam.Marking].Dimension.X);
                xyRotateRefPos.Y = (gVis.TeachInfo[(int)eCam.Marking].BarcodeSize.Y / 2 + gVis.TeachInfo[(int)eCam.Marking].Dimension.Y);
            }
            else if (gVis.OriginDir == eOriginDir.RightBottom)
            {
                xyRotateRefPos.X = (gVis.TeachInfo[(int)eCam.Marking].BarcodeSize.X / 2 + gVis.TeachInfo[(int)eCam.Marking].Dimension.X);
                xyRotateRefPos.Y = (gVis.TeachInfo[(int)eCam.Marking].BarcodeSize.Y / 2 + gVis.TeachInfo[(int)eCam.Marking].Dimension.Y) * -1;
            }

            gMC.Laser.SendData(LaserCommand.MKMSTART, string.Format("1,{0:F3},{1:F3},{2:F3},{3:F3},{4:F3}",
                xyRotateRefPos.X,
                xyRotateRefPos.Y,
                xytOffset.T,
                xytOffset.X,
                xytOffset.Y));
        }
        private void btn_MKSTOP_Click(object sender, EventArgs e)
        {
            gMC.Laser.SendData(LaserCommand.MKSTOP);
        }

        private void btn_MKOPEN_Click(object sender, EventArgs e)
        {
            gMC.Laser.SendData(LaserCommand.MKOPEN, gDevice.LaserRecipe);
        }

        private void btn_PosMove_Click(object sender, EventArgs e)
        {
            Button btnSender = (Button)sender;
            string sBtnName = btnSender.Name.ToString();
            int nIndex = Convert.ToInt32(sBtnName.Substring(sBtnName.Length - 1, 1));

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
            if (gOP.SemiRunCheck(0)) return;
            if (gOP.DoorOpen() || gOP.AxisMoving()) return;


            switch (nIndex)
            {
                case 0: //Move to Mark Pos
                    int nMenuUnitIndex = nSelUnit;
                    if (nMenuUnitIndex == -1) return;

                    int nSeqUnit = gData.DirectionPocketID(nMenuUnitIndex, PocketDir.RightTopYZigZag, (int)gDevice.XTray, (int)gDevice.YTray);

                    if (gMC.Language == eLanguage.Korean)
                        gUtil.MsgBox($"모듈 {nSeqUnit} 마킹 위치 이동 하시겠습니까?", 0, TitleType.MsgCaution, FormType.Modal, BtnType.YesNo);
                    else
                        gUtil.MsgBox($"Move to Module {nSeqUnit} Marking Position?", 0, TitleType.MsgCaution, FormType.Modal, BtnType.YesNo);

                    if (gMsg.MsgOk)
                    {
                        if (gSeq.Laser.Interlock()) return;

                        gSeq.Laser.CalcPos();

                        gIO.O_PushBarDown = false;
                        m_Time.Restart();

                        while ((!gIO.I_PushBarUp || gIO.I_PushBarDown) && (m_Time.ElapsedMilliseconds < 3000))
                        {
                            Thread.Sleep(1);
                        }

                        if (gSeq.Shuttle.Interlock()) return;

                        gIO.O_ShuttleAlignFwd = true;
                        Thread.Sleep(500);

                        gAxis.MoveAbs(AXIS.SHUTTLE_X, gSeq.Laser.xyPos[nMenuUnitIndex].X, 200, 200);
                        gAxis.MoveAbs(AXIS.LASER_Y, gSeq.Laser.xyPos[nMenuUnitIndex].Y, 200, 200);
                    }
                    break;

                case 1: //Move Tray ID Pos
                    if (gMC.Language == eLanguage.Korean)
                        gUtil.MsgBox($"트레이 바코드 리딩 위치 이동 하시겠습니까?", 0, TitleType.MsgCaution, FormType.Modal, BtnType.YesNo);
                    else
                        gUtil.MsgBox($"Move to Tray ID Reading Position?", 0, TitleType.MsgCaution, FormType.Modal, BtnType.YesNo);

                    if (gMsg.MsgOk)
                    {
                        if (gSeq.Laser.Interlock()) return;

                        gIO.O_PushBarDown = false;
                        m_Time.Restart();

                        while ((!gIO.I_PushBarUp || gIO.I_PushBarDown) && (m_Time.ElapsedMilliseconds < 3000))
                        {
                            Thread.Sleep(1);
                        }

                        if (gSeq.Shuttle.Interlock()) return;

                        gIO.O_ShuttleAlignFwd = true;
                        Thread.Sleep(500);

                        gAxis.MoveAbs(AXIS.SHUTTLE_X, gPos.ShuttleXTrayID, 200, 200);
                        gAxis.MoveAbs(AXIS.LASER_Y, gPos.LaserYTrayID, 200, 200);
                    }
                    break;

                case 2: //Move Top Cam Pos
                    if (gMC.Language == eLanguage.Korean)
                        gUtil.MsgBox($"상부 카메라 검사 위치 이동 하시겠습니까?", 0, TitleType.MsgCaution, FormType.Modal, BtnType.YesNo);
                    else
                        gUtil.MsgBox($"Move to Top Camera Position?", 0, TitleType.MsgCaution, FormType.Modal, BtnType.YesNo);

                    if (gMsg.MsgOk)
                    {
                        if (gSeq.Laser.Interlock()) return;

                        gIO.O_PushBarDown = false;
                        m_Time.Restart();

                        while ((!gIO.I_PushBarUp || gIO.I_PushBarDown) && (m_Time.ElapsedMilliseconds < 3000))
                        {
                            Thread.Sleep(1);
                        }


                        if (gSeq.Shuttle.Interlock()) return;

                        gIO.O_ShuttleAlignFwd = true;
                        Thread.Sleep(500);

                        gAxis.MoveAbs(AXIS.SHUTTLE_X, gPos.ShuttleXTopCam, 200, 200);
                        gAxis.MoveAbs(AXIS.TOPCAM_Y, gPos.TopCamYFirst, 200, 200);
                    }
                    break;

                case 3:
                    if (gOP.AxisMoving()) return;

                    gIO.O_PushBarDown = !gIO.O_PushBarDown;
                    return;
            }

        }

        private void btn_PosSet_Click(object sender, EventArgs e)
        {
            Button btnSender = (Button)sender;
            string sBtnName = btnSender.Name.ToString();
            int nIndex = Convert.ToInt32(sBtnName.Substring(sBtnName.Length - 1, 1));

            if (!gMC.HomeFinish)
            {
                gUtil.MsgBox(gMC.Language == eLanguage.Korean ? "원점 복귀 해주세요..." : "Please Initialize...");
                return;
            }

            switch (nIndex)
            {
                case 0: //Set Mark Pos
                    if (gMC.Language == eLanguage.Korean)
                        gUtil.MsgBox("첫번째 마킹 위치로 설정 하시겠습니까?", 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);
                    else
                        gUtil.MsgBox($"Set 1st Marking Position?", 0, TitleType.MsgCaution, FormType.Modal, BtnType.YesNo);

                    if (!gMsg.MsgOk) return;

                    gPos.ShuttleXMarking = gAxis.GetCPos(AXIS.SHUTTLE_X);
                    gPos.LaserYMarking = gAxis.GetCPos(AXIS.LASER_Y);

                    gFrm.Teach.txt_Pos_7.Text = gPos.ShuttleXMarking.ToString();
                    gFrm.Teach.txt_Pos_12.Text = gPos.LaserYMarking.ToString();

                    gFrm.Teach.SaveData();
                    break;

                case 1: //Set Tray Barcode
                    if (gMC.Language == eLanguage.Korean)
                        gUtil.MsgBox($"트레이 바코드 리딩 위치로 설정 하시겠습니까?", 0, TitleType.MsgCaution, FormType.Modal, BtnType.YesNo);
                    else
                        gUtil.MsgBox($"Set Tray ID Reading Position?", 0, TitleType.MsgCaution, FormType.Modal, BtnType.YesNo);

                    if (!gMsg.MsgOk) return;

                    gPos.ShuttleXTrayID = gAxis.GetCPos(AXIS.SHUTTLE_X);
                    gPos.LaserYTrayID = gAxis.GetCPos(AXIS.LASER_Y);

                    gFrm.Teach.txt_Pos_6.Text = gPos.ShuttleXTrayID.ToString();
                    gFrm.Teach.txt_Pos_13.Text = gPos.LaserYTrayID.ToString();

                    gFrm.Teach.SaveData();
                    break;


                case 2: //Set Top Cam Pos
                    if (gMC.Language == eLanguage.Korean)
                        gUtil.MsgBox($"상부 카메라 검사 위치로 설정 하시겠습니까?", 0, TitleType.MsgCaution, FormType.Modal, BtnType.YesNo);
                    else
                        gUtil.MsgBox($"Set Top Camera Position?", 0, TitleType.MsgCaution, FormType.Modal, BtnType.YesNo);

                    if (!gMsg.MsgOk) return;

                    gPos.ShuttleXTopCam = gAxis.GetCPos(AXIS.SHUTTLE_X);
                    gPos.TopCamYFirst = gAxis.GetCPos(AXIS.TOPCAM_Y);

                    gFrm.Teach.txt_Pos_4.Text = gPos.ShuttleXTopCam.ToString();
                    gFrm.Teach.txt_Pos_10.Text = gPos.TopCamYFirst.ToString();

                    gFrm.Teach.SaveData();
                    break;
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

                    fXUnitGap = (float)(fUnitWidth * 0.1);
                    fUnitWidth = (float)(fUnitWidth - fXUnitGap);

                    fUnitHeight = (float)Math.Truncate(picStrip.Height / fYNum);
                    fYEmptyGap = (picStrip.Height % fYNum) / 2;

                    fYUnitGap = (float)(fUnitHeight * 0.1);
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
                                using (Brush bsh = new LinearGradientBrush(rect, Color.Yellow, Color.Yellow, LinearGradientMode.Horizontal))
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


        private void btn_AllOff_Click(object sender, EventArgs e)
        {
            gVis.LightCtrl.SetAllOff();
        }

        public void SetMapData()
        {
            try
            {
                int nXNum = 0;
                int nYNum = 0;

                nXNum = (int)gDevice.XTray;
                nYNum = (int)gDevice.YTray;

                if (m_sTrayMap == null || m_sTrayMap == "")
                {
                    for (int i = 0; i < nXNum * nYNum; i++)
                    {
                        m_sTrayMap += "0";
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

            m_sTrayMap = string.Empty;

            for (int i = 0; i < nXNum * nYNum; i++)
            {
                m_sTrayMap += "0";
                m_UnitArea[i].Index = i;
            }

            m_sTrayMap = gData.UpdateMapData(m_sTrayMap, nUnitIndex, "1");

            SetMapData();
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
        public void LoadLanguage(eLanguage nLanguage = 0)
        {
            string FilePath = gDir.Language + @"\CamView";

            if (gMC.Language == eLanguage.English)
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
            string FilePath = gDir.Language + @"\CamView";

            if (gMC.Language == eLanguage.English)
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
                for (int i = 0; i < tp.Length; i++)
                {
                    gData.WritePrivateProfileString("Language File", tp[i].Name.ToString(), tp[i].Text, FilePath);
                }
            }
            catch
            {

            }
        }

        private void cob_OriginDir_SelectedIndexChanged(object sender, EventArgs e)
        {
            lbl_L.Visible = true;
            lbl_T.Visible = true;
                 
            lbl_R.Visible = true;
            lbl_B.Visible = true;

            if (cob_OriginDir.SelectedIndex == (int)eOriginDir.LeftTop)
            {
                lbl_L.Text = "X1";
                lbl_T.Text = "Y1";
                lbl_L.ForeColor = lbl_T.ForeColor = Color.Yellow;

                lbl_R.Text = "X2";
                lbl_B.Text = "Y2";
                lbl_R.ForeColor = lbl_B.ForeColor = Color.Orange;

                lbl_R.Visible = lbl_B.Visible = gVis.UseXY2LineResult;
            }
            else if (cob_OriginDir.SelectedIndex == (int)eOriginDir.RightTop)
            {
                lbl_R.Text = "X1";
                lbl_T.Text = "Y1";
                lbl_R.ForeColor = lbl_T.ForeColor = Color.Yellow;

                lbl_L.Text = "X2";
                lbl_B.Text = "Y2";
                lbl_L.ForeColor = lbl_B.ForeColor = Color.Orange;

                lbl_L.Visible = lbl_B.Visible = gVis.UseXY2LineResult;
            }
            else if (cob_OriginDir.SelectedIndex == (int)eOriginDir.LeftBottom)
            {
                lbl_L.Text = "X1";
                lbl_B.Text = "Y1";
                lbl_L.ForeColor = lbl_B.ForeColor = Color.Yellow;

                lbl_R.Text = "X2";
                lbl_T.Text = "Y2";
                lbl_R.ForeColor = lbl_T.ForeColor = Color.Orange;

                lbl_R.Visible = lbl_T.Visible = gVis.UseXY2LineResult;
            }
            else if (cob_OriginDir.SelectedIndex == (int)eOriginDir.RightBottom)
            {
                lbl_R.Text = "X1";
                lbl_B.Text = "Y1";
                lbl_R.ForeColor = lbl_B.ForeColor = Color.Yellow;

                lbl_L.Text = "X2";
                lbl_T.Text = "Y2";
                lbl_L.ForeColor = lbl_T.ForeColor = Color.Orange;

                lbl_L.Visible = lbl_T.Visible = gVis.UseXY2LineResult;
            }
        }

        private void rdo_RefModel_0_CheckedChanged(object sender, EventArgs e)
        {
            if (bDataLoading) return;

            LoadData();
        }
    }
}
