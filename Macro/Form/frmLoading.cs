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
    public partial class frmLoading : Form
    {
        public frmLoading()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (!gMC.IniRun) this.Close();
        }

        private void frmLoading_Load(object sender, EventArgs e)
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
        }
    }
}
