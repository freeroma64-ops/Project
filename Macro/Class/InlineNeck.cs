using System;
using System.Diagnostics;
using System.IO.Ports;

namespace Macro
{
    public enum BundleStatus { Wait, Continue, Complete }

    public sealed class InlineNeck : SingletonBase<InlineNeck>
    {
        
        public struct Response
        {
            public string LotID;
            public int QtyTray;
            public int Res;
        }
        public bool m_bOpened = false;
        public SerialPort serial = new SerialPort();
        public Response ResponseSTART = new Response();
        public Response ResponseRECEIVE = new Response();
        public Response ResponseBUNDLE = new Response();

        public InlineNeck()
        {
            try
            {
                PortOpen(gSerial.InlineNeck_Port, gSerial.InlineNeck_Baudrate);
            }
            catch (Exception ex)
            {
                gData.SaveLog($"[Inline Neck] Initial Fail : {ex.Message}");
            }
        }


        public bool PortOpen(string sPort, int nBaudRate = 19200)
        {
            try
            {
                if (!serial.IsOpen)
                {
                    m_bOpened = false;

                    serial.PortName = sPort;
                    serial.BaudRate = nBaudRate;
                    serial.Open();

                    if (serial.IsOpen)
                    {
                        serial.DataReceived += new SerialDataReceivedEventHandler(DataReceived);
                        m_bOpened = true;
                        return true;
                    }
                    else
                    {
                        gData.SaveLog($"[Inline Neck] Port Open Fail");
                        m_bOpened = false;
                        return false;
                    }
                }
                else
                {
                    gUtil.MsgBox($"[Inline Neck] Already Open Port");
                }
                return false;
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
                if (serial.IsOpen)
                {
                    serial.Close();
                    m_bOpened = false;
                    return true;
                }
                else
                {
                    gUtil.MsgBox($"[Inline Neck] Already Close Light Port");
                }
                return false;
            }
            catch (Exception ex)
            {
                gUtil.MsgBox($"[Inline Neck] Port Open Fail. {ex.Message}");
                return false;
            }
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

                if (sReadData.Substring(0, 1) != Convert.ToChar(2).ToString()) return;
                if (sReadData.Substring(sReadData.Length - 1, 1) != Convert.ToChar(3).ToString()) return;

                sReadData = sReadData.Remove(0, 1);
                sReadData = sReadData.Remove(sReadData.Length - 1, 1);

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
                    if (!gIO.I_LDTray && gSeq.LD.m_InlineStatus == eStatus.LDReady)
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
                    ResponseBUNDLE.Res = 2;
                }
                else if (sBuffer[0].ToUpper() == "CONTINUE")
                {
                    ResponseBUNDLE.Res = 1;
                }
            }
            catch (Exception ex)
            {
                gData.SaveLog($"[Inline Neck] Received Fail. {ex.Message}");
            }
        }
    }
}
