using System;
using System.Drawing;
using System.Windows.Forms;

namespace Macro
{
    public partial class frmUser : Form
    {
        int nSelectedIndex;

        public frmUser()
        {
            InitializeComponent();
        }

        private void frmUser_Load(object sender, EventArgs e)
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

            if (gMC.Language == eLanguage.English)
            {
                lbl_1.Text = "Set Level";
                lbl_2.Text = "Config";
                lbl_3.Text = "Teaching";
                lbl_5.Text = "Model";
                lbl_6.Text = "History";
                lbl_7.Text = "Exit";

                btn_Operator.Text = "OPERATOR";
                btn_Engineer.Text = "ENGINEER";
                btn_LvlSet.Text = "LEVEL";
                btn_passwordchange.Text = "PASSWORD";
                btn_Save.Text = "SAVE";
                btn_Enter.Text = "LOG-IN";
                btn_Return.Text = "RETURN";
            }

            txt_OPID.Text = gMC.OPID;
            pan_LevelSet.Visible = false;
            pan_User.Visible = true;

            btn_passwordchange.Visible = true;
            pan_LevelSelect.Visible = true;
            pan_LevelSelect.BringToFront();
            txt_password.Visible = false;

            btn_Operator.BackColor = Color.GreenYellow;
            btn_Engineer.BackColor = Color.White;

            nSelectedIndex = 0;
            this.KeyPreview = true;
        }

        private void frmUser_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                if (pan_User.Visible)
                {
                    this.Close();

                    gFrm.User = null;
                }
                else
                {
                    btn_Save.Visible = false;
                    pan_User.Visible = true;
                    pan_LevelSet.Visible = false;
                    btn_LvlSet.Visible = gMC.WorkLevel >= gLvl.UserLvl ? true : false;

                    LevelChange(gMC.WorkLevel);
                }
            }
        }

        public void LevelChange(int nLvl)
        {
            try
            {
                gMC.OPID = txt_OPID.Text;
                btn_passwordchange.Visible = true;
                pan_LevelSelect.Visible = true;
                txt_password.Visible = true;
                switch (nLvl)
                {
                    case 0:
                        btn_Operator.BackColor = Color.GreenYellow;
                        btn_Engineer.BackColor = Color.White;

                        btn_passwordchange.Visible = false;
                        txt_password.Visible = false;
                        break;
                    case 1:
                        btn_Operator.BackColor = Color.White;
                        btn_Engineer.BackColor = Color.GreenYellow;
                        break;
                    case 2:
                        btn_Operator.BackColor = Color.White;
                        btn_Engineer.BackColor = Color.GreenYellow;
                        break;
                    case 3:
                        btn_Operator.BackColor = Color.White;
                        btn_Engineer.BackColor = Color.GreenYellow;
                        break;
                }

                gMC.WorkLevel = nLvl;
                btn_LvlSet.Visible = gMC.WorkLevel >= gLvl.UserLvl ? true : false;

                gSeq.Manual.AutoLevelDown(true);
                gFrm.Main.UserLevelSetting();
                gData.SaveConfigData();
            }
            catch
            {

            }

        }

        private void btn_Return_Click(object sender, EventArgs e)
        {
            if (pan_User.Visible)
            {
                gData.SaveHMErrorLOG(eHMErrorEvent.MAIN);
                this.Close();

                gFrm.User = null;
            }
            else
            {
                btn_Save.Visible = false;
                pan_User.Visible = true;
                pan_LevelSet.Visible = false;
                btn_LvlSet.Visible = gMC.WorkLevel >= gLvl.UserLvl ? true : false;

                LevelChange(gMC.WorkLevel);
            }
        }

        private void btn_LvlSet_Click(object sender, EventArgs e)
        {
            pan_User.Visible = false;
            pan_LevelSet.Visible = true;
            btn_Save.Visible = true;
            Com_LevelSet.Items.Clear();
            Com_LevelSet.Items.Add(gMC.Language == eLanguage.Korean ? "작업자" : "Operator");
            Com_LevelSet.Items.Add(gMC.Language == eLanguage.Korean ? "엔지니어" : "Engineer");

            Com_LevelSet.SelectedIndex = gLvl.UserLvl;
            Com_Main_History.Items.Clear();
            Com_Main_History.Items.Add(gMC.Language == eLanguage.Korean ? "작업자" : "Operator");
            Com_Main_History.Items.Add(gMC.Language == eLanguage.Korean ? "엔지니어" : "Engineer");

            Com_Main_History.SelectedIndex = gLvl.MainHistory;
            Com_Main_Setup.Items.Clear();
            Com_Main_Setup.Items.Add(gMC.Language == eLanguage.Korean ? "작업자" : "Operator");
            Com_Main_Setup.Items.Add(gMC.Language == eLanguage.Korean ? "엔지니어" : "Engineer");

            Com_Main_Setup.SelectedIndex = gLvl.MainSetUp;
            Com_Main_Teach.Items.Clear();
            Com_Main_Teach.Items.Add(gMC.Language == eLanguage.Korean ? "작업자" : "Operator");
            Com_Main_Teach.Items.Add(gMC.Language == eLanguage.Korean ? "엔지니어" : "Engineer");

            Com_Main_Teach.SelectedIndex = gLvl.MainTeach;
            Com_Main_IO.Items.Clear();
            Com_Main_IO.Items.Add(gMC.Language == eLanguage.Korean ? "작업자" : "Operator");
            Com_Main_IO.Items.Add(gMC.Language == eLanguage.Korean ? "엔지니어" : "Engineer");

            Com_Main_IO.SelectedIndex = gLvl.MainIO;
            Com_Main_Job.Items.Clear();
            Com_Main_Job.Items.Add(gMC.Language == eLanguage.Korean ? "작업자" : "Operator");
            Com_Main_Job.Items.Add(gMC.Language == eLanguage.Korean ? "엔지니어" : "Engineer");

            Com_Main_Job.SelectedIndex = gLvl.MainJob;
            Com_Main_Exit.Items.Clear();
            Com_Main_Exit.Items.Add(gMC.Language == eLanguage.Korean ? "작업자" : "Operator");
            Com_Main_Exit.Items.Add(gMC.Language == eLanguage.Korean ? "엔지니어" : "Engineer");

            Com_Main_Exit.SelectedIndex = gLvl.MainExit;
        }

        private void PasswordCheck()
        {
            try
            {
                if (txt_Current.Visible)
                {
                    switch (gMC.WorkLevel)
                    {
                        case 1:
                            if (txt_Current.Text != gMC.EngineerPassword)
                            {
                                txt_password.UseSystemPasswordChar = false;

                                if (gMC.Language == eLanguage.Korean)
                                    txt_password.Text = "패스워드 불일치";
                                else
                                    txt_password.Text = "Mismatch password";
                                return;
                            }
                            gMC.EngineerPassword = txt_password.Text;
                            break;
                    }

                    pan_LevelSelect.Visible = true;
                    txt_Current.Visible = false;
                    txt_password.Text = "";

                    if (gMC.Language == eLanguage.Korean)
                        btn_Enter.Text = "로그인";
                    else
                        btn_Enter.Text = "LOG-IN";

                    gData.SaveConfigData();
                }
                else
                {
                    switch (nSelectedIndex)
                    {
                        case 0:
                            LevelChange(0);
                            gData.SaveHMErrorLOG(eHMErrorEvent.LOGOUT);
                            this.Close();
                            gFrm.User = null;
                            break;

                        case 1:
                            if (txt_password.Text == gMC.EngineerPassword)
                            {
                                LevelChange(1);
                                gData.SaveHMErrorLOG(eHMErrorEvent.LOGIN);
                                this.Close();
                                gFrm.User = null;
                            }
                            else if (txt_password.Text == gMC.AdminPassword)
                            {
                                LevelChange(3);
                                this.Close();
                                gFrm.User = null;
                            }
                            else
                            {
                                txt_password.UseSystemPasswordChar = false;
                                if (gMC.Language == eLanguage.Korean)
                                    txt_password.Text = "패스워드 불일치";
                                else
                                    txt_password.Text = "Mismatch password";
                            }
                            break;
                    }
                }
            }
            catch
            {

            }
        }

        private void btn_Enter_Click(object sender, EventArgs e)
        {
            PasswordCheck();
        }

        private void btn_passwordchange_Click(object sender, EventArgs e)
        {
            txt_Current.Visible = true;
            txt_password.Visible = true;
            pan_LevelSelect.Visible = false;
            txt_Current.UseSystemPasswordChar = false;

            if (gMC.Language == eLanguage.Korean)
            {
                txt_Current.Text = "현재 패스워드";
                txt_password.Text = "새로운 패스워드";
                btn_Enter.Text = "변경";
            }
            else
            {
                txt_Current.Text = "Current Password";
                txt_password.Text = "New Password";
                btn_Enter.Text = "Change";
            }
        }

        private void txt_password_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                PasswordCheck();
            }
        }

        private void txt_Current_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txt_password.UseSystemPasswordChar = true;
                txt_password.Text = "";
            }
        }

        private void txt_password_DoubleClick(object sender, EventArgs e)
        {
            frmKeyboard mform = new frmKeyboard();

            mform.msValue = txt_password.Text;
            mform.mPasswordChr = true;
            mform.ShowDialog();

            txt_password.Text = mform.msValue;
        }

        private void txt_password_Click(object sender, EventArgs e)
        {
            txt_password.Text = "";
            txt_password.UseSystemPasswordChar = true;

            frmKeyboard mform = new frmKeyboard();

            mform.msValue = txt_password.Text;
            mform.mPasswordChr = true;
            mform.ShowDialog();

            txt_password.Text = mform.msValue;
        }

        public void PasswordShow()
        {

            txt_password.Text = "";
            txt_password.UseSystemPasswordChar = true;

            frmKeyboard mform = new frmKeyboard();

            mform.msValue = txt_password.Text;
            mform.mPasswordChr = true;
            mform.ShowDialog();

            txt_password.Text = mform.msValue;
            PasswordCheck();
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            try
            {
                gLvl.UserLvl = Com_LevelSet.SelectedIndex;
                gLvl.MainHistory = Com_Main_History.SelectedIndex;
                gLvl.MainSetUp = Com_Main_Setup.SelectedIndex;
                gLvl.MainTeach = Com_Main_Teach.SelectedIndex;
                gLvl.MainIO = Com_Main_IO.SelectedIndex;
                gLvl.MainJob = Com_Main_Job.SelectedIndex;
                gLvl.MainExit = Com_Main_Exit.SelectedIndex;
                btn_Save.Visible = false;
                pan_User.Visible = true;
                pan_LevelSet.Visible = false;
                btn_LvlSet.Visible = gMC.WorkLevel >= 0 ? true : false;
                gData.SaveUserLevel();
            }
            catch
            {

            }
        }

        private void txt_Current_Click(object sender, EventArgs e)
        {
            txt_Current.UseSystemPasswordChar = true;
            txt_Current.Text = "";

            frmKeyboard mform = new frmKeyboard();

            mform.msValue = txt_Current.Text;
            mform.mPasswordChr = true;
            mform.ShowDialog();

            txt_Current.Text = mform.msValue;
        }

        private void frmUser_FormClosed(object sender, FormClosedEventArgs e)
        {
            gFrm.Main.KeyPreview = true;
        }

        private void btn_Operator_Click(object sender, EventArgs e)
        {
            btn_Operator.BackColor = Color.GreenYellow;
            btn_Engineer.BackColor = Color.White;

            nSelectedIndex = 0;

            txt_password.Visible = false;
            txt_password.UseSystemPasswordChar = true;
            txt_password.Text = "";
        }

        private void btn_Engineer_Click(object sender, EventArgs e)
        {
            btn_Operator.BackColor = Color.White;
            btn_Engineer.BackColor = Color.GreenYellow;

            nSelectedIndex = 1;

            txt_password.Text = "";
            txt_password.Visible = true;
            txt_password.UseSystemPasswordChar = false;

            frmKeyboard mform = new frmKeyboard();

            mform.msValue = txt_password.Text;
            mform.mPasswordChr = true;
            mform.ShowDialog();

            txt_password.Text = mform.msValue;
            PasswordCheck();
        }
        private void txt_OPID_DoubleClick(object sender, EventArgs e)
        {
            frmKeyboard mform = new frmKeyboard();

            mform.msValue = txt_OPID.Text;
            mform.mPasswordChr = false;
            mform.ShowDialog();

            if (mform.msValue != "")
                txt_OPID.Text = mform.msValue;

            //PasswordCheck();
        }

        private void txt_OPID_Click(object sender, EventArgs e)
        {
            frmKeyboard mform = new frmKeyboard();

            mform.msValue = txt_OPID.Text;
            mform.mPasswordChr = false;
            mform.ShowDialog();

            if (mform.msValue != "")
                txt_OPID.Text = mform.msValue;
        }

        private void txt_OPID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (nSelectedIndex == 0)
                    PasswordCheck();
            }
        }
    }
}
