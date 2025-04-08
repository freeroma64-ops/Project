using System;
using System.Diagnostics;
using System.IO;
using System.IO.Ports;
using System.Collections.Generic;
using System.Linq;

namespace Macro
{
    public sealed class SeqSendData : ISequence, IAlwaysRunSequence
    {
        public int m_nStep { get; set; } = 0;
        public Stopwatch m_Time { get; set; } = new Stopwatch();
        public int m_nHomeStep { get; set; } = 0;
        public bool m_bSemiHome { get; set; } = false;
        public bool m_bAlwaysRunStop { get; set; }

        private string[] lines;
        public int currentRowIndex = 0;
        public int RetryCount = 0;
        private const int Retry_Limit = 3;
        public string filePath;
        private LotInfo currentLot;
        public bool TransmissionSuccess = false;
        public bool m_bRun = false;
        private int totalRows = 0;
        private int processedRows = 0;

        private int BarcodeColumnIndex = 5; // 바코드
        private int TrayIDColumnIndex = 11; // Tray ID
        private int CoordinateColumnIndex = 12; // 포켓ID

        private double averageTransferRate = 0; // 평균 전송 속도 (항목/초)
        private Stopwatch transferRateTimer = new Stopwatch();
        private Queue<double> transferRates = new Queue<double>(); // 최근 전송 속도를 저장하는 큐
        private const int MAX_TRANSFER_RATE_SAMPLES = 5; // 평균 계산에 사용할 샘플 수

        private string currentBarcode = string.Empty;
        private string currentTrayID = string.Empty;
        private string currentCoordinate = string.Empty;

        private bool resumeTransfer = false; // 전송 재개 플래그
        private int resumeFromIndex = 0; // 재개 시작 인덱스

        public int TotalRows { get { return totalRows; } private set { totalRows = value; } }
        public int ProcessedRows { get { return processedRows; } private set { processedRows = value; } }

        public int ProgressPercentage
        {
            get
            {
                if (TotalRows <= 0) return 0;
                return (int)((double)ProcessedRows / TotalRows * 100);
            }
        }

        public bool AlwaysRun(bool bStopReset = false)
        {
            if (bStopReset) m_bAlwaysRunStop = false;
            return !m_bAlwaysRunStop;
        }

        public void Run()
        {
            m_bRun = true;
        }

        public void Sequence()
        {
            if (!m_bRun) return;

            switch (m_nStep)
            {
                // 초기 검증 단계: 파일 경로와 LOT ID 검증
                case 0:
                    if (string.IsNullOrEmpty(filePath) || string.IsNullOrEmpty(currentLot.LotID))
                    {
                        gData.SaveLog("[SendData] 파일 경로나 LOT ID가 비어 있습니다.");
                        m_nStep = 200;
                        return;
                    }
                    break;

                // 파일 존재 여부 확인
                case 1:
                    if (!File.Exists(filePath))
                    {
                        gData.SaveLog($"[SendData] LAS 로그 파일 없음: {Path.GetFileName(filePath)}");
                        m_nStep = 200;
                        return;
                    }
                    gData.SaveLog($"[SendData] LOT {currentLot.LotID} 전송 시작");
                    break;

                // 파일 데이터 로드
                case 2:
                    try
                    {
                        lines = File.ReadAllLines(filePath);
                        TotalRows = lines.Length - 1; // 헤더 제외
                        ProcessedRows = 0;

                        if (TotalRows <= 0)
                        {
                            gData.SaveLog($"[SendData] 전송할 데이터 없음");
                            m_nStep = 200;
                            return;
                        }
                        break;
                    }
                    catch (Exception ex)
                    {
                        gData.SaveLog($"[SendData] 파일 읽기 실패: {ex.Message}");
                        m_nStep = 200;
                        return;
                    }

                // 컬럼 찾기
                case 3:
                    string[] headers = lines[0].Split(',');
                    BarcodeColumnIndex = -1;
                    TrayIDColumnIndex = -1;
                    CoordinateColumnIndex = -1;

                    for (int i = 0; i < headers.Length; i++)
                    {
                        if (headers[i].Trim().Equals("Barcode", StringComparison.OrdinalIgnoreCase))
                        {
                            BarcodeColumnIndex = i;
                        }
                        else if (headers[i].Trim().Equals("Tray ID", StringComparison.OrdinalIgnoreCase))
                        {
                            TrayIDColumnIndex = i;
                        }
                        else if (headers[i].Trim().Equals("Coordinate", StringComparison.OrdinalIgnoreCase))
                        {
                            CoordinateColumnIndex = i;
                        }
                    }

                    if (BarcodeColumnIndex == -1 || TrayIDColumnIndex == -1 || CoordinateColumnIndex == -1)
                    {
                        gData.SaveLog($"[SendData] 필요한 열(Barcode, Tray ID, Coordinate) 중 하나 이상이 없음");
                        m_nStep = 200;
                        return;
                    }
                    break;

                // 데이터 전송 준비 및 시작
                case 4:
                    if (resumeTransfer && resumeFromIndex > 0 && resumeFromIndex < lines.Length)
                    {
                        currentRowIndex = resumeFromIndex;
                        gData.SaveLog($"[SendData] {resumeFromIndex}행부터 바코드 데이터 전송 재개 (총 {TotalRows}개)");

                        gFrm.Main.Invoke(gFrm.Main.SendMessage, new object[] {
                            SendMsg.ShowTransmissionMessage,
                            gMC.Language == eLanguage.Korean
                            ? $"바코드 데이터 전송 재개 중...\n\n{resumeFromIndex}행부터 재시작 (총 {TotalRows}개)"
                            : $"Resuming barcode data transmission...\n\nRestarting from row {resumeFromIndex} (total {TotalRows})"
                        });
                    }
                    else
                    {
                        currentRowIndex = 1; // 헤더 다음부터 시작
                        gData.SaveLog($"[SendData] 바코드 데이터 {TotalRows}개 전송 시작");

                        gFrm.Main.Invoke(gFrm.Main.SendMessage, new object[] {
                            SendMsg.ShowTransmissionMessage,
                            gMC.Language == eLanguage.Korean
                            ? $"바코드 데이터 {TotalRows}개 전송 준비 중..."
                            : $"Preparing to transmit {TotalRows} barcode data..."
                        });
                    }

                    // 전송 속도 측정 시작
                    transferRateTimer.Restart();

                    m_nStep = 10; // 데이터 전송 단계로 건너뛰기
                    break;

                // 바코드 데이터 전송 시작 체크
                case 10:
                    if (currentRowIndex >= lines.Length)
                    {
                        gData.SaveLog($"[SendData] 모든 바코드 데이터 전송 완료 ({processedRows}/{totalRows})");
                        m_nStep = 50; // LOTEND 단계로 이동
                        return;
                    }
                    break;

                // 현재 라인 검증
                case 11:
                    string line = lines[currentRowIndex].Trim();
                    if (string.IsNullOrEmpty(line))
                    {
                        currentRowIndex++;
                        m_nStep = 10; // 다시 시작 체크로 돌아가기
                        return;
                    }
                    break;

                // 데이터 필드 검증
                case 12:
                    string[] fields = lines[currentRowIndex].Trim().Split(',');
                    if (fields.Length <= Math.Max(BarcodeColumnIndex, Math.Max(TrayIDColumnIndex, CoordinateColumnIndex)))
                    {
                        currentRowIndex++;
                        m_nStep = 10; // 다시 시작 체크로 돌아가기
                        return;
                    }
                    break;

                // 바코드, Tray ID, Coordinate 값 검증  
                case 13:
                    string[] dataFields = lines[currentRowIndex].Trim().Split(',');
                    if (dataFields.Length <= Math.Max(BarcodeColumnIndex, Math.Max(TrayIDColumnIndex, CoordinateColumnIndex)))
                    {
                        gData.SaveLog($"[SendData] 행 {currentRowIndex}의 데이터 필드 수가 부족합니다. 필요: {Math.Max(BarcodeColumnIndex, Math.Max(TrayIDColumnIndex, CoordinateColumnIndex)) + 1}, 실제: {dataFields.Length}");
                        currentRowIndex++;
                        m_nStep = 10; // 다시 시작 체크로 돌아가기
                        return;
                    }

                    string barcode = dataFields[BarcodeColumnIndex];
                    string trayID = dataFields[TrayIDColumnIndex];
                    string coordinate = dataFields[CoordinateColumnIndex];

                    if (string.IsNullOrWhiteSpace(barcode) ||
                        string.IsNullOrWhiteSpace(trayID) ||
                        string.IsNullOrWhiteSpace(coordinate))
                    {
                        string barcodeStatus = string.IsNullOrWhiteSpace(barcode) ? "비어있음" : "있음";
                        string trayIDStatus = string.IsNullOrWhiteSpace(trayID) ? "비어있음" : "있음";
                        string coordinateStatus = string.IsNullOrWhiteSpace(coordinate) ? "비어있음" : "있음";

                        gData.SaveLog($"[SendData] 행 {currentRowIndex}의 필수 데이터가 비어 있습니다: 바코드={barcodeStatus}, 트레이ID={trayIDStatus}, 좌표={coordinateStatus}");
                        currentRowIndex++;
                        m_nStep = 10; // 다시 시작 체크로 돌아가기
                        return;
                    }
                    break;

                // 데이터 전송 메시지 준비 (Barcode, Tray ID, Coordinate)
                case 14:
                    string[] sendFields = lines[currentRowIndex].Trim().Split(',');
                    string barcodeToSend = sendFields[BarcodeColumnIndex];
                    string trayIDToSend = sendFields[TrayIDColumnIndex];
                    string coordinateToSend = sendFields[CoordinateColumnIndex];

                    currentBarcode = barcodeToSend;
                    currentTrayID = trayIDToSend;
                    currentCoordinate = coordinateToSend;

                    InlineNeck.Instance.ResetDataAck();

                    if (!InlineNeck.Instance.SendLotData(currentLot.LotID, barcodeToSend, trayIDToSend, coordinateToSend))
                    {
                        gData.SaveLog("[SendData] 데이터 전송 실패");
                        InlineNeck.Instance.ResetDataAck();
                        m_nStep = 200;
                        return;
                    }

                    m_Time.Restart();
                    break;

                // 시리얼 포트 체크 및 데이터 전송
                case 15:
                    if (InlineNeck.Instance.DataAckReceived)
                    {
                        RetryCount = 0;
                        ProcessedRows++;
                        currentRowIndex++;
                        break;
                    }
                    else if (m_Time.ElapsedMilliseconds > gDelay.NeckDataAck)
                    {
                        if (InlineNeck.Instance.CheckAndRetryDataSend(currentLot.LotID,
                                                                            currentBarcode,
                                                                            currentTrayID,
                                                                            currentCoordinate))
                        {
                            return;
                        }

                        // 모든 재시도 실패
                        RetryCount++;
                        if (RetryCount < Retry_Limit)
                        {
                            if (RetryCount == 1)
                                gData.SaveLog($"[SendData] DATAACK 대기 중 (행 {currentRowIndex}, 재시도 {RetryCount}/{Retry_Limit})");

                            m_nStep = 14; // 데이터 재전송
                            return;
                        }
                        else
                        {
                            string[] currentFields = lines[currentRowIndex].Trim().Split(',');
                            string currentBarcode = currentFields[BarcodeColumnIndex];
                            gData.SaveLog($"[SendData] 재시도 한계 초과 (행 {currentRowIndex}, 바코드: {currentBarcode})");

                            gErr.ErrorMessage(99);
                            gUtil.MsgBox(gMC.ErrorCode.ToString() + " - " + gMC.ErrorName[gMC.ErrorCode],
                                          30, TitleType.MsgChoice, FormType.Normal, BtnType.YesNo, "재시도", "취소");
                            m_nStep = 14; // 재시도
                            return;
                        }
                    }
                    break;

                case 16:
                    break;

                // 진행률 업데이트
                case 17:
                    if (transferRateTimer.ElapsedMilliseconds > 0)
                    {
                        double currentRate = 1000.0 / transferRateTimer.ElapsedMilliseconds;
                        transferRateTimer.Restart();

                        // 전송 속도 큐에 추가
                        transferRates.Enqueue(currentRate);
                        if (transferRates.Count > MAX_TRANSFER_RATE_SAMPLES)
                            transferRates.Dequeue();

                        // 평균 전송 속도 계산
                        averageTransferRate = transferRates.Count > 0 ? transferRates.Average() : 0;
                    }

                    // 남은 시간 계산 (초)
                    int remainingItems = TotalRows - ProcessedRows;
                    int estimatedSecondsRemaining = averageTransferRate > 0 ? (int)(remainingItems / averageTransferRate) : 0;

                    int percent = ProgressPercentage;

                    // 로그에 정보 기록
                    if (ProcessedRows % (Math.Max(TotalRows / 10, 1)) == 0 || ProcessedRows == TotalRows)
                    {
                        gData.SaveLog($"[SendData] 진행률: {percent}% ({ProcessedRows}/{TotalRows}), " +
                            $"속도: {averageTransferRate:F1} 항목/초, 남은 시간: 약 {estimatedSecondsRemaining}초");

                        // 사용자 화면에 남은 시간 정보도 표시
                        string remainingTimeText = "";
                        if (estimatedSecondsRemaining > 60)
                            remainingTimeText = $"약 {estimatedSecondsRemaining / 60}분 {estimatedSecondsRemaining % 60}초";
                        else
                            remainingTimeText = $"약 {estimatedSecondsRemaining}초";

                        // 전송 중일 때만 화면 업데이트 
                        if (m_bRun && !TransmissionSuccess)
                        {
                            gFrm.Main.Invoke(gFrm.Main.SendMessage, new object[] {
                            SendMsg.ShowTransmissionMessage,
                            gMC.Language == eLanguage.Korean
                            ? $"바코드 데이터 전송 중...\n\n진행률: {percent}% ({ProcessedRows}/{TotalRows})\n전송 속도: {averageTransferRate:F1} 항목/초\n남은 시간: {remainingTimeText}"
                            : $"Transmitting barcode data...\n\nProgress: {percent}% ({ProcessedRows}/{TotalRows})\nTransfer rate: {averageTransferRate:F1} items/sec\nTime remaining: {remainingTimeText}"
                        });
                        }
                    }
                    m_nStep = 10; // 다음 데이터로 진행
                    break;

                // LOTEND 메시지 전송
                case 50:
                    InlineNeck.Instance.ResetLotEndAck();
                    if (!InlineNeck.Instance.SendLotEnd(currentLot.LotID))
                    {
                        gData.SaveLog("[SendData] LOTEND 전송 실패");
                        m_nStep = 201;
                        return;
                    }

                    m_Time.Restart();
                    break;

                // LOTEND 응답 대기
                case 51:
                    if (InlineNeck.Instance.LotEndAckReceived)
                    {
                        gData.SaveLog($"[SendData] LOTEND 응답 수신");
                        InlineNeck.Instance.ResetLotEndAck();
                        m_nStep = 100;
                        return;
                    }
                    else if (m_Time.ElapsedMilliseconds > gDelay.NeckDataAck)
                    {
                        gData.SaveLog($"[SendData] LOTEND 응답 타임아웃");
                        gErr.ErrorMessage(100);
                        gUtil.MsgBox(gMC.ErrorCode.ToString() + " - " + gMC.ErrorName[gMC.ErrorCode], 31, TitleType.MsgChoice, FormType.Normal, BtnType.YesNo, "재시도", "취소");
                        m_nStep = 50;
                        return;
                    }
                    break;

                // 데이터 전송 완료 처리
                case 100:
                    TransmissionSuccess = true;
                    SequenceReset();
                    break;

                // 일반 오류 처리 및 리셋
                case 200:
                    gData.SaveLog($"[SendData] LOT {currentLot.LotID} 데이터 전송 실패");
                    SequenceReset();
                    break;

                // LOTEND 오류 처리 및 리셋
                case 201:
                    gData.SaveLog($"[SendData] LOT {currentLot.LotID} LOTEND 전송 실패");
                    SequenceReset();
                    break;
            }
            m_nStep++;
        }


        public void StartSendData(string filePath, LotInfo lot, bool resume = false, int resumeIndex = 0)
        {
            this.filePath = filePath;
            this.currentLot = lot;
            m_nStep = 0;
            TransmissionSuccess = false;

            this.resumeTransfer = resume;
            this.resumeFromIndex = resumeIndex;

            transferRateTimer = new Stopwatch();
            transferRates.Clear();
        }

        public void SequenceReset()
        {
            m_nStep = 0;
            m_Time.Reset();
            currentRowIndex = 0;
            RetryCount = 0;
            ProcessedRows = 0;
            TotalRows = 0;
            TransmissionSuccess = false;
            m_bRun = false;
            resumeTransfer = false;
            resumeFromIndex = 0;
            transferRates.Clear();
        }

        public void Home() { }
        public bool Interlock() => false;
    }
}