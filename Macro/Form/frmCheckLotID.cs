using System;
using System.Windows.Forms;

namespace Macro
{
    public partial class frmCheckLotID : Form
    {
        public frmCheckLotID()
        {
            InitializeComponent();
        }


        private void frmCheckLotID_Load(object sender, EventArgs e)
        {
            lbl_Msg.Text = "";
            txt_LotID.Text = "";
            txt_EEEERCode.Text = "";

            lbl_EEEER.Visible = txt_EEEERCode.Visible = gUse.EEEERCodeCompare;
        }
        private void btn_OK_Click(object sender, EventArgs e)
        {
            try
            {
                lbl_Msg.Text = "";

                if (txt_LotID.Text == "")
                {
                    lbl_Msg.Text = "Please Scan Lot ID";
                    return;
                }

                string LotID = txt_LotID.Text;

                if (LotID != gMC.Lot.LotID)
                {
                    lbl_Msg.Text = $"Wrong Lot ID [ {gMC.Lot.LotID} : {LotID} ]";
                    return;
                }

                if (gUse.EEEERCodeCompare)
                {
                    string EEEERAndCONFIGCode = txt_EEEERCode.Text;
                    string EEEERCode = "";
                    string CONFIGCode = "";

                    if (txt_EEEERCode.Text == "")
                    {
                        lbl_Msg.Text = "Please Scan EEEERCode";
                        return;
                    }

                    int nIndex = EEEERAndCONFIGCode.IndexOf("+");

                    if (nIndex != -1)
                    {
                        EEEERCode = EEEERAndCONFIGCode.Substring(0, nIndex);
                        CONFIGCode = EEEERAndCONFIGCode.Substring(nIndex + 1, EEEERAndCONFIGCode.Length - nIndex - 1);
                    }
                    else
                    {
                        EEEERCode = EEEERAndCONFIGCode;
                    }

                    if (EEEERCode != gMC.Lot.EEEERCode)
                    {
                        lbl_Msg.Text = $"Mismatch EEEER Code [ {gMC.Lot.EEEERCode} : {EEEERCode} ]";
                        return;
                    }
                    if (CONFIGCode != "" && CONFIGCode != gMC.Lot.ConfigCode)
                    {
                        lbl_Msg.Text = $"Mismatch CONFIG Code [ {gMC.Lot.ConfigCode} : {CONFIGCode} ]";
                        return;
                    }
                }

                this.Close();
            }
            catch
            { }
        }
        private void btn_Retry_Click(object sender, EventArgs e)
        {
            lbl_Msg.Text = "";
            txt_LotID.Text = "";
            txt_EEEERCode.Text = "";
        }

        private void btn_Stop_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
