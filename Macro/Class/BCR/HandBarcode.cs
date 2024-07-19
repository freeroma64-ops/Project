using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Threading;

namespace Macro
{
    public class HandBarcode
    {
        int nID;
        public int m_nRes;
        public bool m_bOpened;
        public SerialPort serial = new SerialPort();
        public string m_sReadData;

        public HandBarcode(int _ID, string _Port, int _BaudRate)
        {
            nID = _ID;
            PortOpen(_Port, _BaudRate);
        }
        public bool PortOpen(string sPort = "COM3", int nBaudRate = 9600)
        {
            try
            {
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
                    m_bOpened = false;
                    return false;
                }
            }
            catch
            {
                m_bOpened = false;
                return false;
            }

        }
        public bool PortClose()
        {
            try
            {
                serial.Close();
                m_bOpened = false;
                return true;
            }
            catch
            {
                return false;
            }
        }
        
        private void DataReceived(object sender, System.IO.Ports.SerialDataReceivedEventArgs e)
        {
            try
            {
                string sReadData = string.Empty;

                sReadData = serial.ReadExisting();
                string sEndstr = Convert.ToChar(10).ToString();

                while (sReadData.Substring(sReadData.Length - 1, 1) != sEndstr)
                {
                    sReadData += serial.ReadExisting();
                }

				gData.SaveLog($"[Serial Hand Barcode -> Handler] {sReadData}");

                try
                {
                    string sData = sReadData.Substring(0, sReadData.Length - 2);

                    gFrm.Main.Invoke(gFrm.Main.SendMessage, new object[] { SendMsg.HandBarcode, sData });

                    m_nRes = 1;
                }
                catch
                {
                    m_nRes = 2;
                }
            }
            catch
            {
                m_nRes = 2;
            }
        }

    }
}
