using System;
using System.Windows.Forms;

namespace Macro
{
    public partial class frmIdleReasonNew : Form
    {
        Button[] btn_ReasonCode;

        public frmIdleReasonNew()
        {
            InitializeComponent();

            btn_ReasonCode = new Button[] { btn_ReasonCode_0, btn_ReasonCode_1, btn_ReasonCode_2, btn_ReasonCode_3, btn_ReasonCode_4, btn_ReasonCode_5 };
        }
        private void frmIdleReasonNew_Load(object sender, EventArgs e)
        {
            LoadIdleReasonCode();
        }

        private void btn_ReasonCode_Click(object sender, EventArgs e)
        {
            Button btnSender = (Button)sender;
            string sBtnName = btnSender.Name.ToString();
            int nIndex = Convert.ToUInt16(sBtnName.Substring(15, sBtnName.Length - 15));

            if (gMC.Language == eLanguage.Korean)
                gUtil.MsgBox(string.Format("비가동 사유를 설정 하시겠습니까? {0} 코드 : {1}  사유 : {2}", Environment.NewLine, gMC.IdleReasonCode[nIndex], gMC.IdleReasonCodeName[nIndex]), 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);
            else
                gUtil.MsgBox(string.Format("Do you want to Set Idle Reason? {0} Code : {1}  Reason : {2}", Environment.NewLine, gMC.IdleReasonCode[nIndex], gMC.IdleReasonCodeName_Eng[nIndex]), 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);

            if (!gMsg.MsgOk) return;

            gMC.IdleSelected = true;
            gMC.IdleReasonCodeNo = nIndex;

            this.Close();
        }
        public void LoadIdleReasonCode()
        {
            gData.LoadIdleReasonCode();

            for (int i = 0; i < btn_ReasonCode.Length; i++)
            {
                if (gMC.Language == eLanguage.Korean)
                    btn_ReasonCode[i].Text = gMC.IdleReasonCodeName[i];
                else
                    btn_ReasonCode[i].Text = gMC.IdleReasonCodeName_Eng[i];

                if (string.IsNullOrEmpty(btn_ReasonCode[i].Text))
                    btn_ReasonCode[i].Visible = false;
            }
        }

        private void btn_Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                lbl_IdleStartTime.Text = gMC.IdleStart.ToString("yyyy-MM-dd HH:mm:ss");
                lbl_IdleEndTime.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                TimeSpan span = DateTime.Now - gMC.IdleStart;

                lbl_IdleElapseTime.Text = $"{span.Hours:D3}:{span.Minutes:D2}:{span.Seconds:D2}";
            }
            catch
            {

            }
        }

        private void frmIdleReasonNew_FormClosed(object sender, FormClosedEventArgs e)
        {
            gFrm.IdleReasonNew = null;
        }

        private void btn_OPID_Click(object sender, EventArgs e)
        {
            frmKeyboard mform = new frmKeyboard();

            mform.msValue = "";
            mform.mPasswordChr = false;
            mform.ShowDialog();

            if (mform.msValue != "")
                gMC.OPID = mform.msValue;
        }
    }
}
