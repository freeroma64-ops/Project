using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace Macro
{
    public sealed class SeqManual : IManualSequence
    {
        public bool m_bOnceBuzzer;
        public int m_OnceBuzzerStep;
        Stopwatch m_TimeOne = new Stopwatch();

        public bool m_bAutoLevelDown;
        public int m_nAutoLevelDownStep;
        Stopwatch m_nAutoLevelDownTime = new Stopwatch();

        public int m_nAutoDoorInterlockStep;
        Stopwatch m_nAutoDoorInterlockTime = new Stopwatch();
        public string m_sAutoDoorInterlockTime;

        public bool m_bLDTest;
        public int m_nLDTestStep;

        public bool m_bULDTest;
        public int m_nULDTestStep;

        public bool m_bMarkingTest;
        public int m_nMarkingTestStep;
        public bool m_bMarkingTestUseTrayBarcode;
        public bool m_bMarkingTestUseTopVision;
        public bool m_bMarkingTestUseVisionAlign;
        public bool m_bMarkingTestUseLaser;
        public bool m_bMarkingTestUseVisionDecode;
        public bool m_bMarkingTestUseLotMarkingData;
        public string m_sMarkingTestMap;

        public bool m_bNeckLotDataSend;
        public int m_nNeckLotDataSendStep;
        Stopwatch m_nNeckLotDataSendTime = new Stopwatch();
        public int m_nNeckLotDataSendTrayCount;
        public int m_nNeckLotDataSendUnitCount;

        public int TotalRows = 0;
        public int ProcessedRows = 0;
        public int RetryCount = 0;
        private const int RETRY_LIMIT = 3;
        private const int MAX_TRANSFER_RATE_SAMPLES = 5;

        public bool m_bKeyenceMarking;
        public int m_nKeyenceMarkingStep;
        Stopwatch m_KeyenceMarkingTimer = new Stopwatch();
        XYT m_KeyenceOffset = new XYT();

        public double averageTransferRate = 0;
        public Stopwatch transferRateTimer = new Stopwatch();
        public Queue<double> transferRates = new Queue<double>();
        
        public void Process()
        {
            OnceBuzzer();
            AutoLevelDown();
            AutoDoorInterlock();
            NeckLotDataSend();
            KeyenceMarking();

            if (gMC.CurrMode != CurrModeID.ID_TEST) return;

            if (gManu.LDTest)
            {
                LDTest();
            }
            else if (gManu.ULDTest)
            {
                ULDTest();
            }
            else if (gManu.MarkingTest)
            {
                MarkingTest();
            }
        }

        public void MarkingTest(bool bRun, bool bUseTrayBarcode, bool bUseTopVision, bool bUseVisionAlign, bool bUseLaser, bool bUseVisionDecode, bool bUseLotMarkingData, string sMap)
        {
            if (bRun)
            {
                m_nMarkingTestStep = 0;
                m_bMarkingTestUseTrayBarcode = bUseTrayBarcode;
                m_bMarkingTestUseTopVision = bUseTopVision;
                m_bMarkingTestUseVisionAlign = bUseVisionAlign;
                m_bMarkingTestUseLaser = bUseLaser;
                m_bMarkingTestUseVisionDecode = bUseVisionDecode;
                m_bMarkingTestUseLotMarkingData = bUseLotMarkingData;
                m_sMarkingTestMap = sMap;
                gManu.MarkingTest = true;
            }
        }

        public void MarkingTest()
        {
            if (!gManu.MarkingTest) return;

            switch (m_nMarkingTestStep)
            {
                case 0:
                    gData.SaveLog(string.Format("[Manual] MarkingTest Start"));

                    gSeq.LD.SequenceReset();
                    gSeq.Shuttle.SequenceReset();
                    gSeq.ULD.SequenceReset();
                    break;

                case 1:
                    m_bMarkingTest = true;
                    break;

                case 2:
                    if (m_bMarkingTest)
                    {
                        gSeq.LD.Sequence();
                        gSeq.Laser.Sequence();
                        gSeq.Shuttle.Sequence();
                        gSeq.ULD.Sequence();
                        return;
                    }
                    break;

                case 3:
                    gSt.Shuttle = new TrayInfo();
                    gFrm.Teach.m_sTrayMap = m_sMarkingTestMap;

                    gSeq.LD.SequenceReset();
                    gSeq.Shuttle.SequenceReset();
                    gSeq.ULD.SequenceReset();

                    gData.SaveThreadDeviceInfo();
                    gFrm.Main.UpdateViewStrip();
                    break;

                case 10:
                    gData.SaveLog("[Manual] MarkingTest Finish");
                    gManu.MarkingTest = false;
                    gOP.SetStop();
                    return;
            }

            m_nMarkingTestStep++;
        }
        public void LDTest(bool bRun)
        {
            if (bRun)
            {
                m_nLDTestStep = 0;
                m_bLDTest = false;
                gManu.LDTest = true;

            }
        }

        public void LDTest()
        {
            switch (m_nLDTestStep)
            {
                case 0:
                    gData.SaveLog(string.Format("[Manual] Loader Test Start"));

                    gSeq.LD.SequenceReset();
                    gSeq.Shuttle.SequenceReset();

                    m_bLDTest = true;
                    break;

                case 1:
                    if (m_bLDTest)
                    {
                        gSeq.LD.Sequence();
                        gSeq.Shuttle.Sequence();
                        return;
                    }
                    break;

                case 10:
                    gData.SaveLog(string.Format("[Manual] Loader  Test Finish"));

                    gSt.Shuttle = new TrayInfo();
                    gSeq.LD.SequenceReset();
                    gSeq.Shuttle.SequenceReset();
                    gData.SaveThreadDeviceInfo();

                    gManu.LDTest = false;
                    gOP.SetStop();
                    return;
            }
            m_nLDTestStep++;
        }
        public void ULDTest(bool bRun)
        {
            if (bRun)
            {
                m_nULDTestStep = 0;
                m_bULDTest = false;
                gManu.ULDTest = true;
            }
        }

        public void ULDTest()
        {
            switch (m_nULDTestStep)
            {
                case 0:
                    gData.SaveLog(string.Format("[Manual] Loader Test Start"));

                    gSeq.ULD.SequenceReset();
                    gSeq.Shuttle.SequenceReset();

                    gSeq.Shuttle.m_nStep = 50;
                    m_bULDTest = true;
                    break;

                case 1:
                    if (m_bULDTest)
                    {
                        gSeq.ULD.Sequence();
                        gSeq.Shuttle.Sequence();
                        return;
                    }
                    break;

                case 10:
                    gData.SaveLog(string.Format("[Manual] Loader  Test Finish"));

                    gSt.Shuttle = new TrayInfo();
                    gSeq.ULD.SequenceReset();
                    gSeq.Shuttle.SequenceReset();
                    gData.SaveThreadDeviceInfo();

                    gManu.ULDTest = false;
                    gOP.SetStop();
                    return;
            }
            m_nULDTestStep++;
        }

        public void OnceBuzzer(bool bRun)
        {
            if (bRun)
            {
                gMC.IgnoreBuzzer = false;
                m_bOnceBuzzer = true;
                m_OnceBuzzerStep = 0;
            }
        }
        public void OnceBuzzer()
        {
            if (!m_bOnceBuzzer) return;

            switch (m_OnceBuzzerStep)
            {
                case 1:
                    gIO.O_TowerBuzzer = true;
                    m_TimeOne.Restart();
                    break;

                case 2:
                    if (m_TimeOne.ElapsedMilliseconds < 500) return;

                    gIO.O_TowerBuzzer = false;

                    gMC.IgnoreBuzzer = false;
                    m_bOnceBuzzer = false;
                    m_OnceBuzzerStep = 0;
                    return;
            }
            m_OnceBuzzerStep++;
        }

        public void AutoLevelDown(bool nRun)
        {
            if (nRun)
            {
                m_bAutoLevelDown = true;
                m_nAutoLevelDownStep = 0;
            }
        }

        public void AutoLevelDown()
        {
            if (!m_bAutoLevelDown) return;

            switch (m_nAutoLevelDownStep)
            {
                case 0:
                    if (gDelay.AutoLvlDown == 0 || gMC.Window != WindowID.ID_MAIN || gMC.WorkLevel == 0)
                    {
                        return;
                    }

                    m_nAutoLevelDownTime.Restart();
                    break;

                case 1:
                    if (gDelay.AutoLvlDown == 0 || gMC.WorkLevel == 0)
                    {
                        m_nAutoLevelDownStep = 0;
                        return;
                    }

                    if (m_nAutoLevelDownTime.ElapsedMilliseconds < gDelay.AutoLvlDown * 60000) return;

                    gFrm.Main.Invoke(gFrm.Main.SendMessage, new object[] { SendMsg.UpdateDisplay, "" });
                    gMC.WorkLevel = 0;
                    gData.SaveLog(string.Format("---   Auto Level Down On   ---      Set Time  :  {0}", gDelay.AutoLvlDown));
                    m_bAutoLevelDown = false;
                    m_nAutoLevelDownStep = 0;
                    return;
            }
            m_nAutoLevelDownStep++;
        }

        public void AutoDoorInterlock()
        {
            switch (m_nAutoDoorInterlockStep)
            {
                case 0:
                    if (gUse.Door || gDelay.AutoEnableDoor == 0) return;

                    m_nAutoDoorInterlockTime.Restart();
                    break;

                case 1:
                    if (gUse.Door || gDelay.AutoEnableDoor == 0)
                    {
                        m_nAutoDoorInterlockStep = 0;
                        return;
                    }

                    try
                    {
                        long nTime = m_nAutoDoorInterlockTime.ElapsedMilliseconds;
                        m_sAutoDoorInterlockTime = $"{(nTime / 1000 % 3600) / 60:D2}:{(nTime / 1000 % 3600) % 60:D2}";
                    }
                    catch
                    {

                    }

                    if (m_nAutoDoorInterlockTime.ElapsedMilliseconds < gDelay.AutoEnableDoor * 60000) return;

                    gUse.Door = true;

                    if (gUse.LASDoorLog)
                        gData.SaveLASDoorLOG(1);

                    gData.SaveHMErrorLOG(eHMErrorEvent.DOOR_LOCK);
                    gData.SaveLog(string.Format("---   Auto Door Interlock On   ---      Set Time  :  {0}", gDelay.AutoEnableDoor));
                    m_nAutoDoorInterlockStep = 0;
                    return;
            }

            m_nAutoDoorInterlockStep++;
        }

        public void NeckLotDataSend()
        {
            if (!m_bNeckLotDataSend) return;

            switch (m_nNeckLotDataSendStep)
            {
                // 전송 시작 검증
                case 0:
                    if (TotalRows == 0)
                    {
                        gData.SaveLog("[Manual] No data to transfer.");
                        EndDataTransfer();
                        return;
                    }

                    UpdateProgressDisplay(true);
                    break;

                // 데이터 전송
                case 1:
                    // 전송 완료 체크
                    if (ProcessedRows >= TotalRows)
                    {
                        gData.SaveLog($"[Manual] All data transfer completed ({ProcessedRows}/{TotalRows})");
                        m_nNeckLotDataSendStep = 5; // LOTEND 단계로
                        return;
                    }

                    if (m_nNeckLotDataSendTrayCount >= gMC.Lot.Tray.Count && m_nNeckLotDataSendUnitCount >= gDevice.XTray * gDevice.YTray - 1)
                    {
                        gData.SaveLog($"[Manual] Data mismatch detected ({ProcessedRows}/{TotalRows})");
                        m_nNeckLotDataSendStep = 5;
                        return;
                    }

                    // 트레이 내 유닛 인덱스 체크
                    if (m_nNeckLotDataSendUnitCount >= gDevice.XTray * gDevice.YTray)
                    {
                        m_nNeckLotDataSendUnitCount = 0;
                        m_nNeckLotDataSendTrayCount++;
                        return;
                    }

                    // 현재 유닛 데이터 가져오기
                    UnitInfo Module = gMC.Lot.Tray[m_nNeckLotDataSendTrayCount].Unit[m_nNeckLotDataSendUnitCount];

                    // 빈 유닛은 건너뛰기
                    if (Module.On == 0)
                    {
                        m_nNeckLotDataSendUnitCount++;
                        return;
                    }

                    // 좌표 계산 및 데이터 전송
                    string lotID = gMC.Lot.LotID;
                    string trayID = gMC.Lot.Tray[m_nNeckLotDataSendTrayCount].TrayID;
                    string barcode = Module.Barcode;
                    int nX = (int)Math.Truncate((Module.PocketID - 1) / gDevice.YTray) + 1;
                    int nY = (int)((Module.PocketID - 1) % gDevice.YTray) + 1;
                    string sCoordinate = $"{nX:D2}_{nY:D2}";

                    InlineNeck.Instance.ResetDataAck();

                    if (!InlineNeck.Instance.SendLotData(lotID, barcode, trayID, sCoordinate))
                    {
                        m_nNeckLotDataSendStep = 8; // 전송 실패
                        return;
                    }

                    m_nNeckLotDataSendTime.Restart();
                    break;

                // 응답 대기
                case 2:
                    if (InlineNeck.Instance.DataAckReceived)
                    {
                        RetryCount = 0;
                        ProcessedRows++;

                        UpdateTransferRate();

                        bool shouldUpdate = false;
                        int updateInterval = TotalRows <= 20 ? 1 : Math.Max(TotalRows / 20, 10);
                        shouldUpdate = (ProcessedRows % updateInterval == 0) || (ProcessedRows == TotalRows);

                        if (ProcessedRows <= 3) shouldUpdate = true;

                        if (shouldUpdate)
                        {
                            UpdateProgressDisplay(false);
                        }

                        m_nNeckLotDataSendUnitCount++;
                        m_nNeckLotDataSendStep = 1;
                        return;
                    }
                    else if (m_nNeckLotDataSendTime.ElapsedMilliseconds > gDelay.NeckDataAck)
                    {
                        // 타임아웃 - 재시도
                        RetryCount++;
                        if (RetryCount < RETRY_LIMIT)
                        {
                            m_nNeckLotDataSendStep = 1; // 재시도
                            return;
                        }
                        else
                        {
                            // 재시도 초과
                            gErr.ErrorMessage(99);
                            gUtil.MsgBox(gMC.ErrorCode.ToString() + " - " + gMC.ErrorName[gMC.ErrorCode],
                                    30, TitleType.MsgChoice, FormType.Normal, BtnType.YesNo, "재시도", "취소");
                            m_nNeckLotDataSendStep--;
                            return;
                        }
                    }
                    return;

                // LOTEND 전송
                case 5:
                    RetryCount = 0;

                    InlineNeck.Instance.ResetLotEndAck();
                    if (!InlineNeck.Instance.SendLotEnd(gMC.Lot.LotID))
                    {
                        m_nNeckLotDataSendStep = 9; // LOTEND 실패
                        return;
                    }

                    m_nNeckLotDataSendTime.Restart();
                    break;

                // LOTEND 응답 대기
                case 6:
                    if (InlineNeck.Instance.LotEndAckReceived)
                    {
                        m_nNeckLotDataSendStep = 7; // 성공 단계로
                        return;
                    }
                    else if (m_nNeckLotDataSendTime.ElapsedMilliseconds > gDelay.NeckDataAck)
                    {
                        gErr.ErrorMessage(99);
                        gUtil.MsgBox(gMC.ErrorCode.ToString() + " - " + gMC.ErrorName[gMC.ErrorCode],
                                31, TitleType.MsgChoice, FormType.Normal, BtnType.YesNo, "재시도", "취소");
                        m_nNeckLotDataSendStep--;
                        return;
                    }
                    break;

                // 전송 성공 - LOT 완료 처리
                case 7:
                    EndDataTransfer();
                    gData.SaveLog("[Manual] Barcode data transfer completed successfully");
                    return;

                // 데이터 전송 실패
                case 8:
                    EndDataTransfer();
                    gData.SaveLog("[Manual] Barcode data transfer failed");
                    return;

                // LOTEND 전송 실패
                case 9:
                    EndDataTransfer();
                    gData.SaveLog("[Manual] LOTEND transmission failed");
                    return;
            }

            m_nNeckLotDataSendStep++;
        }

        // 전송 속도 업데이트
        private void UpdateTransferRate()
        {
            if (transferRateTimer.ElapsedMilliseconds > 0)
            {
                double currentRate = 1000.0 / transferRateTimer.ElapsedMilliseconds;
                transferRateTimer.Restart();

                if (currentRate > 0 && currentRate < 100)
                {
                    transferRates.Enqueue(currentRate);
                    if (transferRates.Count > MAX_TRANSFER_RATE_SAMPLES)
                        transferRates.Dequeue();
                }

                averageTransferRate = transferRates.Count > 0 ? transferRates.Average() : 0;
            }
        }

        private void UpdateProgressDisplay(bool isFirstUpdate = false)
        {
            int percent = (int)((double)ProcessedRows / TotalRows * 100);
            int remainingItems = TotalRows - ProcessedRows;

            // 남은 시간 계산
            int estimatedSecondsRemaining = 0;
            if (!isFirstUpdate && averageTransferRate > 0.1)
            {
                estimatedSecondsRemaining = (int)(remainingItems / averageTransferRate);
            }
            else if (!isFirstUpdate && ProcessedRows > 10 && transferRateTimer.ElapsedMilliseconds > 0)
            {
                double elapsedTotalSeconds = transferRateTimer.ElapsedMilliseconds / 1000.0;
                double secondsPerItem = elapsedTotalSeconds / ProcessedRows;
                estimatedSecondsRemaining = (int)(secondsPerItem * remainingItems);
            }

            // 남은 시간 텍스트 생성
            string remainingTimeText = "";
            if (estimatedSecondsRemaining > 3600)
                remainingTimeText = gMC.Language == eLanguage.Korean
                    ? $"약 {estimatedSecondsRemaining / 3600}시간 {(estimatedSecondsRemaining % 3600) / 60}분"
                    : $"about {estimatedSecondsRemaining / 3600}h {(estimatedSecondsRemaining % 3600) / 60}m";
            else if (estimatedSecondsRemaining > 60)
                remainingTimeText = gMC.Language == eLanguage.Korean
                    ? $"약 {estimatedSecondsRemaining / 60}분 {estimatedSecondsRemaining % 60}초"
                    : $"about {estimatedSecondsRemaining / 60}m {estimatedSecondsRemaining % 60}s";
            else if (estimatedSecondsRemaining > 0)
                remainingTimeText = gMC.Language == eLanguage.Korean
                    ? $"약 {estimatedSecondsRemaining}초"
                    : $"about {estimatedSecondsRemaining}s";
            else
                remainingTimeText = gMC.Language == eLanguage.Korean ? "계산 중..." : "calculating...";

            // UI 업데이트
            string message;

            if (isFirstUpdate)
            {
                // 첫 업데이트는 전송 시작 메시지
                message = gMC.Language == eLanguage.Korean
                    ? $"바코드 데이터 전송 중...\n\n총 {TotalRows}개 항목 전송 준비 완료"
                    : $"Transmitting barcode data...\n\nReady to transfer {TotalRows} items";
            }
            else
            {
                // 진행 상황 메시지
                message = gMC.Language == eLanguage.Korean
                    ? $"바코드 데이터 전송 중...\n\n진행률: {percent}% ({ProcessedRows}/{TotalRows})\n전송 속도: {averageTransferRate:F1} 항목/초\n남은 시간: {remainingTimeText}"
                    : $"Transmitting barcode data...\n\nProgress: {percent}% ({ProcessedRows}/{TotalRows})\nTransfer rate: {averageTransferRate:F1} items/sec\nTime remaining: {remainingTimeText}";
            }

            gFrm.Main.Invoke(gFrm.Main.SendMessage, new object[] { SendMsg.ShowTransmissionMessage, message });
        }

        // 데이터 전송 종료
        public void EndDataTransfer()
        {
            transferRateTimer.Stop();
            transferRates.Clear();
            gFrm.Main.Invoke(gFrm.Main.SendMessage, new object[] { SendMsg.ShowTransmissionMessage, "" });
            m_bNeckLotDataSend = false;
            m_nNeckLotDataSendStep = 0;
        }

        public void StartNeckLotDataSend(bool start)
        {
            if (start)
            {
                gData.SaveLog($"[Manual] Starting LOT {gMC.Lot.LotID} transfer preparation");
                
                m_nNeckLotDataSendStep = 0;
                m_nNeckLotDataSendTrayCount = 0;
                m_nNeckLotDataSendUnitCount = 0;
                ProcessedRows = 0;
                RetryCount = 0;
                
                transferRateTimer = new Stopwatch();
                transferRates.Clear();
                transferRateTimer.Start();

                TotalRows = 0;
                if (gMC.Lot.Tray != null && gMC.Lot.Tray.Count > 0)
                {
                    foreach (var tray in gMC.Lot.Tray)
                    {
                        if (tray.Unit != null)
                        {
                            foreach (var unit in tray.Unit)
                            {
                                if (unit.On > 0)
                                {
                                    TotalRows++;
                                }
                            }
                        }
                    }
                }

                int expectedMinRows = Math.Max(1, (int)(gMC.Lot.Tray.Count * gDevice.XTray * gDevice.YTray / 2));
                if (TotalRows < expectedMinRows)
                {
                    gData.SaveLog($"[Warning] TotalRows is less than expected: {TotalRows} < {expectedMinRows}");
                }

                if (!InlineNeck.Instance.m_bOpened || !InlineNeck.Instance.serial.IsOpen)
                {
                    gUtil.MsgBox(gMC.Language == eLanguage.Korean 
                        ? "Neck 통신 연결이 되어있지 않습니다." 
                        : "Neck communication is not connected.", 
                        0, TitleType.MsgCaution, FormType.Normal, BtnType.OkOnly);
                    
                    gData.SaveLog("[Error] Neck communication connection failed - Transfer canceled");
                    m_bNeckLotDataSend = false;
                    return;
                }
                
                if (TotalRows == 0)
                {
                    gData.SaveLog("[Warning] No data to transfer - Transfer canceled");
                    m_bNeckLotDataSend = false;
                    return;
                }
                
                m_bNeckLotDataSend = true;
                gData.SaveLog($"[Manual] NeckLotDataSend initialization completed: Number of data to transfer={TotalRows}");
            }
            else
            {
                if (m_bNeckLotDataSend)
                {
                    m_bNeckLotDataSend = false;
                    gData.SaveLog("[Manual] NeckLotDataSend termination requested");
                }
            }
        }

        public void KeyenceMarking(bool bRun, XYT xytOffset = new XYT())
        {
            if (bRun)
            {
                m_KeyenceOffset = xytOffset;
                m_bKeyenceMarking = true;
                m_nKeyenceMarkingStep = 0;
                m_KeyenceMarkingTimer.Restart();
            }
            else
            {
                m_bKeyenceMarking = false;
                m_nKeyenceMarkingStep = 0;
            }
        }

        public void KeyenceMarking()
        {
            if (!m_bKeyenceMarking) return;

            switch (m_nKeyenceMarkingStep)
            {
                case 0:
                    string sLength = string.Format("D{0}", gDevice.LaserTextLength - 11);
                    string sMarkingData = "MARKINGTEST" + DateTime.Now.ToString("HHmmss");

                    gMC.Laser.m_Status = LaserResponse.WAIT;
                    gMC.Laser.SendData(LaserCommand.CharacterString, string.Format("{0},{1},{2}", gDevice.LaserRecipe, gDevice.LaserBarcodeSelect, sMarkingData));
                    m_KeyenceMarkingTimer.Restart();
                    break;

                case 1:
                    if (gMC.Laser.m_Status == LaserResponse.WAIT)
                    {
                        if (m_KeyenceMarkingTimer.ElapsedMilliseconds < gDelay.Laser) return;
                        gErr.ErrorMessage(45);
                        m_bKeyenceMarking = false;
                        m_nKeyenceMarkingStep = 0;
                        return;
                    }
                    else if (gMC.Laser.m_Status != LaserResponse.OK)
                    {
                        gErr.ErrorMessage(45);
                        m_bKeyenceMarking = false;
                        m_nKeyenceMarkingStep = 0;
                        return;
                    }
                    break;

                case 2:
                    gMC.Laser.m_Status = LaserResponse.WAIT;
                    string sAlignData = string.Format("{0:F3},{1:F3},{2:F3},{3}", m_KeyenceOffset.X, m_KeyenceOffset.Y, m_KeyenceOffset.T, 1);
                    gMC.Laser.SendData(LaserCommand.GroupOffset, string.Format($"{gDevice.LaserRecipe},{gDevice.LaserBarcodeSelect},{sAlignData}"));
                    m_KeyenceMarkingTimer.Restart();
                    break;

                case 3:
                    if (gMC.Laser.m_Status == LaserResponse.WAIT)
                    {
                        if (m_KeyenceMarkingTimer.ElapsedMilliseconds < gDelay.Laser) return;
                        gErr.ErrorMessage(45);
                        m_bKeyenceMarking = false;
                        m_nKeyenceMarkingStep = 0;
                        return;
                    }
                    else if (gMC.Laser.m_Status != LaserResponse.OK)
                    {
                        gErr.ErrorMessage(45);
                        m_bKeyenceMarking = false;
                        m_nKeyenceMarkingStep = 0;
                        return;
                    }
                    break;

                case 4:
                    gMC.Laser.m_Status = LaserResponse.WAIT;
                    gMC.Laser.SendData(LaserCommand.StartMarking);
                    m_KeyenceMarkingTimer.Restart();
                    break;

                case 5:
                    if (gMC.Laser.m_Status == LaserResponse.WAIT)
                    {
                        if (m_KeyenceMarkingTimer.ElapsedMilliseconds < gDelay.Laser) return;
                        gErr.ErrorMessage(46);
                        m_bKeyenceMarking = false;
                        m_nKeyenceMarkingStep = 0;
                        return;
                    }
                    else if (gMC.Laser.m_Status != LaserResponse.OK)
                    {
                        gErr.ErrorMessage(46);
                        m_bKeyenceMarking = false;
                        m_nKeyenceMarkingStep = 0;
                        return;
                    }

                    m_bKeyenceMarking = false;
                    m_nKeyenceMarkingStep = 0;
                    return;
            }
            m_nKeyenceMarkingStep++;
        }

    }
}
