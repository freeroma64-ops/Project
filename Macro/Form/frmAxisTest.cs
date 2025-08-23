using System;
using System.Drawing;
using System.Windows.Forms;

using System.Threading;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Diagnostics;
namespace Macro
{
    public partial class frmAxisTest : Form
    {
        static Thread m_Thread;
        static Stopwatch nTime = new Stopwatch();
        static int nMaxAxis = gAxis.m_nMaxAxis + 1;
        static int[] nRepeatStep = new int[nMaxAxis];
        static bool[] bRepeatRun = new bool[nMaxAxis];
        static int[] nHomeStep = new int[nMaxAxis];
        static bool[] bHomeRun = new bool[nMaxAxis];
        static bool[] bServoOn = new bool[nMaxAxis];
        static bool[] bAlarmReset = new bool[nMaxAxis];
        static bool[] bNLimit = new bool[nMaxAxis];
        static bool[] bPLimit = new bool[nMaxAxis];
        static bool[] bHome = new bool[nMaxAxis];
        static bool[] bAlarm = new bool[nMaxAxis];
        static bool[] bInPos = new bool[nMaxAxis];
        static bool[] bDriving = new bool[nMaxAxis];
        static double[] dCPos = new double[nMaxAxis];
        static double[] dAPos = new double[nMaxAxis];
        static double[] dMoveP1Pos = new double[nMaxAxis];
        static double[] dMoveP2Pos = new double[nMaxAxis];
        static double[] dMoveVel = new double[nMaxAxis];
        static double[] dMoveAcl = new double[nMaxAxis];
        static long[] nRepeatDelay = new long[nMaxAxis];
        static bool[] bJogMoving = new bool[nMaxAxis];

        public frmAxisTest()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            DoubleBuffered = true;
            //Set Double buffering on the Grid using reflection and the bindingflags enum.
            typeof(DataGridView).InvokeMember("DoubleBuffered", BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty, null, DataGrid_Axis, new object[] { true });
        }

        private void btn_Return_Click(object sender, EventArgs e)
        {
            try
            {
                if (m_Thread.IsAlive)
                    m_Thread.Abort();
            }
            catch
            {

            }

            gAxis.AllStop();
            this.Close();
            gFrm.AxisTest = null;
        }

        private void frmAxisTest_Load(object sender, EventArgs e)
        {
            this.KeyPreview = true;

            string[] sAxisName = gAxis.m_sAxisName;

            try
            {
                DataGrid_Axis.Refresh();
                DataGrid_Axis.Columns.Clear();
                DataGrid_Axis.ColumnHeadersHeight = 90;
                for (int i = 0; i < gAxis.m_nMaxAxis; i++)
                {
                    string sTemp = sAxisName[i] == null ? "" : sAxisName[i];
                    string sName = string.Empty;
                    int nMaxLength = 6;
                    if (sTemp.Length > nMaxLength)
                    {
                        while (sTemp.Length > nMaxLength)
                        {
                            sName += sTemp.Substring(0, nMaxLength) + Environment.NewLine;
                            sTemp = sTemp.Substring(nMaxLength, sTemp.Length - nMaxLength);
                        }
                        sName += sTemp.Substring(0, sTemp.Length);
                    }
                    else
                    {
                        sName = sTemp;
                    }

                    DataGrid_Axis.Columns.Add((i + 1).ToString(), i.ToString() + Environment.NewLine + sName);

                    DataGrid_Axis.Columns[i].SortMode = DataGridViewColumnSortMode.NotSortable;
                    DataGrid_Axis.Columns[i].Width = 80;

                    dMoveVel[i] = 10;
                }

                DataGrid_Axis.RowCount = 22;
                DataGrid_Axis.Rows[0].HeaderCell.Value = "C Pos";
                DataGrid_Axis.Rows[1].HeaderCell.Value = "E Pos";
                DataGrid_Axis.Rows[2].HeaderCell.Value = "- Limit";
                DataGrid_Axis.Rows[3].HeaderCell.Value = "Home";
                DataGrid_Axis.Rows[4].HeaderCell.Value = "+ Limit";
                DataGrid_Axis.Rows[5].HeaderCell.Value = "Alarm";
                DataGrid_Axis.Rows[6].HeaderCell.Value = "In Position";
                DataGrid_Axis.Rows[7].HeaderCell.Value = "Driving";
                DataGrid_Axis.Rows[8].HeaderCell.Value = "Pos.Reset";
                DataGrid_Axis.Rows[9].HeaderCell.Value = "Servo On";
                DataGrid_Axis.Rows[10].HeaderCell.Value = "Alarm Reset";
                DataGrid_Axis.Rows[11].HeaderCell.Value = "- Jog";
                DataGrid_Axis.Rows[12].HeaderCell.Value = "+ Jog";
                DataGrid_Axis.Rows[13].HeaderCell.Value = "P1";
                DataGrid_Axis.Rows[14].HeaderCell.Value = "P2";
                DataGrid_Axis.Rows[15].HeaderCell.Value = "Speed";
                DataGrid_Axis.Rows[16].HeaderCell.Value = "Accel";
                DataGrid_Axis.Rows[17].HeaderCell.Value = "Move P1";
                DataGrid_Axis.Rows[18].HeaderCell.Value = "Move P2";
                DataGrid_Axis.Rows[19].HeaderCell.Value = "Repeat Delay";
                DataGrid_Axis.Rows[20].HeaderCell.Value = "Repeat P1,2";
                DataGrid_Axis.Rows[21].HeaderCell.Value = "Home";

                DataGrid_Axis.Rows[0].ReadOnly = true;
                DataGrid_Axis.Rows[1].ReadOnly = true;
                DataGrid_Axis.Rows[2].ReadOnly = true;
                DataGrid_Axis.Rows[3].ReadOnly = true;
                DataGrid_Axis.Rows[4].ReadOnly = true;
                DataGrid_Axis.Rows[5].ReadOnly = true;
                DataGrid_Axis.Rows[6].ReadOnly = true;
                DataGrid_Axis.Rows[7].ReadOnly = true;

                DataGrid_Axis.RowHeadersWidth = 150;

                for (int i = 0; i < gAxis.m_nMaxAxis; i++)
                {
                    DataGrid_Axis.Rows[8].Cells[i] = new DataGridViewButtonCell();
                    DataGrid_Axis.Rows[8].Cells[i].Value = "Pos.Reset";
                    DataGrid_Axis.Rows[9].Cells[i] = new DataGridViewButtonCell();
                    DataGrid_Axis.Rows[9].Cells[i].Value = "On";
                    DataGrid_Axis.Rows[10].Cells[i] = new DataGridViewButtonCell();
                    DataGrid_Axis.Rows[10].Cells[i].Value = "On";
                    DataGrid_Axis.Rows[11].Cells[i] = new DataGridViewButtonCell();
                    DataGrid_Axis.Rows[11].Cells[i].Value = "- Jog";
                    DataGrid_Axis.Rows[12].Cells[i] = new DataGridViewButtonCell();
                    DataGrid_Axis.Rows[12].Cells[i].Value = "+ Jog";
                    DataGrid_Axis.Rows[13].Cells[i].Value = "0";
                    DataGrid_Axis.Rows[14].Cells[i].Value = "0";
                    DataGrid_Axis.Rows[15].Cells[i].Value = "10";
                    DataGrid_Axis.Rows[16].Cells[i].Value = "200";
                    DataGrid_Axis.Rows[17].Cells[i] = new DataGridViewButtonCell();
                    DataGrid_Axis.Rows[17].Cells[i].Value = "Move";
                    DataGrid_Axis.Rows[18].Cells[i] = new DataGridViewButtonCell();
                    DataGrid_Axis.Rows[18].Cells[i].Value = "Move";
                    DataGrid_Axis.Rows[19].Cells[i].Value = "100";
                    DataGrid_Axis.Rows[20].Cells[i] = new DataGridViewButtonCell();
                    DataGrid_Axis.Rows[20].Cells[i].Value = "Repeat";
                    DataGrid_Axis.Rows[21].Cells[i] = new DataGridViewButtonCell();
                    DataGrid_Axis.Rows[21].Cells[i].Value = "Home";
                }

                for (int i = 0; i < DataGrid_Axis.RowCount; i++)
                {
                    DataGrid_Axis.Rows[i].Height = 25;
                }

                DataGrid_Axis.ClearSelection();
            }
            catch
            {

            }

            Timer_Scan.Enabled = true;
            m_Thread = new Thread(new ThreadStart(ScanStatus));
            m_Thread.Start();
        }

        private void frmAxisTest_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                try
                {
                    if (m_Thread.IsAlive)
                        m_Thread.Abort();
                }
                catch
                {

                }
                gAxis.AllStop();
                this.Close();
                gFrm.AxisTest = null;
            }
        }

        private static void ScanStatus()
        {
            while (true)
            {
                for (int i = 0; i < gAxis.m_nMaxAxis; i++)
                {
                    bServoOn[i] = gAxis.GetServoOn(i);
                    bAlarmReset[i] = gAxis.GetAlarmClear(i);
                    bNLimit[i] = gAxis.GetNLimit(i);
                    bPLimit[i] = gAxis.GetPLimit(i);
                    bAlarm[i] = gAxis.GetAlarm(i);
                    bHome[i] = gAxis.GetHome(i);
                    bInPos[i] = gAxis.GetInPosition(i);
                    bDriving[i] = gAxis.MotionDone(i) == 1 ? true : false;
                    dCPos[i] = gAxis.GetCPos(i);
                    dAPos[i] = gAxis.GetAPos(i);

                    Thread.Sleep(1);
                }
            }
        }

        public void RepeatMove(int nAxis)
        {
            if (!bRepeatRun[nAxis]) return;

            switch (nRepeatStep[nAxis])
            {
                case 0:
                    try
                    {
                        gAxis.MoveAbs(nAxis, dMoveP1Pos[nAxis], dMoveVel[nAxis], dMoveAcl[nAxis]);
                    }
                    catch
                    {

                    }
                    break;

                case 1:
                    switch (gAxis.MotionDone(nAxis))
                    {
                        case 0:
                            break;

                        case 1:
                            return;

                        case 2:
                            bRepeatRun[nAxis] = false;
                            return;
                    }
                    break;

                case 2:
                    nTime.Restart();
                    break;

                case 3:
                    if (nTime.ElapsedMilliseconds < nRepeatDelay[nAxis]) return;
                    break;

                case 4:
                    try
                    {
                        gAxis.MoveAbs(nAxis, dMoveP2Pos[nAxis], dMoveVel[nAxis], dMoveAcl[nAxis]);
                    }
                    catch
                    {

                    }
                    break;

                case 5:
                    switch (gAxis.MotionDone(nAxis))
                    {
                        case 0:
                            break;
                        case 1:
                            return;

                        case 2:
                            bRepeatRun[nAxis] = false;
                            return;
                    }
                    break;

                case 6:
                    nTime.Restart();
                    break;

                case 7:
                    if (nTime.ElapsedMilliseconds < nRepeatDelay[nAxis]) return;
                    break;

                case 10:
                    nRepeatStep[nAxis] = 0;
                    return;
            }

            nRepeatStep[nAxis]++;
        }


        public void Home(int nAxis)
        {
            if (!bHomeRun[nAxis]) return;

            switch (nHomeStep[nAxis])
            {
                case 0:
                    if (gAxis.MotionDone(nAxis) == 2)
                    {
                        bHomeRun[nAxis] = false;
                        MessageBox.Show("Axis Error Signal Checked");
                        return;
                    }
                    break;

                case 1:
                    gAxis.m_nHomeStep[nAxis] = 0;
                    gAxis.m_bHome[nAxis] = false;
                    break;

                case 2:
                    gAxis.Home(nAxis);
                    break;

                case 3:
                    if (!gAxis.m_bHome[nAxis])
                    {
                        if (gAxis.MotionDone(nAxis) == 2)
                        {
                            bHomeRun[nAxis] = false;
                            MessageBox.Show("Axis Error Signal Checked");
                            return;
                        }
                        else
                        {
                            nHomeStep[nAxis]--;
                            return;
                        }
                    }
                    break;

                case 4:
                    nHomeStep[nAxis] = 0;
                    bHomeRun[nAxis] = false;
                    return;
            }

            nHomeStep[nAxis]++;
        }

        private void DataGrid_Axis_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                int nRow;
                int nCell;

                nRow = e.RowIndex;
                nCell = e.ColumnIndex;

                if (nRow < 8)
                {
                    DataGrid_Axis.ClearSelection();
                    return;
                }
                if (nRow != 11 && nRow != 12)
                {
                    return;
                }
                if (nRow == 11) //N Jog
                {
                    gAxis.Jog(nCell, (int)MOVE_DIR.N, dMoveVel[nCell], dMoveAcl[nCell]);
                }
                else if (nRow == 12) //P Jog
                {
                    gAxis.Jog(nCell, (int)MOVE_DIR.P, dMoveVel[nCell], dMoveAcl[nCell]);
                }
                bJogMoving[nCell] = true;
            }
            catch
            {

            }
        }

        private void DataGrid_Axis_CellMouseUp(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                int nRow;
                int nCell;

                nRow = int.Parse(e.RowIndex.ToString());
                nCell = int.Parse(e.ColumnIndex.ToString());

                if (nRow < 8)
                {
                    DataGrid_Axis.ClearSelection();
                    return;
                }
                if (nRow != 11 && nRow != 12)
                {
                    return;
                }
                bJogMoving[nCell] = false;
                gAxis.Stop(nCell);
            }
            catch
            {

            }
        }

        private void btn_AllStop_Click(object sender, EventArgs e)
        {
            bRepeatRun = new bool[nMaxAxis];
            bHomeRun = new bool[nMaxAxis];
            gAxis.AllStop();
        }

        private void btn_AllServoOn_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < gAxis.m_nMaxAxis; i++)
            {
                gAxis.ServoOn(i, true);
            }
        }

        private void btn_AllAlarmReset_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < gAxis.m_nMaxAxis; i++)
            {
                gAxis.AlarmClear(i, true);
            }

            Thread.Sleep(500);

            for (int i = 0; i < gAxis.m_nMaxAxis; i++)
            {
                gAxis.AlarmClear(i, false);
            }
        }

        private void Timer_Scan_Tick(object sender, EventArgs e)
        {
            if (gMC.BoardFail) return;

            for (int i = 0; i < gAxis.m_nMaxAxis; i++)
            {
                DataGrid_Axis.Rows[0].Cells[i].Value = Convert.ToString(dCPos[i]);
                DataGrid_Axis.Rows[1].Cells[i].Value = Convert.ToString(dAPos[i]);
                DataGrid_Axis.Rows[2].Cells[i].Style.BackColor = (bNLimit[i] ? Color.Red : Color.White);
                DataGrid_Axis.Rows[3].Cells[i].Style.BackColor = (bHome[i] ? Color.Lime : Color.White);
                DataGrid_Axis.Rows[4].Cells[i].Style.BackColor = (bPLimit[i] ? Color.Red : Color.White);
                DataGrid_Axis.Rows[5].Cells[i].Style.BackColor = (bAlarm[i] ? Color.Red : Color.White);
                DataGrid_Axis.Rows[6].Cells[i].Style.BackColor = (bInPos[i] ? Color.Lime : Color.White);
                DataGrid_Axis.Rows[7].Cells[i].Style.BackColor = (bDriving[i] ? Color.Lime : Color.White);
                DataGrid_Axis.Rows[9].Cells[i].Value = (bServoOn[i] ? "Servo On" : "Servo Off");
                DataGrid_Axis.Rows[9].Cells[i].Style.BackColor = (bServoOn[i] ? Color.Lime : Color.White);
                DataGrid_Axis.Rows[10].Cells[i].Value = (bAlarmReset[i] ? "Reset On" : "Reset Off");
                DataGrid_Axis.Rows[10].Cells[i].Style.BackColor = (bAlarmReset[i] ? Color.Lime : Color.White);
                DataGrid_Axis.Rows[20].Cells[i].Value = (bRepeatRun[i] ? "Repeat On" : "Repeat Off");
                DataGrid_Axis.Rows[20].Cells[i].Style.BackColor = (bRepeatRun[i] ? Color.Lime : Color.White);

                RepeatMove(i);
                Home(i);
            }
        }

        private void DataGrid_Axis_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            try
            {
                if (DataGrid_Axis.IsCurrentCellDirty)
                {
                    DataGrid_Axis.CommitEdit(DataGridViewDataErrorContexts.Commit);
                }
            }
            catch
            {

            }
        }

        private void DataGrid_Axis_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                int nRow;
                int nCell;

                nRow = e.RowIndex;
                nCell = e.ColumnIndex;

                if (nRow == 13)
                {
                    dMoveP1Pos[nCell] = Convert.ToDouble(DataGrid_Axis.Rows[nRow].Cells[nCell].Value == null ? 0 : DataGrid_Axis.Rows[nRow].Cells[nCell].Value);
                }
                else if (nRow == 14)
                {
                    dMoveP2Pos[nCell] = Convert.ToDouble(DataGrid_Axis.Rows[nRow].Cells[nCell].Value == null ? 0 : DataGrid_Axis.Rows[nRow].Cells[nCell].Value);
                }
                else if (nRow == 15)
                {
                    dMoveVel[nCell] = Convert.ToDouble(DataGrid_Axis.Rows[nRow].Cells[nCell].Value == null ? 0 : DataGrid_Axis.Rows[nRow].Cells[nCell].Value);
                }
                else if (nRow == 16)
                {
                    dMoveAcl[nCell] = Convert.ToDouble(DataGrid_Axis.Rows[nRow].Cells[nCell].Value == null ? 0 : DataGrid_Axis.Rows[nRow].Cells[nCell].Value);
                }
                else if (nRow == 19)
                {
                    nRepeatDelay[nCell] = Convert.ToInt64(DataGrid_Axis.Rows[nRow].Cells[nCell].Value == null ? 0 : DataGrid_Axis.Rows[nRow].Cells[nCell].Value);
                }
                DataGrid_Axis.Invalidate();
            }
            catch
            {

            }
        }


        private void DataGrid_Axis_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                int nRow;
                int nCell;

                nRow = e.RowIndex;
                nCell = e.ColumnIndex;

                if (nRow < 8)
                {
                    DataGrid_Axis.ClearSelection();
                    return;
                }
                if ((nRow >= 11 && nRow <= 16) || nRow == 19) return;

                if (nRow == 8) // Pos. Reset
                {
                    gAxis.PositionReset(nCell);
                }
                else if (nRow == 9)  // Servo On
                {
                    gAxis.ServoOn(nCell, gAxis.GetServoOn(nCell) ? false : true);
                }
                else if (nRow == 10) // Alarm Reset
                {
                    gAxis.AlarmClear(nCell, gAxis.GetAlarmClear(nCell) ? false : true);
                }
                else if (nRow == 17) // Move P1
                {
                    gAxis.MoveAbs(nCell, dMoveP1Pos[nCell], dMoveVel[nCell], dMoveAcl[nCell]);
                }
                else if (nRow == 18) // Move P2
                {
                    gAxis.MoveAbs(nCell, dMoveP2Pos[nCell], dMoveVel[nCell], dMoveAcl[nCell]);
                }
                else if (nRow == 20) // Repeat P1,2
                {
                    bRepeatRun[nCell] = (bRepeatRun[nCell] ? false : true);
                }
                else if (nRow == 21) // Home
                {
                    if (bHomeRun[nCell]) return;

                    if (MessageBox.Show(string.Format("{0} Axis Origin?", DataGrid_Axis.Columns[nCell].HeaderCell.Value), "[Caution]", MessageBoxButtons.YesNo) == DialogResult.Yes)
                    {
                        gAxis.AllStop();

                        bRepeatRun = new bool[nMaxAxis];
                        bHomeRun = new bool[nMaxAxis];
                        nHomeStep = new int[nMaxAxis];
                        bHomeRun[nCell] = true;
                    }
                }
            }
            catch
            {

            }
        }

        private void DataGrid_Axis_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
        {
            for (int i = 0; i < gAxis.m_nMaxAxis; i++)
            {
                if (bJogMoving[i])
                {
                    gAxis.Stop(i);
                    bJogMoving[i] = false;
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

        private void frmAxisTest_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                if (m_Thread.IsAlive)
                    m_Thread.Abort();
            }
            catch
            {

            }

            gAxis.AllStop();
            gFrm.AxisTest = null;
        }
    }
}
