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
    public partial class frmIdleReason : Form
    {
        Button[] btn_ReasonCode;

        public frmIdleReason()
        {
            InitializeComponent();

            btn_ReasonCode = new Button[] {btn_ReasonCode_0, btn_ReasonCode_1, btn_ReasonCode_2, btn_ReasonCode_3, btn_ReasonCode_4,btn_ReasonCode_5, btn_ReasonCode_6, btn_ReasonCode_7, btn_ReasonCode_8, btn_ReasonCode_9,
                                     btn_ReasonCode_10, btn_ReasonCode_11, btn_ReasonCode_12, btn_ReasonCode_13, btn_ReasonCode_14,btn_ReasonCode_15, btn_ReasonCode_16, btn_ReasonCode_17, btn_ReasonCode_18, btn_ReasonCode_19 };
        }
        private void frmIdleReason_Load(object sender, EventArgs e)
        {
            LoadIdleReasonCode();

            //if (gMC.Language == eLanguage.English)
            //{
            //    lbl_0.Text = "IDLE TIME";
            //    lbl_1.Text = "PLAN STOP";
            //    lbl_2.Text = "LOSS STOP";

            //    btn_Exit.Text = "RETURN";
            //}
        }

        private void btn_ReasonCode_Click(object sender, EventArgs e)
        {
            Button btnSender = (Button)sender;
            string sBtnName = btnSender.Name.ToString();
            int nIndex = Convert.ToUInt16(sBtnName.Substring(15, sBtnName.Length - 15));

            gUtil.MsgBox(string.Format("무가동 사유를 변경하시겠습니까? {0} 코드 : {1}  사유 : {2}", Environment.NewLine, gMC.IdleReasonCode[nIndex], gMC.IdleReasonCodeName[nIndex]), 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);

            if (!gMsg.MsgOk) return;
                gMES.SetIdleReasonSet(gMC.IdleReasonCode[nIndex]);

            gMC.IdleReasonCodeNo = nIndex;
            gMC.IdleReported = true;
            
            gFrm.IdleReason = null;
            this.Close();
        }
        public void LoadIdleReasonCode()
        {
            gData.LoadIdleReasonCode();

            for (int i = 0; i < 20; i++)
            {
                btn_ReasonCode[i].Text = gMC.IdleReasonCodeName[i];

                if (string.IsNullOrEmpty(btn_ReasonCode[i].Text))
                    btn_ReasonCode[i].Visible = false;
            }
        }

        private void btn_Exit_Click(object sender, EventArgs e)
        {
            gFrm.IdleReason = null;
            this.Close();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lbl_IdleTime.Text = string.Format("{0:D3} 시간 : {1:D2} 분 : {2:D2} 초", gFrm.Main.nIdleTime / 1000 / 3600, (gFrm.Main.nIdleTime / 1000 % 3600) / 60, (gFrm.Main.nIdleTime / 1000 % 3600) % 60);
        }

        private void frmIdleReason_FormClosed(object sender, FormClosedEventArgs e)
        {
            gFrm.IdleReason = null;
        }
    }
}
