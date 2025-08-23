using System;
using System.Drawing;
using System.Windows.Forms;
using System.Threading;
using System.Drawing.Drawing2D;

namespace Macro
{
    public partial class frmAxisSetting : Form
    {
        public frmAxisSetting()
        {
            InitializeComponent();
        }

        private void btn_Return_Click(object sender, EventArgs e)
        {
            this.Close();

            gFrm.AxisSetting = null;
        }

        private void btn_Test_Click(object sender, EventArgs e)
        {
            if (gFrm.AxisTest != null)
            {
                gFrm.AxisTest.BringToFront();
                return;
            }

            gFrm.AxisTest = new frmAxisTest();
            gFrm.AxisTest.Show();
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            SaveData();
        }
        private void frmAxisSetting_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();

                gFrm.AxisSetting = null;
            }
        }

        private void frmAxisSetting_Load(object sender, EventArgs e)
        {
            DisplaySetting();
            LoadData();
        }
        public void DisplaySetting()
        {
            string[] sAxisName = gAxis.m_sAxisName;

            try
            {
                DataGridViewComboBoxColumn cmb;

                DataGrid_Axis.Columns.Clear();
                DataGrid_Axis.Columns.Add("Name", "Name");
                DataGrid_Axis.Columns.Add("-Limit Pos.", "-Limit Pos.");
                DataGrid_Axis.Columns.Add("+Limit Pos.", "+Limit Pos.");
                DataGrid_Axis.Columns.Add("Offset", "Offset");
                DataGrid_Axis.Columns.Add("Max Speed", "Max Speed");
                DataGrid_Axis.Columns.Add("Home Speed", "Home Speed");
                DataGrid_Axis.Columns.Add("Lead Pitch", "Lead Pitch");
                DataGrid_Axis.Columns.Add("Pulse", "1Turn Pulse");

                cmb = new DataGridViewComboBoxColumn();
                cmb.HeaderText = "Pulse Out Type";
                cmb.Name = "7";

                if (gAxis.m_nBoardType == eMotionBoardType.AlphaMotion_MotionNet || gAxis.m_nBoardType == eMotionBoardType.AlphaMotion_MotionComposer)
                {
                    cmb.Items.Add("0 One Low High Low");
                    cmb.Items.Add("1 One High High Low");
                    cmb.Items.Add("2 One Low Low High");
                    cmb.Items.Add("3 One High Low High");
                    cmb.Items.Add("4 Two Cw Ccw Low");
                    cmb.Items.Add("5 Two Cw Ccw High");
                    cmb.Items.Add("6 Two Ccw Cw Low");
                    cmb.Items.Add("7 Two Ccw Cw High");
                    cmb.Items.Add("8 Two Phase");
                    cmb.Items.Add("9 Two Phase Rev.");
                }
                else if (gAxis.m_nBoardType == eMotionBoardType.AlphaMotion_MotionPro)
                {
                    cmb.Items.Add("0 CW/CCW Positive");
                    cmb.Items.Add("1 CW/CCW Negative");
                    cmb.Items.Add("2 Pulse Positive/Direction Low");
                    cmb.Items.Add("3 Pulse Positive/Direction High");
                    cmb.Items.Add("4 Pulse Negative/Direction Low");
                    cmb.Items.Add("5 Pulse Negative/Direction High");
                }
                else if (gAxis.m_nBoardType == eMotionBoardType.Ajin_ECAT)
                {
                    cmb.Items.Add("0 OneHighLowHigh");
                    cmb.Items.Add("1 OneHighHighLow");
                    cmb.Items.Add("2 OneLowLowHigh");
                    cmb.Items.Add("3 OneLowHighLow");
                    cmb.Items.Add("4 TwoCcwCwHigh");
                    cmb.Items.Add("5 TwoCcwCwLow");
                    cmb.Items.Add("6 TwoCwCcwHigh");
                    cmb.Items.Add("7 TwoCwCcwLow");
                    cmb.Items.Add("8 TwoPhase");
                    cmb.Items.Add("9 TwoPhaseReverse");
                }
                else if (gAxis.m_nBoardType == eMotionBoardType.Paix)
                {
                    cmb.Items.Add("0 2P H CW /CCW");
                    cmb.Items.Add("1 2P H CCW/ CW");
                    cmb.Items.Add("2 2P L CW /CCW");
                    cmb.Items.Add("3 2P L CCW/ CW");
                    cmb.Items.Add("4 1P H CW /CCW");
                    cmb.Items.Add("5 1P H CCW/ CW");
                    cmb.Items.Add("6 1P L CW /CCW");
                    cmb.Items.Add("7 1P L CCW/ CW");
                }

                DataGrid_Axis.Columns.Add(cmb);

                cmb = new DataGridViewComboBoxColumn();
                cmb.HeaderText = "Encorder Input";
                cmb.Name = "9";

                if (gAxis.m_nBoardType == eMotionBoardType.AlphaMotion_MotionNet || gAxis.m_nBoardType == eMotionBoardType.AlphaMotion_MotionComposer)
                {
                    cmb.Items.Add("0 Sqr1");
                    cmb.Items.Add("1 Sqr2");
                    cmb.Items.Add("2 Sqr4");
                    cmb.Items.Add("3 Up Down");
                }
                else if (gAxis.m_nBoardType == eMotionBoardType.AlphaMotion_MotionPro)
                {
                    cmb.Items.Add("0 Sqr4");
                    cmb.Items.Add("1 Sqr2");
                    cmb.Items.Add("2 Sqr1");
                    cmb.Items.Add("3 Up Down");
                }
                else if (gAxis.m_nBoardType == eMotionBoardType.Ajin_ECAT)
                {
                    cmb.Items.Add("0 Up/Down");
                    cmb.Items.Add("1 Sqr1");
                    cmb.Items.Add("2 Sqr2");
                    cmb.Items.Add("3 Sqr4");
                    cmb.Items.Add("4 Rev.Up/Down");
                    cmb.Items.Add("5 Rev.Sqr1");
                    cmb.Items.Add("6 Rev.Sqr2");
                    cmb.Items.Add("7 Rev.Sqr4");
                }
                else if (gAxis.m_nBoardType == eMotionBoardType.Paix)
                {
                    cmb.Items.Add("0 Sqr4");
                    cmb.Items.Add("1 Sqr2");
                    cmb.Items.Add("2 Sqr1");
                }

                DataGrid_Axis.Columns.Add(cmb);

                cmb = new DataGridViewComboBoxColumn();
                cmb.HeaderText = "InPosition Level";
                cmb.Name = "10";
                cmb.Items.Add("Low");
                cmb.Items.Add("High");
                DataGrid_Axis.Columns.Add(cmb);

                cmb = new DataGridViewComboBoxColumn();
                cmb.HeaderText = "Alarm Level";
                cmb.Name = "11";
                cmb.Items.Add("Low");
                cmb.Items.Add("High");
                DataGrid_Axis.Columns.Add(cmb);

                cmb = new DataGridViewComboBoxColumn();
                cmb.HeaderText = "Home Level";
                cmb.Name = "12";
                cmb.Items.Add("Low");
                cmb.Items.Add("High");
                DataGrid_Axis.Columns.Add(cmb);

                cmb = new DataGridViewComboBoxColumn();
                cmb.HeaderText = "Limit Level";
                cmb.Name = "13";
                cmb.Items.Add("Low");
                cmb.Items.Add("High");
                DataGrid_Axis.Columns.Add(cmb);

                cmb = new DataGridViewComboBoxColumn();
                cmb.HeaderText = "Home Method";
                cmb.Name = "14";

                if (gAxis.m_nBoardType == eMotionBoardType.AlphaMotion_MotionNet || gAxis.m_nBoardType == eMotionBoardType.AlphaMotion_MotionComposer)
                {
                    cmb.Items.Add("0 ORG ON -> Slow down -> Stop ");
                    cmb.Items.Add("1 ORG ON -> Stop -> Go back(Rev Spd) -> ORG OFF -> Go forward(Rev Spd) -> ORG ON -> Stop(Default)");
                    cmb.Items.Add("2 ORG ON -> Slow down(Low Spd) -> Stop on EZ signal");
                    cmb.Items.Add("3 ORG ON -> EZ signal -> Slow down -> Stop");
                    cmb.Items.Add("4 ORG ON -> Stop -> Go back(Rev Spd) -> ORG OFF -> Stop on EZ signal");
                    cmb.Items.Add("5 ORG ON -> Stop -> Go back(High Spd) -> ORG OFF -> EZ signal -> Slow down -> Stop");
                    cmb.Items.Add("6 EL ON -> Stop -> Go back(Rev Spd) -> EL OFF -> Stop");
                    cmb.Items.Add("7 EL ON -> Stop -> Go back(Rev Spd) -> EL OFF -> Stop on EZ signal");
                    cmb.Items.Add("8 EL ON -> Stop -> Go back(High Spd) -> EL OFF -> Stop on EZ signal");
                    cmb.Items.Add("9 ORG ON -> Slow down -> Stop -> Go back -> Stop at beginning edge of ORG");
                    cmb.Items.Add("10 ORG ON -> EZ signal -> Slow down -> Stop -> Go back -> Stop at beginning edge of EZ");
                    cmb.Items.Add("11 ORG ON -> Slow down -> Stop -> Go back (High Spd) -> ORG OFF -> EZ signal -> Slow down -> Stop -> Go forward(High Spd) -> Stop at beginning edge of EZ");
                    cmb.Items.Add("12 EL ON -> Stop -> Go back (High Spd) -> EL OFF -> EZ signal -> Slow down -> Stop -> Go forward(High Spd) -> Stop at beginning edge of EZ");
                    cmb.Items.Add("13 EZ signal -> Slow down -> Stop");
                }
                else if (gAxis.m_nBoardType == eMotionBoardType.AlphaMotion_MotionPro)
                {
                    cmb.Items.Add("0 SLOW SPEED ORIGIN (ORG)");
                    cmb.Items.Add("1 SLOW SPEED ORIGIN (ORG + EZ)");
                    cmb.Items.Add("2 HIGH SPEED ORIGIN (ORG)");
                    cmb.Items.Add("3 HIGH SPEED ORIGIN (ORG + EZ)");
                    cmb.Items.Add("4 SLOW SPEED LIMIT (LMT)");
                    cmb.Items.Add("5 SLOW SPEED LIMIT (LMT + EZ)");
                    cmb.Items.Add("6 HIGH SPEED LIMIT (LMT)");
                    cmb.Items.Add("7 HIGH SPEED LIMIT (LMT + EZ)");
                    cmb.Items.Add("8 SLOW SPEED EZ (EZ)");
                    cmb.Items.Add("9 CURRENT POS. ORG");
                }
                else if (gAxis.m_nBoardType == eMotionBoardType.Ajin_ECAT)
                {
                    cmb.Items.Add("0 +Limit");
                    cmb.Items.Add("1 -Limit");
                    cmb.Items.Add("2 No Use");
                    cmb.Items.Add("3 No Use");
                    cmb.Items.Add("4 Home Sensor");
                }
                else if (gAxis.m_nBoardType == eMotionBoardType.Paix)
                {
                    cmb.Items.Add("+Limit");
                    cmb.Items.Add("-Limit");
                    cmb.Items.Add("Home");
                }
                DataGrid_Axis.Columns.Add(cmb);

                cmb = new DataGridViewComboBoxColumn();
                cmb.HeaderText = "Home Dir";
                cmb.Name = "15";

                if (gAxis.m_nBoardType == eMotionBoardType.Ajin_ECAT || gAxis.m_nBoardType == eMotionBoardType.Paix)
                {
                    cmb.Items.Add("0 Dir N");
                    cmb.Items.Add("1 Dir P");
                }
                else
                {
                    cmb.Items.Add("0 Dir P");
                    cmb.Items.Add("1 Dir N");
                }

                DataGrid_Axis.Columns.Add(cmb);

                cmb = new DataGridViewComboBoxColumn();
                cmb.HeaderText = "ServoOn Level";
                cmb.Name = "16";
                cmb.Items.Add("Low");
                cmb.Items.Add("High");
                DataGrid_Axis.Columns.Add(cmb);

                cmb = new DataGridViewComboBoxColumn();
                cmb.HeaderText = "Home Use ZP";
                cmb.Name = "17";
                cmb.Items.Add("No Use");
                cmb.Items.Add("Use Dir P");
                cmb.Items.Add("Use Dir N");

                DataGrid_Axis.Columns.Add(cmb);

                DataGrid_Axis.Columns[0].Width = 120;
                DataGrid_Axis.Columns[1].Width = 50;
                DataGrid_Axis.Columns[2].Width = 50;
                DataGrid_Axis.Columns[3].Width = 50;
                DataGrid_Axis.Columns[4].Width = 50;
                DataGrid_Axis.Columns[5].Width = 50;
                DataGrid_Axis.Columns[6].Width = 50;
                DataGrid_Axis.Columns[7].Width = 50;
                DataGrid_Axis.Columns[8].Width = 100;
                DataGrid_Axis.Columns[9].Width = 85;
                DataGrid_Axis.Columns[10].Width = 70;
                DataGrid_Axis.Columns[11].Width = 60;
                DataGrid_Axis.Columns[12].Width = 60;
                DataGrid_Axis.Columns[13].Width = 60;
                DataGrid_Axis.Columns[14].Width = 70;
                DataGrid_Axis.Columns[15].Width = 65;
                DataGrid_Axis.Columns[16].Width = 60;
                DataGrid_Axis.Columns[17].Width = 70;

                DataGrid_Axis.RowHeadersWidth = 50;

                for (int i = 0; i < gAxis.m_nMaxAxis; i++)
                {
                    DataGrid_Axis.Rows.Add();
                    DataGrid_Axis.Rows[i].HeaderCell.Value = i.ToString();
                }
            }
            catch
            {

            }
        }

        public void LoadData()
        {
            gAxis.LoadMotionParameter();

            try
            {
                txt_AxisNum.Text = gAxis.m_nMaxAxis.ToString();
                txt_InputNum.Text = gIO.m_nMaxInput.ToString();
                txt_OutputNum.Text = gIO.m_nMaxOutput.ToString();
                cob_MotionBoardType.SelectedIndex = (int)gAxis.m_nBoardType;
                cob_IOBoardType.SelectedIndex = (int)gIO.m_nBoardType;
                txt_StartStNo.Text = gIO.m_nStartStNo.ToString();
                cob_BoardSpeed.SelectedIndex = gAxis.m_nBoardSpeed;
                chk_ParaFileReadMode.Checked = gAxis.m_bParaFileReadMode;
                txt_PaixIPAddr.Text = string.Format("{0}.{1}.{2}.{3}", gAxis.PaixIPAddr[0], gAxis.PaixIPAddr[1], gAxis.PaixIPAddr[2], gAxis.PaixIPAddr[3]);

                for (int i = 0; i < gAxis.m_nMaxAxis; i++)
                {
                    DataGrid_Axis.Rows[i].Cells[0].Value = gAxis.m_sAxisName[i];
                    DataGrid_Axis.Rows[i].Cells[1].Value = gAxis.m_dNLimitPos[i].ToString();
                    DataGrid_Axis.Rows[i].Cells[2].Value = gAxis.m_dPLimitPos[i].ToString();
                    DataGrid_Axis.Rows[i].Cells[3].Value = gAxis.m_dHomeOffset[i].ToString();
                    DataGrid_Axis.Rows[i].Cells[4].Value = gAxis.m_dMaxSpeed[i].ToString();
                    DataGrid_Axis.Rows[i].Cells[5].Value = gAxis.m_dHomeSpeed[i].ToString();
                    DataGrid_Axis.Rows[i].Cells[6].Value = gAxis.m_dLeadPitch[i].ToString();
                    DataGrid_Axis.Rows[i].Cells[7].Value = gAxis.m_dMotorPulse[i].ToString();

                    DataGrid_Axis.Rows[i].Cells[8].Value = SetCmbSelectedIndex(DataGrid_Axis.Rows[i].Cells[8], gAxis.m_nPulseOut[i]);
                    DataGrid_Axis.Rows[i].Cells[9].Value = SetCmbSelectedIndex(DataGrid_Axis.Rows[i].Cells[9], gAxis.m_nEncorderInput[i]);
                    DataGrid_Axis.Rows[i].Cells[10].Value = SetCmbSelectedIndex(DataGrid_Axis.Rows[i].Cells[10], gAxis.m_nInPosLvl[i]);
                    DataGrid_Axis.Rows[i].Cells[11].Value = SetCmbSelectedIndex(DataGrid_Axis.Rows[i].Cells[11], gAxis.m_nArmLvl[i]);
                    DataGrid_Axis.Rows[i].Cells[12].Value = SetCmbSelectedIndex(DataGrid_Axis.Rows[i].Cells[12], gAxis.m_nHomeLvl[i]);
                    DataGrid_Axis.Rows[i].Cells[13].Value = SetCmbSelectedIndex(DataGrid_Axis.Rows[i].Cells[13], gAxis.m_nLimitLvl[i]);
                    DataGrid_Axis.Rows[i].Cells[14].Value = SetCmbSelectedIndex(DataGrid_Axis.Rows[i].Cells[14], gAxis.m_nHomeMethod[i]);
                    DataGrid_Axis.Rows[i].Cells[15].Value = SetCmbSelectedIndex(DataGrid_Axis.Rows[i].Cells[15], gAxis.m_nHomeDir[i]);
                    DataGrid_Axis.Rows[i].Cells[16].Value = SetCmbSelectedIndex(DataGrid_Axis.Rows[i].Cells[16], gAxis.m_nServoLvl[i]);
                    DataGrid_Axis.Rows[i].Cells[17].Value = SetCmbSelectedIndex(DataGrid_Axis.Rows[i].Cells[17], (int)gAxis.m_nHomeUseZP[i]);
                }
            }
            catch
            {

            }
        }

        private int GetCmbSelectedIndex(DataGridViewCell d)
        {
            DataGridViewComboBoxCell dgvCb = (DataGridViewComboBoxCell)d;
            return dgvCb.Items.IndexOf(d.Value);
        }
        private string SetCmbSelectedIndex(DataGridViewCell d, int nSelectedIndex)
        {
            DataGridViewComboBoxCell dgvCb = (DataGridViewComboBoxCell)d;
            return dgvCb.Items[nSelectedIndex].ToString();
        }

        public void SaveData()
        {
            try
            {
                gAxis.m_nMaxAxis = Convert.ToInt32(txt_AxisNum.Text);
                gIO.m_nMaxInput = Convert.ToInt32(txt_InputNum.Text);
                gIO.m_nMaxOutput = Convert.ToInt32(txt_OutputNum.Text);
                gAxis.m_nBoardType = (eMotionBoardType)cob_MotionBoardType.SelectedIndex;
                gIO.m_nBoardType = (eIOBoardType)cob_IOBoardType.SelectedIndex;
                gIO.m_nStartStNo = Convert.ToInt32(txt_StartStNo.Text);
                gAxis.m_nBoardSpeed = cob_BoardSpeed.SelectedIndex;
                gAxis.m_bParaFileReadMode = chk_ParaFileReadMode.Checked;

                try
                {
                    string[] sPaixIP = txt_PaixIPAddr.Text.Split('.');
                    gAxis.PaixIPAddr[0] = sPaixIP[0];
                    gAxis.PaixIPAddr[1] = sPaixIP[1];
                    gAxis.PaixIPAddr[2] = sPaixIP[2];
                    gAxis.PaixIPAddr[3] = sPaixIP[3];
                }
                catch
                { }

                for (int i = 0; i < gAxis.m_nMaxAxis; i++)
                {
                    string sAxisName = DataGrid_Axis.Rows[i].Cells[0].Value == null ? string.Format("Axis {0}", i) : DataGrid_Axis.Rows[i].Cells[0].Value.ToString();

                    if (gUtil.IsContainKorean(sAxisName))
                    {
                        gUtil.MsgBox("Can't Use Axis Korean Name!");
                        return;
                    }

                    gAxis.m_sAxisName[i] = sAxisName;
                    gAxis.m_dNLimitPos[i] = DataGrid_Axis.Rows[i].Cells[1].Value == null ? -1000 : Convert.ToDouble(DataGrid_Axis.Rows[i].Cells[1].Value.ToString());
                    gAxis.m_dPLimitPos[i] = DataGrid_Axis.Rows[i].Cells[2].Value == null ? 1000 : Convert.ToDouble(DataGrid_Axis.Rows[i].Cells[2].Value.ToString());
                    gAxis.m_dHomeOffset[i] = DataGrid_Axis.Rows[i].Cells[3].Value == null ? 0 : Convert.ToDouble(DataGrid_Axis.Rows[i].Cells[3].Value.ToString());
                    gAxis.m_dMaxSpeed[i] = DataGrid_Axis.Rows[i].Cells[4].Value == null ? 2000 : Convert.ToUInt16(DataGrid_Axis.Rows[i].Cells[4].Value.ToString());
                    gAxis.m_dHomeSpeed[i] = DataGrid_Axis.Rows[i].Cells[5].Value == null ? 20 : Convert.ToUInt16(DataGrid_Axis.Rows[i].Cells[5].Value.ToString());
                    gAxis.m_dLeadPitch[i] = DataGrid_Axis.Rows[i].Cells[6].Value == null ? 20 : Convert.ToDouble(DataGrid_Axis.Rows[i].Cells[6].Value.ToString());
                    gAxis.m_dMotorPulse[i] = DataGrid_Axis.Rows[i].Cells[7].Value == null ? 10000 : Convert.ToDouble(DataGrid_Axis.Rows[i].Cells[7].Value.ToString());
                    gAxis.m_nPulseOut[i] = GetCmbSelectedIndex(DataGrid_Axis.Rows[i].Cells[8]);
                    gAxis.m_nEncorderInput[i] = GetCmbSelectedIndex(DataGrid_Axis.Rows[i].Cells[9]);
                    gAxis.m_nInPosLvl[i] = GetCmbSelectedIndex(DataGrid_Axis.Rows[i].Cells[10]);
                    gAxis.m_nArmLvl[i] = GetCmbSelectedIndex(DataGrid_Axis.Rows[i].Cells[11]);
                    gAxis.m_nHomeLvl[i] = GetCmbSelectedIndex(DataGrid_Axis.Rows[i].Cells[12]);
                    gAxis.m_nLimitLvl[i] = GetCmbSelectedIndex(DataGrid_Axis.Rows[i].Cells[13]);
                    gAxis.m_nHomeMethod[i] = GetCmbSelectedIndex(DataGrid_Axis.Rows[i].Cells[14]);
                    gAxis.m_nHomeDir[i] = GetCmbSelectedIndex(DataGrid_Axis.Rows[i].Cells[15]);
                    gAxis.m_nServoLvl[i] = GetCmbSelectedIndex(DataGrid_Axis.Rows[i].Cells[16]);
                    gAxis.m_nHomeUseZP[i] = GetCmbSelectedIndex(DataGrid_Axis.Rows[i].Cells[17]);
                }

                gAxis.SaveMotionParameter();
                gAxis.SetParameter();

                DisplaySetting();
                LoadData();
                gMC.HomeFinish = false;
            }
            catch
            {
                gAxis.SaveMotionParameter();
                DisplaySetting();
                LoadData();
            }
        }
        public void SetDefaultParameter()
        {
            double[] dLeadPitch = new double[gAxis.m_nMaxAxis];
            double[] dMotorPulse = new double[gAxis.m_nMaxAxis];
            double[] dMaxSpeed = new double[gAxis.m_nMaxAxis];
            double[] dHomeSpeed = new double[gAxis.m_nMaxAxis];
            double[] dNLimitPos = new double[gAxis.m_nMaxAxis];
            double[] dPLimitPos = new double[gAxis.m_nMaxAxis];
            int[] nPulseOut = new int[gAxis.m_nMaxAxis];
            int[] nEncorderInput = new int[gAxis.m_nMaxAxis];
            int[] nInPosLvl = new int[gAxis.m_nMaxAxis];
            int[] nHomeLvl = new int[gAxis.m_nMaxAxis];
            int[] nLimitLvl = new int[gAxis.m_nMaxAxis];
            int[] nArmLvl = new int[gAxis.m_nMaxAxis];
            int[] nServoLvl = new int[gAxis.m_nMaxAxis];
            int[] nEncorder = new int[gAxis.m_nMaxAxis];
            double[] dHomeOffset = new double[gAxis.m_nMaxAxis];
            int[] nHomeMethod = new int[gAxis.m_nMaxAxis];
            int[] nHomeDir = new int[gAxis.m_nMaxAxis];
            int[] nHomeUseZP = new int[gAxis.m_nMaxAxis];
            string sDefault;

            try
            {
                for (int i = 0; i < gAxis.m_nMaxAxis; i++)
                {
                    dMotorPulse[i] = 10000;
                    dLeadPitch[i] = 20;
                    nInPosLvl[i] = 0;

                    nServoLvl[i] = 0;
                    nEncorder[i] = 0;
                    dMaxSpeed[i] = 2000;
                    nHomeUseZP[i] = 0;
                    dHomeSpeed[i] = 20;
                    dNLimitPos[i] = -1000;
                    dPLimitPos[i] = 1000;
                    nEncorder[i] = 0;
                    dHomeOffset[i] = 0;

                    sDefault = "1";
                    nArmLvl[i] = Convert.ToInt32(sDefault);

                    sDefault = "5";
                    if ((eMotionBoardType)cob_MotionBoardType.SelectedIndex == eMotionBoardType.AlphaMotion_MotionPro) sDefault = "0";
                    if ((eMotionBoardType)cob_MotionBoardType.SelectedIndex == eMotionBoardType.Ajin_ECAT) sDefault = "4";
                    if ((eMotionBoardType)cob_MotionBoardType.SelectedIndex == eMotionBoardType.Paix) sDefault = "0";
                    nPulseOut[i] = Convert.ToInt32(sDefault);

                    sDefault = "2";
                    if ((eMotionBoardType)cob_MotionBoardType.SelectedIndex == eMotionBoardType.AlphaMotion_MotionPro) sDefault = "0";
                    if ((eMotionBoardType)cob_MotionBoardType.SelectedIndex == eMotionBoardType.Ajin_ECAT) sDefault = "3";
                    if ((eMotionBoardType)cob_MotionBoardType.SelectedIndex == eMotionBoardType.Paix) sDefault = "0";
                    nEncorderInput[i] = Convert.ToInt32(sDefault);

                    sDefault = "1";
                    if ((eMotionBoardType)cob_MotionBoardType.SelectedIndex == eMotionBoardType.Ajin_ECAT) sDefault = "0";
                    nLimitLvl[i] = Convert.ToInt32(sDefault);

                    sDefault = "0";
                    if ((eMotionBoardType)cob_MotionBoardType.SelectedIndex == eMotionBoardType.Ajin_ECAT) sDefault = "1";
                    nHomeLvl[i] = Convert.ToInt32(sDefault);

                    sDefault = "1";
                    if ((eMotionBoardType)cob_MotionBoardType.SelectedIndex == eMotionBoardType.AlphaMotion_MotionPro) sDefault = "0";
                    if ((eMotionBoardType)cob_MotionBoardType.SelectedIndex == eMotionBoardType.Ajin_ECAT) sDefault = "4";
                    if ((eMotionBoardType)cob_MotionBoardType.SelectedIndex == eMotionBoardType.Paix) sDefault = "2";
                    nHomeMethod[i] = Convert.ToInt32(sDefault);

                    sDefault = "1";
                    if ((eMotionBoardType)cob_MotionBoardType.SelectedIndex == eMotionBoardType.Ajin_ECAT) sDefault = "0";
                    if ((eMotionBoardType)cob_MotionBoardType.SelectedIndex == eMotionBoardType.Paix) sDefault = "0";
                    nHomeDir[i] = Convert.ToInt32(sDefault);

                    DataGrid_Axis.Rows[i].Cells[1].Value = dNLimitPos[i].ToString();
                    DataGrid_Axis.Rows[i].Cells[2].Value = dPLimitPos[i].ToString();
                    DataGrid_Axis.Rows[i].Cells[3].Value = dHomeOffset[i].ToString();
                    DataGrid_Axis.Rows[i].Cells[4].Value = dMaxSpeed[i].ToString();
                    DataGrid_Axis.Rows[i].Cells[5].Value = dHomeSpeed[i].ToString();
                    DataGrid_Axis.Rows[i].Cells[6].Value = dLeadPitch[i].ToString();
                    DataGrid_Axis.Rows[i].Cells[7].Value = dMotorPulse[i].ToString();
                    DataGrid_Axis.Rows[i].Cells[8].Value = SetCmbSelectedIndex(DataGrid_Axis.Rows[i].Cells[8], nPulseOut[i]);
                    DataGrid_Axis.Rows[i].Cells[9].Value = SetCmbSelectedIndex(DataGrid_Axis.Rows[i].Cells[9], nEncorderInput[i]);
                    DataGrid_Axis.Rows[i].Cells[10].Value = SetCmbSelectedIndex(DataGrid_Axis.Rows[i].Cells[10], nInPosLvl[i]);
                    DataGrid_Axis.Rows[i].Cells[11].Value = SetCmbSelectedIndex(DataGrid_Axis.Rows[i].Cells[11], nArmLvl[i]);
                    DataGrid_Axis.Rows[i].Cells[12].Value = SetCmbSelectedIndex(DataGrid_Axis.Rows[i].Cells[12], nHomeLvl[i]);
                    DataGrid_Axis.Rows[i].Cells[13].Value = SetCmbSelectedIndex(DataGrid_Axis.Rows[i].Cells[13], nLimitLvl[i]);
                    DataGrid_Axis.Rows[i].Cells[14].Value = SetCmbSelectedIndex(DataGrid_Axis.Rows[i].Cells[14], nHomeMethod[i]);
                    DataGrid_Axis.Rows[i].Cells[15].Value = SetCmbSelectedIndex(DataGrid_Axis.Rows[i].Cells[15], nHomeDir[i]);
                    DataGrid_Axis.Rows[i].Cells[16].Value = SetCmbSelectedIndex(DataGrid_Axis.Rows[i].Cells[16], nServoLvl[i]);
                    DataGrid_Axis.Rows[i].Cells[17].Value = SetCmbSelectedIndex(DataGrid_Axis.Rows[i].Cells[17], (int)nHomeUseZP[i]);
                }
                return;
            }
            catch
            {
                gUtil.MsgBox("Motion Board Type Load Fail", 0, TitleType.MsgCaution, FormType.Normal, BtnType.OkOnly);
                return;
            }
        }
        private void DataGrid_Axis_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGrid_Axis.BeginEdit(true);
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

        private void btn_LoadDefault_Click(object sender, EventArgs e)
        {
            gUtil.MsgBox(string.Format("Reset default parameters to {0}? ", cob_MotionBoardType.Text), 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);

            if (!gMsg.MsgOk) return;

            SetDefaultParameter();
        }

        private void frmAxisSetting_FormClosed(object sender, FormClosedEventArgs e)
        {
            gFrm.AxisSetting = null;
        }
    }
}
