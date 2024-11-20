using System;
using System.Windows.Forms;
using System.Data.OleDb;

namespace Macro
{
    public partial class frmErrorEdit : Form
    {
        public frmErrorEdit()
        {
            InitializeComponent();
        }

        private void btn_Enter_Click(object sender, EventArgs e)
        {
            if (txt_Code.Text == "") return;

            LoadError(int.Parse(txt_Code.Text));
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            SaveError();
        }

        private void btn_Return_Click(object sender, EventArgs e)
        {
            this.Close();

            gFrm.ErrorEdit = null; 
        }

        private void frmErrorEdit_Load(object sender, EventArgs e)
        {
            if (gMC.FormLeft)
            {
                this.StartPosition = FormStartPosition.Manual;

                this.Left = 0 + gMC.AppWidth / 2 - (this.Width / 2);
                this.Top = gMC.AppHeight / 2 - (this.Height / 2);
            }
            else
            {
                this.Left = gMC.AppWidth + gMC.AppWidth / 2 - (this.Width / 2);
                this.Top = gMC.AppHeight / 2 - (this.Height / 2);
            }

            this.KeyPreview = true;

            com_Level.Items.Clear();
            com_Level.Items.Add("MESSAGE");
            com_Level.Items.Add("H_ERROR");
            com_Level.Items.Add("L_ERROR");
            com_Level.Items.Add("V_ERROR");

            if (gMC.Language == eLanguage.English)
            {
                lbl_0.Text = "CODE";
                lbl_1.Text = "GRADE";
                lbl_2.Text = "NAME";
                lbl_3.Text = "TROUBLESHOOTING";

                btn_Enter.Text = "VIEW";
                btn_Save.Text = "SAVE";
                btn_Return.Text = "RETURN";
            }

            LoadError(Convert.ToInt32(gFrm.Error.txt_ErrCode.Text));
        }

        private void frmErrorEdit_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();

                gFrm.ErrorEdit = null;
            }
        }
        public void LoadError(int mCode)
        {
            OleDbDataReader mydata;
            string sql = "SELECT * FROM ErrorList" + " Where ID = " + mCode + "";

            if (gMC.Language == eLanguage.English)
                sql = "SELECT * FROM ErrorList_Eng" + " Where ID = " + mCode + "";

            OleDbCommand adoError = new OleDbCommand(sql);

            adoError.Connection = gMC.adoConn;
            mydata = adoError.ExecuteReader();

            txt_Code.Text = mCode.ToString();
            while (mydata.Read())
            {
                string mLoadData = mydata.GetValue(1).ToString();

                if (int.Parse(mLoadData) == 1)
                {
                    com_Level.Text = "MESSAGE";
                }
                else if (int.Parse(mLoadData) == 2)
                {
                    com_Level.Text = "H_ERROR";
                }
                else if (int.Parse(mLoadData) == 3)
                {
                    com_Level.Text = "L_ERROR";
                }
                else if (int.Parse(mLoadData) == 4)
                {
                    com_Level.Text = "V_ERROR";
                }
                txt_Name.Text = mydata.GetValue(2).ToString();
                txt_Trouble_0.Text = mydata.GetValue(3).ToString();
                txt_Trouble_1.Text = mydata.GetValue(4).ToString();
                //txt_Trouble_2.Text = mydata.GetValue(5).ToString();
            }
        }

        public void SaveError()
        {
            OleDbDataAdapter daCustomers = new OleDbDataAdapter();
            int nLevel;
            if ((int.Parse(txt_Code.Text) == 0) || (txt_Code.Text == "")) return;
            
            if (txt_Name.Text == "")
            {
                txt_Name.Text = "Not Defined Error Name";
            }
            if (com_Level.Text == "MESSAGE")
            {
                nLevel = 1;
            }
            else if (com_Level.Text == "H_ERROR")
            {
                nLevel = 2;
            }
            else if (com_Level.Text == "L_ERROR")
            {
                nLevel = 3;
            }
            else if (com_Level.Text == "V_ERROR")
            {
                nLevel = 4;
            }
            else
            {
                nLevel = 1;
            }
            if (txt_Trouble_0.Text == "")
            {
                txt_Trouble_0.Text = "Not Defined TroubleShooting";
            }
            if (txt_Trouble_1.Text == "")
            {
                txt_Trouble_1.Text = "Not Defined TroubleShooting";
            }

            string sql = ("UPDATE ErrorList" + " SET GRADE='" + nLevel + "',NAME='" + txt_Name.Text + "', TROUBLESHOOTING_1='" + txt_Trouble_0.Text + "', TROUBLESHOOTING_2='"
                        + txt_Trouble_1.Text  + "' " + " WHERE ID= " + int.Parse(txt_Code.Text));

            if (gMC.Language == eLanguage.English)
                sql = ("UPDATE ErrorList_Eng" + " SET GRADE='" + nLevel + "',NAME='" + txt_Name.Text + "', TROUBLESHOOTING_1='" + txt_Trouble_0.Text + "', TROUBLESHOOTING_2='"
                        + txt_Trouble_1.Text + "' " + " WHERE ID= " + int.Parse(txt_Code.Text));

            OleDbCommand adoError = new OleDbCommand(sql);
            adoError.Connection = gMC.adoConn;
            adoError.ExecuteReader();
            return;
        }
    }
}
