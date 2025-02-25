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
        public SerialPort serial = new SerialPort();
        public Response ResponseSTART = new Response();
        public Response ResponseRECEIVE = new Response();
        public Response ResponseBUNDLE = new Response();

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
                    //로더에 트레이가 없고 투입 대기 상태 이면
                    if (!gIO.I_LDTray && !gIO.I_ShuttleTray &&
                        gSeq.LD.m_InlineStatus == eStatus.LDReady)
                    {
                        ResponseRECEIVE.Res = 1;
                    }
                    else
                    {
                        SendReady(false);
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
    }
}