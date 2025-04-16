using System;
using System.Drawing;
using System.Collections.Generic;
using Cognex.VisionPro;

namespace Macro
{
    /// <summary>
    /// Vision Library 함수명 통일, 비전 라이브러리는 상속 해서 구현 하기 바람
    /// </summary>
    internal interface IVisionLibrary
    {
        bool Initial();
        bool LoadImage(string strPath);
        bool SaveImage(string strPath);
        bool LoadMatchingModel(eModelID nModelID, string sDeviceName);
        bool SaveMatchingModel(eModelID nModelID, string sDeviceName);
        bool SetMatchingModel(eModelID nModelID, RectangleF _rtROI);
        Bitmap GetMatchingModel(eModelID nModelID);
        Bitmap GetBitmapImage();
        bool BitmapToImage(Bitmap Image);
        bool SetImage(byte[] buffer, int Width, int Height, RotateFlipType flip = RotateFlipType.RotateNoneFlipNone);
        bool SetImage(Bitmap bitmap, int Width, int Height, RotateFlipType flip = RotateFlipType.RotateNoneFlipNone);
    }


    public enum eEdgeLineDir { Left = 0, Right, Top, Bottom };
    public enum eEdgePolarity { DarkToLight = 0, LightToDark, DontCare };
    public enum eBlobPolarity { Dark = 0, Light };
    public enum eModelID
    {
        Align = 0,
        Align2,
        Count
    }
    public struct stMarkResult
    {
        public double X;
        public double Y;
        public double T;
        public double Z; //Sharpness
        public double PixelX;
        public double PixelY;
        public double angle;
        public double score;
        public double scale;
        public RectangleF rt;
        /// <summary>
        ///0 = None  1 = OK  2 = Grab Fail  3 = Match Fail  4 = Spec Over  5 = Score Fail
        /// </summary>
        public int Result;
    }

    public struct stUnitLineResult
    {
        public double X;
        public double Y;
        public double T;
        public double X2;
        public double Y2;
        public double PixelX;
        public double PixelY;
        public double IntersectPointDist;
        /// <summary>
        ///0 = None  1 = OK  2 = Grab Fail  3 = Find Fail  4 = Spec Over
        /// </summary>
        public int Result;
        public stLineResult[] LineResult;
    }

    public struct stLineResult
    {
        public double X;
        public double Y;
        public double T;
        public double PixelX;
        public double PixelY;
        public double angle;
        /// <summary>
        ///0 = None  1 = OK  2 = Grab Fail  3 = Find Fail  4 = Spec Over
        /// </summary>
        public int Result;
        public double LineStartX;
        public double LineStartY;
        public double LineEndX;
        public double LineEndY;
        public CogLine Line;
        public CogLineSegment LineSegment;
        public List<LinePointResult> Points;
    }

    public struct LinePointResult
    {
        public bool Used;
        public float X;
        public float Y;
        public double Contrast;
    }

    public struct stDimensionResult
    {
        public stLineResult[] LineResult;
        public double DistanceResult;
        public double DistanceResult2;
        public double AX;
        public double AY;
        public double BX;
        public double BY;
        /// <summary>
        /// 0 = X1  1 = Y1  2 = X2  3 = Y2
        /// </summary>
        public double[] Distance;  
        public double[] Angle;
        /// <summary> 0 None  1 OK  2 X1,Y1 Fail  3 X2,Y2 Fail </summary>
        public int Result;
    }
    public struct stIDResult
    {
        public double X;
        public double Y;
        public double T;
        public double X2;
        public double Y2;
        public double CenterX;
        public double CenterY;
        public double angle;
        public string Decode;
        public double SizeX;
        public double SizeY;
        public double MasterROIX;
        public double MasterROIY;
        /// <summary>
        ///0 = None  1 = OK  2 = Grab Fail  3 = Decode Fail
        /// </summary>
        public int Result;
        public PointF[] PolygonPoints;
        public int DataMatrixOrientation; // 데이터 매트릭스 방향 (0, 90, 180, 270도)
    }
    public struct stBlobResult
    {
        /// <summary>
        /// 0 None  1 OK  2 = Grab Fail  3 = Find Fail  4 = Spec Fail
        /// </summary>
        public int Result;
        public int FoundCnt;
        public BlobOneResult[] Results;
    }
    public struct BlobOneResult
    {
        public int Result;
        public double X;
        public double Y;
        public double Area;
        public RectangleF rt;
        public PointF[] PolygonPoints;
    }
}
