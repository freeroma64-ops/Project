using System;
using System.Threading;
using System.IO;
using System.Text;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using System.Diagnostics;

namespace Macro
{
    public enum MOVE_DIR
    {
        N = 0,
        P = 1
    }
    public enum eMotionBoardType
    {
        AlphaMotion_MotionNet = 0,
        AlphaMotion_MotionPro = 1,
        AlphaMotion_MotionComposer = 2,
        Ajin_ECAT = 3,
        Paix = 4
    }
    public class gAxis
    {
        [DllImport("kernel32")]
        static extern long WritePrivateProfileString(string section, string key, string val, string filePath);
        [DllImport("kernel32")]
        static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retVal, int size, string filePath);

        public static eMotionBoardType m_nBoardType = eMotionBoardType.AlphaMotion_MotionNet;
        public static bool m_bParaFileReadMode = false;// 파라미터 파일 읽은 데이터로 설정
        public static int m_nMaxAxis = 100;
        public static string[] m_sAxisName = new string[m_nMaxAxis];
        public static double[] m_dLeadPitch = new double[m_nMaxAxis];
        public static double[] m_dMotorPulse = new double[m_nMaxAxis];
        public static double[] m_dMaxSpeed = new double[m_nMaxAxis];
        public static double[] m_dHomeSpeed = new double[m_nMaxAxis];
        public static double[] m_dNLimitPos = new double[m_nMaxAxis];
        public static double[] m_dPLimitPos = new double[m_nMaxAxis];
        public static int[] m_nPulseOut = new int[m_nMaxAxis];
        public static int[] m_nEncorderInput = new int[m_nMaxAxis];
        public static int[] m_nInPosLvl = new int[m_nMaxAxis];
        public static int[] m_nHomeLvl = new int[m_nMaxAxis];
        public static int[] m_nLimitLvl = new int[m_nMaxAxis];
        public static int[] m_nArmLvl = new int[m_nMaxAxis];
        public static int[] m_nServoLvl = new int[m_nMaxAxis];
        public static int[] m_nEncorder = new int[m_nMaxAxis];
        public static double[] m_dHomeOffset = new double[m_nMaxAxis];
        public static int[] m_nHomeMethod = new int[m_nMaxAxis];
        public static int[] m_nHomeDir = new int[m_nMaxAxis];
        public static int[] m_nHomeUseZP = new int[m_nMaxAxis];
        public static double[] m_dTriggerPos = new double[100];
        public static int[] m_nHomeStep = new int[m_nMaxAxis];
        public static bool[] m_bHome = new bool[m_nMaxAxis];

        // AlphaMotion_MotionNet 만 사용
        public static int m_nBoardSpeed = AlphaMotion_MotionNet.TMC_COMM_SPEED20;
        public static int[] m_nOverride = new int[m_nMaxAxis]; // 1 = P dir  2 = N dir
        public static double[] m_dOverridePos = new double[m_nMaxAxis];
        public static double[] m_dOverrideVel = new double[m_nMaxAxis];

        public static Thread m_OverrideThread = new Thread(new ThreadStart(OverrideCheck));

        // Paix 만 사용
        public static string[] PaixIPAddr = new string[4];

        public static void LoadMotionParameter()
        {
            int nLen;
            string sLoadStr;
            StringBuilder sParamsString = new StringBuilder(80);
            string sSection;
            string sDefault;

            try
            {
                sSection = "Board Type Setting";
                nLen = GetPrivateProfileString(sSection, "Axis Board Type", "3", sParamsString, 80, gDir.Setting + "\\Motion.cfg");
                sLoadStr = sParamsString.ToString(); m_nBoardType = (eMotionBoardType)Convert.ToInt32(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString(sSection, "I/O Board Type", "3", sParamsString, 80, gDir.Setting + "\\Motion.cfg");
                sLoadStr = sParamsString.ToString(); gIO.m_nBoardType = (eIOBoardType)Convert.ToInt32(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString(sSection, "Para File Read Mode", "false", sParamsString, 80, gDir.Setting + "\\Motion.cfg");
                sLoadStr = sParamsString.ToString(); m_bParaFileReadMode = Convert.ToBoolean(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString(sSection, "Board Speed", "3", sParamsString, 80, gDir.Setting + "\\Motion.cfg");
                sLoadStr = sParamsString.ToString(); m_nBoardSpeed = Convert.ToInt32(sLoadStr.Substring(0, nLen));

                sSection = "Total Number Setting";
                nLen = GetPrivateProfileString(sSection, "Axis Number", "12", sParamsString, 80, gDir.Setting + "\\Motion.cfg");
                sLoadStr = sParamsString.ToString(); m_nMaxAxis = Convert.ToInt32(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString(sSection, "Input Number", "112", sParamsString, 80, gDir.Setting + "\\Motion.cfg");
                sLoadStr = sParamsString.ToString(); gIO.m_nMaxInput = Convert.ToInt32(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString(sSection, "Output Number", "96", sParamsString, 80, gDir.Setting + "\\Motion.cfg");
                sLoadStr = sParamsString.ToString(); gIO.m_nMaxOutput = Convert.ToInt32(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString(sSection, "I/O Start Station Number", "0", sParamsString, 80, gDir.Setting + "\\Motion.cfg");
                sLoadStr = sParamsString.ToString(); gIO.m_nStartStNo = Convert.ToInt32(sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString(sSection, "Paix IP Address_1", "192", sParamsString, 80, gDir.Setting + "\\Motion.cfg");
                sLoadStr = sParamsString.ToString(); PaixIPAddr[0] = (sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString(sSection, "Paix IP Address_2", "168", sParamsString, 80, gDir.Setting + "\\Motion.cfg");
                sLoadStr = sParamsString.ToString(); PaixIPAddr[1] = (sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString(sSection, "Paix IP Address_3", "0", sParamsString, 80, gDir.Setting + "\\Motion.cfg");
                sLoadStr = sParamsString.ToString(); PaixIPAddr[2] = (sLoadStr.Substring(0, nLen));

                nLen = GetPrivateProfileString(sSection, "Paix IP Address_4", "88", sParamsString, 80, gDir.Setting + "\\Motion.cfg");
                sLoadStr = sParamsString.ToString(); PaixIPAddr[3] = (sLoadStr.Substring(0, nLen));

                for (int i = 0; i < m_nMaxAxis; i++)
                {
                    sSection = (i + " Axis Params Setting");

                    nLen = GetPrivateProfileString(sSection, "Axis Name", string.Format("Axis {0}", i), sParamsString, 80, gDir.Setting + "\\Motion.cfg");
                    sLoadStr = sParamsString.ToString(); m_sAxisName[i] = sLoadStr.Substring(0, nLen);

                    nLen = GetPrivateProfileString(sSection, "Motor Pulse", "10000", sParamsString, 80, gDir.Setting + "\\Motion.cfg");
                    sLoadStr = sParamsString.ToString(); m_dMotorPulse[i] = Convert.ToDouble(sLoadStr.Substring(0, nLen));

                    nLen = GetPrivateProfileString(sSection, "Unit/Pulse", "20", sParamsString, 80, gDir.Setting + "\\Motion.cfg");
                    sLoadStr = sParamsString.ToString(); m_dLeadPitch[i] = Convert.ToDouble(sLoadStr.Substring(0, nLen));

                    sDefault = "5";
                    if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionPro) sDefault = "0";
                    if (m_nBoardType == eMotionBoardType.Ajin_ECAT) sDefault = "4";
                    if (m_nBoardType == eMotionBoardType.Paix) sDefault = "0";

                    nLen = GetPrivateProfileString(sSection, "Pulse Out Type", sDefault, sParamsString, 80, gDir.Setting + "\\Motion.cfg");
                    sLoadStr = sParamsString.ToString(); m_nPulseOut[i] = Convert.ToInt32(sLoadStr.Substring(0, nLen));

                    sDefault = "2";
                    if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionPro) sDefault = "0";
                    if (m_nBoardType == eMotionBoardType.Ajin_ECAT) sDefault = "3";
                    if (m_nBoardType == eMotionBoardType.Paix) sDefault = "0";

                    nLen = GetPrivateProfileString(sSection, "Encorder Input Method", sDefault, sParamsString, 80, gDir.Setting + "\\Motion.cfg");
                    sLoadStr = sParamsString.ToString(); m_nEncorderInput[i] = Convert.ToInt32(sLoadStr.Substring(0, nLen));

                    nLen = GetPrivateProfileString(sSection, "In Position Level", "0", sParamsString, 80, gDir.Setting + "\\Motion.cfg");
                    sLoadStr = sParamsString.ToString(); m_nInPosLvl[i] = Convert.ToInt32(sLoadStr.Substring(0, nLen));

                    sDefault = "1";
                    if (m_nBoardType == eMotionBoardType.Ajin_ECAT) sDefault = "0";

                    nLen = GetPrivateProfileString(sSection, "Limit Level", sDefault, sParamsString, 80, gDir.Setting + "\\Motion.cfg");
                    sLoadStr = sParamsString.ToString(); m_nLimitLvl[i] = Convert.ToInt32(sLoadStr.Substring(0, nLen));

                    sDefault = "0";
                    if (m_nBoardType == eMotionBoardType.Ajin_ECAT) sDefault = "1";

                    nLen = GetPrivateProfileString(sSection, "Home Level", sDefault, sParamsString, 80, gDir.Setting + "\\Motion.cfg");
                    sLoadStr = sParamsString.ToString(); m_nHomeLvl[i] = Convert.ToInt32(sLoadStr.Substring(0, nLen));

                    sDefault = "0";
                    if (m_nBoardType == eMotionBoardType.Ajin_ECAT) sDefault = "1";

                    nLen = GetPrivateProfileString(sSection, "Alarm Level", sDefault, sParamsString, 80, gDir.Setting + "\\Motion.cfg");
                    sLoadStr = sParamsString.ToString(); m_nArmLvl[i] = Convert.ToInt32(sLoadStr.Substring(0, nLen));

                    nLen = GetPrivateProfileString(sSection, "Servo Level", "0", sParamsString, 80, gDir.Setting + "\\Motion.cfg");
                    sLoadStr = sParamsString.ToString(); m_nServoLvl[i] = Convert.ToInt32(sLoadStr.Substring(0, nLen));

                    nLen = GetPrivateProfileString(sSection, "Encorder Direction", "0", sParamsString, 80, gDir.Setting + "\\Motion.cfg");
                    sLoadStr = sParamsString.ToString(); m_nEncorder[i] = Convert.ToInt32(sLoadStr.Substring(0, nLen));

                    nLen = GetPrivateProfileString(sSection, "Max Speed", "2000", sParamsString, 80, gDir.Setting + "\\Motion.cfg");
                    sLoadStr = sParamsString.ToString(); m_dMaxSpeed[i] = Convert.ToDouble(sLoadStr.Substring(0, nLen));

                    sDefault = "1";
                    if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionPro) sDefault = "0";
                    if (m_nBoardType == eMotionBoardType.Ajin_ECAT) sDefault = "4";

                    nLen = GetPrivateProfileString(sSection, "Home Method", sDefault, sParamsString, 80, gDir.Setting + "\\Motion.cfg");
                    sLoadStr = sParamsString.ToString(); m_nHomeMethod[i] = Convert.ToInt32(sLoadStr.Substring(0, nLen));

                    sDefault = "1";
                    if (m_nBoardType == eMotionBoardType.Ajin_ECAT) sDefault = "0";

                    nLen = GetPrivateProfileString(sSection, "Home Dir", sDefault, sParamsString, 80, gDir.Setting + "\\Motion.cfg");
                    sLoadStr = sParamsString.ToString(); m_nHomeDir[i] = Convert.ToInt32(sLoadStr.Substring(0, nLen));

                    nLen = GetPrivateProfileString(sSection, "Home Use ZP", "0", sParamsString, 80, gDir.Setting + "\\Motion.cfg");
                    sLoadStr = sParamsString.ToString(); m_nHomeUseZP[i] = Convert.ToInt16(sLoadStr.Substring(0, nLen));

                    nLen = GetPrivateProfileString(sSection, "Home Speed", "20", sParamsString, 80, gDir.Setting + "\\Motion.cfg");
                    sLoadStr = sParamsString.ToString(); m_dHomeSpeed[i] = Convert.ToDouble(sLoadStr.Substring(0, nLen));

                    nLen = GetPrivateProfileString(sSection, "Soft Negative Limit", "-1000", sParamsString, 80, gDir.Setting + "\\Motion.cfg");
                    sLoadStr = sParamsString.ToString(); m_dNLimitPos[i] = Convert.ToDouble(sLoadStr.Substring(0, nLen));

                    nLen = GetPrivateProfileString(sSection, "Soft Positive Limit", "1000", sParamsString, 80, gDir.Setting + "\\Motion.cfg");
                    sLoadStr = sParamsString.ToString(); m_dPLimitPos[i] = Convert.ToDouble(sLoadStr.Substring(0, nLen));

                    nLen = GetPrivateProfileString(sSection, "Encorder Direction", "0", sParamsString, 80, gDir.Setting + "\\Motion.cfg");
                    sLoadStr = sParamsString.ToString(); m_nEncorder[i] = Convert.ToInt32(sLoadStr.Substring(0, nLen));

                    nLen = GetPrivateProfileString(sSection, "Home Offset", "0", sParamsString, 80, gDir.Setting + "\\Motion.cfg");
                    sLoadStr = sParamsString.ToString(); m_dHomeOffset[i] = Convert.ToDouble(sLoadStr.Substring(0, nLen));
                }
                return;
            }
            catch
            {
                gUtil.MsgBox("Motion Parameter Load Fail", 0, TitleType.MsgCaution, FormType.Normal, BtnType.OkOnly);
                return;
            }
        }

        public static void SaveMotionParameter()
        {
            string sParamsString;
            string sSection;

            try
            {
                if (File.Exists(gDir.Setting + "\\Motion.cfg"))
                    File.Delete(gDir.Setting + "\\Motion.cfg");

                sSection = "Board Type Setting";
                sParamsString = Convert.ToString((int)m_nBoardType);
                WritePrivateProfileString(sSection, "Axis Board Type", sParamsString, gDir.Setting + "\\Motion.cfg");

                sParamsString = Convert.ToString((int)gIO.m_nBoardType);
                WritePrivateProfileString(sSection, "I/O Board Type", sParamsString, gDir.Setting + "\\Motion.cfg");

                sParamsString = Convert.ToString(m_bParaFileReadMode);
                WritePrivateProfileString(sSection, "Para File Read Mode", sParamsString, gDir.Setting + "\\Motion.cfg");

                sParamsString = Convert.ToString(m_nBoardSpeed);
                WritePrivateProfileString(sSection, "Board Speed", sParamsString, gDir.Setting + "\\Motion.cfg");

                sSection = "Total Number Setting";

                sParamsString = Convert.ToString(m_nMaxAxis);
                WritePrivateProfileString(sSection, "Axis Number", sParamsString, gDir.Setting + "\\Motion.cfg");

                sParamsString = Convert.ToString(gIO.m_nMaxInput);
                WritePrivateProfileString(sSection, "Input Number", sParamsString, gDir.Setting + "\\Motion.cfg");

                sParamsString = Convert.ToString(gIO.m_nMaxOutput);
                WritePrivateProfileString(sSection, "Output Number", sParamsString, gDir.Setting + "\\Motion.cfg");

                sParamsString = Convert.ToString(gIO.m_nStartStNo);
                WritePrivateProfileString(sSection, "I/O Start Station Number", sParamsString, gDir.Setting + "\\Motion.cfg");

                sParamsString = Convert.ToString(PaixIPAddr[0]);
                WritePrivateProfileString(sSection, "Paix IP Address_1", sParamsString, gDir.Setting + "\\Motion.cfg");

                sParamsString = Convert.ToString(PaixIPAddr[1]);
                WritePrivateProfileString(sSection, "Paix IP Address_2", sParamsString, gDir.Setting + "\\Motion.cfg");

                sParamsString = Convert.ToString(PaixIPAddr[2]);
                WritePrivateProfileString(sSection, "Paix IP Address_3", sParamsString, gDir.Setting + "\\Motion.cfg");

                sParamsString = Convert.ToString(PaixIPAddr[3]);
                WritePrivateProfileString(sSection, "Paix IP Address_4", sParamsString, gDir.Setting + "\\Motion.cfg");

                // Axis Unit/pulse Setting
                for (int i = 0; i < m_nMaxAxis; i++)
                {
                    sSection = (i + " Axis Params Setting");

                    sParamsString = m_sAxisName[i];
                    WritePrivateProfileString(sSection, "Axis Name", sParamsString, gDir.Setting + "\\Motion.cfg");

                    sParamsString = Convert.ToString(m_dMotorPulse[i]);
                    WritePrivateProfileString(sSection, "Motor Pulse", sParamsString, gDir.Setting + "\\Motion.cfg");

                    sParamsString = Convert.ToString(m_dLeadPitch[i]);
                    WritePrivateProfileString(sSection, "Unit/Pulse", sParamsString, gDir.Setting + "\\Motion.cfg");

                    sParamsString = Convert.ToString(m_nEncorderInput[i]);
                    WritePrivateProfileString(sSection, "Encorder Input Method", sParamsString, gDir.Setting + "\\Motion.cfg");

                    sParamsString = Convert.ToString(m_nPulseOut[i]);
                    WritePrivateProfileString(sSection, "Pulse Out Type", sParamsString, gDir.Setting + "\\Motion.cfg");

                    sParamsString = Convert.ToString(m_nInPosLvl[i]);
                    WritePrivateProfileString(sSection, "In Position Level", sParamsString, gDir.Setting + "\\Motion.cfg");

                    sParamsString = Convert.ToString(m_nLimitLvl[i]);
                    WritePrivateProfileString(sSection, "Limit Level", sParamsString, gDir.Setting + "\\Motion.cfg");

                    sParamsString = Convert.ToString(m_nHomeLvl[i]);
                    WritePrivateProfileString(sSection, "Home Level", sParamsString, gDir.Setting + "\\Motion.cfg");

                    sParamsString = Convert.ToString(m_nArmLvl[i]);
                    WritePrivateProfileString(sSection, "Alarm Level", sParamsString, gDir.Setting + "\\Motion.cfg");

                    sParamsString = Convert.ToString(m_nServoLvl[i]);
                    WritePrivateProfileString(sSection, "Servo Level", sParamsString, gDir.Setting + "\\Motion.cfg");

                    sParamsString = Convert.ToString(m_nEncorder[i]);
                    WritePrivateProfileString(sSection, "Encorder Direction", sParamsString, gDir.Setting + "\\Motion.cfg");

                    sParamsString = Convert.ToString(m_dMaxSpeed[i]);
                    WritePrivateProfileString(sSection, "Max Speed", sParamsString, gDir.Setting + "\\Motion.cfg");

                    sParamsString = Convert.ToString(m_nHomeMethod[i]);
                    WritePrivateProfileString(sSection, "Home Method", sParamsString, gDir.Setting + "\\Motion.cfg");

                    sParamsString = Convert.ToString(m_nHomeDir[i]);
                    WritePrivateProfileString(sSection, "Home Dir", sParamsString, gDir.Setting + "\\Motion.cfg");

                    sParamsString = Convert.ToString(m_nHomeUseZP[i]);
                    WritePrivateProfileString(sSection, "Home Use ZP", sParamsString, gDir.Setting + "\\Motion.cfg");

                    sParamsString = Convert.ToString(m_dHomeSpeed[i]);
                    WritePrivateProfileString(sSection, "Home Speed", sParamsString, gDir.Setting + "\\Motion.cfg");

                    sParamsString = Convert.ToString(m_dPLimitPos[i]);
                    WritePrivateProfileString(sSection, "Soft Positive Limit", sParamsString, gDir.Setting + "\\Motion.cfg");

                    sParamsString = Convert.ToString(m_dNLimitPos[i]);
                    WritePrivateProfileString(sSection, "Soft Negative Limit", sParamsString, gDir.Setting + "\\Motion.cfg");

                    sParamsString = Convert.ToString(m_dHomeOffset[i]);
                    WritePrivateProfileString(sSection, "Home Offset", sParamsString, gDir.Setting + "\\Motion.cfg");
                }
                return;
            }
            catch
            {
            }
        }

        public static void SetParameter()
        {
            try
            {
                if (gMC.BoardFail) return;
                NMC2.NMCPARALOGIC stctNMCPARALOGIC = new NMC2.NMCPARALOGIC { };
                for (int i = 0; i < m_nMaxAxis; i++)
                {
                    //Unit/Pulse
                    if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionNet)
                    {

                    }
                    else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionComposer)
                    {

                    }
                    else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionPro)
                    {

                    }
                    else if (m_nBoardType == eMotionBoardType.Ajin_ECAT)
                    {
                        Ajin.AxmMotSetMoveUnitPerPulse(i, m_dLeadPitch[i], (int)m_dMotorPulse[i]);
                        Ajin.AxmMotSetAccelUnit(i, 1);
                    }
                    else if (m_nBoardType == eMotionBoardType.Paix)
                    {
                        double dRatio = m_dLeadPitch[i] / m_dMotorPulse[i];
                        NMC2.nmc_SetUnitPerPulse(BoardInfo.m_nAxisIp[i].Item1, BoardInfo.m_nAxisIp[i].Item2, dRatio);
                    }

                    //Pulse Out Type
                    if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionNet)
                    {
                        if (m_bParaFileReadMode) AlphaMotion_MotionNet.nmiAxGetPulseType(AXIS.CARDNO, i, ref m_nPulseOut[i]);
                        AlphaMotion_MotionNet.nmiAxSetPulseType(AXIS.CARDNO, i, m_nPulseOut[i]);
                    }
                    else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionComposer)
                    {
                        if (m_bParaFileReadMode) AlphaMotion_MotionComposer.pmiAxGetPulseType(AXIS.CARDNO, i, ref m_nPulseOut[i]);
                        AlphaMotion_MotionComposer.pmiAxSetPulseType(AXIS.CARDNO, i, m_nPulseOut[i]);
                    }
                    else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionPro)
                    {
                        int axis = i;
                        double dCardNo = Math.Truncate((double)axis / 8);

                        int AxisNo = axis % 8;
                        AlphaMotion_MotionPro.TMC304A_SetPulseMode((ushort)dCardNo, (ushort)AxisNo, (ushort)m_nPulseOut[i]);
                    }
                    else if (m_nBoardType == eMotionBoardType.Ajin_ECAT)
                    {
                        //EtherCAT PM2Q 사용
                        Ajin.AxmMotSetPulseOutMethod(i, (uint)m_nPulseOut[i]);
                    }
                    else if (m_nBoardType == eMotionBoardType.Paix)
                    {
                        NMC2.nmc_SetPulseLogic(BoardInfo.m_nAxisIp[i].Item1, BoardInfo.m_nAxisIp[i].Item2, (short)m_nPulseOut[i]);
                    }

                    //Encorder Input Method
                    if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionNet)
                    {
                        if (m_bParaFileReadMode) AlphaMotion_MotionNet.nmiAxGetEncType(AXIS.CARDNO, i, ref m_nEncorderInput[i]);
                        AlphaMotion_MotionNet.nmiAxSetEncType(AXIS.CARDNO, i, m_nEncorderInput[i]);
                    }
                    else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionComposer)
                    {
                        if (m_bParaFileReadMode) AlphaMotion_MotionComposer.pmiAxGetEncType(AXIS.CARDNO, i, ref m_nEncorderInput[i]);
                        AlphaMotion_MotionComposer.pmiAxSetEncType(AXIS.CARDNO, i, m_nEncorderInput[i]);
                    }
                    else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionPro)
                    {
                        int axis = i;
                        double dCardNo = Math.Truncate((double)axis / 8);
                        int AxisNo = axis % 8;
                        AlphaMotion_MotionPro.TMC304A_SetEncoderMode((ushort)dCardNo, (ushort)AxisNo, (ushort)m_nEncorderInput[i]);
                    }
                    else if (m_nBoardType == eMotionBoardType.Ajin_ECAT)
                    {
                        //EtherCAT PM2Q 사용
                        Ajin.AxmMotSetEncInputMethod(i, (uint)m_nEncorderInput[i]);
                    }
                    else if (m_nBoardType == eMotionBoardType.Paix)
                    {
                        NMC2.nmc_SetEncoderCount(BoardInfo.m_nAxisIp[i].Item1, BoardInfo.m_nAxisIp[i].Item2, (short)m_nEncorderInput[i]);
                    }

                    //In Position Level
                    if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionNet)
                    {
                        if (m_bParaFileReadMode) AlphaMotion_MotionNet.nmiAxGetServoInpLevel(AXIS.CARDNO, i, ref m_nInPosLvl[i]);
                        AlphaMotion_MotionNet.nmiAxSetServoInpLevel(AXIS.CARDNO, i, m_nInPosLvl[i]);
                        AlphaMotion_MotionNet.nmiAxSetServoInpEnable(AXIS.CARDNO, i, 0);
                    }
                    else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionComposer)
                    {
                        if (m_bParaFileReadMode) AlphaMotion_MotionComposer.pmiAxGetServoInpLevel(AXIS.CARDNO, i, ref m_nInPosLvl[i]);
                        AlphaMotion_MotionComposer.pmiAxSetServoInpLevel(AXIS.CARDNO, i, m_nInPosLvl[i]);
                        AlphaMotion_MotionComposer.pmiAxSetServoInpEnable(AXIS.CARDNO, i, 0);
                    }
                    else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionPro)
                    {
                        int axis = i;
                        double dCardNo = Math.Truncate((double)axis / 8);
                        int AxisNo = axis % 8;
                        AlphaMotion_MotionPro.TMC304A_SetSvInpos((ushort)dCardNo, (ushort)AxisNo, AlphaMotion_MotionPro.CMD_TRUE, (ushort)m_nInPosLvl[i]);
                    }
                    else if (m_nBoardType == eMotionBoardType.Ajin_ECAT)
                    {
                        Ajin.AxmSignalSetInpos(i, (uint)m_nInPosLvl[i]);
                    }
                    else if (m_nBoardType == eMotionBoardType.Paix)
                    {
                        NMC2.nmc_SetInPoLogic(BoardInfo.m_nAxisIp[i].Item1, BoardInfo.m_nAxisIp[i].Item2, (short)m_nInPosLvl[i]);
                    }

                    //Limit Level
                    if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionNet)
                    {
                        if (m_bParaFileReadMode) AlphaMotion_MotionNet.nmiAxGetLimitLevel(AXIS.CARDNO, i, ref m_nLimitLvl[i]);
                        AlphaMotion_MotionNet.nmiAxSetLimitLevel(AXIS.CARDNO, i, m_nLimitLvl[i]);
                        AlphaMotion_MotionNet.nmiAxSetLimitAction(AXIS.CARDNO, i, 0);
                    }
                    else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionComposer)
                    {
                        if (m_bParaFileReadMode) AlphaMotion_MotionComposer.pmiAxGetLimitLevel(AXIS.CARDNO, i, ref m_nLimitLvl[i]);
                        AlphaMotion_MotionComposer.pmiAxSetLimitLevel(AXIS.CARDNO, i, m_nLimitLvl[i]);
                        AlphaMotion_MotionComposer.pmiAxSetLimitAction(AXIS.CARDNO, i, 0);
                    }
                    else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionPro)
                    {
                        int axis = i;
                        double dCardNo = Math.Truncate((double)axis / 8);
                        int AxisNo = axis % 8;
                        AlphaMotion_MotionPro.TMC304A_SetHlmt((ushort)dCardNo, (ushort)AxisNo, AlphaMotion_MotionPro.CMD_TRUE, (ushort)m_nLimitLvl[i]);
                    }
                    else if (m_nBoardType == eMotionBoardType.Ajin_ECAT)
                    {
                        Ajin.AxmSignalSetStop(i, 0, 2);
                        Ajin.AxmSignalSetLimit(i, 0, (uint)m_nLimitLvl[i], (uint)m_nLimitLvl[i]);
                    }
                    else if (m_nBoardType == eMotionBoardType.Paix)
                    {
                        NMC2.nmc_SetPlusLimitLogic(BoardInfo.m_nAxisIp[i].Item1, BoardInfo.m_nAxisIp[i].Item2, (short)m_nLimitLvl[i]);
                        NMC2.nmc_SetMinusLimitLogic(BoardInfo.m_nAxisIp[i].Item1, BoardInfo.m_nAxisIp[i].Item2, (short)m_nLimitLvl[i]);
                    }

                    //Home Level
                    if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionNet)
                    {
                        if (m_bParaFileReadMode) AlphaMotion_MotionNet.nmiAxGetOrgLevel(AXIS.CARDNO, i, ref m_nHomeLvl[i]);
                        AlphaMotion_MotionNet.nmiAxSetOrgLevel(AXIS.CARDNO, i, m_nHomeLvl[i]);
                    }
                    else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionComposer)
                    {
                        if (m_bParaFileReadMode) AlphaMotion_MotionComposer.pmiAxGetOrgLevel(AXIS.CARDNO, i, ref m_nHomeLvl[i]);
                        AlphaMotion_MotionComposer.pmiAxSetOrgLevel(AXIS.CARDNO, i, m_nHomeLvl[i]);
                    }
                    else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionPro)
                    {
                        int axis = i;
                        double dCardNo = Math.Truncate((double)axis / 8);
                        int AxisNo = axis % 8;
                        AlphaMotion_MotionPro.TMC304A_SetOrg((ushort)dCardNo, (ushort)AxisNo, (ushort)m_nHomeLvl[i]);
                    }
                    else if (m_nBoardType == eMotionBoardType.Ajin_ECAT)
                    {
                        Ajin.AxmHomeSetSignalLevel(i, (uint)m_nHomeLvl[i]);
                    }
                    else if (m_nBoardType == eMotionBoardType.Paix)
                    {
                        NMC2.nmc_SetNearLogic(BoardInfo.m_nAxisIp[i].Item1, BoardInfo.m_nAxisIp[i].Item2, (short)m_nHomeLvl[i]);
                    }

                    //Alarm Level
                    if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionNet)
                    {
                        if (m_bParaFileReadMode) AlphaMotion_MotionNet.nmiAxGetServoAlarmLevel(AXIS.CARDNO, i, ref m_nArmLvl[i]);
                        AlphaMotion_MotionNet.nmiAxSetServoAlarmLevel(AXIS.CARDNO, i, m_nArmLvl[i]);
                    }
                    else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionComposer)
                    {
                        if (m_bParaFileReadMode) AlphaMotion_MotionComposer.pmiAxGetServoAlarmLevel(AXIS.CARDNO, i, ref m_nArmLvl[i]);
                        AlphaMotion_MotionComposer.pmiAxSetServoAlarmLevel(AXIS.CARDNO, i, m_nArmLvl[i]);
                    }
                    else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionPro)
                    {
                        int axis = i;
                        double dCardNo = Math.Truncate((double)axis / 8);
                        int AxisNo = axis % 8;
                        AlphaMotion_MotionPro.TMC304A_SetSvAlm((ushort)dCardNo, (ushort)AxisNo, AlphaMotion_MotionPro.CMD_TRUE, (ushort)m_nArmLvl[i]);
                    }
                    else if (m_nBoardType == eMotionBoardType.Ajin_ECAT)
                    {
                        Ajin.AxmSignalSetServoAlarm(i, (uint)m_nArmLvl[i]);
                    }
                    else if (m_nBoardType == eMotionBoardType.Paix)
                    {
                        NMC2.nmc_SetAlarmLogic(BoardInfo.m_nAxisIp[i].Item1, BoardInfo.m_nAxisIp[i].Item2, (short)m_nArmLvl[i]);
                        NMC2.nmc_SetEmgEnable(BoardInfo.m_nAxisIp[i].Item1, 0);
                    }

                    //Servo Level
                    if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionNet)
                    {

                    }
                    else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionComposer)
                    {

                    }
                    else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionPro)
                    {

                    }
                    else if (m_nBoardType == eMotionBoardType.Ajin_ECAT)
                    {
                        Ajin.AxmSignalSetServoOnLevel(i, (uint)m_nServoLvl[i]);
                    }
                    else if (m_nBoardType == eMotionBoardType.Paix)
                    {
                    }

                    //Encorder Direction
                    if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionNet)
                    {

                    }
                    else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionComposer)
                    {

                    }
                    else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionPro)
                    {

                    }
                    else if (m_nBoardType == eMotionBoardType.Ajin_ECAT)
                    {

                    }
                    else if (m_nBoardType == eMotionBoardType.Paix)
                    {

                    }

                    //Speed Limit
                    if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionNet)
                    {
                        AlphaMotion_MotionNet.nmiAxSetMaxVel(AXIS.CARDNO, i, m_dMaxSpeed[i] * (10000 / m_dLeadPitch[i]));
                    }
                    else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionComposer)
                    {
                        AlphaMotion_MotionComposer.pmiAxSetMaxVel(AXIS.CARDNO, i, m_dMaxSpeed[i] * (10000 / m_dLeadPitch[i]));
                    }
                    else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionPro)
                    {
                        int axis = i;
                        double dCardNo = Math.Truncate((double)axis / 8);
                        int AxisNo = axis % 8;
                        int PPS = (int)m_dMaxSpeed[i] * (10000 / (int)(m_dLeadPitch[i]));

                        if (PPS > 1 && PPS < 8000)
                            AlphaMotion_MotionPro.TMC304A_SetRangeMode((ushort)dCardNo, (ushort)AxisNo, 1);
                        else if (PPS > 10 && PPS < 80000)
                            AlphaMotion_MotionPro.TMC304A_SetRangeMode((ushort)dCardNo, (ushort)AxisNo, 10);
                        else if (PPS > 100 && PPS < 800000)
                            AlphaMotion_MotionPro.TMC304A_SetRangeMode((ushort)dCardNo, (ushort)AxisNo, 100);
                        else if (PPS > 200 && PPS < 1600000)
                            AlphaMotion_MotionPro.TMC304A_SetRangeMode((ushort)dCardNo, (ushort)AxisNo, 200);
                        else if (PPS > 300 && PPS < 2400000)
                            AlphaMotion_MotionPro.TMC304A_SetRangeMode((ushort)dCardNo, (ushort)AxisNo, 300);
                        else
                            AlphaMotion_MotionPro.TMC304A_SetRangeMode((ushort)dCardNo, (ushort)AxisNo, 400);
                    }
                    else if (m_nBoardType == eMotionBoardType.Ajin_ECAT)
                    {
                        Ajin.AxmMotSetMaxVel(i, m_dMaxSpeed[i]);
                        Ajin.AxmMotSetMinVel(i, 0.001);
                    }
                    else if (m_nBoardType == eMotionBoardType.Paix)
                    {

                    }

                    //Soft Limit
                    if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionNet)
                    {
                        AlphaMotion_MotionNet.nmiAxSetSoftLimitEnable(AXIS.CARDNO, i, m_dPLimitPos[i] == 0 && m_dNLimitPos[i] == 0 ? 0 : 1);
                        AlphaMotion_MotionNet.nmiAxSetSoftLimitPos(AXIS.CARDNO, i, m_dPLimitPos[i] * (10000 / m_dLeadPitch[i]), m_dNLimitPos[i] * (10000 / m_dLeadPitch[i]));
                    }
                    else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionComposer)
                    {
                        AlphaMotion_MotionComposer.pmiAxSetSoftLimitEnable(AXIS.CARDNO, i, m_dPLimitPos[i] == 0 && m_dNLimitPos[i] == 0 ? 0 : 1);
                        AlphaMotion_MotionComposer.pmiAxSetSoftLimitPos(AXIS.CARDNO, i, m_dPLimitPos[i] * (10000 / m_dLeadPitch[i]), m_dNLimitPos[i] * (10000 / m_dLeadPitch[i]));
                    }
                    else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionPro)
                    {
                        int axis = i;
                        double dCardNo = Math.Truncate((double)axis / 8);
                        int AxisNo = axis % 8;

                        if (m_dPLimitPos[i] == 0 && m_dNLimitPos[i] == 0)
                            AlphaMotion_MotionPro.TMC304A_SetSlmt((ushort)dCardNo, (ushort)AxisNo, (int)(m_dPLimitPos[i] * (10000 / m_dLeadPitch[i])), (int)(m_dNLimitPos[i] * (10000 / m_dLeadPitch[i])), AlphaMotion_MotionPro.CMD_FALSE);
                        else
                            AlphaMotion_MotionPro.TMC304A_SetSlmt((ushort)dCardNo, (ushort)AxisNo, (int)(m_dPLimitPos[i] * (10000 / m_dLeadPitch[i])), (int)(m_dNLimitPos[i] * (10000 / m_dLeadPitch[i])), AlphaMotion_MotionPro.CMD_TRUE);
                    }
                    else if (m_nBoardType == eMotionBoardType.Ajin_ECAT)
                    {
                        if (m_dPLimitPos[i] == 0 && m_dNLimitPos[i] == 0)
                            Ajin.AxmSignalSetSoftLimit(i, 0, 0, 0, m_dPLimitPos[i], m_dNLimitPos[i]);
                        else
                            Ajin.AxmSignalSetSoftLimit(i, 1, 0, 0, m_dPLimitPos[i], m_dNLimitPos[i]);
                    }
                    else if (m_nBoardType == eMotionBoardType.Paix)
                    {
                        short use_YN;
                        use_YN = Convert.ToInt16(m_dPLimitPos[i] == 0 && m_dNLimitPos[i] == 0 ? 0 : 1);
                        NMC2.nmc_SetSWLimitLogic(BoardInfo.m_nAxisIp[i].Item1, BoardInfo.m_nAxisIp[i].Item2, use_YN, m_dNLimitPos[i], m_dPLimitPos[i]);
                    }

                    //Encorder Direction
                    if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionNet)
                    {
                        AlphaMotion_MotionNet.nmiAxSetEncDir(AXIS.CARDNO, i, m_nEncorder[i]);
                    }
                    else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionComposer)
                    {
                        AlphaMotion_MotionComposer.pmiAxSetEncDir(AXIS.CARDNO, i, m_nEncorder[i]);
                    }
                    else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionPro)
                    {

                    }
                    else if (m_nBoardType == eMotionBoardType.Ajin_ECAT)
                    {

                    }
                    else if (m_nBoardType == eMotionBoardType.Paix)  // 추가 확인 필요
                    {
                        NMC2.nmc_SetEncoderDir(BoardInfo.m_nAxisIp[i].Item1, BoardInfo.m_nAxisIp[i].Item2, (short)m_nEncorder[i]);
                    }
                }

                for (int i = 0; i < m_nMaxAxis; i++)
                {
                    AlarmClear(i, true);
                }
                Thread.Sleep(500);

                for (int i = 0; i < m_nMaxAxis; i++)
                {
                    AlarmClear(i, false);
                }

                for (int i = 0; i < m_nMaxAxis; i++)
                {
                    ServoOn(i, true);
                }

                gMC.HomeFinish = false;
                return;
            }
            catch
            {
                gUtil.MsgBox("Set Parameter Fail", 0, TitleType.MsgCaution, FormType.Normal, BtnType.OkOnly);
                return;
            }
        }
        public static bool Open()
        {
            int iRet;
            int iContCount = 0;

            try
            {
                if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionNet)
                {
                    iRet = AlphaMotion_MotionNet.nmiSysLoad(AlphaMotion_MotionNet.TMC_FALSE, ref iContCount);

                    if (iRet == AlphaMotion_MotionNet.TMC_RV_OK)
                    {
                        NetCycleBegin();
                        gIO.NetCycleBegin();
                        m_OverrideThread.Start();
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionComposer)
                {
                    iRet = AlphaMotion_MotionComposer.pmiSysLoad(AlphaMotion_MotionComposer.TMC_FALSE, ref iContCount);

                    if (iRet == AlphaMotion_MotionComposer.TMC_RV_OK)
                    {
                        m_OverrideThread.Start();

                        iRet = AlphaMotion_MotionPro.AIO_LoadDevice();

                        if (iRet == AlphaMotion_MotionPro.TMC_RV_OK)
                            return true;
                        else
                            return false;
                    }
                    else
                    {
                        return false;
                    }
                }
                else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionPro)
                {
                    iRet = AlphaMotion_MotionPro.TMC304A_LoadDevice();

                    if (iRet == AlphaMotion_MotionPro.TMC_RV_OK)
                    {
                        m_OverrideThread.Start();

                        iRet = AlphaMotion_MotionPro.AIO_LoadDevice();

                        if (iRet == AlphaMotion_MotionPro.TMC_RV_OK)
                            return true;
                        else
                            return false;
                    }
                    else
                    {
                        return false;
                    }
                }
                else if (m_nBoardType == eMotionBoardType.Ajin_ECAT)
                {
                    if (Ajin.AxlOpen(7) == (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
                    {
                        return BoardInfo.BoardCheck();
                    }
                    else
                    {
                        return false;
                    }
                }
                else if (m_nBoardType == eMotionBoardType.Paix)
                {
                    short nIp1, nIp2, nIp3, nIp4;

                    nIp1 = Convert.ToInt16(PaixIPAddr[0]);
                    nIp2 = Convert.ToInt16(PaixIPAddr[1]);
                    nIp3 = Convert.ToInt16(PaixIPAddr[2]);
                    nIp4 = Convert.ToInt16(PaixIPAddr[3]);

                    NMC2.nmc_CloseDevice(nIp4);

                    if (NMC2.nmc_PingCheck(nIp4, 10) != 0)
                    {
                        return false;
                    }

                    m_OverrideThread.Start();
                    return BoardInfo.BoardCheck();
                }
                else
                    return false;
            }
            catch (Exception e)
            {
                Debug.Print(e.Message);
                return false;
            }
        }

        public static bool NetCycleBegin()
        {

            bool bRet = true;
            int nCon = AXIS.CARDNO; //Device ID가 0번

            AlphaMotion_MotionNet.nmiSetCommSpeed(AXIS.CARDNO, m_nBoardSpeed);
            // 시스템 통신 시작
            int nRet = AlphaMotion_MotionNet.nmiSysComm(nCon);

            if (nRet != AlphaMotion_MotionNet.TMC_RV_OK)
            {
                bRet = false;
            }
            else if (nRet != AlphaMotion_MotionNet.TMC_RV_OK)
            {
                bRet = false;
            }
            else
            {
                // 사이클릭 통신 시작
                nRet = AlphaMotion_MotionNet.nmiCyclicBegin(nCon);

                if (nRet == AlphaMotion_MotionNet.TMC_RV_OK)
                {
                    if (m_bParaFileReadMode)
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

            if (m_nBoardType == eMotionBoardType.Ajin_ECAT)
            {
                nStatus = Ajin.AxlIsConnectedAllSlaves((uint)AXT_NETWORK_TYPE.NETWORK_TYPE_ECAT);
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionNet)
            {
                AlphaMotion_MotionNet.nmiGetCyclicStatus(AXIS.CARDNO, ref nStatus);
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionComposer)
            {
            }
            else if (m_nBoardType == eMotionBoardType.Paix)
            {
                NMC2.NMCAXESEXPR tState;
                nStatus = (uint)NMC2.nmc_GetAxesExpress(BoardInfo.m_nAxisIp[0].Item1, out tState);
            }
            return nStatus;
        }
        public static bool Close()
        {
            if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionNet)
            {
                if (m_OverrideThread.IsAlive)
                    m_OverrideThread.Abort();

                AlphaMotion_MotionNet.nmiCyclicEnd(AXIS.CARDNO);
                gIO.Close();
                AlphaMotion_MotionNet.nmiSysUnload();
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionComposer)
            {
                if (m_OverrideThread.IsAlive)
                    m_OverrideThread.Abort();

                AlphaMotion_MotionComposer.pmiSysUnload();
                AlphaMotion_MotionPro.AIO_UnloadDevice();
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionPro)
            {
                if (m_OverrideThread.IsAlive)
                    m_OverrideThread.Abort();

                AlphaMotion_MotionPro.TMC304A_UnloadDevice();
                AlphaMotion_MotionPro.AIO_UnloadDevice();
            }
            else if (m_nBoardType == eMotionBoardType.Ajin_ECAT)
            {
                Ajin.AxlClose();
            }
            else if (m_nBoardType == eMotionBoardType.Paix)
            {
                if (m_OverrideThread.IsAlive)
                    m_OverrideThread.Abort();

                foreach (var borad in BoardInfo.ListBoardInfo)
                    NMC2.nmc_CloseDevice(Convert.ToInt16(borad.IP));
            }
            return true;
        }

        public static void PositionReset(int axis)
        {
            if (gMC.BoardFail) return;

            if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionNet)
            {
                AlphaMotion_MotionNet.nmiAxSetCmdPos(0, axis, 0);
                AlphaMotion_MotionNet.nmiAxSetActPos(0, axis, 0);
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionComposer)
            {
                AlphaMotion_MotionComposer.pmiAxSetCmdPos(0, axis, 0);
                AlphaMotion_MotionComposer.pmiAxSetActPos(0, axis, 0);
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionPro)
            {
                double dCardNo = Math.Truncate((double)axis / 8);
                int AxisNo = axis % 8;
                AlphaMotion_MotionPro.TMC304A_SetCommandPos((ushort)dCardNo, (ushort)AxisNo, 0);
                AlphaMotion_MotionPro.TMC304A_SetActualPos((ushort)dCardNo, (ushort)AxisNo, 0);
            }
            else if (m_nBoardType == eMotionBoardType.Ajin_ECAT)
            {
                Ajin.AxmStatusSetActPos(axis, 0);
                Ajin.AxmStatusSetCmdPos(axis, 0);
            }
            else if (m_nBoardType == eMotionBoardType.Paix)
            {
                NMC2.nmc_SetCmdPos(BoardInfo.m_nAxisIp[axis].Item1, BoardInfo.m_nAxisIp[axis].Item2, 0);
                NMC2.nmc_SetEncPos(BoardInfo.m_nAxisIp[axis].Item1, BoardInfo.m_nAxisIp[axis].Item2, 0);
            }
        }

        public static void PositionSet(int axis, double dPos)
        {
            if (gMC.BoardFail) return;

            if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionNet)
            {
                int nPos = (int)(dPos * (m_dMotorPulse[axis] / m_dLeadPitch[axis]));

                AlphaMotion_MotionNet.nmiAxSetCmdPos(0, axis, nPos);
                AlphaMotion_MotionNet.nmiAxSetActPos(0, axis, nPos);
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionComposer)
            {
                int nPos = (int)(dPos * (m_dMotorPulse[axis] / m_dLeadPitch[axis]));

                AlphaMotion_MotionComposer.pmiAxSetCmdPos(0, axis, nPos);
                AlphaMotion_MotionComposer.pmiAxSetActPos(0, axis, nPos);
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionPro)
            {
                double dCardNo = Math.Truncate((double)axis / 8);
                int AxisNo = axis % 8;
                int nPos = (int)(dPos * (m_dMotorPulse[axis] / m_dLeadPitch[axis]));

                AlphaMotion_MotionPro.TMC304A_SetCommandPos((ushort)dCardNo, (ushort)AxisNo, nPos);
                AlphaMotion_MotionPro.TMC304A_SetActualPos((ushort)dCardNo, (ushort)AxisNo, nPos);
            }
            else if (m_nBoardType == eMotionBoardType.Ajin_ECAT)
            {
                Ajin.AxmStatusSetActPos(axis, dPos);
                Ajin.AxmStatusSetCmdPos(axis, dPos);
            }
            else if (m_nBoardType == eMotionBoardType.Paix)
            {
                NMC2.nmc_SetCmdPos(BoardInfo.m_nAxisIp[axis].Item1, BoardInfo.m_nAxisIp[axis].Item2, dPos);
                NMC2.nmc_SetEncPos(BoardInfo.m_nAxisIp[axis].Item1, BoardInfo.m_nAxisIp[axis].Item2, dPos);
            }
        }

        public static void MoveAbs(int axis, double distance, double velocity, double acceleration)
        {
            if (gMC.BoardFail) return;

            if (velocity <= 0)
            {
                velocity = 1;
            }
            if (acceleration <= 0 && m_nBoardType != eMotionBoardType.Paix)
            {
                acceleration = 200;
            }

            if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionNet)
            {
                distance = distance * (m_dMotorPulse[axis] / m_dLeadPitch[axis]);
                velocity = velocity * (m_dMotorPulse[axis] / m_dLeadPitch[axis]);

                //축에 이송속도 프로파일, 작업 속도, 가.감속 시간을 설정 
                AlphaMotion_MotionNet.nmiAxSetVelProf(AXIS.CARDNO, axis, AlphaMotion_MotionNet.emTCURVE, velocity, acceleration, acceleration);
                //축에 하여 (Pulse) 까지 이동을 수행 
                AlphaMotion_MotionNet.nmiAxPosMove(AXIS.CARDNO, axis, AlphaMotion_MotionNet.emABS, distance);
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionComposer)
            {
                distance = distance * (m_dMotorPulse[axis] / m_dLeadPitch[axis]);
                velocity = velocity * (m_dMotorPulse[axis] / m_dLeadPitch[axis]);

                //축에 이송속도 프로파일, 작업 속도, 가.감속 시간을 설정 
                AlphaMotion_MotionComposer.pmiAxSetVelProf(AXIS.CARDNO, axis, AlphaMotion_MotionComposer.emTCURVE, velocity, acceleration, acceleration);
                //축에 하여 (Pulse) 까지 이동을 수행 
                AlphaMotion_MotionComposer.pmiAxPosMove(AXIS.CARDNO, axis, AlphaMotion_MotionComposer.emABS, distance);
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionPro)
            {
                distance = distance * (m_dMotorPulse[axis] / m_dLeadPitch[axis]);
                velocity = velocity * (m_dMotorPulse[axis] / m_dLeadPitch[axis]);

                double dCardNo = Math.Truncate((double)axis / 8);
                int AxisNo = axis % 8;

                AlphaMotion_MotionPro.TMC304A_SetSpeedMode((ushort)dCardNo, (ushort)AxisNo, AlphaMotion_MotionPro.CMD_TMODE);
                AlphaMotion_MotionPro.TMC304A_SetPosSpeed((ushort)dCardNo, (ushort)AxisNo, 1, Convert.ToUInt32(velocity), Convert.ToUInt32(acceleration), Convert.ToUInt32(acceleration));
                AlphaMotion_MotionPro.TMC304A_Abs_Move((ushort)dCardNo, (ushort)AxisNo, Convert.ToInt32(distance));
            }
            else if (m_nBoardType == eMotionBoardType.Ajin_ECAT)
            {
                Ajin.AxmMotSetAbsRelMode(axis, (uint)AXT_MOTION_ABSREL.POS_ABS_MODE);
                Ajin.AxmMoveStartPos(axis, distance, velocity, acceleration / 1000.0, acceleration / 1000.0);
            }
            else if (m_nBoardType == eMotionBoardType.Paix)
            {
                SetSpeed((short)axis, velocity, acceleration);
                NMC2.nmc_AbsMove(BoardInfo.m_nAxisIp[axis].Item1, BoardInfo.m_nAxisIp[axis].Item2, distance);
            }
        }

        public static void MoveInc(int axis, double distance, double velocity, double acceleration)
        {
            if (gMC.BoardFail) return;

            if (velocity <= 0)
            {
                velocity = 1;
            }
            if (acceleration <= 0 && m_nBoardType != eMotionBoardType.Paix)
            {
                acceleration = 200;
            }

            if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionNet)
            {
                distance = distance * (m_dMotorPulse[axis] / m_dLeadPitch[axis]);
                velocity = velocity * (m_dMotorPulse[axis] / m_dLeadPitch[axis]);

                AlphaMotion_MotionNet.nmiAxSetVelProf(AXIS.CARDNO, axis, AlphaMotion_MotionNet.emTCURVE, velocity, acceleration, acceleration);
                AlphaMotion_MotionNet.nmiAxPosMove(AXIS.CARDNO, axis, AlphaMotion_MotionNet.emINC, distance);
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionComposer)
            {
                distance = distance * (m_dMotorPulse[axis] / m_dLeadPitch[axis]);
                velocity = velocity * (m_dMotorPulse[axis] / m_dLeadPitch[axis]);

                AlphaMotion_MotionComposer.pmiAxSetVelProf(AXIS.CARDNO, axis, AlphaMotion_MotionComposer.emTCURVE, velocity, acceleration, acceleration);
                AlphaMotion_MotionComposer.pmiAxPosMove(AXIS.CARDNO, axis, AlphaMotion_MotionComposer.emINC, distance);
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionPro)
            {
                distance = distance * (m_dMotorPulse[axis] / m_dLeadPitch[axis]);
                velocity = velocity * (m_dMotorPulse[axis] / m_dLeadPitch[axis]);

                double dCardNo = Math.Truncate((double)axis / 8);
                int AxisNo = axis % 8;

                AlphaMotion_MotionPro.TMC304A_SetSpeedMode((ushort)dCardNo, (ushort)AxisNo, AlphaMotion_MotionPro.CMD_TMODE);
                AlphaMotion_MotionPro.TMC304A_SetPosSpeed((ushort)dCardNo, (ushort)AxisNo, 1, Convert.ToUInt32(velocity), Convert.ToUInt32(acceleration), Convert.ToUInt32(acceleration));
                AlphaMotion_MotionPro.TMC304A_Inc_Move((ushort)dCardNo, (ushort)AxisNo, Convert.ToInt32(distance));
            }
            else if (m_nBoardType == eMotionBoardType.Ajin_ECAT)
            {
                Ajin.AxmMotSetAbsRelMode(axis, (uint)AXT_MOTION_ABSREL.POS_REL_MODE);
                Ajin.AxmMoveStartPos(axis, distance, velocity, acceleration / 1000.0, acceleration / 1000.0);
            }
            else if (m_nBoardType == eMotionBoardType.Paix)
            {
                SetSpeed((short)axis, velocity, acceleration);
                NMC2.nmc_RelMove(BoardInfo.m_nAxisIp[axis].Item1, BoardInfo.m_nAxisIp[axis].Item2, distance);
            }
        }

        public static void MoveVel(int axis, MOVE_DIR dir, double velocity, double acceleration)
        {
            if (gMC.BoardFail) return;

            if (velocity <= 0)
            {
                velocity = 1;
            }
            if (acceleration <= 0 && m_nBoardType != eMotionBoardType.Paix)
            {
                acceleration = 200;
            }

            if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionNet)
            {
                int nDir = 0;
                if (dir == MOVE_DIR.N) nDir = 1;                // - 방향
                if (dir == MOVE_DIR.P) nDir = 0;                // + 방향

                velocity = velocity * (m_dMotorPulse[axis] / m_dLeadPitch[axis]);

                AlphaMotion_MotionNet.nmiAxSetJogVelProf(AXIS.CARDNO, axis, AlphaMotion_MotionNet.emTCURVE, velocity, acceleration);
                AlphaMotion_MotionNet.nmiAxJogMove(AXIS.CARDNO, axis, (int)nDir);
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionComposer)
            {
                int nDir = 0;
                if (dir == MOVE_DIR.N) nDir = 1;                // - 방향
                if (dir == MOVE_DIR.P) nDir = 0;                // + 방향

                velocity = velocity * (m_dMotorPulse[axis] / m_dLeadPitch[axis]);

                AlphaMotion_MotionComposer.pmiAxSetJogVelProf(AXIS.CARDNO, axis, AlphaMotion_MotionComposer.emTCURVE, velocity, acceleration);
                AlphaMotion_MotionComposer.pmiAxJogMove(AXIS.CARDNO, axis, (int)nDir);
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionPro)
            {
                ushort uDir = 0;
                if (dir == MOVE_DIR.N) uDir = 0;                // - 방향
                if (dir == MOVE_DIR.P) uDir = 1;                // + 방향

                velocity = velocity * (m_dMotorPulse[axis] / m_dLeadPitch[axis]);

                double dCardNo = Math.Truncate((double)axis / 8);
                int AxisNo = axis % 8;

                AlphaMotion_MotionPro.TMC304A_SetSpeedMode((ushort)dCardNo, (ushort)AxisNo, AlphaMotion_MotionPro.CMD_TMODE);
                AlphaMotion_MotionPro.TMC304A_SetPosSpeed((ushort)dCardNo, (ushort)AxisNo, 1, Convert.ToUInt32(velocity), Convert.ToUInt32(acceleration), Convert.ToUInt32(acceleration));
                AlphaMotion_MotionPro.TMC304A_Jog_Move((ushort)dCardNo, (ushort)AxisNo, (ushort)uDir);
            }
            else if (m_nBoardType == eMotionBoardType.Ajin_ECAT)
            {
                double dDir = 0;
                if (dir == MOVE_DIR.N) dDir = -1;                // - 방향
                if (dir == MOVE_DIR.P) dDir = 1;                // + 방향

                Ajin.AxmMoveVel(axis, velocity * (double)dDir, acceleration / 1000.0, acceleration / 1000.0);
            }
            else if (m_nBoardType == eMotionBoardType.Paix)
            {
                short nDir = 0;
                if (dir == MOVE_DIR.N) nDir = 1;                // - 방향
                if (dir == MOVE_DIR.P) nDir = 0;                // + 방향

                SetSpeed((short)axis, velocity, acceleration);
                NMC2.nmc_JogMove(BoardInfo.m_nAxisIp[axis].Item1, BoardInfo.m_nAxisIp[axis].Item2, nDir);
            }
        }

        public static void Jog(int axis, int dir, double velocity, double acceleration)
        {
            if (gMC.BoardFail) return;

            if (velocity <= 0)
            {
                velocity = 1;
            }
            if (acceleration <= 0 && m_nBoardType != eMotionBoardType.Paix)
            {
                acceleration = 200;
            }

            if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionNet)
            {
                int nDir = 0;
                if ((MOVE_DIR)dir == MOVE_DIR.N) nDir = 1;                // - 방향
                if ((MOVE_DIR)dir == MOVE_DIR.P) nDir = 0;                // + 방향

                velocity = velocity * (m_dMotorPulse[axis] / m_dLeadPitch[axis]);

                AlphaMotion_MotionNet.nmiAxSetJogVelProf(AXIS.CARDNO, axis, AlphaMotion_MotionNet.emTCURVE, velocity, acceleration);
                AlphaMotion_MotionNet.nmiAxJogMove(AXIS.CARDNO, axis, (int)nDir);
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionComposer)
            {
                int nDir = 0;
                if ((MOVE_DIR)dir == MOVE_DIR.N) nDir = 1;                // - 방향
                if ((MOVE_DIR)dir == MOVE_DIR.P) nDir = 0;                // + 방향

                velocity = velocity * (m_dMotorPulse[axis] / m_dLeadPitch[axis]);

                AlphaMotion_MotionComposer.pmiAxSetJogVelProf(AXIS.CARDNO, axis, AlphaMotion_MotionComposer.emTCURVE, velocity, acceleration);
                AlphaMotion_MotionComposer.pmiAxJogMove(AXIS.CARDNO, axis, (int)nDir);
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionPro)
            {
                ushort uDir = 0;
                if ((MOVE_DIR)dir == MOVE_DIR.N) uDir = 0;                // - 방향
                if ((MOVE_DIR)dir == MOVE_DIR.P) uDir = 1;                // + 방향

                velocity = velocity * (m_dMotorPulse[axis] / m_dLeadPitch[axis]);

                double dCardNo = Math.Truncate((double)axis / 8);
                int AxisNo = axis % 8;

                AlphaMotion_MotionPro.TMC304A_SetSpeedMode((ushort)dCardNo, (ushort)AxisNo, AlphaMotion_MotionPro.CMD_TMODE);
                AlphaMotion_MotionPro.TMC304A_SetPosSpeed((ushort)dCardNo, (ushort)AxisNo, 1, Convert.ToUInt32(velocity), Convert.ToUInt32(acceleration), Convert.ToUInt32(acceleration));
                AlphaMotion_MotionPro.TMC304A_Jog_Move((ushort)dCardNo, (ushort)AxisNo, (ushort)uDir);
            }
            else if (m_nBoardType == eMotionBoardType.Ajin_ECAT)
            {
                double dDir = 0;
                if ((MOVE_DIR)dir == MOVE_DIR.N) dDir = -1;                // - 방향
                if ((MOVE_DIR)dir == MOVE_DIR.P) dDir = 1;                // + 방향

                Ajin.AxmMoveVel(axis, velocity * (double)dDir, acceleration / 1000.0, acceleration / 1000.0);
            }
            else if (m_nBoardType == eMotionBoardType.Paix)
            {
                short sDir = 0;

                if ((MOVE_DIR)dir == MOVE_DIR.N) sDir = 1;                // - 방향
                if ((MOVE_DIR)dir == MOVE_DIR.P) sDir = 0;                // + 방향

                SetSpeed((short)axis, velocity, acceleration);
                NMC2.nmc_JogMove(BoardInfo.m_nAxisIp[axis].Item1, BoardInfo.m_nAxisIp[axis].Item2, sDir);
            }
        }

        public static void MoveAbsMulti(int[] axis, double[] distance, double[] velocity, double[] acceleration)
        {
            if (gMC.BoardFail) return;

            if ((axis.Length + distance.Length + velocity.Length + acceleration.Length) / 4 != axis.Length) return;

            if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionNet)
            {
                for (int i = 0; i < axis.Length; i++)
                {
                    if (velocity[i] <= 0)
                    {
                        velocity[i] = 1;
                    }
                    if (acceleration[i] <= 0)
                    {
                        acceleration[i] = 200;
                    }

                    distance[i] = distance[i] * (m_dMotorPulse[axis[i]] / m_dLeadPitch[axis[i]]);
                    velocity[i] = velocity[i] * (m_dMotorPulse[axis[i]] / m_dLeadPitch[axis[i]]);

                    //축에 이송속도 프로파일, 작업 속도, 가.감속 시간을 설정 
                    AlphaMotion_MotionNet.nmiAxSetVelProf(AXIS.CARDNO, axis[i], AlphaMotion_MotionNet.emTCURVE, velocity[i], acceleration[i], acceleration[i]);
                }

                //축에 하여 (Pulse) 까지 이동을 수행 
                AlphaMotion_MotionNet.nmiMxPosMove(AXIS.CARDNO, axis.Length, AlphaMotion_MotionNet.emABS, axis, distance);
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionComposer)
            {
                for (int i = 0; i < axis.Length; i++)
                {
                    if (velocity[i] <= 0)
                    {
                        velocity[i] = 1;
                    }
                    if (acceleration[i] <= 0)
                    {
                        acceleration[i] = 200;
                    }

                    distance[i] = distance[i] * (m_dMotorPulse[axis[i]] / m_dLeadPitch[axis[i]]);
                    velocity[i] = velocity[i] * (m_dMotorPulse[axis[i]] / m_dLeadPitch[axis[i]]);

                    //축에 이송속도 프로파일, 작업 속도, 가.감속 시간을 설정 
                    AlphaMotion_MotionComposer.pmiAxSetVelProf(AXIS.CARDNO, axis[i], AlphaMotion_MotionComposer.emTCURVE, velocity[i], acceleration[i], acceleration[i]);
                }

                //축에 하여 (Pulse) 까지 이동을 수행 
                AlphaMotion_MotionComposer.pmiMxPosMove(AXIS.CARDNO, axis.Length, AlphaMotion_MotionComposer.emABS, axis, distance);
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionPro)
            {

            }
            else if (m_nBoardType == eMotionBoardType.Ajin_ECAT)
            {
                for (int i = 0; i < axis.Length; i++)
                {
                    if (velocity[i] <= 0)
                    {
                        velocity[i] = 1;
                    }
                    if (acceleration[i] <= 0)
                    {
                        acceleration[i] = 200;
                    }

                    Ajin.AxmMotSetAbsRelMode(axis[i], (uint)AXT_MOTION_ABSREL.POS_ABS_MODE);
                    acceleration[i] /= acceleration[i];
                }
                Ajin.AxmMoveStartMultiPos(axis.Length, axis, distance, velocity, acceleration, acceleration);
            }
            else if (m_nBoardType == eMotionBoardType.Paix)  // MoveAbsMulti 다른 곳에서도 사용 안함 
            {
                for (int i = 0; i < axis.Length; i++)
                {
                    SetSpeed((short)axis[i], velocity[i], acceleration[i]);
                }

                short[] arrSrtAxis = Array.ConvertAll(axis, Convert.ToInt16);

                short length = 0;
                short ip = -1;
                for (int i = 0; i < axis.Length; i++)
                {
                    if (ip != BoardInfo.m_nAxisIp[i].Item1)
                    {
                        if (length != 0)
                            NMC2.nmc_VarAbsMove(ip, length, arrSrtAxis, distance);

                        length = 0;
                        ip = BoardInfo.m_nAxisIp[i].Item1;
                    }
                    length++;
                }
            }
        }

        public static void MoveIncMulti(int[] axis, double[] distance, double[] velocity, double[] acceleration)
        {
            if (gMC.BoardFail) return;

            if ((axis.Length + distance.Length + velocity.Length + acceleration.Length) / 4 != axis.Length) return;

            if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionNet)
            {
                for (int i = 0; i < axis.Length; i++)
                {
                    if (velocity[i] <= 0)
                    {
                        velocity[i] = 1;
                    }
                    if (acceleration[i] <= 0)
                    {
                        acceleration[i] = 200;
                    }

                    distance[i] = distance[i] * (m_dMotorPulse[axis[i]] / m_dLeadPitch[axis[i]]);
                    velocity[i] = velocity[i] * (m_dMotorPulse[axis[i]] / m_dLeadPitch[axis[i]]);

                    //축에 이송속도 프로파일, 작업 속도, 가.감속 시간을 설정 
                    AlphaMotion_MotionNet.nmiAxSetVelProf(AXIS.CARDNO, axis[i], AlphaMotion_MotionNet.emTCURVE, velocity[i], acceleration[i], acceleration[i]);
                }

                //축에 하여 (Pulse) 까지 이동을 수행 
                AlphaMotion_MotionNet.nmiMxPosMove(AXIS.CARDNO, axis.Length, AlphaMotion_MotionNet.emINC, axis, distance);
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionComposer)
            {
                for (int i = 0; i < axis.Length; i++)
                {
                    if (velocity[i] <= 0)
                    {
                        velocity[i] = 1;
                    }
                    if (acceleration[i] <= 0)
                    {
                        acceleration[i] = 200;
                    }

                    distance[i] = distance[i] * (m_dMotorPulse[axis[i]] / m_dLeadPitch[axis[i]]);
                    velocity[i] = velocity[i] * (m_dMotorPulse[axis[i]] / m_dLeadPitch[axis[i]]);

                    //축에 이송속도 프로파일, 작업 속도, 가.감속 시간을 설정 
                    AlphaMotion_MotionComposer.pmiAxSetVelProf(AXIS.CARDNO, axis[i], AlphaMotion_MotionComposer.emTCURVE, velocity[i], acceleration[i], acceleration[i]);
                }

                //축에 하여 (Pulse) 까지 이동을 수행 
                AlphaMotion_MotionComposer.pmiMxPosMove(AXIS.CARDNO, axis.Length, AlphaMotion_MotionComposer.emINC, axis, distance);
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionPro)
            {

            }
            else if (m_nBoardType == eMotionBoardType.Ajin_ECAT)
            {
                for (int i = 0; i < axis.Length; i++)
                {
                    if (velocity[i] <= 0)
                    {
                        velocity[i] = 1;
                    }
                    if (acceleration[i] <= 0)
                    {
                        acceleration[i] = 200;
                    }

                    Ajin.AxmMotSetAbsRelMode(axis[i], (uint)AXT_MOTION_ABSREL.POS_REL_MODE);
                    acceleration[i] /= acceleration[i];
                }
                Ajin.AxmMoveStartMultiPos(axis.Length, axis, distance, velocity, acceleration, acceleration);
            }
            else if (m_nBoardType == eMotionBoardType.Paix)  // MoveIncMulti 확인 필요, 다른 코드에서도 사용하지 않음.
            {
                for (int i = 0; i < axis.Length; i++)
                {
                    SetSpeed((short)axis[i], velocity[i], acceleration[i]);
                }

                short[] arrSrtAxis = Array.ConvertAll(axis, Convert.ToInt16);

                short length = 0;
                short ip = -1;
                for (int i = 0; i < axis.Length; i++)
                {
                    if (ip != BoardInfo.m_nAxisIp[i].Item1)
                    {
                        if (length != 0)
                            NMC2.nmc_VarAbsMove(ip, length, arrSrtAxis, distance);

                        length = 0;
                        ip = BoardInfo.m_nAxisIp[i].Item1;
                    }
                    length++;
                }
            }
        }

        public static void MoveVelMulti(int[] axis, MOVE_DIR[] dir, double[] velocity, double[] acceleration)
        {
            if (gMC.BoardFail) return;

            if ((axis.Length + dir.Length + velocity.Length + acceleration.Length) / 3 != axis.Length) return;

            if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionNet)
            {
                int[] nDir = new int[dir.Length];

                for (int i = 0; i < axis.Length; i++)
                {
                    if (velocity[i] <= 0)
                    {
                        velocity[i] = 1;
                    }
                    if (acceleration[i] <= 0)
                    {
                        acceleration[i] = 200;
                    }

                    if (dir[i] == MOVE_DIR.N) nDir[i] = 1;                // - 방향
                    if (dir[i] == MOVE_DIR.P) nDir[i] = 0;                // + 방향

                    velocity[i] = velocity[i] * (m_dMotorPulse[axis[i]] / m_dLeadPitch[axis[i]]);

                    //축에 이송속도 프로파일, 작업 속도, 가.감속 시간을 설정 
                    AlphaMotion_MotionNet.nmiAxSetJogVelProf(AXIS.CARDNO, axis[i], AlphaMotion_MotionNet.emTCURVE, velocity[i], acceleration[i]);
                }

                //축에 하여 (Pulse) 까지 이동을 수행 
                AlphaMotion_MotionNet.nmiMxJogMove(AXIS.CARDNO, axis.Length, axis, nDir);

            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionComposer)
            {
                int[] nDir = new int[dir.Length];

                for (int i = 0; i < axis.Length; i++)
                {
                    if (velocity[i] <= 0)
                    {
                        velocity[i] = 1;
                    }
                    if (acceleration[i] <= 0)
                    {
                        acceleration[i] = 200;
                    }

                    if (dir[i] == MOVE_DIR.N) nDir[i] = 1;                // - 방향
                    if (dir[i] == MOVE_DIR.P) nDir[i] = 0;                // + 방향

                    velocity[i] = velocity[i] * (m_dMotorPulse[axis[i]] / m_dLeadPitch[axis[i]]);

                    //축에 이송속도 프로파일, 작업 속도, 가.감속 시간을 설정 
                    AlphaMotion_MotionComposer.pmiAxSetJogVelProf(AXIS.CARDNO, axis[i], AlphaMotion_MotionComposer.emTCURVE, velocity[i], acceleration[i]);
                }

                //축에 하여 (Pulse) 까지 이동을 수행 
                AlphaMotion_MotionComposer.pmiMxJogMove(AXIS.CARDNO, axis.Length, axis, nDir);

            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionPro)
            {

            }
            else if (m_nBoardType == eMotionBoardType.Ajin_ECAT)
            {
                for (int i = 0; i < axis.Length; i++)
                {
                    if (velocity[i] <= 0)
                    {
                        velocity[i] = 1;
                    }
                    if (acceleration[i] <= 0)
                    {
                        acceleration[i] = 200;
                    }

                    if (dir[i] == MOVE_DIR.N) velocity[i] *= -1;                // - 방향
                    if (dir[i] == MOVE_DIR.P) velocity[i] *= 1;                // + 방향

                    acceleration[i] /= acceleration[i];
                }

                Ajin.AxmMoveStartMultiVel(axis.Length, axis, velocity, acceleration, acceleration);
            }
            else if (m_nBoardType == eMotionBoardType.Paix)  // MoveVelMulti 참조 0
            {

            }
        }

        public static void JogMulti(int[] axis, int[] dir, double[] velocity, double[] acceleration)
        {
            if (gMC.BoardFail) return;

            if ((axis.Length + velocity.Length + acceleration.Length) / 3 != axis.Length) return;

            if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionNet)
            {
                int[] nDir = new int[dir.Length];

                for (int i = 0; i < axis.Length; i++)
                {
                    if (velocity[i] <= 0)
                    {
                        velocity[i] = 1;
                    }
                    if (acceleration[i] <= 0)
                    {
                        acceleration[i] = 200;
                    }

                    if ((MOVE_DIR)dir[i] == MOVE_DIR.N) nDir[i] = 1;                // - 방향
                    if ((MOVE_DIR)dir[i] == MOVE_DIR.P) nDir[i] = 0;                // + 방향

                    velocity[i] = velocity[i] * (m_dMotorPulse[axis[i]] / m_dLeadPitch[axis[i]]);

                    //축에 이송속도 프로파일, 작업 속도, 가.감속 시간을 설정 
                    AlphaMotion_MotionNet.nmiAxSetJogVelProf(AXIS.CARDNO, axis[i], AlphaMotion_MotionNet.emTCURVE, velocity[i], acceleration[i]);
                }

                //축에 하여 (Pulse) 까지 이동을 수행 
                AlphaMotion_MotionNet.nmiMxJogMove(AXIS.CARDNO, axis.Length, axis, nDir);
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionComposer)
            {
                int[] nDir = new int[dir.Length];

                for (int i = 0; i < axis.Length; i++)
                {
                    if (velocity[i] <= 0)
                    {
                        velocity[i] = 1;
                    }
                    if (acceleration[i] <= 0)
                    {
                        acceleration[i] = 200;
                    }

                    if ((MOVE_DIR)dir[i] == MOVE_DIR.N) nDir[i] = 1;                // - 방향
                    if ((MOVE_DIR)dir[i] == MOVE_DIR.P) nDir[i] = 0;                // + 방향

                    velocity[i] = velocity[i] * (m_dMotorPulse[axis[i]] / m_dLeadPitch[axis[i]]);

                    //축에 이송속도 프로파일, 작업 속도, 가.감속 시간을 설정 
                    AlphaMotion_MotionComposer.pmiAxSetJogVelProf(AXIS.CARDNO, axis[i], AlphaMotion_MotionComposer.emTCURVE, velocity[i], acceleration[i]);
                }

                //축에 하여 (Pulse) 까지 이동을 수행 
                AlphaMotion_MotionComposer.pmiMxJogMove(AXIS.CARDNO, axis.Length, axis, nDir);
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionPro)
            {

            }
            else if (m_nBoardType == eMotionBoardType.Ajin_ECAT)
            {
                for (int i = 0; i < axis.Length; i++)
                {
                    if (velocity[i] <= 0)
                    {
                        velocity[i] = 1;
                    }
                    if (acceleration[i] <= 0)
                    {
                        acceleration[i] = 200;
                    }

                    if ((MOVE_DIR)dir[i] == MOVE_DIR.N) velocity[i] *= -1;                // - 방향
                    if ((MOVE_DIR)dir[i] == MOVE_DIR.P) velocity[i] *= 1;                // + 방향

                    acceleration[i] /= acceleration[i];
                }

                Ajin.AxmMoveStartMultiVel(axis.Length, axis, velocity, acceleration, acceleration);
            }
            else if (m_nBoardType == eMotionBoardType.Paix)  // 다축 조그 없음.
            {
                // 다축 조그 없음.
            }
        }
        public static void MoveAbsOverride(int axis, double distance, double velocity, double acceleration, double dOverPos, double dOvervel)
        {
            if (gMC.BoardFail) return;

            if (velocity <= 0)
            {
                velocity = 1;
            }
            if (acceleration <= 0)
            {
                acceleration = 200;
            }

            if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionNet)
            {
                distance = distance * (m_dMotorPulse[axis] / m_dLeadPitch[axis]);
                velocity = velocity * (m_dMotorPulse[axis] / m_dLeadPitch[axis]);

                dOverPos = dOverPos * (m_dMotorPulse[axis] / m_dLeadPitch[axis]);
                dOvervel = dOvervel * (m_dMotorPulse[axis] / m_dLeadPitch[axis]);

                //축에 이송속도 프로파일, 작업 속도, 가.감속 시간을 설정 
                AlphaMotion_MotionNet.nmiAxSetVelProf(AXIS.CARDNO, axis, AlphaMotion_MotionNet.emTCURVE, velocity, acceleration, acceleration);
                //축에 하여 (Pulse) 까지 이동을 수행 
                AlphaMotion_MotionNet.nmiAxPosMove(AXIS.CARDNO, axis, AlphaMotion_MotionNet.emABS, distance);

                double dReadPos = 0;
                AlphaMotion_MotionNet.nmiAxGetCmdPos(AXIS.CARDNO, axis, ref dReadPos);
                if (distance > dReadPos)
                    m_nOverride[axis] = 1;
                else
                    m_nOverride[axis] = 2;

                m_dOverridePos[axis] = dOverPos;
                m_dOverrideVel[axis] = dOvervel;
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionComposer)
            {
                distance = distance * (m_dMotorPulse[axis] / m_dLeadPitch[axis]);
                velocity = velocity * (m_dMotorPulse[axis] / m_dLeadPitch[axis]);

                dOverPos = dOverPos * (m_dMotorPulse[axis] / m_dLeadPitch[axis]);
                dOvervel = dOvervel * (m_dMotorPulse[axis] / m_dLeadPitch[axis]);

                //축에 이송속도 프로파일, 작업 속도, 가.감속 시간을 설정 
                AlphaMotion_MotionComposer.pmiAxSetVelProf(AXIS.CARDNO, axis, AlphaMotion_MotionComposer.emTCURVE, velocity, acceleration, acceleration);
                //축에 하여 (Pulse) 까지 이동을 수행 
                AlphaMotion_MotionComposer.pmiAxPosMove(AXIS.CARDNO, axis, AlphaMotion_MotionComposer.emABS, distance);

                double dReadPos = 0;
                AlphaMotion_MotionComposer.pmiAxGetCmdPos(AXIS.CARDNO, axis, ref dReadPos);
                if (distance > dReadPos)
                    m_nOverride[axis] = 1;
                else
                    m_nOverride[axis] = 2;

                m_dOverridePos[axis] = dOverPos;
                m_dOverrideVel[axis] = dOvervel;
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionPro)
            {

            }
            else if (m_nBoardType == eMotionBoardType.Ajin_ECAT)
            {
                Ajin.AxmMotSetAbsRelMode(axis, (uint)AXT_MOTION_ABSREL.POS_ABS_MODE);
                Ajin.AxmOverrideVelAtPos(axis, distance, velocity, acceleration / 1000.0, acceleration / 1000.0, dOverPos, dOvervel, 0);
            }
            else if (m_nBoardType == eMotionBoardType.Paix)
            {
                double dReadPos = GetCPos(axis);

                m_dOverridePos[axis] = dOverPos;
                m_dOverrideVel[axis] = dOvervel;

                SetSpeed((short)axis, velocity, acceleration);
                NMC2.nmc_AbsMove(BoardInfo.m_nAxisIp[axis].Item1, BoardInfo.m_nAxisIp[axis].Item2, distance);

                if (distance > dReadPos)
                    m_nOverride[axis] = 1;
                else
                    m_nOverride[axis] = 2;
            }
        }
        public static void MoveOverrideVel(int axis, double dOvervel)
        {
            if (gMC.BoardFail) return;

            if (dOvervel <= 0)
            {
                dOvervel = 1;
            }

            if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionNet)
            {
                double velocity = dOvervel;
                velocity = velocity * (m_dMotorPulse[axis] / m_dLeadPitch[axis]);

                AlphaMotion_MotionNet.nmiAxModifyVel(AXIS.CARDNO, axis, velocity);
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionComposer)
            {
                double velocity = dOvervel;
                velocity = velocity * (m_dMotorPulse[axis] / m_dLeadPitch[axis]);

                AlphaMotion_MotionComposer.pmiAxModifyVel(AXIS.CARDNO, axis, velocity);
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionPro)
            {
                double velocity = dOvervel;
                velocity = velocity * (m_dMotorPulse[axis] / m_dLeadPitch[axis]);

                AlphaMotion_MotionPro.TMC304A_OverrideSpeed(AXIS.CARDNO, (ushort)axis, (uint)velocity);
            }
            else if (m_nBoardType == eMotionBoardType.Ajin_ECAT)
            {
                Ajin.AxmOverrideVel(axis, dOvervel);
            }
            else if (m_nBoardType == eMotionBoardType.Paix)  // MoveOverrideVel
            {
                NMC2.nmc_SetOverrideDriveSpeed(BoardInfo.m_nAxisIp[axis].Item1, BoardInfo.m_nAxisIp[axis].Item2, dOvervel);
            }
        }

        public static void MoveAbsIntpLine(int[] axis, double[] distance, double velocity, double acceleration)
        {
            if (gMC.BoardFail) return;
            if (m_nBoardType != eMotionBoardType.Ajin_ECAT) return;

            if (velocity <= 0)
            {
                velocity = 1;
            }
            if (acceleration <= 0 && m_nBoardType != eMotionBoardType.Paix)
            {
                acceleration = 200;
            }

            uint duRetCode;
            double[] dMovePos = distance;       // 첫번째, 두번째 축의 이동할 위치값
            int nCoord = 0; //좌표계 번호 ( 0 ~ 최대 축수 - 1)
            int[] m_lMoveIntpAxes = { axis[0], axis[1], -1, -1 };
            //++ 지정한 좌표계에 등록되어있는 보간데이타를 모두 지웁니다.
            duRetCode = Ajin.AxmContiWriteClear(nCoord);
            //++ 지정한 좌표계에 연속보간 축들을 맵핑합니다.
            duRetCode = Ajin.AxmContiSetAxisMap(nCoord, 2, m_lMoveIntpAxes);

            //++ 지정한 좌표계에 구동모드을 설정합니다.(절대구동/상대구동)
            Ajin.AxmContiSetAbsRelMode(nCoord, (uint)AXT_MOTION_ABSREL.POS_ABS_MODE);

            //++ 지정한 좌표계의 축들을 이용해 직선보간구동을 수행합니다. 
            duRetCode = Ajin.AxmLineMove(nCoord, dMovePos, velocity, acceleration / 1000.0, acceleration / 1000.0);

            if (duRetCode != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
                Console.WriteLine(string.Format("Ajin.AxmLineMove return error[Code:{0:d}]", duRetCode));
        }
        public static void MoveIncIntpLine(int[] axis, double[] distance, double velocity, double acceleration)
        {
            if (gMC.BoardFail) return;
            if (m_nBoardType != eMotionBoardType.Ajin_ECAT) return;

            if (velocity <= 0)
            {
                velocity = 1;
            }
            if (acceleration <= 0 && m_nBoardType != eMotionBoardType.Paix)
            {
                acceleration = 200;
            }

            uint duRetCode;
            double[] dMovePos = distance;       // 첫번째, 두번째 축의 이동할 위치값
            int nCoord = 0; //좌표계 번호 ( 0 ~ 최대 축수 - 1)
                            //++ 지정한 좌표계에 연속보간 축들을 맵핑합니다.        	
            Ajin.AxmContiSetAxisMap((int)AXT_MOTION_ABSREL.POS_REL_MODE, (uint)axis.Length, axis);
            //++ 지정한 좌표계에 구동모드을 설정합니다.(절대구동/상대구동)
            Ajin.AxmContiSetAbsRelMode(nCoord, (uint)AXT_MOTION_ABSREL.POS_REL_MODE);

            //++ 지정한 좌표계의 축들을 이용해 직선보간구동을 수행합니다. 
            duRetCode = Ajin.AxmLineMove(nCoord, dMovePos, velocity, acceleration / 1000.0, acceleration / 1000.0);

            if (duRetCode != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
                Console.WriteLine(string.Format("Ajin.AxmLineMove return error[Code:{0:d}]", duRetCode));
        }

        public static int MotionIntpDone(int nCoord)
        {
            if (gMC.BoardFail) return 0;
            if (m_nBoardType != eMotionBoardType.Ajin_ECAT) return 0;

            uint dwBusyStatus = 0;
            int nRes = 0;

            Ajin.AxmContiIsMotion(nCoord, ref dwBusyStatus);

            nRes = Convert.ToInt32(dwBusyStatus);
            return nRes;
        }

        public static int GetContiNodeNum(int nCoord)
        {
            if (gMC.BoardFail) return 0;
            if (m_nBoardType != eMotionBoardType.Ajin_ECAT) return 0;
            int uExeNode = 0;

            //++ 지정한 좌표계가 연속보간 구동중 현재 실행중인 Node의 Index를 확인합니다.
            Ajin.AxmContiGetNodeNum(nCoord, ref uExeNode);

            return uExeNode;
        }

        public static int GetContiTotalNodeNum(int nCoord)
        {
            if (gMC.BoardFail) return 0;
            if (m_nBoardType != eMotionBoardType.Ajin_ECAT) return 0;
            int uTotalNode = 0;
            //++ 지정한 좌표계에 예약된 연속보간 데이타의 전체 갯수를 확인합니다.
            Ajin.AxmContiGetTotalNodeNum(0, ref uTotalNode);

            return uTotalNode;
        }

        public static bool SetGantry(bool bEnable, int axisMaster, int axisSlave)
        {
            if (gMC.BoardFail) return false;
            if (m_nBoardType != eMotionBoardType.Ajin_ECAT) return false;

            uint duSlaveHmUse, duRetCode;
            double dSlaveHmOffset, dSlaveHmRange;

            if (bEnable)
            {
                duSlaveHmUse = 1;
                dSlaveHmOffset = 0;
                dSlaveHmRange = 0;

                //++ 지정한 Master축과 Slave축으로 겐트리 기능을 활성화 시킵니다.
                //[INFO] 겐트리 제어 기능을 활성화 시키고 이후 Slave축에 구동 명령이나 정지 명령등을 내려도 모두 무시 됩니다.
                duRetCode = Ajin.AxmGantrySetEnable(axisMaster, axisSlave, duSlaveHmUse, dSlaveHmOffset, dSlaveHmRange);

                if (duRetCode != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
                {
                    return false;
                }
            }
            else
            {
                //++ 지정한 Master축과 Slave축으로 겐트리 기능을 비활성화 시킵니다.
                duRetCode = Ajin.AxmGantrySetDisable(axisMaster, axisSlave);
                if (duRetCode != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
                {
                    return false;
                }
            }

            return true;
        }

        public static void MoveConti(int nCoordinate, int[] axis, List<ContiNode> ListContiNode, uint profileset = 0)
        {
            if (gMC.BoardFail) return;
            if (m_nBoardType != eMotionBoardType.Ajin_ECAT) return;

            uint axisSize = 2;
            uint r = 0;
            int[] m_lMoveIntpAxes = { axis[0], axis[1] };
            //====일반 보간함수 =================================================================================================
            // 주의사항1: Ajin.AxmContiSetAxisMap함수를 이용하여 축맵핑후에 낮은순서축부터 맵핑을 하면서 사용해야된다.
            //           원호보간의 경우에는 반드시 낮은순서축부터 축배열에 넣어야 동작 가능하다.

            // 주의사항2: 위치를 설정할경우 반드시 마스터축과 슬레이브 축의 UNIT/PULSE의 맞추어서 설정한다.
            //           위치를 UNIT/PULSE 보다 작게 설정할 경우 최소단위가 UNIT/PULSE로 맞추어지기때문에 그위치까지 구동이 될수없다.

            // 주의사항3: 원호 보간을 할경우 반드시 한칩내에서 구동이 될수있으므로 
            //            4축내에서만 선택해서 사용해야된다.

            // 주의사항4: 보간 구동 시작/중에 비정상 정지 조건(+- Limit신호, 서보 알람, 비상정지 등)이 발생하면 
            //            구동 방향에 상관없이 구동을 시작하지 않거나 정지 된다.

            //++ 지정한 좌표계에 등록되어있는 보간데이타를 모두 지웁니다.
            r = Ajin.AxmContiWriteClear(nCoordinate);
            //++ 지정한 좌표계에 연속보간 축들을 맵핑합니다.
            r = Ajin.AxmContiSetAxisMap(nCoordinate, axisSize, m_lMoveIntpAxes);

            //++ 지정한 좌표계에 구동모드을 설정합니다.(절대구동/상대구동)
            r = Ajin.AxmContiSetAbsRelMode(nCoordinate, (int)AXT_MOTION_ABSREL.POS_ABS_MODE);

            //++ 지정한 좌표계에 연속보간을 수행할 작업 등록을 시작합니다.
            // ※ [CAUTION] 이 함수가 실행된 후 에는 보간함수들이 즉시 구동되지 않고 보간데이타 Queue에 예약됩니다.
            r = Ajin.AxmContiBeginNode(nCoordinate);

            foreach (ContiNode item in ListContiNode)
            {
                if (item.eType == enContiType.Line)
                {
                    //++ 지정한 좌표계에 직선보간 구동을 예약합니다.
                    r = Ajin.AxmLineMove(nCoordinate, item.dEndPos, item.dVelocity, item.dAccel / 1000.0, item.dAccel / 1000.0);
                }
                else if (item.eType == enContiType.Arc)
                {
                    uint duShortDis = 0;
                    //++ 지정한 좌표계의 축들 중 특정 2축에 반지름을 이용한 원호보간구동을 수행합니다.  
                    r = Ajin.AxmCircleRadiusMove(nCoordinate, m_lMoveIntpAxes, item.dRadius, item.dEndPos, item.dVelocity, item.dAccel / 1000.0, item.dAccel / 1000.0, item.nCWDir, duShortDis);
                }
                else if (item.eType == enContiType.Circle)
                {
                    // 시작점, 회전각도와 반지름을 지정하여 원호 보간 구동하는 함수이다
                    r = Ajin.AxmCircleAngleMove(nCoordinate, m_lMoveIntpAxes, item.dCenterPos, (double)360, item.dVelocity, item.dAccel / 1000.0, item.dAccel / 1000.0, item.nCWDir);
                }
                else if (item.eType == enContiType.Output)
                {
                    // 특정 모션 세그먼트에서 I/O출력
                    // Ajin.AxmContiBeginNode 함수와 Ajin.AxmContiEndNode 함수 사이에서 사용하여야 된다.
                    // 다음 연속 보간 구동 함수(ex: Ajin.AxmLineMove, Ajin.AxmCircleCenterMove, etc...)에 대해서만 유효하다.
                    // Digital I/O 출력 시점은 다음 연속 보간 구동함수의 종점을 기준으로 조건(dpDistTime, lpDistTimeMode)만큼 이전에 출력한다.
                    //
                    // lSize :  동시에 출력할 IO 접점 수 (1 ~ 8)
                    // lModuleNo : dwModuleType=0 일때 는 축번호, dwModuleType=1일 경우는 Digital I/O Module No.
                    // dwModuleType : 0=Motion I/O Output(Slave 자체의 출력), 1=Digital I/O Output
                    // 
                    // % 아래 4개의 매개 변수는 lSize 만큼의 배열로 입력해서 여러 출력 접점을 동시에 제어할 수 있다.
                    // lpBit : 출력 접점에 대한 Offset 위치
                    // lpOffOn : 해당 출력 접점의 출력값 [LOW(0), HIGH(1)]
                    // dpDistTime : 거리 값(pulse), 시간 값(msec) => 모션 프로파일 종점을 기준으로 한다.
                    // 거리모드시 보간 구동 종료점에 도달하기 10.0 pulse 전에 Digital Output 수행
                    // lpDistTimeMode : 0=거리 모드, 1=시간모드 => 모션 프로파일 종점을 기준으로 한다.
                    Ajin.AxmContiDigitalOutputBit(nCoordinate, item.nOutSize, item.nOutModuleType, item.nOutModuleNo, item.nOutBit, item.nOutOffOn, item.dOutDistTime, item.nOutDistTimeMode);
                }
            }
            //++ 지정한 좌표계에 연속보간을 수행할 작업 등록을 종료합니다.
            // ※ [CAUTION] Ajin.AxmContiBeginNode 함수 실행후 연속보간 작업을 등록한 후 반드시 이 함수로 등록을 종료해야
            //    연속보간 구동을 실행할 수 있습니다.
            r = Ajin.AxmContiEndNode(nCoordinate);
            uint nProfileset = profileset;
            int nAngle = 0;
            //(0): 속도 지정 보간 모드  -- 처음 끝만 가감속 - 쭉 일정 하게
            //(1): 노드 가감속 보간 모드 -- 구간 가감속
            //(2): 자동 가감속 보간 모드

            //++ 지정한 좌표계의 연속보간 구동을 시작합니다.
            uint duRetCode = Ajin.AxmContiStart(nCoordinate, nProfileset, nAngle);
            if (duRetCode != (uint)AXT_FUNC_RESULT.AXT_RT_SUCCESS)
                Debug.WriteLine(string.Format("Ajin.AxmContiStart return error[Code:{0:d}]", duRetCode));
        }
        public static void Stop(int axis)
        {
            if (gMC.BoardFail) return;

            if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionNet)
            {
                AlphaMotion_MotionNet.nmiAxStop(AXIS.CARDNO, axis);
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionComposer)
            {
                AlphaMotion_MotionComposer.pmiAxStop(AXIS.CARDNO, axis);
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionPro)
            {
                double dCardNo = Math.Truncate((double)axis / 8);
                int AxisNo = axis % 8;
                AlphaMotion_MotionPro.TMC304A_Decel_Stop((ushort)dCardNo, (ushort)AxisNo);
            }
            else if (m_nBoardType == eMotionBoardType.Ajin_ECAT)
            {
                Ajin.AxmMoveSStop(axis);
            }
            else if (m_nBoardType == eMotionBoardType.Paix)
            {
                NMC2.nmc_DecStop(BoardInfo.m_nAxisIp[axis].Item1, BoardInfo.m_nAxisIp[axis].Item2);
            }
        }

        public static void EStop(int axis)
        {
            if (gMC.BoardFail) return;

            if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionNet)
            {
                AlphaMotion_MotionNet.nmiAxEStop(AXIS.CARDNO, axis);
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionComposer)
            {
                AlphaMotion_MotionComposer.pmiAxEStop(AXIS.CARDNO, axis);
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionPro)
            {
                double dCardNo = Math.Truncate((double)axis / 8);
                int AxisNo = axis % 8;
                AlphaMotion_MotionPro.TMC304A_Sudden_Stop((ushort)dCardNo, (ushort)AxisNo);
            }
            else if (m_nBoardType == eMotionBoardType.Ajin_ECAT)
            {
                Ajin.AxmMoveEStop(axis);
            }
            else if (m_nBoardType == eMotionBoardType.Paix)
            {
                NMC2.nmc_SuddenStop(BoardInfo.m_nAxisIp[axis].Item1, BoardInfo.m_nAxisIp[axis].Item2);
            }
        }

        public static void AllStop(int mode = 0)
        {
            if (gMC.BoardFail) return;

            for (int AxisNo = 0; AxisNo < m_nMaxAxis; AxisNo++)
            {
                if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionNet)
                {
                    if (mode == 0)
                    { //S-Stop
                        AlphaMotion_MotionNet.nmiAxStop(AXIS.CARDNO, AxisNo);
                    }
                    else
                    { //E-Stop
                        AlphaMotion_MotionNet.nmiAxEStop(AXIS.CARDNO, AxisNo);
                    }
                }
                else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionComposer)
                {
                    if (mode == 0)
                    { //S-Stop
                        AlphaMotion_MotionComposer.pmiAxStop(AXIS.CARDNO, AxisNo);
                    }
                    else
                    { //E-Stop
                        AlphaMotion_MotionComposer.pmiAxEStop(AXIS.CARDNO, AxisNo);
                    }
                }
                else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionPro)
                {
                    double dCardNo = Math.Truncate((double)AxisNo / 8);
                    int axis = AxisNo % 8;

                    if (mode == 0)
                    { //S-Stop
                        AlphaMotion_MotionPro.TMC304A_Decel_Stop((ushort)dCardNo, (ushort)AxisNo);
                    }
                    else
                    { //E-Stop
                        AlphaMotion_MotionPro.TMC304A_Sudden_Stop((ushort)dCardNo, (ushort)AxisNo);
                    }
                }
                else if (m_nBoardType == eMotionBoardType.Ajin_ECAT)
                {
                    if (mode == 0)
                    { //S-Stop
                        Ajin.AxmMoveSStop(AxisNo);
                    }
                    else
                    { //E-Stop
                        Ajin.AxmMoveEStop(AxisNo);
                    }
                }
                else if (m_nBoardType == eMotionBoardType.Paix)
                {
                    if (mode == 0)
                    {
                        NMC2.nmc_DecStop(BoardInfo.m_nAxisIp[AxisNo].Item1, BoardInfo.m_nAxisIp[AxisNo].Item2);
                    }
                    else
                    {
                        NMC2.nmc_SuddenStop(BoardInfo.m_nAxisIp[AxisNo].Item1, BoardInfo.m_nAxisIp[AxisNo].Item2);
                    }
                }
            }
        }

        public static double GetCPos(int axis)
        {
            if (gMC.BoardFail) return 0;

            double dReadPos = 0;

            if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionNet)
            {
                var r = AlphaMotion_MotionNet.nmiAxGetCmdPos(AXIS.CARDNO, axis, ref dReadPos);
                dReadPos = dReadPos * m_dLeadPitch[axis] / m_dMotorPulse[axis];
                dReadPos = Convert.ToDouble(string.Format("{0:F3}", dReadPos));
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionComposer)
            {
                var r = AlphaMotion_MotionComposer.pmiAxGetCmdPos(AXIS.CARDNO, axis, ref dReadPos);
                dReadPos = dReadPos * m_dLeadPitch[axis] / m_dMotorPulse[axis];
                dReadPos = Convert.ToDouble(string.Format("{0:F3}", dReadPos));
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionPro)
            {
                double dCardNo = Math.Truncate((double)axis / 8);
                int AxisNo = axis % 8;
                int iPos = AlphaMotion_MotionPro.TMC304A_GetCommandPos((ushort)dCardNo, (ushort)AxisNo);

                dReadPos = iPos * m_dLeadPitch[axis] / 10000;
                dReadPos = Convert.ToDouble(string.Format("{0:F3}", dReadPos));
            }
            else if (m_nBoardType == eMotionBoardType.Ajin_ECAT)
            {
                Ajin.AxmStatusGetCmdPos(axis, ref dReadPos);
                dReadPos = Convert.ToDouble(string.Format("{0:F3}", dReadPos));
            }
            else if (m_nBoardType == eMotionBoardType.Paix)
            {
                int cmd;
                NMC2.nmc_GetCmdPos(BoardInfo.m_nAxisIp[axis].Item1, BoardInfo.m_nAxisIp[axis].Item2, out cmd);
                dReadPos = Convert.ToDouble(cmd) * m_dLeadPitch[axis] / m_dMotorPulse[axis];
                dReadPos = Convert.ToDouble(string.Format("{0:F3}", dReadPos));
            }

            return dReadPos;

        }

        public static double GetAPos(int axis)
        {
            if (gMC.BoardFail) return 0;

            double dReadPos = 0;

            if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionNet)
            {
                AlphaMotion_MotionNet.nmiAxGetActPos(AXIS.CARDNO, axis, ref dReadPos);
                if (m_nEncorder[axis] == 1)
                    dReadPos = dReadPos * m_dLeadPitch[axis] / m_dMotorPulse[axis] * -1;
                else
                    dReadPos = dReadPos * m_dLeadPitch[axis] / m_dMotorPulse[axis];

                dReadPos = Convert.ToDouble(string.Format("{0:F3}", dReadPos));
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionComposer)
            {
                AlphaMotion_MotionComposer.pmiAxGetActPos(AXIS.CARDNO, axis, ref dReadPos);
                if (m_nEncorder[axis] == 1)
                    dReadPos = dReadPos * m_dLeadPitch[axis] / m_dMotorPulse[axis] * -1;
                else
                    dReadPos = dReadPos * m_dLeadPitch[axis] / m_dMotorPulse[axis];

                dReadPos = Convert.ToDouble(string.Format("{0:F3}", dReadPos));
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionPro)
            {
                double dCardNo = Math.Truncate((double)axis / 8);
                int AxisNo = axis % 8;
                int iPos = AlphaMotion_MotionPro.TMC304A_GetActualPos((ushort)dCardNo, (ushort)AxisNo);

                dReadPos = iPos * m_dLeadPitch[axis] / 10000;
                dReadPos = Convert.ToDouble(string.Format("{0:F3}", dReadPos));
            }
            else if (m_nBoardType == eMotionBoardType.Ajin_ECAT)
            {
                Ajin.AxmStatusGetActPos(axis, ref dReadPos);
                dReadPos = Convert.ToDouble(string.Format("{0:F3}", dReadPos));
            }
            else if (m_nBoardType == eMotionBoardType.Paix)
            {
                int enc;
                NMC2.nmc_GetEncPos(BoardInfo.m_nAxisIp[axis].Item1, BoardInfo.m_nAxisIp[axis].Item2, out enc);
                dReadPos = Convert.ToDouble(enc) * m_dLeadPitch[axis] / m_dMotorPulse[axis];
                dReadPos = Convert.ToDouble(string.Format("{0:F3}", dReadPos));
            }
            return dReadPos;
        }

        public static int MotionDone(int axis, bool bInPosCheck = false)
        {
            if (gMC.BoardFail) return 0;

            int nRes = 0;

            if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionNet)
            {
                AlphaMotion_MotionNet.nmiAxCheckDone(AXIS.CARDNO, axis, ref nRes);

                if (GetAlarm(axis))
                {
                    nRes = 2;
                    Stop(axis);
                }
                else
                {
                    if (nRes == 0 && bInPosCheck)
                    {
                        if (!GetInPosition(axis))
                            nRes = 1;
                    }
                }
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionComposer)
            {
                AlphaMotion_MotionComposer.pmiAxCheckDone(AXIS.CARDNO, axis, ref nRes);

                if (GetAlarm(axis))
                {
                    nRes = 2;
                    Stop(axis);
                }
                else
                {
                    if (nRes == 0 && bInPosCheck)
                    {
                        if (!GetInPosition(axis))
                            nRes = 1;
                    }
                }
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionPro)
            {
                double dCardNo = Math.Truncate((double)axis / 8);
                int AxisNo = axis % 8;

                nRes = AlphaMotion_MotionPro.TMC304A_Done((ushort)dCardNo, (ushort)AxisNo);

                if (GetAlarm(axis))
                {
                    nRes = 2;
                    Stop(axis);
                }
                else
                {
                    if (nRes == 0 && bInPosCheck)
                    {
                        if (!GetInPosition(axis))
                            nRes = 1;
                    }
                }
            }
            else if (m_nBoardType == eMotionBoardType.Ajin_ECAT)
            {
                uint dwBusyStatus = 0;

                Ajin.AxmStatusReadInMotion(axis, ref dwBusyStatus);

                nRes = (int)dwBusyStatus;
                if (GetAlarm(axis))
                {
                    nRes = 2;
                    Stop(axis);
                }
                else
                {
                    if (dwBusyStatus == 0 && bInPosCheck)
                    {
                        if (!GetInPosition(axis))
                            nRes = 1;
                    }
                }
            }
            else if (m_nBoardType == eMotionBoardType.Paix)  // motion done 추가 체크
            {
                short nValue;
                NMC2.nmc_GetBusyStatus(BoardInfo.m_nAxisIp[axis].Item1, BoardInfo.m_nAxisIp[axis].Item2, out nValue);

                nRes = nValue;

                if (GetAlarm(axis))
                {
                    nRes = 2;
                    Stop(axis);
                }
                else
                {
                    if (nRes == 0 && bInPosCheck)
                    {
                        if (!GetInPosition(axis))
                            nRes = 1;
                    }
                }
            }

            return nRes;
        }

        public static void ServoOn(int axis, bool value)
        {
            if (gMC.BoardFail) return;

            if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionNet)
            {
                AlphaMotion_MotionNet.nmiAxSetServoOn(AXIS.CARDNO, axis, value ? 1 : 0);
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionComposer)
            {
                AlphaMotion_MotionComposer.pmiAxSetServoOn(AXIS.CARDNO, axis, value ? 1 : 0);
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionPro)
            {
                double dCardNo = Math.Truncate((double)axis / 8);
                int AxisNo = axis % 8;

                AlphaMotion_MotionPro.TMC304A_PutSvOn((ushort)dCardNo, (ushort)AxisNo, value ? (ushort)1 : (ushort)0);
            }
            else if (m_nBoardType == eMotionBoardType.Ajin_ECAT)
            {
                Ajin.AxmSignalServoOn(axis, value ? (uint)1 : (uint)0);
            }
            else if (m_nBoardType == eMotionBoardType.Paix)
            {
                if (m_nServoLvl[axis] == 0)
                    NMC2.nmc_SetServoOn(BoardInfo.m_nAxisIp[axis].Item1, BoardInfo.m_nAxisIp[axis].Item2, value ? (short)1 : (short)0);
                else
                    NMC2.nmc_SetServoOn(BoardInfo.m_nAxisIp[axis].Item1, BoardInfo.m_nAxisIp[axis].Item2, value ? (short)0 : (short)1);
            }
        }

        public static bool GetServoOn(int axis)
        {
            if (gMC.BoardFail) return false;

            if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionNet)
            {
                int iServoStatus = 0;
                AlphaMotion_MotionNet.nmiAxGetServoOn(AXIS.CARDNO, axis, ref iServoStatus);

                if (iServoStatus == 0x01)
                    return true;
                else
                    return false;
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionComposer)
            {
                int iServoStatus = 0;
                AlphaMotion_MotionComposer.pmiAxGetServoOn(AXIS.CARDNO, axis, ref iServoStatus);

                if (iServoStatus == 0x01)
                    return true;
                else
                    return false;
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionPro)
            {
                ushort usServoStatus = 0;
                double dCardNo = Math.Truncate((double)axis / 8);
                int AxisNo = axis % 8;
                usServoStatus = AlphaMotion_MotionPro.TMC304A_GetSvOn((ushort)dCardNo, (ushort)AxisNo);

                if (usServoStatus == 0x01)
                    return true;
                else
                    return false;
            }
            else if (m_nBoardType == eMotionBoardType.Ajin_ECAT)
            {
                uint uServoStatus = 0;
                Ajin.AxmSignalIsServoOn(axis, ref uServoStatus);

                if (uServoStatus == 0x01)
                    return true;
                else
                    return false;
            }
            else if (m_nBoardType == eMotionBoardType.Paix)
            {
                NMC2.NMCAXESMOTIONOUT struNMCAXESMOTIONOUT;
                NMC2.nmc_GetAxesMotionOut(BoardInfo.m_nAxisIp[axis].Item1, out struNMCAXESMOTIONOUT);

                if (struNMCAXESMOTIONOUT.nServoOn[BoardInfo.m_nAxisIp[axis].Item2] == 0x01)
                    return m_nServoLvl[axis] == 0 ? true : false;
                else
                    return m_nServoLvl[axis] == 0 ? false : true;
            }
            return false;
        }

        public static void AlarmClear(int axis, bool value)
        {
            if (gMC.BoardFail) return;

            if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionNet)
            {
                AlphaMotion_MotionNet.nmiAxSetServoReset(AXIS.CARDNO, axis, value ? 1 : 0);
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionComposer)
            {
                AlphaMotion_MotionComposer.pmiAxSetServoReset(AXIS.CARDNO, axis, value ? 1 : 0);
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionPro)
            {
                double dCardNo = Math.Truncate((double)axis / 8);
                int AxisNo = axis % 8;

                AlphaMotion_MotionPro.TMC304A_PutSvAlmRst((ushort)dCardNo, (ushort)AxisNo, value ? (ushort)1 : (ushort)0);
            }
            else if (m_nBoardType == eMotionBoardType.Ajin_ECAT)
            {
                Ajin.AxmSignalServoAlarmReset(axis, value ? (uint)1 : (uint)0);
            }
            else if (m_nBoardType == eMotionBoardType.Paix)
            {
                NMC2.nmc_SetAlarmResetOn(BoardInfo.m_nAxisIp[axis].Item1, BoardInfo.m_nAxisIp[axis].Item2, value ? (short)1 : (short)0);
            }
        }

        public static bool GetAlarmClear(int axis)
        {
            if (gMC.BoardFail) return false;

            if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionNet)
            {
                int iResetStatus = 0;

                AlphaMotion_MotionNet.nmiAxGetServoReset(AXIS.CARDNO, axis, ref iResetStatus);

                if (iResetStatus == 1)
                    return true;
                else
                    return false;
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionComposer)
            {
                int iResetStatus = 0;

                AlphaMotion_MotionComposer.pmiAxGetServoReset(AXIS.CARDNO, axis, ref iResetStatus);

                if (iResetStatus == 1)
                    return true;
                else
                    return false;
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionPro)
            {
                ushort usResetStatus = 0;
                double dCardNo = Math.Truncate((double)axis / 8);
                int AxisNo = axis % 8;
                usResetStatus = AlphaMotion_MotionPro.TMC304A_GetSvAlmRst((ushort)dCardNo, (ushort)AxisNo);

                if (usResetStatus == 0)
                    return false;
                else
                    return true;
            }
            else if (m_nBoardType == eMotionBoardType.Ajin_ECAT)
            {
                uint uResetStatus = 0;

                Ajin.AxmSignalReadOutputBit(axis, 1, ref uResetStatus);

                if (uResetStatus == 0)
                    return false;
                else
                    return true;
            }
            else if (m_nBoardType == eMotionBoardType.Paix)
            {
                NMC2.NMCAXESMOTIONOUT struNMCAXESMOTIONOUT;
                NMC2.nmc_GetAxesMotionOut(BoardInfo.m_nAxisIp[axis].Item1, out struNMCAXESMOTIONOUT);

                if (struNMCAXESMOTIONOUT.nAlarmResetOn[BoardInfo.m_nAxisIp[axis].Item2] == 0x01)
                    return true;
                else
                    return false;
            }
            return false;
        }

        public static bool GetAlarm(int axis)
        {
            if (gMC.BoardFail) return false;

            if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionNet)
            {
                uint iServoStatus = 0;

                AlphaMotion_MotionNet.nmiAxGetMechanical(AXIS.CARDNO, axis, ref iServoStatus);

                if ((iServoStatus & AlphaMotion_MotionNet.emMEC_S_ALM) == AlphaMotion_MotionNet.emMEC_S_ALM)
                    return true;
                else
                    return false;
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionComposer)
            {
                int iServoStatus = 0;
                AlphaMotion_MotionComposer.pmiAxGetMechanical(AXIS.CARDNO, axis, ref iServoStatus);

                if ((iServoStatus & AlphaMotion_MotionComposer.emMEC_S_ALM) == AlphaMotion_MotionComposer.emMEC_S_ALM)
                    return true;
                else
                    return false;
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionPro)
            {
                double dCardNo = Math.Truncate((double)axis / 8);
                int AxisNo = axis % 8;
                ushort wCardStatus = AlphaMotion_MotionPro.TMC304A_GetCardStatus((ushort)dCardNo, (ushort)AxisNo);

                if ((wCardStatus & 0x10) == 0x10)
                    return true;
                else
                    return false;
            }
            else if (m_nBoardType == eMotionBoardType.Ajin_ECAT)
            {
                uint uiServoStatus = 0;

                Ajin.AxmStatusReadMechanical(axis, ref uiServoStatus);

                if ((uiServoStatus & (uint)AXT_MOTION_QIMECHANICAL_SIGNAL.QIMECHANICAL_ALARM_LEVEL) == (uint)AXT_MOTION_QIMECHANICAL_SIGNAL.QIMECHANICAL_ALARM_LEVEL)
                    return true;
                else
                    return false;
            }
            else if (m_nBoardType == eMotionBoardType.Paix)
            {
                NMC2.NMCAXESEXPR pNmcData;
                NMC2.nmc_GetAxesExpress(BoardInfo.m_nAxisIp[axis].Item1, out pNmcData);

                if (pNmcData.nAlarm[BoardInfo.m_nAxisIp[axis].Item2] == 1)
                    return true;
                else
                    return false;
            }
            return false;
        }

        public static bool GetHome(int axis)
        {
            if (gMC.BoardFail) return false;

            if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionNet)
            {
                uint iServoStatus = 0;

                AlphaMotion_MotionNet.nmiAxGetMechanical(AXIS.CARDNO, axis, ref iServoStatus);

                if ((iServoStatus & AlphaMotion_MotionNet.emMEC_S_ORG) == AlphaMotion_MotionNet.emMEC_S_ORG)
                    return true;
                else
                    return false;
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionComposer)
            {
                int iServoStatus = 0;

                AlphaMotion_MotionComposer.pmiAxGetMechanical(AXIS.CARDNO, axis, ref iServoStatus);

                if ((iServoStatus & AlphaMotion_MotionComposer.emMEC_S_ORG) == AlphaMotion_MotionComposer.emMEC_S_ORG)
                    return true;
                else
                    return false;
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionPro)
            {
                double dCardNo = Math.Truncate((double)axis / 8);
                int AxisNo = axis % 8;
                ushort wCardStatus = AlphaMotion_MotionPro.TMC304A_GetCardStatus((ushort)dCardNo, (ushort)AxisNo);

                if ((wCardStatus & 0x01) == 0x01)
                    return true;
                else
                    return false;
            }
            else if (m_nBoardType == eMotionBoardType.Ajin_ECAT)
            {
                uint uiServoStatus = 0;

                Ajin.AxmStatusReadMechanical(axis, ref uiServoStatus);

                if ((uiServoStatus & (uint)AXT_MOTION_QIMECHANICAL_SIGNAL.QIMECHANICAL_ORG_LEVEL) == (uint)AXT_MOTION_QIMECHANICAL_SIGNAL.QIMECHANICAL_ORG_LEVEL)
                    return true;
                else
                    return false;
            }
            else if (m_nBoardType == eMotionBoardType.Paix)
            {
                NMC2.NMCAXESEXPR pNmcData;
                NMC2.nmc_GetAxesExpress(BoardInfo.m_nAxisIp[axis].Item1, out pNmcData);

                if (pNmcData.nNear[BoardInfo.m_nAxisIp[axis].Item2] == 1)
                    return true;
                else
                    return false;
            }
            return false;
        }

        public static bool GetPLimit(int axis)
        {
            if (gMC.BoardFail) return false;

            if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionNet)
            {
                uint iServoStatus = 0;

                AlphaMotion_MotionNet.nmiAxGetMechanical(AXIS.CARDNO, axis, ref iServoStatus);

                if ((iServoStatus & AlphaMotion_MotionNet.emMEC_S_ELP) == AlphaMotion_MotionNet.emMEC_S_ELP)
                    return true;
                else
                    return false;
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionComposer)
            {
                int iServoStatus = 0;

                AlphaMotion_MotionComposer.pmiAxGetMechanical(AXIS.CARDNO, axis, ref iServoStatus);

                if ((iServoStatus & AlphaMotion_MotionComposer.emMEC_S_ELP) == AlphaMotion_MotionComposer.emMEC_S_ELP)
                    return true;
                else
                    return false;
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionPro)
            {
                double dCardNo = Math.Truncate((double)axis / 8);
                int AxisNo = axis % 8;
                ushort wCardStatus = AlphaMotion_MotionPro.TMC304A_GetCardStatus((ushort)dCardNo, (ushort)AxisNo);

                if ((wCardStatus & 0x20) == 0x20)
                    return true;
                else
                    return false;
            }
            else if (m_nBoardType == eMotionBoardType.Ajin_ECAT)
            {
                uint uiServoStatus = 0;

                Ajin.AxmStatusReadMechanical(axis, ref uiServoStatus);

                if ((uiServoStatus & (uint)AXT_MOTION_QIMECHANICAL_SIGNAL.QIMECHANICAL_PELM_LEVEL) == (uint)AXT_MOTION_QIMECHANICAL_SIGNAL.QIMECHANICAL_PELM_LEVEL)
                    return true;
                else
                    return false;
            }
            else if (m_nBoardType == eMotionBoardType.Paix)
            {
                NMC2.NMCAXESEXPR pNmcData;
                NMC2.nmc_GetAxesExpress(BoardInfo.m_nAxisIp[axis].Item1, out pNmcData);

                if (pNmcData.nPLimit[BoardInfo.m_nAxisIp[axis].Item2] == 1)
                    return true;
                else
                    return false;
            }
            return false;
        }

        public static bool GetNLimit(int axis)
        {
            if (gMC.BoardFail) return false;

            if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionNet)
            {
                uint iServoStatus = 0;

                AlphaMotion_MotionNet.nmiAxGetMechanical(AXIS.CARDNO, axis, ref iServoStatus);

                if ((iServoStatus & AlphaMotion_MotionNet.emMEC_S_ELN) == AlphaMotion_MotionNet.emMEC_S_ELN)
                    return true;
                else
                    return false;
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionComposer)
            {
                int iServoStatus = 0;

                AlphaMotion_MotionComposer.pmiAxGetMechanical(AXIS.CARDNO, axis, ref iServoStatus);

                if ((iServoStatus & AlphaMotion_MotionComposer.emMEC_S_ELN) == AlphaMotion_MotionComposer.emMEC_S_ELN)
                    return true;
                else
                    return false;
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionPro)
            {
                double dCardNo = Math.Truncate((double)axis / 8);
                int AxisNo = axis % 8;
                ushort wCardStatus = AlphaMotion_MotionPro.TMC304A_GetCardStatus((ushort)dCardNo, (ushort)AxisNo);

                if ((wCardStatus & 0x40) == 0x40)
                    return true;
                else
                    return false;
            }
            else if (m_nBoardType == eMotionBoardType.Ajin_ECAT)
            {
                uint uiServoStatus = 0;

                Ajin.AxmStatusReadMechanical(axis, ref uiServoStatus);

                if ((uiServoStatus & (uint)AXT_MOTION_QIMECHANICAL_SIGNAL.QIMECHANICAL_NELM_LEVEL) == (uint)AXT_MOTION_QIMECHANICAL_SIGNAL.QIMECHANICAL_NELM_LEVEL)
                    return true;
                else
                    return false;
            }
            else if (m_nBoardType == eMotionBoardType.Paix)
            {
                NMC2.NMCAXESEXPR pNmcData;
                NMC2.nmc_GetAxesExpress(BoardInfo.m_nAxisIp[axis].Item1, out pNmcData);

                if (pNmcData.nMLimit[BoardInfo.m_nAxisIp[axis].Item2] == 1)
                    return true;
                else
                    return false;
            }
            return false;
        }

        public static bool GetInPosition(int axis)
        {
            if (gMC.BoardFail) return false;

            if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionNet)
            {
                uint iServoStatus = 0;

                AlphaMotion_MotionNet.nmiAxGetMechanical(AXIS.CARDNO, axis, ref iServoStatus);

                if ((iServoStatus & AlphaMotion_MotionNet.emMEC_S_INP) == AlphaMotion_MotionNet.emMEC_S_INP)
                    return true;
                else
                    return false;
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionComposer)
            {
                int iServoStatus = 0;

                AlphaMotion_MotionComposer.pmiAxGetMechanical(AXIS.CARDNO, axis, ref iServoStatus);

                if ((iServoStatus & AlphaMotion_MotionComposer.emMEC_S_INP) == AlphaMotion_MotionComposer.emMEC_S_INP)
                    return true;
                else
                    return false;
            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionPro)
            {
                double dCardNo = Math.Truncate((double)axis / 8);
                int AxisNo = axis % 8;
                ushort wCardStatus = AlphaMotion_MotionPro.TMC304A_GetCardStatus((ushort)dCardNo, (ushort)AxisNo);

                if ((wCardStatus & 0x08) == 0x08)
                    return true;
                else
                    return false;
            }
            else if (m_nBoardType == eMotionBoardType.Ajin_ECAT)
            {
                uint uiServoStatus = 0;

                Ajin.AxmStatusReadMechanical(axis, ref uiServoStatus);

                if ((uiServoStatus & (uint)AXT_MOTION_QIMECHANICAL_SIGNAL.QIMECHANICAL_INP_LEVEL) == (uint)AXT_MOTION_QIMECHANICAL_SIGNAL.QIMECHANICAL_INP_LEVEL)
                    return true;
                else
                    return false;
            }
            else if (m_nBoardType == eMotionBoardType.Paix)
            {
                NMC2.NMCAXESEXPR pNmcData;
                NMC2.nmc_GetAxesExpress(BoardInfo.m_nAxisIp[axis].Item1, out pNmcData);

                if (pNmcData.nInpo[BoardInfo.m_nAxisIp[axis].Item2] == 1)
                    return true;
                else
                    return false;
            }
            return false;
        }

        public static void ResetTrigger(int axis, bool value)
        {
            if (gMC.BoardFail) return;

            if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionNet)
            {

            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionPro)
            {

            }
            else if (m_nBoardType == eMotionBoardType.Ajin_ECAT)
            {

            }
            else if (m_nBoardType == eMotionBoardType.Paix)
            {

            }
        }

        public static void OnceTrigger(int axis, bool value)
        {
            if (gMC.BoardFail) return;

            //원샷 트리거 주기 2usec ~ 4000usec(4msec)

            if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionNet)
            {

            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionPro)
            {

            }
            else if (m_nBoardType == eMotionBoardType.Ajin_ECAT)
            {

            }
            else if (m_nBoardType == eMotionBoardType.Paix)
            {

            }
        }

        public static void TriAbsPosSet(int axis, short dTrig_Num)
        {
            if (gMC.BoardFail) return;

            //double nPulse_width = 4000;   // 50usec
            //트리거 레벨 설정

            if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionNet)
            {

            }
            else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionPro)
            {

            }
            else if (m_nBoardType == eMotionBoardType.Ajin_ECAT)
            {

            }
            else if (m_nBoardType == eMotionBoardType.Paix)
            {

            }
        }

        /// <summary>
        /// 파익스 전용 
        /// </summary>
        public static void SetSpeed(short nAxisNo, double dDriveSpeed, double dAcc)
        {
            if (gMC.BoardFail) return;

            if (dDriveSpeed <= 0)
            {
                dDriveSpeed = 1;
            }

            dAcc = 1000 * dDriveSpeed / dAcc;

            if (dAcc <= 0)
            {
                dAcc = dDriveSpeed * 3;
            }

            if (dDriveSpeed > m_dMaxSpeed[nAxisNo])
                dDriveSpeed = m_dMaxSpeed[nAxisNo];

            NMC2.nmc_SetSpeed(BoardInfo.m_nAxisIp[nAxisNo].Item1, BoardInfo.m_nAxisIp[nAxisNo].Item2, 1, dAcc, dAcc, dDriveSpeed);
        }

        public static void Home(int axis)
        {
            if (gMC.BoardFail) return;

            double dHomeVel = 0;
            double dHomeAcl = 0;
            double dCardNo = Math.Truncate((double)axis / 8);
            int AxisNo = axis % 8;
            int nDone = 0;

            switch (m_nHomeStep[axis])
            {
                case 0:
                    if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionNet)
                    {
                        dHomeVel = m_dHomeSpeed[axis] * (m_dMotorPulse[axis] / m_dLeadPitch[axis]);
                        dHomeAcl = 100;

                        AlphaMotion_MotionNet.nmiAxSetSoftLimitEnable(AXIS.CARDNO, axis, 0);   //Soft Limit Disable
                        AlphaMotion_MotionNet.nmiAxHomeSetVelProf(AXIS.CARDNO, axis, 1, dHomeVel, dHomeVel / 10, dHomeAcl);
                        AlphaMotion_MotionNet.nmiAxHomeSetDir(AXIS.CARDNO, axis, m_nHomeDir[axis]);
                        AlphaMotion_MotionNet.nmiAxHomeSetEscapePul(AXIS.CARDNO, axis, 10);
                        AlphaMotion_MotionNet.nmiAxHomeSetType(AXIS.CARDNO, axis, m_nHomeMethod[axis]);
                        AlphaMotion_MotionNet.nmiAxHomeSetShiftDist(AXIS.CARDNO, axis, m_dHomeOffset[axis] * (m_dMotorPulse[axis] / m_dLeadPitch[axis]));
                        AlphaMotion_MotionNet.nmiAxHomeMove(AXIS.CARDNO, axis);
                    }
                    else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionComposer)
                    {
                        dHomeVel = m_dHomeSpeed[axis] * (m_dMotorPulse[axis] / m_dLeadPitch[axis]);
                        dHomeAcl = 100;

                        AlphaMotion_MotionComposer.pmiAxSetSoftLimitEnable(AXIS.CARDNO, axis, 0);  //Soft Limit Disable
                        AlphaMotion_MotionComposer.pmiAxHomeSetVelProf(AXIS.CARDNO, axis, 1, dHomeVel, dHomeVel / 10, dHomeAcl);
                        AlphaMotion_MotionComposer.pmiAxHomeSetDir(AXIS.CARDNO, axis, m_nHomeDir[axis]);
                        AlphaMotion_MotionComposer.pmiAxHomeSetEscapePul(AXIS.CARDNO, axis, 10);
                        AlphaMotion_MotionComposer.pmiAxHomeSetType(AXIS.CARDNO, axis, m_nHomeMethod[axis]);
                        AlphaMotion_MotionComposer.pmiAxHomeSetShiftDist(AXIS.CARDNO, axis, m_dHomeOffset[axis] * (m_dMotorPulse[axis] / m_dLeadPitch[axis]));
                        AlphaMotion_MotionComposer.pmiAxHomeMove(AXIS.CARDNO, axis);
                    }
                    else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionPro)
                    {
                        dHomeVel = m_dHomeSpeed[axis] * (10000 / m_dLeadPitch[axis]);
                        dHomeAcl = 100;

                        uint dInitVel = Convert.ToUInt32(dHomeVel / 10);
                        uint dWorkVel;
                        uint dTacc;
                        int dShiftPos = Convert.ToInt32(m_dHomeOffset[axis] * (10000 / m_dLeadPitch[axis]));

                        dWorkVel = Convert.ToUInt32(dHomeVel);
                        dTacc = Convert.ToUInt32(dHomeAcl);

                        AlphaMotion_MotionPro.TMC304A_SetHomeDir((ushort)dCardNo, (ushort)AxisNo, (ushort)m_nHomeDir[axis]);
                        AlphaMotion_MotionPro.TMC304A_SetHomeMode((ushort)dCardNo, (ushort)AxisNo, (ushort)m_nHomeMethod[axis]);
                        // Home Move의 시작 속도, 운전속도, 가속도, 감속도를 설정합니다.
                        AlphaMotion_MotionPro.TMC304A_SetHomeSpeed((ushort)dCardNo, (ushort)AxisNo, (uint)dInitVel, (uint)dWorkVel, (uint)dTacc);
                        // Home Move 완료 후 Offset 위치를 설정 합니다.
                        AlphaMotion_MotionPro.TMC304A_SetHomeOffset((ushort)dCardNo, (ushort)AxisNo, (int)dShiftPos);

                        // Home Move를 시작 합니다.
                        AlphaMotion_MotionPro.TMC304A_Home_Move((ushort)dCardNo, (ushort)AxisNo);
                    }
                    else if (m_nBoardType == eMotionBoardType.Ajin_ECAT)
                    {
                        //  lHmDir     0 : (-)Direction    1 : (+)Direction
                        //  lHmsig     0 : PosEndLimit     1 : NegEndLimit      4 : HomeSensor
                        //  dwZphas  [Z phase is searching or not]     0 : Not Use     1 : Used
                        //  dHClrTim [Delay time of Position Clear after searching Home sensor]
                        //  dHOffset [Setup Offset movement value after searching Home sensor]

                        int nHmDir = m_nHomeDir[axis];
                        uint nHmsig = Convert.ToUInt32(m_nHomeMethod[axis]);
                        uint nZphas = (uint)m_nHomeUseZP[axis];
                        double dHClrTim = gFrm.AxisTest != null ? 3000 : 1000;
                        double dOffset = m_dHomeOffset[axis];

                        var n = Ajin.AxmHomeSetMethod(axis, nHmDir, nHmsig, nZphas, dHClrTim, dOffset);

                        double dVelFirst = m_dHomeSpeed[axis];
                        double dVelSecond = m_dHomeSpeed[axis];
                        double dVelThird = 5;
                        double dVelLast = 1;
                        Ajin.AxmHomeSetVel(axis, dVelFirst, dVelSecond, dVelThird, dVelLast, 0.2, 0.2);
                        Ajin.AxmHomeSetStart(axis);
                    }
                    else if (m_nBoardType == eMotionBoardType.Paix)
                    {
                        double dHomeSpeed0 = m_dHomeSpeed[axis];
                        double dStart0 = 1;
                        double dAcc0 = m_dHomeSpeed[axis] * 3;
                        double dDec0 = m_dHomeSpeed[axis] * 3;
                        double dHomeSpeed1 = 5;
                        double dStart1 = 1;
                        double dAcc1 = 15;
                        double dDec1 = 15;
                        double dHomeSpeed2 = 1;
                        double dStart2 = 1;
                        double dAcc2 = 3;
                        double dDec2 = 3;
                        double dOffsetSpeed = 0;
                        double dOffsetStart = 0;
                        double dOffsetAcc = 0;
                        double dOffsetDec = 0;

                        NMC2.nmc_SetHomeSpeedAccDec(BoardInfo.m_nAxisIp[axis].Item1, BoardInfo.m_nAxisIp[axis].Item2,
                            dHomeSpeed0, dStart0, dAcc0, dDec0,
                            dHomeSpeed1, dStart1, dAcc1, dDec1,
                            dHomeSpeed2, dStart2, dAcc2, dDec2,
                            dOffsetSpeed, dOffsetStart, dOffsetAcc, dOffsetDec);

                        short nHomeMode = (short)m_nHomeMethod[axis];

                        if (nHomeMode > 1)
                            nHomeMode += (short)m_nHomeDir[axis];

                        if (nHomeMode < 4)
                        {
                            if (m_nHomeUseZP[axis] == 1)
                                nHomeMode |= 0x80;
                        }

                        //@brief      원점이동을 명령합니다.
                        //@param[in]  nNmcNo          장치번호
                        //@param[in]  nAxisNo         설정할 축 번호
                        //@param[in]  nHomeMode       원점이동 형태를 설정합니다.\n
                        //                            (0=+Limit, 1=-Limit, 2=+Near, 3=-Near, 4= -Z, 5= +Z)\n
                        //                            자세한 내용은 설명서를 참고하십시오.
                        //@param[in]  nHomeEndMode    원점이동 완료 후, 위치값 설정(설명서 참고)
                        //@param[in]  dOffset         원점이동 완료 후, Offset 이동 위치값
                        //@param[in]  nReserve        예약변수(0을 설정하십시오.)

                        NMC2.nmc_HomeMove(BoardInfo.m_nAxisIp[axis].Item1, BoardInfo.m_nAxisIp[axis].Item2, nHomeMode, 0, m_dHomeOffset[axis], 0);
                    }

                    m_nHomeStep[axis] = 1;
                    return;

                case 1:
                    if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionNet)
                    {
                        AlphaMotion_MotionNet.nmiAxHomeCheckDone(AXIS.CARDNO, axis, ref nDone);

                        if (nDone != 0) return;

                        AlphaMotion_MotionNet.nmiAxSetCmdPos(0, axis, 0);
                        AlphaMotion_MotionNet.nmiAxSetActPos(0, axis, 0);
                        AlphaMotion_MotionNet.nmiAxSetSoftLimitEnable(AXIS.CARDNO, axis, 1);   //Soft Limit Enable
                    }
                    else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionComposer)
                    {
                        AlphaMotion_MotionComposer.pmiAxHomeCheckDone(AXIS.CARDNO, axis, ref nDone);

                        if (nDone != 0) return;

                        AlphaMotion_MotionComposer.pmiAxSetCmdPos(0, axis, 0);
                        AlphaMotion_MotionComposer.pmiAxSetActPos(0, axis, 0);
                        AlphaMotion_MotionComposer.pmiAxSetSoftLimitEnable(AXIS.CARDNO, axis, 1);  //Soft Limit Enable
                    }
                    else if (m_nBoardType == eMotionBoardType.AlphaMotion_MotionPro)
                    {
                        nDone = AlphaMotion_MotionPro.TMC304A_Done((ushort)dCardNo, (ushort)AxisNo);

                        if (nDone != 0) return;
                    }
                    else if (m_nBoardType == eMotionBoardType.Ajin_ECAT)
                    {
                        uint wHomeResult = 0;
                        Ajin.AxmHomeGetResult(axis, ref wHomeResult);

                        if (wHomeResult == (uint)AXT_MOTION_HOME_RESULT.HOME_SEARCHING)
                        {
                            if (wHomeResult != (uint)AXT_MOTION_HOME_RESULT.HOME_SUCCESS) return;
                        }
                    }
                    else if (m_nBoardType == eMotionBoardType.Paix)
                    {
                        NMC2.NMCHOMEFLAG stctNMCHOMEFLAG = new NMC2.NMCHOMEFLAG();
                        NMC2.nmc_GetHomeStatus(BoardInfo.m_nAxisIp[axis].Item1, out stctNMCHOMEFLAG);

                        if (stctNMCHOMEFLAG.nSrchFlag[BoardInfo.m_nAxisIp[axis].Item2] != 0)
                            return;

                        NMC2.nmc_SetCmdPos(BoardInfo.m_nAxisIp[axis].Item1, BoardInfo.m_nAxisIp[axis].Item2, 0);
                        NMC2.nmc_SetEncPos(BoardInfo.m_nAxisIp[axis].Item1, BoardInfo.m_nAxisIp[axis].Item2, 0);
                    }

                    m_nHomeStep[axis] = 100;
                    return;

                case 100:
                    // ********************************************************************
                    //  HOME MOTION 완료
                    // ********************************************************************

                    m_bHome[axis] = true;
                    m_nHomeStep[axis] = 0;
                    return;
            }
        }

        public static void OverrideCheck()
        {
            while (true)
            {
                for (int i = 0; i < m_nMaxAxis; i++)
                {
                    if (m_nOverride[i] != 0)
                    {
                        if (MotionDone(i) == 0 || MotionDone(i) == 2)
                        {
                            m_nOverride[i] = 0;
                        }
                        else
                        {
                            double dReadPos = GetCPos(i);

                            if (m_nOverride[i] == 1)
                            {
                                if (dReadPos > m_dOverridePos[i])
                                {
                                    MoveOverrideVel(i, m_dOverrideVel[i]);
                                    m_nOverride[i] = 0;
                                }
                            }
                            else if (m_nOverride[i] == 2)
                            {
                                if (dReadPos < m_dOverridePos[i])
                                {
                                    MoveOverrideVel(i, m_dOverrideVel[i]);
                                    m_nOverride[i] = 0;
                                }
                            }
                        }
                    }
                }
                Thread.Sleep(1);
            }
        }
    }

    public enum enContiType { Line = 0, Arc, Circle, Output }
    public class ContiNode : ICloneable
    {
        public double[] dStartPos = new double[2];  //X, Y
        public double[] dEndPos = new double[2];
        public double[] dCenterPos = new double[2];
        public double dRadius = 0;
        public enContiType eType = 0;
        public double dStartAngle = 0;
        public double dEndAngle = 0;
        public double dVelocity = 10;
        public double dAccel = 100;
        public uint nCWDir = 0;
        public int nNodeNo = 0;
        public int nOutSize = 1; // lSize :  동시에 출력할 IO 접점 수 (1 ~ 8)
        public int nOutModuleType = 1; // lModuleNo : dwModuleType=0 일때 는 축번호, dwModuleType=1일 경우는 Digital I/O Module No.
        public int[] nOutModuleNo;
        public int[] nOutBit;          // lpBit : 출력 접점에 대한 Offset 위치
        public int[] nOutOffOn;          // lpOffOn : 해당 출력 접점의 출력값 [LOW(0), HIGH(1)]
        public double[] dOutDistTime;    // dpDistTime : 거리 값(pulse), 시간 값(msec) => 모션 프로파일 종점을 기준으로 한다.
        public int[] nOutDistTimeMode;   // lpDistTimeMode : 0=거리 모드, 1=시간모드 => 모션 프로파일 종점을 기준으로 한다.

        public object Clone()
        {
            ContiNode copy = new ContiNode();
            copy.dStartPos = this.dStartPos.Clone() as double[];
            copy.dEndPos = this.dEndPos.Clone() as double[];
            copy.dCenterPos = this.dCenterPos.Clone() as double[];
            copy.dRadius = this.dRadius;
            copy.eType = this.eType;
            copy.dStartAngle = this.dStartAngle;
            copy.dEndAngle = this.dEndAngle;
            copy.nCWDir = this.nCWDir;
            copy.nNodeNo = this.nNodeNo;
            copy.nOutSize = this.nOutSize;
            copy.nOutModuleType = this.nOutModuleType;
            copy.nOutModuleNo = this.nOutModuleNo;
            copy.nOutBit = this.nOutBit;
            copy.nOutOffOn = this.nOutOffOn;
            copy.dOutDistTime = this.dOutDistTime;
            copy.nOutDistTimeMode = this.nOutDistTimeMode;

            return copy;
        }

        public ContiNode() { }

        public ContiNode(enContiType _Type, double[] _StartPos, double[] _EndPos, int _NodeNo = -1)
        {
            eType = _Type;
            dStartPos = _StartPos;
            dEndPos = _EndPos;
            nNodeNo = _NodeNo;
        }
        public ContiNode(enContiType _Type, double[] _StartPos, double[] _EndPos, double _Velocity, double _Accel)
        {
            eType = _Type;
            dStartPos = _StartPos;
            dEndPos = _EndPos;
            dVelocity = _Velocity;
            dAccel = _Accel;
        }

        public ContiNode(enContiType _Type, double[] _StartPos, double[] _CenterPos, double[] _EndPos, double _Radius, uint _CWDir, double _StartAngle, double _EndAngle, int _NodeNo = -1)
        {
            eType = _Type;
            dStartPos = _StartPos;
            dCenterPos = _CenterPos;
            dEndPos = _EndPos;
            dRadius = _Radius;
            nCWDir = _CWDir;
            dStartAngle = _StartAngle;
            dEndAngle = _EndAngle;
            nNodeNo = _NodeNo;
        }
        public ContiNode(enContiType _Type, int _Size, int _ModuleType, int[] _ModuleNo, int[] _Bit, int[] _OffOn, double[] _DistTime, int[] _DistTimeMode, int _NodeNo = -1)
        {
            eType = _Type;
            nOutSize = _Size;
            nOutModuleType = _ModuleType;
            nOutModuleNo = _ModuleNo;
            nOutBit = _Bit;
            nOutOffOn = _OffOn;
            dOutDistTime = _DistTime;
            nOutDistTimeMode = _DistTimeMode;
        }
    }
}
