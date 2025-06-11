using System;
namespace Macro
{
    public enum eIOBoardType
    {
        AlphaMotion_MotionNet = 0,
        AlphaMotion_DigitalPro = 1,
        Ajin_ECAT = 2,
        Paix = 3
    }

    public class gIO
    {
        public static eIOBoardType m_nBoardType = eIOBoardType.AlphaMotion_DigitalPro;
        public static int m_nMaxInput = 32;
        public static int m_nMaxOutput = 16;
        public static int m_nStartStNo = 0;
        public static ushort m_nCARDNO = 1;
        // AlphaMotion_MotionNet 만 사용
        public static int m_nBoardSpeed = AlphaMotion_MotionNet.TMC_COMM_SPEED10;


        public static bool NetCycleBegin()
        {
            bool bRet = true;
            int nCon = m_nCARDNO; //Device ID가 0번

            AlphaMotion_MotionNet.nmiSetCommSpeed(m_nCARDNO, m_nBoardSpeed);
            // 시스템 통신 시작
            int nRet = AlphaMotion_MotionNet.nmiSysComm(nCon);

            if (nRet != AlphaMotion_MotionNet.TMC_RV_OK)
            {
                bRet = false;
            }
            else
            {
                // 사이클릭 통신 시작
                nRet = AlphaMotion_MotionNet.nmiCyclicBegin(nCon);

                if (nRet == AlphaMotion_MotionNet.TMC_RV_OK)
                {
                    AlphaMotion_MotionNet.nmiConParamLoad();
                }
                else
                {
                    bRet = false;
                }
            }
            return !bRet;
        }

        public static uint GetCyclicStatus()
        {
            uint nStatus = 0;
            int nCon = m_nCARDNO; //Device ID가 0번

            if (m_nBoardType == eIOBoardType.AlphaMotion_MotionNet)
                AlphaMotion_MotionNet.nmiGetCyclicStatus(nCon, ref nStatus);
            else
                nStatus = 1;

            return nStatus;
        }
        public static bool Close()
        {
            AlphaMotion_MotionNet.nmiCyclicEnd(m_nCARDNO);
            return true;
        }

        //*************************************************************
        //'                   GET INPUT
        //*************************************************************
        public static bool GetInPort(int PortNo)
        {
            if (gMC.BoardFail) return false;

            int m_nStNo = 0;
            int m_nPortNo = 0;
            uint m_npData = 0;

            if (m_nBoardType == eIOBoardType.AlphaMotion_MotionNet)
            {
                m_nStNo = PortNo / 16;
                m_nPortNo = PortNo % 16;

                AlphaMotion_MotionNet.nmiDiGetBit(m_nCARDNO, m_nStartStNo + m_nStNo, m_nPortNo, ref m_npData);

                if (m_npData == 1)
                    return true;
                else
                    return false;
            }
            else if (m_nBoardType == eIOBoardType.AlphaMotion_DigitalPro)
            {
                ushort m_nData = 0;
                m_nPortNo = PortNo;
                AlphaMotion_MotionPro.AIO_GetDIBit((ushort)AXIS.CARDNO, (ushort)m_nPortNo, ref m_nData);

                if (m_nData == 1)
                    return true;
                else
                    return false;
            }
            else if (m_nBoardType == eIOBoardType.Ajin_ECAT)
            {
                m_nStNo = BoardInfo.m_InStationPort[PortNo].StNo;
                m_nPortNo = BoardInfo.m_InStationPort[PortNo].PortNo;

                Ajin.AxdiReadInportBit(m_nStNo, m_nPortNo, ref m_npData);
                if (m_npData == 1)
                    return true;
                else
                    return false;
            }
            else if (m_nBoardType == eIOBoardType.Paix)
            {
                m_nStNo = BoardInfo.m_InStationPort[PortNo].StNo;
                m_nPortNo = BoardInfo.m_InStationPort[PortNo].PortNo;

                short[] pnInStatus = new short[64];
                NMC2.nmc_GetDIOInput(Convert.ToInt16(m_nStNo), pnInStatus);

                if (pnInStatus[m_nPortNo] == 1)
                    return true;
                else
                    return false;
            }
            return false;
        }

        //*************************************************************
        //'                   GET OUTPUT
        //*************************************************************
        public static bool GetOutPort(int PortNo)
        {
            if (gMC.BoardFail) return false;

            int m_nStNo = 0;
            int m_nPortNo = 0;
            uint m_npData = 0;

            if (m_nBoardType == eIOBoardType.AlphaMotion_MotionNet)
            {
                m_nStNo = PortNo / 16;
                m_nPortNo = PortNo % 16;

                AlphaMotion_MotionNet.nmiDoGetBit(m_nCARDNO, m_nStartStNo + m_nStNo, m_nPortNo, ref m_npData);

                if (m_npData == 1)
                    return true;
                else
                    return false;
            }
            else if (m_nBoardType == eIOBoardType.AlphaMotion_DigitalPro)
            {
                m_nPortNo = PortNo;
                ushort m_nData = 0;

                AlphaMotion_MotionPro.AIO_GetDOBit(AXIS.CARDNO, (ushort)m_nPortNo, ref m_nData);

                if (m_nData == 1)
                    return true;
                else
                    return false;
            }
            else if (m_nBoardType == eIOBoardType.Ajin_ECAT)
            {
                m_nStNo = BoardInfo.m_OutStationPort[PortNo].StNo;
                m_nPortNo = BoardInfo.m_OutStationPort[PortNo].PortNo;

                Ajin.AxdoReadOutportBit(m_nStNo, m_nPortNo, ref m_npData);

                if (m_npData == 1)
                    return true;
                else
                    return false;
            }
            else if (m_nBoardType == eIOBoardType.Paix)
            {
                m_nStNo = BoardInfo.m_OutStationPort[PortNo].StNo;
                m_nPortNo = BoardInfo.m_OutStationPort[PortNo].PortNo;

                short[] pnOutStatus = new short[64];
                NMC2.nmc_GetDIOOutput(Convert.ToInt16(m_nStNo), pnOutStatus);

                if (pnOutStatus[m_nPortNo] == 1)
                    return true;
                else
                    return false;
            }
            return false;
        }

        //*************************************************************
        //'                   SET OUTPUT
        //*************************************************************
        public static void OutPort(int PortNo, bool Value)
        {
            if (gMC.BoardFail) return;

            int m_nStNo = 0;
            int m_nPortNo = 0;

            if (m_nBoardType == eIOBoardType.AlphaMotion_MotionNet)
            {
                m_nStNo = PortNo / 16;
                m_nPortNo = PortNo % 16;

                AlphaMotion_MotionNet.nmiDoSetBit(m_nCARDNO, m_nStartStNo + m_nStNo, m_nPortNo, Value ? (uint)1 : (uint)0);
            }
            else if (m_nBoardType == eIOBoardType.AlphaMotion_DigitalPro)
            {
                m_nPortNo = PortNo;
                AlphaMotion_MotionPro.AIO_PutDOBit((ushort)AXIS.CARDNO, (ushort)m_nPortNo, Value ? (ushort)1 : (ushort)0);
            }
            else if (m_nBoardType == eIOBoardType.Ajin_ECAT)
            {
                m_nStNo = BoardInfo.m_OutStationPort[PortNo].StNo;
                m_nPortNo = BoardInfo.m_OutStationPort[PortNo].PortNo;

                Ajin.AxdoWriteOutportBit(m_nStNo, m_nPortNo, Value ? (uint)1 : (uint)0);
            }
            else if (m_nBoardType == eIOBoardType.Paix)
            {
                m_nStNo = BoardInfo.m_OutStationPort[PortNo].StNo;
                m_nPortNo = BoardInfo.m_OutStationPort[PortNo].PortNo;

                NMC2.nmc_SetDIOOutPin(Convert.ToInt16(m_nStNo), (short)m_nPortNo, Value ? (short)1 : (short)0);
            }
        }
        //**********************************************************
        //                       Input List
        //**********************************************************
        public static bool I_EmgSW
        {
            //01IN00
            get { return GetInPort(0); }
        }
        public static bool I_MainAir
        {
            //01IN01
            get { return GetInPort(1); }
        }
        public static bool I_PushBarUp
        {
            //01IN02
            get { return GetInPort(2); }
        }
        public static bool I_OPStop
        {
            //01IN03
            get { return GetInPort(3); }
        }
        public static bool I_LaserReady
        {
            //01IN04
            get { return GetInPort(4); }
        }
        public static bool I_PushBarDown
        {
            //01IN05
            get { return GetInPort(5); }
        }
        public static bool I_ShuttleTray
        {
            //01IN06
            get { return GetInPort(6); }
        }
        public static bool I_DoorClose
        {
            //01IN07
            get { return GetInPort(7); }
        }
        public static bool I_LDTray
        {
            //01IN08
            get { return GetInPort(8); }
        }
        public static bool I_LDSeperateFwd_Front
        {
            //01IN09
            get { return GetInPort(9); }
        }
        public static bool I_LDSeperateBwd_Front
        {
            //01IN10
            get { return GetInPort(10); }
        }
        public static bool I_LDSeperateFwd_Rear
        {
            //01IN11
            get { return GetInPort(11); }
        }
        public static bool I_LDSeperateBwd_Rear
        {
            //01IN12
            get { return GetInPort(12); }
        }
        public static bool I_ULDTrayUp
        {
            //01IN13
            get { return GetInPort(13); }
        }
        public static bool I_ULDTrayDown
        {
            //01IN14
            get { return GetInPort(14); }
        }
        public static bool I_ULDTrayFull
        {
            //01IN15
            get { return GetInPort(15); }
        }
        public static bool I_PushBarSeat10
        {
            //02IN00
            get { return GetInPort(16); }
        }
        public static bool I_PushBarSeat9
        {
            //02IN01
            get { return GetInPort(17); }
        }
        public static bool I_PushBarSeat8
        {
            //02IN02
            get { return GetInPort(18); }
        }
        public static bool I_PushBarSeat7
        {
            //02IN03
            get { return GetInPort(19); }
        }
        public static bool I_PushBarSeat6
        {
            //02IN04
            get { return GetInPort(20); }
        }
        public static bool I_PushBarSeat5
        {
            //02IN05
            get { return GetInPort(21); }
        }
        public static bool I_PushBarSeat4
        {
            //02IN06
            get { return GetInPort(22); }
        }
        public static bool I_PushBarSeat3
        {
            //02IN07
            get { return GetInPort(23); }
        }
        public static bool I_PushBarSeat2
        {
            //02IN08
            get { return GetInPort(24); }
        }
        public static bool I_PushBarSeat1
        {
            //02IN09
            get { return GetInPort(25); }
        }
        public static bool I_02IN10
        {
            //02IN10
            get { return GetInPort(26); }
        }
        public static bool I_02IN11
        {
            //02IN11
            get { return GetInPort(27); }
        }
        public static bool I_02IN12
        {
            //02IN12
            get { return GetInPort(28); }
        }
        public static bool I_02IN13
        {
            //02IN13
            get { return GetInPort(29); }
        }
        public static bool I_02IN14
        {
            //02IN14
            get { return GetInPort(30); }
        }
        public static bool I_02IN15
        {
            //02IN15
            get { return GetInPort(31); }
        }
        //**********************************************************
        //                       Output List
        //**********************************************************
        public static bool O_OPStart
        {
            //01OUT00
            get { return GetOutPort(0); }
            set { OutPort(0, value); }
        }
        public static bool O_TowerRed
        {
            //01OUT01
            get { return GetOutPort(1); }
            set { OutPort(1, value); }
        }
        public static bool O_TowerYellow
        {
            //01OUT02
            get { return GetOutPort(2); }
            set { OutPort(2, value); }
        }
        public static bool O_TowerGreen
        {
            //01OUT03
            get { return GetOutPort(3); }
            set { OutPort(3, value); }
        }
        public static bool O_TowerBuzzer
        {
            //01OUT04
            get { return GetOutPort(4); }
            set { OutPort(4, value); }
        }
        public static bool O_LaserRun
        {
            //01OUT05
            get { return GetOutPort(5); }
            set { OutPort(5, value); }
        }
        public static bool O_01OUT06
        {
            //01OUT06
            get { return GetOutPort(6); }
            set { OutPort(6, value); }
        }
        public static bool O_01OUT07
        {
            //01OUT07
            get { return GetOutPort(7); }
            set { OutPort(7, value); }
        }
        public static bool O_ShuttleAlignFwd
        {
            //01OUT08
            get { return GetOutPort(8); }
            set { OutPort(8, value); }
        }
        public static bool O_01OUT09
        {
            //01OUT09
            get { return GetOutPort(9); }
            set { OutPort(9, value); }
        }
        public static bool O_01OUT10
        {
            //01OUT10
            get { return GetOutPort(10); }
            set { OutPort(10, value); }
        }
        public static bool O_LDSeperateBwd
        {
            //01OUT11
            get { return GetOutPort(11); }
            set { OutPort(11, value); }
        }
        public static bool O_ULDTrayUp
{
            //01OUT12
            get { return GetOutPort(12); }
            set { OutPort(12, value); }
        }
        public static bool O_PushBarDown
        {
            //01OUT13
            get { return GetOutPort(13); }
            set { OutPort(13, value); }
        }
        public static bool O_DustOn
        {
            //01OUT14
            get { return GetOutPort(14); }
            set { OutPort(14, value); }
        }
        public static bool O_LampOn
        {
            //01OUT15
            get { return GetOutPort(15); }
            set { OutPort(15, value); }
        }
    }
}
