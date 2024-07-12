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
    public partial class frmKeyboard : Form
    {
        Button[] btnKey;
        Button[] btnCtr;
        public string msValue;
        public bool mPasswordChr;

        public frmKeyboard()
        {
            InitializeComponent();

            btnKey = new Button[] {btnKey_00, btnKey_01, btnKey_02, btnKey_03, btnKey_04,btnKey_05, btnKey_06, btnKey_07, btnKey_08, btnKey_09,
                                     btnKey_10, btnKey_11, btnKey_12, btnKey_13, btnKey_14,btnKey_15, btnKey_16, btnKey_17, btnKey_18, btnKey_19,
                                     btnKey_20, btnKey_21, btnKey_22, btnKey_23, btnKey_24,btnKey_25, btnKey_26, btnKey_27, btnKey_28, btnKey_29,
                                     btnKey_30, btnKey_31, btnKey_32, btnKey_33, btnKey_34,btnKey_35, btnKey_36, btnKey_37, btnKey_38, btnKey_39,
                                     btnKey_40, btnKey_41, btnKey_42, btnKey_43, btnKey_44};

            btnCtr = new Button[] {btnCtr_0, btnCtr_1, btnCtr_2, btnCtr_3, btnCtr_4,btnCtr_5, btnCtr_6};
        }

        private void btnKey_00_Click(object sender, EventArgs e)
        {
            try
            {
                Button mBtn = (Button)sender;
                string sBtnName= mBtn.Name.ToString();
                int nIndex = Convert.ToInt32(sBtnName.Substring(7, sBtnName.Length - 7));

                txt_Word.Text = (txt_Word.Text + btnKey[nIndex].Text);
            }
            catch
            { }


        }


        public void DataConCapsLock()
        {
            if ((btnKey[12].Text == "q"))
            {
                for (int i = 12; (i <= 37); i++)
                {
                    btnKey[i].Text = btnKey[i].Text.ToUpper();
                }

            }
            else
            {
                for (int i = 12; (i <= 37); i++)
                {
                    btnKey[i].Text = btnKey[i].Text.ToLower();
                }

            }

        }

        public void DataConShift()
        {
            if ((btnKey[0].Text == "1"))
            {
                btnKey[0].Text = "!";
                btnKey[1].Text = "@";
                btnKey[2].Text = "#";
                btnKey[3].Text = "$";
                btnKey[4].Text = "%";
                btnKey[5].Text = "^";
                btnKey[6].Text = "&";
                btnKey[7].Text = "*";
                btnKey[8].Text = "(";
                btnKey[9].Text = ")";
                btnKey[10].Text = "_";
                btnKey[11].Text = "+";
                btnKey[38].Text = "{";
                btnKey[39].Text = "}";
                btnKey[40].Text = ":";
                btnKey[42].Text = "<";
                btnKey[43].Text = ">";
                btnKey[44].Text = "?";
            }
            else
            {
                btnKey[0].Text = "1";
                btnKey[1].Text = "2";
                btnKey[2].Text = "3";
                btnKey[3].Text = "4";
                btnKey[4].Text = "5";
                btnKey[5].Text = "6";
                btnKey[6].Text = "7";
                btnKey[7].Text = "8";
                btnKey[8].Text = "9";
                btnKey[9].Text = "0";
                btnKey[10].Text = "-";
                btnKey[11].Text = "=";
                btnKey[38].Text = "[";
                btnKey[39].Text = "]";
                btnKey[40].Text = ";";
                btnKey[42].Text = ",";
                btnKey[43].Text = ".";
                btnKey[44].Text = "/";
            }

        }

        private void btnCtr_Click(object sender, System.EventArgs e)
        {
            try
            {
                Button mBtn = (Button)sender;
                string sBtnName= mBtn.Name.ToString();
                int nIndex = Convert.ToInt32(sBtnName.Substring(7, sBtnName.Length - 7));


                switch (nIndex)
                {
                    case 0:
                        // caps lock
                        DataConCapsLock();
                        break;
                    case 1:
                        // shift
                        DataConShift();
                        break;
                    case 2:
                        // backspace
                        if ((txt_Word.Text == ""))
                        {
                            return;
                        }

                        if ((txt_Word.Text.Length == 1))
                        {
                            txt_Word.Text = "";
                            return;
                        }

                        txt_Word.Text = txt_Word.Text.Substring(0, (txt_Word.Text.Length - 1));
                        break;
                    case 3:
                        // enter
                        msValue = txt_Word.Text;
                        this.Close();
                        break;
                    case 4:
                        // shift
                        DataConShift();
                        break;
                    case 5:
                        // spacebar
                        txt_Word.Text = (txt_Word.Text + " ");
                        break;
                    case 6:
                        txt_Word.Text = "";
                        break;
                }
            }
            catch
            { }   
        }

        private void frmKeyboard_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.Escape))
            {
                this.Close();
            }

        }

        private void frmKeyboard_Load(object sender, EventArgs e)
        {
            if (gMC.FormLeft)
            {
                this.StartPosition = FormStartPosition.Manual;

                this.Left = 0 + gMC.AppWidth / 2 - (this.Width / 2);

                if (gFrm.User != null)
                    this.Top = gFrm.User.Top + gFrm.User.Height - (this.Height / 2);
                else
                    this.Top = gMC.AppHeight / 2 - (this.Height / 2);
            }
            else
            {
                this.Left = gMC.AppWidth + gMC.AppWidth / 2 - (this.Width / 2);
                if (gFrm.User != null)
                    this.Top = gFrm.User.Top + gFrm.User.Height - (this.Height / 2);
                else
                    this.Top = gMC.AppHeight / 2 - (this.Height / 2);
            }

            this.KeyPreview = true;
            if (mPasswordChr)
            {
                txt_Word.UseSystemPasswordChar = true;
                txt_Word.PasswordChar = Convert.ToChar("*");
            }
            else
            {
                txt_Word.UseSystemPasswordChar = false;
            }

            txt_Word.Text = msValue;
        }

        private void txt_Word_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                msValue = txt_Word.Text;
                this.Close();
            }
        }
    }


}
