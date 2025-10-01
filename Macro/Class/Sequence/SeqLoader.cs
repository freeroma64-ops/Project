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

        public eStatus m_InlineStatus = eStatus.None;

        public bool AlwaysRun(bool bStopReset = false)
        {
            if (bStopReset)
                m_bAlwaysRunStop = false;

            if (m_bAlwaysRunStop) return false;

            if ((m_nStep > 5 && m_nStep < 20) || (m_nStep > 20 && m_nStep < 30) || m_nStep > 37)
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

                    m_InlineStatus = eStatus.None;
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
                //  Neck Inline Mode - 투입 LOT 체크
                // ******************************************************
                case 5:
                    if (gUse.DryRun || gManu.LDTest || gManu.MarkingTest || !gUse.MES || !gUse.InlineMode)
                    {
                        m_nStep = 20;
                        return;
                    }

                    // 작업 중이 LOT 이 있고 작업 완료 수량 미달 이면 
                    if (gMC.Lot.LotStarted && gMC.Lot.QtyTotal > 0 && gMC.Lot.QtyMarking < gMC.Lot.QtyTotal)
                    {
                        //트레이가 감지 되면
                        if (gIO.I_LDTray)
                        {
                            gData.SaveLog($"[Loader] Neck Inline LDTray Checked  Lot ID {gMC.Lot.InlineLotID} Marking {gMC.Lot.QtyMarking} Total {gMC.Lot.QtyTotal}");
                            m_nStep = 20;
                            return;
                        }

                        //번들 완료 및 트레이가 없으면
                        if (!gIO.I_LDTray && (gMC.Lot.InlineComplete || gMC.Lot.InlineBundleStatus == BundleStatus.Complete))
                        {
                            //로더 셔틀 투입 준비 중이면 알람
                            if (gSeq.Shuttle.m_Status == eStatus.LDReady)
                            {
                                gErr.ErrorMessage(11);
                                return;
                            }

                            //작업 완료 될때 까지 대기
                            return;
                        }
                    }

                    // 작업 중이 LOT 이 있고 작업 수량 완료 도달 됬으면
                    if (gMC.Lot.LotStarted && gMC.Lot.QtyTotal > 0 && gMC.Lot.QtyMarking >= gMC.Lot.QtyTotal)
                    {
                        //트레이가 감지 되면 알람
                        if (gIO.I_LDTray)
                        {
                            gErr.ErrorMessage(93);
                            gData.SaveLog($"[Loader] Neck Inline Lot Complete LDTray Checked  Lot ID {gMC.Lot.InlineLotID} Tray In {gMC.Lot.QtyTrayIn} Total {gMC.Lot.InlineQtyTray}");
                        }

                        //작업 완료 될때 까지 대기
                        return;
                    }

                    if (gIO.I_LDTray)
                    {
                        //Neck 에서 LOT ID 를 이미 받았으면
                        if (!string.IsNullOrEmpty(gMC.Lot.InlineLotID))
                        {
                            gData.SaveLog($"[Loader] Neck Inline LDTray InlineLotID Checked  Lot ID {gMC.Lot.InlineLotID} Tray In {gMC.Lot.QtyTrayIn} Total {gMC.Lot.InlineQtyTray} Bundle {gMC.Lot.InlineBundleStatus}");
                            m_nStep = 10;
                            return;
                        }
                        else
                        {
                            gErr.ErrorMessage(92);
                            gData.SaveLog($"[Loader] Neck Inline LDTray No Information  Lot ID {gMC.Lot.InlineLotID} Tray In {gMC.Lot.QtyTrayIn} Total {gMC.Lot.InlineQtyTray} Bundle {gMC.Lot.InlineBundleStatus}");
                            return;
                        }
                    }

                    if (gManu.LDStop) return;

                    InlineNeck.Instance.ResponseRECEIVE = new InlineNeck.Response();
                    InlineNeck.Instance.ResponseSTART = new InlineNeck.Response();
                    InlineNeck.Instance.ResponseBUNDLE = new InlineNeck.Response();

                    if (!gMC.Lot.Loaded)
                    {
                        gMC.Lot.InlineLotID = string.Empty;
                        gMC.Lot.InlineQtyTray = 0;
                        gMC.Lot.InlineComplete = false;
                    }

                    gMC.Lot.InlineBundleStatus = BundleStatus.Wait;

                    m_InlineStatus = eStatus.LDReady;
                    gData.SaveLog($"[Loader] Neck Inline Wait RECEIVE Response");
                    break;

                // ******************************************************
                //  Neck 에서 내려놓을 수 있는지 확인
                // ******************************************************
                case 6:
                    if (gManu.LDStop)
                    {
                        m_nStep = 5;
                        return;
                    }

                    if (InlineNeck.Instance.ResponseRECEIVE.Res == 0) return;

                    InlineNeck.Instance.SendReady(true);
                    gData.SaveLog($"[Loader] Neck Inline Response RECEIVE OK");
                    gData.SaveLog($"[Loader] Neck Inline Wait START Response");

                    m_Time.Restart();
                    break;

                case 7:
                    if (m_Time.ElapsedMilliseconds < gDelay.NeckAck) return;

                    if (InlineNeck.Instance.ResponseRECEIVE.Res != 0)  // Neck에서 신호를 1번 더 보냄
                    {
                        InlineNeck.Instance.SendReady(true);
                    }
                    break;
                // ******************************************************
                //  Neck 에서 LOT 정보 수신 확인
                // ******************************************************
                case 8:
                    if (gManu.LDStop)
                    {
                        m_nStep = 5;
                        return;
                    }

                    if (InlineNeck.Instance.ResponseSTART.Res == 0) return;
                    if (InlineNeck.Instance.ResponseBUNDLE.Res == 0) return;

                    m_Time.Restart();
                    break;

                case 9:
                    if (m_Time.ElapsedMilliseconds < gDelay.NeckAck) return;
                    break;

                case 10:
                    if (gMC.Lot.LotStarted && !string.IsNullOrEmpty(gMC.Lot.LotID) &&
                        gMC.Lot.LotID != InlineNeck.Instance.ResponseSTART.LotID)
                    {
                        gErr.ErrorMessage(90);
                        gUtil.MsgBox($"Inline LotID Mismatch. Current: {gMC.Lot.LotID}, Received: {InlineNeck.Instance.ResponseSTART.LotID}");

                        InlineNeck.Instance.ResponseSTART = new InlineNeck.Response();
                        InlineNeck.Instance.ResponseBUNDLE = new InlineNeck.Response();
                        InlineNeck.Instance.SendAck(false);
                        m_bAlwaysRunStop = true;
                        m_nStep = 8;
                        return;
                    }

                    if (string.IsNullOrEmpty(InlineNeck.Instance.ResponseSTART.LotID))
                    {
                        gErr.ErrorMessage(90);
                        gUtil.MsgBox($"Inline LotID Fail  " +
                        $"Lot ID : {InlineNeck.Instance.ResponseSTART.LotID} " +
                        $"Tray Qty. : {InlineNeck.Instance.ResponseSTART.QtyTray}" +
                        $"Bundle : {(InlineNeck.Instance.ResponseBUNDLE.Res == 2 ? "CONTINUE" : "COMPLETE")}");

                        InlineNeck.Instance.ResponseSTART = new InlineNeck.Response();
                        InlineNeck.Instance.ResponseBUNDLE = new InlineNeck.Response();
                        InlineNeck.Instance.SendAck(false);
                        m_bAlwaysRunStop = true;
                        m_nStep -= 2;
                        return;
                    }
                    else if (InlineNeck.Instance.ResponseSTART.QtyTray == 0)
                    {
                        gErr.ErrorMessage(90);
                        gUtil.MsgBox($"Inline Tray Count Fail  " +
                        $"Lot ID : {InlineNeck.Instance.ResponseSTART.LotID} " +
                        $"Tray Qty. : {InlineNeck.Instance.ResponseSTART.QtyTray}" +
                        $"Bundle : {(InlineNeck.Instance.ResponseBUNDLE.Res == 2 ? "CONTINUE" : "COMPLETE")}");

                        InlineNeck.Instance.ResponseSTART = new InlineNeck.Response();
                        InlineNeck.Instance.ResponseBUNDLE = new InlineNeck.Response();
                        InlineNeck.Instance.SendAck(false);
                        m_bAlwaysRunStop = true;
                        m_nStep -= 2;
                        return;
                    }

                    InlineNeck.Instance.SendAck(true);

                    gData.SaveLog($"[Loader] Neck Inline Response START OK,  " +
                        $"Lot ID : {InlineNeck.Instance.ResponseSTART.LotID}, " +
                        $"Tray Qty. : {InlineNeck.Instance.ResponseSTART.QtyTray}, " +
                        $"Bundle : {InlineNeck.Instance.ResponseBUNDLE.Res}");

                    gMC.Lot.InlineLotID = InlineNeck.Instance.ResponseSTART.LotID;
                    gMC.Lot.InlineQtyTray = InlineNeck.Instance.ResponseSTART.QtyTray;
                    gMC.Lot.InlineBundleStatus = InlineNeck.Instance.ResponseBUNDLE.Res == 1 ? BundleStatus.Complete : BundleStatus.Continue;

                    gData.SaveThreadLotInfo();
                    break;

                // ******************************************************
                //  Neck Inline 착공
                // ******************************************************
                case 11:
                    if (gMC.Lot.Loaded || gMC.Lot.LotStarted)
                    {
                        m_nStep = 20;
                        return;
                    }

                    if (gSeq.LD.m_bLotStart) return;

                    gFrm.Main.Invoke(gFrm.Main.SendMessage, new object[] { SendMsg.HandBarcode, gMC.Lot.InlineLotID });

                    LotStart(true, gMC.Lot.InlineLotID);
                    break;

                case 12:
                    if (m_bLotStart) return;

                    if (!gMC.Lot.Loaded)
                    {
                        m_bAlwaysRunStop = true;
                        m_nStep--;
                        return;
                    }

                    gData.SaveLog($"[Loader] Neck Inline Lot Receive Check OK");
                    m_nStep = 20;
                    return;

                // ******************************************************
                //  자재 대기
                // ******************************************************
                case 20:
                    if (gManu.LDStop) return;
                    if (!gUse.DryRun && !gManu.LDTest && !gManu.MarkingTest && !gMC.Lot.Loaded) return;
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
                case 21:
                    if (gUse.DryRun)
                    {
                        m_nStep = 30;
                        return;
                    }
                    if (gManu.LDTest || gManu.MarkingTest)
                    {
                        m_nStep = 30;
                        return;
                    }
                    if (!gUse.MES)
                    {
                        gData.SaveLog($"[Loader] MES Skip");

                        m_nStep = 25;
                        return;
                    }
                    if (gMC.Lot.LotStarted)
                    {
                        m_nStep = 30;
                        return;
                    }

                    if (gUse.EQPStateReportNew)
                    {
                        LotStartAck = new Acknowledge { Ack = -1, CEID = (int)eCEID.NewEquipmentStateChange };
                        LotStartAck.SystemByte = gMES.SetNewEquipmentStateChange(eEQPStateNew.Run);
                    }
                    else
                    {
                        LotStartAck = new Acknowledge { Ack = -1, CEID = (int)eCEID.EquipmentStateChange };
                        LotStartAck.SystemByte = gMES.SetEquipmentStateChange(eEQPState.Executing);
                    }

                    m_Time.Restart();
                    break;

                case 22:
                    if (LotStartAck.Ack == -1)
                    {
                        if (m_Time.ElapsedMilliseconds < gDelay.MES) return;

                        gMES.SetConversationTimeout();
                        gErr.ErrorMessage(53);
                        m_bAlwaysRunStop = true;
                        m_nStep--;
                        return;
                    }
                    else if (LotStartAck.Ack > 0)
                    {
                        gErr.ErrorMessage(53);
                        m_bAlwaysRunStop = true;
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
                case 23:
                    if (!gUse.MES)
                    {
                        gData.SaveLog($"[Loader] MES Skip");

                        m_nStep = 25;
                        return;
                    }
                    if (gMC.Lot.LotStarted)
                    {
                        m_nStep = 30;
                        return;
                    }

                    LotStartAck = new Acknowledge { Ack = -1, CEID = (int)eCEID.LotProcessingStarted };

                    LotStartAck.SystemByte = gMES.SetLotProcessingStarted(gMC.Lot);
                    m_Time.Restart();
                    break;

                case 24:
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
                            m_bAlwaysRunStop = true;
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
                            m_bAlwaysRunStop = true;
                            return;
                        }
                    }
                    else
                    {
                        gData.SaveLog($"[Loader] MES LotProcessingStarted Check OK");
                    }
                    break;

                case 25:
                    gMC.Lot.LotStarted = true;
                    gMC.Lot.StartTime = DateTime.Now;

                    gData.SaveThreadLotInfo();
                    gFrm.Main.Invoke(gFrm.Main.SendMessage, new object[] { SendMsg.LotStart, "" });
                    gData.SaveLog($"[Loader] LotProcessingStarted Report  Lot ID : {gMC.Lot.LotID}");

                    gLogStandard.CreateLotMSSCLog(m_LotStartLot.LotID);
                    gLogStandard.SaveEfficiencyLog(LogEfficiencyType.Start, LogUnitName.LD, (int)LogEfficiencyType.Start, "Lot Start");
                    break;

                case 26:
                    m_nStep = 30;
                    return;

                // ******************************************************
                //  트레이 로딩
                // ******************************************************
                case 30:
                    gIO.O_LDSeperateBwd = false;

                    m_Time.Restart();
                    break;

                case 31:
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

                case 32:
                    if (Interlock()) return;

                    gAxis.MoveAbs(AXIS.LD_TRAY_Z, gPos.LDTrayZUp, gVel.LDTrayZUp, gAcl.LDTrayZUp);
                    gData.SaveLog($"[Loader] Move to Z Up Position");
                    break;

                case 33:
                    switch (gAxis.MotionDone(AXIS.LD_TRAY_Z))
                    {
                        case 0: break;
                        case 1: return;
                        case 2:
                            gErr.ErrorMessage(AXIS.LD_TRAY_Z + 1);
                            return;
                    }
                    break;

                case 35:
                    gIO.O_LDSeperateBwd = true;

                    m_Time.Restart();
                    break;

                case 36:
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

                case 37:
                    m_Time.Restart();
                    break;

                case 38:
                    if (m_Time.ElapsedMilliseconds < 200) return;
                    break;

                case 40:
                    if (Interlock()) return;

                    gAxis.MoveAbs(AXIS.LD_TRAY_Z, gPos.LDTrayZSeperate, gVel.LDTrayZSeperate, gAcl.LDTrayZSeperate);
                    gData.SaveLog($"[Loader] Move to Z Seperate Position");
                    break;

                case 41:
                    switch (gAxis.MotionDone(AXIS.LD_TRAY_Z))
                    {
                        case 0: break;
                        case 1: return;
                        case 2:
                            gErr.ErrorMessage(AXIS.LD_TRAY_Z + 1);
                            return;
                    }
                    break;

                case 42:
                    gIO.O_LDSeperateBwd = false;

                    m_Time.Restart();
                    break;

                case 43:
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

                case 44:
                    if (Interlock()) return;

                    gAxis.MoveAbs(AXIS.LD_TRAY_Z, gPos.LDTrayZShuttle, gVel.LDTrayZShuttle, gAcl.LDTrayZShuttle);
                    gData.SaveLog($"[Loader] Move to Z Shuttel Position");
                    break;

                case 45:
                    switch (gAxis.MotionDone(AXIS.LD_TRAY_Z))
                    {
                        case 0: break;
                        case 1: return;
                        case 2:
                            gErr.ErrorMessage(AXIS.LD_TRAY_Z + 1);
                            return;
                    }
                    break;

                case 46:
                    if (Interlock()) return;

                    gAxis.MoveAbs(AXIS.LD_TRAY_Z, gPos.LDTrayZDown, gVel.LDTrayZDown, gAcl.LDTrayZDown);
                    gData.SaveLog($"[Loader] Move to Z Down Position");
                    break;

                case 47:
                    switch (gAxis.MotionDone(AXIS.LD_TRAY_Z))
                    {
                        case 0: break;
                        case 1: return;
                        case 2:
                            gErr.ErrorMessage(AXIS.LD_TRAY_Z + 1);
                            return;
                    }
                    break;

                case 48:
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
                    {
                        gMC.Lot.QtyTrayIn++;

                        if (gMC.Lot.QtyTrayIn == 1 && gUse.RemoveCoverTray)
                        {
                            gSt.Shuttle.IsCoverTray = true;
                        }
                    }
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

                    if (gUse.EQPStateReportNew)
                        gMES.SetNewEquipmentStateChange(eEQPStateNew.IdleStarved);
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
                    if (gUse.EQPStateReportNew)
                    {
                        m_nLotStartStep = 5;
                        return;
                    }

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
                        m_LotStartLot.LENSID = gMES.LOT_START.LENSID;
                        m_LotStartLot.VCMID = gMES.LOT_START.VCMID;
                        m_LotStartLot.FILTERID = gMES.LOT_START.FILTERID;
                        m_LotStartLot.FLEXID = gMES.LOT_START.FLEXID;
                        m_LotStartLot.STIFFENERID = gMES.LOT_START.STIFFENERID;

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

                        if (!CheckLotMBOM())
                        {
                            m_bLotStart = false;
                            m_bReceiveDelay = false;
                            return;
                        }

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

                        if (gUse.InlineMode)
                        {
                            m_LotStartLot.InlineLotID = gMC.Lot.InlineLotID;
                            m_LotStartLot.InlineQtyTray = gMC.Lot.InlineQtyTray;
                            m_LotStartLot.InlineBundleStatus = gMC.Lot.InlineBundleStatus;
                        }

                        gLogStandard.SaveEfficiencyLog(LogEfficiencyType.Lot, LogUnitName.ALL, (int)LogEfficiencyType.Lot, "Lot Change");

                        gMC.Lot = new LotInfo();
                        gMC.Lot = m_LotStartLot;
                        gMC.Lot.Loaded = true;

                        gLogStandard.CreateLotMSSCLog(m_LotStartLot.LotID);
                        gData.SaveHMErrorLOG(eHMErrorEvent.LOT_SEND);
                        gData.SaveThreadLotInfo();

                        m_bReceiveDelay = false;

                        if (gMC.CurrMode == CurrModeID.ID_AUTO)
                        {
                            if (gUse.EQPStateReportNew)
                                gMES.SetNewEquipmentStateChange(eEQPStateNew.Run);
                            else
                                gMES.SetEquipmentStateChange(eEQPState.Executing);
                        }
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
            m_InlineStatus = eStatus.None;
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

        public bool CheckLotMBOM()
        {
            if (!gUse.MBOMCheck)
            {
                return true;
            }

            if (string.IsNullOrEmpty(m_LotStartLot.ConfigCode))
            {
                return true;
            }

            if (gMBOM.Items == null)
            {
                try
                {
                    gMBOM.LoadFromXml();
                }
                catch (Exception ex)
                {
                    gData.SaveLog(string.Format("[MBOM] XML Load Error: {0}", ex.Message));
                    return true;
                }
            }
            if (gMBOM.Items.Count == 0)
            {
                gErr.ErrorMessage(85);
                return false;
            }

            var mbomItem = gMBOM.FindMBOM(m_LotStartLot.ConfigCode);

            gData.SaveLog(string.Format("[MBOM] Check Config: {0}, Found: {1}, Use: {2}",
                m_LotStartLot.ConfigCode, !string.IsNullOrEmpty(mbomItem.ConfigCode), mbomItem.Use));

            if (!mbomItem.Use && string.IsNullOrEmpty(mbomItem.ConfigCode))
            {
                gData.SaveLog(string.Format("[MBOM] Config Code '{0}' not found in MBOM data", m_LotStartLot.ConfigCode));
                gErr.ErrorMessage(85);
                return false;
            }

            if (!string.IsNullOrEmpty(gMES.LOT_START.LOTID) && gMES.LOT_START.LOTID.Length >= 7)
            {
                var mbomByLotID = gMBOM.FindMBOMByLotID(gMES.LOT_START.LOTID);
                if (mbomByLotID.Use && !string.IsNullOrEmpty(mbomByLotID.ConfigCode))
                {
                    gData.SaveLog(string.Format("[MBOM] Found by LOT ID: {0}, ConfigName: {1}, ConfigCode: {2}", gMES.LOT_START.LOTID, mbomByLotID.ConfigName, mbomByLotID.ConfigCode));

                    if (!string.IsNullOrEmpty(m_LotStartLot.ConfigCode) && m_LotStartLot.ConfigCode != mbomByLotID.ConfigCode)
                    {
                        gData.SaveLog(string.Format("[MBOM] ConfigCode mismatch - MES: {0}, MBOM: {1}", m_LotStartLot.ConfigCode, mbomByLotID.ConfigCode));
                        gErr.ErrorMessage(86);
                        return false;
                    }

                    mbomItem = mbomByLotID;
                }
            }

            if (!gMBOM.IsValidID(mbomItem.LENSID, m_LotStartLot.LENSID))
            {
                gErr.ErrorMessage(80);
                return false;
            }

            if (!gMBOM.IsValidID(mbomItem.VCMID, m_LotStartLot.VCMID))
            {
                gErr.ErrorMessage(81);
                return false;
            }

            if (!gMBOM.IsValidID(mbomItem.FILTERID, m_LotStartLot.FILTERID))
            {
                gErr.ErrorMessage(82);
                return false;
            }

            if (!gMBOM.IsValidID(mbomItem.FLEXID, m_LotStartLot.FLEXID))
            {
                gErr.ErrorMessage(83);
                return false;
            }

            if (!gMBOM.IsValidID(mbomItem.STIFFENERID, m_LotStartLot.STIFFENERID))
            {
                gErr.ErrorMessage(84);
                return false;
            }

            return true;
        }
    }
}
