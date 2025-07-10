using System;
using System.Diagnostics;
using System.IO.Ports;
using System.Text;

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
        public bool DataAckReceived { get; private set; } = false;
        public bool LotEndAckReceived { get; private set; } = false;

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

                if (!string.IsNullOrEmpty(gMC.Lot.InlineLotID))
                {
                    ResponseSTART.LotID = gMC.Lot.InlineLotID;
                    ResponseSTART.QtyTray = gMC.Lot.InlineQtyTray;
                    ResponseSTART.Res = 1;
                    gData.SaveLog($"[Inline Neck] Restored START data: LotID={gMC.Lot.InlineLotID}, QtyTray={gMC.Lot.InlineQtyTray}");

                    if (gMC.Lot.InlineBundleStatus == BundleStatus.Complete)
                    {
                        ResponseBUNDLE.Res = 1;
                        gData.SaveLog($"[Inline Neck] Restored COMPLETE status");
                    }
                    else if (gMC.Lot.InlineBundleStatus == BundleStatus.Continue)
                    {
                        ResponseBUNDLE.Res = 2;
                        gData.SaveLog($"[Inline Neck] Restored CONTINUE status");
                    }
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
                        string newLotID = sBuffer[1];
                        
                        // LOT 섞임 방지: 현재 작업 중인 LOT와 다른 LOT이면 거부
                        if (gMC.Lot.Loaded && !string.IsNullOrEmpty(gMC.Lot.LotID) && 
                            gMC.Lot.LotID != newLotID && 
                            (gSeq.ULD.m_nStep >= 11 && gSeq.ULD.m_nStep <= 31))
                        {
                            ResponseSTART.Res = 0;
                            gData.SaveLog($"[InlineNeck] Ignored START: Different LOT detected. Current: {gMC.Lot.LotID}, New: {newLotID}");
                            return;
                        }
                        
                        ResponseSTART.LotID = newLotID;
                        ResponseSTART.QtyTray = Convert.ToInt32(sBuffer[2]);
                        ResponseSTART.Res = 1;

                        gMC.Lot.InlineLotID = newLotID;
                        gMC.Lot.InlineQtyTray = Convert.ToInt32(sBuffer[2]);

                        // 동일 LOT의 새로운 번들 시작 시 InlineComplete 상태 리셋
                        if (gMC.Lot.InlineComplete && gMC.Lot.Loaded && 
                            !string.IsNullOrEmpty(gMC.Lot.LotID) && gMC.Lot.LotID == newLotID)
                        {
                            gMC.Lot.InlineComplete = false;
                            gMC.Lot.InlineBundleStatus = BundleStatus.Wait;
                            gData.SaveLog($"[InlineNeck] Same LOT new bundle started: InlineComplete reset for LOT {newLotID}");
                        }

                        gData.SaveThreadLotInfo();
                    }
                }
                else if (sBuffer[0].ToUpper() == "RECEIVE")
                {
                    bool canReceive = false;
                    
                    // 기본 조건: 언로더 미동작, 트레이 없음, 로더 준비 상태
                    bool basicConditions = !(gSeq.ULD.m_nStep >= 11 && gSeq.ULD.m_nStep <= 31) &&
                                         !gIO.I_LDTray && !gIO.I_ShuttleTray;
                    
                    if (basicConditions)
                    {
                        // 케이스 1: 로더가 준비 상태 (첫 LOT 또는 완전 초기화 상태)
                        if (gSeq.LD.m_InlineStatus == eStatus.LDReady)
                        {
                            canReceive = true;
                        }
                        // 케이스 2: 번들 완료 상태이면서 실제 LOT도 완료된 경우
                        else if (gMC.Lot.InlineComplete && 
                                gMC.Lot.LotStarted && 
                                gMC.Lot.QtyMarking >= gMC.Lot.QtyTotal)
                        {
                            canReceive = true;
                            gData.SaveLog($"[InlineNeck] RECEIVE accepted: LOT fully completed. QtyMarking: {gMC.Lot.QtyMarking}, QtyTotal: {gMC.Lot.QtyTotal}");
                        }
                        // 케이스 3: 번들 완료이지만 LOT 미완료 - 동일 LOT 연속 번들인 경우만 허용
                        else if (gMC.Lot.InlineComplete && 
                                gMC.Lot.LotStarted && 
                                gMC.Lot.QtyMarking < gMC.Lot.QtyTotal)
                        {
                            canReceive = true;
                            gData.SaveLog($"[InlineNeck] RECEIVE accepted: Bundle completed, LOT incomplete. Waiting for same LOT continuation. QtyMarking: {gMC.Lot.QtyMarking}, QtyTotal: {gMC.Lot.QtyTotal}");
                        }
                    }
                    
                    if (canReceive)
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
                    gMC.Lot.InlineBundleStatus = BundleStatus.Complete;

                    gData.SaveThreadLotInfo();
                }
                else if (sBuffer[0].ToUpper() == "CONTINUE")
                {
                    ResponseBUNDLE.Res = 2;
                    gMC.Lot.InlineComplete = false;
                    gMC.Lot.InlineBundleStatus = BundleStatus.Continue;

                    gData.SaveThreadLotInfo();
                }
                else if (sBuffer[0].ToUpper() == "DATAACK")
                {
                    DataAckReceived = true;
                }
                else if (sBuffer[0].ToUpper() == "LOTENDACK")
                {
                    LotEndAckReceived = true;
                    gData.SaveLog($"[Inline Neck] LOTEND ACK received");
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

        // LotData 전송 메서드
        public bool SendLotData(string lotID, string barcode, string trayID, string coordinate)
        {
            try
            {
                if (!serial.IsOpen)
                {
                    gData.SaveLog("[Inline Neck] Serial port is not open");
                    return false;
                }

                string messageContent = $"LOTDATA,{lotID},{barcode},{trayID},{coordinate}";
                string dataToSend = Convert.ToChar(2) + messageContent + Convert.ToChar(3);

                DataAckReceived = false;
                serial.Write(dataToSend);
                gData.SaveLog("[Inline Neck] Send LOTDATA: " + messageContent);
                return true;
            }
            catch (Exception ex)
            {
                gData.SaveLog("[Inline Neck] Send LOTDATA failed: " + ex.Message);
                return false;
            }
        }

        // LotEnd 전송 메서드
        public bool SendLotEnd(string lotID)
        {
            try
            {
                if (!serial.IsOpen)
                {
                    gData.SaveLog("[Inline Neck] Serial port is not open");
                    return false;
                }

                string messageContent = $"LOTEND,{lotID}";
                string dataToSend = Convert.ToChar(2) + messageContent + Convert.ToChar(3);

                LotEndAckReceived = false;
                serial.Write(dataToSend);
                gData.SaveLog($"[Inline Neck] Send LOTEND: {messageContent}");
                return true;
            }
            catch (Exception ex)
            {
                gData.SaveLog($"[Inline Neck] Send LOTEND failed: {ex.Message}");
                return false;
            }
        }

        public void ResetDataAck()
        {
            DataAckReceived = false;
        }

        public void ResetLotEndAck()
        {
            LotEndAckReceived = false;
        }
    }
}