using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Diagnostics;
using Cognex.VisionPro;
using Cognex.VisionPro.Blob;
using Cognex.VisionPro.Caliper;
using Cognex.VisionPro.Dimensioning;
using Cognex.VisionPro.ID;
using Cognex.VisionPro.ImageFile;
using Cognex.VisionPro.PMAlign;

namespace Macro
{
    public class Cognex : IVisionLibrary, IDisposable
    {
        int nCamID = 0;
        public CogPMAlignTool[] m_PatMaxTool = new CogPMAlignTool[(int)eModelID.Count];
        public CogFindLineTool[] m_FindLineTool = new CogFindLineTool[4];
        public CogBlobTool m_BlobTool = new CogBlobTool();
        public CogIDTool m_IDTool = new CogIDTool();
        public CogDistanceSegmentSegmentTool[] m_DistanceSegmentSegmentTool = new CogDistanceSegmentSegmentTool[2];
        public CogDistancePointLineTool m_DistancePointLineTool = new CogDistancePointLineTool();
        public CogImage8Grey m_Image = new CogImage8Grey();
        public CogImage8Grey[] m_ModelImage = new CogImage8Grey[(int)eModelID.Count];
        public bool[] m_bModelChanged = new bool[(int)eModelID.Count];
        public Cognex(int nID)
        {
            nCamID = nID;
            Initial();
        }

        public bool Initial()
        {
            try
            {
                for (int nModelID = 0; nModelID < (int)eModelID.Count; nModelID++)
                {
                    m_IDTool = new CogIDTool();
                    m_IDTool.Name = string.Format("ID_{0}", nCamID);

                    m_PatMaxTool[nModelID] = new CogPMAlignTool();

                    for (int i = 0; i < 4; i++)
                    {
                        m_FindLineTool[i] = new CogFindLineTool();
                    }
                }

                for (int i = 0; i < 2; i++)
                {
                    m_DistanceSegmentSegmentTool[i] = new CogDistanceSegmentSegmentTool();
                }

                CogVisionToolMultiThreading.Enable = true;
                CogVisionToolMultiThreading.ThreadCountMode = CogVisionToolMultiThreadingThreadCountModeConstants.HardwareDefined;
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool LicenseCheck()
        {
            try
            {
                CogStringCollection LicensedFeatures;
                // GetLicensedFeatures returns a string collection containing the names of all features
                LicensedFeatures = CogMisc.GetLicensedFeatures(false);
                foreach (var Feature in LicensedFeatures)
                {
                    Debug.WriteLine("Cognex License Check {0} ", Feature);
                    if (Feature.ToString() == "VxBarCode")
                    {
                        gData.SaveLog("Cognex License OK");
                        return true;
                    }
                }
                return false;
            }
            catch
            {
                return false;
            }
        }
        public void Dispose()
        {
            try
            {
                if (m_Image != null)
                    m_Image = null;

                if (m_IDTool != null)
                    m_IDTool.Dispose();

                for (int nModelID = 0; nModelID < (int)eModelID.Count; nModelID++)
                {
                    if (m_PatMaxTool[nModelID] != null)
                        m_PatMaxTool[nModelID].Dispose();

                    if (m_ModelImage[nModelID] != null)
                        m_ModelImage[nModelID] = null;

                    try
                    {
                        string sPath = string.Format("{0}\\{1}\\{2}_{3}_Temp.bmp", gDir.Data, gMC.LastDevice.Substring(0, gMC.LastDevice.Length - 4), nCamID, (eModelID)nModelID);

                        if (File.Exists(sPath))
                            File.Delete(sPath);
                    }
                    catch { }
                }

                for (int i = 0; i < 4; i++)
                {
                    if (m_FindLineTool[i] != null)
                        m_FindLineTool[i].Dispose();
                }

                for (int i = 0; i < 2; i++)
                {
                    if (m_DistanceSegmentSegmentTool[i] != null)
                        m_DistanceSegmentSegmentTool[i].Dispose();
                }
                return;
            }
            catch
            {
                return;
            }

        }

        public bool SetImage(byte[] buffer, int Width, int Height, RotateFlipType flip = RotateFlipType.RotateNoneFlipNone)
        {
            try
            {
                Bitmap src = new Bitmap(Width, Height, PixelFormat.Format8bppIndexed);
                BitmapData bmpData = src.LockBits(new Rectangle(0, 0, src.Width, src.Height), ImageLockMode.WriteOnly, src.PixelFormat);

                Marshal.Copy(buffer, 0, bmpData.Scan0, buffer.Length);

                src.UnlockBits(bmpData);

                if (flip != RotateFlipType.RotateNoneFlipNone)
                    src.RotateFlip(flip);

                m_Image = new CogImage8Grey(src);
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool SetImage(Bitmap bitmap, int Width, int Height, RotateFlipType flip = RotateFlipType.RotateNoneFlipNone)
        {
            try
            {
                Bitmap _bitmap = new Bitmap(bitmap);

                if (flip != RotateFlipType.RotateNoneFlipNone)
                    _bitmap.RotateFlip(flip);

                m_Image = new CogImage8Grey(_bitmap);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool BitmapToImage(Bitmap src)
        {
            try
            {
                m_Image = new CogImage8Grey(src);
                return true;
            }
            catch
            {
                return false;
            }
        }
        public Bitmap GetBitmapImage()
        {
            try
            {
                return m_Image.ToBitmap();
            }
            catch
            {
                return null;
            }
        }
        public bool LoadImage(string sPath)
        {
            try
            {
                m_Image = new CogImage8Grey(new Bitmap(sPath));
                return true;
            }
            catch
            {
                return false;
            }
        }
        public bool SaveImage(string sPath)
        {
            try
            {
                CogImageFileBMP file = new CogImageFileBMP();
                CogImage8Grey b = new CogImage8Grey();
                b = m_Image.Copy();
                file.Open(sPath, CogImageFileModeConstants.Write);
                file.Append(b);
                file.Close();
                return true;
            }
            catch
            {
                return false;
            }

        }

        public bool LoadMatchingModel(eModelID nModelID, string sDeviceName)
        {
            try
            {
                string sPath = string.Format("{0}\\{1}", gDir.Data, sDeviceName.Substring(0, sDeviceName.Length - 4));

                if (!Directory.Exists(sPath)) Directory.CreateDirectory(sPath);
                sPath += string.Format("\\{0}_{1}.bmp", nCamID, nModelID);

                if (!File.Exists(sPath))
                    return false;

                Bitmap src = new Bitmap(sPath);
                RectangleF rtROI = gVis.TeachInfo[nCamID].Match_ModelROI[(int)nModelID];

                m_PatMaxTool[(int)nModelID] = new CogPMAlignTool();
                m_PatMaxTool[(int)nModelID].Pattern.Untrain();

                m_PatMaxTool[(int)nModelID].Pattern.TrainImageMask = null;
                m_PatMaxTool[(int)nModelID].Pattern.TrainImage = new CogImage8Grey(src);
                m_PatMaxTool[(int)nModelID].Pattern.TrainAlgorithm = CogPMAlignTrainAlgorithmConstants.PatQuick;
                m_PatMaxTool[(int)nModelID].Pattern.IgnorePolarity = false;

                CogRectangleAffine PatMaxTrainRegion = new CogRectangleAffine();
                PatMaxTrainRegion.CenterX = rtROI.Width / 2;
                PatMaxTrainRegion.CenterY = rtROI.Height / 2;
                PatMaxTrainRegion.SideXLength = rtROI.Width;
                PatMaxTrainRegion.SideYLength = rtROI.Height;

                m_PatMaxTool[(int)nModelID].Pattern.TrainRegion = PatMaxTrainRegion;

                m_PatMaxTool[(int)nModelID].Pattern.Origin.TranslationX = PatMaxTrainRegion.CenterX;
                m_PatMaxTool[(int)nModelID].Pattern.Origin.TranslationY = PatMaxTrainRegion.CenterY;

                m_PatMaxTool[(int)nModelID].Pattern.Train();
                m_bModelChanged[(int)nModelID] = false;
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool SaveMatchingModel(eModelID nModelID, string sDeviceName)
        {
            try
            {
                string sPath = string.Format("{0}\\{1}", gDir.Data, sDeviceName.Substring(0, sDeviceName.Length - 4));
                if (!Directory.Exists(sPath)) Directory.CreateDirectory(sPath);
                sPath += string.Format("\\{0}_{1}", nCamID, nModelID);

                if (m_bModelChanged[(int)nModelID])
                {
                    if (File.Exists(sPath + ".bmp"))
                        File.Delete(sPath + ".bmp");

                    File.Move(sPath + "_Temp.bmp", sPath + ".bmp");
                    m_bModelChanged[(int)nModelID] = false;
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool SetMatchingModel(eModelID nModelID, RectangleF rtROI)
        {
            try
            {
                Bitmap src = m_Image.ToBitmap();
                src = src.Clone(new RectangleF(rtROI.X, rtROI.Y, rtROI.Width, rtROI.Height), System.Drawing.Imaging.PixelFormat.DontCare);

                m_PatMaxTool[(int)nModelID].Pattern.Untrain();

                m_PatMaxTool[(int)nModelID].Pattern.TrainImageMask = null;
                m_PatMaxTool[(int)nModelID].Pattern.TrainImage = new CogImage8Grey(src);
                m_PatMaxTool[(int)nModelID].Pattern.TrainAlgorithm = CogPMAlignTrainAlgorithmConstants.PatQuick;
                m_PatMaxTool[(int)nModelID].Pattern.IgnorePolarity = false;

                CogRectangleAffine PatMaxTrainRegion = new CogRectangleAffine();
                PatMaxTrainRegion.CenterX = rtROI.Width / 2;
                PatMaxTrainRegion.CenterY = rtROI.Height / 2;
                PatMaxTrainRegion.SideXLength = rtROI.Width;
                PatMaxTrainRegion.SideYLength = rtROI.Height;

                m_PatMaxTool[(int)nModelID].Pattern.TrainRegion = PatMaxTrainRegion;

                m_PatMaxTool[(int)nModelID].Pattern.Origin.TranslationX = PatMaxTrainRegion.CenterX;
                m_PatMaxTool[(int)nModelID].Pattern.Origin.TranslationY = PatMaxTrainRegion.CenterY;

                m_PatMaxTool[(int)nModelID].Pattern.Train();

                string sPath = string.Format("{0}\\{1}", gDir.Data, gMC.LastDevice.Substring(0, gMC.LastDevice.Length - 4));

                if (!Directory.Exists(sPath)) Directory.CreateDirectory(sPath);
                sPath += string.Format("\\{0}_{1}_Temp.bmp", nCamID, nModelID);

                if (File.Exists(sPath))
                    File.Delete(sPath);

                src.Save(sPath);
                src.Dispose();
                m_bModelChanged[(int)nModelID] = true;

                return m_PatMaxTool[(int)nModelID].Pattern.Trained;
            }
            catch
            {
                return false;
            }
        }

        public Bitmap GetMatchingModel(eModelID nModelID)
        {
            try
            {
                if (m_PatMaxTool[(int)nModelID].Pattern.TrainImage == null) return null;

                Bitmap b = m_PatMaxTool[(int)nModelID].Pattern.TrainImage.ToBitmap();
                return b;
            }
            catch
            {
                return null;
            }
        }

        public stMarkResult Matching(int nModelID, RectangleF rtROI)
        {
            stMarkResult Result = new stMarkResult();

            try
            {
                Stopwatch nT = new Stopwatch();
                nT.Start();

                if (!m_PatMaxTool[nModelID].Pattern.Trained) return Result;

                m_PatMaxTool[nModelID].InputImage = m_Image;
                CogRectangle PatMaxSearchRegion = new CogRectangle();
                if (rtROI.Width == 0)
                    PatMaxSearchRegion.SetXYWidthHeight(0, 0, m_Image.Width, m_Image.Height);
                else
                    PatMaxSearchRegion.SetXYWidthHeight(rtROI.X, rtROI.Y, rtROI.Width, rtROI.Height);

                m_PatMaxTool[nModelID].SearchRegion = PatMaxSearchRegion;

                m_PatMaxTool[nModelID].RunParams.AcceptThreshold = 0.5;
                m_PatMaxTool[nModelID].RunParams.ApproximateNumberToFind = 1;
                m_PatMaxTool[nModelID].RunParams.SaveMatchInfo = true;
                m_PatMaxTool[nModelID].RunParams.ZoneScale.Configuration = CogPMAlignZoneConstants.LowHigh;
                m_PatMaxTool[nModelID].RunParams.ZoneScale.Low = 0.8;
                m_PatMaxTool[nModelID].RunParams.ZoneScale.High = 1.2;
                m_PatMaxTool[nModelID].RunParams.ZoneAngle.Configuration = CogPMAlignZoneConstants.LowHigh;
                m_PatMaxTool[nModelID].RunParams.ZoneAngle.Low = CogMisc.DegToRad(-180);
                m_PatMaxTool[nModelID].RunParams.ZoneAngle.High = CogMisc.DegToRad(180);

                m_PatMaxTool[nModelID].Run();
                if (m_PatMaxTool[nModelID].Results != null)
                {
                    if (m_PatMaxTool[nModelID].Results.Count > 0)
                    {
                        int nMaxCnt = 1;
                        for (int i = 0; i < nMaxCnt; i++)
                        {
                            if (m_PatMaxTool[nModelID].Results[i].Accepted)
                            {
                                Result.score = m_PatMaxTool[nModelID].Results[i].Score;
                                Result.X = m_PatMaxTool[nModelID].Results[i].GetPose().TranslationX;
                                Result.Y = m_PatMaxTool[nModelID].Results[i].GetPose().TranslationY;
                                Result.T = CogMisc.RadToDeg(m_PatMaxTool[nModelID].Results[i].GetPose().Rotation);
                                Result.rt = new RectangleF(
                                    (float)(Result.X - m_PatMaxTool[nModelID].Pattern.TrainImage.Width / 2),
                                    (float)(Result.Y - m_PatMaxTool[nModelID].Pattern.TrainImage.Height / 2),
                                    (float)m_PatMaxTool[nModelID].Pattern.TrainImage.Width,
                                    (float)m_PatMaxTool[nModelID].Pattern.TrainImage.Height);

                                Result.Result = 1;
                            }
                        }
                    }
                }
                else
                {

                }
                nT.Stop();
                Debug.WriteLine("Cam {0} Matching Time : {1}ms", nCamID, nT.ElapsedMilliseconds);
                return Result;
            }
            catch
            {
                Result.Result = 2;
                return Result;
            }
        }

        public stLineResult FindLine(int nUnit, eEdgeLineDir eDir, int nCaliperCnt, eEdgePolarity ePolarity, RectangleF rtROI, int nContrastThreshold = 10, int nIgnorePercent = 10, double x0Thresh = 255)
        {
            stLineResult LineResult = new stLineResult();

            try
            {
                Stopwatch nT = new Stopwatch();
                nT.Start();

                CogImage8Grey CogImage = m_Image.Copy();
                m_FindLineTool[nUnit].InputImage = CogImage;

                if (eDir == eEdgeLineDir.Left || eDir == eEdgeLineDir.Bottom)
                {
                    m_FindLineTool[nUnit].RunParams.CaliperSearchDirection = CogMisc.DegToRad(90);
                }
                else if (eDir == eEdgeLineDir.Right || eDir == eEdgeLineDir.Top)
                {
                    m_FindLineTool[nUnit].RunParams.CaliperSearchDirection = CogMisc.DegToRad(-90);
                }

                if (eDir == eEdgeLineDir.Left || eDir == eEdgeLineDir.Right)
                {
                    m_FindLineTool[nUnit].RunParams.ExpectedLineSegment.StartX = rtROI.X + (rtROI.Width / 2);
                    m_FindLineTool[nUnit].RunParams.ExpectedLineSegment.StartY = rtROI.Y;
                    m_FindLineTool[nUnit].RunParams.ExpectedLineSegment.EndX = rtROI.X + (rtROI.Width / 2);
                    m_FindLineTool[nUnit].RunParams.ExpectedLineSegment.EndY = rtROI.Y + rtROI.Height;

                    if (nCaliperCnt > (int)rtROI.Height)
                        nCaliperCnt = (int)rtROI.Height;

                    m_FindLineTool[nUnit].RunParams.NumCalipers = nCaliperCnt;
                    m_FindLineTool[nUnit].RunParams.CaliperSearchLength = rtROI.Width;
                    m_FindLineTool[nUnit].RunParams.CaliperProjectionLength = rtROI.Height / nCaliperCnt;
                }
                else if (eDir == eEdgeLineDir.Top || eDir == eEdgeLineDir.Bottom)
                {
                    m_FindLineTool[nUnit].RunParams.ExpectedLineSegment.StartX = rtROI.X;
                    m_FindLineTool[nUnit].RunParams.ExpectedLineSegment.StartY = rtROI.Y + (rtROI.Height / 2);
                    m_FindLineTool[nUnit].RunParams.ExpectedLineSegment.EndX = rtROI.X + rtROI.Width;
                    m_FindLineTool[nUnit].RunParams.ExpectedLineSegment.EndY = rtROI.Y + (rtROI.Height / 2);

                    if (nCaliperCnt > (int)rtROI.Width)
                        nCaliperCnt = (int)rtROI.Width;

                    m_FindLineTool[nUnit].RunParams.NumCalipers = nCaliperCnt;
                    m_FindLineTool[nUnit].RunParams.CaliperSearchLength = rtROI.Height;
                    m_FindLineTool[nUnit].RunParams.CaliperProjectionLength = rtROI.Width / nCaliperCnt;
                }

                m_FindLineTool[nUnit].RunParams.CaliperRunParams.EdgeMode = CogCaliperEdgeModeConstants.SingleEdge;
                m_FindLineTool[nUnit].RunParams.CaliperRunParams.Edge0Polarity = (CogCaliperPolarityConstants)((int)ePolarity + 1);
                m_FindLineTool[nUnit].RunParams.CaliperRunParams.ContrastThreshold = nContrastThreshold;
                m_FindLineTool[nUnit].RunParams.NumToIgnore = (int)(nCaliperCnt * ((double)nIgnorePercent / 100));

                CogCaliperScorerContrast myScorer = new CogCaliperScorerContrast();

                myScorer.SetXYParameters(x0Thresh, 0.0, 0.0, 1.0, 0.0);
                myScorer.Enabled = true;
                m_FindLineTool[nUnit].RunParams.CaliperRunParams.SingleEdgeScorers.Clear();
                m_FindLineTool[nUnit].RunParams.CaliperRunParams.SingleEdgeScorers.Add(myScorer);

                m_FindLineTool[nUnit].Run();

                if (m_FindLineTool[nUnit].Results != null)
                {
                    CogLine line = m_FindLineTool[nUnit].Results.GetLine();
                    CogLineSegment lineSegment = m_FindLineTool[nUnit].Results.GetLineSegment();

                    if (line != null && lineSegment != null)
                    {
                        LineResult.Line = line;
                        LineResult.X = line.X;
                        LineResult.Y = line.Y;
                        LineResult.T = CogMisc.RadToDeg(line.Rotation);
                        LineResult.LineStartX = lineSegment.StartX;
                        LineResult.LineStartY = lineSegment.StartY;
                        LineResult.LineEndX = lineSegment.EndX;
                        LineResult.LineEndY = lineSegment.EndY;
                        LineResult.LineSegment = lineSegment;
                        LineResult.Points = new List<LinePointResult>();

                        for (int i = 0; i < m_FindLineTool[nUnit].Results.Count; i++)
                        {
                            if (m_FindLineTool[nUnit].Results[i].Found)
                            {
                                LinePointResult r = new LinePointResult();
                                r.Used = m_FindLineTool[nUnit].Results[i].Used;

                                r.X = (float)m_FindLineTool[nUnit].Results[i].X;
                                r.Y = (float)m_FindLineTool[nUnit].Results[i].Y;
                                r.Contrast = m_FindLineTool[nUnit].Results[i].CaliperResults[0].Edge0.Contrast;

                                LineResult.Points.Add(r);
                            }
                        }

                        LineResult.Result = 1;
                    }
                }
                else
                {

                }
                nT.Stop();
                Debug.WriteLine("Cam {0} Line {1}  Find Line Time : {2}ms", nCamID, nUnit, nT.ElapsedMilliseconds);
            }
            catch
            {

            }

            return LineResult;
        }
        public stBlobResult Blob(RectangleF rtROI, int nThreshold, float fOffsetX = 0, float fOffsetY = 0, int nPolarity = 0, int nMax = 255)
        {
            stBlobResult BlobResult = new stBlobResult();

            try
            {
                m_BlobTool.InputImage = m_Image;
                CogRectangle SearchRegion = new CogRectangle();
                if (rtROI.Width == 0)
                    SearchRegion.SetXYWidthHeight(0, 0, m_Image.Width, m_Image.Height);
                else
                    SearchRegion.SetXYWidthHeight(rtROI.X + fOffsetX, rtROI.Y + fOffsetY, rtROI.Width, rtROI.Height);

                m_BlobTool.Region = SearchRegion;

                m_BlobTool.RunParams.SegmentationParams.Mode = CogBlobSegmentationModeConstants.HardFixedThreshold;
                m_BlobTool.RunParams.SegmentationParams.HardFixedThreshold = nThreshold;
                m_BlobTool.RunParams.SegmentationParams.Polarity = (CogBlobSegmentationPolarityConstants)nPolarity;

                m_BlobTool.Run();
                BlobResult.FoundCnt = m_BlobTool.Results.GetBlobs().Count;
                BlobResult.Results = new BlobOneResult[BlobResult.FoundCnt];

                if (BlobResult.FoundCnt > 0)
                {
                    CogBlobResultCollection result = m_BlobTool.Results.GetBlobs();

                    for (int n = 0; n < BlobResult.FoundCnt; n++)
                    {
                        BlobResult.Results[n].Area = result[n].Area;
                        BlobResult.Results[n].X = result[n].GetBoundingBox(0).CenterX;
                        BlobResult.Results[n].Y = result[n].GetBoundingBox(0).CenterY;

                        CogPolygon polygon = result[n].GetBoundary();
                        BlobResult.Results[n].PolygonPoints = new PointF[polygon.NumVertices];
                        for (int i = 0; i < polygon.NumVertices; i++)
                        {
                            double x, y;
                            polygon.GetVertex(i, out x, out y);
                            BlobResult.Results[n].PolygonPoints[i] = new PointF((float)x, (float)y);
                        }

                        float fLeft = float.MaxValue;
                        float fTop = float.MaxValue;
                        float fRight = float.MinValue;
                        float fBottom = float.MinValue;

                        for (int i = 0; i < polygon.NumVertices; i++)
                        {
                            double x, y;
                            polygon.GetVertex(i, out x, out y);
                            BlobResult.Results[n].PolygonPoints[i] = new PointF((float)x, (float)y);

                            if (x < fLeft)
                                fLeft = (float)x;
                            if (y < fTop)
                                fTop = (float)y;
                            if (x > fRight)
                                fRight = (float)x;
                            if (y > fBottom)
                                fBottom = (float)y;
                        }

                        BlobResult.Results[n].rt = RectangleF.FromLTRB(fLeft, fTop, fRight, fBottom);
                    }

                    BlobResult.Result = 1;
                }
                else
                {
                    BlobResult.Result = 3;
                }
                return BlobResult;
            }
            catch
            {
                return BlobResult;
            }
        }
        public stDimensionResult DistanceLineToLine(int nUnit, stLineResult source, stLineResult Dest, eEdgeLineDir eDir)
        {
            stDimensionResult DimensionResult = new stDimensionResult();

            try
            {
                if (m_DistanceSegmentSegmentTool[nUnit] == null)
                    m_DistanceSegmentSegmentTool[nUnit] = new CogDistanceSegmentSegmentTool();

                m_DistanceSegmentSegmentTool[nUnit].InputImage = m_Image;

                m_DistanceSegmentSegmentTool[nUnit].SegmentA = source.LineSegment;
                m_DistanceSegmentSegmentTool[nUnit].SegmentB = Dest.LineSegment;
                m_DistanceSegmentSegmentTool[nUnit].Run();

                if (eDir == eEdgeLineDir.Left || eDir == eEdgeLineDir.Right)
                    DimensionResult.DistanceResult = Math.Round(m_DistanceSegmentSegmentTool[nUnit].Distance * gVis.CamInfo[nCamID].ResolutionX, 3);
                else if (eDir == eEdgeLineDir.Top || eDir == eEdgeLineDir.Bottom)
                    DimensionResult.DistanceResult = Math.Round(m_DistanceSegmentSegmentTool[nUnit].Distance * gVis.CamInfo[nCamID].ResolutionY, 3);

                DimensionResult.AX = m_DistanceSegmentSegmentTool[nUnit].SegmentAX;
                DimensionResult.AY = m_DistanceSegmentSegmentTool[nUnit].SegmentAY;
                DimensionResult.BX = m_DistanceSegmentSegmentTool[nUnit].SegmentBX;
                DimensionResult.BY = m_DistanceSegmentSegmentTool[nUnit].SegmentBY;

                DimensionResult.Result = 1;
            }
            catch
            {
                DimensionResult.Result = 2;
            }

            return DimensionResult;
        }

        public stDimensionResult DistanceLineToPoint(stLineResult source, stLineResult Dest, eEdgeLineDir eDir)
        {
            stDimensionResult DimensionResult = new stDimensionResult();

            try
            {
                double a, r;
                double distance;

                // 직선이 수평인지 확인
                if (source.LineEndX == source.LineStartX)
                {
                    if (eDir == eEdgeLineDir.Left || eDir == eEdgeLineDir.Right)
                        distance = Math.Abs(Dest.X - source.LineStartX);
                    else
                        distance = Math.Abs(Dest.Y - source.LineStartY);
                }
                else
                {
                    // 일반 직선의 경우
                    a = (source.LineEndY - source.LineStartY) / (source.LineEndX - source.LineStartX);
                    r = source.LineStartY - a * source.LineStartX;

                    // 거리 계산
                    distance = Math.Abs(a * Dest.X - Dest.Y + r) / Math.Sqrt(a * a + 1);
                }

                if (eDir == eEdgeLineDir.Left)
                    DimensionResult.DistanceResult = Math.Abs(distance * gVis.CamInfo[nCamID].ResolutionX);
                else if (eDir == eEdgeLineDir.Right)
                    DimensionResult.DistanceResult = Math.Abs(distance * gVis.CamInfo[nCamID].ResolutionX)/* * -1*/;
                else if (eDir == eEdgeLineDir.Top)
                    DimensionResult.DistanceResult = Math.Abs(distance * gVis.CamInfo[nCamID].ResolutionY);
                else
                    DimensionResult.DistanceResult = Math.Abs(distance * gVis.CamInfo[nCamID].ResolutionY)/* * -1*/;

                DimensionResult.AX = Math.Abs(source.LineEndX - source.LineStartX) / 2;
                DimensionResult.AY = Math.Abs(source.LineEndY - source.LineStartY) / 2;
                DimensionResult.BX = Math.Abs(Dest.LineEndX - Dest.LineStartX) / 2;
                DimensionResult.BY = Math.Abs(Dest.LineEndY - Dest.LineStartY) / 2;

                DimensionResult.Result = 1;
            }
            catch
            {
                DimensionResult.Result = 2;
            }
            return DimensionResult;
        }
        public stIDResult Decode(RectangleF rtROI, double dOffsetX = 0, double dOffsetY = 0, int nCount = 1, int nType = 0)
        {
            Stopwatch nT = new Stopwatch();
            nT.Start();
            stIDResult IDResult = new stIDResult();
            int nFoundCnt = 0;

            CogImage8Grey CogImage = m_Image.Copy();
            m_IDTool.InputImage = CogImage;
            CogRectangle SearchRegion = new CogRectangle();
            if (rtROI.Width == 0)
                SearchRegion.SetXYWidthHeight(0, 0, CogImage.Width, CogImage.Height);
            else
                SearchRegion.SetXYWidthHeight(rtROI.X, rtROI.Y, rtROI.Width, rtROI.Height);

            m_IDTool.RunParams.DisableAllCodes();

            if (nType == 0)
                m_IDTool.RunParams.DataMatrix.Enabled = true;
            else if (nType == 1)
                m_IDTool.RunParams.QRCode.Enabled = true;
            else if (nType == 2)
                m_IDTool.RunParams.DisableAll1DCodes();

            m_IDTool.RunParams.NumToFind = nCount;
            m_IDTool.Region = SearchRegion;
            m_IDTool.Run();

            if (m_IDTool.RunStatus.Result != CogToolResultConstants.Error && m_IDTool.Results != null)
            {
                nFoundCnt = m_IDTool.Results.Count;
                if (nFoundCnt > 0)
                {
                    if (m_IDTool.Results[0].DecodedData != null)
                    {
                        IDResult.Decode = m_IDTool.Results[0].DecodedData.DecodedString;
                        IDResult.CenterX = m_IDTool.Results[0].CenterX;
                        IDResult.CenterY = m_IDTool.Results[0].CenterY;
                        IDResult.T = CogMisc.RadToDeg(m_IDTool.Results[0].Angle);

                        if (gVis.UseDataMatrixOrientation)
                        {
                            double angleDegrees = IDResult.T;

                            while (angleDegrees < 0) angleDegrees += 360;
                            while (angleDegrees >= 360) angleDegrees -= 360;

                            // 방향 판정 (0, 90, 180, 270도 중 하나로)
                            if (angleDegrees >= 315 || angleDegrees < 45)
                                IDResult.DataMatrixOrientation = (int)eDataMatrixOrientation.Orientation0;
                            else if (angleDegrees >= 45 && angleDegrees < 135)
                                IDResult.DataMatrixOrientation = (int)eDataMatrixOrientation.Orientation90;
                            else if (angleDegrees >= 135 && angleDegrees < 225)
                                IDResult.DataMatrixOrientation = (int)eDataMatrixOrientation.Orientation180;
                            else
                                IDResult.DataMatrixOrientation = (int)eDataMatrixOrientation.Orientation270;

                        }

                        CogPolygon polygon = m_IDTool.Results[0].BoundsPolygon;
                        IDResult.PolygonPoints = new PointF[polygon.NumVertices];
                        List<PointF> p = new List<PointF>();
                        for (int i = 0; i < polygon.NumVertices; i++)
                        {
                            double x, y;
                            polygon.GetVertex(i, out x, out y);

                            if (IDResult.X == 0)
                            {
                                IDResult.X = x;
                                IDResult.Y = y;
                            }
                            //else
                            //{
                            //    if (IDResult.X == x)
                            //    {
                            //        IDResult.Y = Math.Min(IDResult.Y, y);
                            //    }
                            //    else if (IDResult.X > x)
                            //    {
                            //        IDResult.X = x;
                            //        IDResult.Y = y;
                            //    }
                            //}

                            p.Add(new PointF((float)x, (float)y));
                            //IDResult.PolygonPoints[i] = new PointF((float)x, (float)y);
                        }

                        p = p.OrderBy(point => point.X).ThenBy(point => point.Y).ToList();

                        for (int i = 0; i < polygon.NumVertices; i++)
                            IDResult.PolygonPoints[i] = p[i];

                        if (IDResult.PolygonPoints[0].Y > IDResult.PolygonPoints[1].Y)
                        {
                            var temp1 = IDResult.PolygonPoints[0];
                            var temp2 = IDResult.PolygonPoints[1];
                            IDResult.PolygonPoints[0] = temp2;
                            IDResult.PolygonPoints[1] = temp1;
                        }

                        if ((IDResult.PolygonPoints[0].Y > IDResult.PolygonPoints[1].Y && IDResult.PolygonPoints[2].Y > IDResult.PolygonPoints[3].Y)
                        || (IDResult.PolygonPoints[1].Y > IDResult.PolygonPoints[0].Y && IDResult.PolygonPoints[3].Y > IDResult.PolygonPoints[2].Y))
                        {
                            var temp3 = IDResult.PolygonPoints[2];
                            var temp4 = IDResult.PolygonPoints[3];
                            IDResult.PolygonPoints[2] = temp4;
                            IDResult.PolygonPoints[3] = temp3;
                        }
                        //포인트 순서 방향 ↓→↑←
                        IDResult.Result = 1;
                    }
                }
            }

            nT.Stop();
            Debug.WriteLine("Decode Time : {0}ms", nT.ElapsedMilliseconds);
            return IDResult;
        }
    }
}
