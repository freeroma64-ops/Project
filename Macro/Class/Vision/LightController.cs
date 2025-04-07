using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO.Ports;
using System.Text;
using System.Threading;

namespace Macro
{
    public class LightController
    {
        public enum Type
        { ALT_2RSD, ALT_4RSDL, ALT_8RSDF, ALT_E4RS, ALT_E8RS, DAEGON_SPC150_2CH, DAEGON_SPC150_4CH, DAEGON_SPC150_8CH, NOATECH_2CH, NOATECH_4CH };

        struct stValue
        {
            public int nCh;
            public int nValue;
            public int[] nValues;
            public bool bSetAll;
        }

        public bool m_bOpened = false;
        public SerialPort serial = new SerialPort();
        int nMaxCh = 4;
        bool[] bSetLight;
        int nSetLightStep;
        Queue<stValue> QSetLight = new Queue<stValue>();
        Stopwatch nSetLightTime = new Stopwatch();
        int nSetCh = -1;
        int nSetValue;
        int[] nSetValues;
        bool bSetAll;
        public int nRes = 0;
        int nID;
        Type nType;
        Thread m_Thread;
        object m_Lock = new object();
        private int m_CommunicationErrorCount = 0; 
        private bool m_ConnectionErrorDisplayed = false; 


        public LightController(int _ID, Type _Type, string _Port, int _BaudRate)
        {
            nID = _ID;
            nType = _Type;

            if (nType == Type.ALT_2RSD || nType == Type.DAEGON_SPC150_2CH || nType == Type.NOATECH_2CH) nMaxCh = 2;
            else if (nType == Type.ALT_4RSDL || nType == Type.ALT_E4RS || nType == Type.DAEGON_SPC150_4CH || nType == Type.NOATECH_4CH) nMaxCh = 4;
            else if (nType == Type.ALT_E8RS || nType == Type.ALT_8RSDF || nType == Type.DAEGON_SPC150_8CH) nMaxCh = 8;

            PortOpen(_Port, _BaudRate);

            m_Thread = new Thread(ThreadSetQueue);
            m_Thread.Start(this);
        }

        private static void ThreadSetQueue(object obj)
        {
            LightController m_Obj = (LightController)obj;

            while (true)
            {
                m_Obj.SetLightQueue();
                Thread.Sleep(1);
            }
        }
        public bool PortOpen(string sPort, int nBaudRate)
        {
            try
            {
                bSetLight = new bool[nMaxCh];
                nSetLightStep = 0;

                ClearQ();

                nSetCh = -1;

                if (!serial.IsOpen)
                {
                    m_bOpened = false;

                    serial.PortName = sPort;

                    if (nType == Type.DAEGON_SPC150_2CH || nType == Type.DAEGON_SPC150_4CH || nType == Type.DAEGON_SPC150_8CH)
                        nBaudRate = 9600;
                    else if (nType == Type.NOATECH_2CH || nType == Type.NOATECH_4CH)
                        nBaudRate = 19200;

                    serial.BaudRate = nBaudRate;
                    serial.Open();

                    if (serial.IsOpen)
                    {
                        serial.DataReceived -= DataReceived;
                        serial.DataReceived += new SerialDataReceivedEventHandler(DataReceived);

                        if (nType == Type.DAEGON_SPC150_2CH || nType == Type.DAEGON_SPC150_4CH || nType == Type.DAEGON_SPC150_8CH || nType == Type.NOATECH_2CH || nType == Type.NOATECH_4CH)
                        {
                            for (int i = 0; i < nMaxCh; i++)
                                SetOn(i);
                        }

                        m_bOpened = true;
                        ResetErrorState();
                        return true;
                    }
                    else
                    {
                        gData.SaveLog(string.Format("Light {0} Port Open Fail", nID));
                        m_bOpened = false;
                        return false;
                    }
                }
                else
                {
                    gUtil.MsgBox(string.Format("Light {0} Already Open Light Port", nID));
                }
                return false;
            }
            catch (Exception ex)
            {
                gUtil.MsgBox(string.Format("Light {0} Port Open Fail. {1}", nID, ex.Message));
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
                    gUtil.MsgBox(string.Format("Light {0} Already Close Light Port", nID));
                }
                return false;
            }
            catch (Exception ex)
            {
                gUtil.MsgBox(string.Format("Light {0} Port Open Fail. {1}", nID, ex.Message));
                return false;
            }
        }
        public void ClearQ()
        {
            lock (m_Lock)
                QSetLight.Clear();
        }
        public void SetValue(int nCh, int nValue)
        {
            try
            {
                if (!serial.IsOpen) return;

                if (nType == Type.DAEGON_SPC150_2CH || nType == Type.DAEGON_SPC150_4CH || nType == Type.DAEGON_SPC150_8CH)
                {
                    string sWriteData = Convert.ToChar(2) + nCh.ToString() + 'w' + nValue.ToString("D4") + Convert.ToChar(3);

                    serial.Write(sWriteData);
                }
                else if (nType == Type.NOATECH_2CH || nType == Type.NOATECH_4CH)
                {
                    string sWriteData = Convert.ToChar(2) + "WCH" + (nCh + 1).ToString() + nValue.ToString("D3") + Convert.ToChar(3);

                    serial.Write(sWriteData);
                }
                else
                {
                    byte[] byteData = new byte[20];

                    if (nType == Type.ALT_2RSD || nType == Type.ALT_4RSDL || nType == Type.ALT_8RSDF)
                    {
                        byteData = new byte[7];

                        byte[] byteCh = Encoding.ASCII.GetBytes(nCh.ToString());
                        byte[] byteValue = Encoding.ASCII.GetBytes(nValue.ToString("D3"));

                        byteData[0] = 0x4C;
                        byteData[1] = byteCh[0];
                        byteData[2] = byteValue[0];
                        byteData[3] = byteValue[1];
                        byteData[4] = byteValue[2];
                        byteData[5] = 0x0D;
                        byteData[6] = 0x0A;
                    }
                    else if (nType == Type.ALT_E4RS || nType == Type.ALT_E8RS)
                    {
                        byteData = new byte[7];

                        byteData[0] = 0x4C;
                        byteData[1] = 0x12;
                        byteData[2] = Convert.ToByte(nCh);
                        byteData[3] = Convert.ToByte(nValue);
                        byteData[4] = (byte)(byteData[1] ^ byteData[2] ^ byteData[3]);
                        byteData[5] = 0x0D;
                        byteData[6] = 0x0A;
                    }

                    serial.Write(byteData, 0, byteData.Length);
                }
            }
            catch (Exception ex)
            {
                gData.SaveLog(string.Format("Light {0} Set Fail. {1}", nID, ex.Message));
                CheckError();
            }
        }

        public void SetOn(int nCh)
        {
            try
            {
                if (!serial.IsOpen) return;
                if (nType != Type.DAEGON_SPC150_2CH && nType != Type.DAEGON_SPC150_4CH && nType != Type.DAEGON_SPC150_8CH && nType != Type.NOATECH_2CH && nType != Type.NOATECH_4CH) return;

                string sWriteData = string.Empty;

                if (nType == Type.NOATECH_2CH || nType == Type.NOATECH_4CH)
                {
                    sWriteData = Convert.ToChar(2) + "CCH" + (nCh + 1).ToString() + "1" + Convert.ToChar(3);
                }
                else
                {
                    sWriteData = Convert.ToChar(2) + nCh.ToString() + 'o' + Convert.ToChar(3);
                }

                serial.Write(sWriteData);
            }
            catch (Exception ex)
            {
                gData.SaveLog(string.Format("Light {0} Set On Fail. {1}", nID, ex.Message));
                CheckError();
            }
        }

        public void SetOff(int nCh)
        {
            try
            {
                if (!serial.IsOpen) return;

                if (nType == Type.DAEGON_SPC150_2CH || nType == Type.DAEGON_SPC150_4CH || nType == Type.DAEGON_SPC150_8CH)
                {
                    string sWriteData = Convert.ToChar(2) + nCh.ToString() + 'f' + Convert.ToChar(3);

                    serial.Write(sWriteData);
                }
                else if (nType == Type.NOATECH_2CH || nType == Type.NOATECH_4CH)
                {
                    string sWriteData = Convert.ToChar(2) + "CCH" + (nCh + 1).ToString() + "0" + Convert.ToChar(3);

                    serial.Write(sWriteData);
                }
                else
                {
                    byte[] byteData = new byte[20];

                    if (nType == Type.ALT_2RSD || nType == Type.ALT_4RSDL || nType == Type.ALT_8RSDF)
                    {
                        byteData = new byte[7];

                        byte[] byteCh = Encoding.ASCII.GetBytes(nCh.ToString());

                        byteData[0] = 0x4C;
                        byteData[1] = byteCh[0];
                        byteData[2] = 0x00;
                        byteData[3] = 0x00;
                        byteData[4] = 0x00;
                        byteData[5] = 0x0D;
                        byteData[6] = 0x0A;
                    }
                    else if (nType == Type.ALT_E4RS || nType == Type.ALT_E8RS)
                    {
                        byteData = new byte[7];

                        byteData[0] = 0x4C;
                        byteData[1] = 0x12;
                        byteData[2] = Convert.ToByte(nCh);
                        byteData[3] = 0x00;
                        byteData[4] = (byte)(byteData[1] ^ byteData[2] ^ byteData[3]);
                        byteData[5] = 0x0D;
                        byteData[6] = 0x0A;
                    }

                    serial.Write(byteData, 0, byteData.Length);
                }

            }
            catch (Exception ex)
            {
                gData.SaveLog(string.Format("Light {0} Set Fail. {1}", nID, ex.Message));
                CheckError();
            }
        }

        public void SetAllOff()
        {
            try
            {
                if (!serial.IsOpen) return;

                if (nType == Type.DAEGON_SPC150_2CH || nType == Type.DAEGON_SPC150_4CH || nType == Type.DAEGON_SPC150_8CH || nType == Type.NOATECH_2CH || nType == Type.NOATECH_4CH) return;

                byte[] byteData = new byte[20];

                if (nType == Type.ALT_2RSD)
                {
                    byteData = new byte[8];

                    byteData[0] = 0xEF;
                    byteData[1] = 0xEF;
                    byteData[2] = 0x00;
                    byteData[3] = 0x00;
                    byteData[4] = 0x00;
                    byteData[5] = (byte)(byteData[2] ^ byteData[3] ^ (byteData[4] + 0x01));
                    byteData[6] = 0xEE;
                    byteData[7] = 0xEE;
                }
                else if (nType == Type.ALT_4RSDL)
                {
                    byteData = new byte[10];

                    byteData[0] = 0xEF;
                    byteData[1] = 0xEF;
                    byteData[2] = 0x00;
                    byteData[3] = 0x00;
                    byteData[4] = 0x00;
                    byteData[5] = 0x00;
                    byteData[6] = 0x00;
                    byteData[7] = (byte)(byteData[2] ^ byteData[3] ^ byteData[4] ^ byteData[5] ^ (byteData[6] + 0x01));
                    byteData[8] = 0xEE;
                    byteData[9] = 0xEE;
                }
                else if (nType == Type.ALT_8RSDF)
                {
                    byteData = new byte[14];

                    byteData[0] = 0xEF;
                    byteData[1] = 0xEF;
                    byteData[2] = 0x00;
                    byteData[3] = 0x00;
                    byteData[4] = 0x00;
                    byteData[5] = 0x00;
                    byteData[6] = 0x00;
                    byteData[7] = 0x00;
                    byteData[8] = 0x00;
                    byteData[9] = 0x00;
                    byteData[10] = 0x00;
                    byteData[11] = (byte)(byteData[2] ^ byteData[3] ^ byteData[4] ^ byteData[5] ^ byteData[6] ^ byteData[7] ^ byteData[8] ^ byteData[9] ^ (byteData[10] + 0x01));
                    byteData[12] = 0xEE;
                    byteData[13] = 0xEE;
                }
                else if (nType == Type.ALT_E4RS)
                {
                    byteData = new byte[9];

                    byteData[0] = 0x4C;
                    byteData[1] = 0x15;
                    byteData[2] = 0x00;
                    byteData[3] = 0x00;
                    byteData[4] = 0x00;
                    byteData[5] = 0x00;
                    byteData[6] = (byte)(byteData[1] ^ byteData[2] ^ byteData[3] ^ byteData[4] ^ byteData[5]);
                    byteData[7] = 0x0D;
                    byteData[8] = 0x0A;
                }
                else if (nType == Type.ALT_E8RS)
                {
                    byteData = new byte[13];

                    byteData[0] = 0x4C;
                    byteData[1] = 0x15;
                    byteData[2] = 0x00;
                    byteData[3] = 0x00;
                    byteData[4] = 0x00;
                    byteData[5] = 0x00;
                    byteData[6] = 0x00;
                    byteData[7] = 0x00;
                    byteData[8] = 0x00;
                    byteData[9] = 0x00;
                    byteData[10] = (byte)(byteData[1] ^ byteData[2] ^ byteData[3] ^ byteData[4] ^ byteData[5] ^ byteData[6] ^ byteData[7] ^ byteData[8] ^ byteData[9]);
                    byteData[11] = 0x0D;
                    byteData[12] = 0x0A;
                }

                serial.Write(byteData, 0, byteData.Length);
            }
            catch (Exception ex)
            {
                gData.SaveLog(string.Format("Light {0} Set All Fail. {1}", nID, ex.Message));
                CheckError();
            }
        }
        public void SetAll(int[] nValue)
        {
            try
            {
                if (!serial.IsOpen) return;

                if (nType == Type.DAEGON_SPC150_2CH || nType == Type.DAEGON_SPC150_4CH || nType == Type.DAEGON_SPC150_8CH || nType == Type.NOATECH_2CH || nType == Type.NOATECH_4CH) return;

                byte[] byteData = new byte[20];

                if (nType == Type.ALT_2RSD)
                {
                    byteData = new byte[8];

                    byteData[0] = 0xEF;
                    byteData[1] = 0xEF;
                    byteData[2] = 0x00;
                    byteData[3] = Convert.ToByte(nValue[0]);
                    byteData[4] = Convert.ToByte(nValue[1]);
                    byteData[5] = (byte)(byteData[2] ^ byteData[3] ^ (byteData[4] + 0x01));
                    byteData[6] = 0xEE;
                    byteData[7] = 0xEE;
                }
                else if (nType == Type.ALT_4RSDL)
                {
                    byteData = new byte[10];

                    byteData[0] = 0xEF;
                    byteData[1] = 0xEF;
                    byteData[2] = 0x00;
                    byteData[3] = Convert.ToByte(nValue[0]);
                    byteData[4] = Convert.ToByte(nValue[1]);
                    byteData[5] = Convert.ToByte(nValue[2]);
                    byteData[6] = Convert.ToByte(nValue[3]);
                    byteData[7] = (byte)(byteData[2] ^ byteData[3] ^ byteData[4] ^ byteData[5] ^ (byteData[6] + 0x01));
                    byteData[8] = 0xEE;
                    byteData[9] = 0xEE;
                }
                else if (nType == Type.ALT_8RSDF)
                {
                    byteData = new byte[14];

                    byteData[0] = 0xEF;
                    byteData[1] = 0xEF;
                    byteData[2] = 0x00;
                    byteData[3] = Convert.ToByte(nValue[0]);
                    byteData[4] = Convert.ToByte(nValue[1]);
                    byteData[5] = Convert.ToByte(nValue[2]);
                    byteData[6] = Convert.ToByte(nValue[3]);
                    byteData[7] = Convert.ToByte(nValue[4]);
                    byteData[8] = Convert.ToByte(nValue[5]);
                    byteData[9] = Convert.ToByte(nValue[6]);
                    byteData[10] = Convert.ToByte(nValue[7]);
                    byteData[11] = (byte)(byteData[2] ^ byteData[3] ^ byteData[4] ^ byteData[5] ^ byteData[6] ^ byteData[7] ^ byteData[8] ^ byteData[9] ^ (byteData[10] + 0x01));
                    byteData[12] = 0xEE;
                    byteData[13] = 0xEE;
                }
                else if (nType == Type.ALT_E4RS)
                {
                    byteData = new byte[9];

                    byteData[0] = 0x4C;
                    byteData[1] = 0x15;
                    byteData[2] = Convert.ToByte(nValue[0]);
                    byteData[3] = Convert.ToByte(nValue[1]);
                    byteData[4] = Convert.ToByte(nValue[2]);
                    byteData[5] = Convert.ToByte(nValue[3]);
                    byteData[6] = (byte)(byteData[1] ^ byteData[2] ^ byteData[3] ^ byteData[4] ^ byteData[5]);
                    byteData[7] = 0x0D;
                    byteData[8] = 0x0A;
                }
                else if (nType == Type.ALT_E8RS)
                {
                    byteData = new byte[13];

                    byteData[0] = 0x4C;
                    byteData[1] = 0x15;
                    byteData[2] = Convert.ToByte(nValue[0]);
                    byteData[3] = Convert.ToByte(nValue[1]);
                    byteData[4] = Convert.ToByte(nValue[2]);
                    byteData[5] = Convert.ToByte(nValue[3]);
                    byteData[6] = Convert.ToByte(nValue[4]);
                    byteData[7] = Convert.ToByte(nValue[5]);
                    byteData[8] = Convert.ToByte(nValue[6]);
                    byteData[9] = Convert.ToByte(nValue[7]);
                    byteData[10] = (byte)(byteData[1] ^ byteData[2] ^ byteData[3] ^ byteData[4] ^ byteData[5] ^ byteData[6] ^ byteData[7] ^ byteData[8] ^ byteData[9]);
                    byteData[11] = 0x0D;
                    byteData[12] = 0x0A;
                }

                serial.Write(byteData, 0, byteData.Length);
            }
            catch (Exception ex)
            {
                gData.SaveLog(string.Format("Light {0} Set All Fail. {1}", nID, ex.Message));
                CheckError();
            }
        }

        public void AddLightQueue(int nCh, int nValue)
        {
            if (nCh >= nMaxCh) return;

            stValue newValue = new stValue();

            newValue.nCh = nCh;
            newValue.bSetAll = false;

            if (nValue < 0) nValue = 0;
            if (nType == Type.DAEGON_SPC150_2CH || nType == Type.DAEGON_SPC150_4CH || nType == Type.DAEGON_SPC150_8CH)
            {
                if (nValue > 1023) nValue = 1023;
            }
            else
            {
                if (nValue > 255) nValue = 255;
            }
            newValue.nValue = nValue;

            lock (m_Lock)
            {
                QSetLight.Enqueue(newValue);
            }

        }
        public void SetAllLightQueue(int[] nValue)
        {
            stValue newValue = new stValue();

            newValue.nCh = 0;
            newValue.bSetAll = true;
            newValue.nValues = new int[nValue.Length];

            for (int i = 0; i < nValue.Length; i++)
            {
                if (nValue[i] < 0) nValue[i] = 0;

                if (nType == Type.DAEGON_SPC150_2CH || nType == Type.DAEGON_SPC150_4CH || nType == Type.DAEGON_SPC150_8CH)
                {
                    if (nValue[i] > 1023) nValue[i] = 1023;
                }
                else
                {
                    if (nValue[i] > 255) nValue[i] = 255;
                }

                newValue.nValues[i] = nValue[i];
            }

            lock (m_Lock)
            {
                QSetLight.Enqueue(newValue);
            }
        }
        public void SetLightQueue()
        {
            switch (nSetLightStep)
            {
                case 0:
                    if (QSetLight.Count == 0) return;

                    stValue setValue;

                    lock (m_Lock)
                    {
                        setValue = QSetLight.Dequeue();
                    }

                    bSetAll = setValue.bSetAll;
                    nSetCh = setValue.nCh;
                    nSetValue = setValue.nValue;
                    nSetValues = setValue.nValues;

                    if (setValue.bSetAll)
                    {
                        bSetAll = setValue.bSetAll;

                        gData.SaveLog(string.Format("[Set Light] Light {0} Set All", nID));

                        nRes = 0;
                        bSetLight[nSetCh] = false;
                        SetAll(setValue.nValues);
                    }
                    else
                    {
                        gData.SaveLog(string.Format("[Set Light] Light {0}  Channel : {1}  Value : {2}", nID, nSetCh, nSetValue));

                        nRes = 0;
                        bSetLight[nSetCh] = false;
                        SetValue(nSetCh, nSetValue);
                    }

                    nSetLightTime.Restart();
                    break;

                case 1:
                    long TimeoutThresholdMs = 10;

                    if (nType != Type.DAEGON_SPC150_2CH && nType != Type.DAEGON_SPC150_4CH && nType != Type.DAEGON_SPC150_8CH)
                    {
                        TimeoutThresholdMs = 100; 
                    }

                    if (nRes == 0) 
                    {
                        if (nSetLightTime.ElapsedMilliseconds < TimeoutThresholdMs) return; 

                        if (bSetAll)
                            gData.SaveLog(string.Format("[Set Light] Light {0} Set All Timeover", nID));
                        else
                            gData.SaveLog(string.Format("[Set Light] Light {0} Timeover Channel : {1}  Value : {2}", nID, nSetCh, nSetValue));

                        CheckError();
                    }
                    else if (nRes == 2) 
                    {
                        if (bSetAll)
                            gData.SaveLog(string.Format("[Set Light] Light {0} Set All Fail", nID));
                        else
                            gData.SaveLog(string.Format("[Set Light] Light {0} Fail Channel : {1}  Value : {2}", nID, nSetCh, nSetValue));

                        CheckError();
                    }

                    if (nSetCh >= 0 && nSetCh < nMaxCh)
                        bSetLight[nSetCh] = true;

                    nSetCh = -1;
                    nSetLightStep = 0;
                    return;
            }
            nSetLightStep++;
        }

        private void DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            string sReadData = "";

            try
            {
                if (nType == Type.DAEGON_SPC150_2CH || nType == Type.DAEGON_SPC150_4CH || nType == Type.DAEGON_SPC150_8CH) return;

                sReadData = serial.ReadExisting();
                string sEndstr = Convert.ToChar(10).ToString();

                if (nType == Type.NOATECH_2CH || nType == Type.NOATECH_4CH)
                    sEndstr = Convert.ToChar(3).ToString();

                while (sReadData.Substring(sReadData.Length - 1, 1) != sEndstr)
                {
                    sReadData += serial.ReadExisting();
                }

                var byteValue = Encoding.ASCII.GetBytes(sReadData);

                if (bSetAll)
                {
                    if (nType == Type.ALT_2RSD || nType == Type.ALT_4RSDL || nType == Type.ALT_8RSDF)
                    {
                        if (byteValue[0] == 0xEF)
                        {
                            nRes = 1;
                        }
                        else
                        {
                            nRes = 2;
                        }
                    }
                    else if (nType == Type.ALT_E4RS || nType == Type.ALT_E8RS)
                    {
                        if (byteValue[1] == 0x15)
                        {
                            nRes = 1;
                        }
                        else
                        {
                            nRes = 2;
                        }
                    }
                }
                else
                {
                    if (nSetCh == -1) return;
                    byte[] byteCh = Encoding.ASCII.GetBytes(nSetCh.ToString());

                    if (nType == Type.ALT_2RSD || nType == Type.ALT_4RSDL || nType == Type.ALT_8RSDF)
                    {
                        if (byteValue[1] == byteCh[0])
                        {
                            nRes = 1;
                        }
                        else
                        {
                            nRes = 2;
                        }
                    }
                    else if (nType == Type.ALT_E4RS || nType == Type.ALT_E8RS)
                    {
                        if (byteValue[2] == byteCh[0])
                        {
                            nRes = 1;
                        }
                        else
                        {
                            nRes = 2;
                        }
                    }
                    else if (nType == Type.NOATECH_2CH || nType == Type.NOATECH_4CH)
                    {
                        if (sReadData.Substring(sReadData.Length - 2, 1) == "R")
                        {
                            nRes = 1;
                        }
                        else
                        {
                            nRes = 2;
                        }
                    }
                }

                if (nRes == 1)
                {
                    ResetErrorState();
                }
                else if (nRes == 2)
                {
                    CheckError();
                }

            }
            catch (Exception ex)
            {
                gData.SaveLog($"Light {nID} DataReceived Error: {ex.Message}");

                lock (m_Lock)
                {
                    nRes = 2;
                }

                CheckError();
            }
        }
        private void CheckError()
        {
            lock (m_Lock)
            {
                m_CommunicationErrorCount++;
                gData.SaveLog($"Light {nID} Communication Error Count: {m_CommunicationErrorCount}");

                if (m_CommunicationErrorCount >= 3 && !m_ConnectionErrorDisplayed)
                {
                    m_ConnectionErrorDisplayed = true;

                    try
                    {
                        gUtil.MsgBox("Light Controller Communication Load Fail", 0, TitleType.MsgCaution, FormType.Normal, BtnType.OkOnly);
                    }
                    catch (Exception msgEx)
                    {
                        gData.SaveLog($"Light {nID} Connection Error Message Display failed: {msgEx.Message}");
                    }
                }
            }
        }

        private void ResetErrorState()
        {
            lock (m_Lock)
            {
                if (m_CommunicationErrorCount > 0 || m_ConnectionErrorDisplayed)
                {
                    gData.SaveLog($"Light {nID} Communication Successful. Resetting error state (Count: {m_CommunicationErrorCount}, Displayed: {m_ConnectionErrorDisplayed}).");
                }
                m_CommunicationErrorCount = 0;
                m_ConnectionErrorDisplayed = false;
            }
        }
    }
}
