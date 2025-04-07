using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;

namespace Macro
{
    public sealed class SeqULD : ISequence, IAlwaysRunSequence
    {
        public int m_nStep { get; set; } = 0;
        public Stopwatch m_Time { get; set; } = new Stopwatch();
        public int m_nHomeStep { get; set; } = 0;
        public bool m_bSemiHome { get; set; } = false;
        public bool m_bAlwaysRunStop { get; set; } = false;
        Stopwatch sw = new Stopwatch();

        public bool m_bSendDataStarted = false;
        public Stopwatch m_SendDataTimeout = new Stopwatch();

        public bool AlwaysRun(bool bStopReset = false)
        {
            if (bStopReset)
                m_bAlwaysRunStop = false;

            if (m_bAlwaysRunStop) return false;

            if (m_nStep > 15)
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
                    if (!gSeq.Manual.m_bMarkingTest && !gManu.ULDTest) return;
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
                    gData.SaveLog(string.Format("[Unloader] Ready Condition"));
                    break;

                case 1:
                    gIO.O_ULDTrayUp = false;

                    m_Time.Restart();
                    break;

                case 2:
                    if (gIO.I_ULDTrayUp || !gIO.I_ULDTrayDown)
                    {
                        if (m_Time.ElapsedMilliseconds < 5000) return;
                        gErr.ErrorMessage(21);
                        m_nStep--;
                        return;
                    }
                    break;

                case 3:
                    m_nStep = 10;
                    return;

                // ******************************************************
                //  자재 대기
                // ******************************************************
                case 10:
                    if (AllDeviceEmpty() && (!gUse.DryRun && !gManu.MarkingTest && !gManu.ULDTest && gMC.Lot.LotStarted && gMC.Lot.QtyMarking >= gMC.Lot.QtyTotal))
                    {
                        gData.SaveLog(string.Format("[Unloader] Lot Complete Checked"));
                        m_nStep = 20;
                        return;
                    }

                    if (gSeq.Shuttle.m_Status != eStatus.ULDReady) return;
                    if (!gManu.ULDTest && gSt.Shuttle.On == 0) return;

                    sw.Restart();
                    gSeq.Shuttle.m_Status = eStatus.ULDBusy;
                    gData.SaveLog(string.Format("[Unloader] Tray Unloading Start"));
                    break;

                // ******************************************************
                //  트레이 배출
                // ******************************************************
                case 11:
                    if (gIO.I_ULDTrayFull)
                    {
                        gErr.ErrorMessage(22);
                        return;
                    }

                    if (Interlock()) return;

                    gIO.O_ULDTrayUp = true;
                    m_Time.Restart();
                    break;

                case 12:
                    if (!gIO.I_ULDTrayUp || gIO.I_ULDTrayDown)
                    {
                        if (m_Time.ElapsedMilliseconds < 5000) return;
                        gErr.ErrorMessage(20);
                        m_nStep--;
                        return;
                    }
                    break;

                case 13:
                    m_Time.Restart();
                    break;

                case 14:
                    if (m_Time.ElapsedMilliseconds < 300) return;
                    break;

                case 15:
                    gIO.O_ULDTrayUp = false;

                    m_Time.Restart();
                    break;

                case 16:
                    if (gIO.I_ULDTrayUp || !gIO.I_ULDTrayDown)
                    {
                        if (m_Time.ElapsedMilliseconds < 5000) return;
                        gErr.ErrorMessage(21);
                        m_bAlwaysRunStop = true;
                        m_nStep--;
                        return;
                    }
                    break;

                // 17: 트레이 배출 완료 처리
                case 17:
                    sw.Stop();
                    gData.SaveLog(string.Format($"[Unloader] Tray Unloading Finish  Tray ID : {gSt.Shuttle.TrayID} Lot ID : {gSt.Shuttle.LotID} Time : {sw.ElapsedMilliseconds}"));

                    if (gManu.ULDTest)
                    {
                        gSeq.Manual.m_bULDTest = false;
                        m_nStep = 0;
                        return;
                    }
                    if (gManu.MarkingTest)
                    {
                        gSeq.Manual.m_bMarkingTest = false;
                        m_nStep = 0;
                        return;
                    }

                    int nModuleCnt = 0;
                    if (!gUse.DryRun)
                    {
                        foreach (var unit in gSt.Shuttle.Unit)
                        {
                            if (unit.On > 1)
                                nModuleCnt++;
                        }
                    }

                    if (nModuleCnt > 0)
                    {
                        double dCycle = Convert.ToDouble(gFrm.Main.nCycleTime.ElapsedMilliseconds) / 1000;
                        dCycle = dCycle / (double)nModuleCnt;

                        gFrm.Main.Invoke(gFrm.Main.SendMessage, new object[] { SendMsg.UpdateCycleTime, nModuleCnt.ToString() });
                        gData.SaveLog(string.Format("[Unloader] Cycle Time : {0:F3}  UPH {1:F1}", dCycle, 3600 / dCycle));
                    }

                    gMC.QtyOut += nModuleCnt;
                    gMC.Lot.QtyOut += nModuleCnt;
                    gMC.Lot.QtyTrayOut++;

                    if (gMC.Lot.Tray == null)
                        gMC.Lot.Tray = new List<TrayInfo>();

                    gMC.Lot.Tray.Add(gSt.Shuttle);
                    gData.SaveLASLOG(gSt.Shuttle);

                    gSeq.Shuttle.m_Status = eStatus.ULDComplete;
                    gSt.Shuttle = new TrayInfo();

                    gData.SaveThreadLotInfo();
                    gData.SaveThreadDeviceInfo();
                    gVis.DeleteTrayCropImage();

                    if (!gUse.DryRun && !gManu.MarkingTest && gMC.Lot.LotStarted && gMC.Lot.QtyMarking >= gMC.Lot.QtyTotal)
                    {
                        gManu.CycleStop = false;
                        gManu.Remaining = false;
                        gData.SaveLog($"[Unloader] Lot Completed Checked Lot ID {gMC.Lot.LotID}");
                        m_nStep = 20;
                        return;
                    }
                    if (gUse.InlineMode && !gUse.DryRun && !gManu.MarkingTest && gMC.Lot.LotStarted &&
                        gSt.Shuttle.On == 0 && gMC.Lot.InlineComplete &&
                        gMC.Lot.QtyMarking >= gMC.Lot.QtyTotal)
                    {
                        gManu.CycleStop = false;
                        gManu.Remaining = false;
                        gData.SaveLog($"[Unloader] Inline Lot Completed Checked Lot ID {gMC.Lot.LotID}" +
                            $"Tray In {gMC.Lot.QtyTrayIn}  Tray Out {gMC.Lot.QtyTrayOut} Total {gMC.Lot.InlineQtyTray} Bundle {gMC.Lot.InlineBundleStatus}");

                        m_nStep = 20;
                        return;
                    }
                    if (gManu.CycleStop)
                    {
                        gManu.CycleStop = false;
                        gOP.SetStop();
                        gUtil.MsgBox(gMC.Language == eLanguage.Korean ? "Cycle 정지 완료" : "Complete Cycle Stop");
                    }
                    if (gManu.TrayOut)
                    {
                        gManu.TrayOut = false;
                        gOP.SetStop();
                        gUtil.MsgBox(gMC.Language == eLanguage.Korean ? "트레이 배출 완료" : "Complete Tray Out");
                    }
                    if (gManu.Remaining && gManu.RemainingMap.Length == (gDevice.XTray * gDevice.YTray))
                    {
                        gManu.Remaining = false;

                        if (gUse.CheckCTQ)
                        {
                            gMC.IgnoreBuzzer = false;
                            gOP.SetStop();
                            gSeq.Manual.OnceBuzzer(true);
                            gUtil.MsgBox(gMC.Language == eLanguage.Korean ? "잔량 체크 완료" : "Remaining Stop", 0, TitleType.MsgCaution, FormType.Normal, BtnType.OkOnly);
                        }
                    }

                    m_nStep = 0;
                    return;

                //********************************************
                //LOT 완료
                //********************************************
                case 20:
                    if (gSeq.Shuttle.Interlock()) return;
                    gAxis.MoveAbs(AXIS.SHUTTLE_X, gPos.ShuttleXLD, gVel.ShuttleXLD, gAcl.ShuttleXLD);
                    gMC.CurrMode = CurrModeID.ID_LOTEND;
                    gVis.LightCtrl.SetAllOff();
                    gMC.Lot.QtyIn = gMC.Lot.QtyMarking + gMC.Lot.QtyAlignNG;
                    gMC.Lot.EndTime = DateTime.Now;
                    gData.SaveLog($"[Unloader] LOT 완료 시작: {gMC.Lot.LotID}");
                    break;

                // LAS 로그 파일 전송 준비
                case 21:
                    try
                    {
                        if (gUse.LASLog && gUse.NeckInlineDataSend)
                        {
                            string LASLogFile = Path.Combine(gDir.LASTempLOG, $"{gMC.Lot.LotID}_LOT_TIME.csv");
                            try
                            {
                                string[] files = Directory.GetFiles(gDir.LASTempLOG, $"{gMC.Lot.LotID}_*_LOT_TIME.csv");

                                if (files.Length > 0)
                                {
                                    Array.Sort(files, (a, b) => File.GetLastWriteTime(b).CompareTo(File.GetLastWriteTime(a)));
                                    LASLogFile = files[0];
                                    if (File.Exists(LASLogFile))
                                    {
                                        string filename = Path.GetFileName(LASLogFile);
                                        gData.SaveLog($"[Unloader] LAS 전송 시작: {filename}");
                                        gFrm.Main.Invoke(gFrm.Main.SendMessage, new object[] { SendMsg.ShowTransmissionMessage, $"LAS 로그 전송 준비 중..." });

                                        gSeq.SendData.StartSendData(LASLogFile, gMC.Lot);
                                        m_bSendDataStarted = true;
                                        m_SendDataTimeout.Restart();
                                        break;
                                    }
                                }
                                gData.SaveLog($"[Unloader] LAS 로그 파일을 찾을 수 없음: {gMC.Lot.LotID}");
                            }
                            catch (Exception fileEx)
                            {
                                gData.SaveLog($"[Unloader] LAS 로그 파일 검색 중 오류 발생: {fileEx.Message}");
                            }
                        }

                        m_nStep = 30;
                        return;
                    }
                    catch (Exception ex)
                    {
                        gData.SaveLog($"[Unloader] LAS 전송 준비 중 예외 발생: {ex.Message}");
                        m_nStep = 30;
                        return;
                    }

                // SendData 시퀀스 실행
                case 22:
                    if (!m_bSendDataStarted)
                    {
                        m_nStep = 30;
                        return;
                    }

                    gSeq.SendData.Run();
                    break;

                //  전송 상태 모니터링
                case 23:
                    if (!m_bSendDataStarted)
                    {
                        m_nStep = 30;
                        return;
                    }

                    if (m_SendDataTimeout.ElapsedMilliseconds > gDelay.SendDataTimeOut)
                    {
                        gFrm.Main.Invoke(gFrm.Main.SendMessage, new object[] { SendMsg.ShowTransmissionMessage, "" });

                        // 현재 진행 상황 정보를 포함한 메시지 표시
                        int currentPercent = gSeq.SendData.ProgressPercentage;
                        string timeoutMessage = gMC.Language == eLanguage.Korean
                            ? $"LAS 로그 전송 시간이 초과되었습니다.\n현재 진행률: {currentPercent}% ({gSeq.SendData.ProcessedRows}/{gSeq.SendData.TotalRows})"
                            : $"LAS log transmission timeout.\nCurrent progress: {currentPercent}% ({gSeq.SendData.ProcessedRows}/{gSeq.SendData.TotalRows})";

                        gUtil.MsgBox(timeoutMessage, 40, TitleType.MsgChoice, FormType.Normal, BtnType.YesNo, "재시도", "취소");
                        return;
                    }

                    if (gSeq.SendData.TransmissionSuccess)
                    {
                        gData.SaveLog($"[Unloader] LAS 전송 완료: {gMC.Lot.LotID}");
                        m_bSendDataStarted = false;
                        m_nStep = 30;
                        return;
                    }

                    if (gSeq.SendData.m_nStep == 0 && !gSeq.SendData.m_bRun)
                    {
                        gFrm.Main.Invoke(gFrm.Main.SendMessage, new object[] { SendMsg.ShowTransmissionMessage, "" });
                        gUtil.MsgBox("LAS 로그 전송에 실패했습니다.", 41, TitleType.MsgChoice, FormType.Normal, BtnType.YesNo, "재시도", "취소");
                        return;
                    }
                    return;

                //********************************************
                // LOT 완료 처리
                //********************************************
                case 30:
                    gOP.SetStop();
                    LotInfo lot = new LotInfo { LotID = gMC.Lot.LotID, StartTime = gMC.Lot.StartTime };
                    Task.Run(() => { gData.MoveLASFile(lot); });
                    break;

                // LOT 결과 저장
                case 31:
                    gData.SaveLotResult();
                    gFrm.Main.AddLotCompleteInfo(gMC.Lot);
                    break;

                // LOT 완료 메시지 표시
                case 32:
                    if (gMC.Language == eLanguage.Korean)
                        gUtil.MsgBox(string.Format("- LOT END - {0} LOT ID : {1}{2}  전체 수량 : {3}  인쇄 수량 : {4}  불량 수량 : {5}",
                                     Environment.NewLine, gMC.Lot.LotID, Environment.NewLine,
                                     gMC.Lot.QtyTotal, gMC.Lot.QtyMarking, gMC.Lot.QtyNG), 2);
                    else
                        gUtil.MsgBox(string.Format("- LOT END - {0} LOT ID : {1}{2}  TOTAL : {3}  MARKING : {4}  NG : {5}",
                                     Environment.NewLine, gMC.Lot.LotID, Environment.NewLine,
                                     gMC.Lot.QtyTotal, gMC.Lot.QtyMarking, gMC.Lot.QtyNG), 2);
                    break;

                case 33:
                    gMES.SetLotProcessingCompleted(gMC.Lot);
                    gData.SaveHMErrorLOG(eHMErrorEvent.LOT_END);

                    gMC.Lot = new LotInfo();
                    gSeq.LD.SequenceReset();
                    gSeq.ULD.SequenceReset();
                    gSeq.Shuttle.SequenceReset();
                    gSeq.Laser.SequenceReset();

                    gData.SaveThreadLotInfo();
                    gData.SaveLog($"[Unloader] LOT 처리 완료");
                    m_nStep = 0;
                    return;
            }

            m_nStep++;
        }
        public bool AllDeviceEmpty()
        {
            if (!gUse.DryRun && gMC.Lot.QtyTrayIn > 0 && gSeq.Shuttle.m_Status != eStatus.LDBusy && gSt.Shuttle.On == 0)
            {
                return true;
            }
            return false;
        }
        public void SequenceReset()
        {
            m_Time = new Stopwatch();
            m_nStep = 0;
        }
        public void Home()
        {
            if (gMC.Home[3]) return;

            switch (m_nHomeStep)
            {
                case 0:
                    SequenceReset();

                    gMC.Home[3] = false;
                    gData.SaveLog("[Unloader] Initial Start");
                    break;

                case 1:
                    if (gMC.CurrMode == CurrModeID.ID_SEMIORIGIN)
                    {
                        if (Interlock()) return;
                    }

                    gIO.O_ULDTrayUp = false;

                    m_Time.Restart();
                    break;

                case 2:
                    if (gIO.I_ULDTrayUp || !gIO.I_ULDTrayDown)
                    {
                        if (m_Time.ElapsedMilliseconds < 5000) return;
                        gErr.ErrorMessage(21);
                        return;
                    }
                    break;

                case 5:
                    gVis.LightCtrl.AddLightQueue(gVis.Light_Ch[(int)eLight.MarkingTop], 0);
                    gVis.LightCtrl.AddLightQueue(gVis.Light_Ch[(int)eLight.MarkingBottom], 0);

                    m_nHomeStep = 100;
                    return;

                case 100:
                    gData.SaveLog("[Unloader] Initial Finish");
                    gFrm.Main.Invoke(gFrm.Main.SendMessage, new object[] { SendMsg.IniProgress, "" });

                    gMC.Home[3] = true;
                    m_bSemiHome = false;
                    m_nStep = 0;
                    return;
            }

            m_nHomeStep++;
        }

        public bool Interlock()
        {
            if (gAxis.GetCPos(AXIS.SHUTTLE_X) > gPos.ShuttleXMarking + 1 && Math.Abs(gAxis.GetCPos(AXIS.SHUTTLE_X) - gPos.ShuttleXULD) > 1)
            {
                gErr.ErrorMessage(17);
                return true;
            }
            return false;
        }
    }
}