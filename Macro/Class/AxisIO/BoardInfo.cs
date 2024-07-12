using System;
using System.Collections.Generic;
using System.Linq;

namespace Macro
{
    public class BoardInfo
    {
        public struct stStationPort
        {
            public int StNo;
            public int PortNo;
        }
        public struct stPaixBoard
        {
            public int Type;
            public short IP;
        }

        public static stStationPort[] m_InStationPort;
        public static stStationPort[] m_OutStationPort;
        public static (short, short)[] m_nAxisIp = new (short, short)[100];
        public static List<stPaixBoard> ListBoardInfo = new List<stPaixBoard>();
        public static bool BoardCheck()
        {
            try
            {
                int nInBoardCnt = 0;
                int nOutBoardCnt = 0;
                int nBoardNo = 0;
                int nModulePos = 0;
                int nInMaxCnt = 0;
                int nOutMaxCnt = 0;
                int nModuleCnt = 0;
                int[] nInBoard;
                int[] nOutBoard;
                int[] nInPortNum;
                int[] nOutPortNum;

                if (gAxis.m_nBoardType == eMotionBoardType.Ajin_ECAT)
                {
                    Ajin.AxdInfoGetModuleCount(ref nModuleCnt);

                    if (nModuleCnt > 0)
                    {
                        nInBoard = new int[nModuleCnt];
                        nOutBoard = new int[nModuleCnt];
                        nInPortNum = new int[nModuleCnt + 1];
                        nOutPortNum = new int[nModuleCnt + 1];

                        uint nModuleID = 0;

                        for (int i = 0; i < nModuleCnt; i++)
                        {
                            Ajin.AxdInfoGetModule(i, ref nBoardNo, ref nModulePos, ref nModuleID);

                            switch (nModuleID)
                            {
                                case (uint)AXT_MODULE.AXT_SIO_DI32:
                                case (uint)AXT_MODULE.AXT_SIO_DI32_P:
                                case (uint)AXT_MODULE.AXT_SIO_RDI32:
                                case (uint)AXT_MODULE.AXT_SIO_RDI32RTEX:
                                    nInBoard[nInBoardCnt] = i;
                                    nInBoardCnt++;
                                    nInPortNum[nInBoardCnt] = nInPortNum[nInBoardCnt - 1] + 32;
                                    nInMaxCnt += 32;
                                    break;
                                case (uint)AXT_MODULE.AXT_SIO_DO32P:
                                case (uint)AXT_MODULE.AXT_SIO_DO32T:
                                case (uint)AXT_MODULE.AXT_SIO_DO32T_P:
                                case (uint)AXT_MODULE.AXT_SIO_RDO32:
                                case (uint)AXT_MODULE.AXT_SIO_RDO32RTEX:
                                    nOutBoard[nOutBoardCnt] = i;
                                    nOutBoardCnt++;
                                    nOutPortNum[nOutBoardCnt] = nOutPortNum[nOutBoardCnt - 1] + 32;
                                    nOutMaxCnt += 32;
                                    break;
                                case (uint)AXT_MODULE.AXT_SIO_DB32P:
                                case (uint)AXT_MODULE.AXT_SIO_DB32T:
                                case (uint)AXT_MODULE.AXT_SIO_RDB32RTEX:
                                case (uint)AXT_MODULE.AXT_SIO_RDB32T:
                                    nInBoard[nInBoardCnt] = i;
                                    nInBoardCnt++;
                                    nInPortNum[nInBoardCnt] = nInPortNum[nInBoardCnt - 1] + 16;
                                    nInMaxCnt += 16;

                                    nOutBoard[nOutBoardCnt] = i;
                                    nOutBoardCnt++;
                                    nOutPortNum[nOutBoardCnt] = nOutPortNum[nOutBoardCnt - 1] + 16;
                                    nOutMaxCnt += 16;
                                    break;
                                case (uint)AXT_MODULE.AXT_ECAT_DIO:
                                    int nInCount = 0, nOutCount = 0;

                                    Ajin.AxdInfoGetInputCount(i, ref nInCount);
                                    Ajin.AxdInfoGetOutputCount(i, ref nOutCount);

                                    if (nInCount > 0 && nOutCount > 0)
                                    {
                                        nInBoard[nInBoardCnt] = i;
                                        nInBoardCnt++;
                                        nInPortNum[nInBoardCnt] = nInPortNum[nInBoardCnt - 1] + 16;
                                        nInMaxCnt += 16;

                                        nOutBoard[nOutBoardCnt] = i;
                                        nOutBoardCnt++;
                                        nOutPortNum[nOutBoardCnt] = nOutPortNum[nOutBoardCnt - 1] + 16;
                                        nOutMaxCnt += 16;
                                    }
                                    else if (nInCount > 0)
                                    {
                                        nInBoard[nInBoardCnt] = i;
                                        nInBoardCnt++;
                                        nInPortNum[nInBoardCnt] = nInPortNum[nInBoardCnt - 1] + 32;
                                        nInMaxCnt += 32;
                                    }
                                    else if (nOutCount > 0)
                                    {
                                        nOutBoard[nOutBoardCnt] = i;
                                        nOutBoardCnt++;
                                        nOutPortNum[nOutBoardCnt] = nOutPortNum[nOutBoardCnt - 1] + 32;
                                        nOutMaxCnt += 32;
                                    }
                                    break;
                            }
                        }

                        m_InStationPort = new stStationPort[nInMaxCnt];

                        for (int i = 0; i < nInMaxCnt; i++)
                        {
                            for (int nBoard = 0; nBoard < nInBoardCnt; nBoard++)
                            {
                                if (i >= nInPortNum[nBoard] && i <= nInPortNum[nBoard + 1] - 1)
                                {
                                    m_InStationPort[i].StNo = nInBoard[nBoard];
                                    m_InStationPort[i].PortNo = i - nInPortNum[nBoard];
                                }
                            }
                        }

                        m_OutStationPort = new stStationPort[nOutMaxCnt];

                        for (int i = 0; i < nOutMaxCnt; i++)
                        {
                            for (int nBoard = 0; nBoard < nOutBoardCnt; nBoard++)
                            {
                                if (i >= nOutPortNum[nBoard] && i <= nOutPortNum[nBoard + 1] - 1)
                                {
                                    m_OutStationPort[i].StNo = nOutBoard[nBoard];
                                    m_OutStationPort[i].PortNo = i - nOutPortNum[nBoard];
                                }
                            }
                        }
                    }
                    else
                    {
                        return false;
                    }
                }
                else if (gAxis.m_nBoardType == eMotionBoardType.Paix)
                {
                    NMC2.NMCEQUIPLIST NmcEquipList;
                    ListBoardInfo = new List<stPaixBoard>();
                    short[] nIp = new short[] { Convert.ToInt16(gAxis.PaixIPAddr[0]), Convert.ToInt16(gAxis.PaixIPAddr[1]), Convert.ToInt16(gAxis.PaixIPAddr[2]), 255 };
                    // 192.168.0.XXX로 되는 모든 주소로 장치 검색"); 
                    nModuleCnt = NMC2.nmc_GetEnumList(nIp, out NmcEquipList);

                    if (nModuleCnt > 0)
                    {
                        nInBoard = new int[100];
                        nOutBoard = new int[100];
                        nInPortNum = new int[100 + 1];
                        nOutPortNum = new int[100 + 1];

                        for (int i = 0; i < nModuleCnt; i++)
                        {
                            int ip1 = NmcEquipList.lIp[i] & 0xff;
                            int ip2 = NmcEquipList.lIp[i] >> 8 & 0xff;
                            int ip3 = NmcEquipList.lIp[i] >> 16 & 0xff;
                            int ip4 = NmcEquipList.lIp[i] >> 24 & 0xff;

                            ListBoardInfo.Add(new stPaixBoard { IP = Convert.ToInt16(ip4), Type = NmcEquipList.lModelType[i] });

                            if (NMC2.nmc_OpenDevice(Convert.ToInt16(ip4)) != 0)
                            {
                                return false;
                            }

                        }

                        ListBoardInfo.Sort(delegate (stPaixBoard x, stPaixBoard y)
                        {
                            return x.IP.CompareTo(y.IP);
                        });

                        int nAxisCnt = 0;
                        short sBoardAxis = 0;
                        foreach (var borad in ListBoardInfo)
                        {
                            sBoardAxis = 0;
                            switch (borad.Type)
                            {
                                case NMC2.NMC2_220S://NMC - 220S 2Axis Motion Controller & MDIO 8 / 8
                                case NMC2.NMC2_220://NMC - 220 2Axis Motion Controller
                                    for (int i = 0; i < 2; i++)
                                    {
                                        m_nAxisIp[nAxisCnt] = (borad.IP, sBoardAxis);
                                        sBoardAxis++;
                                        nAxisCnt++;
                                    }
                                    break;
                                case NMC2.NMC2_420S://NMC - 420S 4Axis Motion Controller & MDIO 8 / 8
                                case NMC2.NMC2_420://NMC - 420 4Axis Motion Controller
                                    for (int i = 0; i < 4; i++)
                                    {
                                        m_nAxisIp[nAxisCnt] = (borad.IP, sBoardAxis);
                                        sBoardAxis++;
                                        nAxisCnt++;
                                    }
                                    break;
                                case NMC2.NMC2_620S://NMC - 620S 6Axis Motion Controller & MDIO 8 / 8
                                case NMC2.NMC2_620://NMC - 620 6Axis Motion Controller
                                    for (int i = 0; i < 6; i++)
                                    {
                                        m_nAxisIp[nAxisCnt] = (borad.IP, sBoardAxis);
                                        sBoardAxis++;
                                        nAxisCnt++;
                                    }
                                    break;
                                case NMC2.NMC2_820S://NMC - 820S 8Axis Motion Controller & MDIO 8 / 8
                                case NMC2.NMC2_820://NMC - 820 8Axis Motion Controller
                                    for (int i = 0; i < 8; i++)
                                    {
                                        m_nAxisIp[nAxisCnt] = (borad.IP, sBoardAxis);
                                        sBoardAxis++;
                                        nAxisCnt++;
                                    }
                                    break;
                                case NMC2.NMC2_220_DIO32://NMC - 220 DIO32 2Axis Motion Controller & DIO 16 / 16
                                    for (int i = 0; i < 2; i++)
                                    {
                                        m_nAxisIp[nAxisCnt] = (borad.IP, sBoardAxis);
                                        sBoardAxis++;
                                        nAxisCnt++;
                                    }

                                    nInBoard[nInBoardCnt] = borad.IP;
                                    nInBoardCnt++;
                                    nInPortNum[nInBoardCnt] = nInPortNum[nInBoardCnt - 1] + 16;
                                    nInMaxCnt += 16;

                                    nOutBoard[nOutBoardCnt] = borad.IP;
                                    nOutBoardCnt++;
                                    nOutPortNum[nOutBoardCnt] = nOutPortNum[nOutBoardCnt - 1] + 16;
                                    nOutMaxCnt += 16;
                                    break;
                                case NMC2.NMC2_220_DIO64://NMC - 220 DIO64 2Axis Motion Controller & DIO 32 / 32
                                    for (int i = 0; i < 2; i++)
                                    {
                                        m_nAxisIp[nAxisCnt] = (borad.IP, sBoardAxis);
                                        sBoardAxis++;
                                        nAxisCnt++;
                                    }

                                    nInBoard[nInBoardCnt] = borad.IP;
                                    nInBoardCnt++;
                                    nInPortNum[nInBoardCnt] = nInPortNum[nInBoardCnt - 1] + 32;
                                    nInMaxCnt += 32;

                                    nOutBoard[nOutBoardCnt] = borad.IP;
                                    nOutBoardCnt++;
                                    nOutPortNum[nOutBoardCnt] = nOutPortNum[nOutBoardCnt - 1] + 32;
                                    nOutMaxCnt += 32;
                                    break;
                                case NMC2.NMC2_420_DIO32://NMC - 420 DIO32 4Axis Motion Controller & DIO 16 / 16
                                    for (int i = 0; i < 4; i++)
                                    {
                                        m_nAxisIp[nAxisCnt] = (borad.IP, sBoardAxis);
                                        sBoardAxis++;
                                        nAxisCnt++;
                                    }

                                    nInBoard[nInBoardCnt] = borad.IP;
                                    nInBoardCnt++;
                                    nInPortNum[nInBoardCnt] = nInPortNum[nInBoardCnt - 1] + 16;
                                    nInMaxCnt += 16;

                                    nOutBoard[nOutBoardCnt] = borad.IP;
                                    nOutBoardCnt++;
                                    nOutPortNum[nOutBoardCnt] = nOutPortNum[nOutBoardCnt - 1] + 16;
                                    nOutMaxCnt += 16;
                                    break;
                                case NMC2.NMC2_420_DIO64://NMC - 420 DIO64 4Axis Motion Controller & DIO 32 / 32
                                    for (int i = 0; i < 4; i++)
                                    {
                                        m_nAxisIp[nAxisCnt] = (borad.IP, sBoardAxis);
                                        sBoardAxis++;
                                        nAxisCnt++;
                                    }

                                    nInBoard[nInBoardCnt] = borad.IP;
                                    nInBoardCnt++;
                                    nInPortNum[nInBoardCnt] = nInPortNum[nInBoardCnt - 1] + 32;
                                    nInMaxCnt += 32;

                                    nOutBoard[nOutBoardCnt] = borad.IP;
                                    nOutBoardCnt++;
                                    nOutPortNum[nOutBoardCnt] = nOutPortNum[nOutBoardCnt - 1] + 32;
                                    nOutMaxCnt += 32;
                                    break;
                                case NMC2.NMC2_620_DIO32://NMC - 620 DIO32 6Axis Motion Controller & DIO 16 / 16
                                    for (int i = 0; i < 6; i++)
                                    {
                                        m_nAxisIp[nAxisCnt] = (borad.IP, sBoardAxis);
                                        sBoardAxis++;
                                        nAxisCnt++;
                                    }

                                    nInBoard[nInBoardCnt] = borad.IP;
                                    nInBoardCnt++;
                                    nInPortNum[nInBoardCnt] = nInPortNum[nInBoardCnt - 1] + 16;
                                    nInMaxCnt += 16;

                                    nOutBoard[nOutBoardCnt] = borad.IP;
                                    nOutBoardCnt++;
                                    nOutPortNum[nOutBoardCnt] = nOutPortNum[nOutBoardCnt - 1] + 16;
                                    nOutMaxCnt += 16;
                                    break;
                                case NMC2.NMC2_620_DIO64://NMC - 620 DIO64 6Axis Motion Controller & DIO 32 / 32
                                    for (int i = 0; i < 6; i++)
                                    {
                                        m_nAxisIp[nAxisCnt] = (borad.IP, sBoardAxis);
                                        sBoardAxis++;
                                        nAxisCnt++;
                                    }

                                    nInBoard[nInBoardCnt] = borad.IP;
                                    nInBoardCnt++;
                                    nInPortNum[nInBoardCnt] = nInPortNum[nInBoardCnt - 1] + 32;
                                    nInMaxCnt += 32;

                                    nOutBoard[nOutBoardCnt] = borad.IP;
                                    nOutBoardCnt++;
                                    nOutPortNum[nOutBoardCnt] = nOutPortNum[nOutBoardCnt - 1] + 32;
                                    nOutMaxCnt += 32;
                                    break;
                                case NMC2.NMC2_820_DIO32://NMC - 820 DIO32 8Axis Motion Controller & DIO 16 / 16
                                    for (int i = 0; i < 8; i++)
                                    {
                                        m_nAxisIp[nAxisCnt] = (borad.IP, sBoardAxis);
                                        sBoardAxis++;
                                        nAxisCnt++;
                                    }

                                    nInBoard[nInBoardCnt] = borad.IP;
                                    nInBoardCnt++;
                                    nInPortNum[nInBoardCnt] = nInPortNum[nInBoardCnt - 1] + 16;
                                    nInMaxCnt += 16;

                                    nOutBoard[nOutBoardCnt] = borad.IP;
                                    nOutBoardCnt++;
                                    nOutPortNum[nOutBoardCnt] = nOutPortNum[nOutBoardCnt - 1] + 16;
                                    nOutMaxCnt += 16;
                                    break;
                                case NMC2.NMC2_820_DIO64://NMC - 820 DIO64 8Axis Motion Controller & DIO 32 / 32
                                    for (int i = 0; i < 8; i++)
                                    {
                                        m_nAxisIp[nAxisCnt] = (borad.IP, sBoardAxis);
                                        sBoardAxis++;
                                        nAxisCnt++;
                                    }

                                    nInBoard[nInBoardCnt] = borad.IP;
                                    nInBoardCnt++;
                                    nInPortNum[nInBoardCnt] = nInPortNum[nInBoardCnt - 1] + 32;
                                    nInMaxCnt += 32;

                                    nOutBoard[nOutBoardCnt] = borad.IP;
                                    nOutBoardCnt++;
                                    nOutPortNum[nOutBoardCnt] = nOutPortNum[nOutBoardCnt - 1] + 32;
                                    nOutMaxCnt += 32;
                                    break;
                                case NMC2.NMC2_DIO32://NMC - DIO32 Digital I/ O 16 / 16
                                case NMC2.NMC2_DIO64://NMC - DIO64 Digital I/ O 32 / 32
                                case NMC2.NMC2_DIO96://NMC - DIO96 Digital I/ O 48 / 48
                                case NMC2.NMC2_DIO128://NMC - DIO128 Digital I/ O 64 / 64
                                case NMC2.NMC2_UDIO://User Digital Input Output)제품군은 입/출력를 최대 128점까지 사용자 임의로 조합
                                    short nInCount, nOutCount;
                                    var nRet = NMC2.nmc_GetDIOInfo(borad.IP, out nInCount, out nOutCount);

                                    if (nInCount > 0)
                                    {
                                        nInBoard[nInBoardCnt] = borad.IP;
                                        nInBoardCnt++;
                                        nInPortNum[nInBoardCnt] = nInPortNum[nInBoardCnt - 1] + nInCount;
                                        nInMaxCnt += nInCount;
                                    }
                                    if (nOutCount > 0)
                                    {
                                        nOutBoard[nOutBoardCnt] = borad.IP;
                                        nOutBoardCnt++;
                                        nOutPortNum[nOutBoardCnt] = nOutPortNum[nOutBoardCnt - 1] + nOutCount;
                                        nOutMaxCnt += nOutCount;
                                    }
                                    break;
                            }
                        }
                        m_InStationPort = new stStationPort[nInMaxCnt];

                        for (int i = 0; i < nInMaxCnt; i++)
                        {
                            for (int nBoard = 0; nBoard < nInBoardCnt; nBoard++)
                            {
                                if (i >= nInPortNum[nBoard] && i <= nInPortNum[nBoard + 1] - 1)
                                {
                                    m_InStationPort[i].StNo = nInBoard[nBoard];
                                    m_InStationPort[i].PortNo = i - nInPortNum[nBoard];
                                }
                            }
                        }

                        m_OutStationPort = new stStationPort[nOutMaxCnt];

                        for (int i = 0; i < nOutMaxCnt; i++)
                        {
                            for (int nBoard = 0; nBoard < nOutBoardCnt; nBoard++)
                            {
                                if (i >= nOutPortNum[nBoard] && i <= nOutPortNum[nBoard + 1] - 1)
                                {
                                    m_OutStationPort[i].StNo = nOutBoard[nBoard];
                                    m_OutStationPort[i].PortNo = i - nOutPortNum[nBoard];
                                }
                            }
                        }
                    }
                    else
                    {
                        return false;
                    }
                }

                if (gIO.m_nMaxInput == nInMaxCnt && gIO.m_nMaxOutput == nOutMaxCnt)
                    return true;
                else
                    return false;
            }
            catch
            {
                return false;
            }
        }
    }
}
