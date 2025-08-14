using System;
using System.Windows.Forms;

namespace Macro
{
    public partial class frmCheckLotID : Form
    {
        public frmCheckLotID()
        {
            InitializeComponent();
            // 폼 닫을 때 기본값은 취소로 설정
            this.DialogResult = DialogResult.Abort;
        }


        private void frmCheckLotID_Load(object sender, EventArgs e)
        {
            gData.SaveLog("[CheckLotID] Form Load");
            lbl_Msg.Text = "";
            txt_LotID.Text = "";
            txt_EEEERCode.Text = "";

            lbl_EEEER.Visible = txt_EEEERCode.Visible = gUse.CodeCompare;
        }
        private void btn_OK_Click(object sender, EventArgs e)
        {
            try
            {
                lbl_Msg.Text = "";

                if (txt_LotID.Text == "")
                {
                    gData.SaveLog("[CheckLotID] Empty Lot ID");
                    lbl_Msg.Text = gMC.Language == eLanguage.Korean ? "Lot ID를 입력하세요" : "Please Scan Lot ID";
                    return;
                }

                string LotID = txt_LotID.Text;

                if (LotID != gMC.Lot.LotID)
                {
                    gData.SaveLog(string.Format("[CheckLotID] Lot ID Mismatch: {0} != {1}", gMC.Lot.LotID, LotID));
                    lbl_Msg.Text = gMC.Language == eLanguage.Korean ?
                        $"Wrong Lot ID [ {gMC.Lot.LotID} : {LotID} ]\n올바른 ID를 스캔하세요" :
                        $"Wrong Lot ID [ {gMC.Lot.LotID} : {LotID} ]\nCorrect ID is required, please scan again";
                    return;
                }

                if (gUse.CodeCompare)
                {
                    string EEEERAndCONFIGCode = txt_EEEERCode.Text;
                    string EEEERCode = "";
                    string CONFIGCode = "";

                    if (string.IsNullOrWhiteSpace(txt_EEEERCode.Text))
                    {
                        gData.SaveLog($"[CheckLotID] Empty EEEER Code - Length: {txt_EEEERCode.Text.Length}");
                        lbl_Msg.Text = gMC.Language == eLanguage.Korean ? "EEEERCode를 입력하세요" : "Please Scan EEEERCode";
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
                        gData.SaveLog(string.Format("[CheckLotID] EEEER Code Mismatch: {0} != {1}", gMC.Lot.EEEERCode, EEEERCode));
                        lbl_Msg.Text = gMC.Language == eLanguage.Korean ?
                            $"Mismatch EEEER Code [ {gMC.Lot.EEEERCode} : {EEEERCode} ]\n올바른 ID를 스캔하세요" :
                            $"Mismatch EEEER Code [ {gMC.Lot.EEEERCode} : {EEEERCode} ]\nCorrect ID is required, please scan again";
                        return;
                    }
                    if (CONFIGCode != gMC.Lot.ConfigCode)
                    {
                        gData.SaveLog(string.Format("[CheckLotID] CONFIG Code Mismatch: {0} != {1}", gMC.Lot.ConfigCode, CONFIGCode));
                        lbl_Msg.Text = gMC.Language == eLanguage.Korean ?
                            $"Mismatch CONFIG Code [ {gMC.Lot.ConfigCode} : {CONFIGCode} ]\n올바른 ID를 스캔하세요" :
                            $"Mismatch CONFIG Code [ {gMC.Lot.ConfigCode} : {CONFIGCode} ]\nCorrect ID is required, please scan again";
                        return;
                    }
                }

                gData.SaveLog("[CheckLotID] Verification OK");
                // 검증 성공 시에만 OK로 결과 설정
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                gData.SaveLog(string.Format("[CheckLotID] Error: {0}", ex.Message));
            }
        }
        private void btn_Retry_Click(object sender, EventArgs e)
        {
            lbl_Msg.Text = "";
            txt_LotID.Text = "";
            txt_EEEERCode.Text = "";
        }

        private void btn_Stop_Click(object sender, EventArgs e)
        {
            gData.SaveLog("[CheckLotID] Stop Button Clicked");
            this.DialogResult = DialogResult.Abort;
            this.Close();
        }

        private void txt_LotID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter || e.KeyChar == (char)Keys.Tab || e.KeyChar == '\r')
            {
                e.Handled = true;
                
                if (string.IsNullOrEmpty(txt_LotID.Text.Trim()))
                    return;
                
                if (gUse.CodeCompare && txt_EEEERCode.Visible)
                {
                    txt_EEEERCode.Focus();
                    txt_EEEERCode.SelectAll();
                }
                else
                {
                    btn_OK.Focus();
                }
            }
        }
    }
}
