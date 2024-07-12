using System;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Data.OleDb;
using System.Diagnostics;

namespace Macro
{
    public partial class frmIOTest : Form
    {
        int m_nStep;
        Stopwatch m_Time = new Stopwatch();
        int[] m_nNum1 = new int[6];
        int[] m_nNum2 = new int[6];

        public frmIOTest()
        {
            InitializeComponent();
        }

        private void btn_Return_Click(object sender, EventArgs e)
        {
            Timer.Enabled = false;
            this.Close();
        }

        private void frmIOTest_Load(object sender, EventArgs e)
        {
            this.KeyPreview = true;

            txt_SlaveNum_0.Text = "";
            txt_BitNum_0.Text = "";

            txt_SlaveNum_1.Text = "";
            txt_BitNum_1.Text = "";

            txt_SlaveNum_2.Text = "";
            txt_BitNum_2.Text = "";

            txt_SlaveNum_3.Text = "";
            txt_BitNum_3.Text = "";

            txt_SlaveNum_4.Text = "";
            txt_BitNum_4.Text = "";

            txt_SlaveNum_5.Text = "";
            txt_BitNum_5.Text = "";

            txt_Time.Text = "1";

            Timer.Enabled = false;
        }

        private void frmIOTest_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                Timer.Enabled = false;
                this.Close();
            }
        }

        private void btn_Enter_Click(object sender, EventArgs e)
        {
            try
            {
                if (Timer.Enabled == true)
                {
                    btn_Enter.Text = "ON";
                    grp_IO.Enabled = true;
                    Timer.Enabled = false;
                }
                else
                {
                    btn_Enter.Text = "OFF";
                    grp_IO.Enabled = false;
                    int nPortNum;

                    if (chk_Use_0.Checked && (txt_SlaveNum_0.Text != "" && txt_BitNum_0.Text != ""))
                    {
                        nPortNum = GetOutputPortNo(string.Format($"{txt_SlaveNum_0.Text}OUT{txt_BitNum_0.Text}"));

                        if (nPortNum == -1)
                        {
                            chk_Use_0.Checked = false;
                        }
                        else
                        {
                            m_nNum1[0] = nPortNum;
                            m_nNum2[0] = nPortNum + 1;
                        }
                    }
                    else
                    {
                        txt_SlaveNum_0.Text = "";
                        txt_BitNum_0.Text = "";
                        chk_Use_0.Checked = false;
                    }
                    if (chk_Use_1.Checked && (txt_SlaveNum_1.Text != "" && txt_BitNum_1.Text != ""))
                    {
                        nPortNum = GetOutputPortNo(string.Format($"{txt_SlaveNum_1.Text}OUT{txt_BitNum_1.Text}"));

                        if (nPortNum == -1)
                        {
                            chk_Use_1.Checked = false;
                        }
                        else
                        {
                            m_nNum1[1] = nPortNum;
                            m_nNum2[1] = nPortNum + 1;
                        }
                    }
                    else
                    {
                        txt_SlaveNum_1.Text = "";
                        txt_BitNum_1.Text = "";
                        chk_Use_1.Checked = false;
                    }
                    if (chk_Use_2.Checked && (txt_SlaveNum_2.Text != "" && txt_BitNum_2.Text != ""))
                    {
                        nPortNum = GetOutputPortNo(string.Format($"{txt_SlaveNum_2.Text}OUT{txt_BitNum_2.Text}"));

                        if (nPortNum == -1)
                        {
                            chk_Use_2.Checked = false;
                        }
                        else
                        {
                            m_nNum1[2] = nPortNum;
                            m_nNum2[2] = nPortNum + 1;
                        }
                    }
                    else
                    {
                        txt_SlaveNum_2.Text = "";
                        txt_BitNum_2.Text = "";
                        chk_Use_2.Checked = false;
                    }
                    if (chk_Use_3.Checked && (txt_SlaveNum_3.Text != "" && txt_BitNum_3.Text != ""))
                    {
                        nPortNum = GetOutputPortNo(string.Format($"{txt_SlaveNum_3.Text}OUT{txt_BitNum_3.Text}"));

                        if (nPortNum == -1)
                        {
                            chk_Use_3.Checked = false;
                        }
                        else
                        {
                            m_nNum1[3] = nPortNum;
                            m_nNum2[3] = nPortNum + 1;
                        }
                    }
                    else
                    {
                        txt_SlaveNum_3.Text = "";
                        txt_BitNum_3.Text = "";
                        chk_Use_3.Checked = false;
                    }
                    if (chk_Use_4.Checked && (txt_SlaveNum_4.Text != "" && txt_BitNum_4.Text != ""))
                    {
                        nPortNum = GetOutputPortNo(string.Format($"{txt_SlaveNum_4.Text}OUT{txt_BitNum_4.Text}"));

                        if (nPortNum == -1)
                        {
                            chk_Use_4.Checked = false;
                        }
                        else
                        {
                            m_nNum1[4] = nPortNum;
                            m_nNum2[4] = nPortNum + 1;
                        }
                    }
                    else
                    {
                        txt_SlaveNum_4.Text = "";
                        txt_BitNum_4.Text = "";
                        chk_Use_4.Checked = false;
                    }
                    if (chk_Use_5.Checked && (txt_SlaveNum_5.Text != "" && txt_BitNum_5.Text != ""))
                    {
                        nPortNum = GetOutputPortNo(string.Format($"{txt_SlaveNum_5.Text}OUT{txt_BitNum_5.Text}"));

                        if (nPortNum == -1)
                        {
                            chk_Use_5.Checked = false;
                        }
                        else
                        {
                            m_nNum1[5] = nPortNum;
                            m_nNum2[5] = nPortNum + 1;
                        }
                    }
                    else
                    {
                        txt_SlaveNum_5.Text = "";
                        txt_BitNum_5.Text = "";
                        chk_Use_5.Checked = false;
                    }
                    Timer.Enabled = true;
                }
            }
            catch
            {
                Timer.Enabled = false;
            }
        }

        public int GetOutputPortNo(string sOutputName)
        {
            try
            {
                string sql = ("SELECT * FROM IO_Output" + " ORDER BY ID");

                OleDbCommand adoError = new OleDbCommand(sql);
                adoError.Connection = gMC.adoConn;
                OleDbDataReader mydata = adoError.ExecuteReader();

                int nPortNo = 0;
                while (mydata.Read())
                {
                    if (sOutputName == mydata.GetValue(1).ToString())
                        break;

                    nPortNo++;
                }

                return nPortNo;
            }
            catch
            {
                return -1;
            }

        }
        private void Timer_Tick(object sender, EventArgs e)
        {
            try
            {
                switch (m_nStep)
                {
                    case 0:
                        if (chkTest.Checked == false)
                        {
                            if (chk_Use_0.Checked && (txt_SlaveNum_0.Text != "" && txt_BitNum_0.Text != "")) gIO.OutPort(m_nNum1[0], true);
                            if (chk_Use_1.Checked && (txt_SlaveNum_1.Text != "" && txt_BitNum_1.Text != "")) gIO.OutPort(m_nNum1[1], true);
                            if (chk_Use_2.Checked && (txt_SlaveNum_2.Text != "" && txt_BitNum_2.Text != "")) gIO.OutPort(m_nNum1[2], true);
                            if (chk_Use_3.Checked && (txt_SlaveNum_3.Text != "" && txt_BitNum_3.Text != "")) gIO.OutPort(m_nNum1[3], true);
                            if (chk_Use_4.Checked && (txt_SlaveNum_4.Text != "" && txt_BitNum_4.Text != "")) gIO.OutPort(m_nNum1[4], true);
                            if (chk_Use_5.Checked && (txt_SlaveNum_5.Text != "" && txt_BitNum_5.Text != "")) gIO.OutPort(m_nNum1[5], true);
                        }
                        else
                        {
                            if (chk_Use_0.Checked && (txt_SlaveNum_0.Text != "" && txt_BitNum_0.Text != ""))
                            {
                                gIO.OutPort(m_nNum1[0], true);
                                gIO.OutPort(m_nNum2[0], false);
                            }
                            if (chk_Use_1.Checked && (txt_SlaveNum_1.Text != "" && txt_BitNum_1.Text != ""))
                            {
                                gIO.OutPort(m_nNum1[1], true);
                                gIO.OutPort(m_nNum2[1], false);
                            }
                            if (chk_Use_2.Checked && (txt_SlaveNum_2.Text != "" && txt_BitNum_2.Text != ""))
                            {
                                gIO.OutPort(m_nNum1[2], true);
                                gIO.OutPort(m_nNum2[2], false);
                            }
                            if (chk_Use_3.Checked && (txt_SlaveNum_3.Text != "" && txt_BitNum_3.Text != ""))
                            {
                                gIO.OutPort(m_nNum1[3], true);
                                gIO.OutPort(m_nNum2[3], false);
                            }
                            if (chk_Use_4.Checked && (txt_SlaveNum_4.Text != "" && txt_BitNum_4.Text != ""))
                            {
                                gIO.OutPort(m_nNum1[4], true);
                                gIO.OutPort(m_nNum2[4], false);
                            }
                            if (chk_Use_5.Checked && (txt_SlaveNum_5.Text != "" && txt_BitNum_5.Text != ""))
                            {
                                gIO.OutPort(m_nNum1[5], true);
                                gIO.OutPort(m_nNum2[5], false);
                            }
                        }

                        m_Time.Restart();
                        break;

                    case 1:
                        if (m_Time.ElapsedMilliseconds < (Convert.ToDouble(txt_Time.Text) * 1000)) return;
                        break;

                    case 2:
                        if (chkTest.Checked == false)
                        {
                            if (chk_Use_0.Checked && (txt_SlaveNum_0.Text != "" && txt_BitNum_0.Text != "")) gIO.OutPort(m_nNum1[0], false);
                            if (chk_Use_1.Checked && (txt_SlaveNum_1.Text != "" && txt_BitNum_1.Text != "")) gIO.OutPort(m_nNum1[1], false);
                            if (chk_Use_2.Checked && (txt_SlaveNum_2.Text != "" && txt_BitNum_2.Text != "")) gIO.OutPort(m_nNum1[2], false);
                            if (chk_Use_3.Checked && (txt_SlaveNum_3.Text != "" && txt_BitNum_3.Text != "")) gIO.OutPort(m_nNum1[3], false);
                            if (chk_Use_4.Checked && (txt_SlaveNum_4.Text != "" && txt_BitNum_4.Text != "")) gIO.OutPort(m_nNum1[4], false);
                            if (chk_Use_5.Checked && (txt_SlaveNum_5.Text != "" && txt_BitNum_5.Text != "")) gIO.OutPort(m_nNum1[5], false);
                        }
                        else
                        {
                            if (chk_Use_0.Checked && (txt_SlaveNum_0.Text != "" && txt_BitNum_0.Text != ""))
                            {
                                gIO.OutPort(m_nNum1[0], false);
                                gIO.OutPort(m_nNum2[0], true);
                            }
                            if (chk_Use_1.Checked && (txt_SlaveNum_1.Text != "" && txt_BitNum_1.Text != ""))
                            {
                                gIO.OutPort(m_nNum1[1], false);
                                gIO.OutPort(m_nNum2[1], true);
                            }
                            if (chk_Use_2.Checked && (txt_SlaveNum_2.Text != "" && txt_BitNum_2.Text != ""))
                            {
                                gIO.OutPort(m_nNum1[2], false);
                                gIO.OutPort(m_nNum2[2], true);
                            }
                            if (chk_Use_3.Checked && (txt_SlaveNum_3.Text != "" && txt_BitNum_3.Text != ""))
                            {
                                gIO.OutPort(m_nNum1[3], false);
                                gIO.OutPort(m_nNum2[3], true);
                            }
                            if (chk_Use_4.Checked && (txt_SlaveNum_4.Text != "" && txt_BitNum_4.Text != ""))
                            {
                                gIO.OutPort(m_nNum1[4], false);
                                gIO.OutPort(m_nNum2[4], true);
                            }
                            if (chk_Use_5.Checked && (txt_SlaveNum_5.Text != "" && txt_BitNum_5.Text != ""))
                            {
                                gIO.OutPort(m_nNum1[5], false);
                                gIO.OutPort(m_nNum2[5], true);
                            }
                        }
                        m_Time.Restart();
                        break;

                    case 3:
                        if (m_Time.ElapsedMilliseconds < (Convert.ToDouble(txt_Time.Text) * 1000)) return;

                        break;

                    case 4:
                        m_nStep = 0;
                        return;

                    default:
                        m_nStep = 0;
                        return;
                }

                m_nStep++;
            }
            catch
            {
                Timer.Enabled = false;
            }
        }

        private void btn_Contiruous_Click(object sender, EventArgs e)
        {
            if (txt_SlaveNum_0.Text == "" || txt_BitNum_0.Text == "") return;

            chk_Use_0.Checked = true;
            chk_Use_1.Checked = true;
            chk_Use_2.Checked = true;
            chk_Use_3.Checked = true;
            chk_Use_4.Checked = true;
            chk_Use_5.Checked = true;

            txt_SlaveNum_5.Text = txt_SlaveNum_4.Text = txt_SlaveNum_3.Text = txt_SlaveNum_2.Text = txt_SlaveNum_1.Text = txt_SlaveNum_0.Text;
            int n = Convert.ToInt32(txt_BitNum_0.Text);

            txt_BitNum_1.Text = (n + 1).ToString("D2");
            txt_BitNum_2.Text = (n + 2).ToString("D2");
            txt_BitNum_3.Text = (n + 3).ToString("D2");
            txt_BitNum_4.Text = (n + 4).ToString("D2");
            txt_BitNum_5.Text = (n + 5).ToString("D2");
        }
    }
}
