using System;
using System.Windows.Forms;
using System.IO;
using System.Text;
using System.Runtime.InteropServices;

namespace Macro
{
    public partial class frmJob : Form
    {
        int nPartNum;
        string sDeviceName;

        public frmJob()
        {
            InitializeComponent();
        }

        private void btn_Return_Click(object sender, EventArgs e)
        {
            gData.SaveHMErrorLOG(eHMErrorEvent.MAIN);
            this.Close();

            gFrm.Job = null;
        }

        private void frmJob_Load(object sender, EventArgs e)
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
                btn_Open.Text = "OPEN";
                btn_Save.Text = "SAVE AS";
                btn_Delete.Text = "DELETE";
                btn_Return.Text = "RETURN";
            }

            this.KeyPreview = true;
            LoadJobFile();
        }

        private void frmJob_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();

                gFrm.Job = null;
            }
        }

        public void LoadJobFile()
        {
            FileInfo FI;
            job_List.Items.Clear();
            foreach (string file in Directory.GetFiles(gDir.Data))
            {
                FI = new FileInfo(file);

                if (FI.Name.Substring(FI.Name.Length - 4) == ".dat")
                    job_List.Items.Add(FI.Name.Substring(0, FI.Name.Length - 4));
            }
            lbl_Device.Text = gMC.LastDevice;
        }

        private void btn_Open_Click(object sender, EventArgs e)
        {
            grp_Caution.Visible = true;
            lbl_Msg.Text = "Open File Name";

            nPartNum = 1;
            txt_FileName.Text = sDeviceName;
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            grp_Caution.Visible = true;
            lbl_Msg.Text = "Save As File Name";

            nPartNum = 2;
            txt_FileName.Text = sDeviceName;
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            grp_Caution.Visible = true;
            lbl_Msg.Text = "Delete File Name";

            nPartNum = 3;
            txt_FileName.Text = sDeviceName;
        }

        private void btn_Caution_Ok_Click(object sender, EventArgs e)
        {
            string m_sSortData;
            switch (nPartNum)
            {
                case 0:
                    // New
                    if (txt_FileName.Text == "") return;

                    m_sSortData = txt_FileName.Text.Length < 4 ? txt_FileName.Text + ".dat" : txt_FileName.Text;

                    if (m_sSortData.Substring(m_sSortData.Length - 4, 4) != ".dat")
                    {
                        m_sSortData += ".dat";
                    }

                    if (File.Exists(gDir.Data + "\\" + m_sSortData))
                    {
                        txt_FileName.Text = string.Empty;
                        lbl_Msg.Visible = true;
                        if (gMC.Language == eLanguage.Korean)
                            lbl_Msg.Text = "동일 모델 파일이 존재 합니다.";
                        else
                            lbl_Msg.Text = "The same model file exists.";
                        return;
                    }

                    gData.LoadData(m_sSortData);
                    lbl_Device.Text = gMC.LastDevice;
                    break;

                case 1:
                    // Open
                    if (txt_FileName.Text == "") return;

                    m_sSortData = txt_FileName.Text.Length < 4 ? txt_FileName.Text + ".dat" : txt_FileName.Text;

                    if (m_sSortData.Substring(m_sSortData.Length - 4, 4) != ".dat")
                    {
                        m_sSortData += ".dat";
                    }

                    if (File.Exists(gDir.Data + "\\" + m_sSortData) == false)
                    {
                        txt_FileName.Text = string.Empty;
                        lbl_Msg.Visible = true;
                        if (gMC.Language == eLanguage.Korean)
                            lbl_Msg.Text = "파일을 찾을 수 없습니다.";
                        else
                            lbl_Msg.Text = "Can not find this file";
                        return;
                    }

                    gData.LoadData(m_sSortData);

                    lbl_Device.Text = gMC.LastDevice;

                    gData.SaveHMErrorLOG(eHMErrorEvent.MODEL_CHANGE);
                    this.Close();
                    gFrm.Job = null;
                    break;

                case 2:
                    // Save As
                    if (txt_FileName.Text == "") return;

                    m_sSortData = txt_FileName.Text.Length < 4 ? txt_FileName.Text + ".dat" : txt_FileName.Text;

                    if (m_sSortData.Substring(m_sSortData.Length - 4, 4) != ".dat")
                    {
                        m_sSortData += ".dat";
                    }

                    if (File.Exists(gDir.Data + "\\" + m_sSortData))
                    {
                        txt_FileName.Text = string.Empty;
                        lbl_Msg.Visible = true;
                        if (gMC.Language == eLanguage.Korean)
                            lbl_Msg.Text = "동일 모델 파일이 존재 합니다.";
                        else
                            lbl_Msg.Text = "The same model file exists.";
                        return;
                    }

                    gData.SaveData(m_sSortData);
                    gData.SaveVisionData(m_sSortData);

                    try
                    {
                        string sLastPath = gDir.Data + "\\" + gMC.LastDevice.Substring(0, gMC.LastDevice.Length - 4);
                        string sCreatePath = gDir.Data + "\\" + m_sSortData.Substring(0, m_sSortData.Length - 4);

                        gUtil.CopyAllFile(sLastPath, sCreatePath);
                    }
                    catch
                    {

                    }

                    lbl_Device.Text = gMC.LastDevice;

                    gData.SaveHMErrorLOG(eHMErrorEvent.MODEL_ADD);
                    break;

                case 3:
                    // Delete
                    if (txt_FileName.Text == "") return;
                    if (txt_FileName.Text == gMC.LastDevice)
                    {
                        txt_FileName.Text = string.Empty;
                        lbl_Msg.Visible = true;
                        if (gMC.Language == eLanguage.Korean)
                            lbl_Msg.Text = "현재 모델을 삭제 할 수 없습니다.";
                        else
                            lbl_Msg.Text = "Can not delete current model.";
                        return;
                    }

                    m_sSortData = txt_FileName.Text.Length < 4 ? txt_FileName.Text + ".dat" : txt_FileName.Text;

                    if (m_sSortData.Substring(m_sSortData.Length - 4, 4) != ".dat")
                    {
                        m_sSortData += ".dat";
                    }

                    if (File.Exists(gDir.Data + "\\" + m_sSortData) == false)
                    {
                        txt_FileName.Text = string.Empty;
                        lbl_Msg.Visible = true;

                        if (gMC.Language == eLanguage.Korean)
                            lbl_Msg.Text = "파일을 찾을 수 없습니다.";
                        else
                            lbl_Msg.Text = "Can not find this file";
                        return;
                    }

                    File.Delete(gDir.Data + ("\\" + m_sSortData));

                    gData.SaveHMErrorLOG(eHMErrorEvent.MODEL_DELETE);
                    break;
            }

            grp_Caution.Visible = false;
            LoadJobFile();

        }

        private void btn_Caution_Cancle_Click(object sender, EventArgs e)
        {
            grp_Caution.Visible = false;
        }

        private void job_List_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (job_List.SelectedItem == null) return;

            sDeviceName = job_List.SelectedItem.ToString();
        }

        private void txt_FileName_DoubleClick(object sender, EventArgs e)
        {
            frmKeyboard mform = new frmKeyboard();

            mform.msValue = txt_FileName.Text;
            mform.mPasswordChr = true;
            mform.ShowDialog();

            txt_FileName.Text = mform.msValue;
        }

        private void frmJob_FormClosed(object sender, FormClosedEventArgs e)
        {
            gFrm.Job = null;
        }
    }
}
