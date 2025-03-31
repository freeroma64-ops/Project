using System;
using System.Diagnostics;
using System.IO;
using System.IO.Ports;
using System.Text;
using System.Windows.Forms;
using System.Threading.Tasks;

namespace Macro
{
    public enum BundleStatus { Wait, Continue, Complete }

    public sealed class InlineNeck
    {
        private static readonly Lazy<InlineNeck> instance = new Lazy<InlineNeck>(() => new InlineNeck());

        public static InlineNeck Instance => instance.Value;

        public struct Response
        {
            public string LotID;
            public int QtyTray;
            public int Res;
        }
        public bool m_bOpened = false;
        private bool isInitialized = false;
        private bool isPopupShown = false; 
        public SerialPort serial = new SerialPort();
        public Response ResponseSTART = new Response();
        public Response ResponseRECEIVE = new Response();
        public Response ResponseBUNDLE = new Response();
        private string currentLotID = null;

        private InlineNeck() { }

        public void Initialize(string port, int baudRate)
        {
            if (isInitialized) return;

            try
            {
                if (serial.IsOpen)
                {
                    m_bOpened = true;
                    gData.SaveLog($"[Inline Neck] Port {port} is already open.");
                }
                else
                {
                    PortOpen(port, baudRate);
                    m_bOpened = serial.IsOpen;
                    gData.SaveLog($"[Inline Neck] Port {port} initialized at {baudRate} baud.");
                }

                isInitialized = true;
            }
            catch (Exception ex)
            {
                isInitialized = false;
                gData.SaveLog($"[Inline Neck] Initialization failed: {ex.Message}");
            }
        }

        public bool PortOpen(string sPort, int nBaudRate = 19200)
        {
            try
            {
                if (serial.IsOpen)
                {
                    gUtil.MsgBox($"[Inline Neck] Already Open Port");
                    return false;
                }

                m_bOpened = false;
                serial.PortName = sPort;
                serial.BaudRate = nBaudRate;
                serial.Encoding = Encoding.ASCII;
                serial.Parity = Parity.None;
                serial.DataBits = 8;
                serial.StopBits = StopBits.One;
                serial.RtsEnable = true;
                serial.DtrEnable = true;

                serial.Open();

                if (serial.IsOpen)
                {
                    serial.DataReceived -= DataReceived;
                    serial.DataReceived += DataReceived;
                    m_bOpened = true;
                    return true;
                }
                else
                {
                    gData.SaveLog($"[Inline Neck] Port Open Fail");
                    return false;
                }
            }
            catch (Exception ex)
            {
                gData.SaveLog($"[Inline Neck] Port Open Fail : {ex.Message}");
                return false;
            }
        }

        public bool PortClose()
        {
            try
            {
                if (!serial.IsOpen)
                {
                    gData.SaveLog($"[Inline Neck] Port is already closed.");
                    return true;
                }

                serial.DataReceived -= DataReceived;
                serial.Close();
                gData.SaveLog($"[Inline Neck] Port closed successfully.");
            }
            catch (Exception ex)
            {
                gUtil.MsgBox($"[Inline Neck] Port Close Fail: {ex.Message}");
            }

            m_bOpened = serial.IsOpen;
            return !serial.IsOpen;
        }

        public bool SendAck(bool ack)
        {
            try
            {
                if (!serial.IsOpen) return false;

                string sWriteData = string.Empty;

                if (ack)
                    sWriteData = Convert.ToChar(2) + "ACK" + Convert.ToChar(3);
                else
                    sWriteData = Convert.ToChar(2) + "NACK" + Convert.ToChar(3);

                serial.Write(sWriteData);
                gData.SaveLog($"[Inline Neck] Send {sWriteData}");
                return true;
            }
            catch (Exception ex)
            {
                gData.SaveLog($"[Inline Neck] Send ACK Fail. {ex.Message}");
                return false;
            }
            finally
            {
            }
        }

        public bool SendReady(bool ready)
        {
            try
            {
                if (!serial.IsOpen) return false;

                string sWriteData = string.Empty;

                if (ready)
                    sWriteData = Convert.ToChar(2) + "RECEIVEREADY" + Convert.ToChar(3);
                else
                    sWriteData = Convert.ToChar(2) + "RECEIVENOT" + Convert.ToChar(3);

                serial.Write(sWriteData);
                gData.SaveLog($"[Inline Neck] Send {sWriteData}");
                return true;
            }
            catch (Exception ex)
            {
                gData.SaveLog($"[Inline Neck] Set Ready Fail. {ex.Message}");
                return false;
            }
        }

        private void DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            string sReadData = "";

            try
            {
                sReadData = serial.ReadExisting();
                string sEndstr = Convert.ToChar(3).ToString();

                while (sReadData.Substring(sReadData.Length - 1, 1) != sEndstr)
                {
                    sReadData += serial.ReadExisting();
                }

                gData.SaveLog($"[Inline Neck] Received Data {sReadData}");

                int startStx = sReadData.IndexOf((char)0x02);
                int endETX = sReadData.IndexOf((char)0x03);

                sReadData = sReadData.Substring(startStx + 1, endETX - startStx - 1);

                string[] sBuffer = sReadData.Split(',');

                if (sBuffer[0].ToUpper() == "START") //START,LOTID,TRAYCOUNT
                {
                    if (sBuffer.Length == 3)
                    {
                        ResponseSTART.LotID = sBuffer[1];
                        ResponseSTART.QtyTray = Convert.ToInt32(sBuffer[2]);
                        ResponseSTART.Res = 1;
                    }
                }
                else if (sBuffer[0].ToUpper() == "RECEIVE")
                {
                    if (!(gSeq.ULD.m_nStep >= 11 && gSeq.ULD.m_nStep <= 20) &&
                        !gIO.I_LDTray && !gIO.I_ShuttleTray && gSeq.LD.m_InlineStatus == eStatus.LDReady)
                    {
                        ResponseRECEIVE.Res = 1;
                    }
                    else
                    {
                        ResponseRECEIVE.Res = 0;
                        SendReady(false);

                        if (gUse.InlineMode && gUse.ShowReceivePopup && ShouldShowReceivePopup())
                        {
                            gFrm.Main.Invoke(new Action(() => ShowReceivePopup()));
                        }
                    }
                }
                else if (sBuffer[0].ToUpper() == "COMPLETE")
                {
                    ResponseBUNDLE.Res = 1;
                    gMC.Lot.InlineComplete = true;
                }
                else if (sBuffer[0].ToUpper() == "CONTINUE")
                {
                    ResponseBUNDLE.Res = 2;
                    gMC.Lot.InlineComplete = false;
                }
            }
            catch (Exception ex)
            {
                gData.SaveLog($"[Inline Neck] Received Fail. {ex.Message}");
            }
        }

        private void ShowReceivePopup()
        {
            try
            {
                if (gMC.Language == eLanguage.Korean)
                    gUtil.MsgBox("Neck에서 Lot 완공 되었습니다. 장비 모드를 변환하세요.", 20, TitleType.MsgChoice, FormType.Normal, BtnType.YesNo, "시작", "취소");
                else
                    gUtil.MsgBox("The lot has been completed at Neck. Please switch the equipment mode.", 20, TitleType.MsgChoice, FormType.Normal, BtnType.YesNo, "Start", "Cancel");

                gMC.IgnoreBuzzer = false;
                gSeq.Manual.OnceBuzzer(true);
                isPopupShown = true;
            }
            catch (Exception ex)
            {
                gData.SaveLog($"[Inline Neck] Popup Display Failed: {ex.Message}");
            }
        }

        private bool ShouldShowReceivePopup()
        {
            if (gMC.Window != WindowID.ID_MAIN || gMC.CurrMode != CurrModeID.ID_MANUAL)
            {
                return false;
            }
            if (IsRestrictedMode())
            {
                return false; // 제한된 모드면 종료
            }

            if (gMC.Lot.Loaded || gMC.Lot.LotID != null)
            {
                return false;
            }

            if (!gUse.InlineMode)
            {
                return false;
            }

            if (isPopupShown)
            {
                return false;
            }

            return true;
        }

        private bool IsRestrictedMode()
        {
            return gMC.CurrMode == CurrModeID.ID_AUTO ||
                   gMC.CurrMode == CurrModeID.ID_ERROR ||
                   gMC.CurrMode == CurrModeID.ID_ORIGIN ||
                   gMC.CurrMode == CurrModeID.ID_SEMIORIGIN;
        }

        public void ResetPopupState()
        {
            isPopupShown = false;
        }

        public async Task<bool> SendLASLogAsync(string filePath, LotInfo lot)
        {
            if (!File.Exists(filePath))
            {
                gData.SaveLog($"[Inline Neck] LAS 로그 파일이 존재하지 않습니다: {filePath}");
                return false;
            }

            try
            {
                string message = gMC.Language == eLanguage.Korean ? "Neck으로 LOT DATA 송신 중..." : "Sending LOT DATA to Neck...";
                gFrm.Main.Invoke(gFrm.Main.SendMessage, new object[] { SendMsg.ShowTransmissionMessage, message });

                string[] lines = await Task.Run(() => File.ReadAllLines(filePath));
                if (lines.Length <= 1)
                {
                    gData.SaveLog($"[Inline Neck] 전송할 데이터 행이 없습니다: {filePath}");
                    return false;
                }

                currentLotID = lot.LotID;
                gData.SaveLog($"[Inline Neck] 로트 {lot.LotID}의 LAS 로그 전송 시작 (총 {lines.Length - 1} 행)");

                int retryLimit = 3;
                int totalRows = lines.Length - 1;
                bool allRowsSent = true;

                for (int i = 1; i < lines.Length; i++)
                {
                    string line = lines[i].Trim();
                    if (!string.IsNullOrEmpty(line))
                    {
                        int retryCount = 0;
                        bool success = false;

                        while (retryCount < retryLimit && !success)
                        {
                            string[] fields = line.Split(',');
                            string tabSeparatedLine = string.Join("\t", fields);

                            string messageContent = $"LOTDATA,{lot.LotID},{tabSeparatedLine}";
                            string dataToSend = Convert.ToChar(2) + messageContent + Convert.ToChar(3);

                            await Task.Run(() => serial.Write(dataToSend));

                            if (await WaitForDataAckAsync(500))
                            {
                                success = true;
                                if (i % 50 == 0 || i == totalRows)
                                {
                                    gData.SaveLog($"[Inline Neck] 행 {i}/{totalRows} 송신 및 DATAACK 성공.");
                                }
                            }
                            else
                            {
                                retryCount++;
                                gData.SaveLog($"[Inline Neck] 행 {i}/{totalRows}에 대한 DATAACK 수신 실패, 재송신 시도 {retryCount}/{retryLimit}");
                                if (retryCount == retryLimit)
                                {
                                    gData.SaveLog($"[Inline Neck] 행 {i} 전송 실패, 최대 재송신 초과.");
                                    allRowsSent = false;
                                    break;
                                }
                            }
                        }

                        if (!success)
                        {
                            gData.SaveLog($"[Inline Neck] 행 {i} 전송 실패 후 중단.");
                            allRowsSent = false;
                            break;
                        }
                    }
                }

                if (allRowsSent)
                {
                    await SendLotEndAsync(lot);
                    gData.SaveLog($"[Inline Neck] 로트 {lot.LotID}의 LAS 로그 전송 완료");
                }
                else
                {
                    gData.SaveLog($"[Inline Neck] 로트 {lot.LotID} 전송 실패: 일부 데이터가 전송되지 않음.");
                }

                return allRowsSent;
            }
            catch (Exception ex)
            {
                gData.SaveLog($"[Inline Neck] LAS 로그 행 송신 오류: {ex.Message}");
                return false;
            }
            finally
            {
                gFrm.Main.Invoke(gFrm.Main.SendMessage, new object[] { SendMsg.ShowTransmissionMessage, "" });
            }
        }

        private async Task<bool> WaitForDataAckAsync(int timeoutMs)
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();

            StringBuilder responseBuffer = new StringBuilder();

            while (sw.ElapsedMilliseconds < timeoutMs)
            {
                if (serial.BytesToRead > 0)
                {
                    string response = await Task.Run(() => serial.ReadExisting());
                    responseBuffer.Append(response);

                    if (responseBuffer.ToString().Contains("DATAACK"))
                    {
                        sw.Stop();
                        return true;
                    }
                }
                await Task.Delay(10);
            }

            sw.Stop();
            return false;
        }

        private async Task SendLotEndAsync(LotInfo lot)
        {
            try
            {
                string columnSchema = "Time\tStation\tEQPID\tTact_Time(Sec)\tLotNum\tBarcode\tSensorID\tSW_VERSION\tResult\tCODE\tERROR\tTray ID\tCoordinate\tLeft\tRight\tTop\tBottom\tWidth\tHeight\tX_Master_Roi\tY_Master_Roi\tDegree\tBarcode Rotation\tBarcode Width\tBarcode Height";
                string message = $"LOTEND,{lot.LotID},{columnSchema}";
                string dataToSend = Convert.ToChar(2) + message + Convert.ToChar(3);

                gData.SaveLog($"[Inline Neck] LOTEND 송신: {message}");
                await Task.Run(() => serial.Write(dataToSend));

                if (await WaitForDataAckAsync(500))
                {
                    gData.SaveLog($"[Inline Neck] LOTEND DATAACK 수신 성공.");
                }
                else
                {
                    gData.SaveLog($"[Inline Neck] LOTEND DATAACK 수신 실패. 타임아웃 초과.");
                }
            }
            catch (Exception ex)
            {
                gData.SaveLog($"[Inline Neck] LOTEND 송신 실패: {ex.Message}");
            }
        }
    }
}