using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

namespace Macro
{
    public sealed class SeqLD : ISequence, IAlwaysRunSequence
    {
        public int m_nStep { get; set; } = 0;
        public Stopwatch m_Time { get; set; } = new Stopwatch();
        public int m_nHomeStep { get; set; } = 0;
        public bool m_bSemiHome { get; set; } = false;
        public bool m_bAlwaysRunStop { get; set; }

        public bool m_bLotStart;
        public int m_nLotStartStep;
        public string m_sLotStartScanData;
        public Acknowledge LotStartAck;
        public LotInfo m_LotStartLot;
        static Stopwatch m_nLotStartTime = new Stopwatch();
        public bool m_bReceiveDelay;
        int m_nRetryCnt;
        Stopwatch sw = new Stopwatch();

        public bool AlwaysRun(bool bStopReset = false)
        {
            if (bStopReset)
                m_bAlwaysRunStop = false;

            if (m_bAlwaysRunStop) return false;

            if (m_nStep == 15 || m_nStep > 27)
                return true;
            else
                return false;
        }
        public void Sequence()
        {
            if (!AlwaysRun())
            {
                if (gMC.CurrMode == CurrModeID.ID_TEST)
                {
                    if (!gSeq.Manual.m_bLDTest && !gSeq.Manual.m_bMarkingTest) return;
                }
                else
                {
                    if (gMC.CurrMode != CurrModeID.ID_AUTO) return;
                }
            }
            switch (m_nStep)
            {
                // ******************************************************
                //  Ready Condition
                // ******************************************************
                case 0:
                    gData.SaveLog($"[Loader] Ready Condition");
                    break;

                case 1:
                    gIO.O_LDSeperateBwd = false;

                    m_Time.Restart();
                    break;

                case 2:
                    if (!gIO.I_LDSeperateFwd_Front || gIO.I_LDSeperateBwd_Front)
                    {
                        if (m_Time.ElapsedMilliseconds < 3000) return;
                        gErr.ErrorMessage(12);
                        m_nStep--;
                        return;
                    }
                    if (!gIO.I_LDSeperateFwd_Rear || gIO.I_LDSeperateBwd_Rear)
                    {
                        if (m_Time.ElapsedMilliseconds < 3000) return;
                        gErr.ErrorMessage(14);
                        m_nStep--;
                        return;
                    }
                    break;

                case 3:
                    if (Interlock()) return;

                    gAxis.MoveAbs(AXIS.LD_TRAY_Z, gPos.LDTrayZDown, gVel.LDTrayZDown, gAcl.LDTrayZDown);
                    break;

                case 4:
                    switch (gAxis.MotionDone(AXIS.LD_TRAY_Z))
                    {
                        case 0: break;
                        case 1: return;
                        case 2:
                            gErr.ErrorMessage(AXIS.LD_TRAY_Z + 1);
                            return;
                    }
                    break;

                // ******************************************************
                //  자재 대기
                // ******************************************************
                case 10:
                    if (gManu.LDStop) return;
                    if (!gUse.DryRun && !gManu.LDTest && !gManu.MarkingTest && !gUse.MES && !gMC.Lot.Loaded) return;
                    if (!gUse.DryRun && !gManu.MarkingTest && !gManu.LDTest && gMC.Lot.LotStarted && gMC.Lot.QtyMarking >= gMC.Lot.QtyTotal) return;
                    if (gSeq.Shuttle.m_Status != eStatus.LDReady) return;

                    if (!gUse.DryRun && !gIO.I_LDTray)
                    {
                        gErr.ErrorMessage(11);
                        return;
                    }

                    gSeq.Shuttle.m_Status = eStatus.LDBusy;

                    sw.Restart();
                    gData.SaveLog($"[Loader] Tray Loading Start");
                    break;

                // ******************************************************
                //  EQP State Executing 변경
                // ******************************************************
                case 11:
                    if (gUse.DryRun)
                    {
                        m_nStep = 20;
                        return;
                    }
                    if (gManu.LDTest || gManu.MarkingTest)
                    {
                        m_nStep = 20;
                        return;
                    }
                    if (!gUse.MES)
                    {
                        gData.SaveLog($"[Loader] MES Skip");

                        m_nStep = 15;
                        return;
                    }
                    if (gMC.Lot.LotStarted)
                    {
                        m_nStep = 20;
                        return;
                    }

                    LotStartAck = new Acknowledge { Ack = -1, CEID = (int)eCEID.EquipmentStateChange };

                    LotStartAck.SystemByte = gMES.SetEquipmentStateChange(eEQPState.Executing);
                    m_Time.Restart();
                    break;

                case 12:
                    if (LotStartAck.Ack == -1)
                    {
                        if (m_Time.ElapsedMilliseconds < gDelay.MES) return;

                        gMES.SetConversationTimeout();
                        gErr.ErrorMessage(53);
                        m_nStep--;
                        return;
                    }
                    else if (LotStartAck.Ack > 0)
                    {
                        gErr.ErrorMessage(53);
                        m_nStep--;
                        return;
                    }
                    else
                    {
                        gData.SaveLog($"[Loader] MES EQP State Change Report event [Executing] Check OK");
                    }

                    m_nRetryCnt = 0;
                    break;


                // ******************************************************
                //  Lot Processing Start
                // ******************************************************
                case 13:
                    if (!gUse.MES)
                    {
                        gData.SaveLog($"[Loader] MES Skip");

                        m_nStep = 15;
                        return;
                    }
                    if (gMC.Lot.LotStarted)
                    {
                        m_nStep = 20;
                        return;
                    }

                    LotStartAck = new Acknowledge { Ack = -1, CEID = (int)eCEID.LotProcessingStarted };

                    LotStartAck.SystemByte = gMES.SetLotProcessingStarted(gMC.Lot);
                    m_Time.Restart();
                    break;

                case 14:
                    if (LotStartAck.Ack == -1)
                    {
                        if (m_Time.ElapsedMilliseconds < gDelay.MES) return;

                        m_nRetryCnt++;

                        if (gSet.Retry_MES != 0 && m_nRetryCnt < gSet.Retry_MES)
                        {
                            gData.SaveLog($"[Loader] MES SetLotProcessingStarted Fail  Retry Count : {m_nRetryCnt}");
                            m_nStep--;
                            return;
                        }
                        else
                        {
                            m_nRetryCnt = 0;
                            gMES.SetConversationTimeout();
                            gErr.ErrorMessage(57);
                            return;
                        }
                    }
                    else if (LotStartAck.Ack > 0)
                    {
                        m_nRetryCnt++;

                        if (gSet.Retry_MES != 0 && m_nRetryCnt < gSet.Retry_MES)
                        {
                            gData.SaveLog($"[Loader] MES SetLotProcessingStarted Fail  Retry Count : {m_nRetryCnt}");
                            m_nStep--;
                            return;
                        }
                        else
                        {
                            m_nRetryCnt = 0;
                            gErr.ErrorMessage(57);
                            return;
                        }
                    }
                    else
                    {
                        gData.SaveLog($"[Loader] MES LotProcessingStarted Check OK");
                    }
                    break;

                case 15:
                    gMC.Lot.LotStarted = true;
                    gMC.Lot.StartTime = DateTime.Now;

                    gData.SaveThreadLotInfo();
                    gFrm.Main.Invoke(gFrm.Main.SendMessage, new object[] { SendMsg.LotStart, "" });
                    gData.SaveLog($"[Loader] LotProcessingStarted Report  Lot ID : {gMC.Lot.LotID}");

                    gLogStandard.CreateLotMSSCLog(m_LotStartLot.LotID);
                    gLogStandard.SaveEfficiencyLog(LogEfficiencyType.Start, LogUnitName.LD, (int)LogEfficiencyType.Start, "Lot Start");
                    break;

                case 16:
                    m_nStep = 20;
                    return;

                // ******************************************************
                //  트레이 로딩
                // ******************************************************
                case 20:
                    gIO.O_LDSeperateBwd = false;

                    m_Time.Restart();
                    break;

                case 21:
                    if (!gIO.I_LDSeperateFwd_Front || gIO.I_LDSeperateBwd_Front)
                    {
                        if (m_Time.ElapsedMilliseconds < 3000) return;
                        gErr.ErrorMessage(12);
                        m_nStep--;
                        return;
                    }
                    if (!gIO.I_LDSeperateFwd_Rear || gIO.I_LDSeperateBwd_Rear)
                    {
                        if (m_Time.ElapsedMilliseconds < 3000) return;
                        gErr.ErrorMessage(14);
                        m_nStep--;
                        return;
                    }
                    break;

                case 22:
                    if (Interlock()) return;

                    gAxis.MoveAbs(AXIS.LD_TRAY_Z, gPos.LDTrayZUp, gVel.LDTrayZUp, gAcl.LDTrayZUp);
                    gData.SaveLog($"[Loader] Move to Z Up Position");
                    break;

                case 23:
                    switch (gAxis.MotionDone(AXIS.LD_TRAY_Z))
                    {
                        case 0: break;
                        case 1: return;
                        case 2:
                            gErr.ErrorMessage(AXIS.LD_TRAY_Z + 1);
                            return;
                    }
                    break;

                case 25:
                    gIO.O_LDSeperateBwd = true;

                    m_Time.Restart();
                    break;

                case 26:
                    if (gIO.I_LDSeperateFwd_Front || !gIO.I_LDSeperateBwd_Front)
                    {
                        if (m_Time.ElapsedMilliseconds < 3000) return;
                        gErr.ErrorMessage(12);
                        m_nStep--;
                        return;
                    }
                    if (gIO.I_LDSeperateFwd_Rear || !gIO.I_LDSeperateBwd_Rear)
                    {
                        if (m_Time.ElapsedMilliseconds < 3000) return;
                        gErr.ErrorMessage(14);
                        m_nStep--;
                        return;
                    }
                    break;

                case 27:
                    m_Time.Restart();
                    break;

                case 28:
                    if (m_Time.ElapsedMilliseconds < 200) return;
                    break;

                case 30:
                    if (Interlock()) return;

                    gAxis.MoveAbs(AXIS.LD_TRAY_Z, gPos.LDTrayZSeperate, gVel.LDTrayZSeperate, gAcl.LDTrayZSeperate);
                    gData.SaveLog($"[Loader] Move to Z Seperate Position");
                    break;

                case 31:
                    switch (gAxis.MotionDone(AXIS.LD_TRAY_Z))
                    {
                        case 0: break;
                        case 1: return;
                        case 2:
                            gErr.ErrorMessage(AXIS.LD_TRAY_Z + 1);
                            return;
                    }
                    break;

                case 32:
                    gIO.O_LDSeperateBwd = false;

                    m_Time.Restart();
                    break;

                case 33:
                    if (!gIO.I_LDSeperateFwd_Front || gIO.I_LDSeperateBwd_Front)
                    {
                        if (m_Time.ElapsedMilliseconds < 3000) return;
                        gErr.ErrorMessage(12);
                        m_nStep--;
                        return;
                    }
                    if (!gIO.I_LDSeperateFwd_Rear || gIO.I_LDSeperateBwd_Rear)
                    {
                        if (m_Time.ElapsedMilliseconds < 3000) return;
                        gErr.ErrorMessage(14);
                        m_nStep--;
                        return;
                    }
                    break;

                case 34:
                    if (Interlock()) return;

                    gAxis.MoveAbs(AXIS.LD_TRAY_Z, gPos.LDTrayZShuttle, gVel.LDTrayZShuttle, gAcl.LDTrayZShuttle);
                    gData.SaveLog($"[Loader] Move to Z Shuttel Position");
                    break;

                case 35:
                    switch (gAxis.MotionDone(AXIS.LD_TRAY_Z))
                    {
                        case 0: break;
                        case 1: return;
                        case 2:
                            gErr.ErrorMessage(AXIS.LD_TRAY_Z + 1);
                            return;
                    }
                    break;

                case 36:
                    if (Interlock()) return;

                    gAxis.MoveAbs(AXIS.LD_TRAY_Z, gPos.LDTrayZDown, gVel.LDTrayZDown, gAcl.LDTrayZDown);
                    gData.SaveLog($"[Loader] Move to Z Down Position");
                    break;

                case 37:
                    switch (gAxis.MotionDone(AXIS.LD_TRAY_Z))
                    {
                        case 0: break;
                        case 1: return;
                        case 2:
                            gErr.ErrorMessage(AXIS.LD_TRAY_Z + 1);
                            return;
                    }
                    break;

                case 38:
                    m_nStep = 50;
                    return;

                // ******************************************************
                //  자재 정보 생성
                // ******************************************************
                case 50:
                    if (gManu.LDTest)
                    {
                        gSeq.Manual.m_bLDTest = false;
                        m_nStep = 0;
                        return;
                    }
                    if (gSt.Shuttle.On == 0)
                    {
                        gSt.Shuttle = new TrayInfo();
                        gSt.Shuttle.StartTime = DateTime.Now;
                        gSt.Shuttle.Unit = new UnitInfo[(int)gDevice.XTray * (int)gDevice.YTray];

                        if (!gUse.DryRun && !gManu.MarkingTest)
                        {
                            gSt.Shuttle.LotID = gMC.Lot.LotID;
                        }
                        else if (gUse.DryRun || gManu.MarkingTest)
                        {
                            if (gSeq.Manual.m_bMarkingTestUseLotMarkingData)
                                gSt.Shuttle.LotID = gMC.Lot.LotID;
                            else
                                gSt.Shuttle.LotID = string.Format("TEST{0}", DateTime.Now.ToString("yyHHmmss"));
                        }

                        int i = 0;

                        for (int y = 0; y < (int)gDevice.YTray; y++)
                        {
                            for (int x = 0; x < (int)gDevice.XTray; x++)
                            {
                                if (!gUse.DryRun)
                                    gSt.Shuttle.Unit[i].LotID = gSt.Shuttle.LotID;

                                gSt.Shuttle.Unit[i].PocketID = gData.DirectionPocketID(i, PocketDir.RightTopY, (int)gDevice.XTray, (int)gDevice.YTray);
                                gSt.Shuttle.Unit[i].DeviceNo = i;

                                if (gManu.Remaining && gManu.RemainingMap.Length == (gDevice.XTray * gDevice.YTray))
                                {
                                    if (gManu.RemainingMap.Substring(i, 1) == "1")
                                    {
                                        gSt.Shuttle.Unit[i].On = 1;
                                        gSt.Shuttle.Map += "1";
                                    }
                                    else
                                    {
                                        gSt.Shuttle.Unit[i].On = 0;
                                        gSt.Shuttle.Map += "0";
                                    }
                                }
                                else
                                {
                                    gSt.Shuttle.Map += "1";
                                    gSt.Shuttle.Unit[i].On = 1;
                                }

                                i++;
                            }
                        }

                        if (gManu.MarkingTest)
                            gSt.Shuttle.Map = gFrm.Teach.m_sTrayMap.Replace('2', '1');

                        gSt.Shuttle.On = 1;
                    }

                    gSt.Shuttle.TrayNo = gMC.Lot.QtyTrayIn;

                    if (!gUse.DryRun && !gManu.MarkingTest)
                        gMC.Lot.QtyTrayIn++;

                    gSeq.Shuttle.m_Status = eStatus.LDComplete;

                    sw.Stop();

                    gVis.DeleteTrayCropImage();
                    gData.SaveThreadDeviceInfo();
                    gData.SaveThreadLotInfo();
                    gFrm.Main.UpdateViewStrip();

                    gData.SaveLog($"[Loader] Tray Loading Finish Time : {sw.ElapsedMilliseconds}");
                    m_nStep = 0;
                    return;
            }
            m_nStep++;
        }

        public void LotStart(bool nRun, string sScanData)
        {
            m_sLotStartScanData = sScanData;
            m_nLotStartStep = 0;
            m_bReceiveDelay = false;
            m_bLotStart = nRun;
        }

        public void LotStart()
        {
            if (!m_bLotStart) return;

            switch (m_nLotStartStep)
            {
                case 0:
                    gData.SaveLog($"[MES] LotStart  Scan Data : {m_sLotStartScanData}");

                    m_LotStartLot = new LotInfo();
                    m_LotStartLot.HandScan = m_sLotStartScanData;
                    break;

                // ******************************************************
                //  LOT ID Report & PP SELECT 응답
                // ******************************************************
                case 1:
                    gMES.PP_SELECT = new RCMD_PP_SELECT();
                    gMES.SetLotID(m_sLotStartScanData);

                    m_nLotStartTime.Restart();
                    break;

                case 2:
                    if (gMES.PP_SELECT.Res == 0)
                    {
                        if (m_nLotStartTime.ElapsedMilliseconds < gDelay.MES) return;

                        gMES.SetConversationTimeout();
                        gErr.ErrorMessage(51);
                        m_bLotStart = false;
                        return;
                    }
                    else if (gMES.PP_SELECT.Res == 2)
                    {
                        gErr.ErrorMessage(51);
                        m_bLotStart = false;
                        return;
                    }
                    else
                    {
                        if (File.Exists(gDir.Data + "\\" + gMES.PP_SELECT.RECIPEID + ".dat") == false)
                        {
                            gErr.ErrorMessage(52);
                            gMES.SetCanceled(m_sLotStartScanData);
                            m_bLotStart = false;
                            return;
                        }

                        m_LotStartLot.LotID = gMES.PP_SELECT.LOTID;
                        m_LotStartLot.RecipeID = gMES.PP_SELECT.RECIPEID;
                    }
                    break;

                // ******************************************************
                //  EQP State Setup 변경 & 레시피 변경
                // ******************************************************
                case 3:
                    LotStartAck = new Acknowledge { Ack = -1, CEID = (int)eCEID.EquipmentStateChange };

                    LotStartAck.SystemByte = gMES.SetEquipmentStateChange(eEQPState.Setup);
                    m_nLotStartTime.Restart();
                    break;

                case 4:
                    if (LotStartAck.Ack == -1)
                    {
                        if (m_nLotStartTime.ElapsedMilliseconds < gDelay.MES) return;

                        gMES.SetConversationTimeout();
                        gErr.ErrorMessage(53);
                        m_bLotStart = false;
                        return;
                    }
                    else if (LotStartAck.Ack > 0)
                    {
                        gErr.ErrorMessage(53);
                        m_bLotStart = false;
                        return;
                    }
                    else
                    {
                        if (gMC.LastDevice != gMES.PP_SELECT.RECIPEID + ".dat")
                        {
                            gErr.ErrorMessage(52);
                            gMES.SetCanceled(m_sLotStartScanData);
                            m_bLotStart = false;
                            return;
                        }

                        gData.SaveLog($"[MES] EQP State Change Report event [Setup] Check OK");
                        gMES.SetEquipmentStateChange(eEQPState.Ready);
                    }
                    break;

                // ******************************************************
                //  Laser 
                // ******************************************************
                case 5:
                    if (gSeq.Laser.m_bJobChange) return;

                    if (!gSeq.Laser.m_bJobChangeOK)
                    {
                        gMES.SetCanceled(m_sLotStartScanData, "R", "O");
                        m_bLotStart = false;
                        return;
                    }
                    break;

                // ******************************************************
                //  PPSelected  &  Wait S7F25 : Formatted Process Program Request 
                // ******************************************************
                case 6:
                    gMES.FPP = new S7F25_FormattedProcessProgram();
                    gMES.PP_UPLOAD_CONFIRM = new RCMD_PP_UPLOAD_CONFIRM();

                    gMES.SetPPSelected(m_LotStartLot.LotID);
                    m_nLotStartTime.Restart();
                    break;

                case 7:
                    if (gMES.FPP.Res == 0)
                    {
                        if (m_nLotStartTime.ElapsedMilliseconds < gDelay.MES) return;

                        gMES.SetConversationTimeout();
                        gErr.ErrorMessage(54);
                        m_bLotStart = false;
                        return;
                    }
                    else if (gMES.FPP.Res == 2)
                    {
                        gErr.ErrorMessage(54);
                        gMES.SetCanceled(m_sLotStartScanData);
                        m_bLotStart = false;
                        return;
                    }
                    else
                    {
                        gData.SaveLog($"[MES] S7F25_FormattedProcessProgram Check OK");
                    }
                    break;

                // ******************************************************
                //  Wait RCMD_PP_UPLOAD_CONFIRM
                // ******************************************************
                case 8:
                    m_nLotStartTime.Restart();
                    break;

                case 9:
                    if (gMES.PP_UPLOAD_CONFIRM.Res == 0)
                    {
                        if (m_nLotStartTime.ElapsedMilliseconds < gDelay.MES) return;

                        gMES.SetConversationTimeout();
                        gErr.ErrorMessage(55);
                        m_bLotStart = false;
                        return;
                    }
                    else if (gMES.PP_UPLOAD_CONFIRM.Res == 2)
                    {
                        gErr.ErrorMessage(55);
                        gMES.SetCanceled(m_sLotStartScanData);
                        m_bLotStart = false;
                        return;
                    }
                    else
                    {
                        gData.SaveLog($"[MES] RCMD_PP_UPLOAD_CONFIRM Check OK  Lot ID : {gMES.PP_UPLOAD_CONFIRM.LOTID}   Recipe ID : {gMES.PP_UPLOAD_CONFIRM.RECIPEID}");
                    }
                    break;

                // ******************************************************
                //  Wait LOT_START
                // ******************************************************
                case 10:
                    gMES.LOT_START = new RCMD_LOT_START();

                    m_bReceiveDelay = true;
                    gMES.SetPPUploadCompleted(m_LotStartLot.LotID);

                    m_nLotStartTime.Restart();
                    break;

                case 11:
                    if (gMES.LOT_START.Res == 0)
                    {
                        if (m_nLotStartTime.ElapsedMilliseconds < gDelay.MES) return;

                        gMES.SetConversationTimeout();
                        gErr.ErrorMessage(56);
                        m_bLotStart = false;
                        m_bReceiveDelay = false;
                        return;
                    }
                    else if (gMES.LOT_START.Res == 2)
                    {
                        gErr.ErrorMessage(56);
                        gMES.SetCanceled(m_sLotStartScanData);
                        m_bLotStart = false;
                        m_bReceiveDelay = false;
                        return;
                    }
                    else
                    {
                        m_LotStartLot.LotID = gMES.LOT_START.LOTID;
                        m_LotStartLot.HandScan = m_sLotStartScanData;
                        m_LotStartLot.RecipeID = gMES.LOT_START.RECIPEID;
                        m_LotStartLot.EEEERCode = gMES.LOT_START.EEEERCODE;
                        m_LotStartLot.CompanyCode = gMES.LOT_START.COMPANYCODE;

                        m_LotStartLot.MarkingData = new List<string>();

                        var sProductID = gMES.LOT_START.PRODUCTID.Split(':');

                        foreach (var MarkData in sProductID)
                        {
                            if (gUse.MarkedDataCheck)
                            {
                                stMarkedData result = new stMarkedData();

                                if (MarkedData.Instance.FindMarkedData(MarkData, ref result))
                                {
                                    gErr.ErrorMessage(38);
                                    gUtil.MsgBox($"ID : {result.Barcode}  Marked Time : {result.Time.ToString("yyyy-MM-dd HH:mm:ss")}");
                                    gMES.SetCanceled(m_sLotStartScanData);
                                    m_bLotStart = false;
                                    m_bReceiveDelay = false;
                                    return;
                                }
                            }
                            if (MarkData.Length != gDevice.LaserTextLength)
                            {
                                gErr.ErrorMessage(66);
                                gMES.SetCanceled(m_sLotStartScanData);
                                m_bLotStart = false;
                                m_bReceiveDelay = false;
                                return;
                            }
                            m_LotStartLot.MarkingData.Add(MarkData);
                        }

                        m_LotStartLot.QtyTotal = sProductID.Length;
                        m_LotStartLot.QtyIn = 0;
                        m_LotStartLot.QtyOut = 0;
                        m_LotStartLot.QtyMarking = 0;
                        m_LotStartLot.Tray = new List<TrayInfo>();
                        m_LotStartLot.LotStarted = false;

                        try
                        {
                            m_LotStartLot.ModelCode = gMES.LOT_START.LOTID.Substring(gDevice.ModelCodeStartPos - 1, gDevice.ModelCodeLength);

                            if (gDevice.ConfigCodeStartPos != 0)
                                m_LotStartLot.ConfigCode = m_LotStartLot.MarkingData[0].Substring(gDevice.ConfigCodeStartPos - 1, gDevice.ConfigCodeLength);
                        }
                        catch
                        { }

                        if (gDevice.ModelCode != "" && m_LotStartLot.ModelCode != gDevice.ModelCode)
                        {
                            gErr.ErrorMessage(67);
                            gMES.SetCanceled(m_sLotStartScanData);
                            m_bLotStart = false;
                            m_bReceiveDelay = false;
                            return;
                        }

                        gData.SaveLog(string.Format("[MES] LOT_START Check OK  Lot ID : {0}  Recipe ID : {1}  EEEER : {2}  CompanyCode : {3}  Total Qty : {4} Product ID : {5}"
                            , m_LotStartLot.LotID
                            , m_LotStartLot.RecipeID
                            , m_LotStartLot.EEEERCode
                            , m_LotStartLot.CompanyCode
                            , m_LotStartLot.QtyTotal
                            , gMES.LOT_START.PRODUCTID));

                        gLogStandard.SaveEfficiencyLog(LogEfficiencyType.Lot, LogUnitName.ALL, (int)LogEfficiencyType.Lot, "Lot Change");

                        gMC.Lot = new LotInfo();
                        gMC.Lot = m_LotStartLot;
                        gMC.Lot.Loaded = true;

                        gLogStandard.CreateLotMSSCLog(m_LotStartLot.LotID);
                        gData.SaveHMErrorLOG(eHMErrorEvent.LOT_SEND);
                        gData.SaveThreadLotInfo();

                        m_bReceiveDelay = false;
                    }
                    break;

                case 12:
                    m_nLotStartStep = 100;
                    return;

                case 100:
                    gData.SaveLog($"[MES] LotStart Finish  Scan Data : {m_sLotStartScanData}");
                    m_bLotStart = false;
                    return;
            }
            m_nLotStartStep++;
        }

        public void SequenceReset()
        {
            m_Time = new Stopwatch();
            m_nStep = 0;
        }
        public void Home()
        {
            if (gMC.Home[0]) return;

            switch (m_nHomeStep)
            {
                case 0:
                    SequenceReset();

                    gMC.Home[0] = false;
                    gData.SaveLog("[Loader] Initial Start");
                    break;

                case 1:
                    gIO.O_LDSeperateBwd = false;

                    m_Time.Restart();
                    break;

                case 2:
                    if (!gIO.I_LDSeperateFwd_Front || gIO.I_LDSeperateBwd_Front)
                    {
                        if (m_Time.ElapsedMilliseconds < 3000) return;
                        gErr.ErrorMessage(12);
                        return;
                    }
                    if (!gIO.I_LDSeperateFwd_Rear || gIO.I_LDSeperateBwd_Rear)
                    {
                        if (m_Time.ElapsedMilliseconds < 3000) return;
                        gErr.ErrorMessage(14);
                        return;
                    }
                    break;

                case 3:
                    if (gMC.CurrMode == CurrModeID.ID_SEMIORIGIN)
                    {
                        if (Interlock()) return;
                    }
                    break;

                case 10:
                    //gAxis.ServoOn(AXIS.LD_TRAY_Z, false);
                    gAxis.AlarmClear(AXIS.LD_TRAY_Z, true);

                    m_Time.Restart();
                    break;

                case 11:
                    if (m_Time.ElapsedMilliseconds < 500) return;

                    gAxis.AlarmClear(AXIS.LD_TRAY_Z, false);
                    gAxis.ServoOn(AXIS.LD_TRAY_Z, true);
                    break;

                case 12:
                    if (gAxis.GetAlarm(AXIS.LD_TRAY_Z))
                    {
                        gErr.ErrorMessage(AXIS.LD_TRAY_Z + 1);
                        return;
                    }
                    break;

                case 13:
                    gAxis.m_nHomeStep[AXIS.LD_TRAY_Z] = 0;
                    gAxis.m_bHome[AXIS.LD_TRAY_Z] = false;

                    break;

                case 14:
                    if (!gAxis.m_bHome[AXIS.LD_TRAY_Z]) gAxis.Home(AXIS.LD_TRAY_Z);
                    break;

                case 15:
                    if (!gAxis.m_bHome[AXIS.LD_TRAY_Z])
                    {
                        if (gAxis.MotionDone(AXIS.LD_TRAY_Z) == 2)
                        {
                            gErr.ErrorMessage(AXIS.LD_TRAY_Z + 1);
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

                    gAxis.PositionReset(AXIS.LD_TRAY_Z);
                    break;

                case 18:
                    gAxis.MoveAbs(AXIS.LD_TRAY_Z, gPos.LDTrayZDown, gVel.LDTrayZDown, gAcl.LDTrayZDown);
                    break;

                case 19:
                    switch (gAxis.MotionDone(AXIS.LD_TRAY_Z))
                    {
                        case 0: break;
                        case 1: return;
                        case 2:
                            gErr.ErrorMessage(AXIS.LD_TRAY_Z + 1);
                            return;
                    }
                    break;

                case 20:
                    m_nHomeStep = 100;
                    return;

                case 100:
                    gData.SaveLog("[Loader] Initial Finish");
                    gFrm.Main.Invoke(gFrm.Main.SendMessage, new object[] { SendMsg.IniProgress, "" });

                    gMC.Home[0] = true;
                    m_bSemiHome = false;
                    m_nStep = 0;
                    return;
            }

            m_nHomeStep++;
        }

        public bool Interlock()
        {
            //if (Math.Abs(gAxis.GetCPos(AXIS.SHUTTLE_X) - gPos.ShuttleXLD) > 1)
            //{
            //    gErr.ErrorMessage(17);
            //    return true;
            //}
            return false;
        }
    }
}
