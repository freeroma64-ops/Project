using System;
using System.Diagnostics;
using System.IO.Ports;

namespace Macro
{
    public sealed class InlineNeck : SingletonBase<InlineNeck>
    {
        public struct Resonse
        {
            public string LotID;
            public int QtyTray;
            public int Res;
        }
        public bool m_bOpened = false;
        public SerialPort serial = new SerialPort();
        public Resonse ResonseSTART = new Resonse();
        public Resonse ResonseRECEIVE = new Resonse();
        public Resonse ResonseCOMPLETE = new Resonse();
        public Resonse ResonseCONTINUE = new Resonse();
        Stopwatch AckStopwatch = new Stopwatch();

        public InlineNeck()
        {
            try
            {
                PortOpen(gSerial.InlineNeck_Port, gSerial.InlineNeck_Baudrate);
            }
            catch (Exception ex)
            {
                gData.SaveLog($"[Inline Neck] 초기화 실패: {ex.Message}");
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
                    gUtil.MsgBox($"[Inline Neck] Already Open Light Port");
                }
                return false;
            }
            catch (Exception ex)
            {
                gUtil.MsgBox($"[Inline Neck] Port Open Fail. {ex.Message}");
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

                if (ResonseRECEIVE.Res == 0 && ResonseCOMPLETE.Res == 1 || ResonseCONTINUE.Res == 1)
                {
                    gData.SaveLog("[Inline Neck] ACK 전송 조건 미충족. 신호 전송 생략.");
                    return false;
                }

                AckStopwatch.Restart();
                while (AckStopwatch.ElapsedMilliseconds < gDelay.NeckAck) { }

                string sWriteData = string.Empty;

                if (ack)
                    sWriteData = Convert.ToChar(2) + "ACK" + Convert.ToChar(3);
                else
                    sWriteData = Convert.ToChar(2) + "NACK" + Convert.ToChar(3);

                serial.Write(sWriteData);
                gData.SaveLog("[Inline Neck] ACK 신호 전송 완료.");
                return true;
            }
            catch (Exception ex)
            {
                gData.SaveLog($"[Inline Neck] ACK 신호 전송 실패. {ex.Message}");
                return false;
            }
            finally
            {
                AckStopwatch.Stop(); 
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
                return true;
            }
            catch (Exception ex)
            {
                gData.SaveLog($"[Inline Neck] Set On Fail. {ex.Message}");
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

                if (sBuffer[0] == "START") //START,LOTID,TRAYCOUNT
                {
                    if (sBuffer.Length == 3)
                    {
                        ResonseSTART.LotID = sBuffer[1];
                        ResonseSTART.QtyTray = Convert.ToInt32(sBuffer[2]);
                        ResonseSTART.Res = 1;
                    }
                }
                else if (sBuffer[0] == "RECEIVE")
                {
                    if(gSt.Shuttle.On == 0 && gSeq.Shuttle.m_Status == eStatus.LDReady)
                    {
                        ResonseRECEIVE.Res = 1;
                        SendReady(true);
                    }
                    else if(gSt.Shuttle.On < 1 && gSeq.Shuttle.m_Status == eStatus.LDBusy || gSeq.Shuttle.m_Status == eStatus.ULDBusy)
                    {
                        SendReady(false);
                    }

                }
                else if (sBuffer[0] == "COMPLETE")
                {
                    ResonseCOMPLETE.Res = 1;
                    SendAck(true);
                }
                else if (sBuffer[0] == "CONTINUE")
                {
                    ResonseCONTINUE.Res = 1;
                    SendAck(true);
                }
            }
            catch (Exception ex)
            {
                gData.SaveLog($"[Inline Neck] Received Fail. {ex.Message}");
            }
        }
    }
}
