using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Xml.Serialization;

namespace Macro
{
    public struct AreaIndex
    {
        public float x1;
        public float x2;
        public float y1;
        public float y2;
        public int Index;
        public int Row;
        public int Col;
        public string Text;
    }
    public struct XY
    {
        public double X;
        public double Y;
    }
    public struct XYBY
    {
        public double X;
        public double Y;
        public double BY;
    }
    public struct XYH
    {
        public double X;
        public double Y;
        public double H;
    }
    public struct XYT
    {
        public double X;
        public double Y;
        public double T;
    }
    public struct XYZ
    {
        public double Y;
        public double X;
        public double Z;
    }
    public struct XYZT
    {
        public double Y;
        public double X;
        public double Z;
        public double T;
    }
    public struct WH
    {
        public int Width;
        public int Height;
    }
    public struct XYWH
    {
        public double Y;
        public double X;
        public double W;
        public double H;
    }
    public struct Area
    {
        public long X;
        public long Y;
        public long Width;
        public long Height;
        public long CX;
        public long CY;
    }

    public struct MBOM
    {
        public bool Use;
        public string ConfigCode;
        public string ConfigName;
        public string[] LENSID;
        public string[] VCMID;
        public string[] FILTERID;
        public string[] FLEXID;
        public string[] STIFFENERID;

        public MBOM(bool dummy = false)
        {
            Use = false;
            ConfigCode = string.Empty;
            ConfigName = string.Empty;
            LENSID = new string[2];
            VCMID = new string[2];
            FILTERID = new string[2];
            FLEXID = new string[2];
            STIFFENERID = new string[2];
        }
    }

    public enum CurrModeID
    {
        ID_LOADING = -1,
        ID_MANUAL = 0,
        ID_ORIGIN,
        ID_AUTO,
        ID_TEST,
        ID_SEMIORIGIN,
        ID_ERROR,
        ID_LOTEND
    }
    public enum ePos
    {
        InCV = 0,
        OutCV,
        Count
    }
    public enum eDir
    {
        None = -1,
        Rear = 0,
        Front,
        Count,
        All = 2
    }
    public enum WindowID
    { ID_MAIN, ID_CONFIG, ID_TEACHING, ID_HISTORY, ID_ERROR, ID_IO, ID_CAMERA, ID_OPREATOR };

    public enum SendMsg
    {
        ErrorMsg,
        MsgBox,
        MainList,
        ViewStrip,
        UpdateDisplay,
        BringToFront,
        IniProgress,
        ResultDisplay,
        UpdateCycleTime,
        FrameFormMove,
        ServerMsg,
        LotStart,
        HandBarcode,
        UpdateMarkResult,
        ShowTransmissionMessage
    }

    public enum eLanguage
    {
        Korean = 0,
        English = 1
    }

    public enum BtnType
    {
        OkOnly = 0,
        YesNo = 1,
        YesNoOption = 2
    }

    public enum TitleType
    {
        MsgCaution = 0,
        MsgInfo = 1,
        MsgChoice = 2,
        MsgConfirm = 3
    }

    public enum FormType
    {
        Normal = 0,
        Modal = 1
    }
    public enum MainListMode
    {
        SystemMsg = 0,
        ErrMsg = 1,
        EventMsg = 2,
    }
    public enum ServerMsgType
    {
        NONE = 0,
        TerminalMsg,
        PP_SELECT,
        PP_UPLOAD_CONFIRM,
        LOT_ID_FAIL,
        ABORT,
        STOP,
        TRAY_CANCEL
    }
    public enum DateInterval
    {
        Day = 0,
        DayOfYear,
        Hour,
        Minute,
        Month,
        Quarter,
        Second,
        Weekday,
        WeekOfYear,
        Year
    }
    public enum ViewStripMode
    {
        All = 0,
        Stage = 1,

    }
    public enum PocketDir
    {
        /// <summary> Left Top 시작 X 방향 증가 </summary>
        LeftTopX = 0,
        /// <summary> Left Top 시작 X 방향 지그 재그 </summary>
        LeftTopXZigZag,
        /// <summary> Right Top 시작 X 방향 증가 </summary>
        RightTopX,
        /// <summary> Right Top 시작 X 방향 지그 재그 </summary>
        RightTopXZigZag,
        /// <summary> Left Bottom 시작 X 방향 증가 </summary>
        LeftBottomX,
        /// <summary> Left Bottom 시작 X 방향 지그 재그 </summary>
        LeftBottomXZigZag,
        /// <summary> Right Bottom 시작 X 방향 증가 </summary>
        RightBottomX,
        /// <summary> Right Bottom 시작 X 방향 지그 재그 </summary>
        RightBottomXZigZag,
        /// <summary> Left Top 시작 Y 방향 증가 </summary>
        LeftTopY,
        /// <summary> Left Top 시작 Y 방향 지그 재그 </summary>
        LeftTopYZigZag,
        /// <summary> Right Top 시작 Y 방향 증가 </summary>
        RightTopY,
        /// <summary> Right Top 시작 Y 방향 지그 재그 </summary>
        RightTopYZigZag,
        /// <summary> Left Bottom 시작 Y 방향 증가 </summary>
        LeftBottomY,
        /// <summary> Left Bottom 시작 Y 방향 지그 재그 </summary>
        LeftBottomYZigZag,
        /// <summary> Right Bottom 시작 Y 방향 증가 </summary>
        RightBottomY,
        /// <summary> Right Bottom 시작 Y 방향 지그 재그 </summary>
        RightBottomYZigZag,
    }
    public enum eSequencePart { LD, LASER, ULD, CYCLE_TIME };
    public enum eParameterType { Model = 0, Machine = 1 };

    public struct SYSTEMTIME
    {
        public ushort wYear;
        public ushort wMonth;
        public ushort wDayOfWeek;
        public ushort wDay;
        public ushort wHour;
        public ushort wMinute;
        public ushort wSecond;
        public ushort wMilliseconds;
    }
    public class gMC
    {
        public static bool Exit;
        public static bool IniRun;

        public static CurrModeID CurrMode;
        public static WindowID Window;
        public static eLanguage Language;
        public static bool Blink;
        public static bool BoardFail = true;
        public static bool ErrType;
        public static bool HomeFinish;
        public static bool IgnoreBuzzer;

        public static int ErrorCode;
        public static int WorkLevel;

        public static bool FormLeft = true;
        public static int AppWidth = 1280;
        public static int AppHeight = 1024;

        public static string LastDevice;
        public static string EngineerPassword;
        public static string AdminPassword;
        public static string LotRunTime;
        public static string LotStopTime;
        public static string LotErrorTime;
        public static string LotUPH;
        public static string LotUPH_RT;
        public static DateTime ProductStart;
        public static DateTime ErrorStart;
        public static DateTime IdleStart;
        public static bool IdleReported;
        public static bool IdleSelected;
        public static bool IdleTimeChecked;

        public static string[] ErrorName = new string[500];
        public static string[] ErrorName_Eng = new string[500];
        public static int[] ErrorLevel = new int[500];

        public static string[] InputName = new string[500];
        public static string[] OutputName = new string[500];

        public static int IdleReasonCodeNo = 0;
        public static string[] IdleReasonCode = new string[20];
        public static string[] IdleReasonCodeName = new string[20];
        public static string[] IdleReasonCodeName_Eng = new string[20];

        public static string LotID;
        public static string OPID;
        public static string EQPName;
        public static string EQPID;
        public static string Version;
        public static long QtyTrayIn;
        public static long QtyTrayOut;
        public static long QtyNG;
        public static long QtyIn;
        public static long QtyOut;
        /// <summary>
        /// 0 = Loader <br/>
        /// 1 = Shuttle, Top Cam <br/>
        /// 2 = Laser <br/>
        /// 3 = Unloader <br/>
        /// </summary>
        public static bool[] Home = new bool[30];
        public static bool[] AxisHome = new bool[20];
        public static OleDbConnection adoConn = new OleDbConnection();
        public static LaserControl Laser;
        public static HandBarcode HandBarcode;
        public static InlineNeck InlineNeck;
        public static Stopwatch LASDoorOpenTime = new Stopwatch();
        public static LotInfo Lot = new LotInfo();
        public static List<CompletedLotInfo> CompletedLot = new List<CompletedLotInfo>();

    }
    public class gMsg
    {
        public static bool FormLoad;
        public static string Title;
        public static string Msg;
        public static string Btn_Name1;
        public static string Btn_Name2;
        public static string Btn_Name3;
        public static int MsgMode;
        public static int BtnMode;
        public static bool MsgOk;
        public static bool MsgCancle;
        public static bool MsgOption;
        public static bool MsgRedColor;
        public static FormType FormType;
    }
    public class gServerMsg
    {
        public static bool FormLoad;
        public static string Title;
        public static string Msg;
        public static string Btn_Name1;
        public static string Btn_Name2;
        public static string Btn_Name3;
        public static ServerMsgType MsgType;
        public static int BtnMode;
        public static bool MsgOk;
        public static bool MsgCancle;
        public static bool MsgOption;
        public static FormType FormType;
    }
    public class AXIS
    {
        public const int CARDNO = 0;

        public const int SHUTTLE_X = 0;
        public const int LASER_Y = 1;
        public const int TOPCAM_Y = 2;
        public const int LD_TRAY_Z = 3;

    }

    public class gPos
    {
        public static double LDTrayZUp;
        public static double LDTrayZSeperate;
        public static double LDTrayZShuttle;
        public static double LDTrayZDown;

        public static double ShuttleXLD;
        public static double ShuttleXTrayID;
        public static double ShuttleXTopCam;
        public static double ShuttleXMarking;
        public static double ShuttleXULD;

        public static double LaserYTrayID;
        public static double LaserYMarking;

        public static double TopCamYFirst;
    }
    public class gVel
    {
        public static double LDTrayZUp;
        public static double LDTrayZSeperate;
        public static double LDTrayZShuttle;
        public static double LDTrayZDown;

        public static double ShuttleXLD;
        public static double ShuttleXTrayID;
        public static double ShuttleXTopCam;
        public static double ShuttleXMarking;
        public static double ShuttleXULD;

        public static double LaserYTrayID;
        public static double LaserYMarking;

        public static double TopCamYFirst;
    }
    public class gAcl
    {
        public static double LDTrayZUp;
        public static double LDTrayZSeperate;
        public static double LDTrayZShuttle;
        public static double LDTrayZDown;

        public static double ShuttleXLD;
        public static double ShuttleXTrayID;
        public static double ShuttleXTopCam;
        public static double ShuttleXMarking;
        public static double ShuttleXULD;

        public static double LaserYTrayID;
        public static double LaserYMarking;

        public static double TopCamYFirst;
    }

    public enum eCam
    {
        Marking,
        Top,
        Count
    }
    public enum eLight
    {
        MarkingTop,
        MarkingBottom,
        Top,
        Count
    }
    public enum eInspType { Align = 0, Top = 0, Decode, TrayID, Count }
    public enum eOriginDir { LeftTop = 0, RightTop, LeftBottom, RightBottom };
    public struct CameraInfo
    {
        public eCameraType CameraType;
        public string Serial;
        public int OffsetX;
        public int OffsetY;
        public int Width;
        public int Height;
        public double ResolutionX;
        public double ResolutionY;
        /// <summary>
        ///RotateNoneFlipNone = 0,
        ///Rotate180FlipXY = 0,
        ///Rotate90FlipNone = 1,
        ///Rotate270FlipXY = 1,
        ///Rotate180FlipNone = 2,
        ///RotateNoneFlipXY = 2,
        ///Rotate270FlipNone = 3,
        ///Rotate90FlipXY = 3,
        ///RotateNoneFlipX = 4,
        ///Rotate180FlipY = 4,
        ///Rotate90FlipX = 5,
        ///Rotate270FlipY = 5,
        ///Rotate180FlipX = 6,
        ///RotateNoneFlipY = 6,
        ///Rotate270FlipX = 7,
        ///Rotate90FlipY = 7
        /// </summary>
        public int Flip;
    }

    public struct VisionTeachInfo
    {
        public double Score;
        public XYT Spec;
        public XYT[] OriginPos;
        public RectangleF[] Match_SearchROI;
        public RectangleF[] Match_ModelROI;
        public RectangleF Decode_SearchROI;
        public RectangleF Decode_MasterROI;
        public RectangleF Model_CropROI;
        public RectangleF TrayID_SearchROI;
        public XYT MasterROISpec;
        public XY LineOriginPos;
        public XYT LineSpec;
        public double LineCompareTSpec;
        public double IntersectPointDistSpec;
        public XYT Dimension;
        public double DimensionSpecT;
        public double DimensionSpecXLMin;
        public double DimensionSpecXLMax;
        public double DimensionSpecYTMin;
        public double DimensionSpecYTMax;
        public double DimensionSpecXRMin;
        public double DimensionSpecXRMax;
        public double DimensionSpecYBMin;
        public double DimensionSpecYBMax;
        public XY BarcodeSize;
        public double BarcodeSizeSpec;
        public XY DimensionResultOffset;
        public XY DimensionResultOffset2;
        public XY BarcodeSizeOffset;
        public XY DimensionLineLength;
        public EdgeLineParams[] EdgeLine;
        public BlobParams Blob;
        public double ExposureTime;
    }
    public struct EdgeLineParams
    {
        public RectangleF SearchROI;
        public int Threshold;
        public eEdgePolarity EdgePolarity;
        public eEdgeLineDir EdgeDir;
        public int IgnoreEdge;
        public int CaliperCount;
        public double X0Thresh;
    }
    public struct BlobParams
    {
        public RectangleF SearchROI;
        public eBlobPolarity Polarity;
        public int Threshold;
        public double Area_Min;
        public double Area_Max;
        public double OKArea_Min;
        public double OKArea_Max;
    }
    public enum eDataMatrixOrientation
    {
        Orientation0 = 0,    // 0도 (표준 방향, L 패턴이 왼쪽 하단)
        Orientation90 = 1,   // 90도 회전 (L 패턴이 왼쪽 상단)
        Orientation180 = 2,  // 180도 회전 (L 패턴이 오른쪽 상단)
        Orientation270 = 3   // 270도 회전 (L 패턴이 오른쪽 하단)
    }

    public class gVis
    {
        public const double DtoR = Math.PI / 180;
        public const double RtoD = 180 / Math.PI;
        public static CameraInfo[] CamInfo = new CameraInfo[(int)eCam.Count];
        public static CameraControl[] Cam = new CameraControl[(int)eCam.Count];
        public static VisionTeachInfo[] TeachInfo = new VisionTeachInfo[(int)eCam.Count];
        /// <summary>
        /// eLight, eInspType
        /// </summary>
        public static int[,] Light = new int[(int)eLight.Count, (int)eInspType.Count];
        /// <summary>
        /// eLight
        /// </summary>
        public static int[] Light_Ch = new int[(int)eLight.Count];
        public static LightController LightCtrl;

        public static bool UseRefMatching;
        public static bool UseRefMatching2;
        public static bool UseXY2LineResult;
        public static bool UseModuleExist;
        /// <summary>
        /// 0 = 사용 안함 <br />
        /// 1 = 1 LOT 1EA 검사 <br />
        /// 2 = 1 트레이 1EA 검사 <br />
        /// </summary>
        public static int UseMixing;
        public static bool UseMasterROI;
        public static bool Use4DirDimensionCalc;
        public static bool UseTrayBarcode;
        public static bool UseDisplayResult;
        public static eOriginDir OriginDir;
        static object lockUnitView = new object();
        public static Bitmap[] UnitView = new Bitmap[100];

        public static bool UseDataMatrixOrientation;
        public static eDataMatrixOrientation ExpectedDataMatrixOrientation = eDataMatrixOrientation.Orientation0;

        public static Bitmap GetTrayCropImage(int index)
        {
            if ((uint)index >= (uint)100) return null;

            lock (lockUnitView)
            {
                var src = UnitView[index];
                return src == null ? null : (Bitmap)src.Clone();
            }
        }
        public static void SetTrayCropImage(int index, Bitmap bitmap)
        {
            if ((uint)index >= (uint)100)
                return;

            Bitmap newCopy = null;
            if (bitmap != null)
                newCopy = (Bitmap)bitmap.Clone();

            lock (lockUnitView)
            {
                var old = UnitView[index];
                UnitView[index] = newCopy;
                old?.Dispose();
            }
        }
        public static void DeleteTrayCropImage()
        {
            lock (lockUnitView)
            {
                for (int i = 0; i < UnitView.Length; i++)
                {
                    UnitView[i]?.Dispose();
                    UnitView[i] = null;
                }
            }
        }
        public static double Get2PAngle(XY xyMarkResult1, XY xyMarkResult2, XY xyOriginPos1, XY xyOriginPos2)
        {
            double dDefaultAngle = Math.Atan((xyOriginPos2.Y - xyOriginPos1.Y) / (xyOriginPos2.X - xyOriginPos1.X)) * RtoD;
            double dAngle = Math.Atan((xyMarkResult2.Y - xyMarkResult1.Y) / (xyMarkResult2.X - xyMarkResult1.X)) * RtoD;

            return dAngle - dDefaultAngle;
        }

        public static XY GetAnglePos(double Angle, XY xyPre)
        {
            XY xyPos;

            try
            {
                double dRadian = Angle * DtoR;
                xyPos.X = xyPre.X * Math.Cos(dRadian) - xyPre.Y * Math.Sin(dRadian);
                xyPos.Y = xyPre.X * Math.Sin(dRadian) + xyPre.Y * Math.Cos(dRadian);
            }
            catch
            {
                xyPos.X = xyPre.X;
                xyPos.Y = xyPre.Y;
            }

            return xyPos;
        }
    }

    public class gLvl
    {
        public static int MainHistory;
        public static int MainSetUp;
        public static int MainTeach;
        public static int MainIO;
        public static int MainJob;
        public static int MainExit;

        public static int HistoryDel;
        public static int HistoryEtc;
        public static int ErrorEdit;
        public static int ErrorEtc;
        public static int IOTest;
        public static int IOEdit;
        public static int UserLvl;
        public static int UserEdit;
    }

    public struct LotInfo
    {
        public int QtyTotal;
        public int QtyIn;
        public int QtyMarking;
        public int QtyOut;
        public int QtyAlignNG;
        public int QtyNG;
        public int QtyTrayIn;
        public int QtyTrayOut;
        public string HandScan;
        public string LotID;
        public string RecipeID;
        public string ModelCode;
        public string CompanyCode;
        public string ConfigCode;
        public string ConfigName;
        public string EEEERCode;
        public string TrayID;
        public string Coordinate;
        public string LENSID;
        public string VCMID;
        public string FILTERID;
        public string FLEXID;
        public string STIFFENERID;

        public List<string> MarkingData;
        public List<TrayInfo> Tray;
        public bool Loaded;
        public bool LotStarted;
        public bool MixingComplete;
        public DateTime StartTime;
        public DateTime EndTime;

        public string InlineLotID;
        public int InlineQtyTray;
        public BundleStatus InlineBundleStatus;
        public bool InlineComplete;
    }
    public struct CompletedLotInfo
    {
        public int QtyTotal;
        public int QtyMarking;
        public int QtyNG;
        public string LotID;
        public string RecipeID;
        public string ModelCode;
        public string CompanyCode;
        public string ConfigCode;
        public string EEEERCode;
        public DateTime StartTime;
        public DateTime EndTime;
    }
    public class LotSaveInfo  // Lot 정보 파일 저장 용
    {
        public DateTime LastLotCompleteTime;
        public LotInfo Lot = new LotInfo();
    }
    public class CompletedLotSaveInfo  // CompletedLot 정보 파일 저장 용
    {
        public List<CompletedLotInfo> CompletedLot = new List<CompletedLotInfo>();
    }
    public struct UnitInfo
    {
        /// <summary>
        /// <para/>  0 = Empty               [White]
        /// <para/>  1 = 마킹 대기           [Green]
        /// <para/>  2 = 마킹 완료           [Lime]  
        /// <para/>  3 = 얼라인 NG           [Orange]  
        /// <para/>  4 = 치수   NG           [Red]  
        /// <para/>  5 = 레이저 NG           [Magenta] 
        /// <para/>  6 = 중복 마킹 NG        [cyan]  
        /// </summary>
        public int On;
        public string Barcode;
        public XYT Align;
        public XYT Dimension;
        public XYT Dimension2;
        public XY BarcodeSize;
        public XY MasterROI;
        public string LotID;
        public string TrayID;
        public int DeviceNo;
        public int PocketID;
        public DateTime StartTime;
        public DateTime EndTime;
    }
    public struct TrayInfo
    {
        /// <summary>
        /// <para/>  0 = Empty             [White]
        /// <para/>  1 = 작업 대기          [Green]
        /// <para/>  2 = 작업 완료          [Yellow]
        /// <para/>  3 = NG                [Red]
        /// </summary>
        public int On;
        public string TrayID;
        public string LotID;
        public UnitInfo[] Unit;
        public int TrayNo;
        /// <summary>
        /// <para/>  0 = Empty             [White]
        /// <para/>  1 = 작업 대기          [Green]
        /// <para/>  2 = 작업 완료          [Yellow]
        /// <para/>  3 = NG                [Red]
        /// </summary>
        public string Map;
        public DateTime StartTime;
        public bool TrayBCRComplete;
        public bool MixingComplete;
        public bool LastTray;
        public bool IsCoverTray;
    }
    public class Device  // 자재 정보 파일 저장 용
    {
        public TrayInfo Shuttle = new TrayInfo();

        public long QtyTrayIn;
        public long QtyTrayOut;
        public long QtyIn;
        public long QtyOut;
    }

    public class gSt  // 자재정보
    {
        public static TrayInfo Shuttle = new TrayInfo();
    }

    public class gTCPIP
    {
        public static string ServerAdd;
        public static string ServerPort;
        public static int ServerMode;

        public static string[] LaserAdd = new string[1];
        public static string[] LaserPort = new string[1];
        public static int[] LaserMode = new int[1];
        public static LaserType LaserType;
    }
    public class gSerial
    {
        public static string[] Light_Port = new string[1];
        public static int[] Light_Baudrate = new int[1];

        public static string HandBarcode_Port = "COM3";
        public static int HandBarcode_Baudrate = 9600;

        public static string InlineNeck_Port = "COM2";
        public static int InlineNeck_Baudrate = 192000;
    }
    public class gUse
    {
        public static bool MES;
        public static bool Door;
        public static bool SaveImage;
        public static bool SaveOriginImage;
        public static bool SaveNGImage;
        public static bool DryRun;
        public static bool LASImage;
        public static bool LASLog;
        public static bool LASDoorLog;
        public static bool PushBar;
        public static bool SensorShuttleTray;
        public static bool SensorPushBarBType;
        public static bool InlineMode;
        public static bool MarkedDataCheck;
        public static bool LogStandardization;
        public static bool NewLightController;
        public static bool CodeCompare;
        public static bool AutoRunLotIDCompare;
        public static bool IdleReason;
        public static bool IdleReasonCase_ErrorRun;
        public static bool IdleReasonCase_ErrorIdleRun;
        public static bool IdleReasonCase_IdleErrorRun;
        public static bool CheckCTQ;
        public static bool NeckInlineDataSend;
        public static bool ShowReceivePopup;
        public static bool RemoveCoverTray;
        public static bool MBOMCheck;
        /// <summary>
        /// New 설비 상태 보고
        /// </summary>
        public static bool EQPStateReportNew;
    }

    public class gSet
    {
        public static int Retry_Vision;
        public static int Retry_MES;
        public static int MarkedDataStorageCnt;
        public static string ProcessName;
        public static string PCName;
        public static string LineID;
        public static string LASStation;
        public static string LASSite;
    }

    public class gDelay
    {
        public static long MES;
        public static long Laser;
        public static long LaserMove;
        public static long ShuttleAlign;
        public static long CamMove;
        public static long AutoLvlDown;
        public static long PushBarDown;
        public static long DryRun_VisionAlign = 400;
        public static long DryRun_Marking = 500;
        public static long DryRun_VisionDecode = 300;

        public static long IdleReasonCase_ErrorRun;
        public static long IdleReasonCase_ErrorIdleRun;
        public static long IdleReasonCase_IdleErrorRun;
        public static long AutoEnableDoor;
        public static long NeckAck;
        public static long ModuleDetect;
        public static long NeckDataAck;
    }
    public class gManu
    {
        public static bool LDStop;
        public static bool TrayOut;
        public static bool Remaining;
        public static string RemainingMap;
        public static bool MarkingTest;
        public static bool LDTest;
        public static bool ULDTest;
        public static bool CycleStop;
        public static bool CTQCheck;
    }

    public class gDevice
    {
        public static double XSize;
        public static double YSize;
        public static double XTray;
        public static double XTrayPitch;
        public static double YTray;
        public static double YTrayPitch;
        public static double PitchMoveXVel;
        public static double PitchMoveYVel;
        public static string LaserRecipe;
        public static string ModelCode;
        public static string LaserTextSelect;
        public static string LaserBarcodeSelect;
        public static string EEEERCode;
        public static string ConfigCode;
        public static int LaserTextCnt;
        public static int LaserTextLength;
        public static int[] LaserTextRowLength = new int[3];
        public static XYT LaserOffset = new XYT();
        public static Color RecipeColor = Color.White;
        public static int EEEERCodeStartPos;
        public static int EEEERCodeLength;
        public static int CompanyCodeStartPos;
        public static int CompanyCodeLength;
        public static int ConfigCodeStartPos;
        public static int ConfigCodeLength;
        public static int ModelCodeStartPos;
        public static int ModelCodeLength;
    }

    public class gDir
    {
        public static string AppDir = @"D:\MacroMachine\LGIT_TrayMarking";
        public static string Data = AppDir + @"\Recipe";
        public static string Setting = AppDir + @"\Config";
        public static string Log = AppDir + @"\Log";
        public static string History = AppDir + @"\History";
        public static string Language = AppDir + @"\Language";
        public static string Result = @"D:\LOT";
        public static string Lot = @"C:\LaserPrint\Work";
        public static string MESLog = AppDir + @"\MESLog";
        public static string MBOM = AppDir + @"\MBOM\MBOM.xml";
        public static string SequenceLog = @"D:\EVMS\TP\Sequence";
        public static string LotLog = @"D:\EVMS\TP\LOT";
        public static string ErrorLog = @"D:\EVMS\TP\Error";
        public static string ParameterChangeLog = @"D:\EVMS\TP\ParameterChange";
        public static string ELOG = @"D:\EVMS\TP\ELOG";
        public static string LASTempLOG = @"D:\EVMS\TMP";
        public static string LASImage = @"D:\EVMS\TP\LOGT";
        public static string LASLOG = @"D:\EVMS\LOGAC";
    }

    public class gFrm
    {
        public static frmLoading Loading;
        public static frmMain Main;
        public static frmConfig Config;
        public static frmError Error;
        public static frmTeach Teach;
        public static frmIO IO;
        public static frmHistory History;
        public static frmMsg Msg;
        public static frmUser User;
        public static frmErrorEdit ErrorEdit;
        public static frmIOEdit IOEdit;
        public static frmJob Job;
        public static frmAxisTest AxisTest;
        public static frmAxisSetting AxisSetting;
        public static frmCamView CamView;
        public static frmManualInput ManualInput;
        public static frmServerMsg ServerMsg;
        public static frmIdleReason IdleReason;

        public static object CheckLotID { get; internal set; }
    }

    public class gAlarmInfo
    {
        public static bool Ok;
        public static bool TrayOut;
        public static bool Retry;
        public static bool Reject;
        public static bool Error;
    }
}