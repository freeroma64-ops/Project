using System;
using System.Data.OleDb;

namespace Macro
{
    public class gErr
    {
        public static void ErrorMessage(int ErrCode) 
        {
            if (gMC.CurrMode == CurrModeID.ID_ERROR) return;

            if (gMC.CurrMode == CurrModeID.ID_ORIGIN || gMC.CurrMode == CurrModeID.ID_SEMIORIGIN) 
            {
                gAxis.AllStop();

                gSeq.LD.m_bSemiHome = false;
                gSeq.Shuttle.m_bSemiHome = false;
                gSeq.Laser.m_bSemiHome = false;
                gSeq.ULD.m_bSemiHome = false;
            }

            gMC.IgnoreBuzzer = false;
            gMC.CurrMode = CurrModeID.ID_ERROR;
            gMC.ErrorCode = ErrCode;
            gAlarmInfo.Error = true;

            gOP.CurrStepLog();

            gFrm.Main.Invoke(gFrm.Main.SendMessage, new object[] { SendMsg.IniProgress, "" });
            gFrm.Main.Invoke(gFrm.Main.SendMessage, new object[] { SendMsg.ErrorMsg, "1" });

            gMES.SetAlarm();
            
            if (gUse.EQPStateReportNew)
                gMES.SetNewEquipmentStateChange(eEQPStateNew.Down);
            else
                gMES.SetEquipmentStateChange(eEQPState.Pause);

            gData.SaveLog(string.Format("[Error Code] - {0} [Error Name] - {1}", ErrCode, gMC.ErrorName[ErrCode]));
            gLogStandard.SaveEfficiencyLog(LogEfficiencyType.Down, LogUnitName.ALL, (int)LogEfficiencyType.Down, "");
            gLogStandard.SaveEfficiencyLog(LogEfficiencyType.Red, LogUnitName.ALL, (int)LogEfficiencyType.Red, "Tower Lamp Red");
            gLogStandard.SaveEfficiencyLog(LogEfficiencyType.Unlock, LogUnitName.ALL, (int)LogEfficiencyType.Unlock, "Interlock Unlock");
            gData.SaveHMErrorLOG(eHMErrorEvent.ERROR);
            gScan.SetErrorTime();
            return;
        }
        
        public static void ScanError()
        {
            if (gMC.BoardFail) return;

            if (gIO.I_EmgSW)
            {
                gMC.HomeFinish = false;

                for (int i = 0; i < gAxis.m_nMaxAxis; i++)
                {
                    gAxis.ServoOn(i, false);
                }
                gErr.ErrorMessage(7);
                return;
            }
            if (!gIO.I_MainAir)
            {
                gErr.ErrorMessage(8);
                return;
            }
            if (gMC.CurrMode == CurrModeID.ID_AUTO || gMC.CurrMode == CurrModeID.ID_TEST || gMC.CurrMode == CurrModeID.ID_ORIGIN)
            {
                if (gUse.Door && !gIO.I_DoorClose)
                {
                    gErr.ErrorMessage(9);
                    return;
                }
            }
        }
        
        public static void DataLoad()
        {
            OleDbDataReader mydata;
            int i = 0;
            try
            {
                string sql = "SELECT * FROM ErrorList" + " ORDER BY ID";

                OleDbCommand adoError = new OleDbCommand(sql);
                adoError.Connection = gMC.adoConn;
                mydata = adoError.ExecuteReader();

                while (mydata.Read())
                {
                    i++;
                    gMC.ErrorLevel[i] = Convert.ToInt32(mydata.GetValue(1));
                    gMC.ErrorName[i] = mydata.GetValue(2).ToString();
                }

                i = 0;
                sql = "SELECT * FROM ErrorList_Eng ORDER BY ID";
                adoError = new OleDbCommand(sql);
                adoError.Connection = gMC.adoConn;
                mydata = adoError.ExecuteReader();

                while (mydata.Read())
                {
                    i++;
                    gMC.ErrorName_Eng[i] = mydata.GetValue(2).ToString();
                    if (gMC.Language == eLanguage.English)
                        gMC.ErrorName[i] = mydata.GetValue(2).ToString();
                }
            }
            catch (Exception ex)
            {
                gData.SaveLog(string.Format("Error Data Load Fail - {0}", ex.Message));
            }
        }
    }
}
