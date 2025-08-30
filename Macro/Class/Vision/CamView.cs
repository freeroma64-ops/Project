using System;
using System.Drawing;
using System.IO;
using System.Threading;

namespace Macro
{
    /// <summary>
    /// Main, Teaching, CamView 폼의 Drawing 동시 설정
    /// </summary>
    public class CamView : IDisposable
    {
        int nCamID = 0;

        public CamView(int _CamID)
        {
            nCamID = _CamID;
        }
        public Bitmap BitmapImage
        {
            set
            {
                try
                {
                    if (gFrm.Main.m_CamView[nCamID] != null)
                        gFrm.Main.m_CamView[nCamID].BitmapImage = value;

                    if (gFrm.Teach != null && gFrm.Teach.m_CamView[nCamID] != null && gMC.Window == WindowID.ID_TEACHING)
                        gFrm.Teach.m_CamView[nCamID].BitmapImage = value;

                    if (gFrm.CamView != null && gFrm.CamView.m_CamView[nCamID] != null && gMC.Window == WindowID.ID_CAMERA)
                        gFrm.CamView.m_CamView[nCamID].BitmapImage = value;
                }
                catch
                {

                }
            }
        }

        public void Clear()
        {
            try
            {
                if (gFrm.Main.m_CamView[nCamID] != null)
                    gFrm.Main.m_CamView[nCamID].Clear();

                if (gFrm.Teach != null && gFrm.Teach.m_CamView[nCamID] != null && gMC.Window == WindowID.ID_TEACHING)
                    gFrm.Teach.m_CamView[nCamID].Clear();

                if (gFrm.CamView != null && gFrm.CamView.m_CamView[nCamID] != null && gMC.Window == WindowID.ID_CAMERA)
                    gFrm.CamView.m_CamView[nCamID].Clear();
            }
            catch
            {

            }
        }
        public void DrawArc(float x, float y, float width, float height, float startAngle, float sweepAngle, Color color, float lineWidth = 1)
        {
            try
            {
                if (gFrm.Main.m_CamView[nCamID] != null)
                    gFrm.Main.m_CamView[nCamID].DrawArc(x, y, width, height, startAngle, sweepAngle, color, lineWidth);

                if (gFrm.Teach != null && gFrm.Teach.m_CamView[nCamID] != null && gMC.Window == WindowID.ID_TEACHING)
                    gFrm.Teach.m_CamView[nCamID].DrawArc(x, y, width, height, startAngle, sweepAngle, color, lineWidth);

                if (gFrm.CamView != null && gFrm.CamView.m_CamView[nCamID] != null && gMC.Window == WindowID.ID_CAMERA)
                    gFrm.CamView.m_CamView[nCamID].DrawArc(x, y, width, height, startAngle, sweepAngle, color, lineWidth);
            }
            catch
            {

            }
        }
        public void DrawCircle(RectangleF rect, Color color, float lineWidth = 1)
        {
            try
            {
                if (gFrm.Main.m_CamView[nCamID] != null)
                    gFrm.Main.m_CamView[nCamID].DrawCircle(rect, color, lineWidth);

                if (gFrm.Teach != null && gFrm.Teach.m_CamView[nCamID] != null && gMC.Window == WindowID.ID_TEACHING)
                    gFrm.Teach.m_CamView[nCamID].DrawCircle(rect, color, lineWidth);

                if (gFrm.CamView != null && gFrm.CamView.m_CamView[nCamID] != null && gMC.Window == WindowID.ID_CAMERA)
                    gFrm.CamView.m_CamView[nCamID].DrawCircle(rect, color, lineWidth);
            }
            catch
            {

            }
        }

        public void DrawLine(Color color, float x1, float y1, float x2, float y2, float lineWidth = 1)
        {
            try
            {
                if (gFrm.Main.m_CamView[nCamID] != null)
                    gFrm.Main.m_CamView[nCamID].DrawLine(color, x1, y1, x2, y2, lineWidth);

                if (gFrm.Teach != null && gFrm.Teach.m_CamView[nCamID] != null && gMC.Window == WindowID.ID_TEACHING)
                    gFrm.Teach.m_CamView[nCamID].DrawLine(color, x1, y1, x2, y2, lineWidth);

                if (gFrm.CamView != null && gFrm.CamView.m_CamView[nCamID] != null && gMC.Window == WindowID.ID_CAMERA)
                    gFrm.CamView.m_CamView[nCamID].DrawLine(color, x1, y1, x2, y2, lineWidth);
            }
            catch
            {

            }
        }
        public void DrawPoligon(Color color, PointF[] points, bool fill = false, float lineWidth = 1)
        {
            try
            {
                if (gFrm.Main.m_CamView[nCamID] != null)
                    gFrm.Main.m_CamView[nCamID].DrawPoligon(color, points, fill, lineWidth);

                if (gFrm.Teach != null && gFrm.Teach.m_CamView[nCamID] != null && gMC.Window == WindowID.ID_TEACHING)
                    gFrm.Teach.m_CamView[nCamID].DrawPoligon(color, points, fill, lineWidth);

                if (gFrm.CamView != null && gFrm.CamView.m_CamView[nCamID] != null && gMC.Window == WindowID.ID_CAMERA)
                    gFrm.CamView.m_CamView[nCamID].DrawPoligon(color, points, fill, lineWidth);
            }
            catch
            {

            }
        }
        public void DrawRect(RectangleF rect, Color color, float lineWidth = 1)
        {
            try
            {
                if (gFrm.Main.m_CamView[nCamID] != null)
                    gFrm.Main.m_CamView[nCamID].DrawRect(rect, color, lineWidth);

                if (gFrm.Teach != null && gFrm.Teach.m_CamView[nCamID] != null && gMC.Window == WindowID.ID_TEACHING)
                    gFrm.Teach.m_CamView[nCamID].DrawRect(rect, color, lineWidth);

                if (gFrm.CamView != null && gFrm.CamView.m_CamView[nCamID] != null && gMC.Window == WindowID.ID_CAMERA)
                    gFrm.CamView.m_CamView[nCamID].DrawRect(rect, color, lineWidth);
            }
            catch
            {

            }
        }
        public void DrawRotateRect(RectangleF rect, float angle, Color color, float lineWidth = 1)
        {
            try
            {
                if (gFrm.Main.m_CamView[nCamID] != null)
                    gFrm.Main.m_CamView[nCamID].DrawRotateRect(rect, angle, color, lineWidth);

                if (gFrm.Teach != null && gFrm.Teach.m_CamView[nCamID] != null && gMC.Window == WindowID.ID_TEACHING)
                    gFrm.Teach.m_CamView[nCamID].DrawRotateRect(rect, angle, color, lineWidth);

                if (gFrm.CamView != null && gFrm.CamView.m_CamView[nCamID] != null && gMC.Window == WindowID.ID_CAMERA)
                    gFrm.CamView.m_CamView[nCamID].DrawRotateRect(rect, angle, color, lineWidth);
            }
            catch
            {

            }
        }
        public void DrawRotateText(string text, float x, float y, int size, float angle, Color color)
        {
            try
            {
                if (gFrm.Main.m_CamView[nCamID] != null)
                    gFrm.Main.m_CamView[nCamID].DrawRotateText(text, x, y, size, angle, color);

                if (gFrm.Teach != null && gFrm.Teach.m_CamView[nCamID] != null && gMC.Window == WindowID.ID_TEACHING)
                    gFrm.Teach.m_CamView[nCamID].DrawRotateText(text, x, y, size, angle, color);

                if (gFrm.CamView != null && gFrm.CamView.m_CamView[nCamID] != null && gMC.Window == WindowID.ID_CAMERA)
                    gFrm.CamView.m_CamView[nCamID].DrawRotateText(text, x, y, size, angle, color);
            }
            catch
            {

            }
        }
        public void DrawText(string text, float x, float y, int size, Color color)
        {
            try
            {
                if (gFrm.Main.m_CamView[nCamID] != null)
                    gFrm.Main.m_CamView[nCamID].DrawText(text, x, y, size, color);

                if (gFrm.Teach != null && gFrm.Teach.m_CamView[nCamID] != null && gMC.Window == WindowID.ID_TEACHING)
                    gFrm.Teach.m_CamView[nCamID].DrawText(text, x, y, size, color);

                if (gFrm.CamView != null && gFrm.CamView.m_CamView[nCamID] != null && gMC.Window == WindowID.ID_CAMERA)
                    gFrm.CamView.m_CamView[nCamID].DrawText(text, x, y, size, color);
            }
            catch
            {

            }
        }

        public void Update()
        {
            try
            {
                if (gFrm.Main.m_CamView[nCamID] != null)
                    gFrm.Main.m_CamView[nCamID].Update();

                if (gFrm.Teach != null && gFrm.Teach.m_CamView[nCamID] != null && gMC.Window == WindowID.ID_TEACHING)
                    gFrm.Teach.m_CamView[nCamID].Update();

                if (gFrm.CamView != null && gFrm.CamView.m_CamView[nCamID] != null && gMC.Window == WindowID.ID_CAMERA)
                    gFrm.CamView.m_CamView[nCamID].Update();

                Thread.Sleep(30);
            }
            catch
            {

            }
        }

        public void WaitForUpdateComplete()
        {
            try
            {
                if (gFrm.Main.m_CamView[nCamID] != null)
                    gFrm.Main.m_CamView[nCamID].WaitForUpdateComplete();
            }
            catch
            {

            }
        }

        public void WaitForSaveComplete()
        {
            try
            {
                if (gFrm.Main.m_CamView[nCamID] != null)
                    gFrm.Main.m_CamView[nCamID].WaitForSaveComplete();
            }
            catch
            {

            }
        }
        public void Dispose()
        {
            try
            {
                if (gFrm.Main.m_CamView[nCamID] != null)
                    gFrm.Main.m_CamView[nCamID].Dispose();

                if (gFrm.Teach != null && gFrm.Teach.m_CamView[nCamID] != null)
                    gFrm.Teach.m_CamView[nCamID].Dispose();

                if (gFrm.CamView != null && gFrm.CamView.m_CamView[nCamID] != null)
                    gFrm.CamView.m_CamView[nCamID].Dispose();
            }
            catch
            {

            }
        }
        public bool SaveImage(int nInsType, string sDevice, int nResult)
        {
            try
            {
                string FilePath;
                string sSortFilePath = "";
                string sInsType = "";

                if (!Directory.Exists(gDir.Result)) Directory.CreateDirectory(gDir.Result);

                FilePath = gDir.Result + "\\" + DateTime.Now.ToString("yyyy-MM-dd");
                if (!Directory.Exists(FilePath)) Directory.CreateDirectory(FilePath);
                //D:\LOT\2023-01-02\PTSX039ANBJ03A\RESULT\OK

                if (nCamID == (int)eCam.Marking && nInsType == (int)(eInspType.TrayID))
                {
                    if (!gUse.SaveImage) return true;

                    string[] sBuffer = sDevice.Split('_');

                    if (sBuffer.Length < 3) return false;

                    string sLotID = sBuffer[0];
                    string sTrayNo = sBuffer[1];
                    string sTrayID = sBuffer[2];

                    sInsType = "TrayID";

                    FilePath += "\\" + sLotID;
                    if (!Directory.Exists(FilePath)) Directory.CreateDirectory(FilePath);

                    FilePath += "\\RESULT";
                    if (!Directory.Exists(FilePath)) Directory.CreateDirectory(FilePath);

                    string sOKPath = FilePath + "\\OK";
                    if (!Directory.Exists(sOKPath)) Directory.CreateDirectory(sOKPath);

                    string sNGPath = FilePath + "\\NG";
                    if (!Directory.Exists(sNGPath)) Directory.CreateDirectory(sNGPath);

                    if (nResult == 1)
                    {
                        if (gUse.SaveNGImage) return true;

                        sSortFilePath = $"{sOKPath}\\{sTrayNo}_{sTrayID}_{sInsType}";
                    }
                    else
                    {
                        sSortFilePath = $"{sNGPath}\\{sTrayNo}_{sTrayID}_{sInsType}";
                    }
                }
                else if (nCamID == (int)eCam.Marking && (nInsType == (int)(eInspType.Align) || nInsType == (int)(eInspType.Decode)))
                {
                    if (!gUse.SaveImage && !gUse.LASImage) return true;

                    //gSt.Shuttle.LotID + "_" + gSt.Shuttle.TrayID + "_" + gSt.Shuttle.Unit[m_nDeviceNo].DeviceNo + "_" + gSt.Shuttle.Unit[m_nDeviceNo].PocketID
                    string[] sBuffer = sDevice.Split('_');

                    if (sBuffer.Length < 5) return false;

                    string sLotID = sBuffer[0];
                    string sTrayID = sBuffer[1];
                    int nPocketNo = Convert.ToInt32(sBuffer[3]) - 1;
                    string sBarcode = sBuffer[4];

                    int nX = (int)Math.Truncate(nPocketNo / gDevice.YTray) + 1;
                    int nY = (int)(nPocketNo % gDevice.YTray) + 1;

                    if (nInsType == (int)eInspType.Align)
                    {
                        sInsType = "Align";
                    }
                    else if (nInsType == (int)eInspType.Decode)
                    {
                        if (nResult == 1)
                            sInsType = "OK";
                        else
                            sInsType = "NG";
                    }

                    FilePath += "\\" + sLotID;
                    if (!Directory.Exists(FilePath)) Directory.CreateDirectory(FilePath);

                    FilePath += "\\RESULT";
                    if (!Directory.Exists(FilePath)) Directory.CreateDirectory(FilePath);

                    string sOKPath = FilePath + "\\OK";
                    if (!Directory.Exists(sOKPath)) Directory.CreateDirectory(sOKPath);

                    string sNGPath = FilePath + "\\NG";
                    if (!Directory.Exists(sNGPath)) Directory.CreateDirectory(sNGPath);

                    //형식 : Lot_좌표_Barcode_Align or OK or NG _Date_Date_Machine_CarrierID_좌표
                    //현재 ALIGN 이미지 파일 명: Ex) GSY848CP2UD8_011X02Y02_DN83095DQL01CDK2A_Align_20230303110907_2023030311_KCMLSEC730_ABR04002K_0202
                    //현재 마킹 후 이미지 파일 명: Ex) GSY848CP2UD8_011X02Y02_DN83095DQL01CDK2A_OK_20230303110907_2023030311_KCMLSEC730_ABR04002K_0202

                    FilePath = gMC.Lot.LotID + "_"; //LotID
                    FilePath += string.Format("{0:D3}X{1:D2}Y{2:D2}", nPocketNo + 1, nX, nY) + "_"; //좌표 011X02Y02
                    FilePath += sInsType + "_"; //InsType Align or OK or NG
                    FilePath += sBarcode + "_"; //Barcode
                    FilePath += DateTime.Now.ToString("yyyyMMddHHmmss") + "_"; //Time
                    FilePath += DateTime.Now.ToString("yyyyMMddHH") + "_"; //Date Hour
                    FilePath += gMC.EQPID + "_"; //EQPID
                    FilePath += sTrayID + "_"; //Tray_ID
                    FilePath += string.Format("{0:D2}{1:D2}", nX, nY); //좌표 0202

                    if (nResult == 1)
                    {
                        if (gUse.SaveNGImage && !gUse.LASImage) return true;

                        sSortFilePath = $"{sOKPath}\\{FilePath}";
                    }
                    else
                    {
                        sSortFilePath = $"{sNGPath}\\{FilePath}";
                    }
                }
                else if (nCamID == (int)eCam.Top)
                {
                    if (!gUse.SaveImage) return true;

                    string[] sBuffer = sDevice.Split('_');

                    if (sBuffer.Length < 3) return false;

                    string sLotID = sBuffer[0];
                    string sTrayNo = sBuffer[1];
                    string sTrayID = sBuffer[2];

                    sInsType = "Top";

                    FilePath += "\\" + sLotID;
                    if (!Directory.Exists(FilePath)) Directory.CreateDirectory(FilePath);

                    FilePath += "\\RESULT";
                    if (!Directory.Exists(FilePath)) Directory.CreateDirectory(FilePath);

                    string sOKPath = FilePath + "\\OK";
                    if (!Directory.Exists(sOKPath)) Directory.CreateDirectory(sOKPath);

                    string sNGPath = FilePath + "\\NG";
                    if (!Directory.Exists(sNGPath)) Directory.CreateDirectory(sNGPath);

                    if (nResult == 1)
                    {
                        if (gUse.SaveNGImage) return true;

                        sSortFilePath = $"{sOKPath}\\{sTrayNo}_{sTrayID}";
                    }
                    else
                    {
                        sSortFilePath = $"{sNGPath}\\{sTrayNo}_{sTrayID}";
                    }
                }

                if (gUse.SaveOriginImage || nResult != 1)
                {
                    VisionProcessCtrl.Instance.Cognex[nCamID].SaveImage(sSortFilePath + ".bmp");
                }

                sSortFilePath += ".jpg";

                gFrm.Main.m_CamView[nCamID].SaveDrawImage(sSortFilePath, 1);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
