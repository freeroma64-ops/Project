using System;
using System.Windows.Forms;
using System.Data.OleDb;
using System.IO;
using System.Threading;
using System.Reflection;

namespace Macro
{
    public class gProcess
    {
        public static void MainThread()
        {
            if (gMC.IniRun) Initial();
            if (gMC.IniRun) return;

            gOP.SwitchControl();
            gErr.ScanError();

            gSeq.Manual.Process();
            gSeq.Laser.JobChange();
            gSeq.Laser.DataSet();
            gSeq.LD.LotStart();
            gMES.Alive();

            if (gMC.HomeFinish && gMC.CurrMode == CurrModeID.ID_AUTO)
            {
                gSeq.LD.Sequence();
                gSeq.Shuttle.Sequence();
                gSeq.Laser.Sequence();
                gSeq.ULD.Sequence();
            }
            else if (gMC.HomeFinish //상시 가동
                && (gMC.CurrMode == CurrModeID.ID_MANUAL
                || gMC.CurrMode == CurrModeID.ID_ERROR)) 
            {
                gSeq.LD.Sequence();
                gSeq.Laser.Sequence();
            }

            if (!gMC.HomeFinish && gMC.CurrMode == CurrModeID.ID_ORIGIN
                && gMC.Home[0] && gMC.Home[1] && gMC.Home[2] && gMC.Home[3])
            {     
                gMC.HomeFinish = true;
                gSeq.Manual.OnceBuzzer(true);
                gOP.SetStop();
                gData.SaveLog("Handler Initial Finish");
            }

            if (gMC.CurrMode == CurrModeID.ID_ORIGIN)
            {
                gSeq.LD.Home();
                gSeq.Shuttle.Home();
                gSeq.Laser.Home();
                gSeq.ULD.Home();
            }

            if (gMC.CurrMode == CurrModeID.ID_SEMIORIGIN)
            {
                if (!gSeq.LD.m_bSemiHome && !gSeq.Shuttle.m_bSemiHome && !gSeq.Laser.m_bSemiHome && !gSeq.ULD.m_bSemiHome)
                {
                    gMC.CurrMode = CurrModeID.ID_MANUAL;
                    gSeq.Manual.OnceBuzzer(true);
                }
                else
                {
                    if (gSeq.LD.m_bSemiHome) gSeq.LD.Home();
                    else if (gSeq.Shuttle.m_bSemiHome) gSeq.Shuttle.Home();
                    else if (gSeq.Laser.m_bSemiHome) gSeq.Laser.Home();
                    else if (gSeq.ULD.m_bSemiHome) gSeq.ULD.Home();
                }
            }
        }

        private static void Initial()
        {
            if (gMC.IniRun == false) return;

            LogManager.Instance.Add(gDir.Log, "System");
            LogManager.Instance.Add(gDir.Log, "MES");

            Assembly assemObj = Assembly.GetExecutingAssembly();
            gData.SaveLog(string.Format("Macro Machine Program Start Version. {0}.{1}.{2}", assemObj.GetName().Version.Major, assemObj.GetName().Version.Minor, assemObj.GetName().Version.Build));

            try
            {
                string sPath = string.Empty;
#if WIN64
                if (File.Exists(gDir.AppDir + "\\" + "Database.accdb"))
                {
                    sPath = gDir.AppDir;
                }
                else
                {
                    sPath = Application.StartupPath;
                }
                if (File.Exists((sPath + ("\\" + "Database.accdb"))))
                {
                    string mConString = ("Provider=Microsoft.ACE.OLEDB.12.0; Data Source = "
                                + (sPath + "\\Database.accdb; Persist Security Info = false"));
                    gMC.adoConn = new OleDbConnection(mConString);
                    gMC.adoConn.Open();
                }
                else
                {
                    MessageBox.Show("Database.accdb 파일을 찾지 못하였습니다.");
                    Application.Exit();
                    System.Diagnostics.Process.GetCurrentProcess().Kill();
                    return;
                }
#else
                if (File.Exists(gDir.AppDir + "\\" + "Database.mdb"))
                {
                    sPath = gDir.AppDir;
                }
                else
                {
                    sPath = Application.StartupPath;
                }
                if (File.Exists((sPath + ("\\" + "Database.mdb"))))
                {
                    string mConString = ("Provider=Microsoft.JET.OLEDB.4.0; Data Source = "
                                + (sPath + "\\Database.mdb; Persist Security Info = false"));
                    gMC.adoConn = new OleDbConnection(mConString);
                    gMC.adoConn.Open();
                }
                else
                {
                    MessageBox.Show("Database.mdb 파일을 찾지 못하였습니다.");
                    Application.Exit();
                    System.Diagnostics.Process.GetCurrentProcess().Kill();
                    return;
                }
#endif
            }
            catch
            {
                MessageBox.Show("Database 파일이 잘못 되었습니다");
                Application.Exit();
                System.Diagnostics.Process.GetCurrentProcess().Kill();
                return;
            }
            try
            {
                //**************************************************************
                //  외부 프로그램 실행
                //**************************************************************
                System.Diagnostics.Process.Start(gDir.AppDir + "\\HDDSpaceCtrl.exe");
                System.Diagnostics.Process.Start(gDir.AppDir + "\\IOOff.exe");
            }
            catch
            {

            }
            try
            {
                //**************************************************************
                //  Auto Back Up Start
                //**************************************************************
                System.Diagnostics.Process.Start(gDir.AppDir + "\\AutoBackup\\AutoBackUp.exe");
            }
            catch
            {

            }
            try
            {
                 if (!Directory.Exists(gDir.AppDir))  Directory.CreateDirectory(gDir.AppDir);

                //***************************************************************
                //                        Folder 를 만든다.
                //***************************************************************

                gDir.Data = gDir.AppDir + "\\Recipe";
                gDir.Setting = gDir.AppDir + "\\Config";
                gDir.Log = gDir.AppDir + "\\Log";
                gDir.History = gDir.AppDir + "\\History";
                gDir.Language = gDir.AppDir + "\\Language";

                if (!Directory.Exists(gDir.Data)) Directory.CreateDirectory(gDir.Data);
                if (!Directory.Exists(gDir.Setting)) Directory.CreateDirectory(gDir.Setting);
                if (!Directory.Exists(gDir.Log)) Directory.CreateDirectory(gDir.Log);
                if (!Directory.Exists(gDir.History)) Directory.CreateDirectory(gDir.History);
                if (!Directory.Exists(gDir.Language)) Directory.CreateDirectory(gDir.Language);
                if (!Directory.Exists(gDir.Result)) Directory.CreateDirectory(gDir.Result);

                gData.LoadConfigData();
                gData.SaveLog("LoadConfigData OK");

                try
                {
                    //**************************************************************
                    //  Motion Board Initial
                    //**************************************************************
                    gAxis.LoadMotionParameter();
                    gData.SaveLog("LoadMotionParameter OK");

                    if (!gAxis.Open())
                    {
                        gMC.BoardFail = true;
                    }
                    else
                    {
                        gMC.BoardFail = false;
                        gAxis.SetParameter();
                    }
                }
                catch
                {
                    gMC.BoardFail = true;
                }

                try
                {
                    VisionProcessCtrl.Instance.Initial();
                }
                catch (Exception ex)
                {
                    gUtil.MsgBox("Vision Initialize Fail " + ex);
                }
                for (int nCamNo = 0; nCamNo < (int)eCam.Count; nCamNo++)
                {
                    try
                    {
                        gVis.Cam[nCamNo] = new BaslerCamera(
                        (eCam)nCamNo,
                        gVis.CamInfo[nCamNo].Serial,
                        gVis.CamInfo[nCamNo].Width,
                        gVis.CamInfo[nCamNo].Height,
                        gVis.CamInfo[nCamNo].Flip);
                        
                        gVis.Cam[nCamNo].Initial();
                    }
                    catch (Exception ex)
                    {
                        gUtil.MsgBox("Camera Alloc Fail " + ex);
                    }
                }

                gData.SaveLog("Cam OK");
                gData.LoadUserLevel();
                gData.SaveLog("LoadUserLevel OK");
                gData.LoadDeviceInfo();
                gData.SaveLog("LoadDeviceInfo OK");
                MarkedData.Instance.LoadData();
                gData.SaveLog("LoadMarkedData OK");
                gData.LoadLotInfo();
                gData.SaveLog("LoadLotInfo OK");
                gData.LoadCompletedLotInfo();
                gData.SaveLog("LoadCompletedLotInfo OK");
                gData.LoadData(gMC.LastDevice);
                gData.SaveLog("LoadData OK");
                gData.LoadInOutName();
                gData.SaveLog("LoadInOutName OK");
                gErr.DataLoad();
                gData.SaveLog("DataLoad OK");

                TowerLamp.Instance.LoadTower();

                gFrm.Main.UserLevelSetting();

                try
                {
                    if (gTCPIP.LaserType == LaserType.Rayxion)
                        gMC.Laser = new Laser_Rayxion(0);
                    else if (gTCPIP.LaserType == LaserType.Keyence)
                        gMC.Laser = new Laser_Keyence(0);
                    else
                        gMC.Laser = new Laser_Rayxion(0);

                    if (!gMC.BoardFail && gTCPIP.LaserType == LaserType.Rayxion)
                        gMC.Laser.Connect();

                    gData.SaveLog(string.Format("Laser {0} OK", 0));
                }
                catch (Exception ex)
                {
                    gUtil.MsgBox(string.Format("Laser {0} Alloc Fail {1}", 0, ex));
                }

                if (gUse.NewLightController)
                {
                    gVis.LightCtrl = new LightController(0, LightController.Type.DAEGON_SPC150_4CH, gSerial.Light_Port[0], gSerial.Light_Baudrate[0]);
                    gData.SaveLog("LightCtrl OK");
                }
                else
                {
                    gVis.LightCtrl = new LightController(0, LightController.Type.NOATECH_4CH, gSerial.Light_Port[0], gSerial.Light_Baudrate[0]);
                    gData.SaveLog("Old LightCtrl OK");
                }

                gMC.HandBarcode = new HandBarcode(0, gSerial.HandBarcode_Port, gSerial.HandBarcode_Baudrate);
                gData.SaveLog("HandBarcode OK");

                var inlineNeck = InlineNeck.Instance;
                inlineNeck.Initialize(gSerial.InlineNeck_Port, gSerial.InlineNeck_Baudrate);
                gData.SaveLog("InlineNeck OK");

                gMES.Initial();
                gData.SaveLog("MES Initial OK");

                gFrm.Main.Invoke(gFrm.Main.SendMessage, new object[] { SendMsg.FrameFormMove, "" });
                gFrm.Main.Invoke(gFrm.Main.SendMessage, new object[] { SendMsg.UpdateDisplay , ""});

                gScan.m_Thread.Start();
                gMC.IniRun = false;
                gMC.CurrMode = CurrModeID.ID_MANUAL;
            }
            catch
            {
                gMC.CurrMode = CurrModeID.ID_MANUAL;
                gUtil.MsgBox("Handler Initialize Fail");
                gMC.IniRun = false;
                return;
            }
            
            if (gMC.BoardFail)
            {
                gUtil.MsgBox("Motion Board Initialize Fail");
            }
        }
        
    }
}
