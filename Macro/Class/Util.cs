using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;

namespace Macro
{
    public class gUtil
    {
        [DllImport("kernel32.dll")]
        private static extern bool SetProcessWorkingSetSize(IntPtr proc, int min, int max);

        public static void MsgBox(object Msg, ushort mode = 0, TitleType nTitle = TitleType.MsgInfo, FormType formType = FormType.Normal, BtnType Buttonmode = BtnType.OkOnly,
           string ButtonName1 = "",
           string ButtonName2 = "",
           string ButtonName3 = "",
           bool bMsgRedColor = false)
        {
            try
            {
                if (gFrm.Msg != null)
                {
                    if (gFrm.Msg.InvokeRequired)
                    {
                        gFrm.Msg.Invoke(new Action(delegate ()
                        {
                            gFrm.Msg.BringToFront();
                        }));
                    }
                    else
                    {
                        gFrm.Msg.BringToFront();
                    }
                    return;
                }
                gMsg.Msg = Msg.ToString();
                gMsg.MsgMode = mode;

                if (nTitle == TitleType.MsgCaution)
                    gMsg.Title = "[ CAUTION ]";
                else if (nTitle == TitleType.MsgChoice)
                    gMsg.Title = "[ SELECT ]";
                else if (nTitle == TitleType.MsgConfirm)
                    gMsg.Title = "[ CONFIRM ]";
                else if (nTitle == TitleType.MsgInfo)
                    gMsg.Title = "[ INFO.]";

                if (Buttonmode == 0) gMsg.BtnMode = 0;
                else
                {
                    switch (Buttonmode)
                    {
                        case BtnType.OkOnly:
                            gMsg.BtnMode = 0;
                            break;
                        case BtnType.YesNo:
                            gMsg.BtnMode = 1;
                            break;
                        case BtnType.YesNoOption:
                            gMsg.BtnMode = 2;
                            break;
                    }
                }

                if (Buttonmode == 0)
                {
                    if (ButtonName1 == "")
                        gMsg.Btn_Name1 = "OK";
                    else
                        gMsg.Btn_Name1 = ButtonName1;
                }
                else
                {
                    if (ButtonName1 == "")
                        gMsg.Btn_Name1 = "YES";
                    else
                        gMsg.Btn_Name1 = ButtonName1;
                }

                if (ButtonName2 == "")
                    gMsg.Btn_Name2 = "NO";
                else
                    gMsg.Btn_Name2 = ButtonName2;

                if (ButtonName3 == "")
                    gMsg.Btn_Name3 = "OPTION";
                else
                    gMsg.Btn_Name3 = ButtonName3;

                if (gMC.Language == eLanguage.English)
                {
                    if (gMsg.Btn_Name1 == "재시도") gMsg.Btn_Name1 = "Retry";
                    if (gMsg.Btn_Name1 == "재시도 및 시작") gMsg.Btn_Name1 = "Retry And Start";
                    if (gMsg.Btn_Name1 == "자재없음") gMsg.Btn_Name1 = "Remove";
                    if (gMsg.Btn_Name1 == "트레이 없음") gMsg.Btn_Name1 = "Remove";
                    if (gMsg.Btn_Name1 == "제거") gMsg.Btn_Name1 = "Remove";
                    if (gMsg.Btn_Name1 == "취소") gMsg.Btn_Name1 = "Cancel";
                    if (gMsg.Btn_Name1 == "리젝") gMsg.Btn_Name1 = "Reject";
                    if (gMsg.Btn_Name1 == "LOT 완료") gMsg.Btn_Name1 = "LOT Complete";

                    if (gMsg.Btn_Name2 == "재시도") gMsg.Btn_Name2 = "Retry";
                    if (gMsg.Btn_Name2 == "정지") gMsg.Btn_Name2 = "Stop";
                    if (gMsg.Btn_Name2 == "자재없음") gMsg.Btn_Name2 = "Remove";
                    if (gMsg.Btn_Name2 == "트레이 없음") gMsg.Btn_Name2 = "Remove";
                    if (gMsg.Btn_Name2 == "트레이 제거") gMsg.Btn_Name2 = "Remove";
                    if (gMsg.Btn_Name2 == "트레이 배출") gMsg.Btn_Name2 = "Tray Out";
                    if (gMsg.Btn_Name2 == "제거") gMsg.Btn_Name2 = "Remove";
                    if (gMsg.Btn_Name2 == "취소") gMsg.Btn_Name2 = "Cancel";
                    if (gMsg.Btn_Name2 == "다시 픽업") gMsg.Btn_Name2 = "Pick up again";
                    if (gMsg.Btn_Name2 == "계속 진행") gMsg.Btn_Name2 = "Continue";
                    if (gMsg.Btn_Name2 == "리젝") gMsg.Btn_Name2 = "Reject";
                    if (gMsg.Btn_Name2 == "재투입 대기") gMsg.Btn_Name2 = "Retry Input Tray";

                    if (gMsg.Btn_Name3 == "트레이 완료") gMsg.Btn_Name3 = "Tray Complete";
                    if (gMsg.Btn_Name3 == "재시도") gMsg.Btn_Name3 = "Retry";
                    if (gMsg.Btn_Name3 == "자재없음") gMsg.Btn_Name3 = "Remove";
                    if (gMsg.Btn_Name3 == "트레이 없음") gMsg.Btn_Name3 = "Remove";
                    if (gMsg.Btn_Name3 == "트레이 배출") gMsg.Btn_Name3 = "Tray Out";
                    if (gMsg.Btn_Name3 == "제거") gMsg.Btn_Name3 = "Remove";
                    if (gMsg.Btn_Name3 == "취소") gMsg.Btn_Name3 = "Cancel";
                    if (gMsg.Btn_Name3 == "리젝") gMsg.Btn_Name3 = "Reject";
                    if (gMsg.Btn_Name3 == "패스") gMsg.Btn_Name3 = "Pass";
                }

                gMsg.MsgOk = false;
                gMsg.MsgCancle = false;
                gMsg.MsgOption = false;
                gMsg.FormType = formType;
                gMsg.FormLoad = true;
                gMsg.MsgRedColor = bMsgRedColor;
                gData.SaveLog(string.Format("[Msg Box] {0}", Msg));

                gFrm.Main.Invoke(gFrm.Main.SendMessage, new object[] { SendMsg.MsgBox, "" });
            }
            catch
            {

            }

        }

        public static void ServerMsg(object Msg, ServerMsgType MsgType = ServerMsgType.TerminalMsg, FormType formType = FormType.Normal, BtnType Buttonmode = BtnType.OkOnly,
            string ButtonName1 = "",
            string ButtonName2 = "")
        {
            try
            {
                gServerMsg.Msg = Msg.ToString();

                if (MsgType == ServerMsgType.TerminalMsg)
                    gServerMsg.Title = gMC.Language == eLanguage.English ? "[ Host Terminal Message ]" : "[ MES 로 부터 터미널 메세지를 수신 하였습니다. ]";
                else
                    gServerMsg.Title = gMC.Language == eLanguage.English ? "[ Host RCMD Fail Message ]" : "[ MES 로 부터 FAIL 메세지를 수신 하였습니다. ]";

                gServerMsg.MsgType = MsgType;

                if (Buttonmode == 0) gServerMsg.BtnMode = 0;
                else
                {
                    switch (Buttonmode)
                    {
                        case BtnType.OkOnly:
                            gServerMsg.BtnMode = 0;
                            break;
                        case BtnType.YesNo:
                            gServerMsg.BtnMode = 1;
                            break;
                        case BtnType.YesNoOption:
                            gServerMsg.BtnMode = 2;
                            break;
                    }
                }

                if (Buttonmode == 0)
                {
                    if (ButtonName1 == "")
                        gServerMsg.Btn_Name1 = "OK";
                    else
                        gServerMsg.Btn_Name1 = ButtonName1;
                }
                else
                {
                    if (ButtonName1 == "")
                        gServerMsg.Btn_Name1 = "YES";
                    else
                        gServerMsg.Btn_Name1 = ButtonName1;
                }

                if (ButtonName2 == "")
                    gServerMsg.Btn_Name2 = "NO";
                else
                    gServerMsg.Btn_Name2 = ButtonName2;

                gServerMsg.MsgOk = false;
                gServerMsg.MsgCancle = false;
                gServerMsg.MsgOption = false;
                gServerMsg.FormType = formType;
                gServerMsg.FormLoad = true;

                gData.SaveLog(string.Format("[Server Msg Box] {0}", Msg));

                gFrm.Main.Invoke(gFrm.Main.SendMessage, new object[] { SendMsg.ServerMsg, "" });
            }
            catch
            {

            }
        }
        public static DateTime DateAdd(DateInterval interval, Int32 val, DateTime dt)
        {
            if (interval == DateInterval.Year)
                return dt.AddYears(val);
            else if (interval == DateInterval.Month)
                return dt.AddMonths(val);
            else if (interval == DateInterval.Day)
                return dt.AddDays(val);
            else if (interval == DateInterval.Hour)
                return dt.AddHours(val);
            else if (interval == DateInterval.Minute)
                return dt.AddMinutes(val);
            else if (interval == DateInterval.Second)
                return dt.AddSeconds(val);
            else if (interval == DateInterval.Quarter)
                return dt.AddMonths(val * 3);
            else
                return dt;
        }

        public static double DateDiff(DateInterval Interval, DateTime Date1, DateTime Date2)
        {
            double diff = 0;

            TimeSpan ts = Date2 - Date1;

            switch (Interval)
            {

                case DateInterval.Year:

                    ts = DateTime.Parse(Date2.ToString("yyyy-01-01")) - DateTime.Parse(Date1.ToString("yyyy-01-01"));

                    diff = Convert.ToDouble(ts.TotalDays / 365);

                    break;

                case DateInterval.Month:

                    ts = DateTime.Parse(Date2.ToString("yyyy-MM-01")) - DateTime.Parse(Date1.ToString("yyyy-MM-01"));

                    diff = Convert.ToDouble((ts.TotalDays / 365) * 12);

                    break;

                case DateInterval.Day:

                    ts = DateTime.Parse(Date2.ToString("yyyy-MM-dd")) - DateTime.Parse(Date1.ToString("yyyy-MM-dd"));

                    diff = ts.Days;

                    break;

                case DateInterval.Hour:

                    ts = DateTime.Parse(Date2.ToString("yyyy-MM-dd HH:00:00")) - DateTime.Parse(Date1.ToString("yyyy-MM-dd HH:00:00"));

                    diff = ts.TotalHours;

                    break;

                case DateInterval.Minute:

                    ts = DateTime.Parse(Date2.ToString("yyyy-MM-dd HH:mm:00")) - DateTime.Parse(Date1.ToString("yyyy-MM-dd HH:mm:00"));

                    diff = ts.TotalMinutes;

                    break;

                case DateInterval.Second:

                    ts = DateTime.Parse(Date2.ToString("yyyy-MM-dd HH:mm:ss")) - DateTime.Parse(Date1.ToString("yyyy-MM-dd HH:mm:ss"));

                    diff = ts.TotalSeconds;

                    break;

                case DateInterval.Quarter:

                    diff = ts.TotalMilliseconds;

                    break;

            }

            return diff;
        }

        /// <summary>
        /// 한글 포함 되어있는지 체크
        /// </summary>
        /// <param name="_string"></param>
        /// <returns></returns>
        public static bool IsContainKorean(string _string)
        {
            char[] charArr = _string.ToCharArray();

            foreach (char c in charArr)
            {
                if (char.GetUnicodeCategory(c) == System.Globalization.UnicodeCategory.OtherLetter)
                {
                    return true;
                }
            }
            return false;
        }

        public static string ChangeSecToTime(object Time)
        {
            string strResult = string.Empty;
            int nTime;

            nTime = Convert.ToInt32(Time);

            strResult = string.Format("{0:D3}:{1:D2}:{2:D2}", nTime / 3600, (nTime % 3600) / 60, (nTime % 3600) % 60);
            return strResult;
        }

        public static int CalcDivideQuotient(object value)
        {
            int sResult = 0;
            string sStr;
            string[] sBuffer = new string[2];

            sStr = value.ToString();

            sBuffer = sStr.Split('.');

            sResult = Convert.ToInt32(sBuffer[0]);
            return sResult;
        }

        public static void WaitBox(string mTitle, string Msg)
        {
            try
            {
                gFrm.Msg = new frmMsg();
                gFrm.Msg.Show();

                gFrm.Msg.lbl_Title.Text = mTitle;
                gFrm.Msg.lbl_Msg.Text = Msg;
            }
            catch
            {

            }
        }
        public static void CopyAllFile(string sourceDir, string targetDir)
        {
            try
            {
                if (!Directory.Exists(targetDir))
                    Directory.CreateDirectory(targetDir);

                foreach (var file in Directory.GetFiles(sourceDir))
                    File.Copy(file, Path.Combine(targetDir, Path.GetFileName(file)), true);

                foreach (var directory in Directory.GetDirectories(sourceDir))
                    CopyAllFile(directory, Path.Combine(targetDir, Path.GetFileName(directory)));
            }
            catch
            {

            }
        }
        public static void ExecuteGCCollect()
        {
            try
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();

                Process proc = Process.GetCurrentProcess();

                long privateBytes = proc.PrivateMemorySize64;   // 프로세스가 사용하는 실제 메모리
                long workingSet = proc.WorkingSet64;            // OS에서 잡고 있는 물리 메모리
                long gcMemory = GC.GetTotalMemory(false);       // .NET GC가 관리하는 메모리

                gData.SaveLog($"[ExecuteGCCollect] " +
                                  $"PrivateBytes={privateBytes / 1024 / 1024} MB, " +
                                  $"WorkingSet={workingSet / 1024 / 1024} MB, " +
                                  $"GCMemory={gcMemory / 1024 / 1024} MB");
            }
            catch
            {

            }
        }
        public static void ExecuteWorkingSet()
        {
            try
            {
                Process proc = Process.GetCurrentProcess();

                SetProcessWorkingSetSize(proc.Handle, -1, -1);

                long privateBytes = proc.PrivateMemorySize64;   // 프로세스가 사용하는 실제 메모리
                long workingSet = proc.WorkingSet64;            // OS에서 잡고 있는 물리 메모리
                long gcMemory = GC.GetTotalMemory(false);       // .NET GC가 관리하는 메모리

                gData.SaveLog($"[ExecuteWorkingSet] " +
                                  $"PrivateBytes={privateBytes / 1024 / 1024} MB, " +
                                  $"WorkingSet={workingSet / 1024 / 1024} MB, " +
                                  $"GCMemory={gcMemory / 1024 / 1024} MB");
            }
            catch
            {

            }
        }
    }
}
