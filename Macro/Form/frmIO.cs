using System;
using System.Data.OleDb;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
namespace Macro
{
    public partial class frmIO : Form
    {
        public frmIO()
        {
            InitializeComponent();

            Tab_Input.DrawMode = TabDrawMode.OwnerDrawFixed;
            Tab_Output.DrawMode = TabDrawMode.OwnerDrawFixed;
        }

        private void btn_Return_Click(object sender, EventArgs e)
        {
            gData.SaveHMErrorLOG(eHMErrorEvent.MAIN);
            this.Close();

            gMC.Window = WindowID.ID_MAIN;
            gFrm.Main.KeyPreview = true;
            Timer_Scan.Enabled = false;
        }

        private void btn_Edit_Click(object sender, EventArgs e)
        {
            try
            {
                if (gFrm.IOEdit != null)
                {
                    gFrm.IOEdit.BringToFront();
                    return;
                }

                gFrm.IOEdit = new frmIOEdit();
                gFrm.IOEdit.Show();
            }
            catch
            {

            }
        }

        private void btn_Test_Click(object sender, EventArgs e)
        {
            frmIOTest form = new frmIOTest();
            form.Show();
        }

        private void frmIO_Load(object sender, EventArgs e)
        {
            this.KeyPreview = true;
            gMC.Window = WindowID.ID_IO;
            btn_Test.Visible = (gMC.WorkLevel > 0 ? true : false);

            LoadInputName();
            LoadOutputName();

            Timer_Scan.Enabled = true;

            if (gMC.Language == eLanguage.English)
            {
                btn_Edit.Text = "EDIT";
                btn_Test.Text = "IO REPEAT";
                btn_Return.Text = "RETURN";
            }
        }

        private void frmIO_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
                gFrm.Main.KeyPreview = true;
                Timer_Scan.Enabled = false;
                gMC.Window = WindowID.ID_MAIN;
            }
        }

        public void LoadInputName()
        {
            OleDbDataReader mydata;

            In_DataView.Columns.Clear();
            In_DataView.Columns.Add("", "");
            In_DataView.Columns.Add("", "");
            In_DataView.Columns.Add("", "");
            In_DataView.Columns.Add("", "");

            In_DataView.Columns[0].Width = 25;
            In_DataView.Columns[1].Width = 283;
            In_DataView.Columns[2].Width = 25;
            In_DataView.Columns[3].Width = 283;

            string sql = gMC.Language == eLanguage.Korean ? ("SELECT * FROM IO_Input" + " ORDER BY ID") : ("SELECT * FROM IO_Input_Eng" + " ORDER BY ID");

            OleDbCommand adoError = new OleDbCommand(sql);
            adoError.Connection = gMC.adoConn;

            mydata = adoError.ExecuteReader();

            int nMaxRow = gIO.m_nMaxInput / 2;
            int nRow = 0;
            int nCell = 1;
            int nReadCnt = 0;

            for (int i = 0; i < (nMaxRow - 1); i++)
            {
                In_DataView.Rows.Add();
            }

            while (mydata.Read())
            {
                if (nReadCnt >= gIO.m_nMaxInput) break;

                if (nRow >= nMaxRow)
                {
                    nRow = 0;
                    nCell += 2;
                }

                In_DataView.Rows[nRow].Height = 30;
                In_DataView.Rows[nRow].Cells[nCell].Value = (mydata.GetValue(1) + (" - " + mydata.GetValue(2)));

                nRow += 1;
                nReadCnt += 1;
            }

            In_DataView.DefaultCellStyle.Font = new Font("Segoe UI", 9.75F);
        }

        public void LoadOutputName()
        {
            OleDbDataReader mydata;

            Out_DataView_0.Columns.Clear();
            Out_DataView_0.Columns.Add("", "");
            Out_DataView_0.Columns.Add("", "");
            Out_DataView_0.Columns.Add("", "");
            Out_DataView_0.Columns.Add("", "");

            Out_DataView_0.Columns[0].Width = 25;
            Out_DataView_0.Columns[1].Width = 283;
            Out_DataView_0.Columns[2].Width = 25;
            Out_DataView_0.Columns[3].Width = 283;

            string sql = gMC.Language == eLanguage.Korean ? ("SELECT * FROM IO_Output" + " ORDER BY ID") : ("SELECT * FROM IO_Output_Eng" + " ORDER BY ID");

            OleDbCommand adoError = new OleDbCommand(sql);
            adoError.Connection = gMC.adoConn;

            mydata = adoError.ExecuteReader();

            int nMaxRow = gIO.m_nMaxOutput / 2;
            int nRow = 0;
            int nCell = 1;
            int nReadCnt = 0;

            for (int i = 0; i < (nMaxRow - 1); i++)
            {
                Out_DataView_0.Rows.Add();
            }

            while (mydata.Read())
            {
                if (nReadCnt >= gIO.m_nMaxOutput) break;

                if (nRow >= nMaxRow)
                {
                    nRow = 0;
                    nCell += 2;
                }
                Out_DataView_0.Rows[nRow].Height = 30;
                Out_DataView_0.Rows[nRow].Cells[nCell].Value = (mydata.GetValue(1) + (" - " + mydata.GetValue(2)));

                nRow += 1;
                nReadCnt += 1;
            }

            Out_DataView_0.DefaultCellStyle.Font = new Font("Segoe UI", 9.75F);
        }

        private void Out_DataView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                int nRow = e.RowIndex;
                int nCell = e.ColumnIndex;
                if (nCell % 2 == 0) return;

                int nPortNo = (int)Math.Truncate((double)nCell / 3) * (gIO.m_nMaxOutput / 2) + nRow;

                gIO.OutPort(nPortNo, gIO.GetOutPort(nPortNo) ? false : true);
            }
            catch
            {

            }
        }

        private void btn_Refresh_Click(object sender, EventArgs e)
        {
            LoadInputName();
            LoadOutputName();
        }

        private void Timer_Scan_Tick(object sender, EventArgs e)
        {
            int nMaxRow;
            int nRow;
            int nCol;

            try
            {
                nMaxRow = gIO.m_nMaxInput / 2;
                nRow = 0;
                nCol = 0;

                for (ushort i = 0; i < gIO.m_nMaxInput; i++)
                {
                    if (nRow >= nMaxRow)
                    {
                        nRow = 0;
                        nCol = nCol + 2;
                    }

                    In_DataView.Rows[nRow].Cells[nCol].Style.BackColor = gIO.GetInPort(i) ? Color.Lime : Color.White;
                    In_DataView.Rows[nRow].Cells[nCol].Style.SelectionBackColor = In_DataView.Rows[nRow].Cells[nCol].Style.BackColor;

                    nRow = nRow + 1;
                }

                nMaxRow = gIO.m_nMaxOutput / 2;
                nRow = 0;
                nCol = 0;

                for (ushort i = 0; i < gIO.m_nMaxOutput; i++)
                {
                    if (nRow >= nMaxRow)
                    {
                        nRow = 0;
                        nCol = nCol + 2;
                    }

                    Out_DataView_0.Rows[nRow].Cells[nCol].Style.BackColor = gIO.GetOutPort(i) ? Color.Lime : Color.White;
                    Out_DataView_0.Rows[nRow].Cells[nCol].Style.SelectionBackColor = Out_DataView_0.Rows[nRow].Cells[nCol].Style.BackColor;
                    nRow = nRow + 1;
                }
            }
            catch
            {

            }

        }

        private void Panel_Paint(object sender, PaintEventArgs e)
        {
            Color startColor = Color.FromArgb(0, 0, 0);
            Color middleColor = Color.Gray;
            Color endColor = Color.FromArgb(0, 0, 0);

            Panel m_sender = (Panel)sender;
            Rectangle rect = new Rectangle(0, 0, m_sender.Width, m_sender.Height);

            LinearGradientBrush br = new LinearGradientBrush(rect
                , Color.Black, Color.Black, 0, false);

            ColorBlend cb = new ColorBlend();
            cb.Positions = new[] { 0, 1 / 2f, 1 };
            cb.Colors = new[] { startColor, middleColor, endColor };
            br.InterpolationColors = cb;

            //br.RotateTransform(45);

            e.Graphics.FillRectangle(br, rect);
            e.Graphics.DrawRectangle(new Pen(Color.White, 2), 0, 0, m_sender.Width - 2, m_sender.Height - 2);
        }

        private void TabControl_DrawItem(object sender, DrawItemEventArgs e)
        {
            Font fntTab;
            Brush bshBack;
            Brush bshFore;

            TabControl m_tabControl = (TabControl)sender;

            Rectangle rct = this.ClientRectangle;
            if (e.Index == m_tabControl.SelectedIndex)
            {
                fntTab = new Font(e.Font, FontStyle.Bold);
                bshBack = new LinearGradientBrush(e.Bounds, Color.DodgerBlue, Color.RoyalBlue, LinearGradientMode.Horizontal);
                //bshBack = new LinearGradientBrush(e.Bounds, Color.Lime, Color.Black, LinearGradientMode.Horizontal);
                bshFore = Brushes.White;
            }
            else
            {
                fntTab = e.Font;
                bshBack = new SolidBrush(Color.FromArgb(64, 64, 64));
                bshFore = new SolidBrush(Color.White);
            }

            string tabName = m_tabControl.TabPages[e.Index].Text;
            StringFormat sftTab = new StringFormat();
            sftTab.Alignment = StringAlignment.Center;
            sftTab.LineAlignment = StringAlignment.Center;

            Rectangle recTab = e.Bounds;

            if (e.Index == m_tabControl.SelectedIndex)
                e.Graphics.FillRectangle(bshBack, recTab);
            else
                e.Graphics.FillRectangle(bshBack, recTab.X - 2, recTab.Y - 2, recTab.Width + 4, recTab.Height + 4);

            SolidBrush sb = new SolidBrush(Color.FromArgb(64, 64, 64));

            if (m_tabControl.SelectedIndex > 0)
                e.Graphics.FillRectangle(sb, 0, 0, 2, m_tabControl.ItemSize.Height + 4);

            e.Graphics.DrawString(tabName, fntTab, bshFore, recTab, sftTab);

            Rectangle LastTabRect = m_tabControl.GetTabRect(m_tabControl.TabPages.Count - 1);
            Rectangle background = new Rectangle();
            background.Location = new Point(LastTabRect.Right, 0);
            background.Size = new Size(m_tabControl.Right - background.Left, LastTabRect.Height + 1);

            e.Graphics.FillRectangle(sb, background);

            sb.Dispose();
            sftTab.Dispose();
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
}
