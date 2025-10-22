using System;
using System.Diagnostics;

namespace Macro
{
    public sealed class SeqLaser : ISequence, ILaserSequence
    {
        public int m_nStep { get; set; } = 0;
        public Stopwatch m_Time { get; set; } = new Stopwatch();
        public int m_nHomeStep { get; set; } = 0;
        public bool m_bSemiHome { get; set; } = false;
        public bool m_bAlwaysRunStop { get; set; }
        public int m_nDataSetStep = 0;
        public string m_sMarkingData = string.Empty;
        Stopwatch swDataSetTime = new Stopwatch();
        public bool m_bDataSet = false;
        public bool m_bJobChangeOK;
        public bool m_bJobChange;
        public int m_nJobChangeStep;
        Stopwatch swJobChangeTime = new Stopwatch();
        public bool m_bRun = false;
        public XY[] xyPos;
        public int m_nDeviceNo = 0;
        public int m_nWorkCnt = 0;
        public bool m_bPushbarAction = false;
        public bool m_bAlreadyMarkInsp = false;
        public Acknowledge TrayAck;
        Stopwatch sw = new Stopwatch();
        Stopwatch swUnit = new Stopwatch();
        Stopwatch swTotal = new Stopwatch();
        bool bFirstMove = false;
        public int m_nLastColNum = -1;
        VisionProcessCtrl m_VPC = VisionProcessCtrl.Instance;

        public void Run()
        {
            m_nDeviceNo = 0;
            m_nStep = 0;
            m_bRun = true;
        }
        public bool AlwaysRun(bool bStopReset = false)
        {
            if (bStopReset)
                m_bAlwaysRunStop = false;

            if (m_bAlwaysRunStop) return false;

            if (m_nStep > 60)
                return true;
            else
                return false;
        }
        public void Sequence()
        {
            if (!gMC.HomeFinish) return;

            if (!AlwaysRun())
            {
                if (gMC.CurrMode == CurrModeID.ID_TEST)
                {
                    if (!gSeq.Manual.m_bMarkingTest) return;
                }
                else
                {
                    if (gMC.CurrMode != CurrModeID.ID_AUTO) return;
                }
            }

            if (!m_bRun) return;

            if (gManu.TrayOut && (m_nStep >= 1 && m_nStep <= 100))
            {
                gData.SaveLog($"[Laser] Checked Tray Out  Step {m_nStep}");

                gSt.Shuttle.On = 2;
                gData.SaveThreadDeviceInfo();
                m_nStep = 150;
                return;
            }

            switch (m_nStep)
            {
                case 0:
                    gData.SaveLog(string.Format("[Laser] Start"));
                    break;

                case 1:
                    gIO.O_PushBarDown = false;

                    m_Time.Restart();
                    break;

                case 2:
                    if (!gIO.I_PushBarUp || gIO.I_PushBarDown)
                    {
                        if (m_Time.ElapsedMilliseconds < 3000) return;
                        gErr.ErrorMessage(25);
                        m_nStep--;
                        return;
                    }
                    break;

                case 3:
                    m_nStep = 10;
                    return;


                // ******************************************************
                //  TRAY 바코드 리딩
                // ******************************************************
                case 10:
                    if (gSt.Shuttle.IsCoverTray)
                    {
                        gData.SaveLog("[Laser] Cover Tray detected. Skipping all processes.");
                        gSt.Shuttle.On = 2;
                        gData.SaveThreadDeviceInfo();
                        m_nStep = 150;
                        return;
                    }

                    if (!gVis.UseTrayBarcode)
                    {
                        if (!gManu.MarkingTest)
                            gSt.Shuttle.TrayID = gMC.Lot.QtyTrayIn.ToString();

                        gData.SaveLog(string.Format("[Laser] Tray BCR Skip"));
                        m_nStep = 25;
                        return;
                    }
                    if (gManu.MarkingTest && !gSeq.Manual.m_bMarkingTestUseTrayBarcode)
                    {
                        gData.SaveLog(string.Format("[Laser] Manual Tray BCR Skip"));
                        m_nStep = 30;
                        return;
                    }
                    if (gSt.Shuttle.TrayBCRComplete)
                    {
                        gData.SaveLog(string.Format("[Laser] BCR TrayBCRComplete  Tray ID {0}", gSt.Shuttle.TrayID));
                        m_nStep = 30;
                        return;
                    }

                    if (!gIO.O_ShuttleAlignFwd)
                        gIO.O_ShuttleAlignFwd = true;
                    else
                    {
                        m_nStep += 2;
                        return;
                    }
                    m_Time.Restart();
                    break;

                case 11:
                    if (m_Time.ElapsedMilliseconds < gDelay.ShuttleAlign) return;
                    break;

                case 12:
                    if (Interlock()) return;
                    if (gSeq.Shuttle.Interlock()) return;

                    gAxis.MoveAbs(AXIS.SHUTTLE_X, gPos.ShuttleXTrayID, gVel.ShuttleXTrayID, gAcl.ShuttleXTrayID);
                    gAxis.MoveAbs(AXIS.LASER_Y, gPos.LaserYTrayID, gVel.LaserYTrayID, gAcl.LaserYTrayID);

                    gVis.LightCtrl.AddLightQueue(gVis.Light_Ch[(int)eLight.MarkingTop], gVis.Light[(int)eLight.MarkingTop, (int)eInspType.TrayID]);
                    gVis.LightCtrl.AddLightQueue(gVis.Light_Ch[(int)eLight.MarkingBottom], gVis.Light[(int)eLight.MarkingBottom, (int)eInspType.TrayID]);

                    break;

                case 13:
                    switch (gAxis.MotionDone(AXIS.SHUTTLE_X))
                    {
                        case 0: break;
                        case 1: return;
                        case 2:
                            gErr.ErrorMessage(AXIS.SHUTTLE_X + 1);
                            return;
                    }
                    switch (gAxis.MotionDone(AXIS.LASER_Y))
                    {
                        case 0: break;
                        case 1: return;
                        case 2:
                            gErr.ErrorMessage(AXIS.LASER_Y + 1);
                            return;
                    }

                    m_Time.Restart();
                    sw.Restart();
                    break;

                case 14:
                    if (m_Time.ElapsedMilliseconds < gDelay.CamMove) return;
                    break;

                case 15:
                    if (!gVis.UseTrayBarcode)
                    {
                        gData.SaveLog(string.Format("[Laser] Tray BCR Skip"));
                        m_nStep = 25;
                        return;
                    }
                    if (gManu.MarkingTest && !gSeq.Manual.m_bMarkingTestUseTrayBarcode)
                    {
                        gData.SaveLog(string.Format("[Laser] Manual Tray BCR Skip"));
                        m_nStep = 30;
                        return;
                    }
                    if (gUse.DryRun)
                    {
                        m_nStep = 17;
                        return;
                    }
                    if (gSt.Shuttle.On > 1 || gSt.Shuttle.On == 0)
                    {
                        m_nStep = 150;
                        return;
                    }

                    m_VPC.StartTrayIDRun((int)eCam.Marking, gSt.Shuttle.LotID + "_" + gSt.Shuttle.TrayNo.ToString());

                    m_Time.Restart();
                    break;

                case 16:
                    if (m_VPC.m_TrayIDResult.Result == 0)
                    {
                        if (m_Time.ElapsedMilliseconds < 5000) return;

                        gErr.ErrorMessage(40);
                        gUtil.MsgBox(gMC.ErrorCode.ToString() + " - " + gMC.ErrorName[gMC.ErrorCode], 11, TitleType.MsgChoice, FormType.Normal, BtnType.YesNo, "재시도", "트레이 배출");
                        m_nStep--;
                        return;
                    }
                    else if (m_VPC.m_TrayIDResult.Result != 1)
                    {
                        gErr.ErrorMessage(40);
                        gUtil.MsgBox(gMC.ErrorCode.ToString() + " - " + gMC.ErrorName[gMC.ErrorCode], 11, TitleType.MsgChoice, FormType.Normal, BtnType.YesNo, "재시도", "트레이 배출");
                        m_nStep--;
                        return;
                    }
                    else
                    {
                        gSt.Shuttle.TrayID = m_VPC.m_TrayIDResult.Decode;

                        for (int i = 0; i < gDevice.XTray * gDevice.YTray; i++)
                        {
                            gSt.Shuttle.Unit[i].TrayID = m_VPC.m_TrayIDResult.Decode;
                        }

                        gData.SaveLog(string.Format($"[Laser] Tray ID Decode  Result : {gSt.Shuttle.TrayID}  Lot ID : {gSt.Shuttle.LotID}"));
                    }

                    gData.SaveThreadDeviceInfo();
                    sw.Stop();
                    gData.SaveLog(string.Format("[Laser] Tray ID Decode Time  Tack : {0}", sw.ElapsedMilliseconds));
                    m_nStep = 20;
                    return;

                case 17:
                    m_Time.Restart();
                    break;

                case 18:
                    if (m_Time.ElapsedMilliseconds < gDelay.DryRun_VisionDecode) return;
                    m_nStep = 20;
                    return;


                // ******************************************************
                //   MES Tray ID Report & Confirm
                // ******************************************************
                case 20:
                    if (!gUse.MES)
                    {
                        gData.SaveLog(string.Format("[Laser] MES Skip Tray ID Report"));
                        m_nStep = 30;
                        return;
                    }
                    if (gManu.MarkingTest)
                    {
                        gData.SaveLog(string.Format("[Laser] Manual Tray BCR Skip"));
                        m_nStep = 30;
                        return;
                    }
                    if (!gVis.UseTrayBarcode)
                    {
                        m_nStep = 25;
                        return;
                    }

                    gMES.TRAY_ID_CONFIRM = new RCMD_TRAY_ID_CONFIRM();
                    gMES.SetTrayIDReport(gSt.Shuttle.LotID, gSt.Shuttle.TrayID);
                    m_Time.Restart();
                    break;

                case 21:
                    if (gMES.TRAY_ID_CONFIRM.Res == 0)
                    {
                        if (m_Time.ElapsedMilliseconds < gDelay.MES) return;

                        gErr.ErrorMessage(60);
                        gUtil.MsgBox(gMC.ErrorCode.ToString() + " - " + gMC.ErrorName[gMC.ErrorCode], 11, TitleType.MsgChoice, FormType.Normal, BtnType.YesNo, "재시도", "트레이 배출");
                        m_nStep--;
                        return;
                    }
                    else if (gMES.TRAY_ID_CONFIRM.Res == 2)
                    {
                        gErr.ErrorMessage(61);
                        gUtil.MsgBox(gMC.ErrorCode.ToString() + " - " + gMC.ErrorName[gMC.ErrorCode], 11, TitleType.MsgChoice, FormType.Normal, BtnType.YesNo, "재시도", "트레이 배출");
                        m_nStep--;
                        return;
                    }
                    else
                    {
                        if (gMC.Lot.LotID != gMES.TRAY_ID_CONFIRM.LOTID)
                        {
                            gErr.ErrorMessage(62);
                            gUtil.MsgBox(gMC.ErrorCode.ToString() + " - " + gMC.ErrorName[gMC.ErrorCode], 11, TitleType.MsgChoice, FormType.Normal, BtnType.YesNo, "재시도", "트레이 배출");

                            gData.SaveLog($"[Laser] TRAY_ID_CONFIRM Mismatch MES Lot ID : {gMES.TRAY_ID_CONFIRM.LOTID}  Lot ID : {gSt.Shuttle.LotID}");
                            m_nStep--;
                            return;
                        }
                        //if (gMC.Lot.RecipeID != gMES.TRAY_ID_CONFIRM.RECIPEID)
                        //{
                        //    gErr.ErrorMessage(63);
                        //    gUtil.MsgBox(gMC.ErrorCode.ToString() + " - " + gMC.ErrorName[gMC.ErrorCode], 11, TitleType.MsgChoice, FormType.Normal, BtnType.YesNo, "재시도", "트레이 배출");

                        //    gData.SaveLog($"[Laser] TRAY_ID_CONFIRM Mismatch MES RECIPEID ID : {gMES.TRAY_ID_CONFIRM.RECIPEID}  RECIPEID ID : {gMC.Lot.RecipeID}");
                        //    m_nStep--;
                        //    return;
                        //}

                        gData.SaveLog($"[Laser] TRAY_ID_CONFIRM Check OK  Lot ID : {gMES.TRAY_ID_CONFIRM.LOTID}  Tray ID : {gSt.Shuttle.LotID}  Recipe ID : {gMES.TRAY_ID_CONFIRM.RECIPEID}");
                    }
                    break;

                case 22:
                    m_nStep = 25;
                    return;

                // ******************************************************
                //   MES Tray Processing Started
                // ******************************************************
                case 25:
                    if (!gUse.MES)
                    {
                        gData.SaveLog(string.Format("[Laser] MES Skip Tray Processing Started Report"));
                        m_nStep = 30;
                        return;
                    }
                    if (!gVis.UseTrayBarcode)
                    {
                        m_nStep = 30;
                        return;
                    }
                    if (gManu.MarkingTest)
                    {
                        gData.SaveLog(string.Format("[Laser] Manual Tray Processing Started Skip"));
                        m_nStep = 30;
                        return;
                    }

                    TrayAck = new Acknowledge { Ack = -1, CEID = (int)eCEID.TrayProcessingStarted };
                    TrayAck.SystemByte = gMES.SetTrayProcessingStarted(gSt.Shuttle.LotID, gSt.Shuttle.TrayID);

                    m_Time.Restart();
                    break;

                case 26:
                    if (TrayAck.Ack == -1)
                    {
                        if (m_Time.ElapsedMilliseconds < gDelay.MES) return;

                        gErr.ErrorMessage(61);
                        gUtil.MsgBox(gMC.ErrorCode.ToString() + " - " + gMC.ErrorName[gMC.ErrorCode], 11, TitleType.MsgChoice, FormType.Normal, BtnType.YesNo, "재시도", "트레이 배출");
                        m_nStep--;
                        return;
                    }
                    else if (TrayAck.Ack > 0)
                    {
                        gErr.ErrorMessage(61);
                        gUtil.MsgBox(gMC.ErrorCode.ToString() + " - " + gMC.ErrorName[gMC.ErrorCode], 11, TitleType.MsgChoice, FormType.Normal, BtnType.YesNo, "재시도", "트레이 배출");
                        m_nStep--;
                        return;
                    }
                    else
                    {
                        gSt.Shuttle.TrayBCRComplete = true;
                        gData.SaveThreadDeviceInfo();

                        gData.SaveLog(string.Format("[Laser] MES SetTrayProcessingStarted Check OK"));
                    }
                    break;

                case 27:
                    m_nStep = 30;
                    return;


                // ******************************************************
                //  혼입 검사
                // ******************************************************
                case 30:
                    if (gVis.UseMixing == 0)
                    {
                        gData.SaveLog(string.Format("[Laser] Mixing Skip"));
                        m_nStep = 50;
                        return;
                    }
                    if (gManu.MarkingTest && !gSeq.Manual.m_bMarkingTestUseTopVision)
                    {
                        gData.SaveLog(string.Format("[Laser] Manual Mixing Skip"));
                        m_nStep = 50;
                        return;
                    }
                    if (!gManu.MarkingTest && gVis.UseMixing == 1 && gSt.Shuttle.MixingComplete)
                    {
                        gData.SaveLog(string.Format("[Laser] Tray Mixing Completed  Tray ID {0}", gSt.Shuttle.TrayID));
                        m_nStep = 50;
                        return;
                    }
                    if (!gManu.MarkingTest && gVis.UseMixing == 2 && gMC.Lot.MixingComplete)
                    {
                        gData.SaveLog(string.Format("[Laser] Lot Mixing Completed"));
                        m_nStep = 50;
                        return;
                    }

                    if (!gIO.O_ShuttleAlignFwd)
                        gIO.O_ShuttleAlignFwd = true;
                    else
                    {
                        m_nStep += 2;
                        return;
                    }
                    m_Time.Restart();
                    break;

                case 31:
                    if (m_Time.ElapsedMilliseconds < gDelay.ShuttleAlign) return;
                    break;

                case 32:
                    if (Interlock()) return;
                    if (gSeq.Shuttle.Interlock()) return;

                    gAxis.MoveAbs(AXIS.SHUTTLE_X, gPos.ShuttleXTopCam, gVel.ShuttleXTopCam, gAcl.ShuttleXTopCam);
                    gAxis.MoveAbs(AXIS.TOPCAM_Y, gPos.TopCamYFirst, gVel.TopCamYFirst, gAcl.TopCamYFirst);

                    gVis.LightCtrl.AddLightQueue(gVis.Light_Ch[(int)eLight.Top], gVis.Light[(int)eLight.Top, (int)eInspType.Top]);
                    break;

                case 33:
                    switch (gAxis.MotionDone(AXIS.SHUTTLE_X))
                    {
                        case 0: break;
                        case 1: return;
                        case 2:
                            gErr.ErrorMessage(AXIS.SHUTTLE_X + 1);
                            return;
                    }
                    switch (gAxis.MotionDone(AXIS.TOPCAM_Y))
                    {
                        case 0: break;
                        case 1: return;
                        case 2:
                            gErr.ErrorMessage(AXIS.TOPCAM_Y + 1);
                            return;
                    }

                    m_Time.Restart();
                    sw.Restart();
                    break;

                case 34:
                    if (m_Time.ElapsedMilliseconds < gDelay.CamMove) return;

                    break;

                case 35:
                    if (gVis.UseMixing == 0)
                    {
                        gData.SaveLog(string.Format("[Laser] Mixing Skip"));
                        m_nStep = 50;
                        return;
                    }
                    if (gManu.MarkingTest && !gSeq.Manual.m_bMarkingTestUseTopVision)
                    {
                        gData.SaveLog(string.Format("[Laser] Manual Mixing Skip"));
                        m_nStep = 50;
                        return;
                    }
                    if (!gManu.MarkingTest && gVis.UseMixing == 1 && gSt.Shuttle.MixingComplete)
                    {
                        gData.SaveLog(string.Format("[Laser] Tray Mixing Completed  Tray ID {0}", gSt.Shuttle.TrayID));
                        m_nStep = 50;
                        return;
                    }
                    if (!gManu.MarkingTest && gVis.UseMixing == 2 && gMC.Lot.MixingComplete)
                    {
                        gData.SaveLog(string.Format("[Laser] Lot Mixing Completed"));
                        m_nStep = 50;
                        return;
                    }
                    if (gUse.DryRun)
                    {
                        m_nStep = 37;
                        return;
                    }
                    if (gSt.Shuttle.On > 1 || gSt.Shuttle.On == 0)
                    {
                        m_nStep = 150;
                        return;
                    }

                    m_VPC.StartMixingRun((int)eCam.Top, gSt.Shuttle.LotID + "_" + gSt.Shuttle.TrayNo.ToString() + "_" + gSt.Shuttle.TrayID);

                    m_Time.Restart();
                    break;

                case 36:
                    if (m_VPC.m_MixingResult.Result == 0)
                    {
                        if (m_Time.ElapsedMilliseconds < 5000) return;

                        gErr.ErrorMessage(41);
                        gUtil.MsgBox(gMC.ErrorCode.ToString() + " - " + gMC.ErrorName[gMC.ErrorCode], 11, TitleType.MsgChoice, FormType.Normal, BtnType.YesNo, "재시도", "트레이 배출");
                        m_nStep--;
                        return;
                    }
                    else if (m_VPC.m_MixingResult.Result != 1)
                    {
                        gErr.ErrorMessage(41);
                        gUtil.MsgBox(gMC.ErrorCode.ToString() + " - " + gMC.ErrorName[gMC.ErrorCode], 11, TitleType.MsgChoice, FormType.Normal, BtnType.YesNo, "재시도", "트레이 배출");
                        m_nStep--;
                        return;
                    }

                    if (!gManu.MarkingTest)
                    {
                        gMC.Lot.MixingComplete = true;
                        gSt.Shuttle.MixingComplete = true;
                        gData.SaveThreadLotInfo();
                        gData.SaveThreadDeviceInfo();
                    }

                    sw.Stop();
                    gData.SaveLog(string.Format("[Laser] Mixing Complete  Time  Tack : {0}", sw.ElapsedMilliseconds));
                    m_nStep = 50;
                    return;

                case 37:
                    m_Time.Restart();
                    break;

                case 38:
                    if (m_Time.ElapsedMilliseconds < gDelay.DryRun_VisionDecode) return;

                    m_nStep = 50;
                    return;

                //******************************************************
                // 마킹 위치 이동
                //******************************************************
                case 50:
                    swTotal.Restart();
                    gData.SaveSequenceLog(eSequencePart.LASER, "Tray Marking Start", swTotal.ElapsedMilliseconds);
                    gLogStandard.SaveMSSCLog(LogKeyType.TackTime_Y, (int)LogUnitName.LASER, LogPosIndex.None, LogStartEnd.Start, "", LogCycleIndex.Start);

                    m_nWorkCnt = 0;
                    m_nLastColNum = -1;
                    bFirstMove = true;
                    break;

                case 51:
                    gSt.Shuttle.Unit[m_nDeviceNo].StartTime = DateTime.Now;

                    sw.Restart();

                    gData.SaveSequenceLog(eSequencePart.LASER, "Module Unit Marking Start", swUnit.ElapsedMilliseconds);
                    gData.SaveSequenceLog(eSequencePart.LASER, "Pusher Bar Up Pos. Move Start", sw.ElapsedMilliseconds);

                    gIO.O_PushBarDown = false;
                    m_Time.Restart();
                    break;

                case 52:
                    if (!gIO.I_PushBarUp || gIO.I_PushBarDown)
                    {
                        if (m_Time.ElapsedMilliseconds < 3000) return;
                        gErr.ErrorMessage(25);
                        m_nStep--;
                        return;
                    }

                    m_bPushbarAction = true;
                    sw.Stop();
                    gData.SaveLog(string.Format("[Laser] Pushbar Z Up Tack Time : {0} ms", sw.ElapsedMilliseconds));
                    gData.SaveSequenceLog(eSequencePart.LASER, "Pusher Bar Up Pos. Move End", sw.ElapsedMilliseconds);
                    break;

                case 53:
                    if (!gIO.O_ShuttleAlignFwd)
                        gIO.O_ShuttleAlignFwd = true;
                    else
                    {
                        m_nStep += 2;
                        return;
                    }
                    m_Time.Restart();
                    break;

                case 54:
                    if (m_Time.ElapsedMilliseconds < gDelay.ShuttleAlign) return;

                    break;

                case 55:
                    if (m_nWorkCnt >= gDevice.XTray * gDevice.YTray)
                    {
                        gSt.Shuttle.On = 2;
                        gData.SaveThreadDeviceInfo();
                        m_nStep = 150;
                        return;
                    }

                    int nX = (int)Math.Truncate(m_nWorkCnt / gDevice.YTray);
                    int nY = m_nWorkCnt % (int)gDevice.YTray;

                    if (nX % 2 == 0)
                        m_nDeviceNo = ((int)gDevice.XTray - nX - 1) + (nY * (int)gDevice.XTray);
                    else
                        m_nDeviceNo = ((int)gDevice.XTray - nX - 1) + (((int)gDevice.YTray - 1) * (int)gDevice.XTray) - (nY * (int)gDevice.XTray);

                    if (gSt.Shuttle.Map.Substring(m_nDeviceNo, 1) != "1")
                    {
                        m_nWorkCnt++;
                        return;
                    }

                    if (nX != m_nLastColNum && !m_bPushbarAction)
                    {
                        m_nLastColNum = nX;
                        m_nStep = 51;
                        return;
                    }

                    m_nLastColNum = nX;

                    if (!gUse.DryRun && (!gManu.MarkingTest || (gManu.MarkingTest && gSeq.Manual.m_bMarkingTestUseLotMarkingData)))
                    {
                        if (gMC.Lot.MarkingData.Count == 0 || gMC.Lot.QtyMarking >= gMC.Lot.QtyTotal)
                        {
                            gSt.Shuttle.Unit[m_nDeviceNo].On = 0;
                            gSt.Shuttle.Map = gData.UpdateMapData(gSt.Shuttle.Map, gSt.Shuttle.Unit[m_nDeviceNo].DeviceNo, gSt.Shuttle.Unit[m_nDeviceNo].On.ToString());

                            if (gManu.MarkingTest)
                                gFrm.Teach.m_sTrayMap = gData.UpdateMapData(gFrm.Teach.m_sTrayMap, gSt.Shuttle.Unit[m_nDeviceNo].DeviceNo, gSt.Shuttle.Unit[m_nDeviceNo].On.ToString());

                            gData.SaveLog($"[Laser] Module Count Over   Pocket ID : {gSt.Shuttle.Unit[m_nDeviceNo].PocketID}  Device ID : {m_nDeviceNo}  Map : {gSt.Shuttle.Map}");
                            m_nWorkCnt++;
                            return;
                        }
                    }
                    break;

                case 56:
                    swUnit.Restart();
                    sw.Restart();
                    gData.SaveSequenceLog(eSequencePart.LASER, "X Y Pos. Move Start", sw.ElapsedMilliseconds);

                    CalcPos();

                    if (Interlock()) return;

                    if (gAxis.GetCPos(AXIS.LD_TRAY_Z) > gPos.LDTrayZDown + 1)
                    {
                        gErr.ErrorMessage(16);
                        return;
                    }
                    if (gIO.I_ULDTrayUp || !gIO.I_ULDTrayDown)
                    {
                        gErr.ErrorMessage(21);
                        return;
                    }
                    if (m_bPushbarAction && (!gIO.I_PushBarUp || gIO.I_PushBarDown))
                    {
                        gErr.ErrorMessage(25);
                        return;
                    }

                    DataSet(true);

                    gAxis.MoveAbs(AXIS.SHUTTLE_X, xyPos[m_nDeviceNo].X, bFirstMove ? gVel.ShuttleXMarking : gDevice.PitchMoveXVel, gAcl.ShuttleXMarking);
                    gAxis.MoveAbs(AXIS.LASER_Y, xyPos[m_nDeviceNo].Y, bFirstMove ? gVel.LaserYMarking : gDevice.PitchMoveYVel, gAcl.LaserYMarking);

                    gVis.LightCtrl.AddLightQueue(gVis.Light_Ch[(int)eLight.MarkingTop], gVis.Light[(int)eLight.MarkingTop, (int)eInspType.Align]);
                    gVis.LightCtrl.AddLightQueue(gVis.Light_Ch[(int)eLight.MarkingBottom], gVis.Light[(int)eLight.MarkingBottom, (int)eInspType.Align]);

                    gIO.O_ShuttleAlignFwd = true;

                    gData.SaveLog($"[Laser] Pitch Move  Work Cnt : {m_nWorkCnt + 1}");
                    gLogStandard.SaveMSSCLog(LogKeyType.Motor_X, (int)LogUnitName.LASER, LogPosIndex.Marking, LogStartEnd.Start);
                    bFirstMove = false;
                    break;

                case 57:
                    switch (gAxis.MotionDone(AXIS.LASER_Y))
                    {
                        case 0: break;
                        case 1: return;
                        case 2:
                            gErr.ErrorMessage(AXIS.LASER_Y + 1);
                            return;
                    }
                    switch (gAxis.MotionDone(AXIS.SHUTTLE_X))
                    {
                        case 0: break;
                        case 1: return;
                        case 2:
                            gErr.ErrorMessage(AXIS.SHUTTLE_X + 1);
                            return;
                    }

                    sw.Stop();
                    gData.SaveLog(string.Format("[Laser] Pitch Move Time  Tack Time : {0} ms", sw.ElapsedMilliseconds));
                    gData.SaveSequenceLog(eSequencePart.LASER, "X Y Pos. Move End", sw.ElapsedMilliseconds);
                    gLogStandard.SaveMSSCLog(LogKeyType.Motor_X, (int)LogUnitName.LASER, LogPosIndex.Marking, LogStartEnd.End);
                    break;

                case 58:
                    if (!gIO.O_ShuttleAlignFwd)
                        gIO.O_ShuttleAlignFwd = true;
                    else
                    {
                        m_nStep = 60;
                        return;
                    }

                    m_Time.Restart();
                    break;

                case 59:
                    if (m_Time.ElapsedMilliseconds < gDelay.ShuttleAlign) return;

                    m_nStep = 60;
                    return;

                // ******************************************************
                //  누름바 하강
                // ******************************************************
                case 60:
                    if (!m_bPushbarAction || !gUse.PushBar)
                    {
                        m_bPushbarAction = false;
                        m_nStep = 70;
                        return;
                    }
                    sw.Restart();
                    gData.SaveSequenceLog(eSequencePart.LASER, "Pusher Bar Down Pos. Move Start", sw.ElapsedMilliseconds);
                    break;

                case 61:
                    gIO.O_PushBarDown = true;

                    m_Time.Restart();
                    break;

                case 62:
                    if (m_Time.ElapsedMilliseconds < gDelay.ModuleDetect) return;

                    if (gUse.SensorPushBarBType)
                    {
                        if (!gIO.I_PushBarSeat1 || !gIO.I_PushBarSeat2 || !gIO.I_PushBarSeat3 ||
                            !gIO.I_PushBarSeat4 || !gIO.I_PushBarSeat5 || !gIO.I_PushBarSeat6 ||
                            !gIO.I_PushBarSeat7 || !gIO.I_PushBarSeat8 || !gIO.I_PushBarSeat9 ||
                            !gIO.I_PushBarSeat10)
                        {
                            if (!gIO.I_PushBarSeat1)
                                gErr.ErrorMessage(70);
                            else if (!gIO.I_PushBarSeat2)
                                gErr.ErrorMessage(71);
                            else if (!gIO.I_PushBarSeat3)
                                gErr.ErrorMessage(72);
                            else if (!gIO.I_PushBarSeat4)
                                gErr.ErrorMessage(73);
                            else if (!gIO.I_PushBarSeat5)
                                gErr.ErrorMessage(74);
                            else if (!gIO.I_PushBarSeat6)
                                gErr.ErrorMessage(75);
                            else if (!gIO.I_PushBarSeat7)
                                gErr.ErrorMessage(76);
                            else if (!gIO.I_PushBarSeat8)
                                gErr.ErrorMessage(77);
                            else if (!gIO.I_PushBarSeat9)
                                gErr.ErrorMessage(78);
                            else if (!gIO.I_PushBarSeat10)
                                gErr.ErrorMessage(79);

                            m_nStep = 65;
                            return;
                        }
                    }
                    else
                    {
                        if (gIO.I_PushBarSeat1 || gIO.I_PushBarSeat2 || gIO.I_PushBarSeat3 ||
                            gIO.I_PushBarSeat4 || gIO.I_PushBarSeat5 || gIO.I_PushBarSeat6 ||
                            gIO.I_PushBarSeat7 || gIO.I_PushBarSeat8 || gIO.I_PushBarSeat9 ||
                            gIO.I_PushBarSeat10)
                        {
                            if (gIO.I_PushBarSeat1)
                                gErr.ErrorMessage(70);
                            else if (gIO.I_PushBarSeat2)
                                gErr.ErrorMessage(71);
                            else if (gIO.I_PushBarSeat3)
                                gErr.ErrorMessage(72);
                            else if (gIO.I_PushBarSeat4)
                                gErr.ErrorMessage(73);
                            else if (gIO.I_PushBarSeat5)
                                gErr.ErrorMessage(74);
                            else if (gIO.I_PushBarSeat6)
                                gErr.ErrorMessage(75);
                            else if (gIO.I_PushBarSeat7)
                                gErr.ErrorMessage(76);
                            else if (gIO.I_PushBarSeat8)
                                gErr.ErrorMessage(77);
                            else if (gIO.I_PushBarSeat9)
                                gErr.ErrorMessage(78);
                            else if (gIO.I_PushBarSeat10)
                                gErr.ErrorMessage(79);

                            m_nStep = 65;
                            return;
                        }
                    }

                    if (gIO.I_PushBarUp || !gIO.I_PushBarDown)
                    {
                        if (m_Time.ElapsedMilliseconds < 3000) return;
                        gErr.ErrorMessage(26);
                        m_bAlwaysRunStop = true;
                        m_nStep--;
                        return;
                    }

                    m_Time.Restart();
                    break;

                case 63:
                    if (m_Time.ElapsedMilliseconds < gDelay.PushBarDown) return;

                    if (gUse.SensorPushBarBType)
                    {
                        if (!gIO.I_PushBarSeat1 || !gIO.I_PushBarSeat2 || !gIO.I_PushBarSeat3 ||
                            !gIO.I_PushBarSeat4 || !gIO.I_PushBarSeat5 || !gIO.I_PushBarSeat6 ||
                            !gIO.I_PushBarSeat7 || !gIO.I_PushBarSeat8 || !gIO.I_PushBarSeat9 ||
                            !gIO.I_PushBarSeat10)
                        {
                            if (!gIO.I_PushBarSeat1)
                                gErr.ErrorMessage(70);
                            else if (!gIO.I_PushBarSeat2)
                                gErr.ErrorMessage(71);
                            else if (!gIO.I_PushBarSeat3)
                                gErr.ErrorMessage(72);
                            else if (!gIO.I_PushBarSeat4)
                                gErr.ErrorMessage(73);
                            else if (!gIO.I_PushBarSeat5)
                                gErr.ErrorMessage(74);
                            else if (!gIO.I_PushBarSeat6)
                                gErr.ErrorMessage(75);
                            else if (!gIO.I_PushBarSeat7)
                                gErr.ErrorMessage(76);
                            else if (!gIO.I_PushBarSeat8)
                                gErr.ErrorMessage(77);
                            else if (!gIO.I_PushBarSeat9)
                                gErr.ErrorMessage(78);
                            else if (!gIO.I_PushBarSeat10)
                                gErr.ErrorMessage(79);

                            m_nStep = 65;
                            return;
                        }
                    }
                    else
                    {
                        if (gIO.I_PushBarSeat1 || gIO.I_PushBarSeat2 || gIO.I_PushBarSeat3 ||
                            gIO.I_PushBarSeat4 || gIO.I_PushBarSeat5 || gIO.I_PushBarSeat6 ||
                            gIO.I_PushBarSeat7 || gIO.I_PushBarSeat8 || gIO.I_PushBarSeat9 ||
                            gIO.I_PushBarSeat10)
                        {
                            if (gIO.I_PushBarSeat1)
                                gErr.ErrorMessage(70);
                            else if (gIO.I_PushBarSeat2)
                                gErr.ErrorMessage(71);
                            else if (gIO.I_PushBarSeat3)
                                gErr.ErrorMessage(72);
                            else if (gIO.I_PushBarSeat4)
                                gErr.ErrorMessage(73);
                            else if (gIO.I_PushBarSeat5)
                                gErr.ErrorMessage(74);
                            else if (gIO.I_PushBarSeat6)
                                gErr.ErrorMessage(75);
                            else if (gIO.I_PushBarSeat7)
                                gErr.ErrorMessage(76);
                            else if (gIO.I_PushBarSeat8)
                                gErr.ErrorMessage(77);
                            else if (gIO.I_PushBarSeat9)
                                gErr.ErrorMessage(78);
                            else if (gIO.I_PushBarSeat10)
                                gErr.ErrorMessage(79);

                            m_nStep = 65;
                            return;
                        }
                    }
                    break;

                case 64:
                    m_bPushbarAction = false;

                    sw.Stop();
                    gData.SaveLog($"[Laser] Pushbar Z Down Time  Tack : {sw.ElapsedMilliseconds}");
                    gData.SaveSequenceLog(eSequencePart.LASER, "Pusher Bar Down Pos. Move End", sw.ElapsedMilliseconds);

                    m_nStep = 70;
                    return;

                // ******************************************************
                //  안착 실패 - 누름바 상승
                // ******************************************************
                case 65:
                    gData.SaveLog(string.Format("[Laser] Pushbar Z Up Start"));

                    gIO.O_PushBarDown = false;
                    m_Time.Restart();
                    break;

                case 66:
                    if (!gIO.I_PushBarUp || gIO.I_PushBarDown)
                    {
                        if (m_Time.ElapsedMilliseconds < 3000) return;
                        gErr.ErrorMessage(25);
                        m_bAlwaysRunStop = true;
                        m_nStep--;
                        return;
                    }
                    break;

                case 67:
                    m_bAlwaysRunStop = true;
                    m_nStep = 51;
                    return;

                // ******************************************************
                //  얼라인 검사
                // ******************************************************
                case 70:
                    if (m_bDataSet) return;

                    gVis.LightCtrl.AddLightQueue(gVis.Light_Ch[(int)eLight.MarkingTop], gVis.Light[(int)eLight.MarkingTop, (int)eInspType.Align]);
                    gVis.LightCtrl.AddLightQueue(gVis.Light_Ch[(int)eLight.MarkingBottom], gVis.Light[(int)eLight.MarkingBottom, (int)eInspType.Align]);

                    if (gTCPIP.LaserType == LaserType.Rayxion)
                    {
                        gMC.Laser.SendData(LaserCommand.MKSHOW, "0");
                    }

                    sw.Restart();
                    gData.SaveSequenceLog(eSequencePart.LASER, "Vision Align Start", sw.ElapsedMilliseconds);

                    m_Time.Restart();
                    break;

                case 71:
                    if (m_Time.ElapsedMilliseconds < gDelay.CamMove) return;
                    break;

                case 72:
                    if (gSt.Shuttle.On > 1)
                    {
                        m_nStep = 150;
                        return;
                    }
                    if (gSt.Shuttle.Unit[m_nDeviceNo].On > 1)
                    {
                        m_nStep = 55;
                        return;
                    }
                    if (gUse.DryRun)
                    {
                        m_nStep = 75;
                        return;
                    }
                    if (gManu.MarkingTest && !gSeq.Manual.m_bMarkingTestUseVisionAlign)
                    {
                        gData.SaveLog(string.Format("[Laser] Manual Marking Vision Skip"));
                        m_nStep = 100;
                        return;
                    }

                    if (Math.Abs(gAxis.GetCPos(AXIS.SHUTTLE_X) - xyPos[m_nDeviceNo].X) > 0.01
                        || Math.Abs(gAxis.GetCPos(AXIS.LASER_Y) - xyPos[m_nDeviceNo].Y) > 0.01)
                    {
                        gData.SaveLog($"[Laser] Align Position Check Fail  X : {gAxis.GetCPos(AXIS.SHUTTLE_X)}  Y : {gAxis.GetCPos(AXIS.LASER_Y)}");

                        m_nStep = 51;
                        return;
                    }

                    m_VPC.StartEdgeAlignRun((int)eCam.Marking,
                        gSt.Shuttle.LotID + "_" +
                        gSt.Shuttle.TrayID + "_" +
                        gSt.Shuttle.Unit[m_nDeviceNo].DeviceNo + "_" +
                        gSt.Shuttle.Unit[m_nDeviceNo].PocketID + "_" +
                        m_sMarkingData);

                    gLogStandard.SaveMSSCLog(LogKeyType.Inspection_M, (int)eCam.Marking, LogPosIndex.None, LogStartEnd.Start, "", LogCycleIndex.Cycling, "Align");
                    m_Time.Restart();
                    break;

                case 73:
                    if (m_VPC.m_AlignResult.Result == 0)
                    {
                        if (m_Time.ElapsedMilliseconds < 5000) return;

                        gErr.ErrorMessage(43);
                        m_bAlwaysRunStop = true;
                        m_nStep = 70;
                        return;
                    }
                    else if (m_VPC.m_AlignResult.Result == 6)
                    {
                        gSt.Shuttle.Unit[m_nDeviceNo].On = 0;
                        gSt.Shuttle.Map = gData.UpdateMapData(gSt.Shuttle.Map, gSt.Shuttle.Unit[m_nDeviceNo].DeviceNo, gSt.Shuttle.Unit[m_nDeviceNo].On.ToString());

                        if (gManu.MarkingTest)
                            gFrm.Teach.m_sTrayMap = gData.UpdateMapData(gFrm.Teach.m_sTrayMap, gSt.Shuttle.Unit[m_nDeviceNo].DeviceNo, gSt.Shuttle.Unit[m_nDeviceNo].On.ToString());

                        gData.SaveThreadDeviceInfo();
                        gFrm.Main.Invoke(gFrm.Main.SendMessage, new object[] { SendMsg.ViewStrip, "" });

                        gData.SaveLog($"[Laser] Module Empty Cheched  Pocket ID : {gSt.Shuttle.Unit[m_nDeviceNo].PocketID}  Device ID : {m_nDeviceNo}  Map : {gSt.Shuttle.Map}");

                        m_nStep = 55;
                        return;
                    }
                    else if (m_VPC.m_AlignResult.Result != 1)
                    {
                        gErr.ErrorMessage(43);
                        gUtil.MsgBox(gMC.ErrorCode.ToString() + " - " + gMC.ErrorName[gMC.ErrorCode], 12, TitleType.MsgChoice, FormType.Normal, BtnType.YesNoOption, "재시도 및 시작", "정지", "트레이 배출");
                        m_bAlwaysRunStop = true;

                        gIO.O_PushBarDown = false;
                        m_bPushbarAction = true;
                        m_nStep = 55;
                        return;
                    }
                    else
                    {
                        gSt.Shuttle.Unit[m_nDeviceNo].Align.X = m_VPC.m_AlignResult.UnitResult.X;
                        gSt.Shuttle.Unit[m_nDeviceNo].Align.Y = m_VPC.m_AlignResult.UnitResult.Y;
                        gSt.Shuttle.Unit[m_nDeviceNo].Align.T = m_VPC.m_AlignResult.UnitResult.T;

                        gData.SaveLog(string.Format("[Laser] Align Result OK  Pocket ID : {0}  Result X : {1:F3}  Y : {2:F3}  T : {3:F3}",
                          gSt.Shuttle.Unit[m_nDeviceNo].PocketID,
                          gSt.Shuttle.Unit[m_nDeviceNo].Align.X,
                          gSt.Shuttle.Unit[m_nDeviceNo].Align.Y,
                          gSt.Shuttle.Unit[m_nDeviceNo].Align.T));
                    }

                    m_nStep = 77;
                    return;

                case 75:
                    m_Time.Restart();
                    break;

                case 76:
                    if (m_Time.ElapsedMilliseconds < gDelay.DryRun_VisionAlign) return;
                    break;

                case 77:
                    sw.Stop();
                    gData.SaveLog(string.Format("[Laser] Vision Align Time  Pocket ID : {0}  Tack : {1}", gSt.Shuttle.Unit[m_nDeviceNo].PocketID, sw.ElapsedMilliseconds));
                    gData.SaveSequenceLog(eSequencePart.LASER, "Vision Align End", sw.ElapsedMilliseconds);
                    gLogStandard.SaveMSSCLog(LogKeyType.Inspection_M, (int)eCam.Marking, LogPosIndex.None, LogStartEnd.End, "", LogCycleIndex.Cycling, "Align");
                    gLogStandard.SaveMSSCLog(LogKeyType.MeasureValue_W, (int)eCam.Marking, LogPosIndex.None, LogStartEnd.None, "", LogCycleIndex.None, string.Format("Result 1 X:{0:F3} Y:{1:F3} T:{2:F3}",
                              gSt.Shuttle.Unit[m_nDeviceNo].Align.X,
                              gSt.Shuttle.Unit[m_nDeviceNo].Align.Y,
                              gSt.Shuttle.Unit[m_nDeviceNo].Align.T));

                    m_nStep = 80;
                    return;

                // ******************************************************
                //  첫번째 모듈 - 바코드 유무 중복 마킹 검사
                // ******************************************************
                case 80:
                    gVis.LightCtrl.AddLightQueue(gVis.Light_Ch[(int)eLight.MarkingTop], gVis.Light[(int)eLight.MarkingTop, (int)eInspType.Decode]);
                    gVis.LightCtrl.AddLightQueue(gVis.Light_Ch[(int)eLight.MarkingBottom], gVis.Light[(int)eLight.MarkingBottom, (int)eInspType.Decode]);

                    if (!m_bAlreadyMarkInsp)
                    {
                        gData.SaveLog(string.Format("[Laser] First Module Already Mark Insp Skip"));
                        m_nStep = 100;
                        return;
                    }

                    sw.Restart();
                    gData.SaveSequenceLog(eSequencePart.LASER, "Vision Already Mark Start", sw.ElapsedMilliseconds);

                    m_Time.Restart();
                    break;

                case 81:
                    if (m_Time.ElapsedMilliseconds < gDelay.CamMove) return;
                    break;

                case 82:
                    if (gSt.Shuttle.On > 1)
                    {
                        m_nStep = 150;
                        return;
                    }
                    if (gSt.Shuttle.Unit[m_nDeviceNo].On > 1)
                    {
                        m_nStep = 55;
                        return;
                    }
                    if (gUse.DryRun)
                    {
                        m_nStep = 85;
                        return;
                    }
                    if (Math.Abs(gAxis.GetCPos(AXIS.SHUTTLE_X) - xyPos[m_nDeviceNo].X) > 0.01
                        || Math.Abs(gAxis.GetCPos(AXIS.LASER_Y) - xyPos[m_nDeviceNo].Y) > 0.01)
                    {
                        gData.SaveLog($"[Laser] AlreadyMark Position Check Fail  X : {gAxis.GetCPos(AXIS.SHUTTLE_X)}  Y : {gAxis.GetCPos(AXIS.LASER_Y)}");

                        m_nStep = 51;
                        return;
                    }

                    m_VPC.StartAlreadyMarkRun((int)eCam.Marking,
                        gSt.Shuttle.LotID + "_" +
                        gSt.Shuttle.TrayID + "_" +
                        gSt.Shuttle.Unit[m_nDeviceNo].DeviceNo + "_" +
                        gSt.Shuttle.Unit[m_nDeviceNo].PocketID + "_" +
                        m_sMarkingData);

                    gLogStandard.SaveMSSCLog(LogKeyType.Inspection_M, (int)eCam.Marking, LogPosIndex.None, LogStartEnd.Start, "", LogCycleIndex.Cycling, "AlreadyMark");
                    m_Time.Restart();
                    break;

                case 83:
                    if (m_VPC.m_AlreadyMarkResult.Result == 0)
                    {
                        if (m_Time.ElapsedMilliseconds < 5000) return;

                        gErr.ErrorMessage(42);
                        m_bAlwaysRunStop = true;
                        m_nStep = 80;
                        return;
                    }
                    else if (m_VPC.m_AlreadyMarkResult.Result != 1)
                    {
                        gErr.ErrorMessage(42);
                        gUtil.MsgBox(gMC.ErrorCode.ToString() + " - " + gMC.ErrorName[gMC.ErrorCode], 15, TitleType.MsgChoice, FormType.Normal, BtnType.YesNoOption, "재시도", "NG 처리", "트레이 배출");
                        gVis.LightCtrl.AddLightQueue(gVis.Light_Ch[(int)eLight.MarkingTop], gVis.Light[(int)eLight.MarkingTop, (int)eInspType.Align]);
                        gVis.LightCtrl.AddLightQueue(gVis.Light_Ch[(int)eLight.MarkingBottom], gVis.Light[(int)eLight.MarkingBottom, (int)eInspType.Align]);
                        gData.SaveLog($"[Laser] AlreadyMark Result Fail  Pocket ID : {gSt.Shuttle.Unit[m_nDeviceNo].PocketID}  Decode : {m_VPC.m_AlreadyMarkResult.DecodeResult}");
                        m_bAlwaysRunStop = true;
                        m_nStep = 80;
                        return;
                    }

                    else
                    {
                        m_bAlreadyMarkInsp = false;
                        gData.SaveLog($"[Laser] AlreadyMark Result OK  Pocket ID : {gSt.Shuttle.Unit[m_nDeviceNo].PocketID}");
                    }

                    m_nStep = 87;
                    return;

                case 85:
                    m_Time.Restart();
                    break;

                case 86:
                    if (m_Time.ElapsedMilliseconds < gDelay.DryRun_VisionAlign) return;
                    break;

                case 87:
                    sw.Stop();
                    gData.SaveLog(string.Format("[Laser] Vision AlreadyMark Time  Pocket ID : {0}  Tack : {1}", gSt.Shuttle.Unit[m_nDeviceNo].PocketID, sw.ElapsedMilliseconds));
                    gData.SaveSequenceLog(eSequencePart.LASER, "Vision AlreadyMark End", sw.ElapsedMilliseconds);
                    gLogStandard.SaveMSSCLog(LogKeyType.Inspection_M, (int)eCam.Marking, LogPosIndex.None, LogStartEnd.End, "", LogCycleIndex.Cycling, "AlreadyMark");
                    m_nStep = 100;
                    return;

                // ******************************************************
                //  Laser Marking
                // ******************************************************
                case 100:
                    gVis.LightCtrl.AddLightQueue(gVis.Light_Ch[(int)eLight.MarkingTop], gVis.Light[(int)eLight.MarkingTop, (int)eInspType.Decode]);
                    gVis.LightCtrl.AddLightQueue(gVis.Light_Ch[(int)eLight.MarkingBottom], gVis.Light[(int)eLight.MarkingBottom, (int)eInspType.Decode]);

                    gData.SaveLog(string.Format("[Laser] Marking Start  Pocket ID : {0}", gSt.Shuttle.Unit[m_nDeviceNo].PocketID));
                    break;

                case 101:
                    if (gSt.Shuttle.On > 1)
                    {
                        m_nStep = 150;
                        return;
                    }
                    if (gSt.Shuttle.Unit[m_nDeviceNo].On > 1)
                    {
                        m_nStep = 130;
                        return;
                    }
                    if (gUse.DryRun)
                    {
                        gData.SaveLog(string.Format("[Laser] DryRun Skip"));
                        m_Time.Restart();
                        m_nStep = 130;
                        return;
                    }
                    if (gManu.MarkingTest && !gSeq.Manual.m_bMarkingTestUseLaser)
                    {
                        gData.SaveLog(string.Format("[Laser] Marking Skip"));
                        m_Time.Restart();
                        m_nStep = 130;
                        return;
                    }
                    if (gManu.TrayOut)
                    {
                        gData.SaveLog(string.Format("[Laser] Checked Tray Out"));

                        gSt.Shuttle.On = 2;
                        gData.SaveThreadDeviceInfo();
                        m_nStep = 150;
                        return;
                    }

                    if ((!gManu.MarkingTest || (gManu.MarkingTest && gSeq.Manual.m_bMarkingTestUseLotMarkingData)) && gUse.MarkedDataCheck)
                    {
                        stMarkedData result = new stMarkedData();

                        if (MarkedData.Instance.FindMarkedData(m_sMarkingData, ref result))
                        {
                            gErr.ErrorMessage(38);
                            gUtil.MsgBox(string.Format("ID : {0}  Date : {1}", result.Barcode, result.Time.ToString("yyyy-MM-dd HH:mm:ss")), 13, TitleType.MsgChoice, FormType.Normal, BtnType.YesNoOption, "재시도", "NG 처리", "트레이 배출");

                            m_bAlwaysRunStop = true;
                            return;
                        }
                    }

                    sw.Restart();
                    gData.SaveSequenceLog(eSequencePart.LASER, string.Format("Module Unit {0} Marking Start", gSt.Shuttle.Unit[m_nDeviceNo].PocketID), sw.ElapsedMilliseconds);

                    if (LaserErrorCheck()) return;

                    if (gTCPIP.LaserType == LaserType.Keyence)
                    {
                        XYT keyenceOffset = new XYT();
                        keyenceOffset.X = gDevice.LaserOffset.X + gSt.Shuttle.Unit[m_nDeviceNo].Align.X;
                        keyenceOffset.Y = gDevice.LaserOffset.Y + gSt.Shuttle.Unit[m_nDeviceNo].Align.Y;
                        keyenceOffset.T = gDevice.LaserOffset.T + gSt.Shuttle.Unit[m_nDeviceNo].Align.T;

                        string sAlignData = string.Format("{0:F3},{1:F3},{2:F3},{3}", keyenceOffset.X, keyenceOffset.Y, keyenceOffset.T, 1);
                        gMC.Laser.SendData(LaserCommand.GroupOffset, string.Format($"{gDevice.LaserRecipe},{gDevice.LaserBarcodeSelect},{sAlignData}"));
                    }
                    else if (gTCPIP.LaserType == LaserType.Rayxion)
                    {
                        if (gDevice.LaserTextCnt == 0)
                            gMC.Laser.SendData(LaserCommand.MKSELECT, gDevice.LaserBarcodeSelect);
                        else
                            gMC.Laser.SendData(LaserCommand.MKSELECT, gDevice.LaserBarcodeSelect + "," + gDevice.LaserTextSelect);
                    }

                    m_Time.Restart();
                    break;

                case 102:
                    if (gTCPIP.LaserType == LaserType.Rayxion)
                    {
                        if (gMC.Laser.m_Status != LaserResponse.MARKINGEND && gMC.Laser.m_Status != LaserResponse.NOERROR)
                        {
                            if (m_Time.ElapsedMilliseconds < gDelay.Laser) return;
                            gErr.ErrorMessage(36);
                            m_bAlwaysRunStop = true;
                            m_nStep--;
                            return;
                        }
                    }
                    else if (gTCPIP.LaserType == LaserType.Keyence)
                    {
                        if (gMC.Laser.m_Status == LaserResponse.WAIT)
                        {
                            if (m_Time.ElapsedMilliseconds < gDelay.Laser) return;
                            gErr.ErrorMessage(36);
                            m_bAlwaysRunStop = true;
                            m_nStep--;
                            return;
                        }
                        else if (gMC.Laser.m_Status != LaserResponse.OK)
                        {
                            gErr.ErrorMessage(36);
                            m_bAlwaysRunStop = true;
                            m_nStep--;
                            return;
                        }
                    }

                    m_Time.Restart();
                    break;

                case 103:
                    if (m_Time.ElapsedMilliseconds < gDelay.LaserMove) return;

                    if (Math.Abs(gAxis.GetCPos(AXIS.SHUTTLE_X) - xyPos[m_nDeviceNo].X) > 0.01
                        || Math.Abs(gAxis.GetCPos(AXIS.LASER_Y) - xyPos[m_nDeviceNo].Y) > 0.01)
                    {
                        gData.SaveLog($"[Laser] Marking Position Check Fail  X : {gAxis.GetCPos(AXIS.SHUTTLE_X)}  Y : {gAxis.GetCPos(AXIS.LASER_Y)}");

                        m_nStep = 51;
                        return;
                    }

                    if (LaserErrorCheck()) return;

                    gMC.Laser.m_Status = LaserResponse.WAIT;

                    if (gTCPIP.LaserType == LaserType.Keyence)
                    {
                        gMC.Laser.SendData(LaserCommand.StartMarking);
                    }
                    else if (gTCPIP.LaserType == LaserType.Rayxion)
                    {
                        XYT xytOffset = new XYT();
                        xytOffset.X = gDevice.LaserOffset.X + gSt.Shuttle.Unit[m_nDeviceNo].Align.X;
                        xytOffset.Y = gDevice.LaserOffset.Y + gSt.Shuttle.Unit[m_nDeviceNo].Align.Y;
                        xytOffset.T = gDevice.LaserOffset.T + gSt.Shuttle.Unit[m_nDeviceNo].Align.T;

                        XY xyRotateRefPos = new XY();

                        if (gVis.OriginDir == eOriginDir.LeftTop)
                        {
                            xyRotateRefPos.X = (gVis.TeachInfo[(int)eCam.Marking].BarcodeSize.X / 2 + gVis.TeachInfo[(int)eCam.Marking].Dimension.X) * -1;
                            xyRotateRefPos.Y = (gVis.TeachInfo[(int)eCam.Marking].BarcodeSize.Y / 2 + gVis.TeachInfo[(int)eCam.Marking].Dimension.Y);
                        }
                        else if (gVis.OriginDir == eOriginDir.LeftBottom)
                        {
                            xyRotateRefPos.X = (gVis.TeachInfo[(int)eCam.Marking].BarcodeSize.X / 2 + gVis.TeachInfo[(int)eCam.Marking].Dimension.X) * -1;
                            xyRotateRefPos.Y = (gVis.TeachInfo[(int)eCam.Marking].BarcodeSize.Y / 2 + gVis.TeachInfo[(int)eCam.Marking].Dimension.Y) * -1;
                        }
                        else if (gVis.OriginDir == eOriginDir.RightTop)
                        {
                            xyRotateRefPos.X = (gVis.TeachInfo[(int)eCam.Marking].BarcodeSize.X / 2 + gVis.TeachInfo[(int)eCam.Marking].Dimension.X);
                            xyRotateRefPos.Y = (gVis.TeachInfo[(int)eCam.Marking].BarcodeSize.Y / 2 + gVis.TeachInfo[(int)eCam.Marking].Dimension.Y);
                        }
                        else if (gVis.OriginDir == eOriginDir.RightBottom)
                        {
                            xyRotateRefPos.X = (gVis.TeachInfo[(int)eCam.Marking].BarcodeSize.X / 2 + gVis.TeachInfo[(int)eCam.Marking].Dimension.X);
                            xyRotateRefPos.Y = (gVis.TeachInfo[(int)eCam.Marking].BarcodeSize.Y / 2 + gVis.TeachInfo[(int)eCam.Marking].Dimension.Y) * -1;
                        }

                        gMC.Laser.SendData(LaserCommand.MKMSTART, string.Format("1,{0:F3},{1:F3},{2:F3},{3:F3},{4:F3}",
                            xyRotateRefPos.X,
                            xyRotateRefPos.Y,
                            xytOffset.T,
                            xytOffset.X,
                            xytOffset.Y));
                    }

                    gSt.Shuttle.Unit[m_nDeviceNo].Barcode = m_sMarkingData;

                    if (!gManu.MarkingTest || (gManu.MarkingTest && gSeq.Manual.m_bMarkingTestUseLotMarkingData))
                        MarkedData.Instance.AddMarkedData(m_sMarkingData);

                    if (!gUse.DryRun && (!gManu.MarkingTest || (gManu.MarkingTest && gSeq.Manual.m_bMarkingTestUseLotMarkingData)))
                    {
                        gMC.Lot.QtyMarking++;
                        gData.SaveThreadLotInfo();
                    }
                    gLogStandard.SaveMSSCLog(LogKeyType.LaserEmission_L, (int)LogUnitName.LASER, LogPosIndex.None, LogStartEnd.Start, "", LogCycleIndex.Cycling, "LaserEmission");
                    m_Time.Restart();
                    break;

                case 104:
                    if (gUse.DryRun || (gManu.MarkingTest && !gSeq.Manual.m_bMarkingTestUseLaser))
                    {
                        if (m_Time.ElapsedMilliseconds < gDelay.DryRun_Marking) return;
                    }
                    else if (gTCPIP.LaserType == LaserType.Keyence)
                    {
                        if (gMC.Laser.m_Status == LaserResponse.WAIT)
                        {
                            if (m_Time.ElapsedMilliseconds < gDelay.Laser) return;
                            gErr.ErrorMessage(32);
                            m_bAlwaysRunStop = true;
                            return;
                        }
                        else if (gMC.Laser.m_Status != LaserResponse.OK)
                        {
                            gErr.ErrorMessage(32);
                            m_bAlwaysRunStop = true;
                            return;
                        }
                    }
                    else if (gTCPIP.LaserType == LaserType.Rayxion)
                    {
                        if (LaserErrorCheck()) return;

                        if (gMC.Laser.m_Status != LaserResponse.MARKINGEND)
                        {
                            if (m_Time.ElapsedMilliseconds < gDelay.Laser) return;
                            gErr.ErrorMessage(32);
                            m_bAlwaysRunStop = true;
                        }
                    }

                    gSt.Shuttle.Unit[m_nDeviceNo].On = 2;
                    gSt.Shuttle.Map = gData.UpdateMapData(gSt.Shuttle.Map, gSt.Shuttle.Unit[m_nDeviceNo].DeviceNo, gSt.Shuttle.Unit[m_nDeviceNo].On.ToString());

                    if (gManu.MarkingTest)
                        gFrm.Teach.m_sTrayMap = gData.UpdateMapData(gFrm.Teach.m_sTrayMap, gSt.Shuttle.Unit[m_nDeviceNo].DeviceNo, gSt.Shuttle.Unit[m_nDeviceNo].On.ToString());

                    gData.SaveThreadLotInfo();
                    gData.SaveThreadDeviceInfo();

                    sw.Stop();
                    gData.SaveLog(string.Format("[Laser] Marking Finish  Pocket ID : {0}  Tack : {1}", gSt.Shuttle.Unit[m_nDeviceNo].PocketID, sw.ElapsedMilliseconds));
                    gData.SaveSequenceLog(eSequencePart.LASER, string.Format("Module Unit {0} Marking End", gSt.Shuttle.Unit[m_nDeviceNo].PocketID), sw.ElapsedMilliseconds);
                    gLogStandard.SaveMSSCLog(LogKeyType.LaserEmission_L, (int)LogUnitName.LASER, LogPosIndex.None, LogStartEnd.End, "", LogCycleIndex.Cycling, "LaserEmission");
                    m_nStep = 130;
                    return;


                // ******************************************************
                //  Vision Decode And Dimension Inspection
                // ******************************************************
                case 130:
                    gData.SaveLog(string.Format("[Laser] Decode Start Time  Pocket ID : {0}", gSt.Shuttle.Unit[m_nDeviceNo].PocketID));

                    gVis.LightCtrl.AddLightQueue(gVis.Light_Ch[(int)eLight.MarkingTop], gVis.Light[(int)eLight.MarkingTop, (int)eInspType.Decode]);
                    gVis.LightCtrl.AddLightQueue(gVis.Light_Ch[(int)eLight.MarkingBottom], gVis.Light[(int)eLight.MarkingBottom, (int)eInspType.Decode]);

                    sw.Restart();
                    gData.SaveSequenceLog(eSequencePart.LASER, "Vision Decode Dimension Start", sw.ElapsedMilliseconds);

                    m_Time.Restart();
                    break;

                case 131:
                    if (m_Time.ElapsedMilliseconds < 30) return;
                    break;

                case 132:
                    if (gManu.MarkingTest && !gSeq.Manual.m_bMarkingTestUseVisionDecode)
                    {
                        gData.SaveLog(string.Format("[Laser] Manual Decode Vision Skip"));
                        m_nStep = 137;
                        return;
                    }
                    if (gSt.Shuttle.On > 1)
                    {
                        m_nStep = 150;
                        return;
                    }
                    if (gUse.DryRun)
                    {
                        gData.SaveLog(string.Format("[Laser] DryRun Skip"));
                        m_nStep = 135;
                        return;
                    }
                    if (gSt.Shuttle.Unit[m_nDeviceNo].On > 2)
                    {
                        m_nStep = 137;
                        return;
                    }
                    if (gManu.TrayOut)
                    {
                        gData.SaveLog(string.Format("[Laser] Checked Tray Out"));

                        gSt.Shuttle.On = 2;
                        gData.SaveThreadDeviceInfo();
                        m_nStep = 150;
                        return;
                    }

                    m_VPC.StartDecodeRun((int)eCam.Marking, m_VPC.m_AlignResult,
                        gSt.Shuttle.LotID + "_" +
                        gSt.Shuttle.TrayID + "_" +
                        gSt.Shuttle.Unit[m_nDeviceNo].DeviceNo + "_" +
                        gSt.Shuttle.Unit[m_nDeviceNo].PocketID + "_" +
                        gSt.Shuttle.Unit[m_nDeviceNo].Barcode);

                    gLogStandard.SaveMSSCLog(LogKeyType.Inspection_M, (int)eCam.Marking, LogPosIndex.None, LogStartEnd.Start, "", LogCycleIndex.Cycling, "Decode");
                    m_Time.Restart();
                    break;

                case 133:
                    if (m_VPC.m_DecodeResult.Result == 0)
                    {
                        if (m_Time.ElapsedMilliseconds < 5000) return;

                        gErr.ErrorMessage(44);
                        m_bAlwaysRunStop = true;
                        m_nStep = 130;
                        return;
                    }
                    else if (!gManu.MarkingTest && m_VPC.m_DecodeResult.Result != 1)
                    {
                        if (m_VPC.m_DecodeResult.Result == 3)
                        {
                            gErr.ErrorMessage(44);
                            gUtil.MsgBox(gMC.ErrorCode.ToString() + " - " + gMC.ErrorName[gMC.ErrorCode], 14, TitleType.MsgChoice, FormType.Normal, BtnType.YesNo, "재시도", "트레이 배출");
                        }
                        else if (gVis.UseDataMatrixOrientation && m_VPC.m_DecodeResult.DecodeResult.Result == 6)
                        {
                            gErr.ErrorMessage(47); // L 패턴 방향 NG
                            gUtil.MsgBox(gMC.ErrorCode.ToString() + " - " + gMC.ErrorName[gMC.ErrorCode], 14, TitleType.MsgChoice, FormType.Normal, BtnType.YesNo, "재시도", "트레이 배출");
                        }
                        else
                        {
                            gErr.ErrorMessage(48);
                            gUtil.MsgBox(gMC.ErrorCode.ToString() + " - " + gMC.ErrorName[gMC.ErrorCode], 14, TitleType.MsgChoice, FormType.Normal, BtnType.YesNo, "재시도", "트레이 배출");
                        }

                        m_bAlwaysRunStop = true;
                        m_nStep = 130;
                        return;
                    }
                    else
                    {
                        gSt.Shuttle.Unit[m_nDeviceNo].Dimension.X = m_VPC.m_DecodeResult.DecodeResult.X;
                        gSt.Shuttle.Unit[m_nDeviceNo].Dimension.Y = m_VPC.m_DecodeResult.DecodeResult.Y;
                        gSt.Shuttle.Unit[m_nDeviceNo].Dimension.T = m_VPC.m_DecodeResult.DecodeResult.T;
                        gSt.Shuttle.Unit[m_nDeviceNo].Dimension2.X = m_VPC.m_DecodeResult.DecodeResult.X2;
                        gSt.Shuttle.Unit[m_nDeviceNo].Dimension2.Y = m_VPC.m_DecodeResult.DecodeResult.Y2;
                        gSt.Shuttle.Unit[m_nDeviceNo].BarcodeSize = new XY { X = m_VPC.m_DecodeResult.DecodeResult.SizeX, Y = m_VPC.m_DecodeResult.DecodeResult.SizeY };
                        gSt.Shuttle.Unit[m_nDeviceNo].MasterROI = new XY { X = m_VPC.m_DecodeResult.DecodeResult.MasterROIX, Y = m_VPC.m_DecodeResult.DecodeResult.MasterROIY };

                        gData.SaveLog($"[Laser] Decode Result OK " +
                            $"Pocket ID : {gSt.Shuttle.Unit[m_nDeviceNo].PocketID} " +
                            $"Unit 1 {gSt.Shuttle.Unit[m_nDeviceNo].Barcode} " +
                            $"Result X : {gSt.Shuttle.Unit[m_nDeviceNo].Dimension.X:F3} " +
                            $"Y : {gSt.Shuttle.Unit[m_nDeviceNo].Dimension.Y:F3} " +
                            $"T : {gSt.Shuttle.Unit[m_nDeviceNo].Dimension.T:F3} " +
                            $"X2 : {gSt.Shuttle.Unit[m_nDeviceNo].Dimension2.X:F3} " +
                            $"Y2 : {gSt.Shuttle.Unit[m_nDeviceNo].Dimension2.Y:F3} " +
                            $"SizeX : {gSt.Shuttle.Unit[m_nDeviceNo].BarcodeSize.X:F3} " +
                            $"SizeY : {gSt.Shuttle.Unit[m_nDeviceNo].BarcodeSize.Y:F3} " +
                            $"MasterROIX : {gSt.Shuttle.Unit[m_nDeviceNo].MasterROI.X:F3} " +
                            $"MasterROIY : {gSt.Shuttle.Unit[m_nDeviceNo].MasterROI.Y:F3}");

                        if (!gManu.MarkingTest)
                        {
                            if (gSt.Shuttle.Unit[m_nDeviceNo].Barcode != m_VPC.m_DecodeResult.DecodeResult.Decode)
                            {
                                gErr.ErrorMessage(45);
                                gUtil.MsgBox(gMC.ErrorCode.ToString() + " - " + gMC.ErrorName[gMC.ErrorCode], 14, TitleType.MsgChoice, FormType.Normal, BtnType.YesNoOption, "재시도", "NG 처리", "트레이 배출");
                                m_bAlwaysRunStop = true;
                                m_nStep = 130;
                                return;
                            }
                            else if (gSt.Shuttle.Unit[m_nDeviceNo].Barcode.Length != gDevice.LaserTextLength)
                            {
                                gErr.ErrorMessage(46);
                                gUtil.MsgBox(gMC.ErrorCode.ToString() + " - " + gMC.ErrorName[gMC.ErrorCode], 14, TitleType.MsgChoice, FormType.Normal, BtnType.YesNoOption, "재시도", "NG 처리", "트레이 배출");

                                m_bAlwaysRunStop = true;
                                m_nStep = 130;
                                return;
                            }
                        }

                        if (gManu.MarkingTest)
                        {
                            gFrm.Main.Invoke(gFrm.Main.SendMessage, new object[] { SendMsg.UpdateMarkResult, "" });
                        }
                    }

                    sw.Stop();
                    gData.SaveLog(string.Format("[Laser] Vision Decode Finish  Pocket ID : {0}  Tack : {1}", gSt.Shuttle.Unit[m_nDeviceNo].PocketID, sw.ElapsedMilliseconds));
                    gData.SaveSequenceLog(eSequencePart.LASER, "Vision Decode Dimension End", sw.ElapsedMilliseconds);
                    gLogStandard.SaveMSSCLog(LogKeyType.Inspection_M, (int)eCam.Marking, LogPosIndex.None, LogStartEnd.End, "", LogCycleIndex.Cycling, "Decode");
                    gLogStandard.SaveMSSCLog(LogKeyType.MeasureValue_W, (int)eCam.Marking, LogPosIndex.None, LogStartEnd.None, "", LogCycleIndex.None, string.Format("{0}",
                              gSt.Shuttle.Unit[m_nDeviceNo].Barcode));

                    m_nStep = 137;
                    return;

                case 135:
                    m_Time.Restart();
                    break;

                case 136:
                    if (m_Time.ElapsedMilliseconds < gDelay.DryRun_VisionDecode) return;
                    break;

                case 137:
                    gSt.Shuttle.Unit[m_nDeviceNo].EndTime = DateTime.Now;

                    if (!gManu.MarkingTest)
                        gData.SaveMarkingResult(gSt.Shuttle.Unit[m_nDeviceNo]);

                    gData.SaveThreadDeviceInfo();
                    gFrm.Main.UpdateViewStrip();

                    m_nWorkCnt++;
                    m_nStep = 55;
                    swUnit.Stop();

                    gData.SaveLog(string.Format("[Laser] Unit Marking Finish  Pocket ID : {0}  Tack : {1}", gSt.Shuttle.Unit[m_nDeviceNo].PocketID, swUnit.ElapsedMilliseconds));
                    gData.SaveSequenceLog(eSequencePart.LASER, "Module Unit Marking End", swUnit.ElapsedMilliseconds);
                    return;


                // ******************************************************
                //   MES Tray Processing Completed
                // ******************************************************
                case 150:
                    gIO.O_PushBarDown = false;

                    if (!gUse.MES)
                    {
                        gData.SaveLog(string.Format("[Laser] MES Skip Tray Processing Completed Report"));
                        m_nStep = 200;
                        return;
                    }
                    if (gManu.MarkingTest)
                    {
                        gData.SaveLog(string.Format("[Laser] Manual Tray Processing Completed Skip"));
                        m_nStep = 200;
                        return;
                    }

                    TrayAck = new Acknowledge { Ack = -1, CEID = (int)eCEID.TrayProcessingCompleted };
                    TrayAck.SystemByte = gMES.SetTrayProcessingCompleted(gSt.Shuttle);

                    //m_Time.Restart();
                    break;

                case 151:
                    //if (TrayAck.Ack == -1)
                    //{
                    //    if (m_Time.ElapsedMilliseconds < gDelay.MES) return;

                    //    gErr.ErrorMessage(62);
                    //    gUtil.MsgBox(gMC.ErrorCode.ToString() + " - " + gMC.ErrorName[gMC.ErrorCode], 11, TitleType.MsgChoice, FormType.Normal, BtnType.YesNo, "재시도", "트레이 배출");
                    //    m_bAlwaysRunStop = true;
                    //    m_nStep--;
                    //    return;
                    //}
                    //else if (TrayAck.Ack > 0)
                    //{
                    //    gErr.ErrorMessage(62);
                    //    gUtil.MsgBox(gMC.ErrorCode.ToString() + " - " + gMC.ErrorName[gMC.ErrorCode], 11, TitleType.MsgChoice, FormType.Normal, BtnType.YesNo, "재시도", "트레이 배출");
                    //    m_bAlwaysRunStop = true;
                    //    m_nStep--;
                    //    return;
                    //}
                    //else
                    //{
                    //    gData.SaveThreadDeviceInfo();
                    //    gData.SaveLog(string.Format("[Laser] MES SetTrayProcessingCompleted Check OK"));
                    //}
                    break;

                case 152:
                    m_nStep = 200;
                    return;
                // ******************************************************
                //  Finish
                // ******************************************************
                case 200:
                    switch (gAxis.MotionDone(AXIS.SHUTTLE_X))
                    {
                        case 0: break;
                        case 1: return;
                        case 2:
                            gErr.ErrorMessage(AXIS.SHUTTLE_X + 1);
                            return;
                    }
                    switch (gAxis.MotionDone(AXIS.LASER_Y))
                    {
                        case 0: break;
                        case 1: return;
                        case 2:
                            gErr.ErrorMessage(AXIS.LASER_Y + 1);
                            return;
                    }

                    gIO.O_PushBarDown = false;

                    m_Time.Restart();
                    break;

                case 201:
                    if (!gIO.I_PushBarUp || gIO.I_PushBarDown)
                    {
                        if (m_Time.ElapsedMilliseconds < 3000) return;
                        gErr.ErrorMessage(25);
                        m_nStep--;
                        return;
                    }
                    break;

                case 202:
                    gFrm.Main.UpdateViewStrip();
                    swTotal.Stop();
                    gData.SaveLog(string.Format("[Laser] Tray All Marking Finish  Tack Time : {0}", swTotal.ElapsedMilliseconds));
                    gData.SaveSequenceLog(eSequencePart.LASER, "Tray Marking End", swTotal.ElapsedMilliseconds);
                    gLogStandard.SaveMSSCLog(LogKeyType.TackTime_Y, (int)LogUnitName.LASER, LogPosIndex.None, LogStartEnd.End, "", LogCycleIndex.End, string.Format("All Marking Tack Time : {0}", swTotal.ElapsedMilliseconds));
                    m_bRun = false;
                    return;
            }
            m_nStep++;
        }

        public void CalcPos()
        {
            try
            {
                XY FirstPos = new XY();

                //Map 기본 좌표 좌.상   티칭 값 우.상
                FirstPos.X = gPos.ShuttleXMarking + (gDevice.XTrayPitch * (gDevice.XTray - 1));
                FirstPos.Y = gPos.LaserYMarking;

                xyPos = new XY[(int)(gDevice.XTray * gDevice.YTray)];

                int nIndex = 0;
                for (int y = 0; y < gDevice.YTray; y++)
                {
                    for (int x = 0; x < gDevice.XTray; x++)
                    {
                        xyPos[nIndex].X = FirstPos.X - (gDevice.XTrayPitch * x);
                        xyPos[nIndex].Y = FirstPos.Y - (gDevice.YTrayPitch * y);
                        nIndex++;
                    }
                }
            }
            catch
            {

            }

        }

        public bool LaserErrorCheck()
        {
            if (gTCPIP.LaserType == LaserType.Keyence)
            {
                if (!gIO.I_KeyenceLaserReady)
                {
                    gErr.ErrorMessage(30);
                    return true;
                }
                return false;
            }

            switch (gMC.Laser.m_Status)
            {
                case LaserResponse.MARKINGERROR:
                    gErr.ErrorMessage(33);
                    return true;
                case LaserResponse.UNKNOWNERROR:
                    gErr.ErrorMessage(33);
                    return true;
                case LaserResponse.FINDERROR:
                    gErr.ErrorMessage(33);
                    return true;
                case LaserResponse.NODATA:
                    gErr.ErrorMessage(33);
                    return true;
                case LaserResponse.FILENOTFOUND:
                    gErr.ErrorMessage(33);
                    return true;
            }
            return false;
        }

        public void DataSet(bool bRun)
        {
            m_nDataSetStep = 0;
            m_bDataSet = bRun;
        }
        public void DataSet()
        {
            if (!m_bDataSet) return;

            if (gMC.CurrMode != CurrModeID.ID_AUTO &&
                gMC.CurrMode != CurrModeID.ID_TEST) return;

            switch (m_nDataSetStep)
            {
                case 0:
                    gData.SaveLog("[Laser] Data Set Start");

                    if (gUse.DryRun)
                    {
                        m_nDataSetStep = 20;
                        return;
                    }
                    if (gTCPIP.LaserType == LaserType.Keyence)
                    {
                        m_nDataSetStep = 10;
                        return;
                    }
                    break;

                case 1:
                    if (LaserErrorCheck()) return;

                    gMC.Laser.SendData(LaserCommand.MKSELECT, gDevice.LaserBarcodeSelect);
                    swDataSetTime.Restart();
                    break;

                case 2:
                    if (gMC.Laser.m_Status != LaserResponse.NOERROR)
                    {
                        if (swDataSetTime.ElapsedMilliseconds < gDelay.Laser) return;
                        gErr.ErrorMessage(36);
                        m_bAlwaysRunStop = true;
                        m_nDataSetStep--;
                        return;
                    }
                    break;

                case 3:
                    if (!gManu.MarkingTest || (gManu.MarkingTest && gSeq.Manual.m_bMarkingTestUseLotMarkingData))
                    {
                        m_sMarkingData = gMC.Lot.MarkingData[gMC.Lot.QtyMarking];
                    }
                    else
                    {
                        string sLength = string.Format("D{0}", gDevice.LaserTextLength - 11);
                        m_sMarkingData = "MARKINGTEST" + m_nWorkCnt.ToString(sLength);
                    }

                    gMC.Laser.m_Status = LaserResponse.WAIT;
                    gMC.Laser.SendData(LaserCommand.MKBMOD, m_sMarkingData);
                    swDataSetTime.Restart();
                    break;

                case 4:
                    if (gMC.Laser.m_Status != LaserResponse.NOERROR)
                    {
                        if (swDataSetTime.ElapsedMilliseconds < gDelay.Laser) return;

                        gErr.ErrorMessage(35);
                        m_bAlwaysRunStop = true;
                        m_nDataSetStep--;
                        return;
                    }
                    break;

                case 5:
                    if (gDevice.LaserTextCnt == 0)
                    {
                        m_nDataSetStep = 20;
                        return;
                    }

                    gMC.Laser.m_Status = LaserResponse.WAIT;
                    gMC.Laser.SendData(LaserCommand.MKSELECT, gDevice.LaserTextSelect);
                    swDataSetTime.Restart();
                    break;

                case 6:
                    if (gMC.Laser.m_Status != LaserResponse.NOERROR)
                    {
                        if (swDataSetTime.ElapsedMilliseconds < gDelay.Laser) return;
                        gErr.ErrorMessage(36);
                        m_bAlwaysRunStop = true;
                        m_nDataSetStep--;
                        return;
                    }
                    break;

                case 7:
                    gMC.Laser.m_Status = LaserResponse.WAIT;

                    string sTextData = m_sMarkingData;

                    if (gDevice.LaserTextCnt == 2)
                    {
                        sTextData = string.Format("{0}{1}", sTextData.Substring(0, gDevice.LaserTextRowLength[0]) + Convert.ToChar(10)
                            , sTextData.Substring(gDevice.LaserTextRowLength[0], gDevice.LaserTextRowLength[1]));
                    }
                    else if (gDevice.LaserTextCnt == 3)
                    {
                        sTextData = string.Format("{0}{1}{2}", sTextData.Substring(0, gDevice.LaserTextRowLength[0]) + Convert.ToChar(10)
                            , sTextData.Substring(gDevice.LaserTextRowLength[0], gDevice.LaserTextRowLength[1]) + Convert.ToChar(10)
                            , sTextData.Substring(gDevice.LaserTextRowLength[0] + gDevice.LaserTextRowLength[1], gDevice.LaserTextRowLength[2]));
                    }

                    gMC.Laser.SendData(LaserCommand.MKTMOD, string.Format("{0}", sTextData));

                    swDataSetTime.Restart();
                    break;

                case 8:
                    if (gMC.Laser.m_Status != LaserResponse.NOERROR)
                    {
                        if (swDataSetTime.ElapsedMilliseconds < gDelay.Laser) return;
                        gErr.ErrorMessage(35);
                        m_bAlwaysRunStop = true;
                        m_nDataSetStep--;
                        return;
                    }
                    break;

                case 9:
                    m_nDataSetStep = 20;
                    return;

                // ******************************************************
                //  Keyence Laser
                // ******************************************************
                case 10:
                    gMC.Laser.SendData(LaserCommand.Ready);
                    swDataSetTime.Restart();
                    break;

                case 11:
                    if (gMC.Laser.m_Status == LaserResponse.WAIT)
                    {
                        if (swDataSetTime.ElapsedMilliseconds < gDelay.Laser) return;
                        gErr.ErrorMessage(36);
                        m_nDataSetStep--;
                        return;
                    }
                    else if (gMC.Laser.m_Status != LaserResponse.OK)
                    {
                        gErr.ErrorMessage(36);
                        m_nDataSetStep--;
                        return;
                    }
                    break;

                case 12:
                    if (!gManu.MarkingTest || (gManu.MarkingTest && gSeq.Manual.m_bMarkingTestUseLotMarkingData))
                    {
                        m_sMarkingData = gMC.Lot.MarkingData[gMC.Lot.QtyMarking];
                    }
                    else
                    {
                        string sLength = string.Format("D{0}", gDevice.LaserTextLength - 11);
                        m_sMarkingData = "MARKINGTEST" + m_nWorkCnt.ToString(sLength);
                    }
                    break;

                case 13:
                    gMC.Laser.m_Status = LaserResponse.WAIT;
                    gMC.Laser.SendData(LaserCommand.CharacterString, string.Format("{0},{1},{2}", gDevice.LaserRecipe, gDevice.LaserBarcodeSelect, m_sMarkingData));

                    swDataSetTime.Restart();
                    break;

                case 14:
                    if (gMC.Laser.m_Status == LaserResponse.WAIT)
                    {
                        if (swDataSetTime.ElapsedMilliseconds < gDelay.Laser) return;
                        gErr.ErrorMessage(35);
                        m_nDataSetStep--;
                        return;
                    }
                    else if (gMC.Laser.m_Status != LaserResponse.OK)
                    {
                        gErr.ErrorMessage(35);
                        m_nDataSetStep--;
                        return;
                    }
                    break;

                case 15:
                    m_nDataSetStep = 20;
                    return;

                case 20:
                    gData.SaveLog(string.Format("[Laser] Data Set Success {0}", m_sMarkingData));
                    m_bDataSet = false;
                    return;
            }

            m_nDataSetStep++;
        }

        public void JobChange(bool bRun)
        {
            if (bRun)
            {
                m_nJobChangeStep = 0;
                m_bJobChangeOK = false;
                m_bJobChange = true;
            }
        }

        public void JobChange()
        {
            if (gMC.BoardFail || !m_bJobChange) return;
            if (gMC.IniRun) return;

            switch (m_nJobChangeStep)
            {
                case 0:
                    gData.SaveLog("[Manual] Laser Job Change Start");

                    gMC.Laser.SendData(LaserCommand.MKOPEN, gDevice.LaserRecipe);
                    swJobChangeTime.Restart();

                    if (gTCPIP.LaserType == LaserType.Keyence)
                    {
                        m_nJobChangeStep = 10;
                        return;
                    }
                    break;

                case 1:
                    if (LaserErrorCheck())
                    {
                        m_bJobChange = false;
                        return;
                    }

                    if (gMC.Laser.m_Status != LaserResponse.NOERROR)
                    {
                        if (swJobChangeTime.ElapsedMilliseconds < 3000) return;
                        gErr.ErrorMessage(34);
                        m_bJobChange = false;
                        return;
                    }
                    break;

                case 2:
                    gMC.Laser.SendData(LaserCommand.MKSHOW, "0");
                    swJobChangeTime.Restart();
                    break;

                case 3:
                    if (LaserErrorCheck())
                    {
                        m_bJobChange = false;
                        return;
                    }

                    if (gMC.Laser.m_Status != LaserResponse.NOERROR)
                    {
                        if (swJobChangeTime.ElapsedMilliseconds < 3000) return;
                        gErr.ErrorMessage(34);
                        m_bJobChange = false;
                        return;
                    }
                    break;

                case 4:
                    gMC.Laser.SendData(LaserCommand.MKRECIPE, "0");
                    swJobChangeTime.Restart();
                    break;

                case 5:
                    if (LaserErrorCheck())
                    {
                        m_bJobChange = false;
                        return;
                    }

                    if (gMC.Laser.m_Status != LaserResponse.NOERROR)
                    {
                        if (swJobChangeTime.ElapsedMilliseconds < 3000) return;
                        gErr.ErrorMessage(34);
                        m_bJobChange = false;
                        return;
                    }
                    m_nJobChangeStep = 20;
                    return;

                // ******************************************************
                //  Keyence Laser
                // ******************************************************
                case 10:
                    if (LaserErrorCheck())
                    {
                        m_bJobChange = false;
                        return;
                    }

                    gMC.Laser.SendData(LaserCommand.ProgramNo, gDevice.LaserRecipe.ToString());
                    swJobChangeTime.Restart();
                    break;

                case 11:
                    if (LaserErrorCheck())
                    {
                        m_bJobChange = false;
                        return;
                    }

                    if (gMC.Laser.m_Status == LaserResponse.WAIT)
                    {
                        if (swJobChangeTime.ElapsedMilliseconds < 3000) return;
                        gErr.ErrorMessage(34);
                        m_bJobChange = false;
                        return;
                    }
                    else if (gMC.Laser.m_Status != LaserResponse.OK)
                    {
                        gErr.ErrorMessage(34);
                        m_bJobChange = false;
                        return;
                    }
                    break;

                case 12:
                    if (LaserErrorCheck())
                    {
                        m_bJobChange = false;
                        return;
                    }

                    gMC.Laser.SendData(LaserCommand.MarkingParameter, string.Format($"{gDevice.LaserRecipe},{gDevice.LaserBarcodeSelect}"));
                    swJobChangeTime.Restart();
                    break;

                case 13:
                    if (gMC.Laser.m_Status == LaserResponse.WAIT)
                    {
                        if (swJobChangeTime.ElapsedMilliseconds < 3000) return;
                        gErr.ErrorMessage(34);
                        m_bJobChange = false;
                        return;
                    }
                    else if (gMC.Laser.m_Status != LaserResponse.OK)
                    {
                        gErr.ErrorMessage(34);
                        m_bJobChange = false;
                        return;
                    }
                    m_nJobChangeStep = 20;
                    return;

                case 20:
                    gData.SaveLog("[Manual] Laser Job Change Success");
                    m_bJobChangeOK = true;
                    m_bJobChange = false;
                    return;
            }
            m_nJobChangeStep++;
        }

        public void SequenceReset()
        {
            m_bAlreadyMarkInsp = false;
            m_bPushbarAction = false;
            m_bAlwaysRunStop = false;
            m_bDataSet = false;
            m_bRun = false;
            m_Time = new Stopwatch();
            m_nStep = 0;
        }

        public void Home()
        {
            if (gMC.Home[2]) return;

            switch (m_nHomeStep)
            {
                case 0:
                    SequenceReset();

                    gMC.Home[2] = false;
                    gData.SaveLog("[Laser] Initial Start");
                    break;

                case 1:
                    break;

                case 10:
                    gAxis.ServoOn(AXIS.LASER_Y, false);
                    gAxis.AlarmClear(AXIS.LASER_Y, true);

                    m_Time.Restart();
                    break;

                case 11:
                    if (m_Time.ElapsedMilliseconds < 500) return;

                    gAxis.AlarmClear(AXIS.LASER_Y, false);
                    gAxis.ServoOn(AXIS.LASER_Y, true);
                    break;

                case 12:
                    if (gAxis.GetAlarm(AXIS.LASER_Y))
                    {
                        gErr.ErrorMessage(AXIS.LASER_Y + 1);
                        return;
                    }
                    break;

                case 13:
                    gAxis.m_nHomeStep[AXIS.LASER_Y] = 0;
                    gAxis.m_bHome[AXIS.LASER_Y] = false;
                    break;

                case 14:
                    if (!gAxis.m_bHome[AXIS.LASER_Y]) gAxis.Home(AXIS.LASER_Y);
                    break;

                case 15:
                    if (!gAxis.m_bHome[AXIS.LASER_Y])
                    {
                        if (gAxis.MotionDone(AXIS.LASER_Y) == 2)
                        {
                            gErr.ErrorMessage(AXIS.LASER_Y + 1);
                            return;
                        }
                        else
                        {
                            m_nHomeStep--;
                            return;
                        }
                    }
                    break;

                case 16:
                    m_Time.Restart();
                    break;

                case 17:
                    if (m_Time.ElapsedMilliseconds < 500) return;

                    gAxis.PositionReset(AXIS.LASER_Y);
                    break;

                case 20:
                    if (Interlock()) return;

                    gAxis.MoveAbs(AXIS.LASER_Y, gPos.LaserYMarking, gVel.LaserYMarking, gAcl.LaserYMarking);
                    break;

                case 21:
                    switch (gAxis.MotionDone(AXIS.LASER_Y))
                    {
                        case 0: break;
                        case 1: return;
                        case 2:
                            gErr.ErrorMessage(AXIS.LASER_Y + 1);
                            return;
                    }
                    break;

                case 22:
                    m_nHomeStep = 100;
                    return;

                case 100:
                    gData.SaveLog("[Laser] Initial Finish");
                    gFrm.Main.Invoke(gFrm.Main.SendMessage, new object[] { SendMsg.IniProgress, "" });

                    gMC.Home[2] = true;
                    m_bSemiHome = false;
                    m_nStep = 0;
                    return;
            }

            m_nHomeStep++;
        }
        public bool Interlock()
        {
            return false;
        }

    }
}
