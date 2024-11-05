using System;
using System.Drawing;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using System.Data.OleDb;
using System.IO;
using System.Collections.Generic;
using System.Drawing.Drawing2D;

namespace Macro
{
    public partial class frmHistory : Form
    {
        private static List<ProductData> ProductDatas = new List<ProductData>();
        private static List<ErrorData> ErrorDatas = new List<ErrorData>();
        enum eSeach { Decending, Device, LotID, Code, Date, Ascending };
        enum eDrawChart { Product, ErrorCode, ErrorDate };
        public frmHistory()
        {
            InitializeComponent();
            TabHistory.DrawMode = TabDrawMode.OwnerDrawFixed;

            this.SetStyle(ControlStyles.DoubleBuffer, true);
            this.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            this.SetStyle(ControlStyles.UserPaint, true);
        }
        private static void SetDoubleBuffering(System.Windows.Forms.Control control, bool value)
        {
            System.Reflection.PropertyInfo controlProperty = typeof(System.Windows.Forms.Control)
                .GetProperty("DoubleBuffered", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            controlProperty.SetValue(control, value, null);
        }
        private void frmHistory_Load(object sender, EventArgs e)
        {
            SetDoubleBuffering(DataGrid_Product, true);
            SetDoubleBuffering(DataGrid_Error, true);
            SetDoubleBuffering(DataGrid_ErrorList, true);

            if (gMC.Language == eLanguage.English)
            {
                lbl_0.Text = "Search LOT ID";
                lbl_1.Text = "Search Date";
                lbl_2.Text = "Search Code";
                lbl_3.Text = "Search Date";
                lbl_4.Text = "Top :";
                lbl_5.Text = "Search Code";
                btn_Report.Text = "Report";
                btn_PModel.Text = "Search";
                btn_PDate.Text = "Search";
                btn_EDCode.Text = "Search";
                btn_EDDate.Text = "Search";
                btn_ELCode.Text = "Search";

                btn_PAllView.Text = "All View";
                btn_EDAllView.Text = "All View";
                btn_ELAllView.Text = "All View";

                btn_PSave.Text = "Save";
                btn_EDSave.Text = "Save";
                btn_ELSave.Text = "Save";

                btn_PDelete.Text = "Delete";
                btn_EDDelete.Text = "Delete";

                btn_EDGraph.Text = "Graph";

                btn_Return.Text = "RETURN";

                TabProduct.Text = "PRODUCT";
                TabErrorData.Text = "ERROR DATA";
                TabErrorList.Text = "ERROR LIST";
            }

            PDateF.Text = DateTime.Now.ToShortDateString();
            PDateT.Text = DateTime.Now.ToShortDateString();
            PTimeF.Value = 0;
            PTimeT.Value = 23;
            DataGrid_Product.EditMode = DataGridViewEditMode.EditProgrammatically;

            EDateF.Text = DateTime.Now.ToShortDateString();
            EDateT.Text = DateTime.Now.ToShortDateString();
            ETimeF.Value = 0;
            ETimeT.Value = 23;
            DataGrid_Error.EditMode = DataGridViewEditMode.EditProgrammatically;

            TabHistory.TabPages.Remove(TabProduct);

            DateTime dtDateF = Convert.ToDateTime(PDateF.Value);
            DateTime dtDateT = Convert.ToDateTime(PDateT.Value);

            //LoadProduction(eSeach.Date, "", dtDateF.ToString("d") + " " + PTimeF.Value + ":00:00", dtDateT.ToString("d") + " " + PTimeT.Value + ":59:59");
            LoadErrorData(eSeach.Date, 0, dtDateF.ToString("d") + " " + ETimeF.Value + ":00:00", dtDateT.ToString("d") + " " + ETimeT.Value + ":59:59", "");

            ChartOn(false);
            DataGrid_Error.EditMode = DataGridViewEditMode.EditProgrammatically;
            this.KeyPreview = true;
            gMC.Window = WindowID.ID_HISTORY;
        }

        private void frmHistory_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();

                gMC.Window = WindowID.ID_MAIN;
                gFrm.Main.KeyPreview = true;
            }
        }
        private void CmdTab_Selected(object sender, TabControlEventArgs e)
        {
            if (TabHistory.SelectedTab.Name == "TabProduct")
            {
                DateTime dtDateF = Convert.ToDateTime(PDateF.Value);
                DateTime dtDateT = Convert.ToDateTime(PDateT.Value);

                LoadProduction(eSeach.Date, "", dtDateF.ToString("d") + " " + PTimeF.Value + ":00:00", dtDateT.ToString("d") + " " + PTimeT.Value + ":59:59");

                ChartOn(false);
                DataGrid_Product.EditMode = DataGridViewEditMode.EditProgrammatically;
            }
            else if (TabHistory.SelectedTab.Name == "TabErrorData")
            {
                DateTime dtDateF = Convert.ToDateTime(EDateF.Value);
                DateTime dtDateT = Convert.ToDateTime(EDateT.Value);

                LoadErrorData(eSeach.Date, 0, dtDateF.ToString("d") + " " + ETimeF.Value + ":00:00", dtDateT.ToString("d") + " " + ETimeT.Value + ":59:59", "");

                ChartOn(false);
                DataGrid_Error.EditMode = DataGridViewEditMode.EditProgrammatically;
            }
            else if (TabHistory.SelectedTab.Name == "TabErrorList")
            {
                LoadErrorList();
                ChartOn(false);
                DataGrid_ErrorList.EditMode = DataGridViewEditMode.EditOnKeystroke;
            }
        }

        private void btn_Return_Click(object sender, EventArgs e)
        {
            gData.SaveHMErrorLOG(eHMErrorEvent.MAIN);
            this.Close();

            gMC.Window = WindowID.ID_MAIN;
            gFrm.Main.KeyPreview = true;
        }

        private void btn_PCombo_Click(object sender, EventArgs e)
        {
            if (txt_SortData.Text == "") return;

            LoadProduction(eSeach.LotID, txt_SortData.Text);

            ChartOn(false);
        }

        private void btn_PDate_Click(object sender, EventArgs e)
        {
            DateTime dtDateF = Convert.ToDateTime(PDateF.Value);
            DateTime dtDateT = Convert.ToDateTime(PDateT.Value);

            LoadProduction(eSeach.Date, "", dtDateF.ToString("d") + " " + PTimeF.Value + ":00:00", dtDateT.ToString("d") + " " + PTimeT.Value + ":59:59");
        }

        private void btn_PSave_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog1 = new SaveFileDialog();
            saveFileDialog1.Filter = "Excel files (*.xls)|*.xls";
            saveFileDialog1.FilterIndex = 2;
            saveFileDialog1.RestoreDirectory = true;
            saveFileDialog1.InitialDirectory = gDir.History;
            if ((saveFileDialog1.ShowDialog() == DialogResult.OK))
            {
                if (saveFileDialog1.FileName != "")
                {
                    if ((saveFileDialog1.FileName.IndexOf(".xls") + 1) != 0)
                    {
                        SaveExcel(saveFileDialog1.FileName);
                    }
                    else
                    {
                        SaveExcel((saveFileDialog1.FileName + ".xls"));
                    }
                }
            }
            if (picChart_Product.Visible)
            {
                picChart_Product.Image.Save(saveFileDialog1.FileName.Substring(0, (saveFileDialog1.FileName.Length - 4)) + ".jpg", System.Drawing.Imaging.ImageFormat.Jpeg);
            }
        }

        private void btn_PAllView_Click(object sender, EventArgs e)
        {
            LoadProduction();
            ChartOn(false);
        }

        private void btn_PDelete_Click(object sender, EventArgs e)
        {
            gUtil.MsgBox("Do you want to Delete Production Data?", 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);
            if (gMsg.MsgCancle)
            {
                return;
            }

            string mSaveData = DateTime.Today.ToString();
            SaveExcel(gDir.History + "\\" + mSaveData + "_ProductData.xls");
            string sql = ("DELETE * FROM Production" + " Where DEVICENAME");
            OleDbCommand adoError = new OleDbCommand(sql);
            adoError.Connection = gMC.adoConn;
            adoError.ExecuteNonQuery();
            LoadProduction();
            ChartOn(false);
        }

        private void btn_EDCode_Click(object sender, EventArgs e)
        {
            if (txt_ErrData.Text == "") return;
            LoadErrorData(eSeach.Code, Convert.ToInt32(txt_ErrData.Text));
            ChartOn(false);
        }

        private void btn_EDDate_Click(object sender, EventArgs e)
        {
            DateTime dtDateF = Convert.ToDateTime(EDateF.Value);
            DateTime dtDateT = Convert.ToDateTime(EDateT.Value);

            LoadErrorData(eSeach.Date, 0, dtDateF.ToString("d") + " " + ETimeF.Value + ":00:00", dtDateT.ToString("d") + " " + ETimeT.Value + ":59:59", "");
        }

        private void btn_EDGraph_Click(object sender, EventArgs e)
        {
            DateTime dtDateF = Convert.ToDateTime(EDateF.Value);
            DateTime dtDateT = Convert.ToDateTime(EDateT.Value);

            LoadErrorGraph(dtDateF.ToString("d") + " " + ETimeF.Value + ":00:00", dtDateT.ToString("d") + " " + ETimeT.Value + ":59:59");
        }

        private void btn_EDSave_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog1 = new SaveFileDialog();
            saveFileDialog1.Filter = "Excel files (*.xls)|*.xls";
            saveFileDialog1.FilterIndex = 2;
            saveFileDialog1.RestoreDirectory = true;
            saveFileDialog1.InitialDirectory = gDir.History;
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                if (saveFileDialog1.FileName != "")
                {
                    if ((saveFileDialog1.FileName.IndexOf(".xls") + 1) != 0)
                    {
                        SaveExcel(saveFileDialog1.FileName);
                    }
                    else
                    {
                        SaveExcel(saveFileDialog1.FileName + ".xls");
                    }
                    if (picChart_Error.Visible)
                    {
                        picChart_Error.Image.Save(saveFileDialog1.FileName.Substring(0, saveFileDialog1.FileName.Length - 4) + ".jpg", System.Drawing.Imaging.ImageFormat.Jpeg);
                    }
                }
            }

        }

        private void btn_EDAllView_Click(object sender, EventArgs e)
        {
            LoadErrorData();
            ChartOn(false);
        }

        private void btn_EDDelete_Click(object sender, EventArgs e)
        {
            gUtil.MsgBox("Do you want to Delete Error Data?", 0, TitleType.MsgConfirm, FormType.Modal, BtnType.YesNo);
            if (!gMsg.MsgOk) return;

            string mSaveData = DateTime.Today.ToString();
            SaveExcel(gDir.History + "\\" + mSaveData + "_ErrorData.xls");

            string sql = ("DELETE * FROM ErrorData" + " Where Code >= 0");
            OleDbCommand adoError = new OleDbCommand(sql);
            adoError.Connection = gMC.adoConn;
            adoError.ExecuteNonQuery();

            LoadErrorData();
            ChartOn(false);
        }

        private void btn_ELCode_Click(object sender, EventArgs e)
        {
            if (txt_ErrCode.Text == "") return;

            LoadErrorList(eSeach.Code, Convert.ToInt32(txt_ErrCode.Text));
            ChartOn(false);
        }

        private void btn_ELSave_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog1 = new SaveFileDialog();
            saveFileDialog1.Filter = "Excel files (*.xls)|*.xls";
            saveFileDialog1.FilterIndex = 2;
            saveFileDialog1.RestoreDirectory = true;
            saveFileDialog1.InitialDirectory = gDir.History;
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                SaveExcel(saveFileDialog1.FileName);
            }
        }

        private void btn_ELAllView_Click(object sender, EventArgs e)
        {
            LoadErrorList();
            ChartOn(false);
        }

        private void LoadProduction(eSeach nType = 0, string sTextData = "", string sFromDate = "", string sToDate = "")
        {
            try
            {
                OleDbDataReader mydata;
                int i;
                string sql = "";

                DataGrid_Product.Columns.Clear();
                DataGrid_Product.Columns.Add("Lot ID", "Lot ID");
                DataGrid_Product.Columns.Add("Company", "Company");
                DataGrid_Product.Columns.Add("EEEER", "EEEER");
                DataGrid_Product.Columns.Add("Start Time", "Start Time");
                DataGrid_Product.Columns.Add("End Time", "End Time");
                DataGrid_Product.Columns.Add("Total", "Total");
                DataGrid_Product.Columns.Add("Load", "Load");
                DataGrid_Product.Columns.Add("Unload", "Unload");
                DataGrid_Product.Columns.Add("NG", "NG");
                DataGrid_Product.Columns.Add("Tray In", "Tray In");
                DataGrid_Product.Columns.Add("Tray Out", "Tray Out");

                DataGrid_Product.Columns[0].Width = 120;
                DataGrid_Product.Columns[1].Width = 80;
                DataGrid_Product.Columns[2].Width = 80;
                DataGrid_Product.Columns[3].Width = 150;
                DataGrid_Product.Columns[4].Width = 150;
                DataGrid_Product.Columns[5].Width = 60;
                DataGrid_Product.Columns[6].Width = 60;
                DataGrid_Product.Columns[7].Width = 60;
                DataGrid_Product.Columns[8].Width = 60;
                DataGrid_Product.Columns[9].Width = 80;
                DataGrid_Product.Columns[10].Width = 90;

                DataGrid_Product.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(64, 64, 64);
                DataGrid_Product.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                DataGrid_Product.RowHeadersDefaultCellStyle.BackColor = Color.FromArgb(64, 64, 64);
                DataGrid_Product.RowHeadersDefaultCellStyle.ForeColor = Color.White;

                DataGrid_Product.EnableHeadersVisualStyles = false;

                switch (nType)
                {
                    case eSeach.Decending:
                        sql = "SELECT * FROM Production" + " ORDER BY START DESC";
                        break;
                    case eSeach.Device:
                        sql = "SELECT * FROM Production" + " ORDER BY START DESC";
                        break;
                    case eSeach.LotID:
                        sql = "SELECT * FROM Production Where LOTID = '" + sTextData + "'" + " ORDER BY START DESC"; ;
                        break;
                    case eSeach.Date:
                        sql = "SELECT * FROM Production" + " Where START >= # " + sFromDate + " # AND STOP <= # " + sToDate + " #" + " ORDER BY START DESC";
                        break;
                }

                OleDbCommand adoError = new OleDbCommand(sql);

                adoError.Connection = gMC.adoConn;
                mydata = adoError.ExecuteReader();
                i = 0;
                while (mydata.Read())
                {
                    if (nType == eSeach.Device)
                    {
                        if (mydata.GetValue(0).ToString() == sTextData)
                        {
                            DataGrid_Product.Rows.Add();
                            DataGrid_Product.Rows[i].Cells[0].Value = mydata.GetValue(0);
                            DataGrid_Product.Rows[i].Cells[1].Value = mydata.GetValue(1);
                            DataGrid_Product.Rows[i].Cells[2].Value = mydata.GetValue(2);
                            DataGrid_Product.Rows[i].Cells[3].Value = mydata.GetValue(3);
                            DataGrid_Product.Rows[i].Cells[4].Value = mydata.GetValue(4);
                            DataGrid_Product.Rows[i].Cells[5].Value = mydata.GetValue(5);
                            DataGrid_Product.Rows[i].Cells[6].Value = mydata.GetValue(6);
                            DataGrid_Product.Rows[i].Cells[7].Value = mydata.GetValue(7);
                            DataGrid_Product.Rows[i].Cells[8].Value = mydata.GetValue(8);
                            DataGrid_Product.Rows[i].Cells[9].Value = mydata.GetValue(9);
                            DataGrid_Product.Rows[i].Cells[10].Value = mydata.GetValue(10);
                            i++;
                        }
                    }
                    else if (nType == eSeach.LotID)
                    {
                        if (mydata.GetValue(0).ToString() == sTextData)
                        {
                            DataGrid_Product.Rows.Add();
                            DataGrid_Product.Rows[i].Cells[0].Value = mydata.GetValue(0);
                            DataGrid_Product.Rows[i].Cells[1].Value = mydata.GetValue(1);
                            DataGrid_Product.Rows[i].Cells[2].Value = mydata.GetValue(2);
                            DataGrid_Product.Rows[i].Cells[3].Value = mydata.GetValue(3);
                            DataGrid_Product.Rows[i].Cells[4].Value = mydata.GetValue(4);
                            DataGrid_Product.Rows[i].Cells[5].Value = mydata.GetValue(5);
                            DataGrid_Product.Rows[i].Cells[6].Value = mydata.GetValue(6);
                            DataGrid_Product.Rows[i].Cells[7].Value = mydata.GetValue(7);
                            DataGrid_Product.Rows[i].Cells[8].Value = mydata.GetValue(8);
                            DataGrid_Product.Rows[i].Cells[9].Value = mydata.GetValue(9);
                            DataGrid_Product.Rows[i].Cells[10].Value = mydata.GetValue(10);
                            i++;
                        }
                    }
                    else
                    {
                        DataGrid_Product.Rows.Add();

                        DataGrid_Product.Rows[i].Cells[0].Value = mydata.GetValue(0);
                        DataGrid_Product.Rows[i].Cells[1].Value = mydata.GetValue(1);
                        DataGrid_Product.Rows[i].Cells[2].Value = mydata.GetValue(2);
                        DataGrid_Product.Rows[i].Cells[3].Value = mydata.GetValue(3);
                        DataGrid_Product.Rows[i].Cells[4].Value = mydata.GetValue(4);
                        DataGrid_Product.Rows[i].Cells[5].Value = mydata.GetValue(5);
                        DataGrid_Product.Rows[i].Cells[6].Value = mydata.GetValue(6);
                        DataGrid_Product.Rows[i].Cells[7].Value = mydata.GetValue(7);
                        DataGrid_Product.Rows[i].Cells[8].Value = mydata.GetValue(8);
                        DataGrid_Product.Rows[i].Cells[9].Value = mydata.GetValue(9);
                        DataGrid_Product.Rows[i].Cells[10].Value = mydata.GetValue(10);
                        i++;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.Print(ex.Message);
            }

        }

        private void LoadErrorData(eSeach nType = 0, int nCode = 0, string sFromDate = "", string sToDate = "", string sName = "")
        {
            try
            {
                OleDbDataReader mydata;
                string sql = "";

                DataGrid_Error.Columns.Clear();
                DataGrid_Error.Columns.Add("Code", "CODE");
                DataGrid_Error.Columns.Add("Type", "TYPE");
                DataGrid_Error.Columns.Add("Name", "ERROR NAME");
                DataGrid_Error.Columns.Add("START", "START");
                DataGrid_Error.Columns.Add("STOP", "STOP");
                DataGrid_Error.Columns.Add("TOTAL", "ERROR TIME(Sec)");
                DataGrid_Error.Columns[0].Width = 50;
                DataGrid_Error.Columns[1].Width = 80;
                DataGrid_Error.Columns[2].Width = 400;
                DataGrid_Error.Columns[3].Width = 180;
                DataGrid_Error.Columns[4].Width = 180;
                DataGrid_Error.Columns[5].Width = 200;

                DataGrid_Error.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(64, 64, 64);
                DataGrid_Error.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                DataGrid_Error.RowHeadersDefaultCellStyle.BackColor = Color.FromArgb(64, 64, 64);
                DataGrid_Error.RowHeadersDefaultCellStyle.ForeColor = Color.White;

                DataGrid_Error.EnableHeadersVisualStyles = false;
                switch (nType)
                {
                    case eSeach.Decending:
                        sql = "SELECT * FROM ErrorData" + " ORDER BY START DESC";
                        break;
                    case eSeach.Code:
                        sql = "SELECT * FROM ErrorData" + " Where CODE = " + nCode + "";
                        break;
                    case eSeach.Date:
                        sql = "SELECT * FROM ErrorData" + " Where START >= # " + sFromDate + " # AND STOP <= # " + sToDate + " #";
                        break;
                }

                OleDbCommand adoError = new OleDbCommand(sql);
                adoError.Connection = gMC.adoConn;
                mydata = adoError.ExecuteReader();

                int i = 0;
                int nTotalTime = 0;
                int nCodeNum = 0;

                while (mydata.Read())
                {
                    nCodeNum = Convert.ToInt32(mydata.GetValue(0).ToString());

                    DataGrid_Error.Rows.Add();
                    DataGrid_Error.Rows[i].Cells[0].Value = mydata.GetValue(0);
                    if (gMC.ErrorLevel[nCodeNum] == 1)
                    {
                        DataGrid_Error.Rows[i].Cells[1].Value = "MESSAGE";
                    }
                    else if (gMC.ErrorLevel[nCodeNum] == 2)
                    {
                        DataGrid_Error.Rows[i].Cells[1].Value = "WARNING";
                    }
                    else if (gMC.ErrorLevel[nCodeNum] == 3)
                    {
                        DataGrid_Error.Rows[i].Cells[1].Value = "ERROR";
                    }

                    DataGrid_Error.Rows[i].Cells[2].Value = mydata.GetValue(1);
                    DataGrid_Error.Rows[i].Cells[3].Value = mydata.GetValue(2);
                    DataGrid_Error.Rows[i].Cells[4].Value = mydata.GetValue(3);
                    DataGrid_Error.Rows[i].Cells[5].Value = mydata.GetValue(4);
                    nTotalTime = nTotalTime + int.Parse(mydata.GetValue(4).ToString());
                    i++;
                }
            }
            catch
            {

            }

        }

        public void LoadErrorGraph(string sFromDate, string sToDate)
        {
            try
            {
                OleDbDataReader mydata;
                int iTotCnt = 0;
                bool bDataChk = false;
                string sql = "";

                if (sFromDate == "" || sToDate == "")
                    sql = "SELECT * FROM ErrorData" + " Where CODE >= 0";
                else
                    sql = "SELECT * FROM ErrorData" + " Where START >= # " + sFromDate + " # AND STOP <= # " + sToDate + " #";

                OleDbCommand adoError = new OleDbCommand(sql);
                adoError.Connection = gMC.adoConn;
                mydata = adoError.ExecuteReader();

                ErrorDatas.Clear();

                while (mydata.Read())
                {
                    bDataChk = true;
                    int nID = int.Parse(mydata.GetValue(0).ToString());
                    string sGrade = gMC.ErrorLevel[nID].ToString();
                    DateTime date = Convert.ToDateTime(mydata.GetValue(2));

                    if (sGrade == "1") sGrade = "MESSAGE";
                    else if (sGrade == "2") sGrade = "WARNING";
                    else if (sGrade == "3") sGrade = "ERROR";

                    string sErrorName = mydata.GetValue(1).ToString();

                    int index = ErrorDatas.FindIndex(r => r.ID == nID);

                    if (index == -1)
                    {
                        ErrorData newRecord = new ErrorData(nID, sGrade, sErrorName, 1, date);
                        ErrorDatas.Add(newRecord);
                        iTotCnt++;
                    }
                    else
                    {
                        ErrorDatas[index].Count++;
                    }
                }

                if (bDataChk)
                {
                    ErrorDatas.Sort(delegate (ErrorData x, ErrorData y)
                    {
                        return y.Count.CompareTo(x.Count);
                    });

                    DataGrid_Error.Columns.Clear();
                    DataGrid_Error.Columns.Add("Code", "CODE");
                    DataGrid_Error.Columns.Add("Grade", "GRADE");
                    DataGrid_Error.Columns.Add("Name", "ERROR NAME");
                    DataGrid_Error.Columns.Add("Num", "TOTAL NUMBER");
                    DataGrid_Error.Columns[0].Width = 100;
                    DataGrid_Error.Columns[1].Width = 70;
                    DataGrid_Error.Columns[2].Width = 500;
                    DataGrid_Error.Columns[3].Width = 150;

                    int nTotalCnt = ErrorDatas.Count;
                    if (nTotalCnt > Convert.ToInt32(TopNum.Value))
                        nTotalCnt = Convert.ToInt32(TopNum.Value);

                    for (int i = 0; i < nTotalCnt; i++)
                    {
                        DataGrid_Error.Rows.Add();
                        DataGrid_Error.Rows[i].Cells[0].Value = ErrorDatas[i].ID.ToString();
                        DataGrid_Error.Rows[i].Cells[1].Value = ErrorDatas[i].Grade;
                        DataGrid_Error.Rows[i].Cells[2].Value = ErrorDatas[i].ErrorName;
                        DataGrid_Error.Rows[i].Cells[3].Value = ErrorDatas[i].Count.ToString();
                    }
                }

                if (sFromDate != "" && sToDate != "")
                {
                    ChartOn(true);
                    DrawChart(eDrawChart.ErrorCode, "Error Code", "QTY", "Date : " + sFromDate + " ~ " + sToDate);
                }
            }
            catch
            {

            }

        }


        private void DrawChart(eDrawChart nType, string sXTitle, string sYTitle, string sGraphDescription)
        {
            try
            {
                string[] sXData = new string[100];
                string[] sYData = new string[100];
                int nTotalCnt = 0;
                PictureBox picChart = new PictureBox();

                if (nType == eDrawChart.Product)  //Product
                {
                    picChart = picChart_Product;
                }
                else if (nType == eDrawChart.ErrorCode) //Error Code - Count
                {
                    if (ErrorDatas.Count == 0) return;

                    nTotalCnt = ErrorDatas.Count;
                    if (nTotalCnt > Convert.ToInt32(TopNum.Value))
                        nTotalCnt = Convert.ToInt32(TopNum.Value);

                    sXData = new string[nTotalCnt];
                    sYData = new string[nTotalCnt];

                    for (int i = 0; i < nTotalCnt; i++)
                    {
                        sXData[i] = ErrorDatas[i].ID.ToString();
                        sYData[i] = ErrorDatas[i].Count.ToString();
                    }
                    picChart = picChart_Error;
                }
                else if (nType == eDrawChart.ErrorDate) //Error Data - Count
                {
                    picChart = picChart_Error;
                }

                float fMaxValue = Convert.ToSingle(sYData[0]);
                float fMinValue = 0;
                float fDummyX = 20;
                float fDummyY = 10;
                float fCharX = 40;
                float fCharY = 30;

                int nYNum = 5;

                Bitmap oImage = new Bitmap(picChart.Width, picChart.Height);
                Graphics Graphics = Graphics.FromImage(oImage);

                picChart.Refresh();
                picChart.BackColor = Color.FromArgb(64, 64, 64);

                fMaxValue = fMaxValue + Convert.ToInt32(fMaxValue / 5);

                float fWidth = picChart.Width - (fDummyX * 2) - fCharX;
                float fHeight = picChart.Height - (fDummyY * 2) - fCharY;
                float fUnitX = fWidth / (nTotalCnt + 1);
                float fUnitY = fHeight / nYNum;

                //'X보조선, 값 보이기
                for (int i = 0; i < nTotalCnt; i++)
                {
                    Graphics.DrawLine(new Pen(Color.White, 1)
                                    , fDummyX + fCharX + (fUnitX * (i + 1))
                                    , fHeight + (fDummyY - 5)
                                    , fDummyX + fCharX + (fUnitX * (i + 1))
                                    , fHeight + fDummyY + 5);

                    Graphics.DrawString(sXData[i].ToString()
                                    , new Font("Tahoma", 9.75f)
                                    , new SolidBrush(Color.White)
                                    , fDummyX + fCharX + fUnitX * (i + 1) - (float)(sXData[i].ToString().Length * 3.5)
                                    , fHeight + fDummyY + fCharY / 6);
                }

                //'Y보조선, 값 보이기
                for (int i = 0; i <= nYNum; i++)
                {
                    Graphics.DrawLine(new Pen(Color.White, 1)
                                    , fDummyX + fCharX
                                    , fDummyY + (fUnitY * i)
                                    , fDummyX + fCharX + 5
                                    , fDummyY + (fUnitY * i));

                    Graphics.DrawString(Convert.ToInt32(fMaxValue - ((fMaxValue - fMinValue) / nYNum) * i).ToString()
                                    , new Font("Tahoma", 9.75f)
                                    , new SolidBrush(Color.White)
                                    , fDummyX + 5
                                    , (fUnitY * i) + 2);
                }

                //'외각선 그리기
                Graphics.DrawRectangle(new Pen(Color.White, 1), fDummyX + fCharX, fDummyY, fWidth, fHeight);

                //막대그래프
                for (int i = 0; i < nTotalCnt; i++)
                {
                    Graphics.DrawLine(new Pen(Color.Red, fUnitX * 2 / 3)
                                    , Convert.ToSingle(fCharX + fDummyX + fUnitX * (i + 1))
                                    , Convert.ToSingle(fDummyY + fHeight)
                                    , Convert.ToSingle(fCharX + fDummyX + fUnitX * (i + 1))
                                    , Convert.ToSingle(fDummyY + fHeight - (fHeight / fMaxValue) * Convert.ToSingle(sYData[i])));

                    Graphics.DrawString(sYData[i]
                                        , new Font("Tahoma", 9.75f)
                                        , new SolidBrush(Color.White)
                                        , Convert.ToSingle(fDummyX + (fCharX + ((fUnitX * (i + 1)) - 5)))
                                        , Convert.ToSingle(fDummyY + fHeight - ((fHeight / fMaxValue) * Convert.ToSingle(sYData[i])) - 20));
                }
                // X Title
                Graphics.DrawString(sXTitle, new Font("Tahoma", 9.75f), new SolidBrush(Color.White), fWidth - 20, fHeight + fDummyY * 2 + fCharY / 4);

                // Y Title
                for (int i = 1; (i <= sYTitle.Length); i++)
                {
                    Graphics.DrawString(sYTitle.Substring((i - 1), 1), new Font("Tahoma", 9.75f), new SolidBrush(Color.White), fDummyX / 2, 5 + (20 * i));
                }

                //'Graph 설명 표시
                Graphics.DrawString(sGraphDescription, new Font("Tahoma", 9.75f), new SolidBrush(Color.White), 10, fHeight + fDummyY * 2 + fCharY / 4);
                picChart.Image = oImage;
                picChart.Refresh();
            }
            catch
            {

            }

        }

        private void LoadErrorList(eSeach nType = 0, int nCode = 0)
        {
            try
            {
                OleDbDataReader mydata;
                string sql = "";

                DataGrid_ErrorList.Columns.Clear();
                DataGrid_ErrorList.Columns.Add("ID", "Code");
                DataGrid_ErrorList.Columns.Add("Grade", "TYPE");
                DataGrid_ErrorList.Columns.Add("Name", "ERROR NAME");
                DataGrid_ErrorList.Columns.Add("TroubleShoot1", "TROUBLESHOOTING 1");
                DataGrid_ErrorList.Columns.Add("TroubleShoot2", "TROUBLESHOOTING 2");

                DataGrid_ErrorList.Columns[0].Width = 50;
                DataGrid_ErrorList.Columns[1].Width = 80;
                DataGrid_ErrorList.Columns[2].Width = 400;
                DataGrid_ErrorList.Columns[3].Width = 400;
                DataGrid_ErrorList.Columns[4].Width = 400;

                DataGrid_ErrorList.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(64, 64, 64);
                DataGrid_ErrorList.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                DataGrid_ErrorList.RowHeadersDefaultCellStyle.BackColor = Color.FromArgb(64, 64, 64);
                DataGrid_ErrorList.RowHeadersDefaultCellStyle.ForeColor = Color.White;

                DataGrid_ErrorList.EnableHeadersVisualStyles = false;

                switch (nType)
                {
                    case eSeach.Decending:
                        if (gMC.Language == eLanguage.Korean)
                            sql = "SELECT * FROM ErrorList" + " ORDER BY ID";
                        else
                            sql = "SELECT * FROM ErrorList_Eng" + " ORDER BY ID";
                        break;
                    case eSeach.Code:
                        if (gMC.Language == eLanguage.Korean)
                            sql = "SELECT * FROM ErrorList" + " Where ID = " + nCode + "";
                        else
                            sql = "SELECT * FROM ErrorList_Eng" + " Where ID = " + nCode + "";
                        break;
                }

                OleDbCommand adoError = new OleDbCommand(sql);
                adoError.Connection = gMC.adoConn;
                mydata = adoError.ExecuteReader();

                int i = 0;
                int nCodeNum = 0;

                while (mydata.Read())
                {
                    nCodeNum = (int)mydata.GetValue(1);
                    DataGrid_ErrorList.Rows.Add();
                    DataGrid_ErrorList.Rows[i].Cells[0].Value = mydata.GetValue(0);
                    if (nCodeNum == 1)
                    {
                        DataGrid_ErrorList.Rows[i].Cells[1].Value = "MESSAGE";
                    }
                    else if (nCodeNum == 2)
                    {
                        DataGrid_ErrorList.Rows[i].Cells[1].Value = "WARNING";
                    }
                    else if (nCodeNum == 3)
                    {
                        DataGrid_ErrorList.Rows[i].Cells[1].Value = "ERROR";
                    }

                    DataGrid_ErrorList.Rows[i].Cells[2].Value = mydata.GetValue(2);
                    DataGrid_ErrorList.Rows[i].Cells[3].Value = mydata.GetValue(3);
                    DataGrid_ErrorList.Rows[i].Cells[4].Value = mydata.GetValue(4);
                    i++;
                }
            }
            catch
            {

            }
        }


        public void ChartOn(bool bValue)
        {
            if (bValue)
            {
                if (TabHistory.SelectedTab.Name == "TabProduct")
                {
                    picChart_Product.Refresh();
                    DataGrid_Product.Height = 510;
                    picChart_Product.Visible = true;
                }
                else
                {
                    picChart_Error.Refresh();
                    DataGrid_Error.Height = 510;
                    picChart_Error.Visible = true;
                }
            }
            else
            {
                if (TabHistory.SelectedTab.Name == "TabProduct")
                {
                    picChart_Product.Refresh();
                    DataGrid_Product.Height = 748;
                    picChart_Product.Visible = false;
                }
                else
                {
                    picChart_Error.Refresh();
                    DataGrid_Error.Height = 748;
                    picChart_Error.Visible = false;
                }
            }
        }

        private void SaveExcel(string filename)
        {
            try
            {
                string stOutput = "";
                string sHeaders = "";

                DataGridView datagridview = new DataGridView();

                if (TabHistory.SelectedTab.Name == "TabProduct")
                    datagridview = DataGrid_Product;
                else
                    datagridview = DataGrid_Error;

                for (int j = 0; j < datagridview.Columns.Count; j++)
                    sHeaders = sHeaders.ToString() + Convert.ToString(datagridview.Columns[j].HeaderText) + "\t";
                stOutput += sHeaders + "\r\n";

                for (int i = 0; i < datagridview.RowCount - 1; i++)
                {
                    string stLine = "";
                    for (int j = 0; j < datagridview.Rows[i].Cells.Count; j++)
                        stLine = stLine.ToString() + Convert.ToString(datagridview.Rows[i].Cells[j].Value) + "\t";

                    stOutput += stLine + "\r\n";
                }

                StreamWriter swFile;
                swFile = new StreamWriter(filename, false, Encoding.Default);
                swFile.Write(stOutput);
                swFile.Close();
            }
            catch
            {

            }

        }

        private void Panel_Paint(object sender, PaintEventArgs e)
        {
            Color startColor = Color.FromArgb(0, 0, 0);
            Color middleColor = Color.Gray;
            Color endColor = Color.FromArgb(0, 0, 0);

            Panel m_sender = (Panel)sender;
            Rectangle rect = new Rectangle(0, 0, m_sender.Width, m_sender.Height);

            LinearGradientBrush br = new LinearGradientBrush(rect
                , Color.Black, Color.Black, 0, false);

            ColorBlend cb = new ColorBlend();
            cb.Positions = new[] { 0, 1 / 2f, 1 };
            cb.Colors = new[] { startColor, middleColor, endColor };
            br.InterpolationColors = cb;

            //br.RotateTransform(45);

            e.Graphics.FillRectangle(br, rect);
            e.Graphics.DrawRectangle(new Pen(Color.White, 2), 0, 0, m_sender.Width - 2, m_sender.Height - 2);
        }

        private void Label_Paint(object sender, PaintEventArgs e)
        {

            Brush bshFore; ;
            Brush bshBack;
            Label m_Sender = (Label)sender;
            Rectangle rect = new Rectangle(0, 0, m_Sender.Width, m_Sender.Height);

            bshBack = new LinearGradientBrush(rect, Color.DimGray, Color.Black, LinearGradientMode.Horizontal);
            bshFore = Brushes.White;

            e.Graphics.FillRectangle(bshBack, rect);

            e.Graphics.DrawRectangle(new Pen(Color.White, 1), 0, 0, m_Sender.Width - 1, m_Sender.Height - 1);

            StringFormat sf = new StringFormat();
            sf.Alignment = StringAlignment.Center;
            sf.LineAlignment = StringAlignment.Center;
            e.Graphics.DrawString(m_Sender.Text, m_Sender.Font, bshFore, rect, sf);
        }

        private void TabControl_DrawItem(object sender, DrawItemEventArgs e)
        {
            Font fntTab;
            Brush bshBack;
            Brush bshFore;

            TabControl m_tabControl = (TabControl)sender;

            Rectangle rct = this.ClientRectangle;
            if (e.Index == m_tabControl.SelectedIndex)
            {
                fntTab = new Font(e.Font, FontStyle.Bold);
                bshBack = new LinearGradientBrush(e.Bounds, Color.DodgerBlue, Color.RoyalBlue, LinearGradientMode.Horizontal);
                //bshBack = new LinearGradientBrush(e.Bounds, Color.Lime, Color.Black, LinearGradientMode.Horizontal);
                bshFore = Brushes.White;
            }
            else
            {
                fntTab = e.Font;
                bshBack = new SolidBrush(Color.FromArgb(64, 64, 64));
                bshFore = new SolidBrush(Color.White);
            }

            string tabName = m_tabControl.TabPages[e.Index].Text;
            StringFormat sftTab = new StringFormat();
            sftTab.Alignment = StringAlignment.Center;
            sftTab.LineAlignment = StringAlignment.Center;

            Rectangle recTab = e.Bounds;

            if (e.Index == m_tabControl.SelectedIndex)
                e.Graphics.FillRectangle(bshBack, recTab);
            else
                e.Graphics.FillRectangle(bshBack, recTab.X - 2, recTab.Y - 2, recTab.Width + 4, recTab.Height + 4);

            SolidBrush sb = new SolidBrush(Color.FromArgb(64, 64, 64));

            if (m_tabControl.SelectedIndex > 0)
                e.Graphics.FillRectangle(sb, 0, 0, 2, m_tabControl.ItemSize.Height + 4);

            e.Graphics.DrawString(tabName, fntTab, bshFore, recTab, sftTab);

            Rectangle LastTabRect = m_tabControl.GetTabRect(m_tabControl.TabPages.Count - 1);
            Rectangle background = new Rectangle();
            background.Location = new Point(LastTabRect.Right, 0);
            background.Size = new Size(m_tabControl.Right - background.Left, LastTabRect.Height + 1);

            e.Graphics.FillRectangle(sb, background);

            sb.Dispose();
            sftTab.Dispose();
            if (e.Index == m_tabControl.SelectedIndex)
            {
                fntTab.Dispose();
                bshBack.Dispose();
            }
            else
            {
                bshBack.Dispose();
                bshFore.Dispose();
            }
        }

        private void btn_Report_Click(object sender, EventArgs e)
        {
            try
            {
                var selectedRowCount = DataGrid_Product.Rows.GetRowCount(DataGridViewElementStates.Selected);
                if (selectedRowCount > 0)
                {
                    var LotID = DataGrid_Product.Rows[DataGrid_Product.SelectedRows[0].Index].Cells[0].Value.ToString();
                    var Date = Convert.ToDateTime(DataGrid_Product.Rows[DataGrid_Product.SelectedRows[0].Index].Cells[3].Value).ToString("yyyyMMdd");
                    string path = string.Format(@"D:\EVMS\TP\LOT\{0}\{1}.txt", Date, LotID);
                    System.Diagnostics.Process.Start("notepad.exe", path);
                }
            }
            catch
            {

            }

        }
    }
    public class ProductData
    {
        public string Device;
        public int Count;
        public DateTime Date;

        public ProductData(string _Device, string _ErrorName, int _Count, DateTime _Date)
        {
            Device = _Device;
            Count = _Count;
            Date = _Date;
        }
    }

    public class ErrorData
    {
        public int ID;
        public string Grade;
        public string ErrorName;
        public int Count;
        public DateTime Date;
        public ErrorData(int _ID, string _Grade, string _ErrorName, int _Count, DateTime _Date)
        {
            ID = _ID;
            Grade = _Grade;
            ErrorName = _ErrorName;
            Count = _Count;
            Date = _Date;
        }
    }
}
