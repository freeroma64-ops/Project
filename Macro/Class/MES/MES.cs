using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Xml;
using System.Xml.Linq;
using System.IO;
using System.Diagnostics;
using System.Text.RegularExpressions;
using SocketControlLib;
using System.Runtime.InteropServices;

namespace Macro
{
    public class gMES
    {
        [DllImport("kernel32.dll")]
        public extern static uint SetSystemTime(ref SYSTEMTIME lpSystemTime);
        public static Thread m_ThreadSendQue = new Thread(new ThreadStart(ThreadSendQueOut));
        public static Thread m_ThreadReceivedQue = new Thread(new ThreadStart(ThreadReceivedQueOut));
        static SocketControl sck_Server;
        public static eControlState nControlState = eControlState.Offline;
        public static eEQPState nPrevEQPState = eEQPState.Idle;
        public static eEQPState nCurrEQPState = eEQPState.Idle;
        public static int nSystemByte = 0;
        public static int[] Acknowledge_SF = new int[50];  //0 = OK
        public static Acknowledge[] Acknowledge_CEID = new Acknowledge[(int)eCEID.Count];
        public static List<int> ListALID = new List<int>();
        public static RCMD_PP_SELECT PP_SELECT;
        public static RCMD_PP_UPLOAD_CONFIRM PP_UPLOAD_CONFIRM;
        public static RCMD_LOT_START LOT_START;
        public static RCMD_ABORT ABORT;
        public static RCMD_STOP STOP;
        public static RCMD_TRAY_ID_CONFIRM TRAY_ID_CONFIRM;
        public static S7F25_FormattedProcessProgram FPP;
        public static bool m_bAlive = false;
        public static int m_nAliveStep = 0;
        static Stopwatch m_nAliveTime = new Stopwatch();
        public static bool m_bReceiveWait;
        static Queue<stSendData> sSendDataQ = new Queue<stSendData>();
        static Queue<string> sReceiveDataQ = new Queue<string>();
        static string sReceiveDataQMerge;
        static object m_LockSendDataQ = new object();
        static object m_LockReceiveDataQ = new object();
        static void ThreadSendQueOut()
        {
            while (true)
            {
                SendQueOut();
                Thread.Sleep(10);
            }
        }
        static void ThreadReceivedQueOut()
        {
            while (true)
            {
                ReceivedQueOut();
                Thread.Sleep(10);
            }
        }
        public static void Initial()
        {
            sck_Server = new SocketControl();

            sck_Server.Connected += new SocketControl.EventState(sck_Server_Connected);
            sck_Server.Disconnected += new SocketControl.EventState(sck_Server_Disconnected);
            sck_Server.DataArrival += new SocketControl.EventDataArrival(sck_Server_DataArrival);
            sck_Server.ConnectionRequest += new SocketControl.EventConnectionRequest(sck_Server_ConnectionRequest);

            m_ThreadSendQue.Start();
            m_ThreadReceivedQue.Start();
        }
        public static void Dispose()
        {
            try
            {
                sck_Server.Close();

                if (m_ThreadSendQue.IsAlive)
                    m_ThreadSendQue.Abort();

                if (m_ThreadReceivedQue.IsAlive)
                    m_ThreadReceivedQue.Abort();
            }
            catch
            {

            }
        }
        public static States SocketState
        {
            get
            {
                return sck_Server.GetState;
            }
        }

        public static void Connect()
        {
            if (gMC.BoardFail) return;

            if (gTCPIP.ServerMode == 1)
            {
                switch (sck_Server.GetState)
                {
                    case States.Connected:
                        break;

                    case States.Closed:
                    case States.Open:
                        sck_Server.Connect(gTCPIP.ServerAdd, Convert.ToInt32(gTCPIP.ServerPort));
                        break;

                    default:
                        sck_Server.Close();
                        sck_Server.Connect(gTCPIP.ServerAdd, Convert.ToInt32(gTCPIP.ServerPort));
                        break;
                }
            }
            else if (gTCPIP.ServerMode == 0)
            {
                switch (sck_Server.GetState)
                {
                    case States.Connected:
                        break;

                    default:
                        sck_Server.Close();
                        sck_Server.LocalPort = Convert.ToInt32(gTCPIP.ServerPort);
                        sck_Server.Listen();
                        break;
                }
            }
        }

        private static void sck_Server_DataArrival(SocketControl sender, int BytesTotal)
        {
            try
            {
                string sReceiveData = "";

                sck_Server.GetData(ref sReceiveData);

                lock (m_LockReceiveDataQ)
                    sReceiveDataQ.Enqueue(sReceiveData);
            }
            catch
            {
                sReceiveDataQMerge = "";
            }
        }

        private static void ReceivedQueOut()
        {
            try
            {

            DataQCheck:
                if (sReceiveDataQ.Count == 0) return;

                string sDataQ = "";

                lock (m_LockReceiveDataQ)
                    sDataQ = sReceiveDataQ.Dequeue();

                sReceiveDataQMerge += sDataQ;

            SortingStep:  //Sorting 스텝
                int nStartPos = sReceiveDataQMerge.IndexOf(Convert.ToChar(2));
                int nEndPos = sReceiveDataQMerge.IndexOf(Convert.ToChar(3));

                if (nStartPos == -1)  // STX 가 없는 경우
                {
                    sReceiveDataQMerge = "";
                    return;
                }
                else if (nStartPos > -1 && sReceiveDataQMerge.Substring(0, 1) != Convert.ToChar(2).ToString())  // STX 가 앞자리가 아닌 경우
                {
                    sReceiveDataQMerge = sReceiveDataQMerge.Substring(nStartPos, sReceiveDataQMerge.Length - (nStartPos));
                    goto SortingStep;
                }
                else if (nStartPos > -1 && nEndPos == -1)  // STX 만 있는 경우 다음 데이터 대기
                {
                    return;
                }
                else if (nStartPos > -1 && nEndPos > -1)  // STX / ETX 가 둘다 있는 경우
                {
                    // STX가 ETX 뒤에 있는 경우 비정상 조건임. 앞 메세지 삭제
                    if (nStartPos > nEndPos)
                    {
                        sReceiveDataQMerge = sReceiveDataQMerge.Substring(nStartPos, sReceiveDataQMerge.Length - (nStartPos));
                        goto SortingStep;
                    }

                    // STX 에서 ETX 까지 자르고 나머지는. 데이터에 집어 넣는다
                    string sSortData = sReceiveDataQMerge.Substring(0, nEndPos + 1);
                    ReceivedData(sSortData);

                    MatchCollection matches = Regex.Matches(sReceiveDataQMerge, Convert.ToChar(2).ToString());

                    //STX 가 2개 이면 나머지 데이터를 넣는다.
                    if (matches.Count > 1)
                        sReceiveDataQMerge = sReceiveDataQMerge.Substring(nEndPos + 1, sReceiveDataQMerge.Length - (nEndPos + 1));
                    else
                    {
                        sReceiveDataQMerge = "";
                        return;
                    }
                    goto SortingStep;
                }

                goto DataQCheck;
            }
            catch
            {
                lock (m_LockReceiveDataQ)
                    sReceiveDataQ = new Queue<string>();

                sReceiveDataQMerge = "";
            }
        }

        private static void sck_Server_Connected(SocketControl sender)
        {
            try
            {
                sReceiveDataQMerge = "";

                lock (m_LockReceiveDataQ)
                    sReceiveDataQ = new Queue<string>();

                lock (m_LockSendDataQ)
                    sSendDataQ = new Queue<stSendData>();
            }
            catch
            {

            }

            Alive(true);
        }

        private static void sck_Server_Disconnected(SocketControl sender)
        {
            Alive(false);
        }
        private static void sck_Server_ConnectionRequest(SocketControl sender, System.Net.Sockets.Socket requestID)
        {
            if (gTCPIP.ServerMode == 1) return;

            if (sck_Server.GetState != 0)
                sck_Server.Accept(requestID);
        }
        public static void Alive(bool nRun)
        {
            m_nAliveStep = 0;
            m_bAlive = nRun;
        }

        public static void Alive()
        {
            if (!m_bAlive) return;

            switch (m_nAliveStep)
            {
                case 0:
                    gData.SaveLog(string.Format("[MES] Alive Check"));
                    AddSendData(eSF.S1F1);
                    m_nAliveTime.Restart();
                    break;

                case 1:
                    if (Acknowledge_SF[(int)eSF.S1F1] == -1)
                    {
                        if (m_nAliveTime.ElapsedMilliseconds < 5000) return;
                        gData.SaveLog(string.Format("[MES] Alive Check Fail"));
                    }
                    else if (Acknowledge_SF[(int)eSF.S1F1] == 1)
                    {
                        gData.SaveLog(string.Format("[MES] Alive Check OK"));
                    }

                    gData.SaveLog(string.Format("[MES] Alive Check Finish"));
                    m_bAlive = false;
                    return;
            }
            m_nAliveStep++;
        }

        public static void ReceivedData(string sReceivedData)
        {
            string sXML = string.Empty;
            try
            {
                if (!gUse.MES) return;

                if (m_bReceiveWait)
                    Thread.Sleep(1000);

                gData.SaveMESLog(string.Format("[RECV] {0}", sReceivedData));

                if (sReceivedData.Substring(0, 1) != Convert.ToChar(2).ToString()) return;
                if (sReceivedData.Substring(sReceivedData.Length - 1, 1) != Convert.ToChar(3).ToString()) return;

                sReceivedData = sReceivedData.Remove(0, 1);
                sReceivedData = sReceivedData.Remove(sReceivedData.Length - 1, 1);
                string sSortData = sReceivedData;
                int nLength = Convert.ToInt32(sSortData.Substring(0, 8));

                string sSystemByte = sSortData.Substring(8, 4);
                string sType = sSortData.Substring(12, 1);

                if (sType == "0") //HEARTBIT
                {
                    AddSendData(eSF.HEARTBIT, sSystemByte);
                    return;
                }

                sXML = sSortData.Substring(13, sSortData.Length - 13);

                if (sXML == "") return;

                while (sXML.IndexOf("\0") > -1)
                    sXML = sXML.Replace("\0", "");

                XDocument doc = XDocument.Parse(sXML, LoadOptions.PreserveWhitespace);

                string sID = doc.Root.Attribute("ID").Value;
                string sEQPID = string.Empty;

                IEnumerable<XElement> emps = doc.Root.Elements("ELEMENT");

                foreach (var emp in emps)
                {
                    sEQPID = emp.Element("EQPID").Attribute("VALUE").Value;
                }
                switch (sID)
                {
                    case "S1F1": //Are You There Request
                        AddSendData(eSF.S1F2, sSystemByte);
                        break;
                    case "S1F2": //Are You There Data
                        try
                        {
                            IEnumerable<XElement> items = doc.Root.Elements("ELEMENT");
                            foreach (var emp in items)
                            {
                                string sRecvEQPID = emp.Element("EQPID").Attribute("VALUE").Value;
                                
                                if (sRecvEQPID == gMC.EQPID)
                                {
                                    Acknowledge_SF[(int)eSF.S1F1] = 1;
                                    SetControlStateChange(eControlState.Online);
                                }
                                else
                                {
                                    Acknowledge_SF[(int)eSF.S1F1] = 2;
                                } 
                            }
                        }
                        catch
                        {

                        }
                        break;
                    case "S1F3": //Selected Equipment Status Request
                        AddSendData(eSF.S1F4, sSystemByte);
                        break;
                    case "S2F3": //Link Test Request    
                        AddSendData(eSF.S2F4, sSystemByte);
                        break;
                    case "S2F17": //Date Time Request
                        break;
                    case "S2F23": //Trace Initialize Send
                        AddSendData(eSF.S2F24, sSystemByte);
                        break;
                    case "S2F31": //Date and Time Set Request
                        string sTime = string.Empty;
                        try
                        {
                            IEnumerable<XElement> items = doc.Root.Elements("ITEM");
                            foreach (var emp in items)
                            {
                                sTime = emp.Element("TIME").Attribute("VALUE").Value;
                            }
                        }
                        catch
                        {

                        }
                        AddSendData(eSF.S2F32, sSystemByte, sTime);
                        break;
                    case "S2F49": //Enhanced Remote Command
                        string sRCMD = string.Empty;
                        bool bResult = false;
                        try
                        {
                            IEnumerable<XElement> items = doc.Root.Elements("ITEM");

                            foreach (var emp in items)
                            {
                                sRCMD = emp.Element("RCMDCP").Element("RCMD").Attribute("VALUE").Value;
                            }
                            bResult = OnReceivedEnhancedRemoteCommand(doc, sRCMD);
                        }
                        catch
                        {

                        }
                        AddSendData(eSF.S2F50, sSystemByte, sRCMD);
                        break;
                    case "S2F62": //Idle Reason Code Code Data  
                        break;           
                    case "S5F2": //Alarm Report Acknowledge
                        try
                        {
                            IEnumerable<XElement> items = doc.Root.Elements("ITEM");
                            foreach (var emp in items)
                            {
                                Acknowledge_SF[(int)eSF.S5F1] = Convert.ToInt32(emp.Element("ACKC").Attribute("VALUE").Value);
                            }
                        }
                        catch
                        {

                        }
                        break;
                    case "S5F5": //List Alarm Data
                        try
                        {
                            ListALID = new List<int>();

                            IEnumerable<XElement> ALLIST = doc.Root.Elements("ITEM").Elements("ALLIST");

                            foreach (var ALID in ALLIST)
                            {
                                ListALID.Add(Convert.ToInt32(ALID.Element("ALID").Attribute("VALUE").Value));
                            }
                        }
                        catch
                        {

                        }

                        AddSendData(eSF.S5F6, sSystemByte);
                        break;
                    case "S6F2": //Trace Data Acknowledge
                        try
                        {
                            IEnumerable<XElement> items = doc.Root.Elements("ITEM");
                            foreach (var emp in items)
                            {
                                Acknowledge_SF[(int)eSF.S6F1] = Convert.ToInt32(emp.Element("ACKC").Attribute("VALUE").Value);
                            }
                        }
                        catch
                        {

                        }
                        break;
                    case "S6F12": //Event Report Acknowledge
                        try
                        {
                            Acknowledge Acknowledge = new Acknowledge();

                            Acknowledge.SystemByte = Convert.ToInt32(sSystemByte);

                            IEnumerable<XElement> items = doc.Root.Elements("ITEM");
                            foreach (var emp in items)
                            {
                                Acknowledge_SF[(int)eSF.S6F11] = Convert.ToInt32(emp.Element("ACKC").Attribute("VALUE").Value);

                                Acknowledge.CEID = Convert.ToInt32(emp.Element("CEID").Attribute("VALUE").Value);
                                Acknowledge.Ack = Convert.ToInt32(emp.Element("ACKC").Attribute("VALUE").Value);
                            }

                            if (gSeq.LD.LotStartAck.CEID == Acknowledge.CEID && gSeq.LD.LotStartAck.SystemByte == Acknowledge.SystemByte)
                            {
                                gSeq.LD.LotStartAck.Ack = Acknowledge.Ack;
                            }
                            else if (gSeq.Laser.TrayAck.CEID == Acknowledge.CEID && gSeq.Laser.TrayAck.SystemByte == Acknowledge.SystemByte)
                            {
                                gSeq.Laser.TrayAck.Ack = Acknowledge.Ack;
                            }
                        }
                        catch
                        {

                        }
                        break;
                    case "S7F19": //Current EPPD Request  
                        AddSendData(eSF.S7F20, sSystemByte);
                        break;
                    case "S7F23": //Formatted Process Program Send
                        break;
                    case "S7F24": //Formatted Process Program Acknowledge
                        break;
                    case "S7F25": //Formatted Process Program Request
                        try
                        {
                            string sLotID = string.Empty;
                            string sRecipeID = string.Empty;
                            IEnumerable<XElement> items = doc.Root.Elements("ITEM");
                            foreach (var emp in items)
                            {
                                sRecipeID = emp.Element("PPID").Attribute("VALUE").Value;
                                sLotID = emp.Element("LOTID").Attribute("VALUE").Value;
                            }

//                             if (m_LotStartLot.LotID != sLotID)
//                             {
//                                 FPP.Res = 2;
//                                 gData.SaveLog(string.Format("[MES] S7F25 Lot ID Mismatch {0}/{1}", m_LotStartLot.LotID, sLotID));
//                                 return;
//                             }
//                             if (m_LotStartLot.RecipeID != sRecipeID)
//                             {
//                                 FPP.Res = 2;
//                                 gData.SaveLog(string.Format("[MES] S7F25 Recipe ID Mismatch {0}/{1}", m_LotStartLot.RecipeID, sRecipeID));
//                                 return;
//                             }

                            FPP.Res = 1;
                            AddSendData(eSF.S7F26, sSystemByte);
                        }
                        catch
                        {

                        }
                        break;
                    case "S7F26": //Formatted Process program Data
                        break;
                    case "S7F28": //Process Program Verification Acknowledge             
                        break;
                    case "S10F1": //Terminal Request Acknowledge                         
                        break;
                    case "S10F3": //Terminal Display, Single     
                        string sText = string.Empty;
                        try
                        {
                            IEnumerable<XElement> items = doc.Root.Elements("ITEM");
                            foreach (var emp in items)
                            {
                                sText = emp.Element("TEXT").Attribute("VALUE").Value;
                            }
                            
                            gUtil.ServerMsg(sText, ServerMsgType.TerminalMsg);
                        }
                        catch
                        {

                        }
                        AddSendData(eSF.S10F4, sSystemByte, sText);
                        break;
                }
            }
            catch (Exception e)
            {
                gData.SaveLog(string.Format("[MES] Receive Fail {0} , XML : {1}  Recv : {2}", e.Message, sXML, sReceivedData));
            }
        }


        public static int AddSendData(eSF _SF, string sSystemByte = "", string sData = "")
        {
            try
            {
                if (!gUse.MES) return -1;
                if (sck_Server.GetState != States.Connected)
                {
                    gData.SaveLog(string.Format("[MES] Send Fail.. Socket is Disconnected  SF : {0} Data : {1}", _SF, sData));
                    return -1;
                }

                if (sSystemByte == "")
                {
                    nSystemByte++;

                    if (nSystemByte > 9999)
                        nSystemByte = 0;

                    sSystemByte = nSystemByte.ToString("D4");
                }

                lock (m_LockSendDataQ)
                    sSendDataQ.Enqueue(new stSendData { SF = _SF, SystemByte = sSystemByte, Data = sData });

                gData.SaveLog($"[MES] AddSendData SF : {_SF} SystemByte {sSystemByte}");
                return nSystemByte;
            }
            catch
            {
                return -1;
            }
        }
        private static void SendQueOut()
        {
            try
            {
                if (sSendDataQ.Count == 0) return;

                stSendData sDataQ = new stSendData();

                lock (m_LockSendDataQ)
                    sDataQ = sSendDataQ.Dequeue();

                SendData(sDataQ);
            }
            catch
            {
                lock (m_LockSendDataQ)
                    sSendDataQ = new Queue<stSendData>();
            }
        }
        private static bool SendData(stSendData sendData)
        {
            try
            {
                var SF = sendData.SF;
                var sSystemByte = sendData.SystemByte;
                var sData = sendData.Data;

                if (!gUse.MES) return false;

                Stopwatch sw = new Stopwatch();

                string sName = string.Empty;

                if (SF == eSF.HEARTBIT)
                {
                    string sHeartbitData = Convert.ToChar(2) + "00000000" + sSystemByte + "0" + Convert.ToChar(3);

                    sck_Server.SendData(sHeartbitData);
                    gData.SaveMESLog(string.Format("[SEND] {0}", sHeartbitData));
                    return true;
                }

                if (SF == eSF.S1F0 
                    || SF == eSF.S2F0 
                    || SF == eSF.S5F0 
                    || SF == eSF.S7F0
                    || SF == eSF.S9F0
                    || SF == eSF.S10F0) sName = "Abort Transaction";
                if (SF == eSF.S1F1) sName = "Are You There Request";
                if (SF == eSF.S1F2) sName = "Are You There Data";
                if (SF == eSF.S1F4) sName = "Selected Equipment Status Data";
                if (SF == eSF.S2F4) sName = "Link Test Response";
                if (SF == eSF.S2F18) sName = "Date Time Data";
                if (SF == eSF.S2F24) sName = "Trace Initialize Acknowledge";
                if (SF == eSF.S2F32) sName = "Date and Time Set Acknowledge";
                if (SF == eSF.S2F50) sName = "Enhanced Remote Command Acknowledge";
                if (SF == eSF.S2F61) sName = "Idle Reason Code Request";
                if (SF == eSF.S5F1) sName = "Alarm Report Send";
                if (SF == eSF.S5F6) sName = "List Alarm Data ";
                if (SF == eSF.S6F1) sName = "Trace Data Send";
                if (SF == eSF.S6F11) sName = "Event Report Send";
                if (SF == eSF.S7F20) sName = "Current EPPD Data ";
                if (SF == eSF.S7F23) sName = "Formatted Process Program Send";
                if (SF == eSF.S7F24) sName = "Formatted Process Program Acknowledge";
                if (SF == eSF.S7F25) sName = "Formatted Process Program Request";
                if (SF == eSF.S7F26) sName = "Formatted Process program Data";
                if (SF == eSF.S7F27) sName = "Process Program Verification Send";
                if (SF == eSF.S9F3) sName = "Unrecognized Stream Type";
                if (SF == eSF.S9F5) sName = "Unrecognized Function Type";
                if (SF == eSF.S9F9) sName = "Transaction Timer Timeout";
                if (SF == eSF.S9F13) sName = "Conversation Timeout";
                if (SF == eSF.S10F1) sName = "Terminal Request";
                if (SF == eSF.S10F4) sName = "Terminal Display, Single Acknowledge";         

                XDocument doc = new XDocument();

                Acknowledge_SF[(int)SF] = -1;

                string sXML = string.Empty;
                switch (SF)
                {
                    case eSF.S1F0: //Abort Transaction   
                    case eSF.S1F1: //Are You There Request  //연결 됬을 시 수행
                    case eSF.S2F0: //Abort Transaction   
                    case eSF.S2F4: //Link Test Response
                    case eSF.S2F17: //Date Time Request
                    case eSF.S2F61: //Idle Reason Code Request
                    case eSF.S5F0: //Abort Transaction   
                    case eSF.S7F0: //Abort Transaction   
                    case eSF.S9F0: //Abort Transaction   
                    case eSF.S10F0: //Abort Transaction 
                    case eSF.S9F3: //Unrecognized Stream Type
                    case eSF.S9F5: //Unrecognized Function Type
                    case eSF.S9F9: //Transaction Timer Timeout
                    case eSF.S9F13: //Conversation Timeout  
                        doc = new XDocument
                        (
                            new XElement("EIF", new XAttribute("VERSION", "2.0"), new XAttribute("ID", SF.ToString()), new XAttribute("NAME", sName),
                                new XElement("ELEMENT",
                                    new XElement("EQPID", new XAttribute("VALUE", gMC.EQPID)))
                            )
                        );
                        break;
                    case eSF.S1F2: //Are You There Data
                        doc = new XDocument
                        (
                            new XElement("EIF", new XAttribute("VERSION", "2.0"), new XAttribute("ID", SF.ToString()), new XAttribute("NAME", sName),
                                new XElement("ELEMENT",
                                    new XElement("EQPID", new XAttribute("VALUE", gMC.EQPID))),
                                new XElement("ITEM",
                                    new XElement("SOFTREV", new XAttribute("VALUE", gMC.Version)))
                            )
                        );
                        break;
                    case eSF.S1F4: //Selected Equipment Status Data
                        sXML = string.Format("<EIF VERSION=\"2.0\"  ID=\"{0}\" NAME=\"{1}\">", SF.ToString(), sName)
                                + string.Format("<ELEMENT>")
                                    + string.Format("<EQPID VALUE=\"{0}\" />", gMC.EQPID)
                                + string.Format("</ELEMENT>")
                                + string.Format("<ITEM>")
                                    + string.Format("<SVLIST COUNT=\"{0}\">", 2)
                                        + string.Format("<SV NAME=\"{0}\" VALUE=\"{1}\" />", "ControlState", (int)nControlState)
                                        + string.Format("<SV NAME=\"{0}\" VALUE=\"{1}\" />", "EquipmentState", (int)nCurrEQPState)
                                    + string.Format("</SVLIST>")
                                + string.Format("</ITEM>")
                             + string.Format("</EIF>");

                        doc = XDocument.Parse(sXML);
                        break;

                    case eSF.S2F32: //Date and Time Set Acknowledge
                        if (sData != "")
                        {
                            SYSTEMTIME systemtime = new SYSTEMTIME();

                            DateTime tmpdate = DateTime.ParseExact(sData, "yyyyMMddHHmms", null); // 서버로 부터 받아온 시간.yyyyMMddHHmms
                            tmpdate = tmpdate.AddHours(-9); //KOR timezone adjust 
                            systemtime.wDayOfWeek = (ushort)tmpdate.DayOfWeek;
                            systemtime.wMonth = (ushort)tmpdate.Month;
                            systemtime.wDay = (ushort)tmpdate.Day;
                            systemtime.wHour = (ushort)tmpdate.Hour;
                            systemtime.wMinute = (ushort)tmpdate.Minute;
                            systemtime.wSecond = (ushort)tmpdate.Second;
                            systemtime.wMilliseconds = 0;
                            // 관리자 권한으로 프로그램 실행 시 변경됨
                            var n = SetSystemTime(ref systemtime);
                        }

                        doc = new XDocument
                        (
                            new XElement("EIF", new XAttribute("VERSION", "2.0"), new XAttribute("ID", SF.ToString()), new XAttribute("NAME", sName),
                                new XElement("ELEMENT",
                                    new XElement("EQPID", new XAttribute("VALUE", gMC.EQPID))),
                                new XElement("ITEM",
                                    new XElement("ACKC", new XAttribute("VALUE", (sData == "" ? "1" : "0"))))
                                
                            )
                        );
                        break;
                    case eSF.S2F24: //Trace Initialize Acknowledge
                    case eSF.S10F4: //Terminal Display, Single Acknowledge
                        doc = new XDocument
                        (
                            new XElement("EIF", new XAttribute("VERSION", "2.0"), new XAttribute("ID", SF.ToString()), new XAttribute("NAME", sName),
                                new XElement("ELEMENT",
                                    new XElement("EQPID", new XAttribute("VALUE", gMC.EQPID))),
                                new XElement("ITEM",
                                    new XElement("ACKC", new XAttribute("VALUE", "0")))
                            )
                        );
                        break;
                    case eSF.S2F50: //Enhanced Remote Command Acknowledge
                        doc = new XDocument
                        (
                            new XElement("EIF", new XAttribute("VERSION", "2.0"), new XAttribute("ID", SF.ToString()), new XAttribute("NAME", sName),
                                new XElement("ELEMENT",
                                    new XElement("EQPID", new XAttribute("VALUE", gMC.EQPID))),
                                new XElement("ITEM",
                                    new XElement("RCMDCP",
                                        new XElement("RCMD", new XAttribute("VALUE", sData)),
                                        new XElement("CPLIST", new XAttribute("COUNT", "0")),
                                        new XElement("RESULT",
                                            new XElement("CODE", new XAttribute("VALUE", " ")),
                                            new XElement("TEXT", new XAttribute("VALUE", " ")))),
                                    new XElement("HCACK", new XAttribute("VALUE", (sData == "" ? "1" : "4"))))
                            )
                        );
                        //  0 = Acknowledge, command has been performed (OK로 간주함)
                        //  1 = Command does not exist(NG로 간주함)
                        //  2 = Cannot perform now (NG로 간주함)
                        //  3 = At least one parameter is invalid (NG로 간주함)
                        //  4 = Acknowledge(OK로 간주됨)  command will be performed with completion signaled later by an event
                        //  5 = Rejected, Already in Desired Condition (NG로 간주함)
                        //  6 = No such object exists(NG로 간주함)
                        break;
                    case eSF.S5F1: //Alarm Report Send
                        doc = new XDocument
                        (
                            new XElement("EIF", new XAttribute("VERSION", "2.0"), new XAttribute("ID", SF.ToString()), new XAttribute("NAME", sName),
                                new XElement("ELEMENT",
                                    new XElement("EQPID", new XAttribute("VALUE", gMC.EQPID))),
                                new XElement("ITEM",
                                    new XElement("ALCD", new XAttribute("VALUE", sData)),
                                    new XElement("ALID", new XAttribute("VALUE", gMC.ErrorCode)),
                                    new XElement("ALTX", new XAttribute("VALUE", gMC.ErrorName_Eng[gMC.ErrorCode])))
                            )
                        );
                        break;
                    case eSF.S5F6: //List Alarm Data
                        string sAlarmList = string.Empty;

                        foreach (var n in ListALID)
                        {
                            sAlarmList += (string.Format("<AL>")
                                            + string.Format("<ALCD VALUE=\"{0}\" />", "1")
                                            + string.Format("<ALID VALUE=\"{0}\" />", n)
                                            + string.Format("<ALTX VALUE=\"{0}\" />", gMC.ErrorName_Eng[n])
                                        + string.Format("</AL>"));
                        }

                        sXML = string.Format("<EIF VERSION=\"2.0\" ID=\"{0}\" NAME=\"{1}\">", SF.ToString(), sName)
                            + string.Format("<ELEMENT>")
                                + string.Format("<EQPID VALUE=\"{0}\" />", gMC.EQPID)
                            + string.Format("</ELEMENT>")
                            + string.Format("<ITEM>")
                                + string.Format("<ALLIST COUNT=\"{0}\">", ListALID.Count)
                                    + sAlarmList
                                + string.Format("</ALLIST>")
                            + string.Format("</ITEM>")
                         + string.Format("</EIF>");

                        doc = XDocument.Parse(sXML);
                        break;
                    case eSF.S6F1: //Trace Data Send
                        break;
                    case eSF.S6F11: //Event Report Send
                        doc = XDocument.Parse(sData);
                        break;
                    case eSF.S7F20: //Current EPPD Data 
                        doc = new XDocument
                        (
                            new XElement("EIF", new XAttribute("VERSION", "2.0"), new XAttribute("ID", SF.ToString()), new XAttribute("NAME", sName),
                                new XElement("ELEMENT",
                                    new XElement("EQPID", new XAttribute("VALUE", gMC.EQPID))),
                                new XElement("ITEM",
                                    new XElement("PPIDLIST", new XAttribute("COUNT", "1"),
                                        new XElement("PPID", new XAttribute("VALUE", gMC.LastDevice.Substring(0, gMC.LastDevice.Length - 4)))))
                                
                            )
                        );
                        break;
                    case eSF.S7F23: //Formatted Process Program Send
                        break;
                    case eSF.S7F24: //Formatted Process Program Acknowledge
                        break;
                    case eSF.S7F25: //Formatted Process Program Request
                        break;
                    case eSF.S7F26: //Formatted Process program Data
                        if (gVis.Use4DirDimensionCalc)
                        {
                            doc = new XDocument
                            (
                                new XElement("EIF", new XAttribute("VERSION", "2.0"), new XAttribute("ID", SF.ToString()), new XAttribute("NAME", sName),
                                    new XElement("ELEMENT",
                                        new XElement("EQPID", new XAttribute("VALUE", gMC.EQPID))),
                                    new XElement("ITEM",
                                        new XElement("PPID", new XAttribute("VALUE", gMC.LastDevice.Substring(0, gMC.LastDevice.Length - 4))),
                                        new XElement("MDLN", new XAttribute("VALUE", " ")),
                                        new XElement("SOFTREV", new XAttribute("VALUE", gMC.Version)),
                                        new XElement("LOTID", new XAttribute("VALUE", string.IsNullOrEmpty(gSeq.LD.m_LotStartLot.LotID) ? " " : gSeq.LD.m_LotStartLot.LotID)),
                                        new XElement("PCLIST", new XAttribute("COUNT", "13"),
                                            new XElement("LIST",
                                                new XElement("CCODE", new XAttribute("VALUE", "LASER_POWER")),
                                                new XElement("PPARM", new XAttribute("VALUE", gMC.Laser.m_Parameter.Power))),
                                            new XElement("LIST",
                                                new XElement("CCODE", new XAttribute("VALUE", "LASER_FREQUENCY")),
                                                new XElement("PPARM", new XAttribute("VALUE", gMC.Laser.m_Parameter.Frequency))),
                                            new XElement("LIST",
                                                new XElement("CCODE", new XAttribute("VALUE", "LASER_SPEED")),
                                                new XElement("PPARM", new XAttribute("VALUE", gMC.Laser.m_Parameter.Speed))),
                                            new XElement("LIST",
                                                new XElement("CCODE", new XAttribute("VALUE", "X_LOW")),
                                                new XElement("PPARM", new XAttribute("VALUE", gVis.TeachInfo[(int)eCam.Marking].DimensionSpecXLMin))),
                                            new XElement("LIST",
                                                new XElement("CCODE", new XAttribute("VALUE", "X_HIGH")),
                                                new XElement("PPARM", new XAttribute("VALUE", gVis.TeachInfo[(int)eCam.Marking].DimensionSpecXLMax))), 
                                            new XElement("LIST",
                                                new XElement("CCODE", new XAttribute("VALUE", "Y_LOW")),
                                                new XElement("PPARM", new XAttribute("VALUE", gVis.TeachInfo[(int)eCam.Marking].DimensionSpecYTMin))),
                                            new XElement("LIST",
                                                new XElement("CCODE", new XAttribute("VALUE", "Y_HIGH")),
                                                new XElement("PPARM", new XAttribute("VALUE", gVis.TeachInfo[(int)eCam.Marking].DimensionSpecYTMax))),
                                            new XElement("LIST",
                                                new XElement("CCODE", new XAttribute("VALUE", "XR_LOW")),
                                                new XElement("PPARM", new XAttribute("VALUE", gVis.TeachInfo[(int)eCam.Marking].DimensionSpecXRMin))),
                                            new XElement("LIST",
                                                new XElement("CCODE", new XAttribute("VALUE", "XR_HIGH")),
                                                new XElement("PPARM", new XAttribute("VALUE", gVis.TeachInfo[(int)eCam.Marking].DimensionSpecXRMax))),
                                            new XElement("LIST",
                                                new XElement("CCODE", new XAttribute("VALUE", "YB_LOW")),
                                                new XElement("PPARM", new XAttribute("VALUE", gVis.TeachInfo[(int)eCam.Marking].DimensionSpecYBMin))),
                                            new XElement("LIST",
                                                new XElement("CCODE", new XAttribute("VALUE", "YB_HIGH")),
                                                new XElement("PPARM", new XAttribute("VALUE", gVis.TeachInfo[(int)eCam.Marking].DimensionSpecYBMax))),
                                            new XElement("LIST",
                                                new XElement("CCODE", new XAttribute("VALUE", "X_MASTER_ROI")),
                                                new XElement("PPARM", new XAttribute("VALUE", (gVis.TeachInfo[(int)eCam.Marking].MasterROISpec.X)))),
                                            new XElement("LIST",
                                                new XElement("CCODE", new XAttribute("VALUE", "Y_MASTER_ROI")),
                                                new XElement("PPARM", new XAttribute("VALUE", (gVis.TeachInfo[(int)eCam.Marking].MasterROISpec.Y))))))

                                )
                            );
                        }
                        else
                        {
                            doc = new XDocument
                            (
                                new XElement("EIF", new XAttribute("VERSION", "2.0"), new XAttribute("ID", SF.ToString()), new XAttribute("NAME", sName),
                                    new XElement("ELEMENT",
                                        new XElement("EQPID", new XAttribute("VALUE", gMC.EQPID))),
                                    new XElement("ITEM",
                                        new XElement("PPID", new XAttribute("VALUE", gMC.LastDevice.Substring(0, gMC.LastDevice.Length - 4))),
                                        new XElement("MDLN", new XAttribute("VALUE", " ")),
                                        new XElement("SOFTREV", new XAttribute("VALUE", gMC.Version)),
                                        new XElement("LOTID", new XAttribute("VALUE", string.IsNullOrEmpty(gSeq.LD.m_LotStartLot.LotID) ? " " : gSeq.LD.m_LotStartLot.LotID)),
                                        new XElement("PCLIST", new XAttribute("COUNT", "7"),
                                            new XElement("LIST",
                                                new XElement("CCODE", new XAttribute("VALUE", "LASER_POWER")),
                                                new XElement("PPARM", new XAttribute("VALUE", gMC.Laser.m_Parameter.Power))),
                                            new XElement("LIST",
                                                new XElement("CCODE", new XAttribute("VALUE", "LASER_FREQUENCY")),
                                                new XElement("PPARM", new XAttribute("VALUE", gMC.Laser.m_Parameter.Frequency))),
                                            new XElement("LIST",
                                                new XElement("CCODE", new XAttribute("VALUE", "LASER_SPEED")),
                                                new XElement("PPARM", new XAttribute("VALUE", gMC.Laser.m_Parameter.Speed))),
                                            new XElement("LIST",
                                                new XElement("CCODE", new XAttribute("VALUE", "X_LOW")),
                                                new XElement("PPARM", new XAttribute("VALUE", gVis.TeachInfo[(int)eCam.Marking].DimensionSpecXLMin))),
                                            new XElement("LIST",
                                                new XElement("CCODE", new XAttribute("VALUE", "X_HIGH")),
                                                new XElement("PPARM", new XAttribute("VALUE", gVis.TeachInfo[(int)eCam.Marking].DimensionSpecXLMax))),
                                            new XElement("LIST",
                                                new XElement("CCODE", new XAttribute("VALUE", "Y_LOW")),
                                                new XElement("PPARM", new XAttribute("VALUE", gVis.TeachInfo[(int)eCam.Marking].DimensionSpecYTMin))),
                                            new XElement("LIST",
                                                new XElement("CCODE", new XAttribute("VALUE", "Y_HIGH")),
                                                new XElement("PPARM", new XAttribute("VALUE", gVis.TeachInfo[(int)eCam.Marking].DimensionSpecYTMax)))))

                                )
                            );
                        }
                        break;
                    case eSF.S7F27: //Process Program Verification Send
                        break;
                    case eSF.S10F1: //Terminal Request
                        break;
                }

                string sType = "1"; //1 = XML

                XmlWriterSettings settings = new XmlWriterSettings();
                settings.Indent = true;
                StringBuilder sb = new StringBuilder();
                using (XmlWriter writer = XmlTextWriter.Create(sb, settings))
                {
                    doc.WriteTo(writer);
                    writer.Flush();
                }
                string sXMLData = sb.ToString();
                string sTransport = sXMLData.Length.ToString("D8") + sSystemByte + sType;
                string sSendData = Convert.ToChar(2) + sTransport + sXMLData + Convert.ToChar(3);

                sck_Server.SendData(sSendData);

                gData.SaveMESLog(string.Format("[SEND] {0}", sSendData));
                return true;
            }
            catch
            {
                return false;
            }
        }
        public static bool OnReceivedEnhancedRemoteCommand(XDocument doc, string sRCMD)
        {
            try
            {
                if (!gUse.MES) return false;

                IEnumerable<XElement> items = doc.Root.Elements("ITEM");

                switch (sRCMD)
                {
                    case "PP_SELECT":
                        try
                        {
                            foreach (var emp in items)
                            {
                                IEnumerable<XElement> CPLIST = emp.Element("RCMDCP").Elements("CPLIST");

                                foreach (var LIST in CPLIST)
                                {
                                    IEnumerable<XElement> CPs = LIST.Elements("CP");

                                    foreach (var CP in CPs)
                                    {
                                        string sCPName = CP.Element("CPNAME").Attribute("VALUE").Value;

                                        if (sCPName == "TIME")
                                        {
                                            PP_SELECT.TIME = CP.Element("CPVAL").Attribute("VALUE").Value;
                                        }
                                        else if (sCPName == "LOTID")
                                        {
                                            PP_SELECT.LOTID = CP.Element("CPVAL").Attribute("VALUE").Value;
                                        }
                                        else if (sCPName == "RECIPEID")
                                        {
                                            PP_SELECT.RECIPEID = CP.Element("CPVAL").Attribute("VALUE").Value;
                                        }
                                    }
                                }

                                IEnumerable<XElement> RESULTS = emp.Element("RCMDCP").Elements("RESULT");

                                foreach (var r in RESULTS)
                                {
                                    PP_SELECT.CODE = r.Element("CODE").Attribute("VALUE").Value;
                                    PP_SELECT.TEXT = r.Element("TEXT").Attribute("VALUE").Value;
                                }
                            }

                            PP_SELECT.Res = 1;
                        }
                        catch
                        {

                        }
                        break;
                    case "PP_UPLOAD_CONFIRM":
                        try
                        {
                            foreach (var emp in items)
                            {
                                IEnumerable<XElement> CPLIST = emp.Element("RCMDCP").Elements("CPLIST");

                                foreach (var LIST in CPLIST)
                                {
                                    IEnumerable<XElement> CPs = LIST.Elements("CP");

                                    foreach (var CP in CPs)
                                    {
                                        string sCPName = CP.Element("CPNAME").Attribute("VALUE").Value;

                                        if (sCPName == "TIME")
                                        {
                                            PP_UPLOAD_CONFIRM.TIME = CP.Element("CPVAL").Attribute("VALUE").Value;
                                        }
                                        else if (sCPName == "LOTID")
                                        {
                                            PP_UPLOAD_CONFIRM.LOTID = CP.Element("CPVAL").Attribute("VALUE").Value;
                                        }
                                        else if (sCPName == "RECIPEID")
                                        {
                                            PP_UPLOAD_CONFIRM.RECIPEID = CP.Element("CPVAL").Attribute("VALUE").Value;
                                        }
                                    }
                                }
                            }

                            PP_UPLOAD_CONFIRM.Res = 1;
                        }
                        catch
                        {

                        }
                        break;
                    case "PP_UPLOAD_FAIL":
                        try
                        {
                            foreach (var emp in items)
                            {
                                IEnumerable<XElement> CPLIST = emp.Element("RCMDCP").Elements("CPLIST");

                                foreach (var LIST in CPLIST)
                                {
                                    IEnumerable<XElement> CPs = LIST.Elements("CP");

                                    foreach (var CP in CPs)
                                    {
                                        string sCPName = CP.Element("CPNAME").Attribute("VALUE").Value;

                                        if (sCPName == "TIME")
                                        {
                                            PP_UPLOAD_CONFIRM.TIME = CP.Element("CPVAL").Attribute("VALUE").Value;
                                        }
                                        else if (sCPName == "LOTID")
                                        {
                                            PP_UPLOAD_CONFIRM.LOTID = CP.Element("CPVAL").Attribute("VALUE").Value;
                                        }
                                        else if (sCPName == "RECIPEID")
                                        {
                                            PP_UPLOAD_CONFIRM.RECIPEID = CP.Element("CPVAL").Attribute("VALUE").Value;
                                        }
                                        else if (sCPName == "CODE")
                                        {
                                            PP_UPLOAD_CONFIRM.CODE = CP.Element("CPVAL").Attribute("VALUE").Value;
                                        }
                                        else if (sCPName == "TEXT")
                                        {
                                            PP_UPLOAD_CONFIRM.TEXT = CP.Element("CPVAL").Attribute("VALUE").Value;
                                        }
                                    }
                                }
                            }

                            if (PP_UPLOAD_CONFIRM.TEXT != "")
                                gUtil.ServerMsg(string.Format("[PP_UPLOAD_FAIL] [{0}] {1}", PP_UPLOAD_CONFIRM.CODE, PP_UPLOAD_CONFIRM.TEXT), ServerMsgType.PP_UPLOAD_CONFIRM);

                            PP_UPLOAD_CONFIRM.Res = 2;
                        }
                        catch
                        {

                        }
                        break;
                    case "LOT_START":
                        try
                        {
                            foreach (var emp in items)
                            {
                                IEnumerable<XElement> CPLIST = emp.Element("RCMDCP").Elements("CPLIST");

                                foreach (var LIST in CPLIST)
                                {
                                    IEnumerable<XElement> CPs = LIST.Elements("CP");

                                    foreach (var CP in CPs)
                                    {
                                        string sCPName = CP.Element("CPNAME").Attribute("VALUE").Value;

                                        if (sCPName == "TIME")
                                        {
                                            LOT_START.TIME = CP.Element("CPVAL").Attribute("VALUE").Value;
                                        }
                                        else if (sCPName == "LOTID")
                                        {
                                            LOT_START.LOTID = CP.Element("CPVAL").Attribute("VALUE").Value;
                                        }
                                        else if (sCPName == "RECIPEID")
                                        {
                                            LOT_START.RECIPEID = CP.Element("CPVAL").Attribute("VALUE").Value;
                                        }
                                        else if (sCPName == "EEEERCODE")
                                        {
                                            LOT_START.EEEERCODE = CP.Element("CPVAL").Attribute("VALUE").Value;
                                        }
                                        else if (sCPName == "COMPANYCODE")
                                        {
                                            LOT_START.COMPANYCODE = CP.Element("CPVAL").Attribute("VALUE").Value;
                                        }
                                        else if (sCPName == "OPERATORID")
                                        {
                                            LOT_START.OPERATORID = CP.Element("CPVAL").Attribute("VALUE").Value;
                                        }
                                        else if (sCPName == "LENSID")
                                        {
                                            LOT_START.LENSID = CP.Element("CPVAL").Attribute("VALUE").Value;
                                        }
                                        else if (sCPName == "VCMID")
                                        {
                                            LOT_START.VCMID = CP.Element("CPVAL").Attribute("VALUE").Value;
                                        }
                                        else if (sCPName == "FILTERID")
                                        {
                                            LOT_START.FILTERID = CP.Element("CPVAL").Attribute("VALUE").Value;
                                        }
                                        else if (sCPName == "FLEXID")
                                        {
                                            LOT_START.FLEXID = CP.Element("CPVAL").Attribute("VALUE").Value;
                                        }
                                        else if (sCPName == "STIFFENERID")
                                        {
                                            LOT_START.STIFFENERID = CP.Element("CPVAL").Attribute("VALUE").Value;
                                        }
                                    }
                                }

                                IEnumerable<XElement> PRODUCTLIST = emp.Element("RCMDCP").Element("MAPINFO").Elements("PRODUCTLIST");

                                foreach (var LIST in PRODUCTLIST)
                                {
                                    IEnumerable<XElement> PRODUCTs = LIST.Elements("PRODUCT");

                                    foreach (var PRODUCT in PRODUCTs)
                                    {
                                        LOT_START.PRODUCTID = PRODUCT.Element("PRODUCTID").Attribute("VALUE").Value;
                                    }
                                }
                            }

                            LOT_START.Res = 1;
                        }
                        catch
                        {
                            LOT_START.Res = 2;
                        }
                        break;
                    case "LOT_ID_FAIL":
                        try
                        {
                            foreach (var emp in items)
                            {
                                IEnumerable<XElement> CPLIST = emp.Element("RCMDCP").Elements("CPLIST");

                                foreach (var LIST in CPLIST)
                                {
                                    IEnumerable<XElement> CPs = LIST.Elements("CP");

                                    foreach (var CP in CPs)
                                    {
                                        string sCPName = CP.Element("CPNAME").Attribute("VALUE").Value;

                                        if (sCPName == "TIME")
                                        {
                                            PP_SELECT.TIME = CP.Element("CPVAL").Attribute("VALUE").Value;
                                        }
                                        else if (sCPName == "LOTID")
                                        {
                                            PP_SELECT.LOTID = CP.Element("CPVAL").Attribute("VALUE").Value;
                                        }
                                        else if (sCPName == "RECIPEID")
                                        {
                                            PP_SELECT.RECIPEID = CP.Element("CPVAL").Attribute("VALUE").Value;
                                        }
                                        else if (sCPName == "OPERATORID")
                                        {
                                            
                                        }
                                    }
                                }

                                IEnumerable<XElement> RESULTS = emp.Element("RCMDCP").Elements("RESULT");

                                foreach (var r in RESULTS)
                                {
                                    PP_SELECT.CODE = r.Element("CODE").Attribute("VALUE").Value;
                                    PP_SELECT.TEXT = r.Element("TEXT").Attribute("VALUE").Value;
                                }
                            }

                            if (PP_SELECT.TEXT != "")
                                gUtil.ServerMsg(string.Format("[LOT_ID_FAIL] [{0}] {1}", PP_SELECT.CODE, PP_SELECT.TEXT), ServerMsgType.LOT_ID_FAIL);

                            PP_SELECT.Res = 2;
                        }
                        catch
                        {

                        }
                        break;
                    case "ABORT":
                        try
                        {
                            foreach (var emp in items)
                            {
                                IEnumerable<XElement> CPLIST = emp.Element("RCMDCP").Elements("CPLIST");

                                foreach (var LIST in CPLIST)
                                {
                                    IEnumerable<XElement> CPs = LIST.Elements("CP");

                                    foreach (var CP in CPs)
                                    {
                                        string sCPName = CP.Element("CPNAME").Attribute("VALUE").Value;

                                        if (sCPName == "TIME")
                                        {
                                            ABORT.TIME = CP.Element("CPVAL").Attribute("VALUE").Value;
                                        }
                                        else if (sCPName == "LOTID")
                                        {
                                            ABORT.LOTID = CP.Element("CPVAL").Attribute("VALUE").Value;
                                        }
                                    }
                                }

                                IEnumerable<XElement> RESULTS = emp.Element("RCMDCP").Elements("RESULT");

                                foreach (var r in RESULTS)
                                {
                                    ABORT.CODE = r.Element("CODE").Attribute("VALUE").Value;
                                    ABORT.TEXT = r.Element("TEXT").Attribute("VALUE").Value;
                                }
                            }

                            if (ABORT.TEXT != "")
                                gUtil.ServerMsg(string.Format("[ABORT] [{0}] {1}", ABORT.CODE, ABORT.TEXT), ServerMsgType.ABORT);

                            ABORT.Res = 1;

                            gErr.ErrorMessage(58);
                        }
                        catch
                        {

                        }
                        break;

                    case "STOP":
                        try
                        {
                            foreach (var emp in items)
                            {
                                IEnumerable<XElement> CPLIST = emp.Element("RCMDCP").Elements("CPLIST");

                                foreach (var LIST in CPLIST)
                                {
                                    IEnumerable<XElement> CPs = LIST.Elements("CP");

                                    foreach (var CP in CPs)
                                    {
                                        string sCPName = CP.Element("CPNAME").Attribute("VALUE").Value;

                                        if (sCPName == "TIME")
                                        {
                                            STOP.TIME = CP.Element("CPVAL").Attribute("VALUE").Value;
                                        }
                                    }
                                }

                                IEnumerable<XElement> RESULTS = emp.Element("RCMDCP").Elements("RESULT");

                                foreach (var r in RESULTS)
                                {
                                    STOP.CODE = r.Element("CODE").Attribute("VALUE").Value;
                                    STOP.TEXT = r.Element("TEXT").Attribute("VALUE").Value;
                                }
                            }

                            
                            if (STOP.TEXT != "")
                                gUtil.ServerMsg(string.Format("[STOP] [{0}] {1}", STOP.CODE, STOP.TEXT), ServerMsgType.STOP);

                            gErr.ErrorMessage(59);
                            STOP.Res = 1;
                        }
                        catch
                        {

                        }
                        break;

                    case "TRAY_ID_CONFIRM":
                        try
                        {
                            foreach (var emp in items)
                            {
                                IEnumerable<XElement> CPLIST = emp.Element("RCMDCP").Elements("CPLIST");

                                foreach (var LIST in CPLIST)
                                {
                                    IEnumerable<XElement> CPs = LIST.Elements("CP");

                                    foreach (var CP in CPs)
                                    {
                                        string sCPName = CP.Element("CPNAME").Attribute("VALUE").Value;

                                        if (sCPName == "TIME")
                                        {
                                            TRAY_ID_CONFIRM.TIME = CP.Element("CPVAL").Attribute("VALUE").Value;
                                        }
                                        else if (sCPName == "LOTID")
                                        {
                                            TRAY_ID_CONFIRM.LOTID = CP.Element("CPVAL").Attribute("VALUE").Value;
                                        }
                                        else if (sCPName == "RECIPEID")
                                        {
                                            TRAY_ID_CONFIRM.RECIPEID = CP.Element("CPVAL").Attribute("VALUE").Value;
                                        }
                                        else if (sCPName == "OPERATORID")
                                        {
                                            TRAY_ID_CONFIRM.OPERATORID = CP.Element("CPVAL").Attribute("VALUE").Value;
                                        }
                                    }
                                }
                            }

                            TRAY_ID_CONFIRM.Res = 1;
                        }
                        catch
                        {

                        }
                        break;
                    case "TRAY_CANCEL":
                        try
                        {
                            foreach (var emp in items)
                            {
                                IEnumerable<XElement> CPLIST = emp.Element("RCMDCP").Elements("CPLIST");

                                foreach (var LIST in CPLIST)
                                {
                                    IEnumerable<XElement> CPs = LIST.Elements("CP");

                                    foreach (var CP in CPs)
                                    {
                                        string sCPName = CP.Element("CPNAME").Attribute("VALUE").Value;

                                        if (sCPName == "TIME")
                                        {
                                            TRAY_ID_CONFIRM.TIME = CP.Element("CPVAL").Attribute("VALUE").Value;
                                        }
                                        else if (sCPName == "LOTID")
                                        {
                                            TRAY_ID_CONFIRM.LOTID = CP.Element("CPVAL").Attribute("VALUE").Value;
                                        }
                                        else if (sCPName == "RECIPEID")
                                        {
                                            TRAY_ID_CONFIRM.RECIPEID = CP.Element("CPVAL").Attribute("VALUE").Value;
                                        }
                                        else if (sCPName == "OPERATORID")
                                        {
                                            TRAY_ID_CONFIRM.OPERATORID = CP.Element("CPVAL").Attribute("VALUE").Value;
                                        }
                                    }
                                }

                                IEnumerable<XElement> RESULTS = emp.Element("RCMDCP").Elements("RESULT");

                                foreach (var r in RESULTS)
                                {
                                    TRAY_ID_CONFIRM.CODE = r.Element("CODE").Attribute("VALUE").Value;
                                    TRAY_ID_CONFIRM.TEXT = r.Element("TEXT").Attribute("VALUE").Value;
                                }
                            }

                            if (TRAY_ID_CONFIRM.TEXT != "")
                                gUtil.ServerMsg(string.Format("[TRAY_CANCEL] [{0}] {1}", TRAY_ID_CONFIRM.CODE, TRAY_ID_CONFIRM.TEXT), ServerMsgType.TRAY_CANCEL);

                            TRAY_ID_CONFIRM.Res = 2;
                        }
                        catch
                        {

                        }
                        break;
                }
                return true;
            }
            catch
            {
                return false;
            }
        }
        /// <summary>
        /// ControlStateChange = 10101, Control State Change Report         Control State 변경되면 보고
        /// </summary>
        public static int SetControlStateChange(eControlState nState)
        {
            try
            {
                if (!gUse.MES) return -1;

                XDocument doc = new XDocument
                (
                    new XElement("EIF", new XAttribute("VERSION", "2.0"), new XAttribute("ID", "S6F11"), new XAttribute("NAME", "Event Report Send"),
                        new XElement("ELEMENT",
                            new XElement("EQPID", new XAttribute("VALUE", gMC.EQPID))),
                        new XElement("ITEM",
                            new XElement("CEID", new XAttribute("NAME", "CEID"), new XAttribute("VALUE", (int)eCEID.ControlStateChange)),
                            new XElement("RPTID", new XAttribute("NAME", "RPTID"), new XAttribute("VALUE", (int)eCEID.ControlStateChange)),
                            new XElement("DVLIST", new XAttribute("COUNT", "4"),
                                new XElement("DV", new XAttribute("NAME", "TIME"), new XAttribute("VALUE", DateTime.Now.ToString("yyyyMMddHHmms"))),
                                new XElement("DV", new XAttribute("NAME", "CONTROLSTATE"), new XAttribute("VALUE", (int)nState)),
                                new XElement("DV", new XAttribute("NAME", "REASONTEXT"), new XAttribute("VALUE", "online")),
                                new XElement("DV", new XAttribute("NAME", "OPERATORID"), new XAttribute("VALUE", gMC.OPID))))
                    )
                );

                nControlState = nState;

                return AddSendData(eSF.S6F11, "", doc.ToString());
            }
            catch
            {
                return -1;
            }
        }
        /// <summary>
        /// EquipmentStateChange = 10102,	Equipment State Change Report       Equipment State 변경되면 보고
        /// </summary>
        public static int SetEquipmentStateChange(eEQPState nEQPState)
        {
            try
            {
                if (gUse.EQPStateReportNew) return -1;

                if (nEQPState == eEQPState.Init)
                    gData.SaveStateChangeLog("Init");
                else if (nEQPState == eEQPState.Idle)
                    gData.SaveStateChangeLog("Idle");
                else if (nEQPState == eEQPState.Setup)
                    gData.SaveStateChangeLog("Setup");
                else if (nEQPState == eEQPState.Ready)
                    gData.SaveStateChangeLog("Ready");
                else if (nEQPState == eEQPState.Executing)
                    gData.SaveStateChangeLog("Run");
                else if (nEQPState == eEQPState.Pause)
                    gData.SaveStateChangeLog($"DOWN - {gMC.ErrorName_Eng[gMC.ErrorCode]}");

                if (!gUse.MES) return -1;

                nCurrEQPState = nEQPState;

                XDocument doc = new XDocument
                (
                    new XElement("EIF", new XAttribute("VERSION", "2.0"), new XAttribute("ID", "S6F11"), new XAttribute("NAME", "Event Report Send"),
                        new XElement("ELEMENT",
                            new XElement("EQPID", new XAttribute("VALUE", gMC.EQPID))),
                        new XElement("ITEM",
                            new XElement("CEID", new XAttribute("NAME", "CEID"), new XAttribute("VALUE", (int)eCEID.EquipmentStateChange)),
                            new XElement("RPTID", new XAttribute("NAME", "RPTID"), new XAttribute("VALUE", (int)eCEID.EquipmentStateChange)),
                            new XElement("DVLIST", new XAttribute("COUNT", "7"),
                                new XElement("DV", new XAttribute("NAME", "TIME"), new XAttribute("VALUE", DateTime.Now.ToString("yyyyMMddHHmms"))),
                                new XElement("DV", new XAttribute("NAME", "PREVEQPSTATE"), new XAttribute("VALUE", (int)nPrevEQPState)),
                                new XElement("DV", new XAttribute("NAME", "CONTROLSTATE"), new XAttribute("VALUE", (int)nCurrEQPState)),
                                new XElement("DV", new XAttribute("NAME", "ALARMID"), new XAttribute("VALUE", (gMC.CurrMode == CurrModeID.ID_ERROR ? gMC.ErrorCode.ToString() : ""))),
                                new XElement("DV", new XAttribute("NAME", "ALARMCODE"), new XAttribute("VALUE", (gMC.CurrMode == CurrModeID.ID_ERROR ? gMC.ErrorLevel[gMC.ErrorCode].ToString() : ""))),
                                new XElement("DV", new XAttribute("NAME", "ALARMTEXT"), new XAttribute("VALUE", (gMC.CurrMode == CurrModeID.ID_ERROR ? gMC.ErrorName_Eng[gMC.ErrorCode] : ""))),
                                new XElement("DV", new XAttribute("NAME", "OPERATORID"), new XAttribute("VALUE", gMC.OPID))))
                    )
                );

                nPrevEQPState = nCurrEQPState;

                return AddSendData(eSF.S6F11, "", doc.ToString());
            }
            catch
            {
                return -1;
            }
        }
        /// <summary>
        /// New EquipmentStateChange = 10108,	New Equipment State Change Report       Equipment State 변경되면 보고 (추가 됨)
        /// </summary>
        public static int SetNewEquipmentStateChange(eEQPStateNew eqpState)
        {
            try
            {
                if (!gUse.EQPStateReportNew) return -1;

                if (eqpState == eEQPStateNew.Down)
                    gData.SaveStateChangeLog($"DOWN - {gMC.ErrorName_Eng[gMC.ErrorCode]}");
                else
                    gData.SaveStateChangeLog((eqpState).ToString());

                if (!gUse.MES) return -1;

                string alarmCatergory = "";

                //Alarm Category
                //11 = 비가동 중 알람
                //21 = 경알람(Light Alarm)
                //31 = 품질 관련 알람(Heavy Alarm)
                //32 = 생산 관련 알람(Heavy Alarm)
                //33 = 설비 Trouble(Heavy Alarm)

                if (gMC.ErrorLevel[gMC.ErrorCode] == 1) alarmCatergory = "11";
                else if (gMC.ErrorLevel[gMC.ErrorCode] == 0) alarmCatergory = "21";
                else if (gMC.ErrorLevel[gMC.ErrorCode] == 4) alarmCatergory = "31";
                else if (gMC.ErrorLevel[gMC.ErrorCode] == 2) alarmCatergory = "32";
                else if (gMC.ErrorLevel[gMC.ErrorCode] == 3) alarmCatergory = "33";

                XDocument doc = new XDocument
                (
                    new XElement("EIF", new XAttribute("VERSION", "2.0"), new XAttribute("ID", "S6F11"), new XAttribute("NAME", "Event Report Send"),
                        new XElement("ELEMENT",
                            new XElement("EQPID", new XAttribute("VALUE", gMC.EQPID))),
                        new XElement("ITEM",
                            new XElement("CEID", new XAttribute("NAME", "CEID"), new XAttribute("VALUE", (int)eCEID.NewEquipmentStateChange)),
                            new XElement("RPTID", new XAttribute("NAME", "RPTID"), new XAttribute("VALUE", (int)eCEID.NewEquipmentStateChange)),
                            new XElement("DVLIST", new XAttribute("COUNT", "7"),
                                new XElement("DV", new XAttribute("NAME", "OPERATORID"), new XAttribute("VALUE", gMC.OPID)),
                                new XElement("DV", new XAttribute("NAME", "TIME"), new XAttribute("VALUE", DateTime.Now.ToString("yyyyMMddHHmms"))),
                                new XElement("DV", new XAttribute("NAME", "NEWEQPSTATE"), new XAttribute("VALUE", (int)eqpState)),
                                new XElement("DV", new XAttribute("NAME", "DATAQTY"), new XAttribute("VALUE", (gMC.CurrMode == CurrModeID.ID_ERROR ? "1" : "0"))),
                                new XElement("DV", new XAttribute("NAME", "ALARMID"), new XAttribute("VALUE", (gMC.CurrMode == CurrModeID.ID_ERROR ? gMC.ErrorCode.ToString() : ""))),
                                new XElement("DV", new XAttribute("NAME", "ALARMCATEGORY"), new XAttribute("VALUE", (gMC.CurrMode == CurrModeID.ID_ERROR ? alarmCatergory : ""))),
                                new XElement("DV", new XAttribute("NAME", "ALARMTEXT"), new XAttribute("VALUE", (gMC.CurrMode == CurrModeID.ID_ERROR ? gMC.ErrorName_Eng[gMC.ErrorCode] : "")))))
                    )
                );

                return AddSendData(eSF.S6F11, "", doc.ToString());
            }
            catch
            {
                return -1;
            }
        }
        /// <summary>
        /// ProcessProgramChanged = 40101,	Process Program Changed Report      Recipe 신규등록 / 삭제 / 변경 시 보고
        /// </summary>
        public static int SetProcessProgramChanged()
        {
            try
            {
                if (!gUse.MES) return -1;

                XDocument doc = new XDocument
                (
                    new XElement("EIF", new XAttribute("VERSION", "2.0"), new XAttribute("ID", "S6F11"), new XAttribute("NAME", "Event Report Send"),
                        new XElement("ELEMENT",
                            new XElement("EQPID", new XAttribute("VALUE", gMC.EQPID))),
                        new XElement("ITEM",
                            new XElement("CEID", new XAttribute("NAME", "CEID"), new XAttribute("VALUE", (int)eCEID.ProcessProgramChanged)),
                            new XElement("RPTID", new XAttribute("NAME", "RPTID"), new XAttribute("VALUE", (int)eCEID.ProcessProgramChanged)),
                            new XElement("DVLIST", new XAttribute("COUNT", "4"),
                                new XElement("DV", new XAttribute("NAME", "TIME"), new XAttribute("VALUE", DateTime.Now.ToString("yyyyMMddHHmms"))),
                                new XElement("DV", new XAttribute("NAME", "RECIPEID"), new XAttribute("VALUE", gMC.LastDevice.Substring(0, gMC.LastDevice.Length - 4))),
                                new XElement("DV", new XAttribute("NAME", "PPSTATUS"), new XAttribute("VALUE", "2")), // 1 : Deleted 2 : Edited 3 : Created"
                                new XElement("DV", new XAttribute("NAME", "OPERATORID"), new XAttribute("VALUE", gMC.OPID))))
                    )
                );
                
                return AddSendData(eSF.S6F11, "", doc.ToString());
            }
            catch
            {
                return -1;
            }
        }
        /// <summary>
        /// PPSelected = 40102,	PP-Selected Report  PP_SELECT 명령 수신 후 설비에서 수행 완료되면 보고
        /// </summary>
        public static int SetPPSelected(string sLotID)
        {
            try
            {
                if (!gUse.MES) return -1;

                XDocument doc = new XDocument
                (
                    new XElement("EIF", new XAttribute("VERSION", "2.0"), new XAttribute("ID", "S6F11"), new XAttribute("NAME", "Event Report Send"),
                        new XElement("ELEMENT",
                            new XElement("EQPID", new XAttribute("VALUE", gMC.EQPID))),
                        new XElement("ITEM",
                            new XElement("CEID", new XAttribute("NAME", "CEID"), new XAttribute("VALUE", (int)eCEID.PPSelected)),
                            new XElement("RPTID", new XAttribute("NAME", "RPTID"), new XAttribute("VALUE", (int)eCEID.PPSelected)),
                            new XElement("DVLIST", new XAttribute("COUNT", "4"),
                                new XElement("DV", new XAttribute("NAME", "TIME"), new XAttribute("VALUE", DateTime.Now.ToString("yyyyMMddHHmms"))),
                                new XElement("DV", new XAttribute("NAME", "LOTID"), new XAttribute("VALUE", sLotID)),
                                new XElement("DV", new XAttribute("NAME", "RECIPEID"), new XAttribute("VALUE", gMC.LastDevice.Substring(0, gMC.LastDevice.Length - 4))),
                                new XElement("DV", new XAttribute("NAME", "OPERATORID"), new XAttribute("VALUE", gMC.OPID))))
                    )
                );
                
                return AddSendData(eSF.S6F11, "", doc.ToString());
            }
            catch
            {
                return -1;
            }
        }
        /// <summary>
        /// PPUploadCompleted = 40103,	PP Upload Completed Report          PP_UPLOAD_CONFIRM 명령의 단순 응답
        /// </summary>
        public static int SetPPUploadCompleted(string sLotID)
        {
            try
            {
                if (!gUse.MES) return -1;

                XDocument doc = new XDocument
                (
                    new XElement("EIF", new XAttribute("VERSION", "2.0"), new XAttribute("ID", "S6F11"), new XAttribute("NAME", "Event Report Send"),
                        new XElement("ELEMENT",
                            new XElement("EQPID", new XAttribute("VALUE", gMC.EQPID))),
                        new XElement("ITEM",
                            new XElement("CEID", new XAttribute("NAME", "CEID"), new XAttribute("VALUE", (int)eCEID.PPUploadCompleted)),
                            new XElement("RPTID", new XAttribute("NAME", "RPTID"), new XAttribute("VALUE", (int)eCEID.PPUploadCompleted)),
                            new XElement("DVLIST", new XAttribute("COUNT", "4"),
                                new XElement("DV", new XAttribute("NAME", "TIME"), new XAttribute("VALUE", DateTime.Now.ToString("yyyyMMddHHmms"))),
                                new XElement("DV", new XAttribute("NAME", "LOTID"), new XAttribute("VALUE", sLotID)),
                                new XElement("DV", new XAttribute("NAME", "RECIPEID"), new XAttribute("VALUE", gMC.LastDevice.Substring(0, gMC.LastDevice.Length - 4))),
                                new XElement("DV", new XAttribute("NAME", "OPERATORID"), new XAttribute("VALUE", gMC.OPID))))
                    )
                );
                
                return AddSendData(eSF.S6F11, "", doc.ToString());
            }
            catch
            {
                return -1;
            }
        }
        /// <summary>
        /// LotProcessingStarted = 20101,	Lot Processing Started Report	    Lot Start 이벤트 보고 (MGZ 장착설비)
        /// </summary>
        public static int SetLotProcessingStarted(LotInfo Lot)
        {
            try
            {
                if (!gUse.MES) return -1;

                XDocument doc = new XDocument
                (
                    new XElement("EIF", new XAttribute("VERSION", "2.0"), new XAttribute("ID", "S6F11"), new XAttribute("NAME", "Event Report Send"),
                        new XElement("ELEMENT",
                            new XElement("EQPID", new XAttribute("VALUE", gMC.EQPID))),
                        new XElement("ITEM",
                            new XElement("CEID", new XAttribute("NAME", "CEID"), new XAttribute("VALUE", (int)eCEID.LotProcessingStarted)),
                            new XElement("RPTID", new XAttribute("NAME", "RPTID"), new XAttribute("VALUE", (int)eCEID.LotProcessingStarted)),
                            new XElement("DVLIST", new XAttribute("COUNT", "5"),
                                new XElement("DV", new XAttribute("NAME", "TIME"), new XAttribute("VALUE", DateTime.Now.ToString("yyyyMMddHHmms"))),
                                new XElement("DV", new XAttribute("NAME", "LOTID"), new XAttribute("VALUE", Lot.LotID)),
                                new XElement("DV", new XAttribute("NAME", "RECIPEID"), new XAttribute("VALUE", gMC.LastDevice.Substring(0, gMC.LastDevice.Length - 4))),
                                new XElement("DV", new XAttribute("NAME", "TOTALQTY"), new XAttribute("VALUE", Lot.QtyTotal)),
                                new XElement("DV", new XAttribute("NAME", "OPERATORID"), new XAttribute("VALUE", gMC.OPID))))
                    )
                );
                
                return AddSendData(eSF.S6F11, "", doc.ToString());
            }
            catch
            {
                return -1;
            }
        }
        /// <summary>
        /// LotProcessingCompleted = 20102,	Lot Processing Completed Report	    Lot Completed 이벤트 보고 (MGZ 장착설비)
        /// </summary>
        public static int SetLotProcessingCompleted(LotInfo Lot)
        {
            try
            {
                if (!gUse.MES) return -1;

                XDocument doc = new XDocument
                (
                    new XElement("EIF", new XAttribute("VERSION", "2.0"), new XAttribute("ID", "S6F11"), new XAttribute("NAME", "Event Report Send"),
                        new XElement("ELEMENT",
                            new XElement("EQPID", new XAttribute("VALUE", gMC.EQPID))),
                        new XElement("ITEM",
                            new XElement("CEID", new XAttribute("NAME", "CEID"), new XAttribute("VALUE", (int)eCEID.LotProcessingCompleted)),
                            new XElement("RPTID", new XAttribute("NAME", "RPTID"), new XAttribute("VALUE", (int)eCEID.LotProcessingCompleted)),
                            new XElement("DVLIST", new XAttribute("COUNT", "9"),
                                new XElement("DV", new XAttribute("NAME", "TIME"), new XAttribute("VALUE", DateTime.Now.ToString("yyyyMMddHHmms"))),
                                new XElement("DV", new XAttribute("NAME", "LOTID"), new XAttribute("VALUE", Lot.LotID)),
                                new XElement("DV", new XAttribute("NAME", "RECIPEID"), new XAttribute("VALUE", gMC.LastDevice.Substring(0, gMC.LastDevice.Length - 4))),
                                new XElement("DV", new XAttribute("NAME", "TOTALQTY"), new XAttribute("VALUE", Lot.QtyTotal)),
                                new XElement("DV", new XAttribute("NAME", "INQTY"), new XAttribute("VALUE", Lot.QtyIn)),
                                new XElement("DV", new XAttribute("NAME", "OUTQTY"), new XAttribute("VALUE", Lot.QtyMarking)),
                                new XElement("DV", new XAttribute("NAME", "NGQTY"), new XAttribute("VALUE", Lot.QtyNG)),
                                new XElement("DV", new XAttribute("NAME", "DATAQTY"), new XAttribute("VALUE", "0")),
                                new XElement("DV", new XAttribute("NAME", "OPERATORID"), new XAttribute("VALUE", gMC.OPID))))
                    )
                );
                
                return AddSendData(eSF.S6F11, "", doc.ToString());
            }
            catch
            {
                return -1;
            }
        }
        /// <summary>
        /// Canceled = 20103,	Canceled Report 작업 취소 시 보고
        /// </summary>
        public static int SetCanceled(string sID, string sCancelType = "L", string sCancelMode = "H")
        {
            try
            {
                if (!gUse.MES) return -1;

                XDocument doc = new XDocument
                (
                    new XElement("EIF", new XAttribute("VERSION", "2.0"), new XAttribute("ID", "S6F11"), new XAttribute("NAME", "Event Report Send"),
                        new XElement("ELEMENT",
                            new XElement("EQPID", new XAttribute("VALUE", gMC.EQPID))),
                        new XElement("ITEM",
                            new XElement("CEID", new XAttribute("NAME", "CEID"), new XAttribute("VALUE", (int)eCEID.Canceled)),
                            new XElement("RPTID", new XAttribute("NAME", "RPTID"), new XAttribute("VALUE", (int)eCEID.Canceled)),
                            new XElement("DVLIST", new XAttribute("COUNT", "5"),
                                new XElement("DV", new XAttribute("NAME", "TIME"), new XAttribute("VALUE", DateTime.Now.ToString("yyyyMMddHHmms"))),
                                new XElement("DV", new XAttribute("NAME", "CANCELTYPE"), new XAttribute("VALUE", sCancelType)), //"[Cancel Type] M: Material L: Lot R: Recipe"
                                new XElement("DV", new XAttribute("NAME", "ID"), new XAttribute("VALUE", sID)),
                                new XElement("DV", new XAttribute("NAME", "CANCELMODE"), new XAttribute("VALUE", sCancelMode)),  //H : Host O: Operator
                                new XElement("DV", new XAttribute("NAME", "OPERATORID"), new XAttribute("VALUE", gMC.OPID))))
                    )
                );
                
                return AddSendData(eSF.S6F11, "", doc.ToString());
            }
            catch
            {
                return -1;
            }
        }
        /// <summary>
        /// Aborted = 20104,	Aborted Report  Tray Processing 이후 작업 취소(Abort) 시 보고
        /// </summary>
        public static int SetAborted(string sLotID)
        {
            try
            {
                if (!gUse.MES) return -1;

                XDocument doc = new XDocument
                (
                    new XElement("EIF", new XAttribute("VERSION", "2.0"), new XAttribute("ID", "S6F11"), new XAttribute("NAME", "Event Report Send"),
                        new XElement("ELEMENT",
                            new XElement("EQPID", new XAttribute("VALUE", gMC.EQPID))),
                        new XElement("ITEM",
                            new XElement("CEID", new XAttribute("NAME", "CEID"), new XAttribute("VALUE", (int)eCEID.Aborted)),
                            new XElement("RPTID", new XAttribute("NAME", "RPTID"), new XAttribute("VALUE", (int)eCEID.Aborted)),
                            new XElement("DVLIST", new XAttribute("COUNT", "3"),
                                new XElement("DV", new XAttribute("NAME", "TIME"), new XAttribute("VALUE", DateTime.Now.ToString("yyyyMMddHHmms"))),
                                new XElement("DV", new XAttribute("NAME", "LOTID"), new XAttribute("VALUE", sLotID)),
                                new XElement("DV", new XAttribute("NAME", "OPERATORID"), new XAttribute("VALUE", gMC.OPID))))
                    )
                );
                
                return AddSendData(eSF.S6F11, "", doc.ToString());
            }
            catch
            {
                return -1;
            }
        }
        /// <summary>
        /// LotID = 20106,	Lot ID Report  Magazine Barcode를 Scan하면 보고
        /// </summary>
        public static int SetLotID(string sLotID)
        {
            try
            {
                if (!gUse.MES) return -1;

                XDocument doc = new XDocument
                (
                    new XElement("EIF", new XAttribute("VERSION", "2.0"), new XAttribute("ID", "S6F11"), new XAttribute("NAME", "Event Report Send"),
                        new XElement("ELEMENT",
                            new XElement("EQPID", new XAttribute("VALUE", gMC.EQPID))),
                        new XElement("ITEM",
                            new XElement("CEID", new XAttribute("NAME", "CEID"), new XAttribute("VALUE", (int)eCEID.LotID)),
                            new XElement("RPTID", new XAttribute("NAME", "RPTID"), new XAttribute("VALUE", (int)eCEID.LotID)),
                            new XElement("DVLIST", new XAttribute("COUNT", "4"),
                                new XElement("DV", new XAttribute("NAME", "TIME"), new XAttribute("VALUE", DateTime.Now.ToString("yyyyMMddHHmms"))),
                                new XElement("DV", new XAttribute("NAME", "LOTID"), new XAttribute("VALUE", sLotID)),
                                new XElement("DV", new XAttribute("NAME", "RECIPEID"), new XAttribute("VALUE", gMC.LastDevice.Substring(0, gMC.LastDevice.Length - 4))),
                                new XElement("DV", new XAttribute("NAME", "OPERATORID"), new XAttribute("VALUE", gMC.OPID))))
                    )
                );
                
                return AddSendData(eSF.S6F11, "", doc.ToString());
            }
            catch
            {
                return -1;
            }
        }
        /// <summary>
        /// TrayID = 20301,	Tray ID Report  Tray ID를 Reading 시 보고
        /// </summary>
        public static int SetTrayIDReport(string sLotID, string sTrayID)
        {
            try
            {
                if (!gUse.MES) return -1;

                XDocument doc = new XDocument
                (
                    new XElement("EIF", new XAttribute("VERSION", "2.0"), new XAttribute("ID", "S6F11"), new XAttribute("NAME", "Event Report Send"),
                        new XElement("ELEMENT",
                            new XElement("EQPID", new XAttribute("VALUE", gMC.EQPID))),
                        new XElement("ITEM",
                            new XElement("CEID", new XAttribute("NAME", "CEID"), new XAttribute("VALUE", (int)eCEID.TrayID)),
                            new XElement("RPTID", new XAttribute("NAME", "RPTID"), new XAttribute("VALUE", (int)eCEID.TrayID)),
                            new XElement("DVLIST", new XAttribute("COUNT", "5"),
                                new XElement("DV", new XAttribute("NAME", "TIME"), new XAttribute("VALUE", DateTime.Now.ToString("yyyyMMddHHmms"))),
                                new XElement("DV", new XAttribute("NAME", "LOTID"), new XAttribute("VALUE", sLotID)),
                                new XElement("DV", new XAttribute("NAME", "TRAYID"), new XAttribute("VALUE", sTrayID)),
                                new XElement("DV", new XAttribute("NAME", "RECIPEID"), new XAttribute("VALUE", gMC.LastDevice.Substring(0, gMC.LastDevice.Length - 4))),
                                new XElement("DV", new XAttribute("NAME", "OPERATORID"), new XAttribute("VALUE", gMC.OPID))))
                    )
                );
                
                return AddSendData(eSF.S6F11, "", doc.ToString());
            }
            catch
            {
                return -1;
            }
        }
        /// <summary>
        /// TrayProcessingStarted = 20302,    Tray Processing Started Report      Tray 작업 시작 시 보고
        /// </summary>
        public static int SetTrayProcessingStarted(string sLotID, string sTrayID)
        {
            try
            {
                if (!gUse.MES) return -1;

                XDocument doc = new XDocument
                (
                    new XElement("EIF", new XAttribute("VERSION", "2.0"), new XAttribute("ID", "S6F11"), new XAttribute("NAME", "Event Report Send"),
                        new XElement("ELEMENT",
                            new XElement("EQPID", new XAttribute("VALUE", gMC.EQPID))),
                        new XElement("ITEM",
                            new XElement("CEID", new XAttribute("NAME", "CEID"), new XAttribute("VALUE", (int)eCEID.TrayProcessingStarted)),
                            new XElement("RPTID", new XAttribute("NAME", "RPTID"), new XAttribute("VALUE", (int)eCEID.TrayProcessingStarted)),
                            new XElement("DVLIST", new XAttribute("COUNT", "4"),
                                new XElement("DV", new XAttribute("NAME", "TIME"), new XAttribute("VALUE", DateTime.Now.ToString("yyyyMMddHHmms"))),
                                new XElement("DV", new XAttribute("NAME", "LOTID"), new XAttribute("VALUE", sLotID)),
                                new XElement("DV", new XAttribute("NAME", "TRAYID"), new XAttribute("VALUE", sTrayID)),
                                new XElement("DV", new XAttribute("NAME", "OPERATORID"), new XAttribute("VALUE", gMC.OPID))))
                    )
                );
                
                return AddSendData(eSF.S6F11, "", doc.ToString());
            }
            catch
            {
                return -1;
            }
        }
        /// <summary>
        /// TrayProcessingCompleted = 20303,  Tray Processing Completed Report    Tray 작업 완료 시 보고
        /// </summary>
        public static int SetTrayProcessingCompleted(TrayInfo Tray)
        {
            try
            {
                if (!gUse.MES) return -1;

                string sUnitResult = string.Empty;
                int nQtyTotal = (int)(gDevice.XTray * gDevice.YTray);
                int nQtyIn = 0;
                int nQtyOut = 0;
                int nQtyNG = 0;

                int nCnt = 1;
                foreach (var Unit in Tray.Unit)
                {
                    // 빈 포켓, 바코드 없음, 작업 대기중인 포켓은 EMPTY로 처리
                    if (Unit.On == 0 || string.IsNullOrEmpty(Unit.Barcode) || Unit.On == 1)
                    {
                        sUnitResult += (string.Format("<DV NAME=\"POCKETID{0}\" VALUE=\"{1}\" />", nCnt, Unit.DeviceNo + 1)
                                      + string.Format("<DV NAME=\"PRODUCTID{0}\" VALUE=\"{1}\" />", nCnt, Unit.Barcode)
                                      + string.Format("<DV NAME=\"RESULT{0}\" VALUE=\"{1}\" />", nCnt, "EMPTY")
                                      + string.Format("<DV NAME=\"NGCODE{0}\" VALUE=\"{1}\" />", nCnt, "")
                                      + string.Format("<DV NAME=\"X_RESULT{0}\" VALUE=\"{1}\" />", nCnt, Unit.Dimension.X)
                                      + string.Format("<DV NAME=\"Y_RESULT{0}\" VALUE=\"{1}\" />", nCnt, Unit.Dimension.Y));
                    }
                    else if (Unit.On == 2)
                    {
                        sUnitResult += (string.Format("<DV NAME=\"POCKETID{0}\" VALUE=\"{1}\" />", nCnt, Unit.DeviceNo + 1)
                                      + string.Format("<DV NAME=\"PRODUCTID{0}\" VALUE=\"{1}\" />", nCnt, Unit.Barcode)
                                      + string.Format("<DV NAME=\"RESULT{0}\" VALUE=\"{1}\" />", nCnt, "OK")
                                      + string.Format("<DV NAME=\"NGCODE{0}\" VALUE=\"{1}\" />", nCnt, "")
                                      + string.Format("<DV NAME=\"X_RESULT{0}\" VALUE=\"{1}\" />", nCnt, Unit.Dimension.X)
                                      + string.Format("<DV NAME=\"Y_RESULT{0}\" VALUE=\"{1}\" />", nCnt, Unit.Dimension.Y));
                        nQtyIn++;
                    }
                    // 그 외의 경우 (Unit.On > 2 등)
                    else
                    {
                        sUnitResult += (string.Format("<DV NAME=\"POCKETID{0}\" VALUE=\"{1}\" />", nCnt, Unit.DeviceNo + 1)
                                      + string.Format("<DV NAME=\"PRODUCTID{0}\" VALUE=\"{1}\" />", nCnt, Unit.Barcode)
                                      + string.Format("<DV NAME=\"RESULT{0}\" VALUE=\"{1}\" />", nCnt, "NG")
                                      + string.Format("<DV NAME=\"NGCODE{0}\" VALUE=\"{1}\" />", nCnt, "R")
                                      + string.Format("<DV NAME=\"X_RESULT{0}\" VALUE=\"{1}\" />", nCnt, Unit.Dimension.X)
                                      + string.Format("<DV NAME=\"Y_RESULT{0}\" VALUE=\"{1}\" />", nCnt, Unit.Dimension.Y));
                        nQtyNG++;
                    }
                    nCnt++;
                }

                nQtyOut = nQtyIn + nQtyNG;

                string sXML = string.Format("<EIF VERSION=\"2.0\" ID=\"S6F11\" NAME=\"Event Report Send\">")
                    + string.Format("<ELEMENT>")
                        + string.Format("<EQPID VALUE=\"{0}\" />", gMC.EQPID)
                    + string.Format("</ELEMENT>")
                    + string.Format("<ITEM>")
                        + string.Format("<CEID NAME=\"CEID\" VALUE=\"{0}\" />", (int)eCEID.TrayProcessingCompleted)
                        + string.Format("<RPTID NAME=\"RPTID\" VALUE=\"{0}\" />", (int)eCEID.TrayProcessingCompleted)
                        + string.Format("<DVLIST COUNT=\"{0}\">", 10 + (Tray.Unit.Length * 6))
                            + string.Format("<DV NAME=\"TIME\" VALUE=\"{0}\" />", DateTime.Now.ToString("yyyyMMddHHmms"))
                            + string.Format("<DV NAME=\"LOTID\" VALUE=\"{0}\" />", Tray.LotID)
                            + string.Format("<DV NAME=\"TRAYID\" VALUE=\"{0}\" />", Tray.TrayID)
                            + string.Format("<DV NAME=\"TOTALQTY\" VALUE=\"{0}\" />", nQtyTotal)
                            + string.Format("<DV NAME=\"INQTY\" VALUE=\"{0}\" />", nQtyIn)
                            + string.Format("<DV NAME=\"OUTQTY\" VALUE=\"{0}\" />", nQtyOut)
                            + string.Format("<DV NAME=\"NGQTY\" VALUE=\"{0}\" />", nQtyNG)
                            + string.Format("<DV NAME=\"JUDGE\" VALUE=\"{0}\" />", "OK") //OK / NG
                            + string.Format("<DV NAME=\"PRODUCTQTY\" VALUE=\"{0}\" />", nQtyIn)
                            + sUnitResult
                            + string.Format("<DV NAME=\"OPERATORID\" VALUE=\"{0}\" />", gMC.OPID)
                        + string.Format("</DVLIST>")
                    + string.Format("</ITEM>")
                 + string.Format("</EIF>");

                return AddSendData(eSF.S6F11, "", sXML);
            }
            catch
            {
                return -1;
            }
        }

        /// <summary>
        /// IdleReasonSet = 50101,	Idle Reason Report    비가동 사유,  트레이 마킹기는 미사용
        /// </summary>
        /// <param name="sReasonCode"></param>
        /// <param name="sStartTime">yyyyMMddHHmmss</param>
        /// <param name="sEndTime">yyyyMMddHHmmss</param>
        /// <returns></returns>
        public static int SetIdleReason(string sReasonCode, string sStartTime, string sEndTime)
        {
            try
            {
                if (!gUse.MES) return -1;

                XDocument doc = new XDocument
                (
                    new XElement("EIF", new XAttribute("VERSION", "2.0"), new XAttribute("ID", "S6F11"), new XAttribute("NAME", "Event Report Send"),
                        new XElement("ELEMENT",
                            new XElement("EQPID", new XAttribute("VALUE", gMC.EQPID))),
                        new XElement("ITEM",
                            new XElement("CEID", new XAttribute("NAME", "CEID"), new XAttribute("VALUE", (int)eCEID.IdleReason)),
                            new XElement("RPTID", new XAttribute("NAME", "RPTID"), new XAttribute("VALUE", (int)eCEID.IdleReason)),
                            new XElement("DVLIST", new XAttribute("COUNT", "5"),
                                new XElement("DV", new XAttribute("NAME", "TIME"), new XAttribute("VALUE", DateTime.Now.ToString("yyyyMMddHHmmss"))),
                                new XElement("DV", new XAttribute("NAME", "OPERATORID"), new XAttribute("VALUE", gMC.OPID)),
                                new XElement("DV", new XAttribute("NAME", "STARTTIME"), new XAttribute("VALUE", sStartTime)),
                                new XElement("DV", new XAttribute("NAME", "ENDTIME"), new XAttribute("VALUE", sEndTime)),
                                new XElement("DV", new XAttribute("NAME", "REASONCODE"), new XAttribute("VALUE", sReasonCode))
                            )
                        )
                    )
                );

                return AddSendData(eSF.S6F11, "", doc.ToString());
            }
            catch
            {
                return -1;
            }
        }
        /// <summary>
        /// IdleReasonSet = 50102,	Idle Reason Set Report    설비에 설정된 시간을 초과하는 경우 보고 (설비 비가동 시작시간 / 종료시간 / 사유)
        /// </summary>
        public static int SetIdleReasonSet(string sReasonCode, string sStartTime)
        {
            try
            {
                if (!gUse.MES) return -1;

                XDocument doc = new XDocument
                (
                    new XElement("EIF", new XAttribute("VERSION", "2.0"), new XAttribute("ID", "S6F11"), new XAttribute("NAME", "Event Report Send"),
                        new XElement("ELEMENT",
                            new XElement("EQPID", new XAttribute("VALUE", gMC.EQPID))),
                        new XElement("ITEM",
                            new XElement("CEID", new XAttribute("NAME", "CEID"), new XAttribute("VALUE", (int)eCEID.IdleReasonSet)),
                            new XElement("RPTID", new XAttribute("NAME", "RPTID"), new XAttribute("VALUE", (int)eCEID.IdleReasonSet)),
                            new XElement("DVLIST", new XAttribute("COUNT", "3"),
                                new XElement("DV", new XAttribute("NAME", "TIME"), new XAttribute("VALUE", sStartTime)),
                                new XElement("DV", new XAttribute("NAME", "REASONCODE"), new XAttribute("VALUE", sReasonCode)),
                                new XElement("DV", new XAttribute("NAME", "OPERATORID"), new XAttribute("VALUE", gMC.OPID))))
                    )
                );
                
                return AddSendData(eSF.S6F11, "", doc.ToString());
            }
            catch
            {
                return -1;
            }
        }
        /// <summary>
        /// IdleReasonReset = 50103,	Idle Reason Reset Report    설비에 설정된 시간을 초과하는 경우 보고 (설비 비가동 시작시간 / 종료시간 / 사유)
        /// </summary>
        public static int SetIdleReasonReset(string sReasonCode)
        {
            try
            {
                if (!gUse.MES) return -1;

                XDocument doc = new XDocument
                (
                    new XElement("EIF", new XAttribute("VERSION", "2.0"), new XAttribute("ID", "S6F11"), new XAttribute("NAME", "Event Report Send"),
                        new XElement("ELEMENT",
                            new XElement("EQPID", new XAttribute("VALUE", gMC.EQPID))),
                        new XElement("ITEM",
                            new XElement("CEID", new XAttribute("NAME", "CEID"), new XAttribute("VALUE", (int)eCEID.IdleReasonReset)),
                            new XElement("RPTID", new XAttribute("NAME", "RPTID"), new XAttribute("VALUE", (int)eCEID.IdleReasonReset)),
                            new XElement("DVLIST", new XAttribute("COUNT", "3"),
                                new XElement("DV", new XAttribute("NAME", "TIME"), new XAttribute("VALUE", DateTime.Now.ToString("yyyyMMddHHmms"))),
                                new XElement("DV", new XAttribute("NAME", "REASONCODE"), new XAttribute("VALUE", sReasonCode)),
                                new XElement("DV", new XAttribute("NAME", "OPERATORID"), new XAttribute("VALUE", gMC.OPID))))
                    )
                );
                
                return AddSendData(eSF.S6F11, "", doc.ToString());
            }
            catch
            {
                return -1;
            }
        }
        /// <summary>
        /// Conversation Timeout S9F13,	S6F11 응답 시간 초과 시 보고
        /// </summary>
        public static int SetConversationTimeout()
        {
            try
            {
                if (!gUse.MES) return -1;

                return AddSendData(eSF.S9F13);
            }
            catch
            {
                return -1;
            }
        }
        /// <summary>
        /// SetAlarm S5F1,	알람 발생 시 보고
        /// </summary>
        public static int SetAlarm()
        {
            try
            {
                if (!gUse.MES) return -1;

                //LGIT Alarm Category    
                //11 = 비가동 중 알람
                //21 = 경알람 (Light Alarm)
                //31 = 품질 관련 알람 (Heavy Alarm)
                //32 = 생산 관련 알람 (Heavy Alarm)
                //33 = 설비 Trouble (Heavy Alarm)
                //알람 카테고리에서 128 더하면 Set

                string sData = "";

                if (gMC.ErrorLevel[gMC.ErrorCode] == 1) sData = (11 + 128).ToString();
                else if (gMC.ErrorLevel[gMC.ErrorCode] == 2) sData = (21 + 128).ToString();
                else sData = (33 + 128).ToString();

                return AddSendData(eSF.S5F1, "", sData);
            }
            catch
            {
                return -1;
            }
        }
        /// <summary>
        /// SetAlarm S5F1,	알람 해제 시 보고
        /// </summary>
        public static int SetAlarmReset()
        {
            try
            {
                if (!gUse.MES) return -1;

                //LGIT Alarm Category    
                //11 = 비가동 중 알람
                //21 = 경알람 (Light Alarm)
                //31 = 품질 관련 알람 (Heavy Alarm)
                //32 = 생산 관련 알람 (Heavy Alarm)
                //33 = 설비 Trouble (Heavy Alarm)
                //알람 카테고리에서 128 더하면 Set
                string sData = "";

                if (gMC.ErrorLevel[gMC.ErrorCode] == 1) sData = (11).ToString();
                else if (gMC.ErrorLevel[gMC.ErrorCode] == 2) sData = (21).ToString();
                else sData = (33).ToString();

                return AddSendData(eSF.S5F1, "", sData);
            }
            catch
            {
                return -1;
            }
        }
    }
} 
