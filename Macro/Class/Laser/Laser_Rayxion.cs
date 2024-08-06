using SocketControlLib;
using System;
using System.Text;

namespace Macro
{
    public class Laser_Rayxion : LaserControl
    {
        public SocketControl_UDP sck_Laser = new SocketControl_UDP();
        int nID;
        public override LaserCommand m_SendCommand { get; set; }
        public override LaserResponse m_Status { get; set; }
        public override LaserParam m_Parameter { get; set; }
        States _SocketStatus;
        public Laser_Rayxion(int _ID) : base(_ID)
        {
            nID = _ID;
            sck_Laser.DataArrival += new SocketControl_UDP.EventDataArrival(sck_Laser_DataArrival);
        }
        public override States SocketState
        {
            get
            {
                return _SocketStatus;
            }
        }
        public override void Connect()
        {
            try
            {
                sck_Laser.RemoteIP = gTCPIP.LaserAdd[nID];
                sck_Laser.RemotePort = 7456;
                sck_Laser.Connect();

                _SocketStatus = States.Connected;
            }
            catch
            {
            }
        }

        public override void Disconnect()
        {
            try
            {
                sck_Laser.Close();
                sck_Laser.Dispose();
            }
            catch
            {
            }
        }

        private void sck_Laser_DataArrival(SocketControl_UDP sender, int BytesTotal)
        {
            try
            {
                byte[] _ReceiveData = new byte[BytesTotal];
                sck_Laser.GetData(ref _ReceiveData);

                gData.SaveLog(string.Format("[Rayxion Laser] Received   ID : {0}  Data : {1}", nID, Encoding.Default.GetString(_ReceiveData)));

                if (BytesTotal >= 2)
                {
                    if (m_SendCommand == LaserCommand.MKRECIPE)
                    {
                        m_Status = (LaserResponse)_ReceiveData[0];

                        var Data = Encoding.Default.GetString(_ReceiveData);
                        string[] sBuffer = Data.Substring(2, Data.Length - 3).Split(',');

                        if (sBuffer.Length == 3)
                        {
                            LaserParam _Parameter = new LaserParam();

                            _Parameter.Power = Convert.ToDouble(sBuffer[0]);
                            _Parameter.Speed = Convert.ToDouble(sBuffer[1]);
                            _Parameter.Frequency = Convert.ToDouble(sBuffer[2]);

                            m_Parameter = _Parameter;
                        }
                    }
                    else
                    {
                        if (_ReceiveData[1] == 0x0D)
                        {
                            m_Status = (LaserResponse)_ReceiveData[0];
                        }
                    }
                }
            }
            catch
            {

            }
        }

        public override bool SendData(LaserCommand Cmd, string nData = "")
        {
            string sSendData = string.Empty;

            try
            {
                m_SendCommand = Cmd;

                if (nData == "")
                    sSendData = Cmd.ToString() + Convert.ToChar(13);
                else
                    sSendData = Cmd.ToString() + "," + nData + Convert.ToChar(13);

                m_Status = LaserResponse.WAIT;

                sck_Laser.SendData(sSendData);
                //Application.DoEvents();

                gData.SaveLog(string.Format("[Rayxion Laser] Send   ID : {0}  Data : {1}", nID, sSendData));
                return true;
            }
            catch
            {
                gData.SaveLog(string.Format("[Rayxion Laser] Send  Fail  ID : {0}  Data : {1}", nID, sSendData));
                return false;
            }
        }
    }
}
