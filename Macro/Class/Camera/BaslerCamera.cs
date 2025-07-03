using Basler.Pylon;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Threading;
using static System.Resources.ResXFileRef;

namespace Macro
{
    public class BaslerCamera : CameraControl, IDisposable
    {
        Camera camera = null;
        public eCam CamID { get; set; }
        string sSerial { get; set; }
        public long lCamSizeWidth { get; set; }
        public long lCamSizeHeight { get; set; }
        public override bool m_bGrabbing { get; set; }
        public override bool m_bOpened { get; set; }
        int m_nFlip { get; set; }

        stGrabResult GrabbedData;
        object m_LockGrabbedData = new object();
        Bitmap grabbedBitmap;
        PixelDataConverter converter;

        public BaslerCamera(eCam _CamID, string _Serial, long _Width, long _Heigh, int _Flip) : base(_CamID, _Serial, _Width, _Heigh, _Flip)
        {
            CamID = _CamID;
            sSerial = _Serial;
            lCamSizeWidth = _Width;
            lCamSizeHeight = _Heigh;
            m_nFlip = _Flip;
        }

        public override bool Initial()
        {
            // Destroy the old camera object.
            if (camera != null)
            {
                DestroyCamera();
            }
            try
            {
                // Create a camera object that selects the first camera device found.
                // More constructors are available for selecting a specific camera device.
                camera = new Camera(sSerial);

                // Print the model name of the camera.
                Console.WriteLine("Using camera {0}.", camera.CameraInfo[CameraInfoKey.ModelName]);

                // Set the acquisition mode to free running continuous acquisition when the camera is opened.
                camera.CameraOpened += Configuration.SoftwareTrigger;
                camera.ConnectionLost += OnConnectionLost;
                camera.CameraOpened += OnCameraOpened;
                camera.CameraClosed += OnCameraClosed;
                camera.StreamGrabber.GrabStarted += OnGrabStarted;
                camera.StreamGrabber.ImageGrabbed += OnImageGrabbed;
                camera.StreamGrabber.GrabStopped += OnGrabStopped;

                // Open the connection to the camera device.
                camera.Open();

                camera.Parameters[PLTransportLayer.HeartbeatTimeout].TrySetValue(10000, IntegerValueCorrection.Nearest);  // 1000 ms timeout

                m_bOpened = true;

                Grab();
            }
            catch (Exception exception)
            {
                ShowException(exception);
                return false;
            }

            if (camera.IsOpen)
            {
                SetParameter();
                return true;
            }
            else
            {
                return false;
            }
        }

        public override void Dispose()
        {
            if (!m_bOpened) return;

            GrabStop();

            if (camera != null && camera.IsOpen)
                camera.Parameters[PLCamera.TriggerMode].SetValue(PLCamera.TriggerMode.Off);

            DestroyCamera();
        }

        public bool SetParameter()
        {
            try
            {
                // DeviceVendorName, DeviceModelName, and DeviceFirmwareVersion are string parameters.
                //Console.WriteLine("Camera Device Information");
                //Console.WriteLine("=========================");
                //Console.WriteLine("Vendor           : {0}", camera.Parameters[PLCamera.DeviceVendorName].GetValue());
                //Console.WriteLine("Model            : {0}", camera.Parameters[PLCamera.DeviceModelName].GetValue());
                //Console.WriteLine("Firmware version : {0}", camera.Parameters[PLCamera.DeviceFirmwareVersion].GetValue());
                //Console.WriteLine("");
                //Console.WriteLine("Camera Device Settings");
                //Console.WriteLine("======================");


                // Setting the AOI. OffsetX, OffsetY, Width, and Height are integer parameters.
                // On some cameras, the offsets are read-only. If they are writable, set the offsets to min.
                //camera.Parameters[PLCamera.OffsetX].TrySetToMinimum();
                //camera.Parameters[PLCamera.OffsetY].TrySetToMinimum();
                // Some parameters have restrictions. You can use GetIncrement/GetMinimum/GetMaximum to make sure you set a valid value.
                // Here, we let pylon correct the value if needed.
                //camera.Parameters[PLCamera.Width].SetValue(lCamSizeWidth, IntegerValueCorrection.Nearest);
                //camera.Parameters[PLCamera.Height].SetValue(lCamSizeHeight, IntegerValueCorrection.Nearest);

                //Console.WriteLine("OffsetX          : {0}", camera.Parameters[PLCamera.OffsetX].GetValue());
                //Console.WriteLine("OffsetY          : {0}", camera.Parameters[PLCamera.OffsetY].GetValue());
                //Console.WriteLine("Width            : {0}", camera.Parameters[PLCamera.Width].GetValue());
                //Console.WriteLine("Height           : {0}", camera.Parameters[PLCamera.Height].GetValue());


                // Set an enum parameter.
                //string oldPixelFormat = camera.Parameters[PLCamera.PixelFormat].GetValue(); // Remember the current pixel format.
                //Console.WriteLine("Old PixelFormat  : {0} ({1})", camera.Parameters[PLCamera.PixelFormat].GetValue(), oldPixelFormat);

                // Set pixel format to Mono8 if available.
                //if (camera.Parameters[PLCamera.PixelFormat].TrySetValue(PLCamera.PixelFormat.Mono8))
                //{
                //    Console.WriteLine("New PixelFormat  : {0} ({1})", camera.Parameters[PLCamera.PixelFormat].GetValue(), oldPixelFormat);
                //}


                // Some camera models may have auto functions enabled. To set the gain value to a specific value,
                // the Gain Auto function must be disabled first (if gain auto is available).
                //camera.Parameters[PLCamera.GainAuto].TrySetValue(PLCamera.GainAuto.Off); // Set GainAuto to Off if it is writable.
                //                 camera.Parameters[PLCamera.ExposureTime].TrySetValue(1000);
                //                 camera.Parameters[PLCamera.Gain].TrySetValue(1000);
                //// Features, e.g. 'Gain', are named according to the GenICam Standard Feature Naming Convention (SFNC).
                //// The SFNC defines a common set of features, their behavior, and the related parameter names.
                //// This ensures the interoperability of cameras from different camera vendors.
                //// Cameras compliant with the USB3 Server standard are based on the SFNC version 2.0.
                //// Basler GigE and Firewire cameras are based on previous SFNC versions.
                //// Accordingly, the behavior of these cameras and some parameters names will be different.
                //// The SFNC version can be used to handle differences between camera device models.
                ////if (camera.GetSfncVersion() < Sfnc2_0_0)
                ////{
                ////    // In previous SFNC versions, GainRaw is an integer parameter.
                ////    camera.Parameters[PLCamera.GainRaw].SetValuePercentOfRange(50);
                ////    // GammaEnable is a boolean parameter.
                ////    camera.Parameters[PLCamera.GammaEnable].TrySetValue(true);
                ////}
                ////else // For SFNC 2.0 cameras, e.g. USB3 Server cameras
                ////{
                ////    // In SFNC 2.0, Gain is a float parameter.
                ////    camera.Parameters[PLUsbCamera.Gain].SetValuePercentOfRange(50);
                ////    // For USB cameras, Gamma is always enabled.
                ////}


                ///*************************************************************************
                //    * Parameter access status                                               *
                //    *************************************************************************/

                //// Each parameter is either readable or writable or both.
                //// Depending on the camera's state, a parameter may temporarily not be readable or writable.
                //// For example, a parameter related to external triggering may not be available when the camera is in free run mode.
                //// Additionally, parameters can be read-only by default.
                //Console.WriteLine("OffsetX readable        : {0}", camera.Parameters[PLCamera.OffsetX].IsReadable);
                //Console.WriteLine("TriggerSoftware writable: {0}", camera.Parameters[PLCamera.TriggerSoftware].IsWritable);


                ///*************************************************************************
                //    * Empty parameters                                                      *
                //    *************************************************************************/

                //// Camera models have different parameter sets available. For example, GammaEnable is not part of USB camera device
                //// parameters. If a requested parameter does not exist, an empty parameter object will be returned to simplify handling.
                //// Therefore, an additional existence check is not necessary.
                //// An empty parameter is never readable or writable.
                //Console.WriteLine("GammaEnable writable    : {0}", camera.Parameters[PLCamera.GammaEnable].IsWritable);
                //Console.WriteLine("GammaEnable readable    : {0}", camera.Parameters[PLCamera.GammaEnable].IsReadable);
                //Console.WriteLine("GammaEnable empty       : {0}", camera.Parameters[PLCamera.GammaEnable].IsEmpty);


                ///*************************************************************************
                //    * Try or GetValueOrDefault methods                                      *
                //    *************************************************************************/

                //// Several parameters provide Try or GetValueOrDefault methods. These methods are provided because
                //// a parameter may not always be available, either because the camera device model does not support the parameter
                //// or because the parameter is temporarily disabled (due to other parameter settings).
                //camera.Parameters[PLCamera.GammaEnable].TrySetValue(true); // If the GammaEnable parameter is writable, enable it.

                //// Toggle CenterX to change the availability of OffsetX.
                //// If CenterX is readable, get the value. Otherwise, return false.
                //bool centerXValue = camera.Parameters[PLCamera.CenterX].GetValueOrDefault(false);
                //Console.WriteLine("CenterX                 : {0}", centerXValue);
                //Console.WriteLine("OffsetX writable        : {0}", camera.Parameters[PLCamera.OffsetX].IsWritable);
                //camera.Parameters[PLCamera.CenterX].TrySetValue(!centerXValue); // Toggle CenterX if CenterX is writable.
                //Console.WriteLine("CenterX                 : {0}", camera.Parameters[PLCamera.CenterX].GetValueOrDefault(false));
                //Console.WriteLine("OffsetX writable        : {0}", camera.Parameters[PLCamera.OffsetX].IsWritable);
                //camera.Parameters[PLCamera.CenterX].TrySetValue(centerXValue); // Restore the value of CenterX if CenterX is writable.

                //// Important: The Try and the GetValueOrDefault methods are usually related to the access status (IsWritable or IsReadable) of a parameter.
                //// For more information, check the summary of the methods.

                //// There are additional methods available that provide support for setting valid values.
                //// Set the width and correct the value to the nearest valid increment.
                //camera.Parameters[PLCamera.Width].SetValue(202, IntegerValueCorrection.Nearest);
                //// Set the width and correct the value to the nearest valid increment if the width parameter is readable and writable.
                //camera.Parameters[PLCamera.Width].TrySetValue(202, IntegerValueCorrection.Nearest);
                //// One of the following pixel formats should be available:
                //string[] pixelFormats = new string[]
                //{
                //    PLCamera.PixelFormat.BayerBG8,
                //    PLCamera.PixelFormat.BayerRG8,
                //    PLCamera.PixelFormat.BayerGR8,
                //    PLCamera.PixelFormat.BayerGB8,
                //    PLCamera.PixelFormat.Mono8
                //};
                //camera.Parameters[PLCamera.PixelFormat].SetValue(pixelFormats); //Set the first valid pixel format in the list.
                //camera.Parameters[PLCamera.PixelFormat].TrySetValue(pixelFormats); //Set the first valid pixel format in the list if PixelFormat is writable.
                //Console.WriteLine("New PixelFormat  : {0}", camera.Parameters[PLCamera.PixelFormat].GetValue());


                ///*************************************************************************
                //    * Optional: Accessing camera parameters without using a parameter list  *
                //    *************************************************************************/

                //// Accessing parameters without using a parameter list can be necessary in rare cases,
                //// e.g. if you want to set newly added camera parameters that are not added to a parameter list yet.
                //// It is recommended to use parameter lists if possible to avoid using the wrong parameter type and
                //// to avoid spelling errors.

                //// When accessing parameters, the name and the type must usually be known beforehand.
                //// The following syntax can be used to access any camera device parameter.
                //// Adjust the parameter name ("BrandNewFeature") and the parameter type (IntegerName, EnumName, FloatName, etc.)
                //// according to the parameter that you want to access.
                //camera.Parameters[(IntegerName)"BrandNewFeature"].TrySetToMaximum(); // TrySetToMaximum is called for demonstration purposes only.

                //// Enumeration values are plain strings.
                //// Similar to the example above, the pixel format is set to Mono8, this time without using a parameter list.
                //if (camera.Parameters[(EnumName)"PixelFormat"].TrySetValue("Mono8"))
                //{
                //    Console.WriteLine("New PixelFormat  : {0}", camera.Parameters[(EnumName)"PixelFormat"].GetValue());
                //}

                //// Restore the old pixel format.
                //camera.Parameters[PLCamera.PixelFormat].SetValue(oldPixelFormat);
                return true;
            }
            catch (Exception exception)
            {
                ShowException(exception);
                return false;
            }

        }

        public override bool SetExposureTime(double dValue)
        {
            try
            {
                if (camera == null) return false;
                if (!camera.IsOpen) return false;
                var r = camera.Parameters[PLCamera.ExposureTimeAbs].TrySetValue(dValue);
                return true;
            }
            catch (Exception exception)
            {
                gData.SaveLog(string.Format("SetExposureTime Fail Cam {0} Exception {1}", (int)CamID, exception));
                return false;
            }
        }
        public override bool SetGain(double dValue)
        {
            try
            {
                if (camera == null) return false;
                if (!camera.IsOpen) return false;
                var r = camera.Parameters[PLCamera.Gain].TrySetValue(dValue);
                return true;
            }
            catch (Exception exception)
            {
                gData.SaveLog(string.Format("SetGain Fail Cam {0} Exception {1}", (int)CamID, exception));
                return false;
            }
        }
        public bool SetFOV(int nOffsetX, int nOffsetY, int nWidth, int nHeight)
        {
            try
            {
                if (camera == null) return false;
                if (!camera.IsOpen) return false;

                var x = camera.Parameters[PLCamera.OffsetX].TrySetValue(nOffsetX);
                var y = camera.Parameters[PLCamera.OffsetY].TrySetValue(nOffsetY);
                var w = camera.Parameters[PLCamera.Width].TrySetValue(nWidth);
                var h = camera.Parameters[PLCamera.Height].TrySetValue(nHeight);

                Console.WriteLine("OffsetX          : {0}", camera.Parameters[PLCamera.OffsetX].GetValue());
                Console.WriteLine("OffsetY          : {0}", camera.Parameters[PLCamera.OffsetY].GetValue());
                Console.WriteLine("Width            : {0}", camera.Parameters[PLCamera.Width].GetValue());
                Console.WriteLine("Height           : {0}", camera.Parameters[PLCamera.Height].GetValue());
                return true;
            }
            catch (Exception exception)
            {
                gData.SaveLog(string.Format("SetExposureTime Fail Cam {0} Exception {1}", (int)CamID, exception));
                return false;
            }
        }
        // Closes the camera object and handles exceptions.
        public void DestroyCamera()
        {
            // Destroy the camera object.
            try
            {
                if (camera != null)
                {
                    camera.Close();
                    camera.Dispose();
                    camera = null;
                }
                m_bOpened = false;
                m_bGrabbing = false;
            }
            catch (Exception exception)
            {
                ShowException(exception);
            }
        }


        // Stops the grabbing of images and handles exceptions.
        public override void GrabStop()
        {
            // Stop the grabbing.
            try
            {
                camera.StreamGrabber.Stop();
            }
            catch (Exception exception)
            {
                ShowException(exception);
            }
        }

        /// <summary>
        /// 이미지를 한 번 획득(그랩)합니다.
        /// </summary>
        /// <returns>그랩 결과 코드(1: 성공, 2: 실패)</returns>
        public override int GrabOne()
        {
            try
            {
                if (!m_bOpened) Initial();

                if (!m_bGrabbing)
                {
                    Grab();
                    Stopwatch st = new Stopwatch();
                    st.Start();

                    while (m_bGrabbing && st.ElapsedMilliseconds < 3000)
                    {
                        Thread.Sleep(1);
                    }
                }

                if (m_bGrabbing)
                {
                    m_bGrabbing = false;
                    return 2;
                }
                return 1;
            }
            catch (Exception e)
            {
                m_bGrabbing = false;
                Debug.WriteLine($"{e.Message}");
                return 2;
            }
        }
        // Starts the grabbing of a single image and handles exceptions.
        public override void Grab()
        {
            try
            {
                if (!m_bOpened) Initial();

                if (camera.CanWaitForFrameTriggerReady)
                {
                    if (!camera.StreamGrabber.IsGrabbing)
                        camera.StreamGrabber.Start(GrabStrategy.OneByOne, GrabLoop.ProvidedByStreamGrabber);

                    if (camera.StreamGrabber.IsGrabbing)
                    {
                        if (camera.WaitForFrameTriggerReady(1000, TimeoutHandling.ThrowException))
                        {
                            m_bGrabbing = true;
                            camera.ExecuteSoftwareTrigger();
                        }
                    }
                    else
                        return;
                }
                else
                {
                    return;
                }
                return;
            }
            catch (Exception e)
            {
                Debug.WriteLine($"{e.Message}");
                return;
            }
        }

        // Starts the continuous grabbing of images and handles exceptions.
        public void ContinuousShot()
        {
            try
            {
                // Start the grabbing of images until grabbing is stopped.
                //camera.StreamGrabber.Stop();
                camera.Parameters[PLCamera.AcquisitionMode].SetValue(PLCamera.AcquisitionMode.Continuous);
                camera.StreamGrabber.Start(GrabStrategy.OneByOne, GrabLoop.ProvidedByStreamGrabber);
            }
            catch (Exception exception)
            {
                ShowException(exception);
            }
        }

        // Occurs when a device with an opened connection is removed.
        private void OnConnectionLost(object sender, EventArgs e)
        {
            // Close the camera object.
            m_bOpened = false;
            DestroyCamera();
        }

        // Occurs when the connection to a camera device is opened.
        private void OnCameraOpened(object sender, EventArgs e)
        {
            m_bOpened = true;
        }

        // Occurs when the connection to a camera device is closed.
        private void OnCameraClosed(object sender, EventArgs e)
        {
            m_bOpened = false;
        }

        // Occurs when a camera starts grabbing.
        private void OnGrabStarted(object sender, EventArgs e)
        {

        }

        // Occurs when an image has been acquired and is ready to be processed.
        private void OnImageGrabbed(object sender, ImageGrabbedEventArgs e)
        {
            try
            {
                if (converter == null) 
                    converter = new PixelDataConverter();
                // Acquire the image from the camera. Only show the latest image. The camera may acquire images faster than the images can be displayed.

                // Get the grab result.
                IGrabResult grabResult = e.GrabResult;
                // Check if the image can be displayed.
                if (grabResult.IsValid)
                {
                    if (grabResult.GrabSucceeded)
                    {
                        if (grabbedBitmap == null || grabbedBitmap.Width != grabResult.Width || grabbedBitmap.Height != grabResult.Height)
                        {
                            grabbedBitmap?.Dispose();
                            grabbedBitmap = new Bitmap(grabResult.Width, grabResult.Height, PixelFormat.Format32bppRgb);
                        }

                        BitmapData bmpData = grabbedBitmap.LockBits(new Rectangle(0, 0, grabbedBitmap.Width, grabbedBitmap.Height), ImageLockMode.WriteOnly, grabbedBitmap.PixelFormat);

                        converter.OutputPixelFormat = PixelType.BGRA8packed;
                        converter.Convert(bmpData.Scan0, bmpData.Stride * grabbedBitmap.Height, grabResult);
                        
                        grabbedBitmap.UnlockBits(bmpData);

                        lock (m_LockGrabbedData)
                        {
                            GrabbedData.bitmap = (Bitmap)grabbedBitmap.Clone();
                            GrabbedData.Width = grabResult.Width;
                            GrabbedData.Height = grabResult.Height;
                            GrabbedData.buffer = grabResult.PixelData as byte[];
                        }
                        m_bGrabbing = false;
                    }
                }
            }
            catch (Exception exception)
            {
                ShowException(exception);
                m_bGrabbing = false;
            }
            finally
            {
                // Dispose the grab result if needed for returning it to the grab loop.
                e.DisposeGrabResultIfClone();
            }
        }


        // Occurs when a camera has stopped grabbing.
        private void OnGrabStopped(object sender, GrabStopEventArgs e)
        {

        }

        // Shows exceptions in a message box.
        private void ShowException(Exception exception)
        {
            //MessageBox.Show("Exception caught:\n" + exception.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public override stGrabResult GetGrabResult()
        {
            lock (m_LockGrabbedData)
            {
                return GrabbedData;
            }
        }

    }
}
