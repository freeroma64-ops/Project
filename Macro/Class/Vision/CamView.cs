using System;
using System.Drawing;
using System.IO;
using System.Threading;

namespace Macro
{
    /// <summary>
    /// Main, Teaching, CamView 폼의 Drawing 동시 설정
    /// </summary>
    public class CamView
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
        public void DrawArc(float _x, float _y, float _width, float _height, float _startAngle, float _sweepAngle, Color _color)
        {
            try
            {
                if (gFrm.Main.m_CamView[nCamID] != null)
                    gFrm.Main.m_CamView[nCamID].DrawArc(_x, _y, _width, _height, _startAngle, _sweepAngle, _color);

                if (gFrm.Teach != null && gFrm.Teach.m_CamView[nCamID] != null && gMC.Window == WindowID.ID_TEACHING)
                    gFrm.Teach.m_CamView[nCamID].DrawArc(_x, _y, _width, _height, _startAngle, _sweepAngle, _color);

                if (gFrm.CamView != null && gFrm.CamView.m_CamView[nCamID] != null && gMC.Window == WindowID.ID_CAMERA)
                    gFrm.CamView.m_CamView[nCamID].DrawArc(_x, _y, _width, _height, _startAngle, _sweepAngle, _color);
            }
            catch
            {

            }
        }
        public void DrawCircle(RectangleF _rt, Color _color)
        {
            try
            {
                if (gFrm.Main.m_CamView[nCamID] != null)
                    gFrm.Main.m_CamView[nCamID].DrawCircle(_rt, _color);

                if (gFrm.Teach != null && gFrm.Teach.m_CamView[nCamID] != null && gMC.Window == WindowID.ID_TEACHING)
                    gFrm.Teach.m_CamView[nCamID].DrawCircle(_rt, _color);

                if (gFrm.CamView != null && gFrm.CamView.m_CamView[nCamID] != null && gMC.Window == WindowID.ID_CAMERA)
                    gFrm.CamView.m_CamView[nCamID].DrawCircle(_rt, _color);
            }
            catch
            {

            }
        }
        public void DrawCircle(RectangleF _rt, Pen _Pen)
        {
            try
            {
                if (gFrm.Main.m_CamView[nCamID] != null)
                    gFrm.Main.m_CamView[nCamID].DrawCircle(_rt, _Pen);

                if (gFrm.Teach != null && gFrm.Teach.m_CamView[nCamID] != null && gMC.Window == WindowID.ID_TEACHING)
                    gFrm.Teach.m_CamView[nCamID].DrawCircle(_rt, _Pen);

                if (gFrm.CamView != null && gFrm.CamView.m_CamView[nCamID] != null && gMC.Window == WindowID.ID_CAMERA)
                    gFrm.CamView.m_CamView[nCamID].DrawCircle(_rt, _Pen);
            }
            catch
            {

            }
        }
        public void DrawCircle(float _x, float _y, float _width, float _height, Color _color)
        {
            try
            {
                if (gFrm.Main.m_CamView[nCamID] != null)
                    gFrm.Main.m_CamView[nCamID].DrawCircle(_x, _y, _width, _height, _color);

                if (gFrm.Teach != null && gFrm.Teach.m_CamView[nCamID] != null && gMC.Window == WindowID.ID_TEACHING)
                    gFrm.Teach.m_CamView[nCamID].DrawCircle(_x, _y, _width, _height, _color);

                if (gFrm.CamView != null && gFrm.CamView.m_CamView[nCamID] != null && gMC.Window == WindowID.ID_CAMERA)
                    gFrm.CamView.m_CamView[nCamID].DrawCircle(_x, _y, _width, _height, _color);
            }
            catch
            {

            }
        }
        public void DrawLine(Pen _pen, float _x1, float _y1, float _x2, float _y2)
        {
            try
            {
                if (gFrm.Main.m_CamView[nCamID] != null)
                    gFrm.Main.m_CamView[nCamID].DrawLine(_pen, _x1, _y1, _x2, _y2);

                if (gFrm.Teach != null && gFrm.Teach.m_CamView[nCamID] != null && gMC.Window == WindowID.ID_TEACHING)
                    gFrm.Teach.m_CamView[nCamID].DrawLine(_pen, _x1, _y1, _x2, _y2);

                if (gFrm.CamView != null && gFrm.CamView.m_CamView[nCamID] != null && gMC.Window == WindowID.ID_CAMERA)
                    gFrm.CamView.m_CamView[nCamID].DrawLine(_pen, _x1, _y1, _x2, _y2);
            }
            catch
            {

            }
        }
        public void DrawPoligon(Pen _pen, PointF[] _point, bool _fill = false)
        {
            try
            {
                if (gFrm.Main.m_CamView[nCamID] != null)
                    gFrm.Main.m_CamView[nCamID].DrawPoligon(_pen, _point, _fill);

                if (gFrm.Teach != null && gFrm.Teach.m_CamView[nCamID] != null && gMC.Window == WindowID.ID_TEACHING)
                    gFrm.Teach.m_CamView[nCamID].DrawPoligon(_pen, _point, _fill);

                if (gFrm.CamView != null && gFrm.CamView.m_CamView[nCamID] != null && gMC.Window == WindowID.ID_CAMERA)
                    gFrm.CamView.m_CamView[nCamID].DrawPoligon(_pen, _point, _fill);
            }
            catch
            {

            }
        }
        public void DrawRect(RectangleF _rt, Pen _Pen)
        {
            try
            {
                if (gFrm.Main.m_CamView[nCamID] != null)
                    gFrm.Main.m_CamView[nCamID].DrawRect(_rt, _Pen);

                if (gFrm.Teach != null && gFrm.Teach.m_CamView[nCamID] != null && gMC.Window == WindowID.ID_TEACHING)
                    gFrm.Teach.m_CamView[nCamID].DrawRect(_rt, _Pen);

                if (gFrm.CamView != null && gFrm.CamView.m_CamView[nCamID] != null && gMC.Window == WindowID.ID_CAMERA)
                    gFrm.CamView.m_CamView[nCamID].DrawRect(_rt, _Pen);
            }
            catch
            {

            }
        }
        public void DrawRect(float _x, float _y, float _width, float _height, Color _color)
        {
            try
            {
                if (gFrm.Main.m_CamView[nCamID] != null)
                    gFrm.Main.m_CamView[nCamID].DrawRect(_x, _y, _width, _height, _color);

                if (gFrm.Teach != null && gFrm.Teach.m_CamView[nCamID] != null && gMC.Window == WindowID.ID_TEACHING)
                    gFrm.Teach.m_CamView[nCamID].DrawRect(_x, _y, _width, _height, _color);

                if (gFrm.CamView != null && gFrm.CamView.m_CamView[nCamID] != null && gMC.Window == WindowID.ID_CAMERA)
                    gFrm.CamView.m_CamView[nCamID].DrawRect(_x, _y, _width, _height, _color);
            }
            catch
            {

            }
        }
        public void DrawRect(RectangleF _rt, Color _color)
        {
            try
            {
                if (gFrm.Main.m_CamView[nCamID] != null)
                    gFrm.Main.m_CamView[nCamID].DrawRect(_rt, _color);

                if (gFrm.Teach != null && gFrm.Teach.m_CamView[nCamID] != null && gMC.Window == WindowID.ID_TEACHING)
                    gFrm.Teach.m_CamView[nCamID].DrawRect(_rt, _color);

                if (gFrm.CamView != null && gFrm.CamView.m_CamView[nCamID] != null && gMC.Window == WindowID.ID_CAMERA)
                    gFrm.CamView.m_CamView[nCamID].DrawRect(_rt, _color);
            }
            catch
            {

            }
        }
        public void DrawRotateRect(RectangleF _rt, float _angle, Color _color)
        {
            try
            {
                if (gFrm.Main.m_CamView[nCamID] != null)
                    gFrm.Main.m_CamView[nCamID].DrawRotateRect(_rt, _angle, _color);

                if (gFrm.Teach != null && gFrm.Teach.m_CamView[nCamID] != null && gMC.Window == WindowID.ID_TEACHING)
                    gFrm.Teach.m_CamView[nCamID].DrawRotateRect(_rt, _angle, _color);

                if (gFrm.CamView != null && gFrm.CamView.m_CamView[nCamID] != null && gMC.Window == WindowID.ID_CAMERA)
                    gFrm.CamView.m_CamView[nCamID].DrawRotateRect(_rt, _angle, _color);
            }
            catch
            {

            }
        }
        public void DrawRotateText(string _s, float _x, float _y, int _size, float _angle, Color _color)
        {
            try
            {
                if (gFrm.Main.m_CamView[nCamID] != null)
                    gFrm.Main.m_CamView[nCamID].DrawRotateText(_s, _x, _y, _size, _angle, _color);

                if (gFrm.Teach != null && gFrm.Teach.m_CamView[nCamID] != null && gMC.Window == WindowID.ID_TEACHING)
                    gFrm.Teach.m_CamView[nCamID].DrawRotateText(_s, _x, _y, _size, _angle, _color);

                if (gFrm.CamView != null && gFrm.CamView.m_CamView[nCamID] != null && gMC.Window == WindowID.ID_CAMERA)
                    gFrm.CamView.m_CamView[nCamID].DrawRotateText(_s, _x, _y, _size, _angle, _color);
            }
            catch
            {

            }
        }
        public void DrawText(string _s, float _x, float _y, int _size, Color _color)
        {
            try
            {
                if (gFrm.Main.m_CamView[nCamID] != null)
                    gFrm.Main.m_CamView[nCamID].DrawText(_s, _x, _y, _size, _color);

                if (gFrm.Teach != null && gFrm.Teach.m_CamView[nCamID] != null && gMC.Window == WindowID.ID_TEACHING)
                    gFrm.Teach.m_CamView[nCamID].DrawText(_s, _x, _y, _size, _color);

                if (gFrm.CamView != null && gFrm.CamView.m_CamView[nCamID] != null && gMC.Window == WindowID.ID_CAMERA)
                    gFrm.CamView.m_CamView[nCamID].DrawText(_s, _x, _y, _size, _color);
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
                    FilePath += sBarcode + "_"; //Barcode
                    FilePath += sInsType + "_"; //InsType Align or OK or NG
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

        public bool SaveTrayImage(string sDevice, RectangleF roi)
        {
            try
            {
                string[] sBuffer = sDevice.Split('_');

                if (sBuffer.Length < 4) return false;

                int nDeviceNo = Convert.ToInt32(sBuffer[2]);

                if (gMC.UseUnitBitmap)
                {
                    Bitmap croppedBitmap = gFrm.Main.m_CamView[nCamID].BitmapImage.Clone(new RectangleF(roi.X, roi.Y, roi.Width, roi.Height), System.Drawing.Imaging.PixelFormat.DontCare);
                    gVis.UnitView[nDeviceNo] = new Bitmap(croppedBitmap, (int)gFrm.Main.fUnitWidth, (int)gFrm.Main.fUnitHeight);
                }
                else
                {
                    string FilePath;
                    string sSortFilePath = "";

                    if (!Directory.Exists(gDir.Setting)) Directory.CreateDirectory(gDir.Setting);

                    FilePath = gDir.Setting + "\\TRAY";
                    if (!Directory.Exists(FilePath)) Directory.CreateDirectory(FilePath);

                    sSortFilePath = $"{FilePath}\\{nDeviceNo}";
                    sSortFilePath += ".jpg";

                    gFrm.Main.m_CamView[nCamID].SaveDrawCropImage(new string[] { sSortFilePath }, 1, new RectangleF[] { roi }, true, gFrm.Main.fUnitWidth, gFrm.Main.fUnitHeight);
                }
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
