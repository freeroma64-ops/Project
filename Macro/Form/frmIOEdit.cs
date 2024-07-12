using System;
using System.Windows.Forms;
using System.Data.OleDb;

namespace Macro
{
    public partial class frmIOEdit : Form
    {
        public frmIOEdit()
        {
            InitializeComponent();
        }

        private void btn_Return_Click(object sender, EventArgs e)
        {
            this.Close();
            gFrm.IOEdit = null;
        }

        private void frmIOEdit_Load(object sender, EventArgs e)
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

            com_Type.Items.Add("INPUT");
            com_Type.Items.Add("OUTPUT");

            if (gMC.Language == eLanguage.English)
            {
                lbl_0.Text = "I/O EDIT";
                lbl_1.Text = "I/O TYPE";
                lbl_2.Text = "I/O NUMBURE";
                lbl_3.Text = "I/O NAME";

                btn_Enter.Text = "VIEW";
                btn_Save.Text = "SAVE";
                btn_Return.Text = "RETURN";
            }
        }

        private void frmIOEdit_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();

                
            }
        }

        private void btn_Enter_Click(object sender, EventArgs e)
        {
            LoadIO();
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            SaveIO();

            if (gMC.Window == WindowID.ID_IO)
            {
                gFrm.IO.LoadInputName();
                gFrm.IO.LoadOutputName();
            }
        }

        public void LoadIO()
        {
            try
            {
                string sql = string.Empty;
                string m_nNum = string.Empty;
                OleDbDataReader mydata;

                if (com_Type.Text == "")
                {
                    return;
                }
                if (txt_Num_0.Text == "")
                {
                    return;
                }

                m_nNum = txt_Num_0.Text + lbl_IO.Text + txt_Num_1.Text;

                if (com_Type.Text == "INPUT")
                {
                    if (txt_Num_0.Text == "" || txt_Num_1.Text == "")
                    {
                        return;
                    }
                    sql = gMC.Language == eLanguage.Korean ? "SELECT * FROM IO_Input" + " Where Input_Num = '" + m_nNum + "'" : "SELECT * FROM IO_Input_Eng" + " Where Input_Num = '" + m_nNum + "'";
                }
                else if (com_Type.Text == "OUTPUT")
                {
                    if (txt_Num_0.Text == "" || txt_Num_1.Text == "")
                    {
                        return;
                    }
                    sql = gMC.Language == eLanguage.Korean ? "SELECT * FROM IO_Output" + " Where Output_Num = '" + m_nNum + "\'" : "SELECT * FROM IO_Output_Eng" + " Where Output_Num = '" + m_nNum + "\'";
                }

                OleDbCommand adoError = new OleDbCommand(sql);
                adoError.Connection = gMC.adoConn;
                mydata = adoError.ExecuteReader();
                while (mydata.Read())
                {
                    txt_Name.Text = mydata.GetValue(2).ToString();
                }
            }
            catch
            {

            }
            
        }

        public void SaveIO()
        {
            try
            {
                string sql = string.Empty;
                string m_nNum = string.Empty;
                OleDbDataAdapter daCustomers = new OleDbDataAdapter();

                if (com_Type.Text == "")
                {
                    return;
                }

                m_nNum = txt_Num_0.Text + lbl_IO.Text + txt_Num_1.Text;

                if (com_Type.Text == "INPUT")
                {
                    if (txt_Num_0.Text == "" || txt_Num_1.Text == "")
                    {
                        return;
                    }

                    sql = gMC.Language == eLanguage.Korean ? "UPDATE IO_Input" + " SET Input_Name='" + txt_Name.Text + "'  WHERE Input_Num= '" + m_nNum + "'" 
                                                            : "UPDATE IO_Input_Eng" + " SET Input_Name='" + txt_Name.Text + "'  WHERE Input_Num= '" + m_nNum + "'";
                }
                else if (com_Type.Text == "OUTPUT")
                {
                    if (txt_Num_0.Text == "" || txt_Num_1.Text == "")
                    {
                        return;
                    }
                    sql = gMC.Language == eLanguage.Korean ? "UPDATE IO_Output" + " SET Output_Name='" + txt_Name.Text + "'  WHERE Output_Num= '" + m_nNum + "'"
                                                            : "UPDATE IO_Output_Eng" + " SET Output_Name='" + txt_Name.Text + "'  WHERE Output_Num= '" + m_nNum + "'";
                }

                OleDbCommand adoError = new OleDbCommand(sql);
                adoError.Connection = gMC.adoConn; ;
                adoError.ExecuteReader();
                return;
            }
            catch
            {

            }
            
        }

        private void txt_Num_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                LoadIO();
            }
        }

        private void com_Type_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (com_Type.SelectedIndex == 0)
            {
                lbl_IO.Text = "IN";
            }
            else if (com_Type.SelectedIndex == 1)
            {
                lbl_IO.Text = "OUT";
            }
        }
    }
}
