using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Macro
{

    public partial class frmKeypad : Form
    {
        Button[] btn_Key;
        bool bFirst;
        bool bError;
        public double minValue;
        public double maxValue;
        public string msValue;

        public frmKeypad()
        {
            InitializeComponent();
            btn_Key = new Button[] {btn_0, btn_1, btn_2, btn_3, btn_4,btn_5, btn_6, btn_7, btn_8, btn_9,
                                     btn_10, btn_11, btn_12, btn_13, btn_14};
        }

        private void frmKeypad_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }

        private void frmKeypad_Load(object sender, EventArgs e)
        {
            //if (gMC.FormLeft)
            //{
            //    this.StartPosition = FormStartPosition.Manual;

            //    this.Left = gMC.MainWidth - (this.Width / 2);
            //    this.Top = gMC.MainHeight / 2 - (this.Height / 2);
            //}
            //else
            //{
            //    this.Left = gMC.MainWidth + gMC.MainWidth / 2 - (this.Width / 2);
            //    this.Top = gMC.MainHeight / 2 - (this.Height / 2);
            //}

            this.KeyPreview = true;

            txt_Key.Text = msValue;
            txt_Key.SelectAll();
        }
        
        private void btn_Click(object sender, EventArgs e)
        {
            try
            {
                Button mBtn = (Button)sender;
                string sBtnName= mBtn.Name.ToString();
                int Index = Convert.ToInt32(sBtnName.Substring(4, sBtnName.Length - 4));
            
                if (!bFirst && btn_Key[Index].Text != "ENT")
                {
                    txt_Key.Text = "";
                    txt_Key.ForeColor = Color.Blue;
                    bFirst = true;
                }

                if (bError)
                {
                    txt_Key.Text = "";
                }

                bError = false;

                if (btn_Key[Index].Text == "ESC")
                {
                    bFirst = false;
                    this.Close();
                }
                else if (btn_Key[Index].Text == "ENT")
                {
                    if (double.Parse(txt_Key.Text) > maxValue || double.Parse(txt_Key.Text) < minValue)
                    {
                        txt_Key.Text = "Out of Range";
                        bError = true;
                        return;
                    }

                    msValue = txt_Key.Text;
                    bFirst = false;
                    this.Close();
                }
                else if (btn_Key[Index].Text == "CLR")
                {
                    txt_Key.Text = "";
                }
                else if (btn_Key[Index].Text == "+/-")
                {
                    if (txt_Key.Text.IndexOf("-") + 1 <= 0)
                    {
                        txt_Key.Text = ("-" + txt_Key.Text);
                    }
                    else if (txt_Key.Text.Length > 0)
                    {
                        txt_Key.Text = txt_Key.Text.Substring(txt_Key.Text.Length - (txt_Key.Text.Length - 1));
                    }
                }
                else if (btn_Key[Index].Text == ".")
                {
                    if (txt_Key.Text == "")
                    {
                        txt_Key.Text = "0.";
                        return;
                    }

                    if (txt_Key.Text.IndexOf(".") + 1 == 0)
                    {
                        txt_Key.Text = (txt_Key.Text + btn_Key[Index].Text);
                    }
                }
                else
                {
                    if (txt_Key.Text == "0" && (txt_Key.Text.IndexOf(".") + 1 == 0))
                    {
                        return;
                    }

                    txt_Key.Text = (txt_Key.Text + btn_Key[Index].Text);
                }
            }
            catch
            {
                txt_Key.Text = "";
                txt_Key.Focus();
            }

        }

        private void txt_Key_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    if (double.Parse(txt_Key.Text) > maxValue || double.Parse(txt_Key.Text) < minValue)
                    {
                        txt_Key.Text = "Out of Range";
                        bError = true;
                        return;
                    }

                    msValue = txt_Key.Text;
                    bFirst = false;
                    this.Close();
                }
            }
            catch
            {
                txt_Key.Text = "Incorrect Number";
                bError = true;
                return;
            }
        }

        private void txt_Key_Click(object sender, EventArgs e)
        {
            txt_Key.Text = "";
        }
    }
}
