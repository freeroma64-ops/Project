using DrawDisplayLib;
using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Threading;

namespace Macro
{
    public struct stAlreadyMarkResult
    {
        public stIDResult DecodeResult;
        /// <summary>
        ///0 = None  1 = OK  2 = Grab Fail    4 = 바코드 Already Mark Fail  6 = Empty Device
        /// </summary>
        public int Result;
    }
    public struct stAlignResult
    {
        public stMarkResult[] MarkResult;
        public stUnitLineResult UnitResult;
        public stBlobResult BlobResult;
        /// <summary>
        ///0 = None  1 = OK  2 = Grab Fail  3 = Match Fail  4 = Spec Over  5 = Score Fail 6 = 유/무 Fail  7 = 바코드 Already Mark Fail
        /// </summary>
        public int Result;
    }
    public struct stDecodeResult
    {
        public stAlignResult AlignResult;
        public stIDResult DecodeResult;
        /// <summary>
        ///0 = None  1 = OK  2 = Grab Fail  3 = Decode Fail  4 = Spec Over  5 = Score Fail 6 = L Pattern Fail
        /// </summary>
        public int Result;
    }
    /// <summary>
    /// 비전 검사 프로세싱 ID
    /// </summary>
    public enum EProcessingID
    {
        TrayID,
        Mixing,
        EdgeAlign,
        AlreadyMark,
        Decode,
        Count
    }
    public class ProcessingParam
    {
        public int CamID { get; set; }
        public string DeviceID { get; set; } = string.Empty;
        public bool IsWithOutGrab { get; set; } = false;
        public stAlignResult AlignResult { get; set; }
    }
    public sealed class VisionProcessCtrl : SingletonBase<VisionProcessCtrl>
    {
        private class Worker
        {
            public Thread Thread { get; set; }
            public BlockingCollection<ProcessingParam> Queue { get; } = new BlockingCollection<ProcessingParam>();
            public volatile bool Running = true;
        }
        public bool m_bLicense = false;
        public Cognex[] Cognex = new Cognex[(int)eCam.Count];
        public stAlreadyMarkResult m_AlreadyMarkResult = new stAlreadyMarkResult();
        public stAlignResult m_AlignResult = new stAlignResult();
        public stIDResult m_TrayIDResult = new stIDResult();
        public stDecodeResult m_DecodeResult = new stDecodeResult();
        public stBlobResult m_MixingResult = new stBlobResult();

        public int[] m_nTextSize = new int[] { 30, 30 };
        public CamView[] m_CamView = new CamView[(int)eCam.Count];
        private readonly ConcurrentDictionary<EProcessingID, Worker> mThreadWorkers = new ConcurrentDictionary<EProcessingID, Worker>();

        public bool Initial()
        {
            try
            {
                for (int nCamID = 0; nCamID < (int)eCam.Count; nCamID++)
                {
                    Cognex[nCamID] = new Cognex(nCamID);
                    m_CamView[nCamID] = new CamView(nCamID);
                }

                m_bLicense = Cognex[0].LicenseCheck();

                if (!m_bLicense)
                {
                    gUtil.MsgBox("Cognex License Fail ");
                }

                // enum 값별로 worker 스레드 생성
                foreach (EProcessingID id in Enum.GetValues(typeof(EProcessingID)))
                {
                    var worker = new Worker();
                    worker.Thread = new Thread(() => WorkerLoop(id, worker))
                    {
                        IsBackground = true,
                        Name = $"Worker_{id}"
                    };
                    mThreadWorkers[id] = worker;
                    worker.Thread.Start();
                }
                return true;
            }
            catch
            {
                return false;
            }
        }


        private void WorkerLoop(EProcessingID id, Worker worker)
        {
            foreach (var request in worker.Queue.GetConsumingEnumerable())
            {
                if (!worker.Running) break;

                try
                {
                    switch (id)
                    {
                        case EProcessingID.TrayID:
                            TrayIDRun(request.CamID, request.DeviceID, request.IsWithOutGrab);
                            break;
                        case EProcessingID.Mixing:
                            MixingRun(request.CamID, request.DeviceID, request.IsWithOutGrab);
                            break;
                        case EProcessingID.AlreadyMark:
                            AlreadyMarkRun(request.CamID, request.DeviceID, request.IsWithOutGrab);
                            break;
                        case EProcessingID.EdgeAlign:
                            EdgeAlignRun(request.CamID, request.DeviceID, request.IsWithOutGrab);
                            break;
                        case EProcessingID.Decode:
                            DecodeRun(request.CamID, request.AlignResult, request.DeviceID, request.IsWithOutGrab);
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"{id} Error: {ex.Message}");
                }
            }
        }

        public bool Dispose()
        {
            try
            {
                for (int nCamID = 0; nCamID < (int)eCam.Count; nCamID++)
                {
                    Cognex[nCamID]?.Dispose();
                    m_CamView[nCamID]?.Dispose();
                }

                foreach (var kv in mThreadWorkers)
                {
                    kv.Value.Running = false;
                    kv.Value.Queue.CompleteAdding();
                    kv.Value.Thread.Join();
                    kv.Value.Queue.Dispose();
                }
                mThreadWorkers.Clear();
                return true;
            }
            catch
            {
                return false;
            }

        }
        public bool LoadData(string sDeviceName)
        {
            try
            {
                for (int nCamID = 0; nCamID < (int)eCam.Count; nCamID++)
                {
                    for (int nModelID = 0; nModelID < (int)eModelID.Count; nModelID++)
                    {
                        Cognex[nCamID].LoadMatchingModel((eModelID)nModelID, sDeviceName);
                    }
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool SaveData(string sDeviceName)
        {
            try
            {
                for (int nCamID = 0; nCamID < (int)eCam.Count; nCamID++)
                {
                    for (int nModelID = 0; nModelID < (int)eModelID.Count; nModelID++)
                    {
                        Cognex[nCamID].SaveMatchingModel((eModelID)nModelID, sDeviceName);
                    }
                }
                return true;
            }
            catch
            {
                return false;
            }
        }
        /// <summary>
        /// TrayIDRun 검사 쓰레드 시작
        /// </summary>
        /// <param name="camID"></param>
        /// <param name="deviceID"></param>
        /// <param name="isWithOutGrab"></param>
        /// <returns></returns>
        public bool StartTrayIDRun(int camID, string deviceID = "", bool isWithOutGrab = false)
        {
            m_TrayIDResult = new stIDResult();

            if (mThreadWorkers.TryGetValue(EProcessingID.TrayID, out var worker))
            {
                worker.Queue.Add(new ProcessingParam { CamID = camID, DeviceID = deviceID, IsWithOutGrab = isWithOutGrab });
            }
            return true;
        }
        public int TrayIDRun(int nCamID, string sDeviceNo = "", bool bWithOutGrab = false)
        {
            int nRetryCnt = 0;

            Stopwatch swTotal = new Stopwatch();
            Stopwatch swGrab = new Stopwatch();
            Stopwatch swInspection = new Stopwatch();
            Stopwatch swSave = new Stopwatch();

            swTotal.Start();

        StartSequence:
            m_CamView[nCamID].WaitForSaveComplete();

            m_CamView[nCamID].Clear();

            gData.SaveLog(string.Format("TrayID Start  Cam : {0} Retry Count : {1}", nCamID, nRetryCnt));

            int nResult = 0;

            stIDResult result = new stIDResult();

            try
            {
                // ******************************************************
                //  카메라 그랩
                // ******************************************************
                if (!bWithOutGrab)
                {
                    swGrab.Restart();
                    nResult = gVis.Cam[nCamID].GrabOne();

                    if (nResult != 1)
                    {
                        nRetryCnt++;
                        if (nRetryCnt < 3)
                        {
                            gData.SaveLog(string.Format("Camera Grab Fail   Cam : {0} Retry Count : {1}", nCamID, nRetryCnt));
                            goto StartSequence;
                        }
                        else
                        {
                            gData.SaveLog(string.Format("Camera Grab Fail   Cam : {0}", nCamID));
                            result.Result = 2;
                            goto FinishSequence;
                        }
                    }

                    swGrab.Stop();

                    var grabResult = gVis.Cam[nCamID].GetGrabResult();
                    Cognex[nCamID].SetImage(grabResult.buffer, grabResult.Width, grabResult.Height, (RotateFlipType)gVis.CamInfo[nCamID].Flip);
                }
                else
                {
                    nResult = 1;
                }

                m_CamView[nCamID].BitmapImage = Cognex[nCamID].GetBitmapImage();

                swInspection.Restart();

                // ******************************************************
                //  디코딩 검사
                // ******************************************************
                result = Cognex[nCamID].Decode(gVis.TeachInfo[nCamID].TrayID_SearchROI);

                if (result.Result != 1)
                {
                    nRetryCnt++;
                    if (gSet.Retry_Vision != 0 && nRetryCnt < gSet.Retry_Vision)
                    {
                        gData.SaveLog(string.Format("Result Fail   Cam : {0} Retry Count : {1}", nCamID, nRetryCnt));
                        goto StartSequence;
                    }
                    else
                    {
                        result.Result = 3;

                        m_CamView[nCamID].DrawText(string.Format("BCR Reading Fail"), 1, 1, m_nTextSize[nCamID], Color.Red);
                        gData.SaveLog(string.Format("TrayID Fail   Cam : {0}", nCamID));

                        goto FinishSequence;
                    }
                }
                else
                {
                    m_CamView[nCamID].DrawPoligon(Color.Lime, result.PolygonPoints);
                    m_CamView[nCamID].DrawText(string.Format("{0}", result.Decode), 1, 1, m_nTextSize[nCamID], Color.Lime);
                }

                swInspection.Stop();
            }
            catch
            {
                gData.SaveLog(string.Format("Fail   Cam : {0}", nCamID));
                result.Result = 2;
                goto FinishSequence;
            }

        FinishSequence:
            m_TrayIDResult = result;

            m_CamView[nCamID].Update();

            m_CamView[nCamID].WaitForUpdateComplete();

            swSave.Restart();

            if (!bWithOutGrab && result.Result != 2 && !gManu.MarkingTest)
            {
                sDeviceNo += ("_" + result.Decode);
                m_CamView[nCamID].SaveImage((int)eInspType.TrayID, sDeviceNo, result.Result);
            }

            swSave.Stop();

            swTotal.Stop();
            gData.SaveLog($"TrayID Result {result.Result} Time : {swTotal.ElapsedMilliseconds}  Grab {swGrab.ElapsedMilliseconds}  Inspection {swInspection.ElapsedMilliseconds}  Save {swSave.ElapsedMilliseconds}");

            return result.Result;
        }
        /// <summary>
        /// MixingRun 검사 쓰레드 시작
        /// </summary>
        /// <param name="camID"></param>
        /// <param name="deviceID"></param>
        /// <param name="isWithOutGrab"></param>
        /// <returns></returns>
        public bool StartMixingRun(int camID, string deviceID = "", bool isWithOutGrab = false)
        {
            m_MixingResult = new stBlobResult();

            if (mThreadWorkers.TryGetValue(EProcessingID.Mixing, out var worker))
            {
                worker.Queue.Add(new ProcessingParam { CamID = camID, DeviceID = deviceID, IsWithOutGrab = isWithOutGrab });
            }
            return true;
        }
        public int MixingRun(int nCamID, string sDeviceNo = "", bool bWithOutGrab = false)
        {
            int nRetryCnt = 0;

            Stopwatch swTotal = new Stopwatch();
            Stopwatch swGrab = new Stopwatch();
            Stopwatch swInspection = new Stopwatch();
            Stopwatch swSave = new Stopwatch();

            swTotal.Start();

        StartSequence:
            m_CamView[nCamID].WaitForSaveComplete();

            m_CamView[nCamID].Clear();

            gData.SaveLog(string.Format("Mixing Start  Cam : {0} Retry Count : {1}", nCamID, nRetryCnt));

            int nResult = 0;

            stBlobResult result = new stBlobResult();

            try
            {
                // ******************************************************
                //  카메라 그랩
                // ******************************************************
                if (!bWithOutGrab)
                {
                    swGrab.Restart();
                    nResult = gVis.Cam[nCamID].GrabOne();

                    if (nResult != 1)
                    {
                        nRetryCnt++;
                        if (nRetryCnt < 3)
                        {
                            gData.SaveLog(string.Format("Camera Grab Fail   Cam : {0} Retry Count : {1}", nCamID, nRetryCnt));
                            goto StartSequence;
                        }
                        else
                        {
                            gData.SaveLog(string.Format("Camera Grab Fail   Cam : {0}", nCamID));
                            result.Result = 2;
                            goto FinishSequence;
                        }
                    }

                    swGrab.Stop();

                    var grabResult = gVis.Cam[nCamID].GetGrabResult();
                    Cognex[nCamID].SetImage(grabResult.buffer, grabResult.Width, grabResult.Height, (RotateFlipType)gVis.CamInfo[nCamID].Flip);
                }
                else
                {
                    nResult = 1;
                }

                m_CamView[nCamID].BitmapImage = Cognex[nCamID].GetBitmapImage();

                swInspection.Restart();

                // ******************************************************
                //  혼입 검사
                // ******************************************************
                stBlobResult resutl = FindBlob(nCamID);

                if (resutl.Result != 1)
                {
                    gData.SaveLog(string.Format("Mixing Blob Fail   Cam : {0}", nCamID));
                    result.Result = 3;
                    goto FinishSequence;
                }

                result = resutl;
            }
            catch
            {
                gData.SaveLog(string.Format("Fail   Cam : {0}", nCamID));
                result.Result = 2;
                goto FinishSequence;
            }

            result.Result = 1;

        FinishSequence:
            m_MixingResult = result;

            m_CamView[nCamID].Update();

            m_CamView[nCamID].WaitForUpdateComplete();

            swSave.Restart();

            if (!bWithOutGrab && result.Result != 2 && !gManu.MarkingTest)
            {
                m_CamView[nCamID].SaveImage((int)eInspType.Top, sDeviceNo, result.Result);
            }

            swSave.Stop();

            swTotal.Stop();
            gData.SaveLog($"Mixing Result {result.Result} Time : {swTotal.ElapsedMilliseconds}  Grab {swGrab.ElapsedMilliseconds}  Inspection {swInspection.ElapsedMilliseconds}  Save {swSave.ElapsedMilliseconds}");

            return result.Result;
        }
        /// <summary>
        /// AlreadyMarkRun 검사 쓰레드 시작
        /// </summary>
        /// <param name="camID"></param>
        /// <param name="deviceID"></param>
        /// <param name="isWithOutGrab"></param>
        /// <returns></returns>
        public bool StartAlreadyMarkRun(int camID, string deviceID = "", bool isWithOutGrab = false)
        {
            m_AlreadyMarkResult = new stAlreadyMarkResult();

            if (mThreadWorkers.TryGetValue(EProcessingID.AlreadyMark, out var worker))
            {
                worker.Queue.Add(new ProcessingParam { CamID = camID, DeviceID = deviceID, IsWithOutGrab = isWithOutGrab });
            }
            return true;
        }
        public int AlreadyMarkRun(int nCamID, string sDeviceNo = "", bool bWithOutGrab = false)
        {
            int nRetryCnt = 0;

            Stopwatch swTotal = new Stopwatch();
            Stopwatch swGrab = new Stopwatch();
            Stopwatch swInspection = new Stopwatch();
            Stopwatch swSave = new Stopwatch();

            swTotal.Start();

        StartSequence:
            m_CamView[nCamID].WaitForSaveComplete();

            m_CamView[nCamID].Clear();

            gData.SaveLog(string.Format("AlreadyMark Start  Cam : {0} Retry Count : {1}", nCamID, nRetryCnt));

            int nResult = 0;

            stAlreadyMarkResult result = new stAlreadyMarkResult();
            result.DecodeResult = new stIDResult();

            try
            {
                // ******************************************************
                //  카메라 그랩
                // ******************************************************
                if (!bWithOutGrab)
                {
                    swGrab.Restart();
                    nResult = gVis.Cam[nCamID].GrabOne();

                    if (nResult != 1)
                    {
                        nRetryCnt++;
                        if (nRetryCnt < 3)
                        {
                            gData.SaveLog(string.Format("Camera Grab Fail   Cam : {0} Retry Count : {1}", nCamID, nRetryCnt));
                            goto StartSequence;
                        }
                        else
                        {
                            gData.SaveLog(string.Format("Camera Grab Fail   Cam : {0}", nCamID));
                            result.Result = 2;
                            goto FinishSequence;
                        }
                    }

                    swGrab.Stop();

                    var grabResult = gVis.Cam[nCamID].GetGrabResult();
                    Cognex[nCamID].SetImage(grabResult.buffer, grabResult.Width, grabResult.Height, (RotateFlipType)gVis.CamInfo[nCamID].Flip);
                }
                else
                {
                    nResult = 1;
                }

                m_CamView[nCamID].BitmapImage = Cognex[nCamID].GetBitmapImage();

                swInspection.Restart();

                // ******************************************************
                //  바코드 중복 마킹 검사
                // ******************************************************
                result.DecodeResult = Cognex[nCamID].Decode(gVis.TeachInfo[nCamID].Decode_SearchROI);

                if (result.DecodeResult.Result != 1)
                {
                    result.Result = 1;
                    m_CamView[nCamID].DrawText(string.Format("Already Marked PASS"), 1, 1, m_nTextSize[nCamID], Color.Lime);
                    gData.SaveLog(string.Format("BarcodeExistCheck OK   Cam : {0}", nCamID));
                }
                else
                {
                    m_CamView[nCamID].DrawPoligon(Color.Red, result.DecodeResult.PolygonPoints);
                    m_CamView[nCamID].DrawText(string.Format("Already Marked {0}", result.DecodeResult.Decode), 1, 1, m_nTextSize[nCamID], Color.Red);
                    result.Result = 3;
                }

                swInspection.Stop();
            }
            catch
            {
                gData.SaveLog(string.Format("Fail Cam : {0}", nCamID));
                result.Result = 2;
                goto FinishSequence;
            }

        FinishSequence:
            if (!bWithOutGrab && result.Result == 3 && gMC.Window != WindowID.ID_CAMERA)
                SetModuleImage(sDeviceNo, gVis.TeachInfo[nCamID].Model_CropROI);

            m_AlreadyMarkResult = result;

            m_CamView[nCamID].Update();

            m_CamView[nCamID].WaitForUpdateComplete();

            swSave.Restart();

            if (!bWithOutGrab && result.Result == 3 && gMC.Window != WindowID.ID_CAMERA)
            {
                m_CamView[nCamID].SaveImage((int)eInspType.Align, sDeviceNo, result.Result);
            }

            swSave.Stop();

            swTotal.Stop();
            gData.SaveLog($"AlreadyMark Result {result.Result} Time : {swTotal.ElapsedMilliseconds}  Grab {swGrab.ElapsedMilliseconds}  Inspection {swInspection.ElapsedMilliseconds}  Save {swSave.ElapsedMilliseconds}");

            return result.Result;
        }
        /// <summary>
        /// EdgeAlignRun 검사 쓰레드 시작
        /// </summary>
        /// <param name="camID"></param>
        /// <param name="deviceID"></param>
        /// <param name="isWithOutGrab"></param>
        /// <returns></returns>
        public bool StartEdgeAlignRun(int camID, string deviceID = "", bool isWithOutGrab = false)
        {
            m_AlignResult = new stAlignResult();

            if (mThreadWorkers.TryGetValue(EProcessingID.EdgeAlign, out var worker))
            {
                worker.Queue.Add(new ProcessingParam { CamID = camID, DeviceID = deviceID, IsWithOutGrab = isWithOutGrab });
            }
            return true;
        }
        public int EdgeAlignRun(int nCamID, string sDeviceNo = "", bool bWithOutGrab = false)
        {
            int nRetryCnt = 0;

            Stopwatch swTotal = new Stopwatch();
            Stopwatch swGrab = new Stopwatch();
            Stopwatch swInspection = new Stopwatch();
            Stopwatch swSave = new Stopwatch();

            swTotal.Start();

        StartSequence:
            m_CamView[nCamID].WaitForSaveComplete();

            m_CamView[nCamID].Clear();

            gData.SaveLog(string.Format("EdgeAlign Start  Cam : {0} Retry Count : {1}", nCamID, nRetryCnt));

            int nResult = 0;

            stAlignResult result = new stAlignResult();
            result.MarkResult = new stMarkResult[2];
            result.BlobResult = new stBlobResult();
            result.UnitResult = new stUnitLineResult();

            try
            {
                // ******************************************************
                //  카메라 그랩
                // ******************************************************
                if (!bWithOutGrab)
                {
                    swGrab.Restart();
                    nResult = gVis.Cam[nCamID].GrabOne();

                    if (nResult != 1)
                    {
                        nRetryCnt++;
                        if (nRetryCnt < 3)
                        {
                            gData.SaveLog(string.Format("Camera Grab Fail   Cam : {0} Retry Count : {1}", nCamID, nRetryCnt));
                            goto StartSequence;
                        }
                        else
                        {
                            gData.SaveLog(string.Format("Camera Grab Fail   Cam : {0}", nCamID));
                            result.Result = 2;
                            goto FinishSequence;
                        }
                    }

                    swGrab.Stop();

                    var grabResult = gVis.Cam[nCamID].GetGrabResult();
                    Cognex[nCamID].SetImage(grabResult.buffer, grabResult.Width, grabResult.Height, (RotateFlipType)gVis.CamInfo[nCamID].Flip);
                }
                else
                {
                    nResult = 1;
                }

                m_CamView[nCamID].BitmapImage = Cognex[nCamID].GetBitmapImage();

                swInspection.Restart();
                // ******************************************************
                //  유무 검사
                // ******************************************************
                if (gVis.UseModuleExist)
                {
                    result.BlobResult = FindBlob(nCamID);

                    if (result.BlobResult.Result != 1)
                    {
                        gData.SaveLog(string.Format("EdgeAlign Blob Fail   Cam : {0}", nCamID));
                        result.Result = 6;
                        goto FinishSequence;
                    }
                }
                // ******************************************************
                //  매칭 검사
                // ******************************************************
                if (gVis.UseRefMatching)
                {
                    result.MarkResult[(int)eModelID.Align] = ReferenceMatching(nCamID, (int)eModelID.Align, bWithOutGrab);

                    if (result.MarkResult[(int)eModelID.Align].Result != 1)
                    {
                        gData.SaveLog(string.Format("EdgeAlign Matching Fail   Cam : {0}", nCamID));
                        result.Result = 3;
                        goto FinishSequence;
                    }
                }
                if (gVis.UseXY2LineResult && gVis.UseRefMatching2)
                {
                    result.MarkResult[(int)eModelID.Align2] = ReferenceMatching(nCamID, (int)eModelID.Align2, bWithOutGrab);

                    if (result.MarkResult[(int)eModelID.Align2].Result != 1)
                    {
                        gData.SaveLog(string.Format("EdgeAlign Matching Fail   Cam : {0}", nCamID));
                        result.Result = 3;
                        goto FinishSequence;
                    }
                }

                // ******************************************************
                //  얼라인 검사
                // ******************************************************
                if (gVis.UseRefMatching)
                {
                    result.UnitResult = EdgeAlign(nCamID,
                    result.MarkResult[(int)eModelID.Align].X,
                    result.MarkResult[(int)eModelID.Align].Y,
                    gVis.UseRefMatching2 ? result.MarkResult[(int)eModelID.Align2].X : result.MarkResult[(int)eModelID.Align].X,
                    gVis.UseRefMatching2 ? result.MarkResult[(int)eModelID.Align2].Y : result.MarkResult[(int)eModelID.Align].Y);
                }
                else
                {
                    result.UnitResult = EdgeAlign(nCamID);
                }

                if (result.UnitResult.Result != 1)
                {
                    nRetryCnt++;
                    if (gSet.Retry_Vision != 0 && nRetryCnt < gSet.Retry_Vision)
                    {
                        gData.SaveLog(string.Format("EdgeAlign Align Fail   Cam : {0} Retry Count : {1}", nCamID, nRetryCnt));
                        goto StartSequence;
                    }
                    else
                    {
                        gData.SaveLog(string.Format("EdgeAlign Align Fail   Cam : {0}", nCamID));
                        result.Result = 3;
                        goto FinishSequence;
                    }
                }

                swInspection.Stop();
                result.Result = 1;
            }
            catch
            {
                gData.SaveLog(string.Format("Fail Cam : {0}", nCamID));
                result.Result = 2;
                goto FinishSequence;
            }

        FinishSequence:
            if (!bWithOutGrab && result.Result == 6 && gMC.Window != WindowID.ID_CAMERA)
                SetModuleImage(sDeviceNo, gVis.TeachInfo[nCamID].Model_CropROI);

            m_AlignResult = result;

            m_CamView[nCamID].Update();

            m_CamView[nCamID].WaitForUpdateComplete();

            swSave.Restart();

            if (!bWithOutGrab && !gManu.MarkingTest && (result.Result != 2 && result.Result != 6))
            {
                m_CamView[nCamID].SaveImage((int)eInspType.Align, sDeviceNo, result.Result);
            }

            swSave.Stop();

            swTotal.Stop();
            gData.SaveLog($"Edge Align Result {result.Result} Time : {swTotal.ElapsedMilliseconds}  Grab {swGrab.ElapsedMilliseconds}  Inspection {swInspection.ElapsedMilliseconds}  Save {swSave.ElapsedMilliseconds}");

            return result.Result;
        }

        public stUnitLineResult EdgeAlign(int nCamID, double dOffsetX = 0, double dOffsetY = 0, double dOffset2X = 0, double dOffset2Y = 0)
        {
            stUnitLineResult UnitLineResult = new stUnitLineResult();
            int nLineCnt = 4;
            stLineResult[] nResult = new stLineResult[4];
            UnitLineResult.LineResult = new stLineResult[4];
            Color[] ColorResultText = new Color[] { Color.Lime, Color.Lime, Color.Lime, Color.Lime };

            try
            {
                // ******************************************************
                //  라인 검사
                // ******************************************************
                for (int i = 0; i < nLineCnt; i++)
                {
                    if (!gVis.UseXY2LineResult && (i == 2 || i == 3))
                    {
                        nResult[i].Result = 1;
                        continue;
                    }
                    RectangleF roi = gVis.TeachInfo[nCamID].EdgeLine[i].SearchROI;

                    if (i == 0 || i == 1)
                        roi.Offset((float)(dOffsetX / gVis.CamInfo[nCamID].ResolutionX), (float)(dOffsetY / gVis.CamInfo[nCamID].ResolutionY));
                    else
                    {
                        if (gVis.UseRefMatching2)
                            roi.Offset((float)(dOffset2X / gVis.CamInfo[nCamID].ResolutionX), (float)(dOffset2Y / gVis.CamInfo[nCamID].ResolutionY));
                        else
                            roi.Offset((float)(dOffsetX / gVis.CamInfo[nCamID].ResolutionX), (float)(dOffsetY / gVis.CamInfo[nCamID].ResolutionY));
                    }

                    m_CamView[nCamID].DrawRect(roi, Color.Magenta);

                    nResult[i] = Cognex[nCamID].FindLine(
                          gVis.TeachInfo[nCamID].EdgeLine[i].EdgeDir,
                          gVis.TeachInfo[nCamID].EdgeLine[i].CaliperCount,
                          gVis.TeachInfo[nCamID].EdgeLine[i].EdgePolarity,
                          roi,
                          gVis.TeachInfo[nCamID].EdgeLine[i].Threshold,
                          gVis.TeachInfo[nCamID].EdgeLine[i].IgnoreEdge,
                          gVis.TeachInfo[nCamID].EdgeLine[i].X0Thresh);

                    if (nResult[i].Result == 1)
                    {
                        m_CamView[nCamID].DrawLine(Color.Magenta, (float)nResult[i].LineStartX, (float)nResult[i].LineStartY, (float)nResult[i].LineEndX, (float)nResult[i].LineEndY);
                    }
                }

                if (gVis.UseXY2LineResult)
                {
                    UnitLineResult.T = ((nResult[1].T + nResult[3].T) / 2) * -1;
                    UnitLineResult.Result = nResult[0].Result + nResult[1].Result + nResult[2].Result + nResult[3].Result;
                }
                else
                {
                    UnitLineResult.T = nResult[1].T * -1;
                    UnitLineResult.Result = nResult[0].Result + nResult[1].Result + nResult[2].Result + nResult[3].Result;
                }

                string sResult = "";
                string sResultLintT = "";
                string sResultLintT2 = "";
                string sResultSize = "";

                UnitLineResult.LineResult = nResult;

                if (UnitLineResult.Result == nLineCnt)
                {
                    PointF pA1 = new PointF((float)nResult[0].LineStartX, (float)nResult[0].LineStartY);
                    PointF pA2 = new PointF((float)nResult[0].LineEndX, (float)nResult[0].LineEndY);
                    PointF pB1 = new PointF((float)nResult[1].LineStartX, (float)nResult[1].LineStartY);
                    PointF pB2 = new PointF((float)nResult[1].LineEndX, (float)nResult[1].LineEndY);
                    PointF pIntersect = new PointF();

                    if (GetIntersectPoint(pA1, pA2, pB1, pB2, ref pIntersect) == false)
                    {
                        UnitLineResult.Result = 2;
                        goto FailDisplay;
                    }

                    UnitLineResult.X = pIntersect.X;
                    UnitLineResult.Y = pIntersect.Y;

                    m_CamView[nCamID].DrawLine(Color.Magenta,
                        (float)UnitLineResult.X - 30,
                        (float)UnitLineResult.Y,
                        (float)UnitLineResult.X + 30,
                        (float)UnitLineResult.Y, 2);

                    m_CamView[nCamID].DrawLine(Color.Magenta,
                        (float)UnitLineResult.X,
                        (float)UnitLineResult.Y - 30,
                        (float)UnitLineResult.X,
                        (float)UnitLineResult.Y + 30, 2);

                    if (gMC.Window == WindowID.ID_CAMERA)
                    {
                        gFrm.CamView.MarkResult = new stMarkResult { X = UnitLineResult.X, Y = UnitLineResult.Y };
                    }

                    if (gVis.UseXY2LineResult)
                    {
                        pA1 = new PointF((float)nResult[2].LineStartX, (float)nResult[2].LineStartY);
                        pA2 = new PointF((float)nResult[2].LineEndX, (float)nResult[2].LineEndY);
                        pB1 = new PointF((float)nResult[3].LineStartX, (float)nResult[3].LineStartY);
                        pB2 = new PointF((float)nResult[3].LineEndX, (float)nResult[3].LineEndY);
                        pIntersect = new PointF();

                        if (GetIntersectPoint(pA1, pA2, pB1, pB2, ref pIntersect) == false && gVis.UseXY2LineResult)
                        {
                            UnitLineResult.Result = 2;
                            goto FailDisplay;
                        }

                        UnitLineResult.X2 = pIntersect.X;
                        UnitLineResult.Y2 = pIntersect.Y;

                        if (gVis.TeachInfo[nCamID].IntersectPointDistSpec != 0)
                        {
                            double x = Math.Abs(UnitLineResult.X2 - UnitLineResult.X);
                            double y = Math.Abs(UnitLineResult.Y2 - UnitLineResult.Y);

                            UnitLineResult.IntersectPointDist = Math.Abs(Math.Sqrt(Math.Pow(x, 2) + Math.Pow(y, 2)) * gVis.CamInfo[nCamID].ResolutionX);

                            sResultSize = $"Intersections Dist. {UnitLineResult.IntersectPointDist:F3}";
                        }

                        m_CamView[nCamID].DrawLine(Color.Magenta,
                            (float)UnitLineResult.X2 - 30,
                            (float)UnitLineResult.Y2,
                            (float)UnitLineResult.X2 + 30,
                            (float)UnitLineResult.Y2, 2);

                        m_CamView[nCamID].DrawLine(Color.Magenta,
                            (float)UnitLineResult.X2,
                            (float)UnitLineResult.Y2 - 30,
                            (float)UnitLineResult.X2,
                            (float)UnitLineResult.Y2 + 30, 2);

                        m_CamView[nCamID].DrawLine(Color.Lime,
                            (float)UnitLineResult.X,
                            (float)UnitLineResult.Y,
                            (float)UnitLineResult.X2,
                            (float)UnitLineResult.Y2);

                        sResultLintT2 = string.Format("X2T {0:F2} Y2T {1:F2}", UnitLineResult.LineResult[2].T + 90, UnitLineResult.LineResult[3].T);
                    }

                    sResult = string.Format("X {0:F3} Y {1:F3} T {2:F3}",
                            (gVis.TeachInfo[nCamID].LineOriginPos.X - UnitLineResult.X) * gVis.CamInfo[nCamID].ResolutionX * -1,
                            (gVis.TeachInfo[nCamID].LineOriginPos.Y - UnitLineResult.Y) * gVis.CamInfo[nCamID].ResolutionY,
                            UnitLineResult.T);

                    sResultLintT = string.Format("X1T {0:F2} Y1T {1:F2}", UnitLineResult.LineResult[0].T + 90, UnitLineResult.LineResult[1].T);

                    UnitLineResult.X = Convert.ToDouble(((gVis.TeachInfo[nCamID].LineOriginPos.X - UnitLineResult.X) * gVis.CamInfo[nCamID].ResolutionX * -1).ToString("F3"));
                    UnitLineResult.Y = Convert.ToDouble(((gVis.TeachInfo[nCamID].LineOriginPos.Y - UnitLineResult.Y) * gVis.CamInfo[nCamID].ResolutionY).ToString("F3"));

                    double dIntersectPointDist = Math.Sqrt(Math.Pow(gDevice.XSize, 2) + Math.Pow(gDevice.YSize, 2));

                    if (Math.Abs(UnitLineResult.X) > gVis.TeachInfo[nCamID].LineSpec.X)
                    {
                        gData.SaveLog(string.Format("Spec X Fail   Cam : {0}  Fail : {1}", nCamID, UnitLineResult.X));
                        UnitLineResult.Result = 4;
                        ColorResultText[0] = Color.Red;
                        goto FailDisplay;
                    }
                    else if (Math.Abs(UnitLineResult.Y) > gVis.TeachInfo[nCamID].LineSpec.Y)
                    {
                        gData.SaveLog(string.Format("Spec Y Fail   Cam : {0}  Fail : {1}", nCamID, UnitLineResult.Y));
                        UnitLineResult.Result = 4;
                        ColorResultText[0] = Color.Red;
                        goto FailDisplay;
                    }
                    else if (gVis.TeachInfo[nCamID].LineSpec.T != 0 && Math.Abs(UnitLineResult.T) > gVis.TeachInfo[nCamID].LineSpec.T)
                    {
                        gData.SaveLog(string.Format("Spec T Fail   Cam : {0}  Y Fail : {1}", nCamID, UnitLineResult.T));
                        UnitLineResult.Result = 4;
                        ColorResultText[0] = Color.Red;
                        goto FailDisplay;
                    }
                    else if (gVis.TeachInfo[nCamID].LineCompareTSpec != 0
                            && Math.Abs(UnitLineResult.LineResult[0].T + 90 - UnitLineResult.LineResult[1].T) > gVis.TeachInfo[nCamID].LineCompareTSpec)
                    {
                        gData.SaveLog(string.Format("Line Compare T Spec T Fail   Cam : {0}  T Fail : {1},{2}", nCamID, UnitLineResult.LineResult[0].T + 90, UnitLineResult.LineResult[1].T));
                        UnitLineResult.Result = 5;
                        ColorResultText[1] = Color.Red;
                        goto FailDisplay;
                    }
                    else if (gVis.UseXY2LineResult && gVis.TeachInfo[nCamID].LineCompareTSpec != 0
                            && Math.Abs(UnitLineResult.LineResult[2].T + 90 - UnitLineResult.LineResult[3].T) > gVis.TeachInfo[nCamID].LineCompareTSpec)
                    {
                        gData.SaveLog(string.Format("Line Compare T Spec T Fail   Cam : {0}  T2 Fail : {1},{2}", nCamID, UnitLineResult.LineResult[2].T + 90, UnitLineResult.LineResult[3].T));
                        UnitLineResult.Result = 5;
                        ColorResultText[2] = Color.Red;
                        goto FailDisplay;
                    }
                    else if (gVis.UseXY2LineResult && gVis.TeachInfo[nCamID].IntersectPointDistSpec != 0 && Math.Abs(UnitLineResult.IntersectPointDist - dIntersectPointDist) > gVis.TeachInfo[nCamID].IntersectPointDistSpec)
                    {
                        gData.SaveLog(string.Format("IntersectPointDist Spec Over Cam : {0}  Size : {1}", nCamID, UnitLineResult.IntersectPointDist));
                        UnitLineResult.Result = 6;
                        ColorResultText[3] = Color.Red;
                        goto FailDisplay;
                    }
                    else if ((double.IsNaN(UnitLineResult.X) || double.IsNaN(UnitLineResult.Y) || double.IsNaN(UnitLineResult.T)))
                    {
                        gData.SaveLog(string.Format("Align Fail NaN  Cam : {0}  X  : {1}  Y  : {2}", nCamID, UnitLineResult.X, UnitLineResult.Y));
                        UnitLineResult.Result = 4;
                        ColorResultText[0] = Color.Red;
                        goto FailDisplay;
                    }

                    UnitLineResult.Result = 1;
                }
                else
                {
                    gData.SaveLog(string.Format("Spec Y Fail   Cam : {0}  Top : {1}  Side : {2}", nCamID, nResult[0].Result, nResult[1].Result));
                    UnitLineResult.Result = 3;
                    goto FailDisplay;
                }

                // ******************************************************
                //  검사 OK 디스플레이 - 메인
                // ******************************************************

                if (gVis.UseDisplayResult)
                {
                    m_CamView[nCamID].DrawText(sResult, 1, 1, m_nTextSize[nCamID], ColorResultText[0]);

                    if (gVis.TeachInfo[nCamID].LineCompareTSpec != 0)
                    {
                        m_CamView[nCamID].DrawText(sResultLintT, 1, 50, m_nTextSize[nCamID], ColorResultText[1]);

                        if (gVis.UseXY2LineResult)
                            m_CamView[nCamID].DrawText(sResultLintT2, 1, 100, m_nTextSize[nCamID], ColorResultText[2]);
                    }
                    if (gVis.UseXY2LineResult && gVis.TeachInfo[nCamID].IntersectPointDistSpec != 0)
                    {
                        m_CamView[nCamID].DrawText(sResultSize, 1, 150, m_nTextSize[nCamID], ColorResultText[3]);
                    }
                }
                return UnitLineResult;

            FailDisplay:
                // ******************************************************
                //  검사 실패 디스플레이 - 메인
                // ******************************************************
                string sFailType = "";

                if (UnitLineResult.Result == 2) sFailType = "Intersect Fail";
                else if (UnitLineResult.Result == 3) sFailType = "Find Fail";
                else if (UnitLineResult.Result == 4) sFailType = "Spec Over";
                else if (UnitLineResult.Result == 5) sFailType = "Compare T Over";
                else if (UnitLineResult.Result == 6) sFailType = "Intersections Over";

                // ******************************************************
                //  검사 실패 디스플레이 - 티칭
                // ******************************************************
                m_CamView[nCamID].DrawText(sFailType, gVis.CamInfo[nCamID].Width / 2 + 50, 1, m_nTextSize[nCamID], Color.Red);

                m_CamView[nCamID].DrawText(sResult, 1, 1, m_nTextSize[nCamID], ColorResultText[0]);

                if (gVis.TeachInfo[nCamID].LineCompareTSpec != 0)
                {
                    m_CamView[nCamID].DrawText(sResultLintT, 1, 50, m_nTextSize[nCamID], ColorResultText[1]);

                    if (gVis.UseXY2LineResult)
                        m_CamView[nCamID].DrawText(sResultLintT2, 1, 100, m_nTextSize[nCamID], ColorResultText[2]);
                }
                if (gVis.UseXY2LineResult && gVis.TeachInfo[nCamID].IntersectPointDistSpec != 0)
                {
                    m_CamView[nCamID].DrawText(sResultSize, 1, 150, m_nTextSize[nCamID], ColorResultText[3]);
                }
                return UnitLineResult;
            }
            catch (Exception e)
            {
                Debug.Write("Edge Align Fail {0}", e.Message);
                UnitLineResult.Result = 2;
                return UnitLineResult;
            }
        }

        public stMarkResult ReferenceMatching(int nCamID, int nModelID, bool bTiltMode = false)
        {
            stMarkResult MatchResult = new stMarkResult();
            try
            {
                stMarkResult result = new stMarkResult();
                string sResult = "";

                result = Cognex[nCamID].Matching(nModelID, gVis.TeachInfo[nCamID].Match_SearchROI[nModelID]);

                if (result.Result != 1)
                {
                    MatchResult.Result = 3;
                    goto FailDisplay;
                }

                if (gMC.Window == WindowID.ID_CAMERA)
                {
                    gFrm.CamView.MarkResult = result;
                }

                MatchResult.score = result.score;
                MatchResult.PixelX = result.X;
                MatchResult.PixelY = result.Y;
                MatchResult.rt = result.rt;

                MatchResult.X = Convert.ToDouble(((gVis.TeachInfo[nCamID].OriginPos[nModelID].X - result.X) * -1 * gVis.CamInfo[nCamID].ResolutionX).ToString("F3"));
                MatchResult.Y = Convert.ToDouble(((gVis.TeachInfo[nCamID].OriginPos[nModelID].Y - result.Y) * -1 * gVis.CamInfo[nCamID].ResolutionY).ToString("F3"));

                sResult += string.Format("Match {0} X {1:F2} Y {2:F2} Score {3:F2}%", nModelID + 1, MatchResult.X, MatchResult.Y, result.score * 100);

                m_CamView[nCamID].DrawRect(result.rt, Color.Lime);

                if (result.score < gVis.TeachInfo[nCamID].Score)
                {
                    gData.SaveLog(string.Format("Match Fail   Cam : {0}  Score Fail : {1}", nCamID, result.score));
                    MatchResult.Result = 3;
                    goto FailDisplay;
                }
                else if (Math.Abs(MatchResult.X) > gVis.TeachInfo[nCamID].Spec.X)
                {
                    gData.SaveLog(string.Format("Spec X Fail   Cam : {0}  X : {1}", nCamID, MatchResult.X));
                    MatchResult.Result = 4;
                    goto FailDisplay;
                }
                else if (Math.Abs(MatchResult.Y) > gVis.TeachInfo[nCamID].Spec.Y)
                {
                    gData.SaveLog(string.Format("Spec Y Fail   Cam : {0}  Y : {1}", nCamID, MatchResult.Y));
                    MatchResult.Result = 4;
                    goto FailDisplay;
                }
                else if ((double.IsNaN(MatchResult.X) || double.IsNaN(MatchResult.Y)))
                {
                    gData.SaveLog(string.Format("Align Fail NaN  Cam : {0}  X : {1}  Y : {2}", nCamID, MatchResult.X, MatchResult.Y));
                    MatchResult.Result = 4;
                    goto FailDisplay;
                }

                MatchResult.Result = 1;

                //******************************************************
                // 결과 디스플레이
                //******************************************************
                if (gVis.UseDisplayResult && gMC.Window == WindowID.ID_CAMERA)
                {
                    m_CamView[nCamID].DrawLine(Color.Cyan,
                        (float)gVis.TeachInfo[nCamID].OriginPos[nModelID].X - 20,
                        (float)gVis.TeachInfo[nCamID].OriginPos[nModelID].Y,
                        (float)gVis.TeachInfo[nCamID].OriginPos[nModelID].X + 20,
                        (float)gVis.TeachInfo[nCamID].OriginPos[nModelID].Y, 2);

                    m_CamView[nCamID].DrawLine(Color.Cyan,
                        (float)gVis.TeachInfo[nCamID].OriginPos[nModelID].X,
                        (float)gVis.TeachInfo[nCamID].OriginPos[nModelID].Y - 20,
                        (float)gVis.TeachInfo[nCamID].OriginPos[nModelID].X,
                        (float)gVis.TeachInfo[nCamID].OriginPos[nModelID].Y + 20, 2);

                    m_CamView[nCamID].DrawText(sResult, gVis.CamInfo[nCamID].Width / 2 - 130, 50 + nModelID * 50, m_nTextSize[nCamID], Color.Lime);
                }

                return MatchResult;


            FailDisplay:
                // ******************************************************
                //  검사 실패 디스플레이 - 메인
                // ******************************************************
                string sFailType = "";

                if (MatchResult.Result == 3) sFailType = "Match Fail";
                else if (MatchResult.Result == 4) sFailType = "Spec Over";
                else if (MatchResult.Result == 5) sFailType = "Score Fail";

                m_CamView[nCamID].DrawText(string.Format("{0} {1}", sFailType, sResult), 1, 50 + nModelID * 50, m_nTextSize[nCamID], Color.Red);
                return MatchResult;
            }
            catch
            {
                MatchResult.Result = 3;
                return MatchResult;
            }

        }

        /// <summary>
        /// 라인의 기울기 a
        /// 라인의 y절편 b
        /// </summary>
        public bool GetLineCoef(double x1, double y1, double x2, double y2, ref double a, ref double b)
        {
            try
            {
                if (x2 != x1)
                    a = (y2 - y1) / (x2 - x1);

                b = y1 - (a) * x1;
                return true;
            }
            catch
            {
                return false;
            }
        }
        /// <summary>
        /// 2 라인 교차점
        /// </summary>
        public bool GetIntersectPoint(PointF Line1P1, PointF Line1P2, PointF Line2P1, PointF Line2P2, ref PointF InterrestP)
        {
            double a = 0;
            double b = 0;

            if (!GetLineCoef(Line1P1.X, Line1P1.Y, Line1P2.X, Line1P2.Y, ref a, ref b)) return false;

            if (a != 0)
                Line1P1.X = (float)(-b / a);

            Line1P1.Y = 0;

            if (!GetLineCoef(Line2P1.X, Line2P1.Y, Line2P2.X, Line2P2.Y, ref a, ref b)) return false;

            Line2P1.X = 0;
            Line2P1.Y = (float)(a * 0 + b);

            double t;
            double s;
            double under = (Line2P2.Y - Line2P1.Y) * (Line1P2.X - Line1P1.X) - (Line2P2.X - Line2P1.X) * (Line1P2.Y - Line1P1.Y);
            if (under == 0) return false;

            double _t = (Line2P2.X - Line2P1.X) * (Line1P1.Y - Line2P1.Y) - (Line2P2.Y - Line2P1.Y) * (Line1P1.X - Line2P1.X);
            double _s = (Line1P2.X - Line1P1.X) * (Line1P1.Y - Line2P1.Y) - (Line1P2.Y - Line1P1.Y) * (Line1P1.X - Line2P1.X);

            t = _t / under;
            s = _s / under;

            //if (t < 0.0 || t > 1.0 || s < 0.0 || s > 1.0) return false;
            if (_t == 0 && _s == 0) return false;

            InterrestP.X = (float)(Line1P1.X + t * (Line1P2.X - Line1P1.X));
            InterrestP.Y = (float)(Line1P1.Y + t * (Line1P2.Y - Line1P1.Y));

            return true;
        }
        public stBlobResult FindBlob(int nCamID, double dOffsetX = 0, double dOffsetY = 0)
        {
            stBlobResult BlobResult = new stBlobResult();
            try
            {
                string sResult = "";
                // ******************************************************
                //  블랍 검사
                // ******************************************************
                BlobResult = Cognex[nCamID].Blob(gVis.TeachInfo[nCamID].Blob.SearchROI,
                    gVis.TeachInfo[nCamID].Blob.Threshold,
                    (float)(dOffsetX / gVis.CamInfo[nCamID].ResolutionX),
                    (float)(dOffsetY / gVis.CamInfo[nCamID].ResolutionY),
                    (int)gVis.TeachInfo[nCamID].Blob.Polarity);

                if (BlobResult.Result == 1)
                {
                    sResult += string.Format("Area {0}", BlobResult.Results[0].Area);

                    if (BlobResult.Results[0].Area < gVis.TeachInfo[nCamID].Blob.Area_Min)
                        BlobResult.Result = 4;
                    else if (nCamID == (int)eCam.Top &&
                        (BlobResult.Results[0].Area < gVis.TeachInfo[nCamID].Blob.OKArea_Min || BlobResult.Results[0].Area > gVis.TeachInfo[nCamID].Blob.OKArea_Max))
                        BlobResult.Result = 4;

                    m_CamView[nCamID].DrawPoligon(BlobResult.Result == 1 ? Color.Lime : Color.Red, BlobResult.Results[0].PolygonPoints);

                    if (gVis.UseDisplayResult)
                        m_CamView[nCamID].DrawText(sResult, (float)BlobResult.Results[0].X, (float)BlobResult.Results[0].Y - 150, m_nTextSize[nCamID], BlobResult.Result == 1 ? Color.Lime : Color.Red);
                }
                else
                {
                    m_CamView[nCamID].DrawRect(gVis.TeachInfo[nCamID].Blob.SearchROI, Color.Red);
                    m_CamView[nCamID].DrawText("Not Found", (float)gVis.TeachInfo[nCamID].Blob.SearchROI.X, (float)gVis.TeachInfo[nCamID].Blob.SearchROI.Y - 150, m_nTextSize[nCamID], Color.Red);
                }
                return BlobResult;
            }
            catch
            {
                BlobResult.Result = 3;
                return BlobResult;
            }
        }
        /// <summary>
        /// DecodeRun 검사 쓰레드 시작
        /// </summary>
        /// <param name="camID"></param>
        /// <param name="alignResult"></param>
        /// <param name="deviceID"></param>
        /// <param name="isWithOutGrab"></param>
        /// <returns></returns>
        public bool StartDecodeRun(int camID, stAlignResult alignResult, string deviceID = "", bool isWithOutGrab = false)
        {
            m_DecodeResult = new stDecodeResult();

            if (mThreadWorkers.TryGetValue(EProcessingID.Decode, out var worker))
            {
                worker.Queue.Add(new ProcessingParam { CamID = camID, AlignResult = alignResult, DeviceID = deviceID, IsWithOutGrab = isWithOutGrab });
            }
            return true;
        }
        public int DecodeRun(int nCamID, stAlignResult AlignResult, string sDeviceNo = "", bool bWithOutGrab = false)
        {
            int nRetryCnt = 0;

            Stopwatch swTotal = new Stopwatch();
            Stopwatch swGrab = new Stopwatch();
            Stopwatch swInspection = new Stopwatch();
            Stopwatch swSave = new Stopwatch();

            swTotal.Start();

        StartSequence:
            m_CamView[nCamID].WaitForSaveComplete();

            m_CamView[nCamID].Clear();

            gData.SaveLog(string.Format("Decode Start  Cam : {0} Retry Count : {1}", nCamID, nRetryCnt));

            int nResult = 0;

            stDimensionResult DimensionResult = new stDimensionResult();
            stDecodeResult result = new stDecodeResult();
            result.AlignResult = AlignResult;
            result.DecodeResult = new stIDResult();

            try
            {
                // ******************************************************
                //  카메라 그랩
                // ******************************************************
                if (!bWithOutGrab)
                {
                    swGrab.Restart();
                    nResult = gVis.Cam[nCamID].GrabOne();

                    if (nResult != 1)
                    {
                        nRetryCnt++;
                        if (nRetryCnt < 3)
                        {
                            gData.SaveLog(string.Format("Camera Grab Fail   Cam : {0} Retry Count : {1}", nCamID, nRetryCnt));
                            goto StartSequence;
                        }
                        else
                        {
                            gData.SaveLog(string.Format("Camera Grab Fail   Cam : {0}", nCamID));
                            result.Result = 2;
                            goto FinishSequence;
                        }
                    }

                    swGrab.Stop();

                    var grabResult = gVis.Cam[nCamID].GetGrabResult();
                    Cognex[nCamID].SetImage(grabResult.buffer, grabResult.Width, grabResult.Height, (RotateFlipType)gVis.CamInfo[nCamID].Flip);
                }
                else
                {
                    nResult = 1;
                }

                m_CamView[nCamID].BitmapImage = Cognex[nCamID].GetBitmapImage();

                swInspection.Restart();

                // ******************************************************
                //  디코딩 검사
                // ******************************************************
                result.DecodeResult = Cognex[nCamID].Decode(gVis.TeachInfo[nCamID].Decode_SearchROI);

                // DataMatrix L 패턴 방향 계산
                if (result.DecodeResult.Result == 1 && gVis.UseDataMatrixOrientation)
                {
                    result.DecodeResult.DataMatrixOrientation = CalculateDataMatrixOrientation(result.DecodeResult.T);
                }

                if (result.DecodeResult.Result != 1)
                {
                    nRetryCnt++;
                    if (gSet.Retry_Vision != 0 && nRetryCnt < gSet.Retry_Vision)
                    {
                        gData.SaveLog(string.Format("Result Fail   Cam : {0} Retry Count : {1}", nCamID, nRetryCnt));
                        goto StartSequence;
                    }
                    else
                    {
                        result.Result = 3;

                        m_CamView[nCamID].DrawText(string.Format("BCR Reading Fail"), 1, 1, m_nTextSize[nCamID], Color.Red);
                        gData.SaveLog(string.Format("Decode Fail   Cam : {0}", nCamID));

                        goto FinishSequence;
                    }
                }
                else
                {
                    m_CamView[nCamID].DrawPoligon(Color.Lime, result.DecodeResult.PolygonPoints);

                    if (gVis.UseDisplayResult)
                    {
                        m_CamView[nCamID].DrawText(string.Format("{0}", result.DecodeResult.Decode), 1, 1, m_nTextSize[nCamID], Color.Lime);
                    }

                    if (nCamID == (int)eCam.Marking)
                    {
                        result.DecodeResult.SizeX = Math.Sqrt(Math.Pow(result.DecodeResult.PolygonPoints[0].X - result.DecodeResult.PolygonPoints[3].X, 2) + Math.Pow(result.DecodeResult.PolygonPoints[0].Y - result.DecodeResult.PolygonPoints[3].Y, 2)) * gVis.CamInfo[nCamID].ResolutionX;
                        result.DecodeResult.SizeY = Math.Sqrt(Math.Pow(result.DecodeResult.PolygonPoints[0].X - result.DecodeResult.PolygonPoints[1].X, 2) + Math.Pow(result.DecodeResult.PolygonPoints[0].Y - result.DecodeResult.PolygonPoints[1].Y, 2)) * gVis.CamInfo[nCamID].ResolutionY;

                        result.DecodeResult.SizeX = Math.Round(result.DecodeResult.SizeX, 2);
                        result.DecodeResult.SizeY = Math.Round(result.DecodeResult.SizeY, 2);

                        result.DecodeResult.SizeX += gVis.TeachInfo[nCamID].BarcodeSizeOffset.X;
                        result.DecodeResult.SizeY += gVis.TeachInfo[nCamID].BarcodeSizeOffset.Y;

                        double[] t = new double[4];

                        for (int i = 0; i < 4; i++)
                        {
                            var p1 = result.DecodeResult.PolygonPoints[i];
                            var p2 = result.DecodeResult.PolygonPoints[(i + 1) % 4];

                            t[i] = Math.Atan2(p1.Y - p2.Y, p1.X - p2.X) * gVis.RtoD;

                            while (t[i] <= -180) t[i] += 360;
                            while (t[i] > 180) t[i] -= 360;
                            while (t[i] <= -90) t[i] += 180;
                            while (t[i] > 90) t[i] -= 180;
                            while (t[i] <= -45) t[i] += 90;
                            while (t[i] > 45) t[i] -= 90;
                        }

                        var filtered = t.OrderBy(x => x).Skip(1).Take(2); // 최소, 최대 제거 후 중간 2개만 평균
                        double avgT = filtered.Average();

                        result.DecodeResult.T = avgT;
                        //result.DecodeResult.T = Math.Atan((result.DecodeResult.PolygonPoints[3].Y - result.DecodeResult.PolygonPoints[0].Y) / (result.DecodeResult.PolygonPoints[3].X - result.DecodeResult.PolygonPoints[0].X)) * gVis.RtoD;
                        result.DecodeResult.T += result.AlignResult.UnitResult.T;
                        result.DecodeResult.T = Math.Round(result.DecodeResult.T + gVis.TeachInfo[nCamID].Dimension.T, 3);
                        result.DecodeResult.T *= -1;

                        double dMasterCenterX = gVis.TeachInfo[nCamID].Decode_MasterROI.X + gVis.TeachInfo[nCamID].Decode_MasterROI.Width / 2;
                        double dMasterCenterY = gVis.TeachInfo[nCamID].Decode_MasterROI.Y + gVis.TeachInfo[nCamID].Decode_MasterROI.Height / 2;

                        result.DecodeResult.MasterROIX = Math.Abs(dMasterCenterX - result.DecodeResult.CenterX) * gVis.CamInfo[nCamID].ResolutionX;
                        result.DecodeResult.MasterROIY = Math.Abs(dMasterCenterY - result.DecodeResult.CenterY) * gVis.CamInfo[nCamID].ResolutionY;

                        // [수정] 각도의 절대값을 사용하여 양수/음수 방향 모두 NG 판정
                        if (Math.Abs(result.DecodeResult.T) > gVis.TeachInfo[nCamID].DimensionSpecT)
                        {
                            result.DecodeResult.Result = 3; // NG 처리
                            m_CamView[nCamID].DrawText(string.Format("BCR Size {0} X {1} Y {2} Angle {3}", "Angle Fail", result.DecodeResult.SizeX, result.DecodeResult.SizeY, result.DecodeResult.T), 1, 50, m_nTextSize[nCamID], Color.Red);
                        }
                        else if (gVis.TeachInfo[nCamID].BarcodeSizeSpec > 0 &&
                            Math.Abs(result.DecodeResult.SizeX - gVis.TeachInfo[nCamID].BarcodeSize.X) > gVis.TeachInfo[nCamID].BarcodeSizeSpec)
                        {
                            result.DecodeResult.Result = 3;
                            m_CamView[nCamID].DrawText(string.Format("BCR Size {0} X {1} Y {2} Angle {3}", "Size X Fail", result.DecodeResult.SizeX, result.DecodeResult.SizeY, result.DecodeResult.T), 1, 50, m_nTextSize[nCamID], Color.Red);
                        }
                        else if (gVis.TeachInfo[nCamID].BarcodeSizeSpec > 0 &&
                            Math.Abs(result.DecodeResult.SizeY - gVis.TeachInfo[nCamID].BarcodeSize.Y) > gVis.TeachInfo[nCamID].BarcodeSizeSpec)
                        {
                            result.DecodeResult.Result = 3;
                            m_CamView[nCamID].DrawText(string.Format("BCR Size {0} X {1} Y {2} Angle {3}", "Size Y Fail", result.DecodeResult.SizeX, result.DecodeResult.SizeY, result.DecodeResult.T), 1, 50, m_nTextSize[nCamID], Color.Red);
                        }
                        else if (gVis.UseMasterROI
                            && gVis.TeachInfo[nCamID].MasterROISpec.X != 0
                            && result.DecodeResult.MasterROIX > gVis.TeachInfo[nCamID].MasterROISpec.X)
                        {
                            result.DecodeResult.Result = 2;

                            m_CamView[nCamID].DrawRect(gVis.TeachInfo[nCamID].Decode_MasterROI, Color.Red);
                            m_CamView[nCamID].DrawText(string.Format("Master ROI X Over {0:F3}", result.DecodeResult.MasterROIX), 1, 50, m_nTextSize[nCamID], Color.Red);
                        }
                        else if (gVis.UseMasterROI
                            && gVis.TeachInfo[nCamID].MasterROISpec.Y != 0
                            && result.DecodeResult.MasterROIY > gVis.TeachInfo[nCamID].MasterROISpec.Y)
                        {
                            result.DecodeResult.Result = 2;

                            m_CamView[nCamID].DrawRect(gVis.TeachInfo[nCamID].Decode_MasterROI, Color.Red);
                            m_CamView[nCamID].DrawText(string.Format("Master ROI Y Over {0:F3}", result.DecodeResult.MasterROIY), 1, 50, m_nTextSize[nCamID], Color.Red);
                        }
                        else
                        {
                            if (gVis.UseDisplayResult)
                            {
                                m_CamView[nCamID].DrawText(string.Format("BCR W {0:F2} H {1:F2} Angle {2:F2}", result.DecodeResult.SizeX, result.DecodeResult.SizeY, result.DecodeResult.T), 1, 50, m_nTextSize[nCamID], Color.Lime);

                                if (gVis.UseMasterROI)
                                {
                                    m_CamView[nCamID].DrawRect(gVis.TeachInfo[nCamID].Decode_MasterROI, Color.Yellow);
                                    m_CamView[nCamID].DrawText(string.Format("Master X {0:F2} Y {1:F2}", result.DecodeResult.MasterROIX, result.DecodeResult.MasterROIY), 1, 100, m_nTextSize[nCamID], Color.Lime);
                                }
                            }

                            if (gVis.UseDataMatrixOrientation)
                            {
                                if (result.DecodeResult.DataMatrixOrientation != (int)gVis.ExpectedDataMatrixOrientation)
                                {
                                    gData.SaveLog(string.Format("[Vision] DataMatrix Orientation Mismatch - Expected: {0}, Detected: {1}",
                                        gVis.ExpectedDataMatrixOrientation,
                                        (eDataMatrixOrientation)result.DecodeResult.DataMatrixOrientation));
                                    result.DecodeResult.Result = 6;
                                }

                                if (gVis.UseDisplayResult)
                                {
                                    m_CamView[nCamID].DrawText(string.Format("L Pattern{0}: {1}°", result.DecodeResult.DataMatrixOrientation == (int)gVis.ExpectedDataMatrixOrientation ? "" : " NG", result.DecodeResult.DataMatrixOrientation * 90), 1, 150, m_nTextSize[nCamID], result.DecodeResult.DataMatrixOrientation == (int)gVis.ExpectedDataMatrixOrientation ? Color.Lime : Color.Red);
                                }
                            }

                        }

                        if (result.DecodeResult.Result != 1)
                        {
                            nRetryCnt++;
                            if (gSet.Retry_Vision != 0 && nRetryCnt < gSet.Retry_Vision)
                            {
                                gData.SaveLog(string.Format("Result Fail   Cam : {0} Retry Count : {1}", nCamID, nRetryCnt));
                                goto StartSequence;
                            }
                            else
                            {
                                result.Result = 4;
                                gData.SaveLog($"Decode Fail  SizeX : {result.DecodeResult.SizeX:F3}  SizeY : {result.DecodeResult.SizeY:F3}  Angle {result.DecodeResult.T:F2} MasterROIX : {result.DecodeResult.MasterROIX:F3}  MasterROIY : {result.DecodeResult.MasterROIY:F3}");
                                goto FinishSequence;
                            }
                        }
                    }
                }

                // ******************************************************
                //  치수 검사
                // ******************************************************
                if (result.DecodeResult.Result == 1)
                    DimensionResult = DimensionEdgeToBarcode(nCamID, result.AlignResult, result.DecodeResult);

                result.DecodeResult.X = DimensionResult.Distance[0];
                result.DecodeResult.Y = DimensionResult.Distance[1];
                result.DecodeResult.X2 = DimensionResult.Distance[2];
                result.DecodeResult.Y2 = DimensionResult.Distance[3];

                result.DecodeResult.Result = DimensionResult.Result;

                if (DimensionResult.Result != 1)
                {
                    result.Result = 3;
                    gData.SaveLog($"DimensionEdgeToBarcode Fail  Result X : {result.DecodeResult.X:F3}  Y : {result.DecodeResult.Y:F3}  T : {result.DecodeResult.T:F3}  X2 : {result.DecodeResult.X2:F3}  Y2 : {result.DecodeResult.Y2:F3}");
                    goto FinishSequence;
                }

                result.Result = 1;
                swInspection.Stop();
            }
            catch
            {
                gData.SaveLog(string.Format("Fail   Cam : {0}", nCamID));
                result.Result = 2;
                goto FinishSequence;
            }

        FinishSequence:
            if (!bWithOutGrab && result.Result != 2 && gMC.Window != WindowID.ID_CAMERA)
                SetModuleImage(sDeviceNo, gVis.TeachInfo[nCamID].Model_CropROI);

            m_DecodeResult = result;

            m_CamView[nCamID].Update();

            m_CamView[nCamID].WaitForUpdateComplete();

            swSave.Restart();

            if (!bWithOutGrab && result.Result != 2 && !gManu.MarkingTest)
            {
                m_CamView[nCamID].SaveImage((int)eInspType.Decode, sDeviceNo, result.Result);
            }

            swSave.Stop();

            swTotal.Stop();
            gData.SaveLog($"Decode Result {result.Result} Time : {swTotal.ElapsedMilliseconds}  Grab {swGrab.ElapsedMilliseconds}  Inspection {swInspection.ElapsedMilliseconds}  Save {swSave.ElapsedMilliseconds}");

            return result.Result;
        }

        public int CalculateDataMatrixOrientation(double angleDegrees)
        {
            // 각도를 0~359 범위로 정규화
            while (angleDegrees < 0) angleDegrees += 360;
            while (angleDegrees >= 360) angleDegrees -= 360;

            // 방향 판정 (0, 90, 180, 270도 중 하나로)
            if (angleDegrees >= 315 || angleDegrees < 45)
                return (int)eDataMatrixOrientation.Orientation0;
            else if (angleDegrees >= 45 && angleDegrees < 135)
                return (int)eDataMatrixOrientation.Orientation90;
            else if (angleDegrees >= 135 && angleDegrees < 225)
                return (int)eDataMatrixOrientation.Orientation180;
            else
                return (int)eDataMatrixOrientation.Orientation270;
        }

        public stDimensionResult DimensionEdgeToBarcode(int nCamID, stAlignResult AlignResult, stIDResult IDResult)
        {
            int nLineCnt = 2;

            stDimensionResult UnitDimensionResult = new stDimensionResult();
            UnitDimensionResult.Distance = new double[4];

            stDimensionResult[] DimensionResult = new stDimensionResult[2];
            stLineResult[] nBarcodeLineResult = new stLineResult[2];

            try
            {
                for (int i = 0; i < nLineCnt * 2; i++)
                {
                    RectangleF roi = gVis.TeachInfo[nCamID].EdgeLine[i].SearchROI;

                    if (i == 0 || i == 1)
                        roi.Offset((float)(AlignResult.MarkResult[(int)eModelID.Align].X / gVis.CamInfo[nCamID].ResolutionX), (float)(AlignResult.MarkResult[(int)eModelID.Align].Y / gVis.CamInfo[nCamID].ResolutionY));
                    else
                    {
                        if (!gVis.UseXY2LineResult) continue;

                        if (gVis.UseRefMatching2)
                            roi.Offset((float)(AlignResult.MarkResult[(int)eModelID.Align2].X / gVis.CamInfo[nCamID].ResolutionX), (float)(AlignResult.MarkResult[(int)eModelID.Align2].Y / gVis.CamInfo[nCamID].ResolutionY));
                        else
                            roi.Offset((float)(AlignResult.MarkResult[(int)eModelID.Align].X / gVis.CamInfo[nCamID].ResolutionX), (float)(AlignResult.MarkResult[(int)eModelID.Align].Y / gVis.CamInfo[nCamID].ResolutionY));
                    }

                    m_CamView[nCamID].DrawRect(roi, Color.Magenta);
                }
                // ******************************************************
                //  라인 검사
                // ******************************************************
                for (int i = 0; i < nLineCnt; i++)
                {
                    if (i == 0)  //X 치수
                    {
                        if (gVis.OriginDir == eOriginDir.LeftTop)
                        {
                            nBarcodeLineResult[i].LineStartX = IDResult.PolygonPoints[0].X;
                            nBarcodeLineResult[i].LineStartY = IDResult.PolygonPoints[0].Y;
                            nBarcodeLineResult[i].LineEndX = IDResult.PolygonPoints[1].X;
                            nBarcodeLineResult[i].LineEndY = IDResult.PolygonPoints[1].Y;
                        }
                        else if (gVis.OriginDir == eOriginDir.LeftBottom)
                        {
                            nBarcodeLineResult[i].LineStartX = IDResult.PolygonPoints[1].X;
                            nBarcodeLineResult[i].LineStartY = IDResult.PolygonPoints[1].Y;
                            nBarcodeLineResult[i].LineEndX = IDResult.PolygonPoints[0].X;
                            nBarcodeLineResult[i].LineEndY = IDResult.PolygonPoints[0].Y;
                        }
                        else if (gVis.OriginDir == eOriginDir.RightTop)
                        {
                            nBarcodeLineResult[i].LineStartX = IDResult.PolygonPoints[3].X;
                            nBarcodeLineResult[i].LineStartY = IDResult.PolygonPoints[3].Y;
                            nBarcodeLineResult[i].LineEndX = IDResult.PolygonPoints[2].X;
                            nBarcodeLineResult[i].LineEndY = IDResult.PolygonPoints[2].Y;
                        }
                        else if (gVis.OriginDir == eOriginDir.RightBottom)
                        {
                            nBarcodeLineResult[i].LineStartX = IDResult.PolygonPoints[2].X;
                            nBarcodeLineResult[i].LineStartY = IDResult.PolygonPoints[2].Y;
                            nBarcodeLineResult[i].LineEndX = IDResult.PolygonPoints[3].X;
                            nBarcodeLineResult[i].LineEndY = IDResult.PolygonPoints[3].Y;
                        }
                    }
                    else  //Y 치수
                    {
                        if (gVis.OriginDir == eOriginDir.LeftTop)
                        {
                            nBarcodeLineResult[i].LineStartX = IDResult.PolygonPoints[0].X;
                            nBarcodeLineResult[i].LineStartY = IDResult.PolygonPoints[0].Y;
                            nBarcodeLineResult[i].LineEndX = IDResult.PolygonPoints[3].X;
                            nBarcodeLineResult[i].LineEndY = IDResult.PolygonPoints[3].Y;
                        }
                        else if (gVis.OriginDir == eOriginDir.RightTop)
                        {
                            nBarcodeLineResult[i].LineStartX = IDResult.PolygonPoints[3].X;
                            nBarcodeLineResult[i].LineStartY = IDResult.PolygonPoints[3].Y;
                            nBarcodeLineResult[i].LineEndX = IDResult.PolygonPoints[0].X;
                            nBarcodeLineResult[i].LineEndY = IDResult.PolygonPoints[0].Y;
                        }
                        else if (gVis.OriginDir == eOriginDir.LeftBottom)
                        {
                            nBarcodeLineResult[i].LineStartX = IDResult.PolygonPoints[1].X;
                            nBarcodeLineResult[i].LineStartY = IDResult.PolygonPoints[1].Y;
                            nBarcodeLineResult[i].LineEndX = IDResult.PolygonPoints[2].X;
                            nBarcodeLineResult[i].LineEndY = IDResult.PolygonPoints[2].Y;
                        }
                        else if (gVis.OriginDir == eOriginDir.RightBottom)
                        {
                            nBarcodeLineResult[i].LineStartX = IDResult.PolygonPoints[2].X;
                            nBarcodeLineResult[i].LineStartY = IDResult.PolygonPoints[2].Y;
                            nBarcodeLineResult[i].LineEndX = IDResult.PolygonPoints[1].X;
                            nBarcodeLineResult[i].LineEndY = IDResult.PolygonPoints[1].Y;
                        }
                    }

                    nBarcodeLineResult[i].X = (nBarcodeLineResult[i].LineStartX + nBarcodeLineResult[i].LineEndX) / 2;
                    nBarcodeLineResult[i].Y = (nBarcodeLineResult[i].LineStartY + nBarcodeLineResult[i].LineStartY) / 2;

                    nBarcodeLineResult[i].Result = 1;

                    if (nBarcodeLineResult[i].Result == 1)
                    {
                        m_CamView[nCamID].DrawLine(Color.Magenta, (float)AlignResult.UnitResult.LineResult[i].LineStartX, (float)AlignResult.UnitResult.LineResult[i].LineStartY, (float)AlignResult.UnitResult.LineResult[i].LineEndX, (float)AlignResult.UnitResult.LineResult[i].LineEndY);
                        m_CamView[nCamID].DrawLine(Color.Magenta, (float)nBarcodeLineResult[i].LineStartX, (float)nBarcodeLineResult[i].LineStartY, (float)nBarcodeLineResult[i].LineEndX, (float)nBarcodeLineResult[i].LineEndY);
                        m_CamView[nCamID].DrawLine(Color.Magenta, (float)AlignResult.UnitResult.LineResult[i + 2].LineStartX, (float)AlignResult.UnitResult.LineResult[i + 2].LineStartY, (float)AlignResult.UnitResult.LineResult[i + 2].LineEndX, (float)AlignResult.UnitResult.LineResult[i + 2].LineEndY);

                        DimensionResult[i] = Cognex[nCamID].DistanceLineToPoint(AlignResult.UnitResult.LineResult[i], nBarcodeLineResult[i], gVis.TeachInfo[nCamID].EdgeLine[i].EdgeDir);
                        DimensionResult[i].Result = 2;

                        DimensionResult[i].DistanceResult += (i == 0 ? gVis.TeachInfo[nCamID].DimensionResultOffset.X : gVis.TeachInfo[nCamID].DimensionResultOffset.Y);

                        double dSpecMax = 0;
                        double dSpecMin = 0;

                        if (i == 0) //X
                        {
                            if (gVis.OriginDir == eOriginDir.LeftTop || gVis.OriginDir == eOriginDir.LeftBottom) //좌측 기준
                            {
                                dSpecMin = gVis.TeachInfo[nCamID].DimensionSpecXLMin;
                                dSpecMax = gVis.TeachInfo[nCamID].DimensionSpecXLMax;
                            }
                            else
                            {
                                dSpecMin = gVis.TeachInfo[nCamID].DimensionSpecXRMin;
                                dSpecMax = gVis.TeachInfo[nCamID].DimensionSpecXRMax;
                            }
                        }
                        else  //Y
                        {
                            if (gVis.OriginDir == eOriginDir.LeftTop || gVis.OriginDir == eOriginDir.RightTop) //상단 기준
                            {
                                dSpecMin = gVis.TeachInfo[nCamID].DimensionSpecYTMin;
                                dSpecMax = gVis.TeachInfo[nCamID].DimensionSpecYTMax;
                            }
                            else
                            {
                                dSpecMin = gVis.TeachInfo[nCamID].DimensionSpecYBMin;
                                dSpecMax = gVis.TeachInfo[nCamID].DimensionSpecYBMax;
                            }
                        }

                        UnitDimensionResult.Distance[i] = DimensionResult[i].DistanceResult;

                        if (DimensionResult[i].DistanceResult <= dSpecMax
                            && DimensionResult[i].DistanceResult >= dSpecMin)
                        {
                            DimensionResult[i].Result = 1;
                        }

                        if (gVis.Use4DirDimensionCalc)
                        {
                            //X1,Y1 OK 일때만 
                            if (DimensionResult[i].Result == 1)
                                DimensionResult[i].Result = 3;

                            DimensionResult[i].DistanceResult2 = (i == 0 ?
                                gDevice.XSize - gVis.TeachInfo[nCamID].BarcodeSize.X - DimensionResult[i].DistanceResult + gVis.TeachInfo[nCamID].DimensionResultOffset2.X :
                                gDevice.YSize - gVis.TeachInfo[nCamID].BarcodeSize.Y - DimensionResult[i].DistanceResult + gVis.TeachInfo[nCamID].DimensionResultOffset2.Y);

                            if (i == 0) //X
                            {
                                if (gVis.OriginDir == eOriginDir.LeftTop || gVis.OriginDir == eOriginDir.LeftBottom) //좌측 기준
                                {
                                    dSpecMin = gVis.TeachInfo[nCamID].DimensionSpecXRMin;
                                    dSpecMax = gVis.TeachInfo[nCamID].DimensionSpecXRMax;
                                }
                                else
                                {
                                    dSpecMin = gVis.TeachInfo[nCamID].DimensionSpecXLMin;
                                    dSpecMax = gVis.TeachInfo[nCamID].DimensionSpecXLMax;
                                }
                            }
                            else  //Y
                            {
                                if (gVis.OriginDir == eOriginDir.LeftTop || gVis.OriginDir == eOriginDir.RightTop) //상단 기준
                                {
                                    dSpecMin = gVis.TeachInfo[nCamID].DimensionSpecYBMin;
                                    dSpecMax = gVis.TeachInfo[nCamID].DimensionSpecYBMax;
                                }
                                else
                                {
                                    dSpecMin = gVis.TeachInfo[nCamID].DimensionSpecYTMin;
                                    dSpecMax = gVis.TeachInfo[nCamID].DimensionSpecYTMax;
                                }
                            }

                            UnitDimensionResult.Distance[i + 2] = DimensionResult[i].DistanceResult2;

                            if (DimensionResult[i].DistanceResult2 <= dSpecMax
                                && DimensionResult[i].DistanceResult2 >= dSpecMin)
                            {
                                if (DimensionResult[i].Result == 3)
                                    DimensionResult[i].Result = 1;
                            }
                        }
                        try
                        {
                            float fDimensionTriangle = 20;
                            int nDimensionTextHeight = m_nTextSize[nCamID];
                            float fDimensionLineLength = 0;
                            float fDimensionExtensionLine = 0;
                            PointF[] fStartLine = new PointF[2];
                            PointF[] fDimensionTriangle1 = new PointF[3];
                            PointF[] fDimensionTriangle2 = new PointF[3];
                            float fPointOffset = 0;
                            PointF fTextPos = new PointF();
                            Color DimensionLineColor = Color.Orange;

                            // ******************************************************
                            //  티칭 창 치수선 및 결과
                            // ******************************************************
                            if ((gVis.TeachInfo[nCamID].EdgeLine[i].EdgeDir == eEdgeLineDir.Left ||
                                 gVis.TeachInfo[nCamID].EdgeLine[i].EdgeDir == eEdgeLineDir.Right))
                            {
                                fDimensionLineLength = (float)gVis.TeachInfo[nCamID].DimensionLineLength.X;

                                if (gVis.OriginDir == eOriginDir.LeftTop || gVis.OriginDir == eOriginDir.RightTop) //Top
                                {
                                    if (AlignResult.UnitResult.LineResult[i].LineStartY < nBarcodeLineResult[i].LineStartY)
                                    {
                                        fStartLine[0].X = (float)AlignResult.UnitResult.LineResult[i].LineStartX;
                                        fStartLine[0].Y = (float)AlignResult.UnitResult.LineResult[i].LineStartY;
                                        fStartLine[1].X = (float)nBarcodeLineResult[i].LineStartX;
                                        fStartLine[1].Y = (float)nBarcodeLineResult[i].LineStartY;
                                    }
                                    else
                                    {
                                        fStartLine[1].X = (float)AlignResult.UnitResult.LineResult[i].LineStartX;
                                        fStartLine[1].Y = (float)AlignResult.UnitResult.LineResult[i].LineStartY;
                                        fStartLine[0].X = (float)nBarcodeLineResult[i].LineStartX;
                                        fStartLine[0].Y = (float)nBarcodeLineResult[i].LineStartY;
                                    }

                                    fDimensionLineLength *= -1;
                                    fTextPos.Y = fStartLine[0].Y + fDimensionLineLength - nDimensionTextHeight * 2 - 20;
                                }
                                else //Bottom
                                {
                                    if (AlignResult.UnitResult.LineResult[i].LineEndY > nBarcodeLineResult[i].LineStartY)
                                    {
                                        fStartLine[0].X = (float)AlignResult.UnitResult.LineResult[i].LineEndX;
                                        fStartLine[0].Y = (float)AlignResult.UnitResult.LineResult[i].LineEndY;
                                        fStartLine[1].X = (float)nBarcodeLineResult[i].LineStartX;
                                        fStartLine[1].Y = (float)nBarcodeLineResult[i].LineStartY;
                                    }
                                    else
                                    {
                                        fStartLine[1].X = (float)AlignResult.UnitResult.LineResult[i].LineEndX;
                                        fStartLine[1].Y = (float)AlignResult.UnitResult.LineResult[i].LineEndY;
                                        fStartLine[0].X = (float)nBarcodeLineResult[i].LineStartX;
                                        fStartLine[0].Y = (float)nBarcodeLineResult[i].LineStartY;
                                    }

                                    fDimensionTriangle *= -1;
                                    fTextPos.Y = fStartLine[0].Y + fDimensionLineLength - 20;
                                }

                                fTextPos.X = (fStartLine[0].X > fStartLine[1].X ? fStartLine[1].X : fStartLine[0].X);

                                fPointOffset = (float)((fStartLine[0].X > fStartLine[1].X ? -(Math.Abs(fDimensionTriangle) / 2) : (Math.Abs(fDimensionTriangle) / 2)));

                                fDimensionTriangle1 = new PointF[] { new PointF(fStartLine[0].X, fStartLine[0].Y + (fDimensionLineLength + fDimensionTriangle)),
                                new PointF(fStartLine[0].X + fPointOffset, fStartLine[0].Y + (fDimensionLineLength + (fDimensionTriangle + fDimensionTriangle / 2))),
                                new PointF(fStartLine[0].X + fPointOffset, fStartLine[0].Y + (fDimensionLineLength + (fDimensionTriangle / 2)))};

                                fPointOffset = (float)((fStartLine[0].X > fStartLine[1].X ? (Math.Abs(fDimensionTriangle) / 2) : -(Math.Abs(fDimensionTriangle) / 2)));

                                fDimensionTriangle2 = new PointF[] { new PointF(fStartLine[1].X, fStartLine[0].Y + (fDimensionLineLength + fDimensionTriangle)),
                                new PointF(fStartLine[1].X + fPointOffset, fStartLine[0].Y + (fDimensionLineLength + (fDimensionTriangle + fDimensionTriangle / 2))),
                                new PointF(fStartLine[1].X + fPointOffset, fStartLine[0].Y + (fDimensionLineLength + (fDimensionTriangle / 2)))};

                                if (gVis.UseDisplayResult)
                                {
                                    if (fStartLine[0].X != 0 && fStartLine[1].X != 0)
                                    {
                                        //치수 선 1
                                        m_CamView[nCamID].DrawLine(DimensionLineColor, fStartLine[0].X, fStartLine[0].Y + fDimensionLineLength, fStartLine[0].X, fStartLine[0].Y);
                                        //치수 선 2
                                        m_CamView[nCamID].DrawLine(DimensionLineColor, fStartLine[1].X, fStartLine[0].Y + fDimensionLineLength, fStartLine[1].X, fStartLine[1].Y);
                                        //치수 선 1-2 잇는 선
                                        m_CamView[nCamID].DrawLine(DimensionLineColor, fStartLine[0].X, fStartLine[0].Y + (fDimensionLineLength + fDimensionTriangle),
                                            fStartLine[1].X, fStartLine[0].Y + (fDimensionLineLength + fDimensionTriangle));
                                        //치수 1 삼각형
                                        m_CamView[nCamID].DrawPoligon(DimensionLineColor, fDimensionTriangle1, true);
                                        //치수 2 삼각형
                                        m_CamView[nCamID].DrawPoligon(DimensionLineColor, fDimensionTriangle2, true);

                                        if (fDimensionExtensionLine != 0)
                                        {
                                            //치수 연장 선
                                            m_CamView[nCamID].DrawLine(DimensionLineColor, fStartLine[0].X, fStartLine[0].Y + (fDimensionLineLength + fDimensionTriangle),
                                                fStartLine[1].X + fDimensionExtensionLine, fStartLine[1].Y + (fDimensionLineLength + fDimensionTriangle));
                                        }
                                    }

                                    //치수 값
                                    m_CamView[nCamID].DrawText(string.Format("X {0:F3}", DimensionResult[i].DistanceResult),
                                          fTextPos.X + fDimensionExtensionLine,
                                          fTextPos.Y,
                                          nDimensionTextHeight,
                                          DimensionResult[i].Result == 1 ? Color.Lime : Color.Red);

                                    if (DimensionResult[i].Result == 3)
                                    {
                                        m_CamView[nCamID].DrawText(string.Format("X2 {0:F3}", DimensionResult[i].DistanceResult2),
                                        fTextPos.X + fDimensionExtensionLine,
                                        fTextPos.Y + nDimensionTextHeight + 10,
                                        nDimensionTextHeight,
                                        DimensionResult[i].Result == 1 ? Color.Lime : Color.Red);
                                    }
                                }
                            }
                            else if (gVis.TeachInfo[nCamID].EdgeLine[i].EdgeDir == eEdgeLineDir.Top ||
                                gVis.TeachInfo[nCamID].EdgeLine[i].EdgeDir == eEdgeLineDir.Bottom)
                            {
                                fDimensionLineLength = (float)gVis.TeachInfo[nCamID].DimensionLineLength.Y;

                                if (gVis.OriginDir == eOriginDir.LeftTop || gVis.OriginDir == eOriginDir.LeftBottom)
                                {
                                    if (AlignResult.UnitResult.LineResult[i].LineStartX < nBarcodeLineResult[i].LineStartX)
                                    {
                                        fStartLine[0].X = (float)AlignResult.UnitResult.LineResult[i].LineStartX;
                                        fStartLine[0].Y = (float)AlignResult.UnitResult.LineResult[i].LineStartY;
                                        fStartLine[1].X = (float)nBarcodeLineResult[i].LineStartX;
                                        fStartLine[1].Y = (float)nBarcodeLineResult[i].LineStartY;
                                    }
                                    else
                                    {
                                        fStartLine[1].X = (float)AlignResult.UnitResult.LineResult[i].LineStartX;
                                        fStartLine[1].Y = (float)AlignResult.UnitResult.LineResult[i].LineStartY;
                                        fStartLine[0].X = (float)nBarcodeLineResult[i].LineStartX;
                                        fStartLine[0].Y = (float)nBarcodeLineResult[i].LineStartY;
                                    }

                                    fDimensionLineLength *= -1;
                                    fTextPos.X = fStartLine[0].X + fDimensionLineLength - (DimensionResult[i].DistanceResult.ToString("F3").Length * 40);
                                }
                                else if (gVis.OriginDir == eOriginDir.RightTop || gVis.OriginDir == eOriginDir.RightBottom)
                                {
                                    if (AlignResult.UnitResult.LineResult[i].LineEndX > nBarcodeLineResult[i].LineStartX)
                                    {
                                        fStartLine[0].X = (float)AlignResult.UnitResult.LineResult[i].LineEndX;
                                        fStartLine[0].Y = (float)AlignResult.UnitResult.LineResult[i].LineEndY;
                                        fStartLine[1].X = (float)nBarcodeLineResult[i].LineStartX;
                                        fStartLine[1].Y = (float)nBarcodeLineResult[i].LineStartY;
                                    }
                                    else
                                    {
                                        fStartLine[1].X = (float)AlignResult.UnitResult.LineResult[i].LineEndX;
                                        fStartLine[1].Y = (float)AlignResult.UnitResult.LineResult[i].LineEndY;
                                        fStartLine[0].X = (float)nBarcodeLineResult[i].LineStartX;
                                        fStartLine[0].Y = (float)nBarcodeLineResult[i].LineStartY;
                                    }

                                    fDimensionTriangle *= -1;
                                    fTextPos.X = fStartLine[0].X + fDimensionLineLength;
                                }

                                fTextPos.Y = (fStartLine[0].Y > fStartLine[1].Y ? fStartLine[1].Y : fStartLine[0].Y) - 10;

                                fPointOffset = (float)((fStartLine[0].Y > fStartLine[1].Y ? -(Math.Abs(fDimensionTriangle) / 2) : (Math.Abs(fDimensionTriangle) / 2)));

                                fDimensionTriangle1 = new PointF[] { new PointF(fStartLine[0].X + (fDimensionLineLength + fDimensionTriangle), fStartLine[0].Y ),
                                new PointF(fStartLine[0].X + (fDimensionLineLength + (fDimensionTriangle + fDimensionTriangle / 2)), fStartLine[0].Y + fPointOffset),
                                new PointF(fStartLine[0].X + (fDimensionLineLength + (fDimensionTriangle / 2)), fStartLine[0].Y + fPointOffset)};

                                fPointOffset = (float)((fStartLine[0].Y > fStartLine[1].Y ? (Math.Abs(fDimensionTriangle) / 2) : -(Math.Abs(fDimensionTriangle) / 2)));

                                fDimensionTriangle2 = new PointF[] { new PointF(fStartLine[0].X + (fDimensionLineLength + fDimensionTriangle), fStartLine[1].Y ),
                                new PointF(fStartLine[0].X + (fDimensionLineLength + (fDimensionTriangle + fDimensionTriangle / 2)), fStartLine[1].Y + fPointOffset),
                                new PointF(fStartLine[0].X + (fDimensionLineLength + (fDimensionTriangle / 2)), fStartLine[1].Y + fPointOffset)};

                                if (gVis.UseDisplayResult)
                                {
                                    if (fStartLine[0].Y != 0 && fStartLine[1].Y != 0)
                                    {
                                        //치수 선 1
                                        m_CamView[nCamID].DrawLine(DimensionLineColor, fStartLine[0].X + fDimensionLineLength, fStartLine[0].Y, fStartLine[0].X, fStartLine[0].Y);
                                        //치수 선 2
                                        m_CamView[nCamID].DrawLine(DimensionLineColor, fStartLine[0].X + fDimensionLineLength, fStartLine[1].Y, fStartLine[1].X, fStartLine[1].Y);
                                        //치수 선 1-2 잇는 선
                                        m_CamView[nCamID].DrawLine(DimensionLineColor, fStartLine[0].X + (fDimensionLineLength + fDimensionTriangle), fStartLine[0].Y,
                                            fStartLine[0].X + (fDimensionLineLength + fDimensionTriangle), fStartLine[1].Y);
                                        //치수 1 삼각형
                                        m_CamView[nCamID].DrawPoligon(DimensionLineColor, fDimensionTriangle1, true);
                                        //치수 2 삼각형
                                        m_CamView[nCamID].DrawPoligon(DimensionLineColor, fDimensionTriangle2, true);

                                        if (fDimensionExtensionLine != 0)
                                        {
                                            //치수 연장 선
                                            m_CamView[nCamID].DrawLine(DimensionLineColor, fStartLine[0].X + (fDimensionLineLength + fDimensionTriangle), fStartLine[0].Y,
                                                fStartLine[0].X + (fDimensionLineLength + fDimensionTriangle), fStartLine[1].Y + fDimensionExtensionLine);
                                        }
                                    }

                                    //치수 값
                                    m_CamView[nCamID].DrawText(string.Format("Y {0:F3}", DimensionResult[i].DistanceResult),
                                        fTextPos.X,
                                        fTextPos.Y + fDimensionExtensionLine,
                                        nDimensionTextHeight,
                                        DimensionResult[i].Result == 1 ? Color.Lime : Color.Red);

                                    if (DimensionResult[i].Result == 3)
                                    {
                                        m_CamView[nCamID].DrawText(string.Format("Y2 {0:F3}", DimensionResult[i].DistanceResult2),
                                        fTextPos.X,
                                        fTextPos.Y + fDimensionExtensionLine + nDimensionTextHeight + 10,
                                        nDimensionTextHeight,
                                        DimensionResult[i].Result == 1 ? Color.Lime : Color.Red);
                                    }
                                }
                            }
                        }
                        catch
                        {

                        }
                    }

                    UnitDimensionResult.Result += DimensionResult[i].Result;
                }

                if (UnitDimensionResult.Result == nLineCnt)
                {
                    UnitDimensionResult.Result = 1;
                }
                else
                {
                    UnitDimensionResult.Result = 2;
                }

                return UnitDimensionResult;
            }
            catch (Exception e)
            {
                Debug.Write("Dimension Single Fail {0}", e.Message);
                UnitDimensionResult.Result = 2;
                return UnitDimensionResult;
            }
        }
        public bool SetModuleImage(string sDevice, RectangleF roi)
        {
            try
            {
                string[] sBuffer = sDevice.Split('_');
                if (sBuffer.Length < 4) return false;

                int nDeviceNo = Convert.ToInt32(sBuffer[2]);

                using (Bitmap croppedBitmap = gFrm.Main.m_CamView[(int)eCam.Marking]
                                                .BitmapImage
                                                .Clone(new Rectangle((int)roi.X, (int)roi.Y, (int)roi.Width, (int)roi.Height),
                                                       System.Drawing.Imaging.PixelFormat.DontCare))
                {
                    using (Bitmap resized = new Bitmap(croppedBitmap, (int)gFrm.Main.fUnitWidth, (int)gFrm.Main.fUnitHeight))
                    {
                        gVis.SetTrayCropImage(nDeviceNo, (Bitmap)resized.Clone());
                    }
                }

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
