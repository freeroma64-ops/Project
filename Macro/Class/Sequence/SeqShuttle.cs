using System.Diagnostics;

namespace Macro
{
    public enum eStatus
    {
        None = 0,
        LDReady,
        LDBusy,
        LDComplete,
        ULDReady,
        ULDBusy,
        ULDComplete,
        ULDCompleteReady
    }
    public sealed class SeqShuttle : ISequence
    {
        public int m_nStep { get; set; } = 0;
        public Stopwatch m_Time { get; set; } = new Stopwatch();
        public int m_nHomeStep { get; set; } = 0;
        public bool m_bSemiHome { get; set; } = false;
        Stopwatch sw = new Stopwatch();
        Stopwatch swTotal = new Stopwatch();

        public eStatus m_Status = eStatus.None;

        public void Sequence()
        {
            if (gMC.CurrMode == CurrModeID.ID_TEST)
            {
                if (!gSeq.Manual.m_bLDTest && !gSeq.Manual.m_bMarkingTest && !gSeq.Manual.m_bULDTest) return;
            }
            else
            {
                if (gMC.CurrMode != CurrModeID.ID_AUTO) return;
            }

            switch (m_nStep)
            {
                // ******************************************************
                // Ready Condition
                // ******************************************************
                case 0:
                    gData.SaveLog(string.Format("[Shuttle] Ready Condition"));

                    swTotal.Restart();
                    break;

                case 1:
                    gIO.O_PushBarDown = false;

                    m_Time.Restart();
                    break;

                case 2:
                    if (!gIO.I_PushBarUp || gIO.I_PushBarDown)
                    {
                        if (m_Time.ElapsedMilliseconds < 3000) return;
                        gErr.ErrorMessage(25);
                        m_nStep--;
                        return;
                    }
                    break;

                case 3:
                    if (Interlock()) return;

                    gAxis.MoveAbs(AXIS.SHUTTLE_X, gPos.ShuttleXLD, gVel.ShuttleXLD, gAcl.ShuttleXLD);
                    break;

                case 4:
                    switch (gAxis.MotionDone(AXIS.SHUTTLE_X))
                    {
                        case 0: break;
                        case 1: return;
                        case 2:
                            gErr.ErrorMessage(AXIS.SHUTTLE_X + 1);
                            return;
                    }
                    break;

                case 5:
                    gIO.O_ShuttleAlignFwd = false;
                    m_Time.Restart();
                    break;

                case 6:
                    if (m_Time.ElapsedMilliseconds < gDelay.ShuttleAlign) return;
                    break;

                case 7:
                    if (gSt.Shuttle.On == 0)
                    {
                        if (gUse.SensorShuttleTray && gIO.I_ShuttleTray)
                        {
                            gErr.ErrorMessage(18);
                            return;
                        }
                    }
                    else
                    {
                        if (!gUse.DryRun && gUse.SensorShuttleTray && !gIO.I_ShuttleTray)
                        {
                            gErr.ErrorMessage(19);
                            gUtil.MsgBox(gMC.ErrorCode.ToString() + " - " + gMC.ErrorName[gMC.ErrorCode], 10, TitleType.MsgChoice, FormType.Normal, BtnType.YesNo, "재시도", "트레이 없음");
                            return;
                        }

                        gData.SaveLog(string.Format("[Shuttle] Tray Dectected"));
                        m_nStep = 16;
                        return;
                    }
                    break;

                case 8:
                    m_Status = eStatus.None;
                    m_nStep = 10;
                    return;

                // ******************************************************
                // 트레이 투입 위치 이동
                // ******************************************************
                case 10:
                    if (Interlock()) return;

                    gData.SaveLog(string.Format("[Shuttle] Move to Loader"));
                    gAxis.MoveAbs(AXIS.SHUTTLE_X, gPos.ShuttleXLD, gVel.ShuttleXLD, gAcl.ShuttleXLD);
                    break;

                case 11:
                    switch (gAxis.MotionDone(AXIS.SHUTTLE_X))
                    {
                        case 0: break;
                        case 1: return;
                        case 2:
                            gErr.ErrorMessage(AXIS.SHUTTLE_X + 1);
                            return;
                    }
                    break;

                case 12:
                    gIO.O_ShuttleAlignFwd = false;
                    m_Time.Restart();
                    break;

                case 13:
                    if (m_Time.ElapsedMilliseconds < gDelay.ShuttleAlign) return;
                    break;

                case 14:
                    if (!gUse.DryRun && gUse.SensorShuttleTray && gIO.I_ShuttleTray)
                    {
                        gErr.ErrorMessage(18);
                        return;
                    }
                    gData.SaveLog(string.Format("[Shuttle] Loading Ready"));
                    m_Status = eStatus.LDReady;
                    break;


                // ******************************************************
                // 트레이 투입 대기
                // ******************************************************
                case 15:
                    if (gManu.LDTest) return;
                    if (m_Status != eStatus.LDComplete) return;
                    if (gSt.Shuttle.On == 0) return;

                    if (!gUse.DryRun && gUse.SensorShuttleTray && !gIO.I_ShuttleTray)
                    {
                        gErr.ErrorMessage(19);
                        gUtil.MsgBox(gMC.ErrorCode.ToString() + " - " + gMC.ErrorName[gMC.ErrorCode], 10, TitleType.MsgChoice, FormType.Normal, BtnType.YesNo, "재시도", "트레이 없음");
                        return;
                    }
                    gData.SaveLog(string.Format("[Shuttle] Move to Loading Finish"));
                    break;

                case 16:
                    gIO.O_ShuttleAlignFwd = true;
                    m_Time.Restart();
                    break;

                case 17:
                    if (m_Time.ElapsedMilliseconds < gDelay.ShuttleAlign) return;
                    break;

                case 18:
                    if (gMC.IsFirstTray)
                    {
                        gData.SaveLog("[Shuttle] First Tray - Move directly to Unloader");
                        m_nStep = 50;
                        gMC.IsFirstTray = false;
                        return;
                    }

                    m_nStep = 30;
                    return;

                // ******************************************************
                //  Laser Marking
                // ******************************************************
                case 30:
                    if (gSeq.Laser.m_bRun) return;

                    gSeq.Laser.Run();
                    break;

                case 41:
                    if (gSeq.Laser.m_bRun) return;

                    m_nStep = 50;
                    return;

                // ******************************************************
                // 트레이 배출 위치 이동
                // ******************************************************
                case 50:
                    gIO.O_PushBarDown = false;

                    m_Time.Restart();
                    break;

                case 51:
                    if (!gIO.I_PushBarUp || gIO.I_PushBarDown)
                    {
                        if (m_Time.ElapsedMilliseconds < 3000) return;
                        gErr.ErrorMessage(25);
                        m_nStep--;
                        return;
                    }
                    break;

                case 52:
                    if (Interlock()) return;

                    gData.SaveLog(string.Format("[Shuttle] Move to Unloader"));
                    gAxis.MoveAbs(AXIS.SHUTTLE_X, gPos.ShuttleXULD, gVel.ShuttleXULD, gAcl.ShuttleXULD);
                    break;

                case 53:
                    switch (gAxis.MotionDone(AXIS.SHUTTLE_X))
                    {
                        case 0: break;
                        case 1: return;
                        case 2:
                            gErr.ErrorMessage(AXIS.SHUTTLE_X + 1);
                            return;
                    }
                    break;

                case 54:
                    gIO.O_ShuttleAlignFwd = false;
                    m_Time.Restart();
                    break;

                case 55:
                    if (m_Time.ElapsedMilliseconds < gDelay.ShuttleAlign) return;
                    break;

                case 56:
                    if (!gUse.DryRun && gUse.SensorShuttleTray && !gIO.I_ShuttleTray)
                    {
                        gErr.ErrorMessage(19);
                        gUtil.MsgBox(gMC.ErrorCode.ToString() + " - " + gMC.ErrorName[gMC.ErrorCode], 10, TitleType.MsgChoice, FormType.Normal, BtnType.YesNo, "재시도", "트레이 없음");
                        return;
                    }

                    gData.SaveLog(string.Format("[Shuttle] Unloading Ready  Tray ID : {0}", gSt.Shuttle.TrayID));
                    m_Status = eStatus.ULDReady;
                    break;

                case 57:
                    m_nStep = 60;
                    return;

                // ******************************************************
                // 트레이 배출 대기
                // ******************************************************
                case 60:
                    if (gManu.ULDTest) return;
                    if (m_Status != eStatus.ULDComplete) return;
                    if (gSt.Shuttle.On > 0) return;

                    if (!gUse.DryRun && gUse.SensorShuttleTray && gIO.I_ShuttleTray)
                    {
                        gErr.ErrorMessage(18);
                        return;
                    }

                    gData.SaveLog(string.Format("[Shuttle] Move to Unloading Finish"));

                    m_Status = eStatus.None;
                    m_nStep = 10;
                    return;
            }
            m_nStep++;
        }


        public void SequenceReset()
        {
            gSeq.Laser.SequenceReset();
            m_Time = new Stopwatch();
            m_Status = eStatus.None;
            m_nStep = 0;
        }
        public void Home()
        {
            if (gMC.Home[1]) return;

            switch (m_nHomeStep)
            {
                case 0:
                    SequenceReset();

                    gSt.Shuttle = new TrayInfo();

                    gMC.Home[1] = false;
                    gData.SaveLog("[Shuttle] Initial Start");
                    break;

                case 1:
                    gIO.O_PushBarDown = false;
                    gIO.O_ShuttleAlignFwd = true; // 예압방지

                    m_Time.Restart();
                    break;

                case 2:
                    if (!gIO.I_PushBarUp || gIO.I_PushBarDown)
                    {
                        if (m_Time.ElapsedMilliseconds < 3000) return;
                        gErr.ErrorMessage(25);
                        return;
                    }
                    break;

                case 10:
                    if (gMC.CurrMode == CurrModeID.ID_ORIGIN)
                    {
                        if (!gMC.Home[0]) return;
                        if (!gMC.Home[3]) return;
                    }
                    else
                    {
                        if (Interlock()) return;
                    }

                    gAxis.ServoOn(AXIS.SHUTTLE_X, false);
                    gAxis.AlarmClear(AXIS.SHUTTLE_X, true);

                    gAxis.ServoOn(AXIS.TOPCAM_Y, false);
                    gAxis.AlarmClear(AXIS.TOPCAM_Y, true);

                    m_Time.Restart();
                    break;

                case 11:
                    if (m_Time.ElapsedMilliseconds < 500) return;

                    gAxis.AlarmClear(AXIS.SHUTTLE_X, false);
                    gAxis.ServoOn(AXIS.SHUTTLE_X, true);

                    gAxis.AlarmClear(AXIS.TOPCAM_Y, false);
                    gAxis.ServoOn(AXIS.TOPCAM_Y, true);
                    break;

                case 12:
                    if (gAxis.GetAlarm(AXIS.SHUTTLE_X))
                    {
                        gErr.ErrorMessage(AXIS.SHUTTLE_X + 1);
                        return;
                    }
                    if (gAxis.GetAlarm(AXIS.TOPCAM_Y))
                    {
                        gErr.ErrorMessage(AXIS.TOPCAM_Y + 1);
                        return;
                    }
                    break;

                case 13:
                    gAxis.m_nHomeStep[AXIS.SHUTTLE_X] = 0;
                    gAxis.m_bHome[AXIS.SHUTTLE_X] = false;

                    gAxis.m_nHomeStep[AXIS.TOPCAM_Y] = 0;
                    gAxis.m_bHome[AXIS.TOPCAM_Y] = false;
                    break;

                case 14:
                    if (!gAxis.m_bHome[AXIS.SHUTTLE_X]) gAxis.Home(AXIS.SHUTTLE_X);
                    if (!gAxis.m_bHome[AXIS.TOPCAM_Y]) gAxis.Home(AXIS.TOPCAM_Y);
                    break;

                case 15:
                    if (!gAxis.m_bHome[AXIS.SHUTTLE_X])
                    {
                        if (gAxis.MotionDone(AXIS.SHUTTLE_X) == 2)
                        {
                            gErr.ErrorMessage(AXIS.SHUTTLE_X + 1);
                            return;
                        }
                        else
                        {
                            m_nHomeStep--;
                            return;
                        }
                    }
                    if (!gAxis.m_bHome[AXIS.TOPCAM_Y])
                    {
                        if (gAxis.MotionDone(AXIS.TOPCAM_Y) == 2)
                        {
                            gErr.ErrorMessage(AXIS.TOPCAM_Y + 1);
                            return;
                        }
                        else
                        {
                            m_nHomeStep--;
                            return;
                        }
                    }
                    break;

                case 16:
                    m_Time.Restart();
                    break;

                case 17:
                    if (m_Time.ElapsedMilliseconds < 500) return;

                    gAxis.PositionReset(AXIS.SHUTTLE_X);
                    gAxis.PositionReset(AXIS.TOPCAM_Y);
                    break;

                case 20:
                    if (Interlock()) return;

                    gAxis.MoveAbs(AXIS.SHUTTLE_X, gPos.ShuttleXLD, gVel.ShuttleXLD, gAcl.ShuttleXLD);
                    break;

                case 21:
                    switch (gAxis.MotionDone(AXIS.SHUTTLE_X))
                    {
                        case 0: break;
                        case 1: return;
                        case 2:
                            gErr.ErrorMessage(AXIS.SHUTTLE_X + 1);
                            return;
                    }
                    break;

                case 30:
                    gIO.O_ShuttleAlignFwd = false;
                    m_Time.Restart();
                    break;

                case 31:
                    if (m_Time.ElapsedMilliseconds < gDelay.ShuttleAlign) return;
                    break;

                case 32:
                    //if (gSt.Shuttle.On == 0)
                    //{
                    //    if (gUse.SensorShuttleTray && gIO.I_ShuttleTray)
                    //    {
                    //        gErr.ErrorMessage(18);
                    //        return;
                    //    }
                    //}
                    //else
                    //{
                    //    if (gUse.SensorShuttleTray && !gIO.I_ShuttleTray)
                    //    {
                    //        gErr.ErrorMessage(19);
                    //        return;
                    //    }
                    //}
                    m_Time.Restart();
                    break;

                case 33:
                    if (gUse.PushBar)
                    {
                        if (gUse.SensorPushBarBType)
                        {
                            if ((!gIO.I_PushBarSeat1) ||
                                (!gIO.I_PushBarSeat2) ||
                                (!gIO.I_PushBarSeat3) ||
                                (!gIO.I_PushBarSeat4) ||
                                (!gIO.I_PushBarSeat5) ||
                                (!gIO.I_PushBarSeat6) ||
                                (!gIO.I_PushBarSeat7) ||
                                (!gIO.I_PushBarSeat8) ||
                                (!gIO.I_PushBarSeat9) ||
                                (!gIO.I_PushBarSeat10))
                            {

                                if (m_Time.ElapsedMilliseconds < 1000) return;

                                if (!gIO.I_PushBarSeat1) gErr.ErrorMessage(70);
                                else if (!gIO.I_PushBarSeat2) gErr.ErrorMessage(71);
                                else if (!gIO.I_PushBarSeat3) gErr.ErrorMessage(72);
                                else if (!gIO.I_PushBarSeat4) gErr.ErrorMessage(73);
                                else if (!gIO.I_PushBarSeat5) gErr.ErrorMessage(74);
                                else if (!gIO.I_PushBarSeat6) gErr.ErrorMessage(75);
                                else if (!gIO.I_PushBarSeat7) gErr.ErrorMessage(76);
                                else if (!gIO.I_PushBarSeat8) gErr.ErrorMessage(77);
                                else if (!gIO.I_PushBarSeat9) gErr.ErrorMessage(78);
                                else if (!gIO.I_PushBarSeat10) gErr.ErrorMessage(79);

                                return;
                            }
                        }
                        else
                        {
                            if ((gIO.I_PushBarSeat1) ||
                                (gIO.I_PushBarSeat2) ||
                                (gIO.I_PushBarSeat3) ||
                                (gIO.I_PushBarSeat4) ||
                                (gIO.I_PushBarSeat5) ||
                                (gIO.I_PushBarSeat6) ||
                                (gIO.I_PushBarSeat7) ||
                                (gIO.I_PushBarSeat8) ||
                                (gIO.I_PushBarSeat9) ||
                                (gIO.I_PushBarSeat10))
                            {
                                if (m_Time.ElapsedMilliseconds < 1000) return;

                                if (gIO.I_PushBarSeat1) gErr.ErrorMessage(70);
                                else if (gIO.I_PushBarSeat2) gErr.ErrorMessage(71);
                                else if (gIO.I_PushBarSeat3) gErr.ErrorMessage(72);
                                else if (gIO.I_PushBarSeat4) gErr.ErrorMessage(73);
                                else if (gIO.I_PushBarSeat5) gErr.ErrorMessage(74);
                                else if (gIO.I_PushBarSeat6) gErr.ErrorMessage(75);
                                else if (gIO.I_PushBarSeat7) gErr.ErrorMessage(76);
                                else if (gIO.I_PushBarSeat8) gErr.ErrorMessage(77);
                                else if (gIO.I_PushBarSeat9) gErr.ErrorMessage(78);
                                else if (gIO.I_PushBarSeat10) gErr.ErrorMessage(79);

                                return;
                            }
                        }
                    }

                    m_nHomeStep = 100;
                    return;

                case 100:
                    gData.SaveLog("[Shuttle] Initial Finish");
                    gFrm.Main.Invoke(gFrm.Main.SendMessage, new object[] { SendMsg.IniProgress, "" });

                    gMC.Home[1] = true;
                    m_bSemiHome = false;
                    m_nStep = 0;
                    return;
            }

            m_nHomeStep++;
        }

        public bool Interlock()
        {
            if (gAxis.GetCPos(AXIS.LD_TRAY_Z) > gPos.LDTrayZDown + 1)
            {
                gErr.ErrorMessage(16);
                return true;
            }
            if (gIO.I_ULDTrayUp || !gIO.I_ULDTrayDown)
            {
                gErr.ErrorMessage(21);
                return true;
            }
            if (!gIO.I_PushBarUp || gIO.I_PushBarDown)
            {
                gErr.ErrorMessage(25);
                return true;
            }
            return false;
        }
    }
}
