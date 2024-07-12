using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using LogStandardization;

namespace Macro
{
    public enum LogKeyType
    {
        Motor_X,
        Cylinder_X,
        Inspection_M,
        MeasureValue_W,
        Wait_B,
        TackTime_Y,
        Vacuum_F,
        LaserEmission_L
    }
    public enum LogEfficiencyType
    {
        Run,        // 상태로 변화한 시점/설비가 정상 가동
        Idle,       // Unit이 정상상태이나 자재/부자재없음, 다른 Unit Error 등으로 인해 멈춘 상태
        Down,       // BM/PD, Alarm 등으로 인해 Unit이 멈춘 상태
        Lot,        // Lot이 변경된 시점
        Stop,       // Stop버튼으로 설비를 멈춘 경우
        Change,     // 자재/부자재 교체 Change
        Check,      // Down, 자재/부자재교체, 물동없음 외에 설비를 멈추어야 하는 상황  (CTQ, 셋팅 변경 등)
        Start,      // 착공 시점
        End,        // 완공 시점
        Lock,       // Interlock 시작된 시점
        Unlock,     // Interlock 종료된 시점
        Reset,      // 버튼을 누른 시점
        Red,        // 경광등이 Red로 바뀌는 시점
        Yellow,     // 경광등이 Yellow로 바뀌는 시점
        Green       // 경광등이 Green으로 바뀌는 시점
    }
    public enum LogUnitName
    {
        LD = 1,
        SHUTTLE,
        LASER,
        ULD,
        ALL
    }

    public enum LogPosIndex
    {
        None,
        Ready,
        Loading,
        Unloading,
        Up,
        Down,
        Vision,
        Marking,
    }
    public enum LogCylinderIndex
    {
        ShuttleAlignFwd,
        LDSeperateFwd,
        ULDTrayUp,
        PushBarDown
    }
    public enum LogStartEnd
    {
        None,
        Start = 1,
        End = 0
    }
    public enum LogCycleIndex
    {
        None,
        Start,
        Cycling,
        End
    }
    public class gLogStandard
    {
        static int nCycleIndex = 0;

        public static bool CreateLotMSSCLog(string sLotID)
        {
            try
            {
                LGLog log = LGLog.Instance;
                LGLogInfo info = new LGLogInfo
                {
                    TempLogPath = @"D:\EVMS\TempLog",
                    LotID = sLotID,
                    ProcessName = gSet.ProcessName,
                    LineID = gSet.LineID,
                    PcName = gSet.PCName,
                    ModelType = LGLogModelType.CM,
                    DelPeriod = 1
                };

                log.SetLogInfo(info);

                return true;
            }
            catch
            {
                return false;
            }
        }
        public static bool SaveMSSCLog(LogKeyType KeyType, int nUnitIndex, LogPosIndex PosIndex = LogPosIndex.None, LogStartEnd StartEnd = LogStartEnd.Start, 
            string sUnitName = "",
            LogCycleIndex CycleIndex = LogCycleIndex.None,
            string sNote = "")
        {
            try
            {
                if (!gUse.LogStandardization) return true;

                LGLog log = LGLog.Instance;

                string sKey = string.Empty;
                string sCycleIndex = ((int)CycleIndex).ToString();
                int nValue = StartEnd == LogStartEnd.Start ? 1 : 0;

                if (KeyType == LogKeyType.Motor_X)
                {
                    sKey = string.Format("X{0:D3}{1:D3}", (int)((LogUnitName)nUnitIndex), (int)PosIndex);
                    
                    sUnitName = ((LogUnitName)nUnitIndex).ToString();
                    
                    sNote = string.Format("{0} Move {1} Position {2}", (LogUnitName)nUnitIndex, PosIndex, StartEnd);
                }
                else if (KeyType == LogKeyType.Cylinder_X)
                {
                    sKey = string.Format("X000{0:D3}", nUnitIndex);


                    if (nUnitIndex == (int)LogCylinderIndex.ShuttleAlignFwd) sUnitName = LogUnitName.SHUTTLE.ToString();
                    else if (nUnitIndex == (int)LogCylinderIndex.PushBarDown) sUnitName = LogUnitName.LASER.ToString();
                    else if (nUnitIndex == (int)LogCylinderIndex.LDSeperateFwd) sUnitName = LogUnitName.LD.ToString();
                    else if (nUnitIndex == (int)LogCylinderIndex.ULDTrayUp) sUnitName = LogUnitName.ULD.ToString();
                    else return false;

                    nValue = gIO.GetOutPort(nUnitIndex) ? 1 : 0;

                    string[] sTemp = gMC.OutputName[nUnitIndex].Split('-');
                    sNote = sTemp[1];
                }
                else if (KeyType == LogKeyType.Inspection_M)
                {
                    if (nUnitIndex == (int)eCam.Marking) sUnitName = LogUnitName.LASER.ToString();

                    sKey = string.Format("M000{0:D3}", nUnitIndex);

                    sNote = string.Format("{0} {1} Inspection", (eCam)nUnitIndex, sNote);
                }
                else if (KeyType == LogKeyType.MeasureValue_W
                    || KeyType == LogKeyType.Wait_B
                    || KeyType == LogKeyType.TackTime_Y
                    || KeyType == LogKeyType.Vacuum_F
                    || KeyType == LogKeyType.LaserEmission_L)
                {
                    if (nUnitIndex == (int)eCam.Marking) sUnitName = LogUnitName.LASER.ToString();

                    if (KeyType == LogKeyType.MeasureValue_W) sKey = string.Format("W000{0:D3}", nUnitIndex);
                    if (KeyType == LogKeyType.Wait_B) sKey = string.Format("B000{0:D3}", nUnitIndex);
                    if (KeyType == LogKeyType.TackTime_Y) sKey = string.Format("Y000{0:D3}", nUnitIndex);
                    if (KeyType == LogKeyType.Vacuum_F) sKey = string.Format("F000{0:D3}", nUnitIndex);
                    if (KeyType == LogKeyType.LaserEmission_L) sKey = string.Format("L000{0:D3}", nUnitIndex);
                }


                if (KeyType == LogKeyType.Motor_X 
                    || KeyType == LogKeyType.Inspection_M
                    || KeyType == LogKeyType.Wait_B
                    || KeyType == LogKeyType.TackTime_Y
                    || KeyType == LogKeyType.LaserEmission_L)
                { 
                    if (sUnitName == LogUnitName.LASER.ToString())
                    {
                        if (CycleIndex == LogCycleIndex.Start)
                        {
                            nCycleIndex = 1;
                            sCycleIndex = nCycleIndex.ToString();
                        }
                        else if (CycleIndex == LogCycleIndex.End)
                        {
                            nCycleIndex++;
                            sCycleIndex = nCycleIndex.ToString();
                            nCycleIndex = 0;
                        }
                        else
                        {
                            nCycleIndex++;
                            sCycleIndex = nCycleIndex.ToString();
                        }
                    }
                }
                return log.WriteMCSCLog(sKey, nValue, sUnitName, sCycleIndex, sNote);
            }
            catch
            {
                return false;
            }
        }

        public static bool SaveEfficiencyLog(LogEfficiencyType Type, LogUnitName UnitName, int nIndex, string sComment)
        {
            try
            {
                if (!gUse.LogStandardization) return true;

                LGLog log = LGLog.Instance;

                return log.WriteEfficiencyLog(string.Format("{0}-{1}-{2}", Type, UnitName, nIndex), sComment);
            }
            catch
            {
                return false;
            }
        }
    }
}

#region LogStandardization
namespace LogStandardization
{
    /// <summary>
    /// LG로그 타입
    /// </summary>
    internal enum LGLogType
    {
        None = -1,
        begin,
        MCSC = begin,
        Efficiency,
        End,
        All = End,
        Max = End
    }

    /// <summary>
    /// LG로그 모델 타입
    /// </summary>
    internal enum LGLogModelType { None, CM, LM, TM }

    /// <summary>
    /// 로그 정보를 설정하기 위한 구조체입니다.
    /// 설정을 하지 않을 값은 기본값으로 둡니다.
    /// </summary>
    internal struct LGLogInfo
    {
        /// <summary>
        /// 삭제일 (사용할 경우 1 이상), 10을 넘길 시 10일이 지난 로그는 삭제됨 
        /// </summary>
        public int? DelPeriod { get; set; }
        /// <summary>
        /// LG로그 경로에 올라가기 전 임시로 저장되는 로그 경로입니다.
        /// </summary>
        public string TempLogPath { get; set; }
        /// <summary>
        /// 랏 아이디
        /// </summary>
        public string LotID { get; set; }
        /// <summary>
        /// 공정명
        /// </summary>
        public string ProcessName { get; set; }
        /// <summary>
        /// 호기번호
        /// </summary>
        public int? LineID { get; set; }
        /// <summary>
        /// PC 이름
        /// </summary>
        public string PcName { get; set; }
        /// <summary>
        /// 모델 타입
        /// </summary>
        public LGLogModelType ModelType { get; set; }
    }

    /// <summary>
    /// 텍스트 파일에 로그를 씁니다.
    /// LG로그 규격에 맞는 로그 클래스 입니다.
    /// 자세한 LG로그 규격은 메뉴얼 참고
    /// Singleton 패턴 적용
    /// </summary>
    internal sealed class LGLog : IDisposable
    {
        #region Singleton 관련
        private static LGLog _instance = null;

        /// <summary>
        /// 싱글톤 객체를 반환 합니다.
        /// </summary>
        public static LGLog Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new LGLog();
                return _instance;
            }
        }
        #endregion

        private readonly bool[] _ready = new bool[(int)LGLogType.Max] { false, false };
        private readonly List<Exception> _exceptions = new List<Exception>();
        private DateTime _toDay = DateTime.Today;

        private bool _threadLife = true;
        private readonly Thread _workingThread = null;
        private readonly AutoResetEvent _autoEvent = new AutoResetEvent(false);

        private LGLogInfo _info;
        private readonly string _pathLGLog = "D:\\EVMS\\TP\\LOGL\\"; // LG 로그 경로 규격.
        private readonly string[] _dir = new string[(int)LGLogType.Max] { string.Empty, string.Empty };
        private readonly string[] _file = new string[(int)LGLogType.Max] { string.Empty, string.Empty };
        private readonly int[] _fileIdx = new int[(int)LGLogType.Max] { 0, 0 };
        private readonly StreamWriter[] _log = new StreamWriter[(int)LGLogType.Max] { null, null };

        private readonly object _sLock = new object();
        private readonly List<Queue<string>> _queueLog = new List<Queue<string>>();

        private LGLog()
        {
            try
            {
                _toDay = DateTime.Today;

                _info.TempLogPath = Directory.GetCurrentDirectory();
                _info.DelPeriod = 0;
                _info.LotID = "Empty";
                _info.ProcessName = "Empty";
                _info.LineID = 0;
                _info.PcName = "Empty";
                _info.ModelType = LGLogModelType.None;

                for (int i = (int)LGLogType.begin; i < (int)LGLogType.End; i++)
                    _fileIdx[i] = CheckFileIndex((LGLogType)i, true);

                _queueLog.Clear();
                _queueLog.Add(new Queue<string>());
                _queueLog.Add(new Queue<string>());

                _threadLife = true;
                _workingThread = new Thread(WorkingThread);
                _workingThread.Start(this);
            }
            catch
            {

            }

        }

        public void Dispose()
        {
            try
            {
                if (_instance == null)
                    return;

                for (int i = (int)LGLogType.begin; i < (int)LGLogType.End; i++)
                    _ready[i] = false;

                _threadLife = false;
                _autoEvent.Set();
                if (_workingThread.IsAlive == true)
                    _workingThread.Join();

                CloseFile(LGLogType.All);
                _instance = null;
            }
            catch
            {

            }
        }

        /// <summary>
        /// 로그 객체를 초기화 합니다.
        /// D 드라이브 존재해야합니다.
        /// LG로그 경로(규격) - D:\EVMS\TP\LOGL
        /// </summary>
        /// <param name="info"> 설정할 정보를 넘깁니다.  </param>        
        public void SetLogInfo(LGLogInfo info)
        {
            try
            {
                if (_instance == null)
                    throw new NullReferenceException("개체 참조가 개체의 인스턴스로 설정되지 않았습니다.");

                if (info.DelPeriod != null) // 삭제 기간
                {
                    _info.DelPeriod = info.DelPeriod;
                    DelLogFile();
                }

                bool fileRenew = false;
                if (info.TempLogPath != null)
                { // 경로
                    if (_info.TempLogPath != info.TempLogPath)
                    {
                        if (info.TempLogPath.Substring(info.TempLogPath.Length - 2, 2) != "p\\")
                            info.TempLogPath += "\\";
                        _info.TempLogPath = info.TempLogPath;

                        CreateDir();
                        fileRenew = true;
                    }
                }

                if (info.LotID != null)
                { // 랏 아이디
                    if (_info.LotID != info.LotID)
                    {
                        _info.LotID = info.LotID;
                        fileRenew = true;
                    }
                }

                if (info.ProcessName != null)
                { // 공정명
                    if (_info.ProcessName != info.ProcessName)
                    {
                        _info.ProcessName = info.ProcessName;
                        fileRenew = true;
                    }
                }

                if (info.LineID != null)
                { // 호기번호
                    if (_info.LineID != info.LineID)
                    {
                        _info.LineID = info.LineID;
                        fileRenew = true;
                    }
                }

                if (info.PcName != null)
                { // PC이름
                    if (_info.PcName != info.PcName)
                    {
                        _info.PcName = info.PcName;
                        fileRenew = true;
                    }
                }

                if (info.ModelType != LGLogModelType.None)
                { // 모델 타입
                    if (_info.ModelType != info.ModelType)
                    {
                        _info.ModelType = info.ModelType;
                        fileRenew = true;
                    }
                }

                if (fileRenew == true)
                {
                    bool[] keep = _ready.ToArray();
                    for (int i = (int)LGLogType.begin; i < (int)LGLogType.End; i++)
                    {
                        CloseFile((LGLogType)i);
                        if (keep[i] == true)
                        { // 최초 실행이 아닌 경우.
                            _fileIdx[i]++;
                            CheckFileIndex((LGLogType)i, false, _fileIdx[i]);
                            MoveFile((LGLogType)i);
                        }
                        CreateFile((LGLogType)i);
                    }
                }
            }
            catch
            {

            }
        }

        /// <summary>
        /// 로그 작업자 쓰레드에 예외가 존재하는지 확인합니다.
        /// 존재하는 예외를 반환해주고 존재하는 예외는 리셋됩니다.
        /// </summary>
        /// <param name="err"> 예외목록 </param>
        /// <returns> 예외가 존해자면 TRUE </returns>
        public bool GetThreadErrAndReset(out List<Exception> err)
        {
            try
            {
                if (_exceptions.Count > 0)
                {
                    err = _exceptions.ToList();
                    _exceptions.Clear();
                    return true;
                }
                err = null;
                return false;
            }
            catch
            {
                err = null;
                return false;
            }
        }

        /// <summary>
        /// 로그를 씁니다. 
        /// </summary>
        /// <param name="note"> 로그 메시지 </param>
        /// <returns> 파일을 교체하는 중이거나, 객체가 죽은 경우 false </returns>
        public bool WriteMCSCLog(string sKey, int nValue, string sUnitName, string sCycleIndex, string note)
        {
            try
            {
                if (_ready[(int)LGLogType.MCSC] == false)
                    return false;

                StringBuilder logFormat = new StringBuilder();

                logFormat.Append(DateTime.Now.ToString("yyyyMMddHHmmss.fff,"));
                logFormat.Append(string.Format("[CH_DV]{0}[1],", sKey));
                logFormat.Append(string.Format("{0},", nValue));
                logFormat.Append(string.Format("{0},", sUnitName));
                logFormat.Append(string.Format("{0},", sCycleIndex));
                logFormat.Append(string.Format("{0},", note));

                lock (_sLock)
                    _queueLog[(int)LGLogType.MCSC].Enqueue(logFormat.ToString());

                _autoEvent.Set();
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool WriteEfficiencyLog(string sCode, string comment)
        {
            try
            {
                if (_ready[(int)LGLogType.Efficiency] == false)
                    return false;

                StringBuilder logFormat = new StringBuilder();
                logFormat.Append(DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss.fff,"));
                logFormat.Append(sCode + ",");
                logFormat.Append(comment);

                lock (_sLock)
                    _queueLog[(int)LGLogType.Efficiency].Enqueue(logFormat.ToString());

                _autoEvent.Set();
                return true;
            }
            catch
            {
                return false;
            }
        }
        /// <summary>
        /// 규격에 맞는 폴더 경로 생성
        /// </summary>
        private void CreateDir()
        {
            try
            {
                _dir[(int)LGLogType.MCSC] = string.Format($"{_info.TempLogPath}MCSC\\");
                _dir[(int)LGLogType.Efficiency] = string.Format($"{_info.TempLogPath}Efficiency\\");

                DirectoryInfo dir = new DirectoryInfo(_pathLGLog);
                if (dir.Exists == false)
                    dir.Create();
                for (int i = (int)LGLogType.begin; i < (int)LGLogType.End; i++)
                {
                    dir = new DirectoryInfo(_dir[i]);
                    if (dir.Exists == false)
                        dir.Create();
                }
            }
            catch
            {

            }
        }

        /// <summary>
        /// 규격에 맞는 파일명으로 파일 생성 및 오픈
        /// 파일명 MCSC -> LotID_YYYYMMDDHH_공정명_Normal_#호기번호_PC이름_모델명_순번.csv
        /// 파일명 Efficiency -> LotID_YYYYMMDDHH_공정명_Efficiency_#호기번호_PC이름_모델명_순번.csv
        /// </summary>
        /// <param name="type"> 로그 타입 </param>
        private void CreateFile(LGLogType type)
        {
            try
            {
                string modelName = _info.LotID.Substring(3, 5);
                if (_info.ModelType == LGLogModelType.CM)
                    modelName = _info.LotID.Substring(2, 5);

                if (type == LGLogType.MCSC || type == LGLogType.All)
                    _file[(int)LGLogType.MCSC] = string.Format($"{_info.LotID}_{DateTime.Now.ToString("yyyyMMddHH")}_{_info.ProcessName}_Normal_#{_info.LineID.GetValueOrDefault():D4}_{_info.PcName}_{modelName}_{_fileIdx[(int)LGLogType.MCSC]:D4}.csv");
                if (type == LGLogType.Efficiency || type == LGLogType.All)
                    _file[(int)LGLogType.Efficiency] = string.Format($"{_info.LotID}_{DateTime.Now.ToString("yyyyMMddHH")}_{_info.ProcessName}_Efficiency_#{_info.LineID.GetValueOrDefault():D4}_{_info.PcName}_{modelName}_{_fileIdx[(int)LGLogType.Efficiency]:D4}.csv");

                for (int i = (int)LGLogType.begin; i < (int)LGLogType.End; i++)
                {
                    if (i == (int)type || type == LGLogType.All)
                    {
                        _log[i] = new StreamWriter(new FileStream(_dir[i] + _file[i], FileMode.OpenOrCreate, FileAccess.Write, FileShare.ReadWrite));
                        _log[i].Close();
                        _ready[i] = true;
                    }
                }
            }
            catch
            {

            }
        }

        /// <summary>
        /// 파일을 닫습니다.
        /// </summary>
        /// <param name="type"> 로그 타입 </param>
        private void CloseFile(LGLogType type)
        {
            for (int i = (int)LGLogType.begin; i < (int)LGLogType.End; i++)
            {
                if (i == (int)type || type == LGLogType.All)
                {
                    if (_log[i] != null)
                    {
                        try
                        {
                            _ready[i] = false;
                            while (_queueLog[i].Count != 0)
                            { // 로그가 남아 있는 경우 비워 준다.
                                _autoEvent.Set();
                                Thread.Sleep(10);
                            }
                            _log[i].Flush();
                            _log[i].Close();
                        }
                        catch
                        {

                        }
                    }
                }
            }
        }

        /// <summary>
        /// 현재 파일의 순번을 체크하여 반환
        /// 레지스터리에 접근합니다.
        /// </summary>
        /// <param name="type"> 로그 타입 </param>
        /// <param name="isLoad"> 불러오기 true, 저장하기 false </param>
        /// <param name="saveVal"> 저장할 경우 저장할 순번 </param>
        /// <returns> 순번, 파악을 못한 경우 -1 반환 </returns>
        private int CheckFileIndex(LGLogType type, bool isLoad, int saveIdx = 0)
        {
            try
            {
                if (type == LGLogType.None || type == LGLogType.All)
                    return -1;

                RegistryKey rKey = Registry.CurrentUser.OpenSubKey("SOFTWARE").OpenSubKey("LG Log Info", true);
                if (rKey == null)
                { // 존재하지 않는 경우.
                    rKey = Registry.CurrentUser.CreateSubKey("SOFTWARE").CreateSubKey("LG Log Info");
                    if (rKey == null)
                        return -1;
                }

                if (rKey.GetValue("Date") == null)
                    rKey.SetValue("Date", "0");
                if (rKey.GetValue("MCSCIndex") == null)
                    rKey.SetValue("MCSCIndex", "0");
                if (rKey.GetValue("EfficiencyIndex") == null)
                    rKey.SetValue("EfficiencyIndex", "0");

                int rst;
                if (isLoad == true)
                { // 불러오기인 경우
                    string date = DateTime.Today.ToString("yyMMdd");
                    string val = rKey.GetValue("Date").ToString();
                    if (val != date)
                    { // 날짜가 다른 경우.
                        rKey.SetValue("Date", date);
                        rKey.SetValue("MCSCIndex", "0");
                        rKey.SetValue("EfficiencyIndex", "0");
                        rst = 0;
                    }
                    else
                    {
                        if (type == LGLogType.MCSC)
                            rst = int.Parse(rKey.GetValue("MCSCIndex").ToString());
                        else
                            rst = int.Parse(rKey.GetValue("EfficiencyIndex").ToString());
                    }
                }
                else
                { // 저장인 경우
                    if (type == LGLogType.MCSC)
                        rKey.SetValue("MCSCIndex", saveIdx);
                    else
                        rKey.SetValue("EfficiencyIndex", saveIdx);
                    rst = saveIdx;
                }
                return rst;
            }
            catch
            {
                return -1;
            }
        }

        /// <summary>
        /// 로그 파일을 이동합니다.
        /// </summary>
        /// <param name="type"> 타입 </param>
        private void MoveFile(LGLogType type)
        {
            try
            {
                for (int i = (int)LGLogType.begin; i < (int)LGLogType.End; i++)
                {
                    if (i == (int)type || type == LGLogType.All)
                        File.Move(_dir[i] + _file[i], _pathLGLog + _file[i]);
                }
            }
            catch
            {

            }
        }

        /// <summary>
        /// 설정된 저장기간이 지난 경우 로그 파일을 지운다.
        /// </summary>
        private void DelLogFile()
        {
            try
            {
                if (_info.DelPeriod <= 0)
                    return;

                DirectoryInfo di = new DirectoryInfo(_pathLGLog);
                if (di.Exists == true)
                {
                    foreach (FileInfo fileItem in di.GetFiles())
                    {
                        try
                        {
                            string[] temp = fileItem.Name.Split('_');           // 언더바 단위로 끈는다 (로그규격)
                            int date = int.Parse(temp[1].Substring(0, 8));      // 첫번째 인덱스가 날짜, 앞 8자리가 일까지 (로그규격)
                            int today = int.Parse(_toDay.ToString("yyyyMMdd"));

                            if (_info.DelPeriod <= today - date)
                                fileItem.Delete();
                        }
                        catch (Exception) { /* 예외 무시 */ }
                    }
                }
            }
            catch
            {

            }
        }

        /// <summary>
        /// 파일을 교체 해야하는지 확인합니다.
        /// </summary>
        private void AutoFileReplacement()
        {
            try
            {
                LGLogType type = LGLogType.None;

                FileInfo fileInfo = new FileInfo(_dir[(int)LGLogType.MCSC] + _file[(int)LGLogType.MCSC]);
                double mb = fileInfo.Length / 1048576.0;
                if (mb > 1.0)
                { // 1MB가 넘은 경우.
                    _fileIdx[(int)LGLogType.MCSC]++;
                    type = LGLogType.MCSC;
                }

                fileInfo = new FileInfo(_dir[(int)LGLogType.Efficiency] + _file[(int)LGLogType.Efficiency]);
                mb = fileInfo.Length / 1048576.0;
                if (mb > 1.0)
                {
                    _fileIdx[(int)LGLogType.Efficiency]++;
                    if (type == LGLogType.MCSC)
                        type = LGLogType.All;
                    else
                        type = LGLogType.Efficiency;
                }

                if (_toDay != DateTime.Today)
                { // 날짜가 변경된 경우.
                    _toDay = DateTime.Today;
                    DelLogFile();

                    _fileIdx[(int)LGLogType.MCSC] = 0;
                    _fileIdx[(int)LGLogType.Efficiency] = 0;
                    type = LGLogType.All;
                }
                if (type == LGLogType.MCSC || type == LGLogType.All)
                    CheckFileIndex(LGLogType.MCSC, false, _fileIdx[(int)LGLogType.MCSC]);
                if (type == LGLogType.Efficiency || type == LGLogType.All)
                    CheckFileIndex(LGLogType.Efficiency, false, _fileIdx[(int)LGLogType.Efficiency]);
                if (type != LGLogType.None)
                {
                    CloseFile(type);
                    MoveFile(type);
                    CreateFile(type);
                }
            }
            catch (Exception e)
            {
                _exceptions.Add(e);
            }
        }

        /// <summary>
        /// 작업자 쓰레드
        /// </summary>
        /// <param name="obj"> 호출한 객체 </param>
        private static void WorkingThread(object obj)
        {
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();

            LGLog me = (LGLog)obj;
            while (me._threadLife == true)
            {
                try
                {
                    me._autoEvent.WaitOne();

                    if (stopwatch.ElapsedMilliseconds > 10000)
                    {
                        me.AutoFileReplacement(); ;
                        stopwatch.Restart();
                    }

                    while (true)
                    {
                        lock (me._sLock)
                        {
                            if (me._queueLog[(int)LGLogType.MCSC].Count != 0)
                            {
                                me._log[(int)LGLogType.MCSC] = File.AppendText(me._dir[(int)LGLogType.MCSC] + me._file[(int)LGLogType.MCSC]);

                                me._log[(int)LGLogType.MCSC].WriteLine(me._queueLog[(int)LGLogType.MCSC].Dequeue());
                                me._log[(int)LGLogType.MCSC].Close();
                            }
                            if (me._queueLog[(int)LGLogType.Efficiency].Count != 0)
                            {
                                me._log[(int)LGLogType.Efficiency] = File.AppendText(me._dir[(int)LGLogType.Efficiency] + me._file[(int)LGLogType.Efficiency]);

                                me._log[(int)LGLogType.Efficiency].WriteLine(me._queueLog[(int)LGLogType.Efficiency].Dequeue());
                                me._log[(int)LGLogType.Efficiency].Close();
                            }
                        }
                        Thread.Sleep(1);
                    }
                }
                catch (Exception e)
                {
                    me._exceptions.Add(e);
                }
                Thread.Sleep(1);
            }
            stopwatch.Stop();
        }
    }
}
#endregion

