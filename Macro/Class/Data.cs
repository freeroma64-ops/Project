using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
public enum eHMErrorEvent
{
    ERROR = 0,

    START = 300,
    STOP = 301,
    ORIGN = 302,
    CYCLE_STOP = 303,
    TRAY_OUT = 304,
    LOT_SEND = 305,
    LOT_END = 306,

    MODEL_CHANGE = 310,
    MODEL_ADD = 311,
    MODEL_DELETE = 312,
    MODEL_SAVE = 313,

    DOOR_UNLOCK = 320,
    DOOR_LOCK = 321,

    MAIN = 330,
    MODEL = 331,
    TEACHING = 332,
    IO = 333,
    HISTORY = 334,
    CONFIG = 336,
    USER = 337,

    LOGIN = 340,
    LOGOUT = 341,

    EXIT = 399,
}
namespace Macro
{
    public class gData
    {
        [DllImport("kernel32")]
        public static extern long WritePrivateProfileString(string section, string key, string val, string filePath);
        [DllImport("kernel32")]
        public static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retVal, int size, string filePath);

        static object Lock_SaveDeviceInfo = new object();
        static object Lock_SaveLotInfo = new object();
        static Stopwatch swHMError = new Stopwatch();
        public static void ApplyDevice(string JobName)
        {
            if (gMC.LastDevice != JobName || gMC.IniRun)
            {
                gMC.HomeFinish = false;

                gFrm.Main.UpdateViewStrip();
                gFrm.Main.Invoke(gFrm.Main.SendMessage, new object[] { SendMsg.UpdateDisplay, "" });

                LoadVisionData(JobName);
                gSeq.Laser.JobChange(true);
            }

            if ((JobName.Substring((JobName.Length - 4)) != ".dat"))
            {
                gMC.LastDevice = (JobName + ".dat");
            }
            else
            {
                gMC.LastDevice = JobName;
            }
        }

        public static bool LoadData(string sDeviceName)
        {
            int nLen;
            string sLoadStr;
            string[] sBufferStr = new string[20];
            StringBuilder sParamsString = new StringBuilder(80);

            string FilePath;
            string sSection = string.Empty;

            if (sDeviceName.Substring(sDeviceName.Length - 4) != ".dat")
            {
                FilePath = (gDir.Data + "\\" + sDeviceName + ".dat");
            }
            else
            {
                FilePath = (gDir.Data + "\\" + sDeviceName);
            }
            try
            {
                // ************************************************************************************************************************
                // Device Params
                // ************************************************************************************************************************
                sSection = "Device Params";

                nLen = GetPrivateProfileString(sSection, "XSize/YSize", "5,5", sParamsString, 80, FilePath);
                sLoadStr = sParamsString.ToString(); sLoadStr = sLoadStr.Substring(0, nLen); sBufferStr = sLoadStr.Split(',');
                gDevice.XSize = Convert.ToDouble(sBufferStr[0]);
                gDevice.YSize = Convert.ToDouble(sBufferStr[1]);

                nLen = GetPrivateProfileString(sSection, "XTray/YTray/XTrayPitch/YTrayPitch", "4,7,10,10", sParamsString, 80, FilePath);
                sLoadStr = sParamsString.ToString(); sLoadStr = sLoadStr.Substring(0, nLen); sBufferStr = sLoadStr.Split(',');
                gDevice.XTray = Convert.ToDouble(sBufferStr[0]);
                gDevice.YTray = Convert.ToDouble(sBufferStr[1]);
                gDevice.XTrayPitch = Convert.ToDouble(sBufferStr[2]);
                gDevice.YTrayPitch = Convert.ToDouble(sBufferStr[3]);

                nLen = GetPrivateProfileString(sSection, "PitchMoveXVel/PitchMoveYVel", "200,200", sParamsString, 80, FilePath);
                sLoadStr = sParamsString.ToString(); sLoadStr = sLoadStr.Substring(0, nLen); sBufferStr = sLoadStr.Split(',');
                gDevice.PitchMoveXVel = Convert.ToDouble(sBufferStr[0]);
                gDevice.PitchMoveYVel = Convert.ToDouble(sBufferStr[1]);

                nLen = GetPrivateProfileString(sSection, string.Format("LaserRecipe/ModelCode/LaserTextLength/LaserTextCnt/LaserTextRowLength"), "C:\\Project\\BE-Q.lws,,17,0,6,6,5", sParamsString, 80, FilePath);
                sLoadStr = sParamsString.ToString(); sLoadStr = sLoadStr.Substring(0, nLen); sBufferStr = sLoadStr.Split(',');
                gDevice.LaserRecipe = sBufferStr[0];
                gDevice.ModelCode = sBufferStr[1];
                gDevice.LaserTextLength = Convert.ToInt32(sBufferStr[2]);
                gDevice.LaserTextCnt = Convert.ToInt32(sBufferStr[3]);
                gDevice.LaserTextRowLength[0] = Convert.ToInt32(sBufferStr[4]);
                gDevice.LaserTextRowLength[1] = Convert.ToInt32(sBufferStr[5]);
                gDevice.LaserTextRowLength[2] = Convert.ToInt32(sBufferStr[6]);

                nLen = GetPrivateProfileString(sSection, string.Format("LaserBarcodeSelect/LaserTextSelect"), "Barcode,Text", sParamsString, 80, FilePath);
                sLoadStr = sParamsString.ToString(); sLoadStr = sLoadStr.Substring(0, nLen); sBufferStr = sLoadStr.Split(',');
                gDevice.LaserBarcodeSelect = sBufferStr[0];
                gDevice.LaserTextSelect = sBufferStr[1];

                nLen = GetPrivateProfileString(sSection, string.Format("LaserOffset"), "0,0,0", sParamsString, 80, FilePath);
                sLoadStr = sParamsString.ToString(); sLoadStr = sLoadStr.Substring(0, nLen); sBufferStr = sLoadStr.Split(',');
                gDevice.LaserOffset.X = Convert.ToDouble(sBufferStr[0]);
                gDevice.LaserOffset.Y = Convert.ToDouble(sBufferStr[1]);
                gDevice.LaserOffset.T = Convert.ToDouble(sBufferStr[2]);

                nLen = GetPrivateProfileString(sSection, "RecipeColor", "-16776961", sParamsString, 80, FilePath);
                sLoadStr = sParamsString.ToString(); gDevice.RecipeColor = Color.FromArgb(Convert.ToInt32(sLoadStr.Substring(0, nLen)));

                nLen = GetPrivateProfileString(sSection, "EEEERCodeStartPos/EEEERCodeLength/EEEERCode", "12,7,", sParamsString, 80, FilePath);
                sLoadStr = sParamsString.ToString(); sLoadStr = sLoadStr.Substring(0, nLen); sBufferStr = sLoadStr.Split(',');
                gDevice.EEEERCodeStartPos = Convert.ToInt32(sBufferStr[0]);
                gDevice.EEEERCodeLength = Convert.ToInt32(sBufferStr[1]);
                gDevice.EEEERCode = Convert.ToString(sBufferStr[2]);

                nLen = GetPrivateProfileString(sSection, "CompanyCodeStartPos/CompanyCodeLength", "1,3", sParamsString, 80, FilePath);
                sLoadStr = sParamsString.ToString(); sLoadStr = sLoadStr.Substring(0, nLen); sBufferStr = sLoadStr.Split(',');
                gDevice.CompanyCodeStartPos = Convert.ToInt32(sBufferStr[0]);
                gDevice.CompanyCodeLength = Convert.ToInt32(sBufferStr[1]);

                nLen = GetPrivateProfileString(sSection, "ConfigCodeStartPos/ConfigCodeLength/ConfigCode", "20,4,", sParamsString, 80, FilePath);
                sLoadStr = sParamsString.ToString(); sLoadStr = sLoadStr.Substring(0, nLen); sBufferStr = sLoadStr.Split(',');
                gDevice.ConfigCodeStartPos = Convert.ToInt32(sBufferStr[0]);
                gDevice.ConfigCodeLength = Convert.ToInt32(sBufferStr[1]);
                gDevice.ConfigCode = Convert.ToString(sBufferStr[2]);

                nLen = GetPrivateProfileString(sSection, "ModelCodeStartPos/ModelCodeLength", "4,3", sParamsString, 80, FilePath);
                sLoadStr = sParamsString.ToString(); sLoadStr = sLoadStr.Substring(0, nLen); sBufferStr = sLoadStr.Split(',');
                gDevice.ModelCodeStartPos = Convert.ToInt32(sBufferStr[0]);
                gDevice.ModelCodeLength = Convert.ToInt32(sBufferStr[1]);

                // **********************************************************
                // Position Params
                // **********************************************************
                sSection = "Position Params";

                nLen = GetPrivateProfileString(sSection, "TopCamYFirst", "0,10,200", sParamsString, 80, FilePath);
                sLoadStr = sParamsString.ToString(); sLoadStr = sLoadStr.Substring(0, nLen); sBufferStr = sLoadStr.Split(',');
                gPos.TopCamYFirst = Convert.ToDouble(sBufferStr[0]);
                gVel.TopCamYFirst = Convert.ToDouble(sBufferStr[1]);
                gAcl.TopCamYFirst = Convert.ToDouble(sBufferStr[2]);

                nLen = GetPrivateProfileString(sSection, "LaserYMarking", "0,10,200", sParamsString, 80, FilePath);
                sLoadStr = sParamsString.ToString(); sLoadStr = sLoadStr.Substring(0, nLen); sBufferStr = sLoadStr.Split(',');
                gPos.LaserYMarking = Convert.ToDouble(sBufferStr[0]);
                gVel.LaserYMarking = Convert.ToDouble(sBufferStr[1]);
                gAcl.LaserYMarking = Convert.ToDouble(sBufferStr[2]);

                nLen = GetPrivateProfileString(sSection, "LaserYTrayID", "0,10,200", sParamsString, 80, FilePath);
                sLoadStr = sParamsString.ToString(); sLoadStr = sLoadStr.Substring(0, nLen); sBufferStr = sLoadStr.Split(',');
                gPos.LaserYTrayID = Convert.ToDouble(sBufferStr[0]);
                gVel.LaserYTrayID = Convert.ToDouble(sBufferStr[1]);
                gAcl.LaserYTrayID = Convert.ToDouble(sBufferStr[2]);

                nLen = GetPrivateProfileString(sSection, "LDTrayZUp", "0,10,200", sParamsString, 80, FilePath);
                sLoadStr = sParamsString.ToString(); sLoadStr = sLoadStr.Substring(0, nLen); sBufferStr = sLoadStr.Split(',');
                gPos.LDTrayZUp = Convert.ToDouble(sBufferStr[0]);
                gVel.LDTrayZUp = Convert.ToDouble(sBufferStr[1]);
                gAcl.LDTrayZUp = Convert.ToDouble(sBufferStr[2]);

                nLen = GetPrivateProfileString(sSection, "LDTrayZSeperate", "0,10,200", sParamsString, 80, FilePath);
                sLoadStr = sParamsString.ToString(); sLoadStr = sLoadStr.Substring(0, nLen); sBufferStr = sLoadStr.Split(',');
                gPos.LDTrayZSeperate = Convert.ToDouble(sBufferStr[0]);
                gVel.LDTrayZSeperate = Convert.ToDouble(sBufferStr[1]);
                gAcl.LDTrayZSeperate = Convert.ToDouble(sBufferStr[2]);

                nLen = GetPrivateProfileString(sSection, "LDTrayZShuttle", "0,10,200", sParamsString, 80, FilePath);
                sLoadStr = sParamsString.ToString(); sLoadStr = sLoadStr.Substring(0, nLen); sBufferStr = sLoadStr.Split(',');
                gPos.LDTrayZShuttle = Convert.ToDouble(sBufferStr[0]);
                gVel.LDTrayZShuttle = Convert.ToDouble(sBufferStr[1]);
                gAcl.LDTrayZShuttle = Convert.ToDouble(sBufferStr[2]);

                nLen = GetPrivateProfileString(sSection, "LDTrayZDown", "0,10,200", sParamsString, 80, FilePath);
                sLoadStr = sParamsString.ToString(); sLoadStr = sLoadStr.Substring(0, nLen); sBufferStr = sLoadStr.Split(',');
                gPos.LDTrayZDown = Convert.ToDouble(sBufferStr[0]);
                gVel.LDTrayZDown = Convert.ToDouble(sBufferStr[1]);
                gAcl.LDTrayZDown = Convert.ToDouble(sBufferStr[2]);

                nLen = GetPrivateProfileString(sSection, "ShuttleXLD", "0,10,200", sParamsString, 80, FilePath);
                sLoadStr = sParamsString.ToString(); sLoadStr = sLoadStr.Substring(0, nLen); sBufferStr = sLoadStr.Split(',');
                gPos.ShuttleXLD = Convert.ToDouble(sBufferStr[0]);
                gVel.ShuttleXLD = Convert.ToDouble(sBufferStr[1]);
                gAcl.ShuttleXLD = Convert.ToDouble(sBufferStr[2]);

                nLen = GetPrivateProfileString(sSection, "ShuttleXTrayID", "0,10,200", sParamsString, 80, FilePath);
                sLoadStr = sParamsString.ToString(); sLoadStr = sLoadStr.Substring(0, nLen); sBufferStr = sLoadStr.Split(',');
                gPos.ShuttleXTrayID = Convert.ToDouble(sBufferStr[0]);
                gVel.ShuttleXTrayID = Convert.ToDouble(sBufferStr[1]);
                gAcl.ShuttleXTrayID = Convert.ToDouble(sBufferStr[2]);

                nLen = GetPrivateProfileString(sSection, "ShuttleXTopCam", "0,10,200", sParamsString, 80, FilePath);
                sLoadStr = sParamsString.ToString(); sLoadStr = sLoadStr.Substring(0, nLen); sBufferStr = sLoadStr.Split(',');
                gPos.ShuttleXTopCam = Convert.ToDouble(sBufferStr[0]);
                gVel.ShuttleXTopCam = Convert.ToDouble(sBufferStr[1]);
                gAcl.ShuttleXTopCam = Convert.ToDouble(sBufferStr[2]);

                nLen = GetPrivateProfileString(sSection, "ShuttleXMarking", "0,10,200", sParamsString, 80, FilePath);
                sLoadStr = sParamsString.ToString(); sLoadStr = sLoadStr.Substring(0, nLen); sBufferStr = sLoadStr.Split(',');
                gPos.ShuttleXMarking = Convert.ToDouble(sBufferStr[0]);
                gVel.ShuttleXMarking = Convert.ToDouble(sBufferStr[1]);
                gAcl.ShuttleXMarking = Convert.ToDouble(sBufferStr[2]);

                nLen = GetPrivateProfileString(sSection, "ShuttleXULD", "0,10,200", sParamsString, 80, FilePath);
                sLoadStr = sParamsString.ToString(); sLoadStr = sLoadStr.Substring(0, nLen); sBufferStr = sLoadStr.Split(',');
                gPos.ShuttleXULD = Convert.ToDouble(sBufferStr[0]);
                gVel.ShuttleXULD = Convert.ToDouble(sBufferStr[1]);
                gAcl.ShuttleXULD = Convert.ToDouble(sBufferStr[2]);


                ApplyDevice(sDeviceName);
                return true;
            }
            catch
            {
                gUtil.MsgBox(sDeviceName + " Recipe Load Fail", 0, TitleType.MsgCaution, FormType.Normal, BtnType.OkOnly);
                return false;
            }
        }

        public static bool SaveData(string sDeviceName)
        {
            string sParamsString;
            string sSection = string.Empty;

            string FilePath;

            if (sDeviceName.Substring((sDeviceName.Length - 4)) != ".dat")
            {
                FilePath = (gDir.Data + "\\" + sDeviceName + ".dat");
            }
            else
            {
                FilePath = (gDir.Data + "\\" + sDeviceName);
            }
            try
            {
                // ************************************************************************************************************************
                // Device Params
                // ************************************************************************************************************************
                sSection = "Device Params";

                sParamsString = string.Format("{0},{1}", gDevice.XSize, gDevice.YSize);
                WritePrivateProfileString(sSection, "XSize/YSize", sParamsString, FilePath);

                sParamsString = string.Format("{0},{1},{2},{3}", gDevice.XTray, gDevice.YTray, gDevice.XTrayPitch, gDevice.YTrayPitch);
                WritePrivateProfileString(sSection, "XTray/YTray/XTrayPitch/YTrayPitch", sParamsString, FilePath);

                sParamsString = string.Format("{0},{1}", gDevice.PitchMoveXVel, gDevice.PitchMoveYVel);
                WritePrivateProfileString(sSection, "PitchMoveXVel/PitchMoveYVel", sParamsString, FilePath);

                sParamsString = string.Format("{0},{1},{2},{3},{4},{5},{6}", gDevice.LaserRecipe, gDevice.ModelCode, gDevice.LaserTextLength, gDevice.LaserTextCnt, gDevice.LaserTextRowLength[0], gDevice.LaserTextRowLength[1], gDevice.LaserTextRowLength[2]);
                WritePrivateProfileString(sSection, string.Format("LaserRecipe/ModelCode/LaserTextLength/LaserTextCnt/LaserTextRowLength"), sParamsString, FilePath);

                sParamsString = string.Format("{0},{1}", gDevice.LaserBarcodeSelect, gDevice.LaserTextSelect);
                WritePrivateProfileString(sSection, string.Format("LaserBarcodeSelect/LaserTextSelect"), sParamsString, FilePath);

                sParamsString = string.Format("{0},{1},{2}", gDevice.LaserOffset.X, gDevice.LaserOffset.Y, gDevice.LaserOffset.T);
                WritePrivateProfileString(sSection, string.Format("LaserOffset"), sParamsString, FilePath);

                sParamsString = string.Format("{0}", Convert.ToInt32(gDevice.RecipeColor.ToArgb()));
                WritePrivateProfileString(sSection, "RecipeColor", sParamsString, FilePath);

                sParamsString = string.Format("{0},{1},{2}", gDevice.EEEERCodeStartPos, gDevice.EEEERCodeLength,gDevice.EEEERCode);
                WritePrivateProfileString(sSection, "EEEERCodeStartPos/EEEERCodeLength/EEEERCode", sParamsString, FilePath);

                sParamsString = string.Format("{0},{1}", gDevice.CompanyCodeStartPos, gDevice.CompanyCodeLength);
                WritePrivateProfileString(sSection, "CompanyCodeStartPos/CompanyCodeLength", sParamsString, FilePath);

                sParamsString = string.Format("{0},{1},{2}", gDevice.ConfigCodeStartPos, gDevice.ConfigCodeLength,gDevice.ConfigCode);
                WritePrivateProfileString(sSection, "ConfigCodeStartPos/ConfigCodeLength/ConfigCode", sParamsString, FilePath);

                sParamsString = string.Format("{0},{1}", gDevice.ModelCodeStartPos, gDevice.ModelCodeLength);
                WritePrivateProfileString(sSection, "ModelCodeStartPos/ModelCodeLength", sParamsString, FilePath);

                // **********************************************************
                // Position Params
                // **********************************************************
                sSection = "Position Params";

                sParamsString = string.Format("{0},{1},{2}", gPos.TopCamYFirst, gVel.TopCamYFirst, gAcl.TopCamYFirst);
                WritePrivateProfileString(sSection, "TopCamYFirst", sParamsString, FilePath);

                sParamsString = string.Format("{0},{1},{2}", gPos.LaserYMarking, gVel.LaserYMarking, gAcl.LaserYMarking);
                WritePrivateProfileString(sSection, "LaserYMarking", sParamsString, FilePath);

                sParamsString = string.Format("{0},{1},{2}", gPos.LaserYTrayID, gVel.LaserYTrayID, gAcl.LaserYTrayID);
                WritePrivateProfileString(sSection, "LaserYTrayID", sParamsString, FilePath);

                sParamsString = string.Format("{0},{1},{2}", gPos.LDTrayZUp, gVel.LDTrayZUp, gAcl.LDTrayZUp);
                WritePrivateProfileString(sSection, "LDTrayZUp", sParamsString, FilePath);

                sParamsString = string.Format("{0},{1},{2}", gPos.LDTrayZSeperate, gVel.LDTrayZSeperate, gAcl.LDTrayZSeperate);
                WritePrivateProfileString(sSection, "LDTrayZSeperate", sParamsString, FilePath);

                sParamsString = string.Format("{0},{1},{2}", gPos.LDTrayZShuttle, gVel.LDTrayZShuttle, gAcl.LDTrayZShuttle);
                WritePrivateProfileString(sSection, "LDTrayZShuttle", sParamsString, FilePath);

                sParamsString = string.Format("{0},{1},{2}", gPos.LDTrayZDown, gVel.LDTrayZDown, gAcl.LDTrayZDown);
                WritePrivateProfileString(sSection, "LDTrayZDown", sParamsString, FilePath);

                sParamsString = string.Format("{0},{1},{2}", gPos.ShuttleXLD, gVel.ShuttleXLD, gAcl.ShuttleXLD);
                WritePrivateProfileString(sSection, "ShuttleXLD", sParamsString, FilePath);

                sParamsString = string.Format("{0},{1},{2}", gPos.ShuttleXTrayID, gVel.ShuttleXTrayID, gAcl.ShuttleXTrayID);
                WritePrivateProfileString(sSection, "ShuttleXTrayID", sParamsString, FilePath);

                sParamsString = string.Format("{0},{1},{2}", gPos.ShuttleXTopCam, gVel.ShuttleXTopCam, gAcl.ShuttleXTopCam);
                WritePrivateProfileString(sSection, "ShuttleXTopCam", sParamsString, FilePath);

                sParamsString = string.Format("{0},{1},{2}", gPos.ShuttleXMarking, gVel.ShuttleXMarking, gAcl.ShuttleXMarking);
                WritePrivateProfileString(sSection, "ShuttleXMarking", sParamsString, FilePath);

                sParamsString = string.Format("{0},{1},{2}", gPos.ShuttleXULD, gVel.ShuttleXULD, gAcl.ShuttleXULD);
                WritePrivateProfileString(sSection, "ShuttleXULD", sParamsString, FilePath);


                return true;
            }
            catch
            {
                gUtil.MsgBox(sDeviceName + " Recipe Save Fail", 0, TitleType.MsgCaution, FormType.Normal, BtnType.OkOnly);
                return false;
            }
        }
        public static bool LoadVisionData(string sDeviceName)
        {
            int nLen;
            string sLoadStr;
            string[] sBufferStr = new string[20];
            StringBuilder sParamsString = new StringBuilder(80);

            string FilePath;
            string sSection = string.Empty;

            if (sDeviceName.Substring(sDeviceName.Length - 4) != ".dat")
            {
                FilePath = (gDir.Data + "\\" + sDeviceName + ".dat");
            }
            else
            {
                FilePath = (gDir.Data + "\\" + sDeviceName);
            }

            try
            {
                // ************************************************************************************************************************
                // Vision Params
                // ************************************************************************************************************************
                sSection = "Vision Params";

                nLen = GetPrivateProfileString(sSection, string.Format("UseRefMatching"), "true", sParamsString, 80, FilePath);
                sLoadStr = sParamsString.ToString(); gVis.UseRefMatching = Convert.ToBoolean(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString(sSection, string.Format("UseRefMatching2"), "false", sParamsString, 80, FilePath);
                sLoadStr = sParamsString.ToString(); gVis.UseRefMatching2 = Convert.ToBoolean(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString(sSection, string.Format("UseXY2LineResult"), "true", sParamsString, 80, FilePath);
                sLoadStr = sParamsString.ToString(); gVis.UseXY2LineResult = Convert.ToBoolean(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString(sSection, string.Format("Use4DirDimensionCalc"), "true", sParamsString, 80, FilePath);
                sLoadStr = sParamsString.ToString(); gVis.Use4DirDimensionCalc = Convert.ToBoolean(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString(sSection, string.Format("UseModuleExist"), "true", sParamsString, 80, FilePath);
                sLoadStr = sParamsString.ToString(); gVis.UseModuleExist = Convert.ToBoolean(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString(sSection, string.Format("UseTrayBarcode"), "false", sParamsString, 80, FilePath);
                sLoadStr = sParamsString.ToString(); gVis.UseTrayBarcode = Convert.ToBoolean(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString(sSection, string.Format("UseMasterROI"), "true", sParamsString, 80, FilePath);
                sLoadStr = sParamsString.ToString(); gVis.UseMasterROI = Convert.ToBoolean(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString(sSection, string.Format("UseMixing"), "0", sParamsString, 80, FilePath);
                sLoadStr = sParamsString.ToString(); gVis.UseMixing = Convert.ToInt32(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString(sSection, string.Format("UseDisplayResult"), "true", sParamsString, 80, FilePath);
                sLoadStr = sParamsString.ToString(); gVis.UseDisplayResult = Convert.ToBoolean(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString(sSection, string.Format("UseDataMatrixOrientation"), "false", sParamsString, 80, FilePath);
                sLoadStr = sParamsString.ToString(); gVis.UseDataMatrixOrientation = Convert.ToBoolean(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString(sSection, string.Format("ExpectedDataMatrixOrientation"), "0", sParamsString, 80, FilePath);
                sLoadStr = sParamsString.ToString(); gVis.ExpectedDataMatrixOrientation = (eDataMatrixOrientation)Convert.ToInt32(sLoadStr.Substring(0, nLen));

                for (int i = 0; i < (int)eLight.Count; i++)
                {
                    nLen = GetPrivateProfileString(sSection, string.Format("Light_Ch {0}", i), "0", sParamsString, 80, FilePath);
                    sLoadStr = sParamsString.ToString(); gVis.Light_Ch[i] = Convert.ToInt32(sLoadStr.Substring(0, nLen));
                }
                for (int i = 0; i < (int)eLight.Count; i++)
                {
                    for (int j = 0; j < (int)eInspType.Count; j++)
                    {
                        nLen = GetPrivateProfileString(sSection, string.Format("Light {0} {1}", i, j), "255", sParamsString, 80, FilePath);
                        sLoadStr = sParamsString.ToString(); gVis.Light[i, j] = Convert.ToInt32(sLoadStr.Substring(0, nLen));
                    }
                }
                for (int nCamID = 0; nCamID < (int)eCam.Count; nCamID++)
                {
                    gVis.TeachInfo[nCamID].OriginPos = new XYT[(int)eModelID.Count];
                    gVis.TeachInfo[nCamID].Match_SearchROI = new RectangleF[(int)eModelID.Count];
                    gVis.TeachInfo[nCamID].Match_ModelROI = new RectangleF[(int)eModelID.Count];

                    if (nCamID == (int)eCam.Marking)
                    {
                        nLen = GetPrivateProfileString(sSection, string.Format("Cam {0} Score/Spec", nCamID), "0.5,1,1,5", sParamsString, 80, FilePath);
                        sLoadStr = sParamsString.ToString(); sLoadStr = sLoadStr.Substring(0, nLen); sBufferStr = sLoadStr.Split(',');
                        gVis.TeachInfo[nCamID].Score = Convert.ToDouble(sBufferStr[0]);
                        gVis.TeachInfo[nCamID].Spec.X = Convert.ToDouble(sBufferStr[1]);
                        gVis.TeachInfo[nCamID].Spec.Y = Convert.ToDouble(sBufferStr[2]);
                        gVis.TeachInfo[nCamID].Spec.T = Convert.ToDouble(sBufferStr[3]);

                        for (int i = 0; i < (int)eModelID.Count; i++)
                        {
                            nLen = GetPrivateProfileString(sSection, string.Format("Cam {0} OriginPos {1}", nCamID, i), "0,0,0", sParamsString, 80, FilePath);
                            sLoadStr = sParamsString.ToString(); sLoadStr = sLoadStr.Substring(0, nLen); sBufferStr = sLoadStr.Split(',');
                            gVis.TeachInfo[nCamID].OriginPos[i].X = Convert.ToDouble(sBufferStr[0]);
                            gVis.TeachInfo[nCamID].OriginPos[i].Y = Convert.ToDouble(sBufferStr[1]);
                            gVis.TeachInfo[nCamID].OriginPos[i].T = Convert.ToDouble(sBufferStr[2]);

                            nLen = GetPrivateProfileString(sSection, string.Format("Cam {0} Matching Search ROI {1}", nCamID, i), string.Format("0,0,{0},{1}", gVis.CamInfo[nCamID].Width, gVis.CamInfo[nCamID].Height), sParamsString, 80, FilePath);
                            sLoadStr = sParamsString.ToString(); sLoadStr = sLoadStr.Substring(0, nLen); sBufferStr = sLoadStr.Split(',');
                            gVis.TeachInfo[nCamID].Match_SearchROI[i].X = Convert.ToSingle(sBufferStr[0]);
                            gVis.TeachInfo[nCamID].Match_SearchROI[i].Y = Convert.ToSingle(sBufferStr[1]);
                            gVis.TeachInfo[nCamID].Match_SearchROI[i].Width = Convert.ToSingle(sBufferStr[2]);
                            gVis.TeachInfo[nCamID].Match_SearchROI[i].Height = Convert.ToSingle(sBufferStr[3]);

                            nLen = GetPrivateProfileString(sSection, string.Format("Cam {0} Matching Model ROI {1}", nCamID, i), string.Format("0,0,{0},{1}", gVis.CamInfo[nCamID].Width, gVis.CamInfo[nCamID].Height), sParamsString, 80, FilePath);
                            sLoadStr = sParamsString.ToString(); sLoadStr = sLoadStr.Substring(0, nLen); sBufferStr = sLoadStr.Split(',');
                            gVis.TeachInfo[nCamID].Match_ModelROI[i].X = Convert.ToSingle(sBufferStr[0]);
                            gVis.TeachInfo[nCamID].Match_ModelROI[i].Y = Convert.ToSingle(sBufferStr[1]);
                            gVis.TeachInfo[nCamID].Match_ModelROI[i].Width = Convert.ToSingle(sBufferStr[2]);
                            gVis.TeachInfo[nCamID].Match_ModelROI[i].Height = Convert.ToSingle(sBufferStr[3]);
                        }

                        gVis.TeachInfo[nCamID].EdgeLine = new EdgeLineParams[4];

                        for (int nLineID = 0; nLineID < 4; nLineID++)
                        {
                            nLen = GetPrivateProfileString(sSection, string.Format("Cam {0} Edge Line {1} EdgePolarity", nCamID, nLineID), "0", sParamsString, 80, FilePath);
                            sLoadStr = sParamsString.ToString(); gVis.TeachInfo[nCamID].EdgeLine[nLineID].EdgePolarity = (eEdgePolarity)Convert.ToInt32(sLoadStr.Substring(0, nLen));

                            nLen = GetPrivateProfileString(sSection, string.Format("Cam {0} Edge Line {1} EdgeDir", nCamID, nLineID), "0", sParamsString, 80, FilePath);
                            sLoadStr = sParamsString.ToString(); gVis.TeachInfo[nCamID].EdgeLine[nLineID].EdgeDir = (eEdgeLineDir)Convert.ToInt32(sLoadStr.Substring(0, nLen));

                            nLen = GetPrivateProfileString(sSection, string.Format("Cam {0} Edge Line {1} SearchROI", nCamID, nLineID), "0,0,100,100", sParamsString, 80, FilePath);
                            sLoadStr = sParamsString.ToString(); sLoadStr = sLoadStr.Substring(0, nLen); sBufferStr = sLoadStr.Split(',');
                            gVis.TeachInfo[nCamID].EdgeLine[nLineID].SearchROI.X = Convert.ToSingle(sBufferStr[0]);
                            gVis.TeachInfo[nCamID].EdgeLine[nLineID].SearchROI.Y = Convert.ToSingle(sBufferStr[1]);
                            gVis.TeachInfo[nCamID].EdgeLine[nLineID].SearchROI.Width = Convert.ToSingle(sBufferStr[2]);
                            gVis.TeachInfo[nCamID].EdgeLine[nLineID].SearchROI.Height = Convert.ToSingle(sBufferStr[3]);

                            nLen = GetPrivateProfileString(sSection, string.Format("Cam {0} Edge Line {1} CaliperCount", nCamID, nLineID), "30", sParamsString, 80, FilePath);
                            sLoadStr = sParamsString.ToString(); gVis.TeachInfo[nCamID].EdgeLine[nLineID].CaliperCount = Convert.ToInt32(sLoadStr.Substring(0, nLen));

                            nLen = GetPrivateProfileString(sSection, string.Format("Cam {0} Edge Line {1} IgnoreEdge", nCamID, nLineID), "0", sParamsString, 80, FilePath);
                            sLoadStr = sParamsString.ToString(); gVis.TeachInfo[nCamID].EdgeLine[nLineID].IgnoreEdge = Convert.ToInt32(sLoadStr.Substring(0, nLen));

                            nLen = GetPrivateProfileString(sSection, string.Format("Cam {0} Edge Line {1} Threshold", nCamID, nLineID), "10", sParamsString, 80, FilePath);
                            sLoadStr = sParamsString.ToString(); gVis.TeachInfo[nCamID].EdgeLine[nLineID].Threshold = Convert.ToInt32(sLoadStr.Substring(0, nLen));

                            nLen = GetPrivateProfileString(sSection, string.Format("Cam {0} Edge Line {1} X0Thresh", nCamID, nLineID), "255", sParamsString, 80, FilePath);
                            sLoadStr = sParamsString.ToString(); gVis.TeachInfo[nCamID].EdgeLine[nLineID].X0Thresh = Convert.ToInt32(sLoadStr.Substring(0, nLen));
                        }

                        nLen = GetPrivateProfileString(sSection, string.Format("Cam {0} LineOriginPos", nCamID), "0,0", sParamsString, 80, FilePath);
                        sLoadStr = sParamsString.ToString(); sLoadStr = sLoadStr.Substring(0, nLen); sBufferStr = sLoadStr.Split(',');
                        gVis.TeachInfo[nCamID].LineOriginPos.X = Convert.ToSingle(sBufferStr[0]);
                        gVis.TeachInfo[nCamID].LineOriginPos.Y = Convert.ToSingle(sBufferStr[1]);

                        nLen = GetPrivateProfileString(sSection, string.Format("Cam {0} Decode Dimension", nCamID), "5.56,5.24,5,1,1,2", sParamsString, 80, FilePath);
                        sLoadStr = sParamsString.ToString(); sLoadStr = sLoadStr.Substring(0, nLen); sBufferStr = sLoadStr.Split(',');
                        gVis.TeachInfo[nCamID].Dimension.X = Convert.ToDouble(sBufferStr[0]);
                        gVis.TeachInfo[nCamID].Dimension.Y = Convert.ToDouble(sBufferStr[1]);
                        gVis.TeachInfo[nCamID].Dimension.T = Convert.ToDouble(sBufferStr[2]);
                        gVis.TeachInfo[nCamID].LineSpec.X = Convert.ToDouble(sBufferStr[3]);
                        gVis.TeachInfo[nCamID].LineSpec.Y = Convert.ToDouble(sBufferStr[4]);
                        gVis.TeachInfo[nCamID].LineSpec.T = Convert.ToDouble(sBufferStr[5]);

                        nLen = GetPrivateProfileString(sSection, string.Format("Cam {0} Decode DimensionSpec", nCamID), "0,0,0,0,0,0,0,0,5", sParamsString, 80, FilePath);
                        sLoadStr = sParamsString.ToString(); sLoadStr = sLoadStr.Substring(0, nLen); sBufferStr = sLoadStr.Split(',');
                        gVis.TeachInfo[nCamID].DimensionSpecXLMin = Convert.ToDouble(sBufferStr[0]);
                        gVis.TeachInfo[nCamID].DimensionSpecXLMax = Convert.ToDouble(sBufferStr[1]);
                        gVis.TeachInfo[nCamID].DimensionSpecYTMin = Convert.ToDouble(sBufferStr[2]);
                        gVis.TeachInfo[nCamID].DimensionSpecYTMax = Convert.ToDouble(sBufferStr[3]);
                        gVis.TeachInfo[nCamID].DimensionSpecXRMin = Convert.ToDouble(sBufferStr[4]);
                        gVis.TeachInfo[nCamID].DimensionSpecXRMax = Convert.ToDouble(sBufferStr[5]);
                        gVis.TeachInfo[nCamID].DimensionSpecYBMin = Convert.ToDouble(sBufferStr[6]);
                        gVis.TeachInfo[nCamID].DimensionSpecYBMax = Convert.ToDouble(sBufferStr[7]);
                        gVis.TeachInfo[nCamID].DimensionSpecT = Convert.ToDouble(sBufferStr[8]);

                        nLen = GetPrivateProfileString(sSection, string.Format("Cam {0} DimensionResultOffset", nCamID), "0,0", sParamsString, 80, FilePath);
                        sLoadStr = sParamsString.ToString(); sLoadStr = sLoadStr.Substring(0, nLen); sBufferStr = sLoadStr.Split(',');
                        gVis.TeachInfo[nCamID].DimensionResultOffset.X = Convert.ToDouble(sBufferStr[0]);
                        gVis.TeachInfo[nCamID].DimensionResultOffset.Y = Convert.ToDouble(sBufferStr[1]);

                        nLen = GetPrivateProfileString(sSection, string.Format("Cam {0} DimensionResultOffset2", nCamID), "0,0", sParamsString, 80, FilePath);
                        sLoadStr = sParamsString.ToString(); sLoadStr = sLoadStr.Substring(0, nLen); sBufferStr = sLoadStr.Split(',');
                        gVis.TeachInfo[nCamID].DimensionResultOffset2.X = Convert.ToDouble(sBufferStr[0]);
                        gVis.TeachInfo[nCamID].DimensionResultOffset2.Y = Convert.ToDouble(sBufferStr[1]);

                        nLen = GetPrivateProfileString(sSection, string.Format("Cam {0} Decode Size", nCamID), "1.8,1.8,0.15", sParamsString, 80, FilePath);
                        sLoadStr = sParamsString.ToString(); sLoadStr = sLoadStr.Substring(0, nLen); sBufferStr = sLoadStr.Split(',');
                        gVis.TeachInfo[nCamID].BarcodeSize.X = Convert.ToDouble(sBufferStr[0]);
                        gVis.TeachInfo[nCamID].BarcodeSize.Y = Convert.ToDouble(sBufferStr[1]);
                        gVis.TeachInfo[nCamID].BarcodeSizeSpec = Convert.ToDouble(sBufferStr[2]);

                        nLen = GetPrivateProfileString(sSection, string.Format("Cam {0} BarcodeSizeOffset", nCamID), "0,0", sParamsString, 80, FilePath);
                        sLoadStr = sParamsString.ToString(); sLoadStr = sLoadStr.Substring(0, nLen); sBufferStr = sLoadStr.Split(',');
                        gVis.TeachInfo[nCamID].BarcodeSizeOffset.X = Convert.ToDouble(sBufferStr[0]);
                        gVis.TeachInfo[nCamID].BarcodeSizeOffset.Y = Convert.ToDouble(sBufferStr[1]);

                        nLen = GetPrivateProfileString(sSection, string.Format("Cam {0} LineCompareTSpec", nCamID), "1", sParamsString, 80, FilePath);
                        sLoadStr = sParamsString.ToString(); gVis.TeachInfo[nCamID].LineCompareTSpec = Convert.ToDouble(sLoadStr.Substring(0, nLen));

                        nLen = GetPrivateProfileString(sSection, string.Format("Cam {0} OriginDir", nCamID), "3", sParamsString, 80, FilePath);
                        sLoadStr = sParamsString.ToString(); gVis.OriginDir = (eOriginDir)Convert.ToInt32(sLoadStr.Substring(0, nLen));

                        nLen = GetPrivateProfileString(sSection, string.Format("Cam {0} IntersectPointDistSpec", nCamID), "0.5", sParamsString, 80, FilePath);
                        sLoadStr = sParamsString.ToString(); gVis.TeachInfo[nCamID].IntersectPointDistSpec = Convert.ToDouble(sLoadStr.Substring(0, nLen));

                        nLen = GetPrivateProfileString(sSection, string.Format("Cam {0} Decode Search ROI", nCamID), string.Format("0,0,{0},{1}", gVis.CamInfo[nCamID].Width, gVis.CamInfo[nCamID].Height), sParamsString, 80, FilePath);
                        sLoadStr = sParamsString.ToString(); sLoadStr = sLoadStr.Substring(0, nLen); sBufferStr = sLoadStr.Split(',');
                        gVis.TeachInfo[nCamID].Decode_SearchROI.X = Convert.ToSingle(sBufferStr[0]);
                        gVis.TeachInfo[nCamID].Decode_SearchROI.Y = Convert.ToSingle(sBufferStr[1]);
                        gVis.TeachInfo[nCamID].Decode_SearchROI.Width = Convert.ToSingle(sBufferStr[2]);
                        gVis.TeachInfo[nCamID].Decode_SearchROI.Height = Convert.ToSingle(sBufferStr[3]);

                        nLen = GetPrivateProfileString(sSection, string.Format("Cam {0} Decode Master ROI", nCamID), string.Format("0,0,{0},{1}", gVis.CamInfo[nCamID].Width, gVis.CamInfo[nCamID].Height), sParamsString, 80, FilePath);
                        sLoadStr = sParamsString.ToString(); sLoadStr = sLoadStr.Substring(0, nLen); sBufferStr = sLoadStr.Split(',');
                        gVis.TeachInfo[nCamID].Decode_MasterROI.X = Convert.ToSingle(sBufferStr[0]);
                        gVis.TeachInfo[nCamID].Decode_MasterROI.Y = Convert.ToSingle(sBufferStr[1]);
                        gVis.TeachInfo[nCamID].Decode_MasterROI.Width = Convert.ToSingle(sBufferStr[2]);
                        gVis.TeachInfo[nCamID].Decode_MasterROI.Height = Convert.ToSingle(sBufferStr[3]);

                        nLen = GetPrivateProfileString(sSection, string.Format("Cam {0} Decode Master ROI Spec", (int)eCam.Marking), "0.8,0.8", sParamsString, 80, FilePath);
                        sLoadStr = sParamsString.ToString(); sLoadStr = sLoadStr.Substring(0, nLen); sBufferStr = sLoadStr.Split(',');
                        gVis.TeachInfo[(int)eCam.Marking].MasterROISpec.X = Convert.ToDouble(sBufferStr[0]);
                        gVis.TeachInfo[(int)eCam.Marking].MasterROISpec.Y = Convert.ToDouble(sBufferStr[1]);

                        nLen = GetPrivateProfileString(sSection, string.Format("Cam {0} Model Crop ROI", nCamID), string.Format("0,0,{0},{1}", gVis.CamInfo[nCamID].Width, gVis.CamInfo[nCamID].Height), sParamsString, 80, FilePath);
                        sLoadStr = sParamsString.ToString(); sLoadStr = sLoadStr.Substring(0, nLen); sBufferStr = sLoadStr.Split(',');
                        gVis.TeachInfo[nCamID].Model_CropROI.X = Convert.ToSingle(sBufferStr[0]);
                        gVis.TeachInfo[nCamID].Model_CropROI.Y = Convert.ToSingle(sBufferStr[1]);
                        gVis.TeachInfo[nCamID].Model_CropROI.Width = Convert.ToSingle(sBufferStr[2]);
                        gVis.TeachInfo[nCamID].Model_CropROI.Height = Convert.ToSingle(sBufferStr[3]);

                        nLen = GetPrivateProfileString(sSection, string.Format("Cam {0} TrayID Search ROI", nCamID), string.Format("0,0,{0},{1}", gVis.CamInfo[nCamID].Width, gVis.CamInfo[nCamID].Height), sParamsString, 80, FilePath);
                        sLoadStr = sParamsString.ToString(); sLoadStr = sLoadStr.Substring(0, nLen); sBufferStr = sLoadStr.Split(',');
                        gVis.TeachInfo[nCamID].TrayID_SearchROI.X = Convert.ToSingle(sBufferStr[0]);
                        gVis.TeachInfo[nCamID].TrayID_SearchROI.Y = Convert.ToSingle(sBufferStr[1]);
                        gVis.TeachInfo[nCamID].TrayID_SearchROI.Width = Convert.ToSingle(sBufferStr[2]);
                        gVis.TeachInfo[nCamID].TrayID_SearchROI.Height = Convert.ToSingle(sBufferStr[3]);

                        nLen = GetPrivateProfileString(sSection, string.Format("Cam {0} DimensionLineLength", nCamID), "150,150", sParamsString, 80, FilePath);
                        sLoadStr = sParamsString.ToString(); sLoadStr = sLoadStr.Substring(0, nLen); sBufferStr = sLoadStr.Split(',');
                        gVis.TeachInfo[nCamID].DimensionLineLength.X = Convert.ToDouble(sBufferStr[0]);
                        gVis.TeachInfo[nCamID].DimensionLineLength.Y = Convert.ToDouble(sBufferStr[1]);
                    }

                    nLen = GetPrivateProfileString(sSection, string.Format("Cam {0} Blob Search ROI", nCamID), "0,0,100,100", sParamsString, 80, FilePath);
                    sLoadStr = sParamsString.ToString(); sLoadStr = sLoadStr.Substring(0, nLen); sBufferStr = sLoadStr.Split(',');
                    gVis.TeachInfo[nCamID].Blob.SearchROI.X = Convert.ToSingle(sBufferStr[0]);
                    gVis.TeachInfo[nCamID].Blob.SearchROI.Y = Convert.ToSingle(sBufferStr[1]);
                    gVis.TeachInfo[nCamID].Blob.SearchROI.Width = Convert.ToSingle(sBufferStr[2]);
                    gVis.TeachInfo[nCamID].Blob.SearchROI.Height = Convert.ToSingle(sBufferStr[3]);

                    nLen = GetPrivateProfileString(sSection, string.Format("Cam {0} Blob", nCamID), "1,150,2000,100000,2000,5000", sParamsString, 80, FilePath);
                    sLoadStr = sParamsString.ToString(); sLoadStr = sLoadStr.Substring(0, nLen); sBufferStr = sLoadStr.Split(',');
                    gVis.TeachInfo[nCamID].Blob.Polarity = (eBlobPolarity)Convert.ToInt32(sBufferStr[0]);
                    gVis.TeachInfo[nCamID].Blob.Threshold = Convert.ToInt32(sBufferStr[1]);
                    gVis.TeachInfo[nCamID].Blob.Area_Min = Convert.ToDouble(sBufferStr[2]);
                    gVis.TeachInfo[nCamID].Blob.Area_Max = Convert.ToDouble(sBufferStr[3]);
                    gVis.TeachInfo[nCamID].Blob.OKArea_Min = Convert.ToDouble(sBufferStr[4]);
                    gVis.TeachInfo[nCamID].Blob.OKArea_Max = Convert.ToDouble(sBufferStr[5]);

                    nLen = GetPrivateProfileString(sSection, string.Format("Cam {0} ExposureTime", nCamID), "5000", sParamsString, 80, FilePath);
                    sLoadStr = sParamsString.ToString(); gVis.TeachInfo[nCamID].ExposureTime = Convert.ToDouble(sLoadStr.Substring(0, nLen));
                    gVis.Cam[nCamID].SetExposureTime(gVis.TeachInfo[nCamID].ExposureTime);
                }

                VisionProcessCtrl.Instance.LoadData(sDeviceName);
                return true;
            }
            catch
            {
                gUtil.MsgBox(sDeviceName + " Vision Recipe Load Fail", 0, TitleType.MsgCaution, FormType.Normal, BtnType.OkOnly, "", "", "");
                return false;
            }
        }

        public static bool SaveVisionData(string sDeviceName)
        {
            string sParamsString;
            string sSection = string.Empty;

            string FilePath;

            if (sDeviceName.Substring((sDeviceName.Length - 4)) != ".dat")
            {
                FilePath = (gDir.Data + "\\" + sDeviceName + ".dat");
            }
            else
            {
                FilePath = (gDir.Data + "\\" + sDeviceName);
            }
            try
            {
                // ************************************************************************************************************************
                // Vision Params
                // ************************************************************************************************************************
                sSection = "Vision Params";

                sParamsString = string.Format("{0}", gVis.UseRefMatching);
                WritePrivateProfileString(sSection, string.Format("UseRefMatching"), sParamsString, FilePath);

                sParamsString = string.Format("{0}", gVis.UseRefMatching2);
                WritePrivateProfileString(sSection, string.Format("UseRefMatching2"), sParamsString, FilePath);

                sParamsString = string.Format("{0}", gVis.UseXY2LineResult);
                WritePrivateProfileString(sSection, string.Format("UseXY2LineResult"), sParamsString, FilePath);

                sParamsString = string.Format("{0}", gVis.Use4DirDimensionCalc);
                WritePrivateProfileString(sSection, string.Format("Use4DirDimensionCalc"), sParamsString, FilePath);

                sParamsString = string.Format("{0}", gVis.UseModuleExist);
                WritePrivateProfileString(sSection, string.Format("UseModuleExist"), sParamsString, FilePath);

                sParamsString = string.Format("{0}", gVis.UseTrayBarcode);
                WritePrivateProfileString(sSection, string.Format("UseTrayBarcode"), sParamsString, FilePath);

                sParamsString = string.Format("{0}", gVis.UseMasterROI);
                WritePrivateProfileString(sSection, string.Format("UseMasterROI"), sParamsString, FilePath);

                sParamsString = string.Format("{0}", gVis.UseMixing);
                WritePrivateProfileString(sSection, string.Format("UseMixing"), sParamsString, FilePath);

                sParamsString = string.Format("{0}", gVis.UseDisplayResult);
                WritePrivateProfileString(sSection, string.Format("UseDisplayResult"), sParamsString, FilePath);

                sParamsString = string.Format("{0}", gVis.UseDataMatrixOrientation);
                WritePrivateProfileString(sSection, string.Format("UseDataMatrixOrientation"), sParamsString, FilePath);

                sParamsString = string.Format("{0}", (int)gVis.ExpectedDataMatrixOrientation);
                WritePrivateProfileString(sSection, string.Format("ExpectedDataMatrixOrientation"), sParamsString, FilePath);

                for (int i = 0; i < (int)eLight.Count; i++)
                {
                    sParamsString = string.Format("{0}", gVis.Light_Ch[i]);
                    WritePrivateProfileString(sSection, string.Format("Light_Ch {0}", i), sParamsString, FilePath);
                }
                for (int i = 0; i < (int)eLight.Count; i++)
                {
                    for (int j = 0; j < (int)eInspType.Count; j++)
                    {
                        sParamsString = string.Format("{0}", gVis.Light[i, j]);
                        WritePrivateProfileString(sSection, string.Format("Light {0} {1}", i, j), sParamsString, FilePath);
                    }
                }

                for (int nCamID = 0; nCamID < (int)eCam.Count; nCamID++)
                {
                    if (nCamID == (int)eCam.Marking)
                    {
                        sParamsString = string.Format("{0},{1},{2},{3}",
                        gVis.TeachInfo[nCamID].Score,
                        gVis.TeachInfo[nCamID].Spec.X,
                        gVis.TeachInfo[nCamID].Spec.Y,
                        gVis.TeachInfo[nCamID].Spec.T);
                        WritePrivateProfileString(sSection, string.Format("Cam {0} Score/Spec", nCamID), sParamsString, FilePath);

                        for (int i = 0; i < (int)eModelID.Count; i++)
                        {
                            sParamsString = string.Format("{0},{1},{2}", gVis.TeachInfo[nCamID].OriginPos[i].X, gVis.TeachInfo[nCamID].OriginPos[i].Y, gVis.TeachInfo[nCamID].OriginPos[i].T);
                            WritePrivateProfileString(sSection, string.Format("Cam {0} OriginPos {1}", nCamID, i), sParamsString, FilePath);

                            sParamsString = string.Format("{0},{1},{2},{3}",
                            gVis.TeachInfo[nCamID].Match_SearchROI[i].X,
                            gVis.TeachInfo[nCamID].Match_SearchROI[i].Y,
                            gVis.TeachInfo[nCamID].Match_SearchROI[i].Width,
                            gVis.TeachInfo[nCamID].Match_SearchROI[i].Height);
                            WritePrivateProfileString(sSection, string.Format("Cam {0} Matching Search ROI {1}", nCamID, i), sParamsString, FilePath);

                            sParamsString = string.Format("{0},{1},{2},{3}",
                            gVis.TeachInfo[nCamID].Match_ModelROI[i].X,
                            gVis.TeachInfo[nCamID].Match_ModelROI[i].Y,
                            gVis.TeachInfo[nCamID].Match_ModelROI[i].Width,
                            gVis.TeachInfo[nCamID].Match_ModelROI[i].Height);
                            WritePrivateProfileString(sSection, string.Format("Cam {0} Matching Model ROI {1}", nCamID, i), sParamsString, FilePath);
                        }

                        for (int nLineID = 0; nLineID < 4; nLineID++)
                        {
                            sParamsString = string.Format("{0}", (int)gVis.TeachInfo[nCamID].EdgeLine[nLineID].EdgePolarity);
                            WritePrivateProfileString(sSection, string.Format("Cam {0} Edge Line {1} EdgePolarity", nCamID, nLineID), sParamsString, FilePath);

                            sParamsString = string.Format("{0}", (int)gVis.TeachInfo[nCamID].EdgeLine[nLineID].EdgeDir);
                            WritePrivateProfileString(sSection, string.Format("Cam {0} Edge Line {1} EdgeDir", nCamID, nLineID), sParamsString, FilePath);

                            sParamsString = string.Format("{0},{1},{2},{3}",
                                    gVis.TeachInfo[nCamID].EdgeLine[nLineID].SearchROI.X,
                                    gVis.TeachInfo[nCamID].EdgeLine[nLineID].SearchROI.Y,
                                    gVis.TeachInfo[nCamID].EdgeLine[nLineID].SearchROI.Width,
                                    gVis.TeachInfo[nCamID].EdgeLine[nLineID].SearchROI.Height);
                            WritePrivateProfileString(sSection, string.Format("Cam {0} Edge Line {1} SearchROI", nCamID, nLineID), sParamsString, FilePath);

                            sParamsString = string.Format("{0}", gVis.TeachInfo[nCamID].EdgeLine[nLineID].CaliperCount);
                            WritePrivateProfileString(sSection, string.Format("Cam {0} Edge Line {1} CaliperCount", nCamID, nLineID), sParamsString, FilePath);

                            sParamsString = string.Format("{0}", gVis.TeachInfo[nCamID].EdgeLine[nLineID].IgnoreEdge);
                            WritePrivateProfileString(sSection, string.Format("Cam {0} Edge Line {1} IgnoreEdge", nCamID, nLineID), sParamsString, FilePath);

                            sParamsString = string.Format("{0}", gVis.TeachInfo[nCamID].EdgeLine[nLineID].Threshold);
                            WritePrivateProfileString(sSection, string.Format("Cam {0} Edge Line {1} Threshold", nCamID, nLineID), sParamsString, FilePath);

                            sParamsString = string.Format("{0}", gVis.TeachInfo[nCamID].EdgeLine[nLineID].X0Thresh);
                            WritePrivateProfileString(sSection, string.Format("Cam {0} Edge Line {1} X0Thresh", nCamID, nLineID), sParamsString, FilePath);
                        }

                        sParamsString = string.Format("{0},{1}", gVis.TeachInfo[nCamID].LineOriginPos.X, gVis.TeachInfo[nCamID].LineOriginPos.Y);
                        WritePrivateProfileString(sSection, string.Format("Cam {0} LineOriginPos", nCamID), sParamsString, FilePath);

                        sParamsString = string.Format("{0},{1},{2},{3},{4},{5}",
                        gVis.TeachInfo[nCamID].Dimension.X,
                        gVis.TeachInfo[nCamID].Dimension.Y,
                        gVis.TeachInfo[nCamID].Dimension.T,
                        gVis.TeachInfo[nCamID].LineSpec.X,
                        gVis.TeachInfo[nCamID].LineSpec.Y,
                        gVis.TeachInfo[nCamID].LineSpec.T);
                        WritePrivateProfileString(sSection, string.Format("Cam {0} Decode Dimension", nCamID), sParamsString, FilePath);

                        sParamsString = string.Format("{0},{1},{2},{3},{4},{5},{6},{7},{8}",
                        gVis.TeachInfo[nCamID].DimensionSpecXLMin,
                        gVis.TeachInfo[nCamID].DimensionSpecXLMax,
                        gVis.TeachInfo[nCamID].DimensionSpecYTMin,
                        gVis.TeachInfo[nCamID].DimensionSpecYTMax,
                        gVis.TeachInfo[nCamID].DimensionSpecXRMin,
                        gVis.TeachInfo[nCamID].DimensionSpecXRMax,
                        gVis.TeachInfo[nCamID].DimensionSpecYBMin,
                        gVis.TeachInfo[nCamID].DimensionSpecYBMax,
                        gVis.TeachInfo[nCamID].DimensionSpecT);
                        WritePrivateProfileString(sSection, string.Format("Cam {0} Decode DimensionSpec", nCamID), sParamsString, FilePath);

                        sParamsString = string.Format("{0},{1}", gVis.TeachInfo[nCamID].DimensionResultOffset.X, gVis.TeachInfo[nCamID].DimensionResultOffset.Y);
                        WritePrivateProfileString(sSection, string.Format("Cam {0} DimensionResultOffset", nCamID), sParamsString, FilePath);

                        sParamsString = string.Format("{0},{1}", gVis.TeachInfo[nCamID].DimensionResultOffset2.X, gVis.TeachInfo[nCamID].DimensionResultOffset2.Y);
                        WritePrivateProfileString(sSection, string.Format("Cam {0} DimensionResultOffset2", nCamID), sParamsString, FilePath);

                        sParamsString = string.Format("{0},{1},{2}",
                        gVis.TeachInfo[nCamID].BarcodeSize.X,
                        gVis.TeachInfo[nCamID].BarcodeSize.Y,
                        gVis.TeachInfo[nCamID].BarcodeSizeSpec);
                        WritePrivateProfileString(sSection, string.Format("Cam {0} Decode Size", nCamID), sParamsString, FilePath);

                        sParamsString = string.Format("{0},{1}", gVis.TeachInfo[nCamID].BarcodeSizeOffset.X, gVis.TeachInfo[nCamID].BarcodeSizeOffset.Y);
                        WritePrivateProfileString(sSection, string.Format("Cam {0} BarcodeSizeOffset", nCamID), sParamsString, FilePath);

                        sParamsString = string.Format("{0}", gVis.TeachInfo[nCamID].LineCompareTSpec);
                        WritePrivateProfileString(sSection, string.Format("Cam {0} LineCompareTSpec", nCamID), sParamsString, FilePath);

                        sParamsString = string.Format("{0}", (int)gVis.OriginDir);
                        WritePrivateProfileString(sSection, string.Format("Cam {0} OriginDir", nCamID), sParamsString, FilePath);

                        sParamsString = string.Format("{0}", gVis.TeachInfo[nCamID].IntersectPointDistSpec);
                        WritePrivateProfileString(sSection, string.Format("Cam {0} IntersectPointDistSpec", nCamID), sParamsString, FilePath);

                        sParamsString = string.Format("{0},{1},{2},{3}",
                        gVis.TeachInfo[nCamID].Decode_SearchROI.X,
                        gVis.TeachInfo[nCamID].Decode_SearchROI.Y,
                        gVis.TeachInfo[nCamID].Decode_SearchROI.Width,
                        gVis.TeachInfo[nCamID].Decode_SearchROI.Height);
                        WritePrivateProfileString(sSection, string.Format("Cam {0} Decode Search ROI", nCamID), sParamsString, FilePath);

                        sParamsString = string.Format("{0},{1},{2},{3}",
                        gVis.TeachInfo[nCamID].Decode_MasterROI.X,
                        gVis.TeachInfo[nCamID].Decode_MasterROI.Y,
                        gVis.TeachInfo[nCamID].Decode_MasterROI.Width,
                        gVis.TeachInfo[nCamID].Decode_MasterROI.Height);
                        WritePrivateProfileString(sSection, string.Format("Cam {0} Decode Master ROI", nCamID), sParamsString, FilePath);

                        sParamsString = string.Format("{0},{1}", gVis.TeachInfo[(int)eCam.Marking].MasterROISpec.X, gVis.TeachInfo[(int)eCam.Marking].MasterROISpec.Y);
                        WritePrivateProfileString(sSection, string.Format("Cam {0} Decode Master ROI Spec", (int)eCam.Marking), sParamsString, FilePath);

                        sParamsString = string.Format("{0},{1},{2},{3}",
                        gVis.TeachInfo[nCamID].Model_CropROI.X,
                        gVis.TeachInfo[nCamID].Model_CropROI.Y,
                        gVis.TeachInfo[nCamID].Model_CropROI.Width,
                        gVis.TeachInfo[nCamID].Model_CropROI.Height);
                        WritePrivateProfileString(sSection, string.Format("Cam {0} Model Crop ROI", nCamID), sParamsString, FilePath);

                        sParamsString = string.Format("{0},{1},{2},{3}",
                        gVis.TeachInfo[nCamID].TrayID_SearchROI.X,
                        gVis.TeachInfo[nCamID].TrayID_SearchROI.Y,
                        gVis.TeachInfo[nCamID].TrayID_SearchROI.Width,
                        gVis.TeachInfo[nCamID].TrayID_SearchROI.Height);
                        WritePrivateProfileString(sSection, string.Format("Cam {0} TrayID Search ROI", nCamID), sParamsString, FilePath);

                        sParamsString = string.Format("{0},{1}", gVis.TeachInfo[nCamID].DimensionLineLength.X, gVis.TeachInfo[nCamID].DimensionLineLength.Y);
                        WritePrivateProfileString(sSection, string.Format("Cam {0} DimensionLineLength", nCamID), sParamsString, FilePath);
                    }

                    sParamsString = string.Format("{0},{1},{2},{3}",
                    gVis.TeachInfo[nCamID].Blob.SearchROI.X,
                    gVis.TeachInfo[nCamID].Blob.SearchROI.Y,
                    gVis.TeachInfo[nCamID].Blob.SearchROI.Width,
                    gVis.TeachInfo[nCamID].Blob.SearchROI.Height);
                    WritePrivateProfileString(sSection, string.Format("Cam {0} Blob Search ROI", nCamID), sParamsString, FilePath);

                    sParamsString = string.Format("{0},{1},{2},{3},{4},{5}", (int)gVis.TeachInfo[nCamID].Blob.Polarity, gVis.TeachInfo[nCamID].Blob.Threshold, gVis.TeachInfo[nCamID].Blob.Area_Min, gVis.TeachInfo[nCamID].Blob.Area_Max, gVis.TeachInfo[nCamID].Blob.OKArea_Min, gVis.TeachInfo[nCamID].Blob.OKArea_Max);
                    WritePrivateProfileString(sSection, string.Format("Cam {0} Blob", nCamID), sParamsString, FilePath);

                    sParamsString = string.Format("{0}", gVis.TeachInfo[nCamID].ExposureTime);
                    WritePrivateProfileString(sSection, string.Format("Cam {0} ExposureTime", nCamID), sParamsString, FilePath);
                }

                VisionProcessCtrl.Instance.SaveData(sDeviceName);
                return true;
            }
            catch
            {
                gUtil.MsgBox(sDeviceName + " Vision Recipe Save Fail", 0, TitleType.MsgCaution, FormType.Normal, BtnType.OkOnly, "", "", "");
                return false;
            }
        }

        public static void LoadConfigData()
        {
            int nLen;
            string sLoadStr;
            string[] sBufferStr = new string[20];
            StringBuilder sParamsString = new StringBuilder(80);

            try
            {
                // ************************************************************************************************************************
                //                                                    Last Device
                // ************************************************************************************************************************
                nLen = GetPrivateProfileString("System Params", "Equipment ID", "EQPID", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gMC.EQPID = sLoadStr.Substring(0, nLen);

                nLen = GetPrivateProfileString("System Params", "Equipment Name", "TRAY MARKING SYSTEM", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gMC.EQPName = sLoadStr.Substring(0, nLen);

                nLen = GetPrivateProfileString("System Params", "Last Device Name", "Default.dat", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gMC.LastDevice = sLoadStr.Substring(0, nLen);

                nLen = GetPrivateProfileString("System Params", "Monitor Left Position", "true", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gMC.FormLeft = Convert.ToBoolean(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString("System Params", "Operator ID", "NONE", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gMC.OPID = sLoadStr.Substring(0, nLen);

                nLen = GetPrivateProfileString("System Params", "Language", "0", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gMC.Language = (eLanguage)Convert.ToInt32(sLoadStr.Substring(0, nLen));
                // ************************************************************************************************************************
                //                                                    Password
                // ************************************************************************************************************************
                nLen = GetPrivateProfileString("System Password Params", "Engineer Password", "0", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gMC.EngineerPassword = sLoadStr.Substring(0, nLen);

                nLen = GetPrivateProfileString("System Password Params", "Admin Password", "0000", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gMC.AdminPassword = sLoadStr.Substring(0, nLen);

                // ************************************************************************************************************************
                //                                                    TCP/IP SETTING
                // ************************************************************************************************************************
                nLen = GetPrivateProfileString("TCP/IP Params", "Server TCP/IP Address", "127.0.0.1", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gTCPIP.ServerAdd = sLoadStr.Substring(0, nLen);

                nLen = GetPrivateProfileString("TCP/IP Params", "Server TCP/IP Port", "5002", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gTCPIP.ServerPort = sLoadStr.Substring(0, nLen);

                nLen = GetPrivateProfileString("TCP/IP Params", "Server TCP/IP Server Type 0-Server 1-Client", "1", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gTCPIP.ServerMode = Convert.ToInt32(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString("TCP/IP Params", "Laser TCP/IP Address", "127.0.0.1", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gTCPIP.LaserAdd[0] = sLoadStr.Substring(0, nLen);

                nLen = GetPrivateProfileString("TCP/IP Params", "Laser TCP/IP Port", "7456", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gTCPIP.LaserPort[0] = sLoadStr.Substring(0, nLen);

                nLen = GetPrivateProfileString("TCP/IP Params", "Laser TCP/IP Server Type 0-Server 1-Client", "1", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gTCPIP.LaserMode[0] = Convert.ToInt32(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString("TCP/IP Params", "Laser Type", "0", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gTCPIP.LaserType = (LaserType)Convert.ToInt32(sLoadStr.Substring(0, nLen));

                // ************************************************************************************************************************
                //                                                    RS232 SETTING
                // ************************************************************************************************************************
                nLen = GetPrivateProfileString("RS-232 Params", "Light Port 0", "COM1", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gSerial.Light_Port[0] = sLoadStr.Substring(0, nLen);

                nLen = GetPrivateProfileString("RS-232 Params", "Light Baudrate 0", "9600", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gSerial.Light_Baudrate[0] = Convert.ToInt32(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString("RS-232 Params", "HandBarcode Port", "COM3", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gSerial.HandBarcode_Port = sLoadStr.Substring(0, nLen);

                nLen = GetPrivateProfileString("RS-232 Params", "HandBarcode Baudrate", "9600", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gSerial.HandBarcode_Baudrate = Convert.ToInt32(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString("RS-232 Params", "InlineNeck Port", "COM2", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gSerial.InlineNeck_Port = sLoadStr.Substring(0, nLen);

                nLen = GetPrivateProfileString("RS-232 Params", "InlineNeck Baudrate", "19200", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gSerial.InlineNeck_Baudrate = Convert.ToInt32(sLoadStr.Substring(0, nLen));

                // ************************************************************************************************************************
                //                                                    Use Process Setting
                // ************************************************************************************************************************
                nLen = GetPrivateProfileString("Use Params", "Use MES", "false", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gUse.MES = Convert.ToBoolean(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString("Use Params", "Use Door", "true", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gUse.Door = Convert.ToBoolean(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString("Use Params", "Use Save Image", "true", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gUse.SaveImage = Convert.ToBoolean(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString("Use Params", "Use Save Origin Image", "false", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gUse.SaveOriginImage = Convert.ToBoolean(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString("Use Params", "Use Save NG Image", "true", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gUse.SaveNGImage = Convert.ToBoolean(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString("Use Params", "Use MarkedDataCheck", "true", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gUse.MarkedDataCheck = Convert.ToBoolean(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString("Use Params", "Use LogStandardization", "false", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gUse.LogStandardization = Convert.ToBoolean(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString("Use Params", "Use LAS Image", "true", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gUse.LASImage = Convert.ToBoolean(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString("Use Params", "Use LAS Log", "true", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gUse.LASLog = Convert.ToBoolean(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString("Use Params", "Use LAS Door Log", "true", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gUse.LASDoorLog = Convert.ToBoolean(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString("Use Params", "Use PushBar", "true", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gUse.PushBar = Convert.ToBoolean(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString("Use Params", "Use Sensor Shuttle Tray", "true", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gUse.SensorShuttleTray = Convert.ToBoolean(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString("Use Params", "Use Sensor PushBar B Type", "false", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gUse.SensorPushBarBType = Convert.ToBoolean(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString("Use Params", "Use InlineMode", "false", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gUse.InlineMode = Convert.ToBoolean(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString("Use Params", "Use Idle Reason", "false", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gUse.IdleReason = Convert.ToBoolean(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString("Use Params", "Use IdleReasonCase_ErrorRun", "true", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gUse.IdleReasonCase_ErrorRun = Convert.ToBoolean(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString("Use Params", "Use IdleReasonCase_ErrorIdleRun", "true", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gUse.IdleReasonCase_ErrorIdleRun = Convert.ToBoolean(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString("Use Params", "Use IdleReasonCase_IdleErrorRun", "true", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gUse.IdleReasonCase_IdleErrorRun = Convert.ToBoolean(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString("Use Params", "Use NewLightController", "true", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gUse.NewLightController = Convert.ToBoolean(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString("Use Params", "Use EEEERCodeCompare", "false", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gUse.CodeCompare = Convert.ToBoolean(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString("Use Params", "Use AutoRunLotIDCompare", "false", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gUse.AutoRunLotIDCompare = Convert.ToBoolean(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString("Use Params", "Use CheckCTQ", "false", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gUse.CheckCTQ = Convert.ToBoolean(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString("Use Params", "Use NeckInlineDataSend", "false", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gUse.NeckInlineDataSend = Convert.ToBoolean(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString("Use Params", "Use ShowReceivePopup", "false", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gUse.ShowReceivePopup = Convert.ToBoolean(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString("Use Params", "Use RemoveCoverTray", "false", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gUse.RemoveCoverTray = Convert.ToBoolean(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString("Use Params", "Use EQPStateReportNew", "false", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gUse.EQPStateReportNew = Convert.ToBoolean(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString("Use Params", "Use MBOMCheck", "false", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gUse.MBOMCheck = Convert.ToBoolean(sLoadStr.Substring(0, nLen));

                // ************************************************************************************************************************
                //                                                    System Delay Time Data
                // ************************************************************************************************************************
                nLen = GetPrivateProfileString("Delay Time Params", "MES", "3000", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gDelay.MES = Convert.ToInt64(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString("Delay Time Params", "Laser", "3000", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gDelay.Laser = Convert.ToInt64(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString("Delay Time Params", "ShuttleAlign", "300", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gDelay.ShuttleAlign = Convert.ToInt64(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString("Delay Time Params", "LaserMove", "100", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gDelay.LaserMove = Convert.ToInt64(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString("Delay Time Params", "Cam Move", "100", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gDelay.CamMove = Convert.ToInt64(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString("Delay Time Params", "AutoLvlDown", "0", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gDelay.AutoLvlDown = Convert.ToInt64(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString("Delay Time Params", "AutoEnableDoor", "0", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gDelay.AutoEnableDoor = Convert.ToInt64(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString("Delay Time Params", "IdleReasonCase_ErrorRun", "180000", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gDelay.IdleReasonCase_ErrorRun = Convert.ToInt64(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString("Delay Time Params", "IdleReasonCase_ErrorIdleRun", "180000", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gDelay.IdleReasonCase_ErrorIdleRun = Convert.ToInt64(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString("Delay Time Params", "IdleReasonCase_IdleErrorRun", "180000", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gDelay.IdleReasonCase_IdleErrorRun = Convert.ToInt64(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString("Delay Time Params", "NeckAck", "100", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gDelay.NeckAck = Convert.ToInt64(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString("Delay Time Params", "PushBarDown", "500", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gDelay.PushBarDown = Convert.ToInt64(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString("Delay Time Params", "ModuleDetect", "10", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gDelay.ModuleDetect = Convert.ToInt64(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString("Delay Time Params", "NeckDataAck", "500", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gDelay.NeckDataAck = Convert.ToInt64(sLoadStr.Substring(0, nLen));

                // ************************************************************************************************************************
                //                                                    Option Data
                // ************************************************************************************************************************
                nLen = GetPrivateProfileString("Option Params", "Retry Vision", "0", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gSet.Retry_Vision = Convert.ToInt32(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString("Option Params", "Retry MES", "3", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gSet.Retry_MES = Convert.ToInt32(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString("Option Params", "MarkedDataStorageCnt", "100000", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gSet.MarkedDataStorageCnt = Convert.ToInt32(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString("Option Params", "ProcessName", "ProcessName", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gSet.ProcessName = sLoadStr.Substring(0, nLen);

                nLen = GetPrivateProfileString("Option Params", "PCName", "PCName", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gSet.PCName = sLoadStr.Substring(0, nLen);

                nLen = GetPrivateProfileString("Option Params", "Line ID", "Campus 1 FOL", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gSet.LineID = sLoadStr.Substring(0, nLen);

                nLen = GetPrivateProfileString("Option Params", "LAS Station", "Station", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gSet.LASStation = sLoadStr.Substring(0, nLen);

                nLen = GetPrivateProfileString("Option Params", "LASSite", "Gumi Campus 1 Area", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gSet.LASSite = sLoadStr.Substring(0, nLen);

                nLen = GetPrivateProfileString("Option Params", "LAS Image Folder", @"D:\EVMS\TP\LOGT", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gDir.LASImage = sLoadStr.Substring(0, nLen);

                nLen = GetPrivateProfileString("Option Params", "LAS Log Folder", @"D:\EVMS\TP\LOGT", sParamsString, 80, gDir.Setting + "\\System.cfg");
                sLoadStr = sParamsString.ToString(); gDir.LASLOG = sLoadStr.Substring(0, nLen);

                // ************************************************************************************************************************
                //                                                    Vision Pararm
                // ************************************************************************************************************************

                for (int i = 0; i < (int)eCam.Count; i++)
                {
                    nLen = GetPrivateProfileString("Vision Params", string.Format("Camera {0} Serial", i), "22819535", sParamsString, 80, gDir.Setting + "\\System.cfg");
                    sLoadStr = sParamsString.ToString(); gVis.CamInfo[i].Serial = sLoadStr.Substring(0, nLen);
                    nLen = GetPrivateProfileString("Vision Params", string.Format("Camera {0} Width", i), "1280", sParamsString, 80, gDir.Setting + "\\System.cfg");
                    sLoadStr = sParamsString.ToString(); gVis.CamInfo[i].Width = Convert.ToInt32(sLoadStr.Substring(0, nLen));
                    nLen = GetPrivateProfileString("Vision Params", string.Format("Camera {0} Height", i), "960", sParamsString, 80, gDir.Setting + "\\System.cfg");
                    sLoadStr = sParamsString.ToString(); gVis.CamInfo[i].Height = Convert.ToInt32(sLoadStr.Substring(0, nLen));
                    nLen = GetPrivateProfileString("Vision Params", string.Format("Camera {0} Resolution X", i), "1", sParamsString, 80, gDir.Setting + "\\System.cfg");
                    sLoadStr = sParamsString.ToString(); gVis.CamInfo[i].ResolutionX = Convert.ToDouble(sLoadStr.Substring(0, nLen));
                    nLen = GetPrivateProfileString("Vision Params", string.Format("Camera {0} Resolution Y", i), "1", sParamsString, 80, gDir.Setting + "\\System.cfg");
                    sLoadStr = sParamsString.ToString(); gVis.CamInfo[i].ResolutionY = Convert.ToDouble(sLoadStr.Substring(0, nLen));
                    nLen = GetPrivateProfileString("Vision Params", string.Format("Camera {0} Flip", i), "0", sParamsString, 80, gDir.Setting + "\\System.cfg");
                    sLoadStr = sParamsString.ToString(); gVis.CamInfo[i].Flip = Convert.ToInt32(sLoadStr.Substring(0, nLen));
                }
                return;

            }
            catch
            {
                gUtil.MsgBox("System Data Load Fail", 0, TitleType.MsgCaution, FormType.Normal, BtnType.OkOnly);
                return;
            }
        }

        public static void SaveConfigData(bool bFileDelete = false)
        {
            string sParamsString;

            try
            {
                if (bFileDelete && File.Exists(gDir.Setting + "\\System.cfg"))
                {
                    File.Delete(gDir.Setting + "\\System.cfg");
                }
                // ************************************************************************************************************************
                //                                                    Last Device
                // ************************************************************************************************************************
                sParamsString = Convert.ToString(gMC.EQPID);
                WritePrivateProfileString("System Params", "Equipment ID", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gMC.EQPName);
                WritePrivateProfileString("System Params", "Equipment Name", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gMC.LastDevice);
                WritePrivateProfileString("System Params", "Last Device Name", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gMC.FormLeft);
                WritePrivateProfileString("System Params", "Monitor Left Position", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gMC.OPID);
                WritePrivateProfileString("System Params", "Operator ID", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(Convert.ToInt32(gMC.Language));
                WritePrivateProfileString("System Params", "Language", sParamsString, gDir.Setting + "\\System.cfg");
                // ************************************************************************************************************************
                //                                                    Password
                // ************************************************************************************************************************
                sParamsString = Convert.ToString(gMC.EngineerPassword);
                WritePrivateProfileString("System Password Params", "Engineer Password", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gMC.AdminPassword);
                WritePrivateProfileString("System Password Params", "Admin Password", sParamsString, gDir.Setting + "\\System.cfg");

                // ************************************************************************************************************************
                //                                                    TCP/IP SETTING
                // ************************************************************************************************************************

                sParamsString = Convert.ToString(gTCPIP.ServerAdd);
                WritePrivateProfileString("TCP/IP Params", "Server TCP/IP Address", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gTCPIP.ServerPort);
                WritePrivateProfileString("TCP/IP Params", "Server TCP/IP Port", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gTCPIP.ServerMode);
                WritePrivateProfileString("TCP/IP Params", "Server TCP/IP Server Type 0-Server 1-Client", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gTCPIP.LaserAdd[0]);
                WritePrivateProfileString("TCP/IP Params", "Laser TCP/IP Address", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gTCPIP.LaserPort[0]);
                WritePrivateProfileString("TCP/IP Params", "Laser TCP/IP Port", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gTCPIP.LaserMode[0]);
                WritePrivateProfileString("TCP/IP Params", "Laser TCP/IP Server Type 0-Server 1-Client", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString((int)gTCPIP.LaserType);
                WritePrivateProfileString("TCP/IP Params", "Laser Type", sParamsString, gDir.Setting + "\\System.cfg");
                // ************************************************************************************************************************
                //                                                    RS 232
                // ************************************************************************************************************************
                sParamsString = Convert.ToString(gSerial.Light_Port[0]);
                WritePrivateProfileString("RS-232 Params", "Light Port 0", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gSerial.Light_Baudrate[0]);
                WritePrivateProfileString("RS-232 Params", "Light Baudrate 0", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gSerial.HandBarcode_Port);
                WritePrivateProfileString("RS-232 Params", "HandBarcode Port", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gSerial.HandBarcode_Baudrate);
                WritePrivateProfileString("RS-232 Params", "HandBarcode Baudrate", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gSerial.InlineNeck_Port);
                WritePrivateProfileString("RS-232 Params", "InlineNeck Port", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gSerial.InlineNeck_Baudrate);
                WritePrivateProfileString("RS-232 Params", "InlineNeck Baudrate", sParamsString, gDir.Setting + "\\System.cfg");

                // ************************************************************************************************************************
                //                                                    Use Process Setting
                // ************************************************************************************************************************
                sParamsString = Convert.ToString(gUse.MES);
                WritePrivateProfileString("Use Params", "Use MES", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gUse.Door);
                WritePrivateProfileString("Use Params", "Use Door", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gUse.SaveImage);
                WritePrivateProfileString("Use Params", "Use Save Image", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gUse.SaveOriginImage);
                WritePrivateProfileString("Use Params", "Use Save Origin Image", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gUse.SaveNGImage);
                WritePrivateProfileString("Use Params", "Use Save NG Image", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gUse.MarkedDataCheck);
                WritePrivateProfileString("Use Params", "Use MarkedDataCheck", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gUse.LogStandardization);
                WritePrivateProfileString("Use Params", "Use LogStandardization", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gUse.LASImage);
                WritePrivateProfileString("Use Params", "Use LAS Image", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gUse.LASLog);
                WritePrivateProfileString("Use Params", "Use LAS Log", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gUse.LASDoorLog);
                WritePrivateProfileString("Use Params", "Use LAS Door Log", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gUse.PushBar);
                WritePrivateProfileString("Use Params", "Use PushBar", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gUse.SensorShuttleTray);
                WritePrivateProfileString("Use Params", "Use Sensor Shuttle Tray", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gUse.SensorPushBarBType);
                WritePrivateProfileString("Use Params", "Use Sensor PushBar B Type", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gUse.InlineMode);
                WritePrivateProfileString("Use Params", "Use InlineMode", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gUse.IdleReason);
                WritePrivateProfileString("Use Params", "Use Idle Reason", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gUse.IdleReasonCase_ErrorRun);
                WritePrivateProfileString("Use Params", "Use IdleReasonCase_ErrorRun", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gUse.IdleReasonCase_ErrorIdleRun);
                WritePrivateProfileString("Use Params", "Use IdleReasonCase_ErrorIdleRun", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gUse.IdleReasonCase_IdleErrorRun);
                WritePrivateProfileString("Use Params", "Use IdleReasonCase_IdleErrorRun", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gUse.NewLightController);
                WritePrivateProfileString("Use Params", "Use NewLightController", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gUse.CodeCompare);
                WritePrivateProfileString("Use Params", "Use EEEERCodeCompare", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gUse.AutoRunLotIDCompare);
                WritePrivateProfileString("Use Params", "Use AutoRunLotIDCompare", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gUse.CheckCTQ);
                WritePrivateProfileString("Use Params", "Use CheckCTQ", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gUse.NeckInlineDataSend);
                WritePrivateProfileString("Use Params", "Use NeckInlineDataSend", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gUse.ShowReceivePopup);
                WritePrivateProfileString("Use Params", "Use ShowReceivePopup", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gUse.RemoveCoverTray);
                WritePrivateProfileString("Use Params", "Use RemoveCoverTray", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gUse.MBOMCheck);
                WritePrivateProfileString("Use Params", "Use MBOMCheck", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gUse.EQPStateReportNew);
                WritePrivateProfileString("Use Params", "Use EQPStateReportNew", sParamsString, gDir.Setting + "\\System.cfg");

                // ************************************************************************************************************************
                //                                                    System Delay Time Data
                // ************************************************************************************************************************
                sParamsString = Convert.ToString(gDelay.MES);
                WritePrivateProfileString("Delay Time Params", "MES", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gDelay.Laser);
                WritePrivateProfileString("Delay Time Params", "Laser", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gDelay.ShuttleAlign);
                WritePrivateProfileString("Delay Time Params", "ShuttleAlign", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gDelay.LaserMove);
                WritePrivateProfileString("Delay Time Params", "LaserMove", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gDelay.CamMove);
                WritePrivateProfileString("Delay Time Params", "Cam Move", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gDelay.AutoLvlDown);
                WritePrivateProfileString("Delay Time Params", "AutoLvlDown", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gDelay.AutoEnableDoor);
                WritePrivateProfileString("Delay Time Params", "AutoEnableDoor", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gDelay.IdleReasonCase_ErrorRun);
                WritePrivateProfileString("Delay Time Params", "IdleReasonCase_ErrorRun", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gDelay.IdleReasonCase_ErrorIdleRun);
                WritePrivateProfileString("Delay Time Params", "IdleReasonCase_ErrorIdleRun", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gDelay.IdleReasonCase_IdleErrorRun);
                WritePrivateProfileString("Delay Time Params", "IdleReasonCase_IdleErrorRun", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gDelay.NeckAck);
                WritePrivateProfileString("Delay Time Params", "NeckAck", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gDelay.PushBarDown);
                WritePrivateProfileString("Delay Time Params", "PushBarDown", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gDelay.ModuleDetect);
                WritePrivateProfileString("Delay Time Params", "ModuleDetect", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gDelay.NeckDataAck);
                WritePrivateProfileString("Delay Time Params", "NeckDataAck", sParamsString, gDir.Setting + "\\System.cfg");

                // ************************************************************************************************************************
                //                                                    Option Data
                // ************************************************************************************************************************
                sParamsString = Convert.ToString(gSet.Retry_Vision);
                WritePrivateProfileString("Option Params", "Retry Vision", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gSet.Retry_MES);
                WritePrivateProfileString("Option Params", "Retry MES", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gSet.MarkedDataStorageCnt);
                WritePrivateProfileString("Option Params", "MarkedDataStorageCnt", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gSet.ProcessName);
                WritePrivateProfileString("Option Params", "ProcessName", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gSet.PCName);
                WritePrivateProfileString("Option Params", "PCName", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gSet.LineID);
                WritePrivateProfileString("Option Params", "Line ID", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gSet.LASStation);
                WritePrivateProfileString("Option Params", "LAS Station", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gSet.LASSite);
                WritePrivateProfileString("Option Params", "LASSite", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gDir.LASLOG);
                WritePrivateProfileString("Option Params", "LAS Log Folder", sParamsString, gDir.Setting + "\\System.cfg");

                sParamsString = Convert.ToString(gDir.LASImage);
                WritePrivateProfileString("Option Params", "LAS Image Folder", sParamsString, gDir.Setting + "\\System.cfg");

                // ************************************************************************************************************************
                //                                                   Vision Params
                // ************************************************************************************************************************
                for (int i = 0; i < (int)eCam.Count; i++)
                {
                    sParamsString = Convert.ToString(gVis.CamInfo[i].Serial);
                    WritePrivateProfileString("Vision Params", string.Format("Camera {0} Serial", i), sParamsString, gDir.Setting + "\\System.cfg");
                    sParamsString = Convert.ToString(gVis.CamInfo[i].Width);
                    WritePrivateProfileString("Vision Params", string.Format("Camera {0} Width", i), sParamsString, gDir.Setting + "\\System.cfg");
                    sParamsString = Convert.ToString(gVis.CamInfo[i].Height);
                    WritePrivateProfileString("Vision Params", string.Format("Camera {0} Height", i), sParamsString, gDir.Setting + "\\System.cfg");
                    sParamsString = Convert.ToString(gVis.CamInfo[i].ResolutionX);
                    WritePrivateProfileString("Vision Params", string.Format("Camera {0} Resolution X", i), sParamsString, gDir.Setting + "\\System.cfg");
                    sParamsString = Convert.ToString(gVis.CamInfo[i].ResolutionY);
                    WritePrivateProfileString("Vision Params", string.Format("Camera {0} Resolution Y", i), sParamsString, gDir.Setting + "\\System.cfg");
                    sParamsString = Convert.ToString(gVis.CamInfo[i].Flip);
                    WritePrivateProfileString("Vision Params", string.Format("Camera {0} Flip", i), sParamsString, gDir.Setting + "\\System.cfg");
                }
                return;
            }
            catch
            {
                gUtil.MsgBox("System Data Save Fail", 0, TitleType.MsgCaution, FormType.Normal, BtnType.OkOnly);
                return;
            }
        }

        public static void LoadUserLevel()
        {
            int nLen;
            string sLoadStr;
            StringBuilder sParamsString = new StringBuilder(80);

            try
            {
                // ///Main Screen User Level Setting
                nLen = GetPrivateProfileString("User Level Params", "MAIN SCREEN - HISTORY", "OPERATOR", sParamsString, 80, gDir.Setting + "\\UserLevel.ini");
                sLoadStr = sParamsString.ToString(); gLvl.MainHistory = UserLevelInt(sLoadStr.Substring(0, nLen));
                nLen = GetPrivateProfileString("User Level Params", "MAIN SCREEN - CONFIG", "OPERATOR", sParamsString, 80, gDir.Setting + "\\UserLevel.ini");
                sLoadStr = sParamsString.ToString(); gLvl.MainSetUp = UserLevelInt(sLoadStr.Substring(0, nLen));
                nLen = GetPrivateProfileString("User Level Params", "MAIN SCREEN - TEACHING", "OPERATOR", sParamsString, 80, gDir.Setting + "\\UserLevel.ini");
                sLoadStr = sParamsString.ToString(); gLvl.MainTeach = UserLevelInt(sLoadStr.Substring(0, nLen));
                nLen = GetPrivateProfileString("User Level Params", "MAIN SCREEN - IO", "OPERATOR", sParamsString, 80, gDir.Setting + "\\UserLevel.ini");
                sLoadStr = sParamsString.ToString(); gLvl.MainIO = UserLevelInt(sLoadStr.Substring(0, nLen));
                nLen = GetPrivateProfileString("User Level Params", "MAIN SCREEN - MODEL", "OPERATOR", sParamsString, 80, gDir.Setting + "\\UserLevel.ini");
                sLoadStr = sParamsString.ToString(); gLvl.MainJob = UserLevelInt(sLoadStr.Substring(0, nLen));
                nLen = GetPrivateProfileString("User Level Params", "MAIN SCREEN - EXIT BUTTON", "OPERATOR", sParamsString, 80, gDir.Setting + "\\UserLevel.ini");
                sLoadStr = sParamsString.ToString(); gLvl.MainExit = UserLevelInt(sLoadStr.Substring(0, nLen));
                // ///History Screen User Level Setting
                nLen = GetPrivateProfileString("User Level Params", "HISTORY SCREEN - DELETE", "OPERATOR", sParamsString, 80, gDir.Setting + "\\UserLevel.ini");
                sLoadStr = sParamsString.ToString(); gLvl.HistoryDel = UserLevelInt(sLoadStr.Substring(0, nLen));
                // ///Error Screen User Level Setting
                nLen = GetPrivateProfileString("User Level Params", "ERROR SCREEN - EDIT", "OPERATOR", sParamsString, 80, gDir.Setting + "\\UserLevel.ini");
                sLoadStr = sParamsString.ToString(); gLvl.ErrorEdit = UserLevelInt(sLoadStr.Substring(0, nLen));
                // ///IO Screen User Level Setting
                nLen = GetPrivateProfileString("User Level Params", "IO SCREEN - EDIT", "OPERATOR", sParamsString, 80, gDir.Setting + "\\UserLevel.ini");
                sLoadStr = sParamsString.ToString(); gLvl.IOEdit = UserLevelInt(sLoadStr.Substring(0, nLen));
                nLen = GetPrivateProfileString("User Level Params", "IO SCREEN - TEST", "OPERATOR", sParamsString, 80, gDir.Setting + "\\UserLevel.ini");
                sLoadStr = sParamsString.ToString(); gLvl.IOTest = UserLevelInt(sLoadStr.Substring(0, nLen));
                // ///User Screen User Level Setting
                nLen = GetPrivateProfileString("User Level Params", "USER SCREEN - LEVEL SET", "OPERATOR", sParamsString, 80, gDir.Setting + "\\UserLevel.ini");
                sLoadStr = sParamsString.ToString(); gLvl.UserLvl = UserLevelInt(sLoadStr.Substring(0, nLen));
            }
            catch
            {
            }

        }

        public static void SaveUserLevel()
        {
            string sParamsString;

            try
            {
                // ///Main Screen User Level Setting
                sParamsString = UserLevelStr(gLvl.MainHistory);
                WritePrivateProfileString("User Level Params", "MAIN SCREEN - HISTORY", sParamsString, gDir.Setting + "\\UserLevel.ini");
                sParamsString = UserLevelStr(gLvl.MainSetUp);
                WritePrivateProfileString("User Level Params", "MAIN SCREEN - CONFIG", sParamsString, gDir.Setting + "\\UserLevel.ini");
                sParamsString = UserLevelStr(gLvl.MainTeach);
                WritePrivateProfileString("User Level Params", "MAIN SCREEN - TEACHING", sParamsString, gDir.Setting + "\\UserLevel.ini");
                sParamsString = UserLevelStr(gLvl.MainIO);
                WritePrivateProfileString("User Level Params", "MAIN SCREEN - IO", sParamsString, gDir.Setting + "\\UserLevel.ini");
                sParamsString = UserLevelStr(gLvl.MainJob);
                WritePrivateProfileString("User Level Params", "MAIN SCREEN - MODEL", sParamsString, gDir.Setting + "\\UserLevel.ini");
                sParamsString = UserLevelStr(gLvl.MainExit);
                WritePrivateProfileString("User Level Params", "MAIN SCREEN - EXIT BUTTON", sParamsString, gDir.Setting + "\\UserLevel.ini");
                // ///History Screen User Level Setting
                sParamsString = UserLevelStr(gLvl.HistoryDel);
                WritePrivateProfileString("User Level Params", "HISTORY SCREEN - DELETE", sParamsString, gDir.Setting + "\\UserLevel.ini");
                // ///Error Screen User Level Setting
                sParamsString = UserLevelStr(gLvl.ErrorEdit);
                WritePrivateProfileString("User Level Params", "ERROR SCREEN - EDIT", sParamsString, gDir.Setting + "\\UserLevel.ini");
                // ///IO Screen User Level Setting
                sParamsString = UserLevelStr(gLvl.IOEdit);
                WritePrivateProfileString("User Level Params", "IO SCREEN - EDIT", sParamsString, gDir.Setting + "\\UserLevel.ini");
                sParamsString = UserLevelStr(gLvl.IOTest);
                WritePrivateProfileString("User Level Params", "IO SCREEN - TEST", sParamsString, gDir.Setting + "\\UserLevel.ini");
                // ///User Screen User Level Setting
                sParamsString = UserLevelStr(gLvl.UserLvl);
                WritePrivateProfileString("User Level Params", "USER SCREEN - LEVEL SET", sParamsString, gDir.Setting + "\\UserLevel.ini");
                gFrm.Main.UserLevelSetting();
            }
            catch
            {
            }
        }

        public static ushort UserLevelInt(string strUser)
        {
            switch (strUser)
            {
                case "OPERATOR": return 0;
                case "ENGINEER": return 1;
                case "MASTER": return 2;
                default: return 0;
            }
        }

        public static string UserLevelStr(int nUser)
        {
            switch (nUser)
            {
                case 0: return "OPERATOR";
                case 1: return "ENGINEER";
                case 2: return "MASTER";
                default: return "OPERATOR";
            }
        }
        public static bool LoadIdleReasonCode()
        {
            string sLoadStr;
            string[] sBufferStr = new string[20];
            string FilePath;

            FilePath = gDir.Setting + "\\LossList.cfg";

            try
            {
                if (!File.Exists(FilePath))
                    SaveIdleReasonCode();

                StreamReader input = new StreamReader(FilePath, Encoding.Default);
                string sMaxCount = input.ReadLine();

                while (input.EndOfStream == false)
                {
                    int nNo = Convert.ToInt32(input.ReadLine());
                    sLoadStr = input.ReadLine();
                    sBufferStr = sLoadStr.Split(';');

                    gMC.IdleReasonCode[nNo] = sBufferStr[0];
                    gMC.IdleReasonCodeName[nNo] = sBufferStr[1];
                    gMC.IdleReasonCodeName_Eng[nNo] = sBufferStr[2];
                }

                input.Close();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static void SaveIdleReasonCode()
        {
            try
            {
                string FilePath;


                FilePath = gDir.Setting + "\\LossList.cfg";
                StreamWriter output = new StreamWriter(FilePath, false, Encoding.Default);

                output.WriteLine("6");
                output.WriteLine("0");
                output.WriteLine("PDT01;예방정비;Preventive maintenance");
                output.WriteLine("1");
                output.WriteLine("PDT02;원부자재 및 LOT 교체;Chemical/Consumable Change/Lot Change");
                output.WriteLine("2");
                output.WriteLine("PDT03;품질 확인/CTQ;Periodic Setup/Measurement");
                output.WriteLine("3");
                output.WriteLine("PDT04;설비 청소 및 기타;Cleaning");
                output.WriteLine("4");
                output.WriteLine("UPDT;설비 알람 및 비계획 정지;BM");
                output.WriteLine("5");
                output.WriteLine("SCL;비가동 점검;Engineering");

                output.Close();
            }
            catch
            {

            }
        }
        public static bool SaveLotResult()
        {
            StreamWriter swFile;

            string sWriteData = string.Empty;
            string strSaveDate = DateTime.Now.ToString("yyyy-MM-dd");

            try
            {
                if (!Directory.Exists(gDir.LotLog)) Directory.CreateDirectory(gDir.LotLog);

                string sFilePath = gDir.LotLog + "\\" + strSaveDate;
                if (!Directory.Exists(sFilePath)) Directory.CreateDirectory(sFilePath);

                sFilePath = sFilePath + "\\" + gMC.Lot.LotID + ".txt";

                swFile = File.CreateText(sFilePath);

                sWriteData = "----------------------------------------------------------------------------";
                swFile.WriteLine(sWriteData);

                sWriteData = "LOT REPORT";
                swFile.WriteLine(sWriteData);

                sWriteData = "----------------------------------------------------------------------------";
                swFile.WriteLine(sWriteData);

                sWriteData = string.Format("MARKING LOT ID : {0}", gMC.Lot.LotID);
                swFile.WriteLine(sWriteData);

                sWriteData = string.Format("COMPANY CODE : {0}", gMC.Lot.CompanyCode);
                swFile.WriteLine(sWriteData);

                sWriteData = string.Format("EEEER CODE : {0}", gMC.Lot.EEEERCode);
                swFile.WriteLine(sWriteData);

                sWriteData = string.Format("START TIME : {0}", gMC.Lot.StartTime.ToString("yyyy-MM-dd HH:mm:ss"));
                swFile.WriteLine(sWriteData);

                sWriteData = string.Format("END TIME : {0}", gMC.Lot.EndTime.ToString("yyyy-MM-dd HH:mm:ss"));
                swFile.WriteLine(sWriteData);

                sWriteData = string.Format("RUN TIME : {0}", gMC.LotRunTime);
                swFile.WriteLine(sWriteData);

                sWriteData = string.Format("IDLE TIME : {0}", gMC.LotStopTime);
                swFile.WriteLine(sWriteData);

                sWriteData = string.Format("ERROR TIME : {0}", gMC.LotErrorTime);
                swFile.WriteLine(sWriteData);

                sWriteData = string.Format("UPH : {0}", gMC.LotUPH);
                swFile.WriteLine(sWriteData);

                sWriteData = string.Format("UPH (Run Time) : {0}", gMC.LotUPH_RT);
                swFile.WriteLine(sWriteData);

                sWriteData = string.Format("QTY TOTAL : {0}", gMC.Lot.QtyTotal);
                swFile.WriteLine(sWriteData);

                sWriteData = string.Format("QTY LOAD : {0}", gMC.Lot.QtyIn);
                swFile.WriteLine(sWriteData);

                sWriteData = string.Format("QTY UNLOAD : {0}", gMC.Lot.QtyMarking);
                swFile.WriteLine(sWriteData);

                sWriteData = string.Format("QTY NG : {0}", gMC.Lot.QtyNG);
                swFile.WriteLine(sWriteData);

                sWriteData = string.Format("QTY TRAY LOAD : {0}", gMC.Lot.QtyTrayIn);
                swFile.WriteLine(sWriteData);

                sWriteData = string.Format("QTY TRAY UNLOAD : {0}", gMC.Lot.QtyTrayOut);
                swFile.WriteLine(sWriteData);

                sWriteData = "----------------------------------------------------------------------------";
                swFile.WriteLine(sWriteData);

                sWriteData = string.Format("MARKING DATA");
                swFile.WriteLine(sWriteData);

                for (int i = 0; i < gMC.Lot.QtyMarking; i++)
                {
                    sWriteData = string.Format("{0}", gMC.Lot.MarkingData[i]);
                    swFile.WriteLine(sWriteData);
                }

                swFile.Close();


                try
                {
                    var LotID = string.Format("{0}", gMC.Lot.LotID);
                    var CompanyCode = string.Format("{0}", gMC.Lot.CompanyCode);
                    var EEEERCode = string.Format("{0}", gMC.Lot.EEEERCode);
                    var StartTime = string.Format("{0}", gMC.Lot.StartTime.ToString("yyyy-MM-dd HH:mm:ss"));
                    var EndTime = string.Format("{0}", gMC.Lot.EndTime.ToString("yyyy-MM-dd HH:mm:ss"));
                    var QtyTotal = string.Format("{0}", gMC.Lot.QtyTotal);
                    var QtyIn = string.Format("{0}", gMC.Lot.QtyIn);
                    var QtyOut = string.Format("{0}", gMC.Lot.QtyMarking);
                    var QtyNG = string.Format("{0}", gMC.Lot.QtyNG);
                    var QtyTrayIn = string.Format("{0}", gMC.Lot.QtyTrayIn);
                    var QtyTrayOut = string.Format("{0}", gMC.Lot.QtyTrayOut);

                    string sql = "INSERT INTO PRODUCTION" + " VALUES("
                        + "'" + LotID + "'" + ","
                        + "'" + CompanyCode + "'" + ","
                        + "'" + EEEERCode + "'" + ","
                        + "'" + StartTime + "'" + ","
                        + "'" + EndTime + "'" + ","
                        + "'" + QtyTotal + "'" + ","
                        + "'" + QtyIn + "'" + ","
                        + "'" + QtyOut + "'" + ","
                        + "'" + QtyNG + "'" + ","
                        + "'" + QtyTrayIn + "'" + ","
                        + "'" + QtyTrayOut + "'" + ")";

                    OleDbCommand adoError = new OleDbCommand(sql);
                    adoError.Connection = gMC.adoConn;

                    adoError.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    gData.SaveLog(string.Format("Product DB Save Fail - {0}", ex.Message));
                }

                return true;
            }
            catch
            {
                return false;
            }
        }
        public static void LoadDeviceInfo()
        {

            var path = gDir.Setting + "\\DeviceInfo.xml";

            try
            {
                XmlSerializer reader = new XmlSerializer(typeof(Device));
                StreamReader file = new StreamReader(path);

                Device device = new Device();
                device = (Device)reader.Deserialize(file);

                gSt.Shuttle = device.Shuttle;

                gMC.QtyTrayIn = device.QtyTrayIn;
                gMC.QtyTrayOut = device.QtyTrayOut;
                gMC.QtyIn = device.QtyIn;
                gMC.QtyOut = device.QtyOut;
                file.Close();
                return;
            }
            catch (Exception ex)
            {
                gUtil.MsgBox("Device Info Load Fail : " + ex.Message, 0, TitleType.MsgCaution, FormType.Normal, BtnType.OkOnly);
                return;
            }
        }
        public static void SaveThreadDeviceInfo()
        {
            Task.Run(() => SaveDeviceInfo());
        }
        public static void SaveDeviceInfo()
        {
            lock (Lock_SaveDeviceInfo)
            {
                Stopwatch sw = new Stopwatch();
                sw.Restart();

                XmlSerializer writer = new XmlSerializer(typeof(Device));

                var path = gDir.Setting + "\\DeviceInfo.xml";

                FileStream file = File.Create(path);

                try
                {
                    Device device = new Device();
                    device.Shuttle = gSt.Shuttle;

                    device.QtyTrayIn = gMC.QtyTrayIn;
                    device.QtyTrayOut = gMC.QtyTrayOut;
                    device.QtyIn = gMC.QtyIn;
                    device.QtyOut = gMC.QtyOut;
                    writer.Serialize(file, device);
                    file.Close();

                    sw.Stop();
                    Debug.Print("Device Info Save Time : {0}ms", sw.ElapsedMilliseconds);
                    return;
                }
                catch (Exception ex)
                {
                    file.Close();
                    gUtil.MsgBox("Device Info Save Fail : " + ex.Message, 0, TitleType.MsgCaution, FormType.Normal, BtnType.OkOnly);
                    return;
                }
            }
        }


        public static bool LoadLotFile(string sLotDataFile, ref List<string> ListMarkData)
        {
            string FilePath;
            ListMarkData = new List<string>();

            FilePath = gDir.Lot + "\\" + sLotDataFile;

            try
            {
                StreamReader input = new StreamReader(FilePath);

                while (input.EndOfStream == false)
                {
                    string sRead = input.ReadLine();

                    if (sRead.Length != gDevice.LaserTextLength)
                    {
                        if (gMC.Language == eLanguage.Korean)
                            gUtil.MsgBox(string.Format("Lot 파일의 마킹 데이터 길이가 상이 합니다.. {0}", sRead));
                        else
                            gUtil.MsgBox(string.Format("The Marking Data is Different in LOT file.  {0}", sRead));
                        return false;
                    }
                    ListMarkData.Add(sRead);
                }

                input.Close();

                if (ListMarkData.Count == 0) return false;

                try
                {
                    File.Copy(FilePath, gDir.Result + "\\" + sLotDataFile, true);
                    File.Delete(FilePath);
                }
                catch
                {

                }
                return true;
            }
            catch
            {
                return false;
            }
        }
        public static void LoadLotInfo()
        {
            var path = gDir.Setting + "\\LotInfo.xml";

            try
            {
                XmlSerializer reader = new XmlSerializer(typeof(LotSaveInfo));
                StreamReader file = new StreamReader(path);

                LotSaveInfo LotLoad = new LotSaveInfo();
                LotLoad = (LotSaveInfo)reader.Deserialize(file);

                gMC.Lot = LotLoad.Lot;

                file.Close();
                return;
            }
            catch (Exception ex)
            {
                gUtil.MsgBox("Lot Info Load Fail : " + ex.Message, 0, TitleType.MsgCaution, FormType.Normal, BtnType.OkOnly, "", "", "");
                return;
            }
        }
        public static void SaveThreadLotInfo()
        {
            Task.Run(() => SaveLotInfo());
        }
        public static void SaveLotInfo()
        {
            lock (Lock_SaveLotInfo)
            {
                Stopwatch sw = new Stopwatch();
                sw.Restart();

                try
                {
                    XmlSerializer writer = new XmlSerializer(typeof(LotSaveInfo));

                    var path = gDir.Setting + "\\LotInfo.xml";
                    FileStream file = File.Create(path);

                    LotSaveInfo LotSave = new LotSaveInfo();

                    LotSave.Lot = gMC.Lot;

                    writer.Serialize(file, LotSave);
                    file.Close();

                    sw.Stop();
                    Debug.Print("Lot Info Save Time : {0}ms", sw.ElapsedMilliseconds);
                    return;
                }
                catch (Exception ex)
                {
                    gUtil.MsgBox("Lot Info Save Fail : " + ex.Message, 0, TitleType.MsgCaution, FormType.Normal, BtnType.OkOnly, "", "", "");
                    return;
                }
            }
        }

        public static void LoadCompletedLotInfo()
        {
            var path = gDir.Setting + "\\CompletedLotInfo.xml";

            try
            {
                XmlSerializer reader = new XmlSerializer(typeof(CompletedLotSaveInfo));
                StreamReader file = new StreamReader(path);

                CompletedLotSaveInfo CompletedLotLoad = new CompletedLotSaveInfo();
                CompletedLotLoad = (CompletedLotSaveInfo)reader.Deserialize(file);

                gMC.CompletedLot = CompletedLotLoad.CompletedLot;

                file.Close();
                return;
            }
            catch (Exception ex)
            {
                gMC.CompletedLot = new List<CompletedLotInfo>();
                gUtil.MsgBox("CompletedLot Info Load Fail : " + ex.Message, 0, TitleType.MsgCaution, FormType.Normal, BtnType.OkOnly, "", "", "");
                return;
            }
        }
        public static void SaveCompletedLotInfo()
        {
            Stopwatch sw = new Stopwatch();
            sw.Restart();

            try
            {
                XmlSerializer writer = new XmlSerializer(typeof(CompletedLotSaveInfo));

                var path = gDir.Setting + "\\CompletedLotInfo.xml";
                FileStream file = File.Create(path);

                CompletedLotSaveInfo CompletedLotSave = new CompletedLotSaveInfo();

                CompletedLotSave.CompletedLot = gMC.CompletedLot;

                writer.Serialize(file, CompletedLotSave);
                file.Close();

                sw.Stop();
                Debug.Print("CompletedLot Info Save Time : {0}ms", sw.ElapsedMilliseconds);
                return;
            }
            catch (Exception ex)
            {
                gUtil.MsgBox("CompletedLot Info Save Fail : " + ex.Message, 0, TitleType.MsgCaution, FormType.Normal, BtnType.OkOnly, "", "", "");
                return;
            }
        }
        public static void LoadInOutName()
        {
            try
            {
                OleDbDataReader mydata;
                OleDbCommand adoError;

                string sql = gMC.Language == eLanguage.Korean ? ("SELECT * FROM IO_Input ORDER BY ID") : ("SELECT * FROM IO_Input_Eng ORDER BY ID");

                adoError = new OleDbCommand(sql);
                adoError.Connection = gMC.adoConn;

                mydata = adoError.ExecuteReader();

                int nReadCnt = 0;
                while (mydata.Read())
                {
                    if (nReadCnt >= gIO.m_nMaxInput) break;

                    gMC.InputName[nReadCnt] = string.Format("{0} - {1}", mydata.GetValue(1), mydata.GetValue(2));
                    nReadCnt++;
                }

                sql = gMC.Language == eLanguage.Korean ? ("SELECT * FROM IO_Output ORDER BY ID") : ("SELECT * FROM IO_Output_Eng ORDER BY ID");

                adoError = new OleDbCommand(sql);
                adoError.Connection = gMC.adoConn;

                mydata = adoError.ExecuteReader();
                nReadCnt = 0;
                while (mydata.Read())
                {
                    if (nReadCnt >= gIO.m_nMaxOutput) break;

                    gMC.OutputName[nReadCnt] = string.Format("{0} - {1}", mydata.GetValue(1), mydata.GetValue(2));
                    nReadCnt++;
                }
            }
            catch
            {

            }
        }
        public static string UpdateMapData(string sMap, int nPoint, string sNewMap)
        {
            string sTempMap = string.Empty;

            try
            {
                string[] sUnit = new string[sMap.Length];

                for (int i = 0; i < sMap.Length; i++)
                {
                    sUnit[i] = sMap.Substring(i, 1);
                }

                for (int i = 0; i < sMap.Length; i++)
                {
                    if (i == nPoint)
                    {
                        sTempMap += sNewMap;
                    }
                    else
                    {
                        sTempMap += sUnit[i];
                    }
                }
            }
            catch
            {
                sTempMap = string.Empty;
            }

            return sTempMap;
        }

        public static string DirectionMapData(string MapData, int nDirection, int nXNum, int nYNum)
        {
            string sMap = string.Empty;

            try
            {
                switch (nDirection)
                {
                    case 0:  // Default Make Map
                        for (int i = 0; i < nXNum * nYNum; i++)
                            sMap += "1";
                        break;

                    case 1: // Left Top Y 방향 -> Left Top X 방향
                        for (int y = 0; y < nYNum; y++)
                        {
                            for (int x = 0; x < nXNum; x++)
                                sMap += MapData.Substring(x * nYNum + y, 1);
                        }
                        break;

                    case 2: // Left Top X 방향 -> Left Top Y 방향
                        for (int x = 0; x < nXNum; x++)
                        {
                            for (int y = 0; y < nYNum; y++)
                                sMap += MapData.Substring(y * nXNum + x, 1);
                        }
                        break;

                    case 3:  // Left Top Y 방향 -> Right Bottom Y 방향
                        for (int i = MapData.Length - 1; i >= 0; i--)
                            sMap += MapData.Substring(i, 1);
                        break;

                    case 4: // Left Top Y 방향 -> Right Top X 방향
                        for (int x = nXNum - 1; x >= 0; x--)
                        {
                            for (int y = 0; y < nYNum; y++)
                                sMap += MapData.Substring(y * nXNum + x, 1);
                        }
                        break;

                    case 5: // Right Top X 방향 -> Left Top Y 방향
                        for (int y = 0; y < nYNum; y++)
                        {
                            for (int x = nXNum; x >= 0; x--)
                                sMap += MapData.Substring(x * nYNum + y, 1);
                        }
                        break;

                    case 6: // Right Top X ↓↓↓ 방향 -> Right Top X ↓↑↓↑↓ 방향
                        for (int x = 0; x < nXNum; x++)
                        {
                            if (x % 2 == 0)
                            {
                                for (int y = 0; y < nYNum; y++)
                                {
                                    sMap += MapData.Substring(x * nYNum + y, 1);
                                }
                            }
                            else
                            {
                                for (int y = nYNum - 1; y >= 0; y--)
                                {
                                    sMap += MapData.Substring(x * nYNum + y, 1);
                                }
                            }
                        }
                        break;

                    case 7: // Left Top X -> Right Top X 방향 맵의 상하 반전
                        for (int i = 0; i < nYNum; i++)
                            sMap += MapData.Substring((nXNum * nYNum) - (nXNum * (i + 1)), nXNum);
                        break;

                    case 8: // Left Top Y 방향 -> Left Top X ↓↑↓↑↓ 방향
                        for (int y = 0; y < nYNum; y++)
                        {
                            for (int x = 0; x < nXNum; x++)
                            {
                                if (x % 2 == 1)
                                    sMap += MapData.Substring(x * nYNum + y, 1);
                                else
                                    sMap += MapData.Substring(x * nYNum - y, 1);
                            }
                        }
                        break;

                    case 9: // Left Top X -> Right Top X 방향 맵의 180도 반전
                        for (int i = nXNum * nYNum - 1; i >= 0; i--)
                            sMap += MapData.Substring(i, 1);
                        break;

                }

                return sMap;
            }
            catch
            {
                return "";
            }
        }

        public static int DirectionPocketID(int nOriginPocketID, PocketDir nDirection, int nXNum, int nYNum, int nStartNo = 1)
        {
            try
            {
                int nNewPocketID = -1;

                int nColumnX = Convert.ToInt32((double)nOriginPocketID % (double)nXNum);
                int nRowY = (int)Math.Truncate((double)nOriginPocketID / (double)nXNum);

                switch (nDirection)
                {
                    case PocketDir.LeftTopX:
                        nNewPocketID = nOriginPocketID;
                        break;

                    case PocketDir.LeftTopXZigZag:
                        if (nRowY % 2 == 0)
                            nNewPocketID = nOriginPocketID;
                        else
                            nNewPocketID = nRowY * nXNum + nXNum - nColumnX - 1;
                        break;

                    case PocketDir.RightTopX:
                        nNewPocketID = nRowY * nXNum + nXNum - nColumnX - 1;
                        break;

                    case PocketDir.RightTopXZigZag:
                        if (nRowY % 2 == 0)
                            nNewPocketID = nRowY * nXNum + nXNum - nColumnX - 1;
                        else
                            nNewPocketID = nOriginPocketID;
                        break;

                    case PocketDir.LeftBottomX:
                        nNewPocketID = nXNum * nYNum - nRowY * nXNum - nXNum + nColumnX;
                        break;

                    case PocketDir.LeftBottomXZigZag:
                        if (nYNum % 2 == 0)
                        {
                            if (nRowY % 2 == 0)
                                nNewPocketID = nXNum * nYNum - nRowY * nXNum - nColumnX - 1;
                            else
                                nNewPocketID = nXNum * nYNum - nRowY * nXNum - nXNum + nColumnX;
                        }
                        else
                        {
                            if (nRowY % 2 == 0)
                                nNewPocketID = nXNum * nYNum - nRowY * nXNum - nXNum + nColumnX;
                            else
                                nNewPocketID = nXNum * nYNum - nRowY * nXNum - nColumnX - 1;
                        }
                        break;

                    case PocketDir.RightBottomX:
                        nNewPocketID = nXNum * nYNum - nRowY * nXNum - nColumnX - 1;
                        break;

                    case PocketDir.RightBottomXZigZag:
                        if (nYNum % 2 == 0)
                        {
                            if (nRowY % 2 == 0)
                                nNewPocketID = nXNum * nYNum - nRowY * nXNum - nXNum + nColumnX;
                            else
                                nNewPocketID = nXNum * nYNum - nRowY * nXNum - nColumnX - 1;
                        }
                        else
                        {
                            if (nRowY % 2 == 0)
                                nNewPocketID = nXNum * nYNum - nRowY * nXNum - nColumnX - 1;
                            else
                                nNewPocketID = nXNum * nYNum - nRowY * nXNum - nXNum + nColumnX;
                        }
                        break;

                    case PocketDir.LeftTopY:
                        nNewPocketID = nRowY + nColumnX * nYNum;
                        break;

                    case PocketDir.LeftTopYZigZag:
                        if (nColumnX % 2 == 0)
                            nNewPocketID = nColumnX * nYNum + nRowY;
                        else
                            nNewPocketID = nColumnX * nYNum + nYNum - 1 - nRowY;
                        break;

                    case PocketDir.RightTopY:
                        nNewPocketID = nXNum * nYNum - nYNum * (nColumnX + 1) + nRowY;
                        break;

                    case PocketDir.RightTopYZigZag:
                        if (nXNum % 2 == 0)
                        {
                            if (nColumnX % 2 == 0)
                                nNewPocketID = nXNum * nYNum - nYNum * nColumnX - nRowY - 1;
                            else
                                nNewPocketID = nXNum * nYNum - nYNum * (nColumnX + 1) + nRowY;
                        }
                        else
                        {
                            if (nColumnX % 2 == 0)
                                nNewPocketID = nXNum * nYNum - nYNum * (nColumnX + 1) + nRowY;
                            else
                                nNewPocketID = nXNum * nYNum - nYNum * nColumnX - nRowY - 1;
                        }
                        break;

                    case PocketDir.LeftBottomY:
                        nNewPocketID = nColumnX * nYNum + nYNum - 1 - nRowY;
                        break;

                    case PocketDir.LeftBottomYZigZag:
                        if (nColumnX % 2 == 0)
                            nNewPocketID = nColumnX * nYNum + nYNum - 1 - nRowY;
                        else
                            nNewPocketID = nColumnX * nYNum + nRowY;
                        break;

                    case PocketDir.RightBottomY:
                        nNewPocketID = nXNum * nYNum - nYNum * nColumnX - nRowY - 1;
                        break;

                    case PocketDir.RightBottomYZigZag:
                        if (nXNum % 2 == 0)
                        {
                            if (nColumnX % 2 == 0)
                                nNewPocketID = nXNum * nYNum - nYNum * (nColumnX + 1) + nRowY;
                            else
                                nNewPocketID = nXNum * nYNum - nYNum * nColumnX - nRowY - 1;
                        }
                        else
                        {
                            if (nColumnX % 2 == 0)
                                nNewPocketID = nXNum * nYNum - nYNum * nColumnX - nRowY - 1;
                            else
                                nNewPocketID = nXNum * nYNum - nYNum * (nColumnX + 1) + nRowY;
                        }
                        break;
                }

                nNewPocketID += nStartNo;
                return nNewPocketID;
            }
            catch
            {
                return 0;
            }
        }

        public static bool SaveLASLOG(TrayInfo tray)
        {
            StreamWriter swFile;

            try
            {
                if (!gUse.LASLog) return false;
                if (!Directory.Exists(gDir.LASTempLOG)) Directory.CreateDirectory(gDir.LASTempLOG);
                if (!Directory.Exists(gDir.LASLOG)) Directory.CreateDirectory(gDir.LASLOG);

                string sWriteData = "";
                string sFilePath = gDir.LASTempLOG;
                sFilePath = sFilePath + "\\" + string.Format("{0}_{1}_LOT_TIME", tray.LotID, DateTime.Now.ToString("yyyyMMddHH")) + ".csv";

                if (File.Exists(sFilePath))
                    swFile = File.AppendText(sFilePath);
                else
                {
                    swFile = File.CreateText(sFilePath);

                    sWriteData = "Time,Station,EQPID,Tact_Time(Sec),LotNum,Barcode,SensorID,SW_VERSION,Result,CODE,ERROR,Tray ID,Coordinate,Left,Right,Top,Bottom,Width,Height,X_Master_Roi,Y_Master_Roi,Degree,Barcode Rotation,Barcode Width,Barcode Height";
                    swFile.WriteLine(sWriteData);
                }

                IComparer Comparer = new ReverserClass(2);
                Array.Sort(tray.Unit, Comparer);

                foreach (var Module in tray.Unit)
                {
                    string sResult = "PASS";
                    if (Module.On == 0) continue;
                    if (Module.On > 2) sResult = "FAIL";

                    int nX = (int)Math.Truncate((Module.PocketID - 1) / gDevice.YTray) + 1;
                    int nY = (int)((Module.PocketID - 1) % gDevice.YTray) + 1;
                    string sCoordinate = string.Format("{0:D2}_{1:D2}", nX, nY);
                    double dLeft = (gVis.OriginDir == eOriginDir.LeftTop || gVis.OriginDir == eOriginDir.LeftBottom) ? Module.Dimension.X : Module.Dimension2.X;
                    double dRight = (gVis.OriginDir == eOriginDir.LeftTop || gVis.OriginDir == eOriginDir.LeftBottom) ? Module.Dimension2.X : Module.Dimension.X;
                    double dTop = (gVis.OriginDir == eOriginDir.LeftTop || gVis.OriginDir == eOriginDir.RightTop) ? Module.Dimension.Y : Module.Dimension2.Y;
                    double dBottom = (gVis.OriginDir == eOriginDir.LeftTop || gVis.OriginDir == eOriginDir.RightTop) ? Module.Dimension2.Y : Module.Dimension.Y;
                    double dWidth = dLeft + Module.BarcodeSize.X + dRight;
                    double dHeight = dTop + Module.BarcodeSize.Y + dBottom;
                    double dTackTime = Math.Round(gUtil.DateDiff(DateInterval.Quarter, gMC.Lot.StartTime, Module.EndTime) / 1000, 3);

                    string strSaveDate = Module.EndTime.ToString("yyyy-MM-dd HH:mm:ss.fff");

                    sWriteData =
                        strSaveDate + "," //Time
                        + gSet.LASStation + "," //Station
                        + gMC.EQPID + ","//EQPID
                        + dTackTime.ToString() + "," //Tact_Time
                        + tray.LotID + ","//LotNum
                        + Module.Barcode + "," //barcode
                        + ","//SensorID(공란)
                        + gMC.Version.ToString() + ","//SW_VERSION
                        + sResult + "," //Result
                        + ","//CODE(공란)
                        + ","//ERROR(공란)
                        + tray.TrayID + "," //Tray ID
                        + sCoordinate + "," //Coordinate
                        + dLeft.ToString("F2") + "," //Left
                        + dRight.ToString("F2") + "," //Right
                        + dTop.ToString("F2") + "," //Top
                        + dBottom.ToString("F2") + "," //Bottom
                        + dWidth.ToString("F2") + "," //Width
                        + dHeight.ToString("F2") + "," //Height
                        + Module.MasterROI.X.ToString("F2") + "," //X_Master_Roi
                        + Module.MasterROI.Y.ToString("F2") + "," //Y_Master_Roi
                        + Module.Align.T.ToString("F2") + ","     //Degree
                        + Module.Dimension.T.ToString("F2") + "," //Barcode Rotation
                        + Module.BarcodeSize.X.ToString("F2") + "," //Barcode Width
                        + Module.BarcodeSize.Y.ToString("F2"); //Barcode Height

                    swFile.WriteLine(sWriteData);
                }

                swFile.Close();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static bool SaveHMErrorLOG(eHMErrorEvent Event, string eventDescription = "")
        {
            StreamWriter swFile;

            try
            {
                if (!gUse.LASLog) return false;
                if (!Directory.Exists(gDir.LASTempLOG)) Directory.CreateDirectory(gDir.LASTempLOG);
                if (!Directory.Exists(gDir.LASLOG)) Directory.CreateDirectory(gDir.LASLOG);

                string sWriteData = "";
                string strSaveDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
                string sFilePath = gDir.LASTempLOG;
                string sLotID = string.IsNullOrEmpty(gMC.Lot.LotID) ? "" : gMC.Lot.LotID;
                string sBarcode = string.IsNullOrEmpty(gSeq.Laser.m_sMarkingData) ? "" : gSeq.Laser.m_sMarkingData;
                string sModuleConfig = gMC.LastDevice.Substring(0, gMC.LastDevice.Length - 4);
                swHMError.Stop();
                string sActionTime = ((double)swHMError.ElapsedMilliseconds / 1000).ToString("F3");
                string sErrorCode = (Event == eHMErrorEvent.ERROR ? gMC.ErrorCode : (int)Event).ToString();
                string sEventDescription = "";

                if (Event == eHMErrorEvent.ERROR)
                {
                    sEventDescription = gMC.ErrorName_Eng[gMC.ErrorCode];
                }
                else if (Event == eHMErrorEvent.MODEL_CHANGE ||
                        Event == eHMErrorEvent.MODEL_ADD ||
                        Event == eHMErrorEvent.MODEL_DELETE ||
                        Event == eHMErrorEvent.MODEL_SAVE)
                {
                    sEventDescription = sModuleConfig;
                }
                else if (Event == eHMErrorEvent.MAIN ||
                        Event == eHMErrorEvent.MODEL ||
                        Event == eHMErrorEvent.TEACHING ||
                        Event == eHMErrorEvent.IO ||
                        Event == eHMErrorEvent.HISTORY ||
                        Event == eHMErrorEvent.CONFIG ||
                        Event == eHMErrorEvent.USER)
                {
                    sEventDescription = (Event.ToString() + "_CHANGE WINDOW");
                }
                else if (Event == eHMErrorEvent.LOGIN ||
                        Event == eHMErrorEvent.LOGOUT)
                {
                    sEventDescription = gMC.OPID;
                }
                else
                {
                    if (eventDescription != "")
                        sEventDescription = eventDescription;
                    else
                        sEventDescription = Event.ToString();
                }

                sFilePath = sFilePath + "\\" + string.Format("{0}_{1}_HM_Error", sLotID, DateTime.Now.ToString("yyyyMMddHH")) + ".txt";

                if (File.Exists(sFilePath))
                    swFile = File.AppendText(sFilePath);
                else
                {
                    swFile = File.CreateText(sFilePath);

                    sWriteData = "time,station,site,moduleConfig,SWversion,lotNum,sensorID,barcode,Event,Error Code,event,Action Time";
                    swFile.WriteLine(sWriteData);
                }

                sWriteData =
                    strSaveDate + "," //Time
                    + gSet.LASStation + "," //Station
                    + gSet.LASSite + ","//site
                    + sModuleConfig + "," //moduleConfig
                    + gMC.Version.ToString() + ","//SWversion
                    + sLotID + "," //lotNum
                    + ","//SensorID(공란)
                    + sBarcode + "," //Result
                    + Event.ToString() + "," //Event
                    + sErrorCode + "," //Error Code
                    + sEventDescription + "," //event
                    + sActionTime; //Action Time

                swFile.WriteLine(sWriteData);
                swFile.Close();

                swHMError.Restart();
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 도어 인터락 LAS 로그
        /// </summary>
        /// <param name="nMode">0 = 1시간 주기 로그, 1 = 도어락 설정 로그, 2 = 도어락 해제 로그 </param>
        /// <returns></returns>
        public static bool SaveLASDoorLOG(int nMode = 0)
        {
            StreamWriter swFile;

            try
            {
                if (!gUse.LASDoorLog) return false;
                if (!Directory.Exists(gDir.LASLOG)) Directory.CreateDirectory(gDir.LASLOG);

                string sWriteData = "";
                string strSaveDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
                string sFilePath = gDir.LASLOG;
                sFilePath = sFilePath + "\\" + string.Format("GSY827ADOOR1_{0}_InterlockResult", DateTime.Now.ToString("yyyyMMddHH")) + ".csv";

                if (File.Exists(sFilePath))
                    swFile = File.AppendText(sFilePath);
                else
                {
                    swFile = File.CreateText(sFilePath);

                    sWriteData = "time,station,lotNum,barcode,SWversion,State,site,Line,Machine,operator,result,Interlock,Interlock off Time,Interlock Coverage,Door I/L 1";
                    swFile.WriteLine(sWriteData);
                }

                string sLotID = string.IsNullOrEmpty(gMC.Lot.LotID) ? string.Empty : gMC.Lot.LotID;
                string sInterlock = gUse.Door ? "OK" : "NG";
                string sResultCode = "";
                string sInterlockOffTime = "";
                string sInterlockCoverage = "";
                string sDoorOpenClose = gIO.I_DoorClose ? "Close" : "Open";

                switch (nMode)
                {
                    case 0: //주기
                        TimeSpan timeSpan = new TimeSpan();

                        timeSpan = gMC.LASDoorOpenTime.Elapsed;

                        sResultCode = "A1";
                        sInterlockOffTime = string.Format("{0:F2}", timeSpan.TotalMinutes);

                        float fInterlockCoverage = (3600.0f - (float)timeSpan.TotalSeconds) / 3600.0f * 100.0f;

                        if (fInterlockCoverage > 100) fInterlockCoverage = 100;
                        if (fInterlockCoverage < 0) fInterlockCoverage = 0;

                        sInterlockCoverage = string.Format("{0:F2}", fInterlockCoverage);
                        break;

                    case 1: //설정
                        sResultCode = "A2";
                        break;
                    case 2: //해제
                        sResultCode = "F";
                        break;
                }

                sWriteData =
                    strSaveDate + "," //Time
                    + gSet.LASStation + "," //Station
                    + sLotID + ","//lotNum
                    + "," //barcode
                    + gMC.Version.ToString() + ","//SWversion
                    + "MP,"//State
                    + gSet.LASSite + "," //site
                    + gSet.LineID + "," //Line
                    + gMC.EQPName + "," //Machine
                    + gMC.OPID + "," //operator
                    + sResultCode + "," //Result
                    + sInterlock + "," //Interlock
                    + sInterlockOffTime + ","//Interlock off Time
                    + sInterlockCoverage + ","//Interlock Coverage
                    + sDoorOpenClose;//Door I/L 1

                swFile.WriteLine(sWriteData);
                swFile.Close();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static void MoveLASFile(LotInfo Lot)
        {
            string targetDir = string.Empty;
            string sourceDir = string.Empty;

            try
            {
                if (gUse.LASImage)
                {
                    DateTime LotTime = Lot.StartTime;
                    targetDir = gDir.LASImage;

                    if (!Directory.Exists(targetDir))
                        Directory.CreateDirectory(targetDir);

                    for (int i = 0; i < 3; i++)
                    {
                        if (i != 0)
                            LotTime = LotTime.AddDays(1);

                        sourceDir = $"D:\\LOT\\{LotTime.ToString("yyyy-MM-dd")}\\{Lot.LotID}\\RESULT\\OK";

                        if (Directory.Exists(sourceDir))
                        {
                            foreach (var file in Directory.GetFiles(sourceDir))
                            {
                                if (Path.GetExtension(file) == ".jpg")
                                    File.Copy(file, Path.Combine(targetDir, Path.GetFileName(file)));
                            }
                        }

                        sourceDir = $"D:\\LOT\\{LotTime.ToString("yyyy-MM-dd")}\\{Lot.LotID}\\RESULT\\NG";

                        if (Directory.Exists(sourceDir))
                        {
                            foreach (var file in Directory.GetFiles(sourceDir))
                            {
                                if (Path.GetExtension(file) == ".jpg")
                                    File.Copy(file, Path.Combine(targetDir, Path.GetFileName(file)));
                            }
                        }
                    }
                }
            }
            catch
            {
            }
            try
            {
                if (gUse.LASLog)
                {
                    targetDir = gDir.LASLOG;
                    sourceDir = gDir.LASTempLOG;

                    if (!Directory.Exists(targetDir))
                        Directory.CreateDirectory(targetDir);

                    foreach (var file in Directory.GetFiles(sourceDir))
                    {
                        if (Path.GetExtension(file) == ".txt" || Path.GetExtension(file) == ".csv")
                            File.Move(file, Path.Combine(targetDir, Path.GetFileName(file)));
                    }
                }
            }
            catch
            {
            }
        }

        public static bool SaveMarkingResult(UnitInfo module)
        {
            StreamWriter swFile;
            string sWriteData = string.Empty;
            string strSaveDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
            string sResult = string.Empty;

            try
            {
                if (!Directory.Exists(gDir.Result))
                    Directory.CreateDirectory(gDir.Result);

                string sFilePath = gDir.Result + "\\" + DateTime.Now.ToString("yyyy-MM-dd");
                if (!Directory.Exists(sFilePath))
                    Directory.CreateDirectory(sFilePath);

                string sLotID = gMC.Lot.LotID;

                sFilePath = sFilePath + "\\" + sLotID;
                if (!Directory.Exists(sFilePath))   
                    Directory.CreateDirectory(sFilePath);

                sFilePath = sFilePath + "\\" + "MarkingResult" + ".csv";

                if (File.Exists(sFilePath))
                    swFile = File.AppendText(sFilePath);
                else
                {
                    swFile = File.CreateText(sFilePath);
                    sWriteData = "TIME,LOT ID,BARCODE,RESULT,ALIGN X,ALIGN Y,ALIGN T,DIMENSION X,DIMENSION Y,DIMENSION T,Barcode Width,Barcode Height";
                    swFile.WriteLine(sWriteData);
                }

                if (module.On == 0)
                {
                    swFile.Close();
                    return false;
                }

                if (module.On == 1)
                    sResult = "No Marking";
                else if (module.On == 2)
                    sResult = "OK";
                else if (module.On == 3)
                    sResult = "Align NG";
                else if (module.On == 4)
                    sResult = "Dimension NG";
                else if (module.On == 5)
                    sResult = "Laser NG";

                double dLeft = (gVis.OriginDir == eOriginDir.LeftTop || gVis.OriginDir == eOriginDir.LeftBottom)
                                ? module.Dimension.X : module.Dimension2.X;
                double dRight = (gVis.OriginDir == eOriginDir.LeftTop || gVis.OriginDir == eOriginDir.LeftBottom)
                                 ? module.Dimension2.X : module.Dimension.X;
                double dTop = (gVis.OriginDir == eOriginDir.LeftTop || gVis.OriginDir == eOriginDir.RightTop)
                               ? module.Dimension.Y : module.Dimension2.Y;
                double dBottom = (gVis.OriginDir == eOriginDir.LeftTop || gVis.OriginDir == eOriginDir.RightTop)
                                  ? module.Dimension2.Y : module.Dimension.Y;

                double dWidth = dLeft + module.BarcodeSize.X + dRight;
                double dHeight = dTop + module.BarcodeSize.Y + dBottom;

                sWriteData =
                    strSaveDate + "," +                                    // TIME
                    sLotID + "," +                                         // LOT ID
                    module.Barcode + "," +                                 // BARCODE
                    sResult + "," +                                        // RESULT
                    module.Align.X.ToString("F2") + "," +                  // ALIGN X
                    module.Align.Y.ToString("F2") + "," +                  // ALIGN Y
                    module.Align.T.ToString("F2") + "," +                  // ALIGN T
                    dWidth.ToString("F2") + "," +                          // DIMENSION X
                    dHeight.ToString("F2") + "," +                         // DIMENSION Y
                    module.Dimension.T.ToString("F2") + "," +              // DIMENSION T
                    module.BarcodeSize.X.ToString("F2") + "," +            // Barcode Width
                    module.BarcodeSize.Y.ToString("F2");                   // Barcode Height

                swFile.WriteLine(sWriteData);
                swFile.Close();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static void SaveLog(object message)
        {
            try
            {
                gFrm.Main.Invoke(gFrm.Main.SendMessage, new object[] { SendMsg.MainList, LogManager.Instance.Write("System", message.ToString()) });
            }
            catch
            {

            }
        }

        public static void SaveMESLog(object message)
        {
            try
            {
                LogManager.Instance.Write("MES", message.ToString());
            }
            catch
            {

            }
        }

        public static bool SaveSequenceLog(eSequencePart sPart, string sAction, long nTime = 0)
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();
            StreamWriter swFile;

            string sWriteData = string.Empty;
            string strSaveDate = DateTime.Now.ToString("yyyyMMdd");

            try
            {
                if (!Directory.Exists(gDir.SequenceLog)) Directory.CreateDirectory(gDir.SequenceLog);

                string sFilePath = gDir.SequenceLog;
                if (!Directory.Exists(sFilePath)) Directory.CreateDirectory(sFilePath);

                sFilePath = sFilePath + "\\" + strSaveDate + ".csv";

                if (File.Exists(sFilePath))
                {
                    swFile = File.AppendText(sFilePath);
                }
                else
                {
                    swFile = File.CreateText(sFilePath);

                    sWriteData = "Time,Part,Action,TackTime(msec)";
                    swFile.WriteLine(sWriteData);
                }

                sWriteData = string.Format("[{0}],[{1}],[{2}],{3}", DateTime.Now.ToString("HH:mm:ss.fff"), sPart.ToString(), sAction, nTime);
                swFile.WriteLine(sWriteData);
                swFile.Close();

                sw.Stop();
                Debug.WriteLine("Save Seq Log Time : {0}ms", sw.ElapsedMilliseconds);
                return true;
            }
            catch
            {
                return false;
            }
        }
        public static void SaveParameterChangeLog(string sMsg, eParameterType type = eParameterType.Model)
        {
            StreamWriter swFile;

            string sWriteData = string.Empty;
            string strSaveDate = DateTime.Now.ToString("yyyyMMdd");
            string strDateTime = DateTime.Now.ToString("yyyyMMddHHmmss");

            try
            {
                if (!Directory.Exists(gDir.ParameterChangeLog)) Directory.CreateDirectory(gDir.ParameterChangeLog);

                string sFilePath = gDir.ParameterChangeLog;
                if (!Directory.Exists(sFilePath)) Directory.CreateDirectory(sFilePath);

                sFilePath = sFilePath + "\\" + strSaveDate + ".log";

                sWriteData = "[" + DateTime.Now.ToString("HH:mm:ss") + "] " + sMsg;

                if (File.Exists(sFilePath))
                    swFile = File.AppendText(sFilePath);
                else
                    swFile = File.CreateText(sFilePath);

                swFile.WriteLine(sWriteData);
                swFile.Close();

                SaveParameterChangeCSV(sMsg, strDateTime, type == eParameterType.Model ? "ModelParameter" : "MachineParameter");
            }
            catch
            {

            }
        }

        private static void SaveParameterChangeCSV(string sMsg, string strDateTime, string csvFileType)
        {
            try
            {
                if (!Directory.Exists(gDir.ELOG)) Directory.CreateDirectory(gDir.ELOG);

                string lotID = string.IsNullOrEmpty(gMC.Lot.LotID) ? "OFFLINE" : gMC.Lot.LotID;

                string csvFileName = $"{lotID}_{strDateTime}_{csvFileType}.csv";
                string csvFilePath = Path.Combine(gDir.ELOG, csvFileName);

                bool fileExists = File.Exists(csvFilePath);

                using (StreamWriter sw = new StreamWriter(csvFilePath, true, Encoding.UTF8))
                {
                    if (!fileExists)
                        sw.WriteLine("DateTime,ModelName,LotID,Message");

                    string dateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    string modelName = string.IsNullOrEmpty(gMC.LastDevice) ? "NOMODEL" : gMC.LastDevice.Replace(".dat", "");

                    string csvLine = $"\"{dateTime}\",\"{modelName}\",\"{lotID}\",\"{sMsg}\"";
                    sw.WriteLine(csvLine);
                }
            }
            catch (Exception ex)
            {
                SaveLog($"[Error] SaveParameterChangeCSV failed: {ex.Message}");
            }
        }

        public static void SaveStateChangeLog(object message)
        {
            string sFilePath;
            StreamWriter log;

            string sMsg = "";
            string sSaveDate = DateTime.Now.ToString("yyyy-MM-dd");

            try
            {
                if (!Directory.Exists(gDir.AppDir)) Directory.CreateDirectory(gDir.AppDir);
                if (!Directory.Exists(gDir.Log)) Directory.CreateDirectory(gDir.Log);

                sFilePath = (gDir.Log + ("\\" + (sSaveDate + "_StateChange.log")));

                if (File.Exists(sFilePath))
                {
                    log = File.AppendText(sFilePath);
                }
                else
                {
                    log = File.CreateText(sFilePath);
                }
                sMsg = "[" + DateTime.Now.ToString("HH:mm:ss.fff") + "] " + message;

                log.WriteLine(sMsg);
                log.Close();
            }
            catch
            {

            }
        }
    }

    public class ReverserClass : IComparer
    {
        int _Mode = 0;
        public ReverserClass(int nMode = 0)
        {
            _Mode = nMode;
        }
        int IComparer.Compare(object _x, object _y)
        {
            UnitInfo x = (UnitInfo)_x;
            UnitInfo y = (UnitInfo)_y;

            if (_Mode == 0)
                return x.PocketID.CompareTo(y.PocketID);
            else if (_Mode == 1)
                return x.DeviceNo.CompareTo(y.DeviceNo);
            else if (_Mode == 2)
                return x.EndTime.CompareTo(y.EndTime);
            else
                return x.PocketID.CompareTo(y.PocketID);
        }
    }
}
