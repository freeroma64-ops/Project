
using System;
using System.Collections.Generic;
using SocketControlLib;

namespace Macro
{
    public class Laser_Keyence : LaserControl
    {
        SocketControl sck_Laser = new SocketControl();
        int nID;
        public override LaserCommand m_SendCommand { get; set; }
        public override LaserResponse m_Status { get; set; }
        public override LaserParam m_Parameter { get; set; }
        public override double m_dMeasurePowerResult { get; set; }
        public Laser_Keyence(int _ID) : base(_ID)
        {
            nID = _ID;
            sck_Laser.Connected += new SocketControl.EventState(sck_Laser_Connected);
            sck_Laser.Disconnected += new SocketControl.EventState(sck_Laser_Disconnected);
            sck_Laser.DataArrival += new SocketControl.EventDataArrival(sck_Laser_DataArrival);
            sck_Laser.ConnectionRequest += new SocketControl.EventConnectionRequest(sck_Laser_ConnectionRequest);
        }
        public override States SocketState
        {
            get
            {
                return sck_Laser.GetState;
            }
        }
        public override void Connect()
        {
            if (gMC.BoardFail) return;

            if (gTCPIP.LaserMode[nID] == 1)
            {
                switch (sck_Laser.GetState)
                {
                    case States.Connected:
                        break;

                    case States.Closed:
                    case States.Open:
                        sck_Laser.Connect(gTCPIP.LaserAdd[nID], Convert.ToInt32(gTCPIP.LaserPort[nID]));
                        break;

                    default:
                        sck_Laser.Close();
                        sck_Laser.Connect(gTCPIP.LaserAdd[nID], Convert.ToInt32(gTCPIP.LaserPort[nID]));
                        break;

                }
            }
            else if (gTCPIP.LaserMode[nID] == 0)
            {
                switch (sck_Laser.GetState)
                {
                    case States.Connected:
                        break;

                    default:
                        sck_Laser.Close();
                        sck_Laser.LocalPort = Convert.ToInt32(gTCPIP.LaserPort[nID]);
                        sck_Laser.Listen();
                        break;
                }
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

        private void sck_Laser_Connected(SocketControl sender)
        {

        }

        private void sck_Laser_Disconnected(SocketControl sender)
        {

        }

        private void sck_Laser_ConnectionRequest(SocketControl sender, System.Net.Sockets.Socket requestID)
        {
            if (gTCPIP.LaserMode[nID] == 1) return;

            if (sck_Laser.GetState != 0)
                sck_Laser.Accept(requestID);
        }
        private void sck_Laser_DataArrival(SocketControl sender, int BytesTotal)
        {
            try
            {
                Queue<string> sDataQ = new Queue<string>();
                string sReceiveData = "";
                char EndChar = Convert.ToChar(13);

                sck_Laser.GetData(ref sReceiveData);

                while (sReceiveData != "")
                {
                    for (int i = 0; i <= sReceiveData.Length; i++)
                    {
                        if (sReceiveData.Substring(i, 1) == EndChar.ToString())
                        {
                            sDataQ.Enqueue(sReceiveData.Substring(0, i + 1));

                            try
                            {
                                sReceiveData = sReceiveData.Substring(i + 1, sReceiveData.Length - i - 1);
                            }
                            catch
                            {
                                sReceiveData = "";
                            }
                            break;
                        }
                    }
                }

                int nCnt = sDataQ.Count;
                for (int i = 0; i < nCnt; i++)
                {
                    try
                    {
                        string sQueueData = sDataQ.Dequeue();
                        ReceivedData(sQueueData);
                    }
                    catch
                    {

                    }
                }
            }
            catch
            {

            }
        }

        public override bool SendData(LaserCommand Cmd, string _Data = "")
        {
            if (sck_Laser.GetState != States.Connected) return false;

            string sSendData = "";
            try
            {
                int nLaserProgramNo = 0;
                int nLaserSelectBlock = 0;

                if (Cmd == LaserCommand.Ready)
                    sSendData = string.Format("RX,Ready");
                else if (Cmd == LaserCommand.MarkingParameter)
                {
                    string[] sBuffer = _Data.Split(',');
                    nLaserProgramNo = Convert.ToInt32(sBuffer[0]);
                    nLaserSelectBlock = Convert.ToInt32(sBuffer[1]);
                    sSendData = string.Format("RX,PRG={0:D4},BLK={1:D3},MarkingParameter", nLaserProgramNo, nLaserSelectBlock);
                }
                else if (Cmd == LaserCommand.ProgramNo)
                {
                    nLaserProgramNo = Convert.ToInt32(_Data);
                    sSendData = string.Format("WX,ProgramNo={0:D4}", nLaserProgramNo);
                }
                else if (Cmd == LaserCommand.CharacterString)
                {
                    string[] sBuffer = _Data.Split(',');
                    nLaserProgramNo = Convert.ToInt32(sBuffer[0]);
                    nLaserSelectBlock = Convert.ToInt32(sBuffer[1]);
                    string sMarkingData = sBuffer[2];
                    sSendData = string.Format("WX,PRG={0:D4},BLK={1:D3},CharacterString={2}", nLaserProgramNo, nLaserSelectBlock, sMarkingData);
                }
                else if (Cmd == LaserCommand.GroupOffset)
                {
                    string[] sBuffer = _Data.Split(',');
                    nLaserProgramNo = Convert.ToInt32(sBuffer[0]);
                    nLaserSelectBlock = Convert.ToInt32(sBuffer[1]);
                    string sOffsetX = sBuffer[2];
                    string sOffsetY = sBuffer[3];
                    string sOffsetT = sBuffer[4];
                    string sEnable = sBuffer[5];
                    sSendData = string.Format("WX,PRG={0:D4},GRP={1:D3},GroupOffset={2},{3},{4},{5}", nLaserProgramNo, nLaserSelectBlock, sOffsetX, sOffsetY, sOffsetT, sEnable);
                }
                else if (Cmd == LaserCommand.AllPosition)
                    sSendData = string.Format("WX,AllPosition={0}", _Data);
                else if (Cmd == LaserCommand.StartMarking)
                    sSendData = string.Format("WX,StartMarking");
                else if (Cmd == LaserCommand.StopMarking)
                    sSendData = string.Format("WX,StopMarking");
                else if (Cmd == LaserCommand.HeightCorrection)
                {
                    string[] sBuffer = _Data.Split(',');
                    nLaserProgramNo = Convert.ToInt32(sBuffer[0]);
                    string sZPos = sBuffer[1];
                    sSendData = string.Format("WX,PRG={0:D4},HeightCorrection=0,{1:F3},3,21,-21,1", nLaserProgramNo, sZPos);
                }
                else if (Cmd == LaserCommand.LaserPowerCheck)
                    sSendData = string.Format("WX,LaserPowerCheck={0}", _Data);

                sSendData += Convert.ToChar(13);

                m_SendCommand = Cmd;
                m_Status = LaserResponse.WAIT;
                sck_Laser.SendData(sSendData);
                gData.SaveLog(string.Format("[Keyence Laser] Send ID : {0}  Data : {1}", nID, sSendData));
                return true;
            }
            catch
            {
                gData.SaveLog(string.Format("[Keyence Laser] Send Fail    ID : {0}  Data : {1}", nID, sSendData));
                return false;
            }
        }

        public void ReceivedData(string sReceivedData)
        {
            try
            {
                gData.SaveLog(string.Format("[Keyence Laser] Received   ID : {0} , Data : {1}", nID, sReceivedData));

                sReceivedData = sReceivedData.Substring(0, sReceivedData.Length - 1);
                string[] sSortData = sReceivedData.Split(',');

                if (sSortData[0] == "WX")
                {
                    if (sSortData[1] == "OK")
                    {
                        if (m_SendCommand == LaserCommand.LaserPowerCheck)
                        {
                            m_dMeasurePowerResult = Convert.ToDouble(sSortData[2]);
                        }

                        m_Status = LaserResponse.OK;
                    }
                    else
                    {
                        m_Status = LaserResponse.ERROR;
                    }
                }
                else if (sSortData[0] == "RX")
                {
                    if (m_SendCommand == LaserCommand.Ready)
                    {
                        if (sSortData[1] == "OK")
                        {
                            if (sSortData[2] == "0")
                                m_Status = LaserResponse.OK;
                            else if (sSortData[2] == "1")
                                m_Status = LaserResponse.ERROR;
                            else if (sSortData[2] == "2")
                                m_Status = LaserResponse.BUSY;
                        }
                    }
                    else if (m_SendCommand == LaserCommand.MarkingParameter)
                    {
                        if (sSortData[1] == "OK")
                        {
                            try
                            {
                                LaserParam _Parameter = new LaserParam();
                                _Parameter.Power = Convert.ToDouble(sSortData[2]);
                                _Parameter.Speed = Convert.ToInt32(sSortData[3]);
                                _Parameter.Frequency = Convert.ToInt32(sSortData[4]);

                                m_Parameter = _Parameter;
                                m_Status = LaserResponse.OK;
                            }
                            catch
                            {
                                m_Status = LaserResponse.ERROR;
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                gData.SaveLog(string.Format("[Keyence Laser] Receive Fail   ID : {0} , Data : {1}  Message : {2}", nID, sReceivedData, e.Message));
            }
        }
    }
}
