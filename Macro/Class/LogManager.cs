using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

namespace Macro
{
    public class gLog
    {

        public static void SaveLog(object message)
        {
            try
            {
                gFrm.Main.Invoke(gFrm.Main.SendMessage, new object[] { SendMsg.MainList, LogManager.Instance.Write("System", message.ToString()) });
            }
            catch
            {

            }
        }

        public static void SaveMESLog(object message)
        {
            try
            {
                LogManager.Instance.Write("MES", message.ToString());
            }
            catch
            {

            }
        }

        public static bool SaveSequenceLog(eSequencePart sPart, string sAction, long nTime = 0)
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();
            StreamWriter swFile;

            string sWriteData = string.Empty;
            string strSaveDate = DateTime.Now.ToString("yyyyMMdd");

            try
            {
                if (!Directory.Exists(gDir.SequenceLog)) Directory.CreateDirectory(gDir.SequenceLog);

                string sFilePath = gDir.SequenceLog;
                if (!Directory.Exists(sFilePath)) Directory.CreateDirectory(sFilePath);

                sFilePath = sFilePath + "\\" + strSaveDate + ".csv";

                if (File.Exists(sFilePath))
                {
                    swFile = File.AppendText(sFilePath);
                }
                else
                {
                    swFile = File.CreateText(sFilePath);

                    sWriteData = "Time,Part,Action,TackTime(msec)";
                    swFile.WriteLine(sWriteData);
                }

                sWriteData = string.Format("[{0}],[{1}],[{2}],{3}", DateTime.Now.ToString("HH:mm:ss.fff"), sPart.ToString(), sAction, nTime);
                swFile.WriteLine(sWriteData);
                swFile.Close();

                sw.Stop();
                Debug.WriteLine("Save Seq Log Time : {0}ms", sw.ElapsedMilliseconds);
                return true;
            }
            catch
            {
                return false;
            }
        }
        public static void SaveParameterChangeLog(string sMsg)
        {
            StreamWriter swFile;

            string sWriteData = string.Empty;
            string strSaveDate = DateTime.Now.ToString("yyyyMMdd");

            try
            {
                if (!Directory.Exists(gDir.ParameterChangeLog)) Directory.CreateDirectory(gDir.ParameterChangeLog);

                string sFilePath = gDir.ParameterChangeLog;
                if (!Directory.Exists(sFilePath)) Directory.CreateDirectory(sFilePath);

                sFilePath = sFilePath + "\\" + strSaveDate + ".log";

                sWriteData = "[" + DateTime.Now.ToString("HH:mm:ss") + "] " + sMsg;

                if (File.Exists(sFilePath))
                    swFile = File.AppendText(sFilePath);
                else
                    swFile = File.CreateText(sFilePath);

                swFile.WriteLine(sWriteData);
                swFile.Close();
            }
            catch
            {

            }
        }
    }
    public enum LogLv
    {
        Undefine,
        Debug,
        DevErr,
        Noti,
        Info,
        Warn,
        Error,
        Fatal
    }

    internal sealed class LogManager : IDisposable
    {
        #region Singleton 관련
        private static LogManager _instance = null;

        /// <summary>
        /// 싱글톤 객체를 반환 합니다.
        /// </summary>
        public static LogManager Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new LogManager();
                return _instance;
            }
        }
        #endregion

        private struct LogInfo
        {
            public StreamWriter stream;   // 파일 출력
            public Queue<string> message; // 로그 내용
            public string path;           // 로그 경로
            public bool delete;           // 제거 플러그
        }
        private readonly Dictionary<string, LogInfo> _logInfo = new Dictionary<string, LogInfo>();
        private readonly object _dicLock = new object();
        private readonly List<Exception> _exceptions = new List<Exception>();
        private bool _threadLife = true;
        private readonly Thread _workingThread = null;
        private readonly AutoResetEvent _autoEvent = new AutoResetEvent(false);
        private int _toDay;

        private LogManager()
        {
            _toDay = DateTime.Today.Day;
            _threadLife = true;
            _workingThread = new Thread(WorkingThread);
            _workingThread.Start(this);
        }

        /// <summary>
        /// 로그를 추가한다.
        /// </summary>
        /// <param name="logPath"> 로그 경로 </param>
        /// <param name="logName"> 로그 이름 </param>
        /// <exception cref="Exception"> 실패한 경우. </exception>
        public void Add(string logPath, string logName)
        {
            if (_workingThread.IsAlive == false)
                throw new Exception("Operator threads are not working.");

            Regex checkPath = new Regex(@"^(([a-zA-Z]\:)|(\\))(\\{1}|((\\{1})[^\\]([^/:*?<>""|]*))+)$");
            if (checkPath.IsMatch(logPath) == false)
                throw new Exception("Folder path does not fit the form.");

            if (logPath.Substring(logPath.Length - 2, 2) != "p\\")
                logPath += "\\";

            string logPathDate = logPath + DateTime.Now.ToString("yyyyMMdd");
            if (Directory.Exists(logPathDate) == false)
                Directory.CreateDirectory(logPathDate);

            lock (_dicLock)
            {
                _logInfo[logName] = new LogInfo
                {
                    stream = new StreamWriter(new FileStream(logPathDate + "\\" + logName + ".log", FileMode.Append, FileAccess.Write, FileShare.Read)),
                    message = new Queue<string>(),
                    path = logPath
                };
            }
        }

        /// <summary>
        /// 로그를 제거한다.
        /// </summary>
        /// <param name="logName"> 로그 이름 </param>
        public void Sub(string logName)
        {
            lock (_dicLock)
            {
                if (_logInfo.ContainsKey(logName) == false)
                    return;

                LogInfo info = _logInfo[logName];
                info.delete = true;
                _logInfo[logName] = info;
            }
            _autoEvent.Set();
        }

        /// <summary>
        /// 로그매니저를 정리한다.
        /// </summary>
        /// <exception cref="Exception"> 실패한 경우. </exception>
        public void Dispose()
        {
            _threadLife = false;

            Stopwatch sw = new Stopwatch();
            sw.Start();
            while (_workingThread.IsAlive == true)
            {
                _autoEvent.Set();
                if (sw.ElapsedMilliseconds > 300)
                    throw new Exception("Failed to clean up worker threads.");
            }
        }

        /// <summary>
        /// 로그가 사용 가능한지 확인하다.
        /// </summary>
        /// <param name="logName"> 로그 이름 </param>
        /// <returns> 초기화 성공 true </returns>
        public bool IsAvailableLog(string logName)
        {
            lock (_dicLock)
            {
                if (_logInfo.ContainsKey(logName) && _workingThread.IsAlive)
                    return true;
                return false;
            }
        }
        public bool IsAvailableLog()
        {
            return _workingThread.IsAlive;
        }

        /// <summary>
        /// 로그작업자 쓰레드 내부의 예외를 가져옵니다.
        /// </summary>
        /// <param name="reset"> 예외 리스트 초기화 </param>
        /// <returns> 예외정보 </returns>
        public List<Exception> GetThreadException(bool reset = false)
        {
            List<Exception> list = _exceptions.ToList();
            if (reset)
                _exceptions.Clear();
            return list;
        }

        /// <summary>
        /// 추가된 모든 로그 이름은 반환한다.
        /// </summary>
        /// <returns> 로그 이름 </returns>
        public List<string> GetLogName()
        {
            lock (_dicLock)
            {
                List<string> key = new List<string>();
                foreach (KeyValuePair<string, LogInfo> items in _logInfo)
                    key.Add(items.Key);
                return key;
            }
        }

        /// <summary>
        /// 로그 경로를 반환한다.
        /// </summary>
        /// <param name="logName"></param>
        /// <returns> 경로 </returns>
        public string GetPath(string logName)
        {
            lock (_dicLock)
            {
                if (_logInfo.ContainsKey(logName))
                    return _logInfo[logName].path;
                return string.Empty;
            }
        }

        /// <summary>
        /// 로그를 쓴다.
        /// </summary>
        /// <param name="logName"> 로그 이름 </param>
        /// <param name="msg"> 로그 내용 </param>
        /// <param name="lv"> 로그 레벨 </param>
        /// <returns> 기록될 로그 내용 </returns>
        public string Write(string logName, string msg, LogLv lv = LogLv.Undefine)
        {
            if (_threadLife == false)
                return string.Empty;

            lock (_dicLock)
            {
                if (_logInfo.ContainsKey(logName) == false)
                    return string.Empty;
                if (_logInfo[logName].delete == true)
                    return string.Empty;

                StringBuilder logFormat = new StringBuilder();
                logFormat.Append(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff "));
                if (lv != LogLv.Undefine)
                    logFormat.Append(lv.ToString() + " ");
                logFormat.Append(msg);

                _logInfo[logName].message.Enqueue(logFormat.ToString());
                _autoEvent.Set();

                return logFormat.ToString();
            }
        }

        private void CheckDate()
        {
            if (_toDay != DateTime.Today.Day)
            {
                _toDay = DateTime.Today.Day;

                List<string> keys = new List<string>();
                foreach (string key in _logInfo.Keys)
                    keys.Add(key);

                foreach (string key in keys)
                {
                    string logPathDate = _logInfo[key].path + DateTime.Now.ToString("yyyyMMdd");
                    if (Directory.Exists(logPathDate) == false)
                        Directory.CreateDirectory(logPathDate);

                    LogInfo temp = new LogInfo
                    {
                        stream = new StreamWriter(new FileStream(logPathDate + "\\" + key + ".log", FileMode.Append, FileAccess.Write, FileShare.Read)),
                        message = _logInfo[key].message,
                        path = _logInfo[key].path
                    };
                    _logInfo[key] = temp;
                }
            }
        }

        /// <summary>
        /// 작업자 쓰레드
        /// </summary>
        /// <param name="obj"> 호출한 객체 </param>
        private static void WorkingThread(object obj)
        {
            if (obj is LogManager me)
            {
                while (me._threadLife == true)
                {
                    try
                    {
                        me._autoEvent.WaitOne();

                        lock (me._dicLock)
                        {
                            List<string> key = null;
                            foreach (KeyValuePair<string, LogInfo> items in me._logInfo)
                            {
                                while (true)
                                {
                                    me.CheckDate();

                                    if (items.Value.message.Count > 0)
                                        items.Value.stream.WriteLine(items.Value.message.Dequeue());
                                    else
                                    {
                                        items.Value.stream.Flush();
                                        break;
                                    }
                                }

                                if (items.Value.delete == true)
                                {
                                    if (key == null)
                                        key = new List<string>();
                                    key.Add(items.Key);
                                }
                            }

                            if (key != null)
                            {
                                foreach (string val in key)
                                {
                                    if (string.IsNullOrEmpty(val) == false)
                                    {
                                        me._logInfo[val].stream.Flush();
                                        me._logInfo[val].stream.Dispose();
                                        me._logInfo.Remove(val);
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception e)
                    {
                        me._exceptions.Add(e);
                    }
                }

                // 쓰레드 정리
                try
                {
                    lock (me._dicLock)
                    {
                        foreach (KeyValuePair<string, LogInfo> items in me._logInfo)
                        {
                            items.Value.stream.Flush();
                            items.Value.stream.Dispose();
                        }
                        me._logInfo.Clear();
                    }
                }
                catch (Exception e)
                {
                    me._exceptions.Add(e);
                }
            }
        }
    }
}
