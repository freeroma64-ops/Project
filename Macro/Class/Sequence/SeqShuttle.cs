using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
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
                    gLog.SaveLog(string.Format("[Shuttle] Ready Condition"));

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
                    gAxis.MoveAbs(AXIS.TOPCAM_Y, gPos.TopCamYFirst, gVel.TopCamYFirst, gAcl.TopCamYFirst);
                    gAxis.MoveAbs(AXIS.LASER_Y, gPos.LaserYTrayID, gVel.LaserYTrayID, gAcl.LaserYTrayID);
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
                    switch (gAxis.MotionDone(AXIS.TOPCAM_Y))
                    {
                        case 0: break;
                        case 1: return;
                        case 2:
                            gErr.ErrorMessage(AXIS.TOPCAM_Y + 1);
                            return;
                    }
                    switch (gAxis.MotionDone(AXIS.LASER_Y))
                    {
                        case 0: break;
                        case 1: return;
                        case 2:
                            gErr.ErrorMessage(AXIS.LASER_Y + 1);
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
                        if (gIO.I_ShuttleTray)
                        {
                            gErr.ErrorMessage(18);
                            return;
                        }
                    }
                    else
                    {
                        if (!gUse.DryRun && !gIO.I_ShuttleTray)
                        {
                            gErr.ErrorMessage(19);
                            gUtil.MsgBox(gMC.ErrorCode.ToString() + " - " + gMC.ErrorName[gMC.ErrorCode], 10, TitleType.MsgChoice, FormType.Normal, BtnType.YesNo, "재시도", "트레이 없음");
                            return;
                        }

                        gLog.SaveLog(string.Format("[Shuttle] Tray Dectected"));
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

                    gLog.SaveLog(string.Format("[Shuttle] Move to Loader"));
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
                    if (!gUse.DryRun && gIO.I_ShuttleTray)
                    {
                        gErr.ErrorMessage(18);
                        return;
                    }
                    gLog.SaveLog(string.Format("[Shuttle] Loading Ready"));
                    m_Status = eStatus.LDReady;
                    break;


                // ******************************************************
                // 트레이 투입 대기
                // ******************************************************
                case 15:
                    if (gManu.LDTest) return;
                    if (m_Status != eStatus.LDComplete) return;
                    if (gSt.Shuttle.On == 0) return;

                    if (!gUse.DryRun && !gIO.I_ShuttleTray)
                    {
                        gErr.ErrorMessage(19);
                        gUtil.MsgBox(gMC.ErrorCode.ToString() + " - " + gMC.ErrorName[gMC.ErrorCode], 10, TitleType.MsgChoice, FormType.Normal, BtnType.YesNo, "재시도", "트레이 없음");
                        return;
                    }

                    gLog.SaveLog(string.Format("[Shuttle] Move to Loading Finish"));
                    break;

                case 16:
                    gIO.O_ShuttleAlignFwd = true;
                    m_Time.Restart();
                    break;

                case 17:
                    if (m_Time.ElapsedMilliseconds < gDelay.ShuttleAlign) return;
                    break;

                case 18:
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
                    if (Interlock()) return;

                    gLog.SaveLog(string.Format("[Shuttle] Move to Unloader"));
                    gAxis.MoveAbs(AXIS.SHUTTLE_X, gPos.ShuttleXULD, gVel.ShuttleXULD, gAcl.ShuttleXULD);
                    break;

                case 51:
                    switch (gAxis.MotionDone(AXIS.SHUTTLE_X))
                    {
                        case 0: break;
                        case 1: return;
                        case 2:
                            gErr.ErrorMessage(AXIS.SHUTTLE_X + 1);
                            return;
                    }
                    break;

                case 52:
                    gIO.O_ShuttleAlignFwd = false;
                    m_Time.Restart();
                    break;

                case 53:
                    if (m_Time.ElapsedMilliseconds < gDelay.ShuttleAlign) return;
                    break;

                case 54:
                    if (!gUse.DryRun && !gIO.I_ShuttleTray)
                    {
                        gErr.ErrorMessage(19);
                        gUtil.MsgBox(gMC.ErrorCode.ToString() + " - " + gMC.ErrorName[gMC.ErrorCode], 10, TitleType.MsgChoice, FormType.Normal, BtnType.YesNo, "재시도", "트레이 없음");
                        return;
                    }

                    gLog.SaveLog(string.Format("[Shuttle] Unloading Ready  Tray ID : {0}", gSt.Shuttle.TrayID));
                    m_Status = eStatus.ULDReady;
                    break;

                // ******************************************************
                // 트레이 배출 대기
                // ******************************************************
                case 55:
                    if (gManu.ULDTest) return;
                    if (m_Status != eStatus.ULDComplete) return;
                    if (gSt.Shuttle.On > 0) return;

                    if (!gUse.DryRun && gIO.I_ShuttleTray)
                    {
                        gErr.ErrorMessage(18);
                        return;
                    }

                    gLog.SaveLog(string.Format("[Shuttle] Move to Unloading Finish"));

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

                    gMC.Home[1] = false;
                    gLog.SaveLog("[Shuttle] Initial Start");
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
                    if (gSt.Shuttle.On == 0)
                    {
                        if (gIO.I_ShuttleTray)
                        {
                            gErr.ErrorMessage(18);
                            return;
                        }
                    }
                    else
                    {
                        if (!gIO.I_ShuttleTray)
                        {
                            gErr.ErrorMessage(19);
                            return;
                        }
                    }

                    m_nHomeStep = 100;
                    return;

                case 100:
                    gLog.SaveLog("[Shuttle] Initial Finish");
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
