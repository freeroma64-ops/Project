using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data.OleDb;
using System.Runtime.InteropServices;
using System.Text;
using System.Drawing.Drawing2D;
using System.Collections.Generic;
using System.Linq;

namespace Macro
{
    public partial class frmError : Form
    {
        Label[] lbl_ErrorPos;
        int nErrorCode;
        public frmError()
        {
            InitializeComponent();

            lbl_ErrorPos = Array.ConvertAll((GetControlsByTypeAndName(this, typeof(Label), "lbl_ErrorPos_")), control => (Label)control);
            lbl_ErrorPos = lbl_ErrorPos.OrderBy(Label => extractNumber(Label.Name, "lbl_ErrorPos_")).ToArray();

            this.Size = new Size(761, 707);

            this.SetStyle(ControlStyles.DoubleBuffer, true);
            this.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            this.SetStyle(ControlStyles.UserPaint, true);

            SetDoubleBuffering(tab_Error, true);

            for (int i = 0; i < lbl_ErrorPos.Length; i++)
            {
                lbl_ErrorPos[i].Paint += new PaintEventHandler(lbl_Error_Paint);
            }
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
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000;
                return cp;
            }
        }
        public static void SetDoubleBuffering(System.Windows.Forms.Control control, bool value)
        {
            System.Reflection.PropertyInfo controlProperty = typeof(System.Windows.Forms.Control)
                .GetProperty("DoubleBuffered", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            controlProperty.SetValue(control, value, null);
        }


        private void frmError_Load(object sender, EventArgs e)
        {
            this.KeyPreview = true;

            if (gMC.FormLeft)
            {
                this.StartPosition = FormStartPosition.Manual;

                this.Left = 0 + gMC.AppWidth / 2 - (this.Width / 2);
                this.Top = gMC.AppHeight / 2 - (this.Height / 2) + 100;
            }
            else
            {
                this.Left = gMC.AppWidth + gMC.AppWidth / 2 - (this.Width / 2);
                this.Top = gMC.AppHeight / 2 - (this.Height / 2) + 100;
            }

            if (gMC.Language == eLanguage.English)
            {
                tabPage1.Text = "TOTAL";

                lbl_0.Text = "ERROR CODE";
                lbl_1.Text = "GRADE";
                lbl_2.Text = "TROUBLESHOOTING";
                lbl_3.Text = "ERROR MESSAGE";

                btn_Enter.Text = "VIEW";
                btn_Buzzer.Text = "BUZZER OFF";
                btn_Edit.Text = "EDIT";
                btn_Return.Text = "RETURN";
            }


            LoadError(gMC.ErrorCode);
            DisplayError(gMC.ErrorCode);
            this.BringToFront();
            this.KeyPreview = true;
        }

        private void btn_Edit_Click(object sender, EventArgs e)
        {
            if (gFrm.ErrorEdit != null)
            {
                gFrm.ErrorEdit.BringToFront();
                return;
            }

            gFrm.ErrorEdit = new frmErrorEdit();
            gFrm.ErrorEdit.Show();
        }

        private void btn_Return_Click(object sender, EventArgs e)
        {
            gFrm.Error = null;
            gFrm.Main.KeyPreview = true;
            gOP.SetReset();

            this.Close();
        }

        private void btn_Buzzer_Click(object sender, EventArgs e)
        {
            gMC.IgnoreBuzzer = true;
            gIO.O_TowerBuzzer = false;
        }

        private void btn_Enter_Click(object sender, EventArgs e)
        {
            LoadError(ushort.Parse(txt_ErrCode.Text));
            DisplayError(ushort.Parse(txt_ErrCode.Text));
        }

        private void frmError_KeyDown(object sender, KeyEventArgs e)
        {

        }
        public void LoadError(int mCode)
        {
            OleDbDataReader mydata;

            try
            {
                string sql = gMC.Language == eLanguage.Korean ? "SELECT * FROM ErrorList" + " Where ID = " + mCode + "" : "SELECT * FROM ErrorList_Eng" + " Where ID = " + mCode + "";

                OleDbCommand adoError = new OleDbCommand(sql);

                adoError.Connection = gMC.adoConn;
                mydata = adoError.ExecuteReader();
                txt_ErrCode.Text = mCode.ToString();

                while (mydata.Read())
                {
                    string mLoadData = mydata.GetValue(1).ToString();

                    if (int.Parse(mLoadData) == 1)
                    {
                        lbl_ErrLevel.Text = "MESSAGE";
                    }
                    else if (int.Parse(mLoadData) == 2)
                    {
                        lbl_ErrLevel.Text = "ERROR";
                    }

                    lbl_ErrName.Text = mydata.GetValue(2).ToString();
                    lbl_ErrTrouble1.Text = mydata.GetValue(3).ToString();
                    lbl_ErrTrouble2.Text = mydata.GetValue(4).ToString();
                }
            }
            catch
            {
            }

        }

        public void DisplayError(int iCode) 
        {
            timer1.Enabled = true;
            nErrorCode = iCode;

            for (int i = 0; i < lbl_ErrorPos.Length; i++)
            {
                lbl_ErrorPos[i].Visible = false;
                lbl_ErrorPos[i].Text = string.Empty;
            }

            tab_Error.SelectedIndex = 0;
            
        }
        private void pan_Error_Paint(object sender, PaintEventArgs e)
        {
            Panel m_sender = (Panel)sender;
            
            e.Graphics.DrawRectangle(new Pen(Color.Red, 3), 1, 1, m_sender.Width - 5, m_sender.Height - 5);
        }
        private void lbl_Error_Paint(object sender, PaintEventArgs e)
        {
            Label m_sender = (Label)sender;

            e.Graphics.DrawRectangle(new Pen(Color.Red, 3), 1, 1, m_sender.Width - 5, m_sender.Height - 5);
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (nErrorCode > lbl_ErrorPos.Length) return;

            lbl_ErrorPos[nErrorCode].Visible = !lbl_ErrorPos[nErrorCode].Visible;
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

        private void frmError_FormClosed(object sender, FormClosedEventArgs e)
        {
            gFrm.Error = null;
            gFrm.Main.KeyPreview = true;
        }

        private void lbl_ErrorPos_26_Click(object sender, EventArgs e)
        {

        }

        private void lbl_ErrorPos_25_Click(object sender, EventArgs e)
        {

        }
    }
}
