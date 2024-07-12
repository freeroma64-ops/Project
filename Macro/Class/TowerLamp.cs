using System;
using System.IO;

namespace Macro
{
    public sealed class TowerLamp : SingletonBase<TowerLamp>
    {
        public enum eAction { On, Blink, Off }
        public enum eLamp { Red, Yellow, Green , Buzzer}
        public string m_sRun = "2201";
        public string m_sStop = "2021";
        public string m_sError = "1221";
        public string m_sInitial = "2121";
        public string m_sLotEnd = "1111";

        public void LoadTower()
        {
            string FilePath;

            if (!File.Exists(gDir.Setting + "\\Tower.cfg")) return;

            FilePath = gDir.Setting + "\\" + "Tower.cfg";
            StreamReader input = new StreamReader(FilePath);

            m_sRun = input.ReadLine();
            m_sStop = input.ReadLine();
            m_sError = input.ReadLine();
            m_sInitial = input.ReadLine();
            m_sLotEnd = input.ReadLine();

            input.Close();
            return;
        }

        public void SaveTower()
        {
            string FilePath;

            FilePath = gDir.Setting + "\\" + "Tower.cfg";
            StreamWriter output = new StreamWriter(FilePath);

            output.WriteLine(m_sRun);
            output.WriteLine(m_sStop);
            output.WriteLine(m_sError);
            output.WriteLine(m_sInitial);
            output.WriteLine(m_sLotEnd);

            output.Close();
            return;
        }

        public void SetTower(string sValue)
        {
            for (int i = 0; i < 4; i++)
            {
                eAction nAction = (eAction)Convert.ToInt32(sValue.Substring(i, 1));

                switch ((eLamp)i)
                {
                    case eLamp.Red:
                        if (nAction == eAction.On) gIO.O_TowerRed = true;
                        if (nAction == eAction.Blink) gIO.O_TowerRed = gMC.Blink;
                        if (nAction == eAction.Off) gIO.O_TowerRed = false;
                        break;

                    case eLamp.Yellow:
                        if (nAction == eAction.On) gIO.O_TowerYellow = true;
                        if (nAction == eAction.Blink) gIO.O_TowerYellow = gMC.Blink;
                        if (nAction == eAction.Off) gIO.O_TowerYellow = false;
                        break;

                    case eLamp.Green:
                        if (nAction == eAction.On) gIO.O_TowerGreen = true;
                        if (nAction == eAction.Blink) gIO.O_TowerGreen = gMC.Blink;
                        if (nAction == eAction.Off) gIO.O_TowerGreen = false;
                        break;

                    case eLamp.Buzzer:
                        if (!gMC.IgnoreBuzzer && !gSeq.Manual.m_bOnceBuzzer)
                        {
                            if (nAction == eAction.On) gIO.O_TowerBuzzer = true;
                            else gIO.O_TowerBuzzer = false;
                        }
                        break;
                }
            }
        }
    }
}
