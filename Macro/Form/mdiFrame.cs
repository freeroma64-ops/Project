using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Reflection;
using System.Data.OleDb;
using System.Threading.Tasks;

namespace Macro
{
    public partial class mdiFrame : Form
    {
        public mdiFrame()
        {
            InitializeComponent();
        }
        protected override bool ProcessCmdKey(ref Message message, Keys keys)
        {
            switch (keys)
            {
                case Keys.Control | Keys.Tab:
                    {
                        return true;
                    }
                case Keys.Control | Keys.Shift | Keys.Tab:
                    {
                        return true;
                    }
            }
            return base.ProcessCmdKey(ref message, keys);
        }

        private void mdiFrame_Load(object sender, EventArgs e)
        {
            gMC.IniRun = true;

            Screen[] sc = Screen.AllScreens;
            if (sc.Length > 1)
            {
                //듀얼모니터가 2개 이상 존재한다면 표시 창을 메인 모니터로 옮기도록 한다. (sc[0] 은 메인 모니터)
                this.StartPosition = FormStartPosition.Manual;

                this.Location = sc[0].Bounds.Location;
                gMC.FormLeft = true;
            }

            Assembly assemObj = Assembly.GetExecutingAssembly();
            gMC.Version = assemObj.GetName().Version.Major + "." + assemObj.GetName().Version.Minor;
            //this.Text = this.Text + " Ver." + assemObj.GetName().Version.Major + "." + assemObj.GetName().Version.Minor + "." + assemObj.GetName().Version.Revision;
            //lbl_Version.Text = "Ver." + gMC.Version;

            Task task = Task.Run(() =>
            {
                frmLoading mform = new frmLoading();
                mform.ShowDialog();
            });

            gFrm.Main = new frmMain();
            gFrm.Main.MdiParent = this;
            gFrm.Main.Show();
        }

        private void mdiFrame_Move(object sender, EventArgs e)
        {
            if (this.Left >= 1280)
            {
                gMC.FormLeft = false;
            }
            else
            {
                gMC.FormLeft = true;
            }
        }

        private void Timer_Scan_Tick(object sender, EventArgs e)
        {
            if (gMC.IniRun) return;

            lbl_MCName.Text = gMC.EQPName;
            lbl_EQPID.Text = gMC.EQPID;
            lbl_Device.Text = gMC.LastDevice.Substring(0, gMC.LastDevice.Length - 4);
            lbl_RecipeColor.BackColor = gDevice.RecipeColor;
            lbl_OPID.Text = gMC.OPID;

            if (gMC.WorkLevel == 0)
                lbl_WorkLvl.Text = "OPERATOR";
            else if (gMC.WorkLevel == 1)
                lbl_WorkLvl.Text = "ENGINEER";
            else if (gMC.WorkLevel == 2)
                lbl_WorkLvl.Text = "MASTER";
            else if (gMC.WorkLevel == 3)
                lbl_WorkLvl.Text = "ADMIN";

            if (gMC.Window == WindowID.ID_MAIN)
                lbl_Window.Text = "MAIN";
            else if (gMC.Window == WindowID.ID_TEACHING)
                lbl_Window.Text = "TEACHING";
            else if (gMC.Window == WindowID.ID_CONFIG)
                lbl_Window.Text = "CONFIG";
            else if (gMC.Window == WindowID.ID_ERROR)
                lbl_Window.Text = "ERROR";
            else if (gMC.Window == WindowID.ID_IO)
                lbl_Window.Text = "IO";
            else if (gMC.Window == WindowID.ID_HISTORY)
                lbl_Window.Text = "HISTORY";

            lbl_Date.Text = DateTime.Now.ToString("yyyy-MM-dd");
            lbl_Time.Text = DateTime.Now.ToString("HH:mm:ss");

            lbl_Tower_Greed.BackColor = gIO.O_TowerGreen ? Color.Lime : Color.White;
            lbl_Tower_Red.BackColor = gIO.O_TowerRed ? Color.Red : Color.White;
            lbl_Tower_Yellow.BackColor = gIO.O_TowerYellow ? Color.Yellow : Color.White;

            HandlerCondition();
        }


        private void HandlerCondition()
        {
            // ///AUTO RUN
            if (gMC.CurrMode == CurrModeID.ID_ERROR)
            {
                TowerLamp.Instance.SetTower(TowerLamp.Instance.m_sError);
                if (lbl_Status.Text != "ERROR")
                {
                    lbl_Status.BackColor = Color.Red;
                    lbl_Status.Text = "ERROR";
                }

                gIO.O_OPStart = false;
            }
            else if (gMC.CurrMode == CurrModeID.ID_ORIGIN)
            {
                TowerLamp.Instance.SetTower(TowerLamp.Instance.m_sInitial);
                if (lbl_Status.Text != "ORIGIN..")
                {
                    lbl_Status.BackColor = Color.Blue;
                    lbl_Status.Text = "ORIGIN..";
                }
                gIO.O_OPStart = false;
            }
            else if (!gMC.HomeFinish)
            {
                TowerLamp.Instance.SetTower(TowerLamp.Instance.m_sStop);

                if (lbl_Status.Text != "NOT READY")
                {
                    lbl_Status.BackColor = Color.Red;
                    lbl_Status.Text = "NOT READY";
                }
                gIO.O_OPStart = false;
            }
            else if (gMC.CurrMode == CurrModeID.ID_AUTO)
            {
                TowerLamp.Instance.SetTower(TowerLamp.Instance.m_sRun);

                if (gUse.DryRun)
                {
                    if (lbl_Status.Text != "DRY RUN MODE")
                    {
                        lbl_Status.BackColor = Color.Lime;
                        lbl_Status.Text = "DRY RUN MODE";
                    }
                }
                else
                {
                    if (lbl_Status.Text != "AUTO MODE")
                    {
                        lbl_Status.BackColor = Color.Lime;
                        lbl_Status.Text = "AUTO MODE";
                    }
                }
                gIO.O_OPStart = true;
            }
            else if (gMC.CurrMode == CurrModeID.ID_MANUAL)
            {
                TowerLamp.Instance.SetTower(TowerLamp.Instance.m_sStop);

                if (lbl_Status.Text != "STOP MODE")
                {
                    lbl_Status.BackColor = Color.Yellow;
                    lbl_Status.Text = "STOP MODE";
                }
                gIO.O_OPStart = false;
            }
            else if (gMC.CurrMode == CurrModeID.ID_ERROR)
            {
                TowerLamp.Instance.SetTower(TowerLamp.Instance.m_sError);
                if (lbl_Status.Text != "ERROR")
                {
                    lbl_Status.BackColor = Color.Red;
                    lbl_Status.Text = "ERROR";
                }
                gIO.O_OPStart = false;
            }
            else if (gMC.CurrMode == CurrModeID.ID_LOTEND)
            {
                TowerLamp.Instance.SetTower(TowerLamp.Instance.m_sLotEnd);
                if (lbl_Status.Text != "LOT END")
                {
                    lbl_Status.BackColor = Color.Magenta;
                    lbl_Status.Text = "LOT END";
                }
                gIO.O_OPStart = false;
            }
            else if (gMC.CurrMode == CurrModeID.ID_TEST)
            {
                if (lbl_Status.Text != "TEST RUN")
                {
                    lbl_Status.BackColor = Color.Magenta;
                    lbl_Status.Text = "TEST RUN";
                }
                gIO.O_OPStart = false;
            }
            else if (gMC.CurrMode == CurrModeID.ID_SEMIORIGIN)
            {
                if (lbl_Status.Text != "SEMI ORIGIN")
                {
                    lbl_Status.BackColor = Color.Blue;
                    lbl_Status.Text = "SEMI ORIGIN";
                }
                gIO.O_OPStart = false;
            }
        }

        private void lbl_Company_DoubleClick(object sender, EventArgs e)
        {
            gFrm.Main.bDebug = !gFrm.Main.bDebug;

            if (gFrm.Main.bDebug)
            {
                gFrm.Main.pan_Debug.BringToFront();
            }
            else
            {
                gFrm.Main.pan_Main.BringToFront();
            }
        }

        private void Panel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lbl_Version_DoubleClick(object sender, EventArgs e)
        {
            Revision revision = new Revision();
            Form n = new Form();
            n.Size = new Size(730, 700);
            n.Text = revision.GetTitle();

            RichTextBox  richTextBox1 = new RichTextBox();

            richTextBox1.Location = new Point(0, 0);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(712, 663);
            richTextBox1.Text = revision.GetHistory();

            n.Controls.Add(richTextBox1);
            n.Show();
        }

        private void mdiFrame_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
        }
    }
}
