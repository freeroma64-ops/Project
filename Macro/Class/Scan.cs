using System;
using System.Threading;
using System.Diagnostics;

namespace Macro
{
    public class gScan
    {
        static DateTime LastLASDoorLogSaveTime;
        public static Thread m_Thread = new Thread(new ThreadStart(Process));
        static void Process()
        {
            while (true)
            {
                SwitchControl();
                AxisLimitCheck();
                DoorInterlockLASLogCheck();

                Thread.Sleep(1);
            }
        }

        public static void SetErrorTime()
        {
            gMC.ErrorStart = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        }

        public static void SetProductTime()
        {
            gMC.ProductStart = Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        }
        public static void SetLotCompleteTime()
        {
            gMC.LastLotCompleteTime = DateTime.Now;
            gMC.IdleSelected = false;

            gData.SaveLog($"SetLotCompleteTime {gMC.LastLotCompleteTime}");
        }
        static void SwitchControl()
        {
            ///Switch Lamp Control
            //if (gMC.CurrMode != CurrModeID.ID_MANUAL) return;
        }
        static void AxisLimitCheck()
        {
            if (gMC.CurrMode == CurrModeID.ID_AUTO)
            {
                for (int i = 0; i < gAxis.m_nMaxAxis; i++)
                {
                    if (gAxis.GetNLimit(i) || gAxis.GetPLimit(i))
                    {
                        gErr.ErrorMessage(i + 1);
                        break;
                    }
                }
            }
        }
        static void DoorInterlockLASLogCheck()
        {
            try
            {
                if (!gUse.LASDoorLog)
                {
                    if (gMC.LASDoorOpenTime.IsRunning)
                        gMC.LASDoorOpenTime = new Stopwatch();
                    return;
                }

                if (gIO.I_DoorClose)
                {
                    if (gMC.LASDoorOpenTime.IsRunning)
                        gMC.LASDoorOpenTime.Stop();
                }
                else
                {
                    if (!gMC.LASDoorOpenTime.IsRunning)
                        gMC.LASDoorOpenTime.Start();
                }

                if (LastLASDoorLogSaveTime.Hour == DateTime.Now.Hour) return;
                if (DateTime.Now.Minute > 0) return;

                gData.SaveLASDoorLOG(0);

                gMC.LASDoorOpenTime.Restart();
                LastLASDoorLogSaveTime = DateTime.Now;
            }
            catch
            {
                gMC.LASDoorOpenTime = new Stopwatch();
            }
        }
    }
}
