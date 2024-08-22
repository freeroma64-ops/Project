using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Threading;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;

namespace Macro
{
    public sealed class SeqManual : IManualSequence
    {
        public bool m_bOnceBuzzer;
        public int m_OnceBuzzerStep;
        Stopwatch m_TimeOne = new Stopwatch();

        public bool m_bAutoLevelDown;
        public int m_nAutoLevelDownStep;
        Stopwatch m_nAutoLevelDownTime = new Stopwatch();

        public int m_nAutoDoorInterlockStep;
        Stopwatch m_nAutoDoorInterlockTime = new Stopwatch();
        public string m_sAutoDoorInterlockTime;

        public bool m_bLDTest;
        public int m_nLDTestStep;

        public bool m_bULDTest;
        public int m_nULDTestStep;

        public bool m_bMarkingTest;
        public int m_nMarkingTestStep;
        public bool m_bMarkingTestUseTrayBarcode;
        public bool m_bMarkingTestUseTopVision;
        public bool m_bMarkingTestUseVisionAlign;
        public bool m_bMarkingTestUseLaser;
        public bool m_bMarkingTestUseVisionDecode;
        public bool m_bMarkingTestUseLotMarkingData;
        public string m_sMarkingTestMap;

        public void Process()
        {
            OnceBuzzer();
            AutoLevelDown();
            AutoDoorInterlock();

            if (gMC.CurrMode != CurrModeID.ID_TEST) return;

            if (gManu.LDTest)
            {
                LDTest();
            }
            else if (gManu.ULDTest)
            {
                ULDTest();
            }
            else if (gManu.MarkingTest)
            {
                MarkingTest();
            }
        }

        public void MarkingTest(bool bRun, bool bUseTrayBarcode, bool bUseTopVision, bool bUseVisionAlign, bool bUseLaser, bool bUseVisionDecode, bool bUseLotMarkingData, string sMap)
        {
            if (bRun)
            {
                m_nMarkingTestStep = 0;
                m_bMarkingTestUseTrayBarcode = bUseTrayBarcode;
                m_bMarkingTestUseTopVision = bUseTopVision;
                m_bMarkingTestUseVisionAlign = bUseVisionAlign;
                m_bMarkingTestUseLaser = bUseLaser;
                m_bMarkingTestUseVisionDecode = bUseVisionDecode;
                m_bMarkingTestUseLotMarkingData = bUseLotMarkingData;
                m_sMarkingTestMap = sMap;
                gManu.MarkingTest = true;
            }
        }

        public void MarkingTest()
        {
            if (!gManu.MarkingTest) return;

            switch (m_nMarkingTestStep)
            {
                case 0:
                    gData.SaveLog(string.Format("[Manual] MarkingTest Start"));

                    gSeq.LD.SequenceReset();
                    gSeq.Shuttle.SequenceReset();
                    gSeq.ULD.SequenceReset();
                    break;

                case 1:
                    m_bMarkingTest = true;
                    break;

                case 2:
                    if (m_bMarkingTest)
                    {
                        gSeq.LD.Sequence();
                        gSeq.Laser.Sequence();
                        gSeq.Shuttle.Sequence();
                        gSeq.ULD.Sequence();
                        return;
                    }
                    break;

                case 3:
                    gSt.Shuttle = new TrayInfo();
                    gFrm.Teach.m_sTrayMap = m_sMarkingTestMap;

                    gSeq.LD.SequenceReset();
                    gSeq.Shuttle.SequenceReset();
                    gSeq.ULD.SequenceReset();

                    gData.SaveThreadDeviceInfo();
                    gFrm.Main.UpdateViewStrip();
                    break;

                case 10:
                    gData.SaveLog("[Manual] MarkingTest Finish");
                    gManu.MarkingTest = false;
                    gOP.SetStop();
                    return;
            }

            m_nMarkingTestStep++;
        }
        public void LDTest(bool bRun)
        {
            if (bRun)
            {
                m_nLDTestStep = 0;
                m_bLDTest = false;
                gManu.LDTest = true;

            }
        }

        public void LDTest()
        {
            switch (m_nLDTestStep)
            {
                case 0:
                    gData.SaveLog(string.Format("[Manual] Loader Test Start"));

                    gSeq.LD.SequenceReset();
                    gSeq.Shuttle.SequenceReset();

                    m_bLDTest = true;
                    break;

                case 1:
                    if (m_bLDTest)
                    {
                        gSeq.LD.Sequence();
                        gSeq.Shuttle.Sequence();
                        return;
                    }
                    break;

                case 10:
                    gData.SaveLog(string.Format("[Manual] Loader  Test Finish"));

                    gSt.Shuttle = new TrayInfo();
                    gSeq.LD.SequenceReset();
                    gSeq.Shuttle.SequenceReset();
                    gData.SaveThreadDeviceInfo();

                    gManu.LDTest = false;
                    gOP.SetStop();
                    return;
            }
            m_nLDTestStep++;
        }
        public void ULDTest(bool bRun)
        {
            if (bRun)
            {
                m_nULDTestStep = 0;
                m_bULDTest = false;
                gManu.ULDTest = true;

            }
        }

        public void ULDTest()
        {
            switch (m_nULDTestStep)
            {
                case 0:
                    gData.SaveLog(string.Format("[Manual] Loader Test Start"));

                    gSeq.ULD.SequenceReset();
                    gSeq.Shuttle.SequenceReset();

                    gSeq.Shuttle.m_nStep = 50;
                    m_bULDTest = true;
                    break;

                case 1:
                    if (m_bULDTest)
                    {
                        gSeq.ULD.Sequence();
                        gSeq.Shuttle.Sequence();
                        return;
                    }
                    break;

                case 10:
                    gData.SaveLog(string.Format("[Manual] Loader  Test Finish"));

                    gSt.Shuttle = new TrayInfo();
                    gSeq.ULD.SequenceReset();
                    gSeq.Shuttle.SequenceReset();
                    gData.SaveThreadDeviceInfo();

                    gManu.ULDTest = false;
                    gOP.SetStop();
                    return;
            }
            m_nULDTestStep++;
        }
        public void OnceBuzzer(bool bRun)
        {
            if (bRun)
            {
                gMC.IgnoreBuzzer = false;
                m_bOnceBuzzer = true;
                m_OnceBuzzerStep = 0;
            }
        }
        public void OnceBuzzer()
        {
            if (!m_bOnceBuzzer) return;

            switch (m_OnceBuzzerStep)
            {
                case 1:
                    gIO.O_TowerBuzzer = true;
                    m_TimeOne.Restart();
                    break;

                case 2:
                    if (m_TimeOne.ElapsedMilliseconds < 500) return;

                    gIO.O_TowerBuzzer = false;

                    gMC.IgnoreBuzzer = false;
                    m_bOnceBuzzer = false;
                    m_OnceBuzzerStep = 0;
                    return;
            }
            m_OnceBuzzerStep++;
        }
    
        public void AutoLevelDown(bool nRun)
        {
            if (nRun)
            {
                m_bAutoLevelDown = true;
                m_nAutoLevelDownStep = 0;
            }
        }

        public void AutoLevelDown()
        {
            if (!m_bAutoLevelDown) return;

            switch (m_nAutoLevelDownStep)
            {
                case 0:
                    if (gDelay.AutoLvlDown == 0 || gMC.Window != WindowID.ID_MAIN || gMC.WorkLevel == 0)
                    {
                        return;
                    }
                        
                    m_nAutoLevelDownTime.Restart();
                    break;

                case 1:
                    if (gDelay.AutoLvlDown == 0 || gMC.WorkLevel == 0)
                    {
                        m_nAutoLevelDownStep = 0;
                        return;
                    }

                    if (m_nAutoLevelDownTime.ElapsedMilliseconds < gDelay.AutoLvlDown * 60000) return;

                    gFrm.Main.Invoke(gFrm.Main.SendMessage, new object[] { SendMsg.UpdateDisplay, "" });
                    gMC.WorkLevel = 0;
                    gData.SaveLog(string.Format("---   Auto Level Down On   ---      Set Time  :  {0}", gDelay.AutoLvlDown));
                    m_bAutoLevelDown = false;
                    m_nAutoLevelDownStep = 0;
                    return;
            }
            m_nAutoLevelDownStep++;
        }

        public void AutoDoorInterlock()
        {
            switch (m_nAutoDoorInterlockStep)
            {
                case 0:
                    if (gUse.Door || gMC.WorkLevel == 3 || gDelay.AutoEnableDoor == 0) return;

                    m_nAutoDoorInterlockTime.Restart();
                    break;

                case 1:
                    if (gUse.Door || gMC.WorkLevel == 3 || gDelay.AutoEnableDoor == 0)
                    {
                        m_nAutoDoorInterlockStep = 0;
                        return;
                    }

                    try
                    {
                        long nTime = m_nAutoDoorInterlockTime.ElapsedMilliseconds;
                        m_sAutoDoorInterlockTime = $"{(nTime / 1000 % 3600) / 60:D2}:{(nTime / 1000 % 3600) % 60:D2}";
                    }
                    catch
                    {

                    }

                    if (m_nAutoDoorInterlockTime.ElapsedMilliseconds < gDelay.AutoEnableDoor * 60000) return;

                    gUse.Door = true;

                    if (gUse.LASDoorLog)
                        gData.SaveLASDoorLOG(1);

                    gData.SaveLog(string.Format("---   Auto Door Interlock On   ---      Set Time  :  {0}", gDelay.AutoEnableDoor));
                    m_nAutoDoorInterlockStep = 0;
                    return;
            }

            m_nAutoDoorInterlockStep++;
        }
    }
}
