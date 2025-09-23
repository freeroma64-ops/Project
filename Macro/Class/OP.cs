using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace Macro
{
    public class gOP
    {
        static bool m_bSetSW;
        static bool m_bSemiRunInterlock = false;
        public static void SwitchControl()
        {
            InitialSW();

            if (gIO.I_OPStop && !m_bSetSW)
            {
                SetStop();
                m_bSetSW = true;
            }
            if (!gIO.I_OPStop)
            {
                m_bSetSW = false;
            }
        }

        public static void SetStart()
        {
            if (gMC.Window != WindowID.ID_MAIN) return;
            if (gMC.CurrMode == CurrModeID.ID_AUTO) return;

            if (!gMC.HomeFinish)
            {
                gUtil.MsgBox(gMC.Language == eLanguage.Korean ? "원점 복귀 해주세요..." : "Please Initialize...");
                return;
            }
            if (gMC.CurrMode == CurrModeID.ID_ERROR)
            {
                if (gFrm.Error != null)
                {
                    gFrm.Main.Invoke(gFrm.Main.SendMessage, new object[] { SendMsg.BringToFront, "" });
                }
                gData.SaveLog("[OP Start] Now Handler Error Condition");
                return;
            }
            if (gMC.CurrMode == CurrModeID.ID_ORIGIN)
            {
                gData.SaveLog("[OP Start] Now Handler Initialize...");
                return;
            }
            if (gMC.CurrMode == CurrModeID.ID_SEMIORIGIN)
            {
                gData.SaveLog("[OP Start] Now Handler Semi Initialize...");
                return;
            }
            if (gFrm.Msg != null)
            {
                gFrm.Main.Invoke(gFrm.Main.SendMessage, new object[] { SendMsg.BringToFront, "" });
                gData.SaveLog("[OP Start] There is a message window.");
                return;
            }
            if (!gUse.DryRun && !gSeq.Laser.m_bJobChangeOK)
            {
                if (gMC.Language == eLanguage.Korean)
                    gUtil.MsgBox("레이저 레시피 확인 실패", 3, TitleType.MsgChoice, FormType.Normal, BtnType.YesNo, "재시도", "취소");
                else
                    gUtil.MsgBox("Laser Recipe check fail", 3, TitleType.MsgChoice, FormType.Normal, BtnType.YesNo, "재시도", "취소");
                return;
            }
            if (!gUse.DryRun && gTCPIP.LaserType == LaserType.Keyence && !gIO.I_KeyenceLaserReady)
            {
                if (gMC.Language == eLanguage.Korean)
                    gUtil.MsgBox("레이저 Ready 상태 확인 실패", 30, TitleType.MsgChoice, FormType.Normal, BtnType.YesNo, "재시도", "취소");
                else
                    gUtil.MsgBox("Laser Ready status check fail", 30, TitleType.MsgChoice, FormType.Normal, BtnType.YesNo, "재시도", "취소");
                return;
            }
            if (gUse.MES)
            {
                if (gMES.nControlState != eControlState.Online)
                {
                    if (gMES.m_bAlive) return;

                    if (gMC.Language == eLanguage.Korean)
                        gUtil.MsgBox("Online 상태가 아닙니다. Online 하시겠습니까?", 0, TitleType.MsgCaution, FormType.Modal, BtnType.YesNo);
                    else
                        gUtil.MsgBox("Disconnect MES, Do you want to reconnect?", 0, TitleType.MsgCaution, FormType.Modal, BtnType.YesNo);

                    if (gMsg.MsgOk)
                    {
                        if (!gMES.m_bAlive)
                            gMES.Alive(true);
                    }
                    else
                    {
                        gUse.MES = false;
                    }
                    return;
                }

                if (gMC.IdleSelected && gMC.IdleReasonCodeNo == 5) //수동으로 Idle 선택 한 경우
                {
                    gMES.SetIdleReasonSet(gMC.IdleReasonCode[gMC.IdleReasonCodeNo], gMC.IdleStart.ToString("yyyyMMddHHmmss"));
                    gMES.SetIdleReasonReset(gMC.IdleReasonCode[gMC.IdleReasonCodeNo]);
                    gFrm.Main.IdleTimeReset();
                }
                else if (!gMC.IdleSelected && gMC.IdleTimeChecked)
                {
                    gFrm.IdleReason = new frmIdleReason();
                    var result = gFrm.IdleReason.ShowDialog();

                    if (result != System.Windows.Forms.DialogResult.Abort)
                    {
                        gMES.SetIdleReasonSet(gMC.IdleReasonCode[gMC.IdleReasonCodeNo], gMC.IdleStart.ToString("yyyyMMddHHmmss"));
                        gMES.SetIdleReasonReset(gMC.IdleReasonCode[gMC.IdleReasonCodeNo]);
                    }
                    gFrm.Main.IdleTimeReset();
                }

                if (gMES.nControlState == eControlState.Online)
                {
                    if (!gUse.InlineMode && !gUse.DryRun && !gMC.Lot.Loaded)
                    {
                        if (gMC.Language == eLanguage.Korean)
                            gUtil.MsgBox("착공된 LOT 정보가 없습니다..");
                        else
                            gUtil.MsgBox("There's no train in LOT..");
                        return;
                    }

                    if (gUse.AutoRunLotIDCompare)
                    {
                        if (!gUse.InlineMode && gMC.Lot.Loaded)
                        {
                            if (ShowCheckLotID() != DialogResult.OK) return;
                        }
                        else if (!(gAlarmInfo.Retry || gAlarmInfo.Reject) &&
                            ((gAlarmInfo.TrayOut || gManu.CycleStop || gAlarmInfo.Error) &&
                             (!gUse.InlineMode || (gUse.InlineMode && gMC.Lot.Loaded))))
                        {
                            if (ShowCheckLotID() != DialogResult.OK) return;
                        }
                    }
                }

                if (gMC.Lot.LotStarted)
                {
                    if (gUse.EQPStateReportNew)
                    {
                        gMES.SetNewEquipmentStateChange(eEQPStateNew.Run);
                    }
                    else
                        gMES.SetEquipmentStateChange(eEQPState.Executing);
                }
            }
            else
            {
                if (!gUse.InlineMode && !gUse.DryRun && !gMC.Lot.Loaded)
                {
                    if (gMC.Language == eLanguage.Korean)
                        gUtil.MsgBox("착공된 LOT 정보가 없습니다..");
                    else
                        gUtil.MsgBox("There's no train in LOT..");
                    return;
                }
                if (!gUse.DryRun && gUse.InlineMode)
                {
                    if (gMC.Language == eLanguage.Korean)
                        gUtil.MsgBox("무전산 모드에서는 인라인 모드를 사용 할 수 없습니다.");
                    else
                        gUtil.MsgBox("Inline mode is not available in MES skip.");
                    return;
                }
                if (gMES.nControlState != eControlState.Online)
                {
                    if (gUse.AutoRunLotIDCompare)
                    {
                        if (!gUse.InlineMode && gMC.Lot.Loaded)
                        {
                            if (ShowCheckLotID() != DialogResult.OK) return;
                        }
                        else if (!(gAlarmInfo.Retry || gAlarmInfo.Reject) &&
                            ((gAlarmInfo.TrayOut || gManu.CycleStop || gAlarmInfo.Error) &&
                             (!gUse.InlineMode || (gUse.InlineMode && gMC.Lot.Loaded))))
                        {
                            if (ShowCheckLotID() != DialogResult.OK) return;
                        }
                    }
                }
            }

            if (DoorOpen()) return;
            if (SemiRunCheck(0)) return;

            if (m_bSemiRunInterlock)
            {
                if (gMC.Language == eLanguage.Korean)
                    gUtil.MsgBox("수동 마킹 데스트를 진행 하였습니다..원점 복귀 해 주세요");
                else
                    gUtil.MsgBox("Execute Marking Test..Please Initialize");
                return;
            }

            if (gManu.Remaining && gManu.RemainingMap.Length != (gDevice.XTray * gDevice.YTray))
            {
                if (gMC.Language == eLanguage.Korean)
                    gUtil.MsgBox("잔량 체크 활성화 - 잔량을 선택 해 주세요");
                else
                    gUtil.MsgBox("Enable Remainning. Please select Remainning pocket..");
                return;
            }

            if (!gUse.DryRun && !gManu.MarkingTest)
                gSeq.Laser.m_bAlreadyMarkInsp = true;

            gSeq.LD.AlwaysRun(true);
            gSeq.Laser.AlwaysRun(true);
            gSeq.ULD.AlwaysRun(true);

            gData.SaveLog("[OP Start] Auto Runing");
            gLogStandard.SaveEfficiencyLog(LogEfficiencyType.Run, LogUnitName.ALL, (int)LogEfficiencyType.Run, "All Run");
            gLogStandard.SaveEfficiencyLog(LogEfficiencyType.Green, LogUnitName.ALL, (int)LogEfficiencyType.Green, "Tower Lamp Green");
            gLogStandard.SaveEfficiencyLog(LogEfficiencyType.Lock, LogUnitName.ALL, (int)LogEfficiencyType.Lock, "Interlock Lock");
            gData.SaveHMErrorLOG(eHMErrorEvent.START);

            gAlarmInfo.Ok = gAlarmInfo.TrayOut = gAlarmInfo.Retry = gAlarmInfo.Reject = gAlarmInfo.Error = false;
            gIO.O_LampOn = false;
            gMC.CurrMode = CurrModeID.ID_AUTO;
        }

        public static void SetSemiStart()
        {
            if (!gMC.HomeFinish)
            {
                gUtil.MsgBox(gMC.Language == eLanguage.Korean ? "원점 복귀 해주세요..." : "Please Initialize...");
                return;
            }
            if (gMC.CurrMode == CurrModeID.ID_ERROR)
            {
                if (gFrm.Error != null)
                {
                    gFrm.Main.Invoke(gFrm.Main.SendMessage, new object[] { SendMsg.BringToFront, "" });
                }
                gData.SaveLog("[OP SemiStart] Now Handler Error Condition");
                return;
            }
            if (gMC.CurrMode == CurrModeID.ID_AUTO)
            {
                gData.SaveLog("[OP SemiStart] Now Auto Run...");
                return;
            }
            if (gMC.CurrMode == CurrModeID.ID_ORIGIN)
            {
                gData.SaveLog("[OP SemiStart] Now Handler Initialize...");
                return;
            }
            if (gMC.CurrMode == CurrModeID.ID_SEMIORIGIN)
            {
                gData.SaveLog("[OP SemiStart] Now Handler Semi Initialize...");
                return;
            }
            if (gFrm.Msg != null)
            {
                gFrm.Main.Invoke(gFrm.Main.SendMessage, new object[] { SendMsg.BringToFront, "" });
                return;
            }

            if (DoorOpen()) return;

            if (gManu.MarkingTest)
                m_bSemiRunInterlock = true;

            gData.SaveLog("[OP SemiStart] Semi Auto Runing");
            gMC.CurrMode = CurrModeID.ID_TEST;
        }

        public static void SetStop()
        {
            gData.SaveLog("[OP Stop] Stop Mode");

            gMC.IgnoreBuzzer = false;

            if (gMC.CurrMode == CurrModeID.ID_ORIGIN || gMC.CurrMode == CurrModeID.ID_SEMIORIGIN)
            {
                gAxis.AllStop();

                gSeq.LD.m_bSemiHome = false;
                gSeq.Shuttle.m_bSemiHome = false;
                gSeq.ULD.m_bSemiHome = false;
            }

            if (gMC.CurrMode == CurrModeID.ID_ERROR)
            {
                SetReset();
                return;
            }

            CurrStepLog();

            gIO.O_LampOn = true;
            gMC.CurrMode = CurrModeID.ID_MANUAL;

            if (gMC.Window != WindowID.ID_TEACHING)
                gFrm.Main.Invoke(gFrm.Main.SendMessage, new object[] { SendMsg.IniProgress, "" });

            if (gUse.EQPStateReportNew)
            {
                if (gMC.Lot.LotStarted)
                {
                    gMES.SetNewEquipmentStateChange(eEQPStateNew.Idle);
                }
                else
                    gMES.SetNewEquipmentStateChange(eEQPStateNew.IdleStarved);
            }
            else
                gMES.SetEquipmentStateChange(eEQPState.Idle);

            gData.SaveDeviceInfo();

            gLogStandard.SaveEfficiencyLog(LogEfficiencyType.Stop, LogUnitName.ALL, (int)LogEfficiencyType.Stop, "Stop Button");
            gLogStandard.SaveEfficiencyLog(LogEfficiencyType.Yellow, LogUnitName.ALL, (int)LogEfficiencyType.Yellow, "Tower Lamp Yellow");
            gLogStandard.SaveEfficiencyLog(LogEfficiencyType.Unlock, LogUnitName.ALL, (int)LogEfficiencyType.Unlock, "Interlock Unlock");
            gData.SaveHMErrorLOG(eHMErrorEvent.STOP);
        }

        public static void SetReset()
        {
            string strErrorData = string.Empty;
            long lErrorTime;
            DateTime ErrorEndTime;

            gMC.IgnoreBuzzer = false;

            if (gMC.CurrMode == CurrModeID.ID_LOTEND)
                gMC.CurrMode = CurrModeID.ID_MANUAL;

            if (gMC.CurrMode != CurrModeID.ID_ERROR) return;

            try
            {
                gFrm.Main.Invoke(gFrm.Main.SendMessage, new object[] { SendMsg.ErrorMsg, "0" });
                ErrorEndTime = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                lErrorTime = Convert.ToInt64(gUtil.DateDiff(DateInterval.Second, gMC.ErrorStart, ErrorEndTime));

                string sql = "INSERT INTO ERRORDATA" + " VALUES(" + gMC.ErrorCode + ",'" + gMC.ErrorName[gMC.ErrorCode] + "','" + gMC.ErrorStart + "','" + ErrorEndTime + "','" + lErrorTime + "')";

                OleDbCommand adoError = new OleDbCommand(sql);
                adoError.Connection = gMC.adoConn;

                adoError.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                gData.SaveLog(string.Format("Error Save Fail - {0}", ex.Message));
            }

            gData.SaveLog(string.Format("[OP Reset] Reset Button On - {0}", strErrorData));
            gLogStandard.SaveEfficiencyLog(LogEfficiencyType.Reset, LogUnitName.ALL, (int)LogEfficiencyType.Reset, "Reset Button");
            gLogStandard.SaveEfficiencyLog(LogEfficiencyType.Yellow, LogUnitName.ALL, (int)LogEfficiencyType.Yellow, "Tower Lamp Yellow");

            InlineNeck.Instance.ResetPopupState();
            gMES.SetAlarmReset();
            gMC.CurrMode = CurrModeID.ID_MANUAL;

            if (gUse.EQPStateReportNew)
            {
                if (gMC.Lot.LotStarted)
                {
                    gMES.SetEquipmentStateChange(eEQPState.Idle);
                }
                else
                    gMES.SetNewEquipmentStateChange(eEQPStateNew.IdleStarved);
            }
            else
                gMES.SetEquipmentStateChange(eEQPState.Idle);

            if (gAxis.GetCyclicStatus() != 1)
            {
                gData.SaveLog(string.Format("GetCyclicStatus Fail"));
                gAxis.NetCycleBegin();
                gAxis.LoadMotionParameter();
                gAxis.SetParameter();
            }
        }

        private static void InitialSW()
        {
            //if (!m_bInitialSW) return;

            //switch (m_InitialStep) 
            //{
            //    case 0:
            //        m_InitialTime = (1000 + gMC.GetTickCount());
            //        break;

            //    case 1:
            //        if (gIO.I_OPInitial()) 
            //        {
            //            if (m_InitialTime > gMC.GetTickCount()) return;    
            //            SetInitial();
            //        }

            //        m_bInitialSW = false;
            //        return;
            //}

            //m_InitialStep = (m_InitialStep + 1);
        }

        public static bool HomeCompleteCheck()
        {
            if (!gMC.Home[0])
            {
                if (gMC.Language == eLanguage.Korean)
                    gUtil.MsgBox("[Home Check] 로더 트레이 파트 원점 복귀 해주세요");
                else
                    gUtil.MsgBox("[Home Check] Please Loader Tray Part Initialize In Teaching Screen");
                return true;
            }
            if (!gMC.Home[1])
            {
                if (gMC.Language == eLanguage.Korean)
                    gUtil.MsgBox("[Home Check] 셔틀/레이저 파트 원점 복귀 해주세요");
                else
                    gUtil.MsgBox("[Home Check] Please Shuttle / Laser Part Initialize In Teaching Screen");

                return true;
            }
            if (!gMC.Home[2])
            {
                if (gMC.Language == eLanguage.Korean)
                    gUtil.MsgBox("[Home Check] 레이저 파트 원점 복귀 해주세요");
                else
                    gUtil.MsgBox("[Home Check] Please Laser Part Initialize In Teaching Screen");
                return true;
            }
            if (!gMC.Home[3])
            {
                if (gMC.Language == eLanguage.Korean)
                    gUtil.MsgBox("[Home Check] 언로더 트레이 파트 원점 복귀 해주세요");
                else
                    gUtil.MsgBox("[Home Check] Please Unloader Tray Part Initialize In Teaching Screen");
                return true;
            }
            return false;
        }
        public static void SetInitial()
        {
            gData.SaveLog(string.Format("[OP Initial] All Part Initial Start...      Equipment ID  :  {0}", gMC.EQPID));

            if (gMC.CurrMode == CurrModeID.ID_ERROR)
            {
                gFrm.Main.Invoke(gFrm.Main.SendMessage, new object[] { SendMsg.ErrorMsg, "0" });
            }

            if (gMC.Window != WindowID.ID_MAIN && gMC.Window != WindowID.ID_OPREATOR) return;

            CurrStepLog();

            if (DoorOpen()) return;

            gSt.Shuttle = new TrayInfo();

            gSeq.LD.m_nHomeStep = 0;
            gSeq.Shuttle.m_nHomeStep = 0;
            gSeq.Laser.m_nHomeStep = 0;
            gSeq.ULD.m_nHomeStep = 0;

            gSeq.LD.m_bSemiHome = false;
            gSeq.Shuttle.m_bSemiHome = false;
            gSeq.Laser.m_bSemiHome = false;
            gSeq.ULD.m_bSemiHome = false;

            for (int i = 0; i < 10; i++)
            {
                gMC.Home[i] = false;
            }

            gManu.LDStop = false;
            gManu.TrayOut = false;
            gManu.MarkingTest = false;
            gManu.LDTest = false;
            gManu.ULDTest = false;
            gManu.CycleStop = false;

            gMC.Window = WindowID.ID_MAIN;

            gMC.HomeFinish = false;

            m_bSemiRunInterlock = false;

            gIO.O_LampOn = true;

            gMC.CurrMode = CurrModeID.ID_ORIGIN;

            gFrm.Main.Invoke(gFrm.Main.SendMessage, new object[] { SendMsg.ViewStrip, "" });
            gFrm.Main.Invoke(gFrm.Main.SendMessage, new object[] { SendMsg.UpdateDisplay, "" });
            gFrm.Main.Invoke(gFrm.Main.SendMessage, new object[] { SendMsg.IniProgress, "" });

            InlineNeck.Instance.ResetPopupState();

            gData.SaveHMErrorLOG(eHMErrorEvent.ORIGN);
            frmLoading mform = new frmLoading();
            mform.Show();
        }

        public static void CurrStepLog()
        {
            gData.SaveLog($"Loader Step : {gSeq.LD.m_nStep} / {gSeq.LD.m_nLotStartStep}");
            gData.SaveLog($"Shuttle Step : {gSeq.Shuttle.m_nStep}");
            gData.SaveLog($"Laser Step : {gSeq.Laser.m_nStep} / {gSeq.Laser.m_nDataSetStep}");
            gData.SaveLog($"Unloader Step : {gSeq.ULD.m_nStep}");
        }

        public static bool SemiRunCheck(int iType)
        {
            switch (iType)
            {
                case 0: // ALL
                    if (gManu.MarkingTest)
                    {
                        if (gMC.Language == eLanguage.Korean)
                            gUtil.MsgBox("[Semi Auto] 마킹 테스트 중입니다");
                        else
                            gUtil.MsgBox("[Semi Auto] Marking Test in progress");
                        return true;
                    }
                    if (gManu.LDTest)
                    {
                        if (gMC.Language == eLanguage.Korean)
                            gUtil.MsgBox("[Semi Auto] 로더 트레이 투입 테스트 중입니다");
                        else
                            gUtil.MsgBox("[Semi Auto] Tray Loading Test in progress");
                        return true;
                    }
                    if (gManu.ULDTest)
                    {
                        if (gMC.Language == eLanguage.Korean)
                            gUtil.MsgBox("[Semi Auto] 언로더 트레이 배출 테스트 중입니다");
                        else
                            gUtil.MsgBox("[Semi Auto] Tray Unloading Test in progress");
                        return true;
                    }
                    break;

                case 1: // MarkingTest
                    if (gManu.LDTest)
                    {
                        if (gMC.Language == eLanguage.Korean)
                            gUtil.MsgBox("[Semi Auto] 로더 트레이 투입 테스트 중입니다");
                        else
                            gUtil.MsgBox("[Semi Auto] Tray Loading Test in progress");
                        return true;
                    }
                    if (gManu.ULDTest)
                    {
                        if (gMC.Language == eLanguage.Korean)
                            gUtil.MsgBox("[Semi Auto] 언로더 트레이 배출 테스트 중입니다");
                        else
                            gUtil.MsgBox("[Semi Auto] Tray Unloading Test in progress");
                        return true;
                    }
                    break;

                case 2: // LDTest
                    if (gManu.MarkingTest)
                    {
                        if (gMC.Language == eLanguage.Korean)
                            gUtil.MsgBox("[Semi Auto] 마킹 테스트 중입니다");
                        else
                            gUtil.MsgBox("[Semi Auto] Marking Test in progress");
                        return true;
                    }
                    if (gManu.ULDTest)
                    {
                        if (gMC.Language == eLanguage.Korean)
                            gUtil.MsgBox("[Semi Auto] 언로더 트레이 배출 테스트 중입니다");
                        else
                            gUtil.MsgBox("[Semi Auto] Tray Unloading Test in progress");
                        return true;
                    }
                    break;

                case 3: // ULDTest
                    if (gManu.MarkingTest)
                    {
                        if (gMC.Language == eLanguage.Korean)
                            gUtil.MsgBox("[Semi Auto] 마킹 테스트 중입니다");
                        else
                            gUtil.MsgBox("[Semi Auto] Marking Test in progress");
                        return true;
                    }
                    if (gManu.LDTest)
                    {
                        if (gMC.Language == eLanguage.Korean)
                            gUtil.MsgBox("[Semi Auto] 로더 트레이 투입 테스트 중입니다");
                        else
                            gUtil.MsgBox("[Semi Auto] Tray Loading Test in progress");
                        return true;
                    }
                    break;
            }

            return false;
        }

        public static bool DoorOpen()
        {
            if (gUse.Door && !gIO.I_DoorClose)
            {
                gErr.ErrorMessage(9);
                return true;
            }
            return false;
        }
        public static bool AxisMoving()
        {
            for (int AxisNo = 0; AxisNo < gAxis.m_nMaxAxis; AxisNo++)
            {
                if (gAxis.MotionDone(AxisNo) == 1)
                {
                    return true;
                }
            }
            return false;
        }

        private static DialogResult ShowCheckLotID()
        {
            string alarmStatusLog = $"[OP Start] AlarmInfo Status - Ok: {gAlarmInfo.Ok}, TrayOut: {gAlarmInfo.TrayOut}, Retry: {gAlarmInfo.Retry}, Reject: {gAlarmInfo.Reject}, Error: {gAlarmInfo.Error}";
            gData.SaveLog(alarmStatusLog);

            frmCheckLotID form = new frmCheckLotID();
            DialogResult result = form.ShowDialog();
            gData.SaveLog("[OP Start] " + (gMES.nControlState == eControlState.Online ? "Online" : "Offline") + " Mode Use AutoRunLotIDCompare");

            return result;
        }

    }
}