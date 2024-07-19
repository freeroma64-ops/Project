using System;
using System.Threading;

namespace Macro
{
    public class gScan
    {
        public static Thread m_Thread = new Thread(new ThreadStart(Process));
        static void Process()
        {
            while (true)
            {
                SwitchControl();
                AxisLimitCheck();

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
        public static void SwitchControl()
        {
            ///Switch Lamp Control
            //if (gMC.CurrMode != CurrModeID.ID_MANUAL) return;
        }
        public static void AxisLimitCheck()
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
    }
}
