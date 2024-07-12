using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Diagnostics;

namespace Macro
{
    public sealed class SeqULD : ISequence, IAlwaysRunSequence
    {
        public int m_nStep { get; set; } = 0;
        public Stopwatch m_Time { get; set; } = new Stopwatch();
        public int m_nHomeStep { get; set; } = 0;
        public bool m_bSemiHome { get; set; } = false;
        public bool m_bAlwaysRunStop { get; set; } = false ;

        Stopwatch sw = new Stopwatch();

        public bool AlwaysRun(bool bStopReset = false)
        {
            if (bStopReset)
                m_bAlwaysRunStop = false;

            if (m_bAlwaysRunStop) return false;

            if (m_nStep > 15)
                return true;
            else
                return false;
        }
        public void Sequence()
        {
            if (!AlwaysRun())
            {
                if (gMC.CurrMode == CurrModeID.ID_TEST)
                {
                    if (!gSeq.Manual.m_bMarkingTest && !gSeq.Manual.m_bULDTest) return;
                }
                else
                {
                    if (gMC.CurrMode != CurrModeID.ID_AUTO) return;
                }
            }

            switch (m_nStep)
            {
                // ******************************************************
                //  Ready Condition
                // ******************************************************
                case 0:
                    gLog.SaveLog(string.Format("[Unloader] Ready Condition"));
                    break;

                case 1:
                    gIO.O_ULDTrayUp = false;

                    m_Time.Restart();
                    break;

                case 2:
                    if (gIO.I_ULDTrayUp || !gIO.I_ULDTrayDown)
                    {
                        if (m_Time.ElapsedMilliseconds < 5000) return;
                        gErr.ErrorMessage(21);
                        m_nStep--;
                        return;
                    }
                    break;

                case 3:
                    m_nStep = 10;
                    return;

                // ******************************************************
                //  자재 대기
                // ******************************************************
                case 10:
                    if (AllDeviceEmpty() && (gSeq.LD.m_bLotEnd))
                    {
                        gLog.SaveLog(string.Format("[Unloader] Lot Complete Checked"));
                        m_nStep = 20;
                        return;
                    }

                    if (gSeq.Shuttle.m_Status != eStatus.ULDReady) return;
                    if (!gManu.ULDTest && gSt.Shuttle.On == 0) return;

                    gManu.TrayOut = false;

                    sw.Restart();
                    gSeq.Shuttle.m_Status = eStatus.ULDBusy;
                    gLog.SaveLog(string.Format("[Unloader] Tray Unloading Start"));
                    break;

                // ******************************************************
                //  트레이 배출
                // ******************************************************
                case 11:
                    if (gIO.I_ULDTrayFull)
                    {
                        gErr.ErrorMessage(49);
                        return;
                    }

                    if (Interlock()) return;

                    gIO.O_ULDTrayUp = true;

                    m_Time.Restart();
                    break;

                case 12:
                    if (!gIO.I_ULDTrayUp || gIO.I_ULDTrayDown)
                    {
                        if (m_Time.ElapsedMilliseconds < 5000) return;
                        gErr.ErrorMessage(20);
                        m_nStep--;
                        return;
                    }
                    break;

                case 13:
                    m_Time.Restart();
                    break;

                case 14:
                    if (m_Time.ElapsedMilliseconds < 500) return;
                    break;

                case 15:
                    gIO.O_ULDTrayUp = false;

                    m_Time.Restart();
                    break;

                case 16:
                    if (gIO.I_ULDTrayUp || !gIO.I_ULDTrayDown)
                    {
                        if (m_Time.ElapsedMilliseconds < 5000) return;
                        gErr.ErrorMessage(21);
                        m_bAlwaysRunStop = true;
                        m_nStep--;
                        return;
                    }
                    break;

                case 17:
                    sw.Stop();
                    gLog.SaveLog(string.Format($"[Unloader] Tray Unloading Finish  Tray ID : {gSt.Shuttle.TrayID} Lot ID : {gSt.Shuttle.LotID} Time : {sw.ElapsedMilliseconds}"));

                    if (gManu.ULDTest)
                    {
                        gSeq.Manual.m_bULDTest = false;
                        m_nStep = 0;
                        return;
                    }
                    if (gManu.MarkingTest)
                    {
                        gSeq.Manual.m_bMarkingTest = false;
                        m_nStep = 0;
                        return;
                    }

                    int nModuleCnt = 0;
                    if (!gUse.DryRun)
                    {
                        foreach (var unit in gSt.Shuttle.Unit)
                        {
                            if (unit.On > 1)
                                nModuleCnt++;
                        }
                    }

                    if (nModuleCnt > 0)
                    {
                        double dCycle = Convert.ToDouble(gFrm.Main.nCycleTime.ElapsedMilliseconds) / 1000;
                        dCycle = dCycle / (double)nModuleCnt;

                        gFrm.Main.Invoke(gFrm.Main.SendMessage, new object[] { SendMsg.UpdateCycleTime, nModuleCnt.ToString() });
                        gLog.SaveLog(string.Format("[Unloader] Cycle Time : {0:F3}  UPH {1:F1}", dCycle, 3600 / dCycle));
                    }

                    gMC.Lot.QtyTrayOut++;

                    if (gMC.Lot.Tray == null)
                        gMC.Lot.Tray = new List<TrayInfo>();

                    gMC.Lot.Tray.Add(gSt.Shuttle);
                    gData.SaveLASLOG(gSt.Shuttle);

                    gSeq.Shuttle.m_Status = eStatus.ULDComplete;
                    gSt.Shuttle = new TrayInfo();

                    gData.SaveThreadLotInfo();
                    gData.SaveThreadDeviceInfo();

                    if (gManu.CycleStop)
                    {
                        gManu.CycleStop = false;
                        gOP.SetStop();
                        gUtil.MsgBox("Cycle 정지 완료");
                    }

                    if (gManu.Remaining && gManu.RemainingMap.Length == (gDevice.XTray * gDevice.YTray))
                    {
                        gManu.Remaining = false;
                        gOP.SetStop();
                        gLog.SaveLog(string.Format("[Unloader] Remaining Stop"));
                    }

                    m_nStep = 0;
                    return;

                // ******************************************************
                //  LOT 완료
                // ******************************************************
                case 20:
                    gOP.SetStop();
                    gMC.CurrMode = CurrModeID.ID_LOTEND;

                    gVis.LightCtrl[0].AddLightQueue(gVis.Light_Ch[(int)eLight.MarkingTop], 0);
                    gVis.LightCtrl[0].AddLightQueue(gVis.Light_Ch[(int)eLight.MarkingBottom], 0);
                    gVis.LightCtrl[0].AddLightQueue(gVis.Light_Ch[(int)eLight.Top], 0);
                    gVis.LightCtrl[1].AddLightQueue(gVis.Light_Ch[(int)eLight.Top], 0);

                    gMC.Lot.QtyIn = gMC.Lot.QtyGood + gMC.Lot.QtyNG;
                    gMC.Lot.EndTime = DateTime.Now;

                    LotInfo lot = new LotInfo { LotID = gMC.Lot.LotID, StartTime = gMC.Lot.StartTime };
                    Task task = Task.Run(() =>
                    {
                        gData.MoveLASFile(lot);
                    });

                    gFrm.Main.AddLotCompleteInfo(gMC.Lot);

                    if (gMC.Lot.QtyNG > 0 || gMC.Lot.QtyGood != gMC.Lot.QtyTotal)
                    {
                        gErr.ErrorMessage(29);
                        if (gMC.Language == eLanguage.Korean)
                            gUtil.MsgBox(string.Format("작 업 종 료. 수량 확인 후 [수동 LOT 완공] 하세요.{0} LOT ID : {1}{2}  전체 수량 : {3}  작업 수량 : {4}  불량 수량 : {5}", Environment.NewLine, gMC.Lot.LotID, Environment.NewLine, gMC.Lot.QtyTotal, gMC.Lot.QtyGood, gMC.Lot.QtyNG), 2);
                        else
                            gUtil.MsgBox(string.Format("LOT END. After checking the quantity, manualy complete the LOT.{0} LOT ID : {1}{2}  TOTAL : {3}  GOOD : {4}  NG : {5}", Environment.NewLine, gMC.Lot.LotID, Environment.NewLine, gMC.Lot.QtyTotal, gMC.Lot.QtyGood, gMC.Lot.QtyNG), 2);
                    }
                    else
                    {
                        if (gMC.Language == eLanguage.Korean)
                            gUtil.MsgBox(string.Format("작 업 종 료. {0} LOT ID : {1}{2}  전체 수량 : {3}  작업 수량 : {4}  불량 수량 : {5}", Environment.NewLine, gMC.Lot.LotID, Environment.NewLine, gMC.Lot.QtyTotal, gMC.Lot.QtyGood, gMC.Lot.QtyNG), 2);
                        else
                            gUtil.MsgBox(string.Format("LOT END. {0} LOT ID : {1}{2}  TOTAL : {3}  GOOD : {4}  NG : {5}", Environment.NewLine, gMC.Lot.LotID, Environment.NewLine, gMC.Lot.QtyTotal, gMC.Lot.QtyGood, gMC.Lot.QtyNG), 2);

                        if (gUse.MES)
                            gMES.SetLotProcessingCompleted(gMC.Lot);

                        gData.LotSave();
                        gMC.Lot = new LotInfo();
                    }

                    gSeq.LD.SequenceReset();
                    gData.SaveThreadLotInfo();
                    m_nStep = 0;
                    break;
            }

            m_nStep++;
        }
        public bool AllDeviceEmpty()
        {
            if (!gUse.DryRun && gMC.Lot.QtyIn > 0 && gSeq.Shuttle.m_Status != eStatus.LDBusy && gSt.Shuttle.On == 0 && !gIO.I_LDTray)
            {
                return true;
            }
            return false;
        }
        public void SequenceReset()
        {
            m_Time = new Stopwatch();
            m_nStep = 0;
        }
        public void Home()
        {
            if (gMC.Home[3]) return;

            switch (m_nHomeStep)
            {
                case 0:
                    SequenceReset();

                    gMC.Home[3] = false;
                    gLog.SaveLog("[Unloader] Initial Start");
                    break;

                case 1:
                    if (gMC.CurrMode == CurrModeID.ID_SEMIORIGIN)
                    {
                        if (Interlock()) return;
                    }

                    gIO.O_ULDTrayUp = false;

                    m_Time.Restart();
                    break;

                case 2:
                    if (gIO.I_ULDTrayUp || !gIO.I_ULDTrayDown)
                    {
                        if (m_Time.ElapsedMilliseconds < 5000) return;
                        gErr.ErrorMessage(21);
                        return;
                    }
                    break;

                case 5:
                    m_nHomeStep = 100;
                    return;

                case 100:
                    gLog.SaveLog("[Unloader] Initial Finish");
                    gFrm.Main.Invoke(gFrm.Main.SendMessage, new object[] { SendMsg.IniProgress, "" });

                    gMC.Home[3] = true;
                    m_bSemiHome = false;
                    m_nStep = 0;
                    return;
            }

            m_nHomeStep++;
        }

        public bool Interlock()
        {
            if (gAxis.GetCPos(AXIS.SHUTTLE_X) > gPos.ShuttleXMarking + 1 && Math.Abs(gAxis.GetCPos(AXIS.SHUTTLE_X) - gPos.ShuttleXULD) > 1)
            {
                gErr.ErrorMessage(17);
                return true;
            }
            return false;
        }
    }
}
