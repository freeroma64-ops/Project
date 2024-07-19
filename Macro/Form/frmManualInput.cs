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
    public partial class frmManualInput : Form
    {
        public int nMode = 0;
        public frmManualInput()
        {
            InitializeComponent();
        }

        private void btn_OK_Click(object sender, EventArgs e)
        {
            if (txt_Barcode.Text == "")
            {
                gUtil.MsgBox("수동 바코드를 입력 해주세요");
                return;
            }
            string sBarcode = txt_Barcode.Text.ToUpper();

            //0= 트레이 ID  1=모듈 ID
            if (nMode == 0)
            {
               
            }
            else if (nMode == 1)
            {
               
            }

            gData.SaveLog(string.Format("[Barcode Manual Input] Mode : {0} Barcode : {1}", nMode, sBarcode));

            gData.SaveDeviceInfo();

            gFrm.ManualInput = null;
            this.Close();
        }

        private void txt_Barcode_Click(object sender, EventArgs e)
        {
            this.TopMost = false;

            frmKeyboard mform = new frmKeyboard();

            mform.msValue = txt_Barcode.Text;
            mform.mPasswordChr = false;
            mform.ShowDialog();

            if (mform.msValue != "")
                txt_Barcode.Text = mform.msValue;
        }

        private void frmManualInput_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (gFrm.ManualInput != null)
            {
                e.Cancel = true;
            }
        }
    }
}
