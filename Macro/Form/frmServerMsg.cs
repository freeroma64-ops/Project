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
    public partial class frmServerMsg : Form
    {
        public frmServerMsg()
        {
            InitializeComponent();
        }

        private void frmServerMsg_Load(object sender, EventArgs e)
        {
            if (gMC.FormLeft)
            {
                this.StartPosition = FormStartPosition.Manual;

                this.Left = 0 + gMC.AppWidth / 2 - (this.Width / 2);
                this.Top = 0;
            }
            else
            {
                this.Left = gMC.AppWidth + gMC.AppWidth / 2 - (this.Width / 2);
                this.Top = 0;
            }
        }

        public void FormInitialize()
        {
            lbl_Title.Text = gServerMsg.Title;
            lbl_Msg.Text = gServerMsg.Msg;
            btn_OK.Text = string.IsNullOrEmpty(gServerMsg.Btn_Name1) ? "OK" : gServerMsg.Btn_Name1;
            this.Show();
        }

        public void FormClose()
        {
            this.Hide();
        }
        public void AddTerminalMsgList()
        {
            string strDate = DateTime.Now.ToString("yy-MM-dd HH:mm:ss");

            try
            {
                if (list_TerminalMsg.Items.Count > 5)
                {
                    list_TerminalMsg.Items.RemoveAt(0);
                }

                list_TerminalMsg.Items.Add("[" + strDate + "] " + gServerMsg.Msg);
                list_TerminalMsg.TopIndex = list_TerminalMsg.Items.Count - 1;
            }
            catch
            {

            }
        }

        private void btn_BuzzerOff_Click(object sender, EventArgs e)
        {
            gMC.IgnoreBuzzer = true;
            gIO.O_TowerBuzzer = false;
        }

        private void btn_OK_Click(object sender, EventArgs e)
        {
            switch (gServerMsg.MsgType)
            {
                case ServerMsgType.ABORT:
                    break;
            }
            gData.SaveLog(string.Format("[Server Msg Box] OK Click  Type : {0} Msg : {1}", gServerMsg.MsgType, gServerMsg.Msg));

            gServerMsg.MsgType = 0;
            gServerMsg.MsgOk = true;

            FormClose();
        }

    }
}
