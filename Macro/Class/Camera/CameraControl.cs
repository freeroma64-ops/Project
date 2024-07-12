using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace Macro
{
    public struct stGrabResult
    {
        public IntPtr pImage;
        public Bitmap bitmap;
        public byte[] buffer;
        public int Width;
        public int Height;
        public PixelFormat PixelFormat;
    }

    public enum eCameraType
    {
        Basler,
        Allied,
        Hik
    }

    public class CameraControl : IDisposable
    {
        public CameraControl() { }
        public CameraControl(eCam _CamID, string _Serial, long _Width, long _Heigh, int _Flip) { }
        public virtual bool Initial() { return true; }
        public virtual void Dispose() { }
        public virtual bool SetExposureTime(double dValue) { return true; }
        public virtual bool SetGain(double dValue) { return true; }
        public virtual void GrabStop() { }
        public virtual void Grab() { }
        public virtual int GrabOne() { return 0; }
        public virtual bool m_bGrabbing { get; set; }
        public virtual bool m_bOpened { get; set; }
        public virtual stGrabResult GetGrabResult() { return new stGrabResult(); }

        public Bitmap BytesToBitmap(byte[] arr, int width, int height, PixelFormat pixelFormat)
        {
            Bitmap bmp = new Bitmap(width, height, pixelFormat);
            BitmapData bmpData = bmp.LockBits(new Rectangle(0, 0, bmp.Width, bmp.Height), ImageLockMode.WriteOnly, bmp.PixelFormat);

            Marshal.Copy(arr, 0, bmpData.Scan0, arr.Length);

            bmp.UnlockBits(bmpData);
            return bmp;
        }

        public byte[] BitmapToGrayBuffer(Bitmap bmp)
        {
            int rgb;
            int nCnt = 0;
            byte[] buffer = new byte[bmp.Width * bmp.Height];
            Color c;

            try
            {
                for (int y = 0; y < bmp.Height; y++)
                {
                    for (int x = 0; x < bmp.Width; x++)
                    {
                        c = bmp.GetPixel(x, y);
                        rgb = (int)((c.R + c.G + c.B) / 3);
                        buffer[nCnt] = (byte)rgb;
                        nCnt++;
                    }
                }
                return buffer;
            }
            catch
            {
                return buffer;
            }
        }

        public Bitmap BytesToGrayBitmap(byte[] arr, int width, int height, PixelFormat pixelFormat)
        {
            try
            {
                Bitmap output = new Bitmap(width, height, pixelFormat);
                output.SetResolution(width, height);
                Rectangle rect = new Rectangle(0, 0, width, height);
                BitmapData bmpData = output.LockBits(rect, ImageLockMode.ReadWrite, output.PixelFormat);
                int bpp = Image.GetPixelFormatSize(output.PixelFormat) / 8;
                byte[] newArr = new byte[width * height * bpp];
                var arrRowLength = width * bpp;
                var ptr = bmpData.Scan0;

                var k = 0;
                for (var y = 0; y < height; y++)
                {
                    for (var x = 0; x < width; x++)
                    {
                        newArr[k] = arr[y * width + x];
                        newArr[k + 1] = arr[y * width + x];
                        newArr[k + 2] = arr[y * width + x];
                        k += bpp;
                    }
                }

                for (var i = 0; i < height; i++)
                {
                    Marshal.Copy(newArr, i * arrRowLength, ptr, arrRowLength);
                    ptr += bmpData.Stride;
                }
                output.UnlockBits(bmpData);
                return output;
            }
            catch
            {
                return null;
            }
            finally
            {

            }

        }

        public byte[] BitmapToByteArray(Bitmap bitmap)
        {
            BitmapData bmpdata = null;

            try
            {
                bmpdata = bitmap.LockBits(new Rectangle(0, 0, bitmap.Width, bitmap.Height), ImageLockMode.ReadOnly, bitmap.PixelFormat);
                int numbytes = bmpdata.Stride * bitmap.Height;
                byte[] bytedata = new byte[numbytes];
                IntPtr ptr = bmpdata.Scan0;

                Marshal.Copy(ptr, bytedata, 0, numbytes);

                return bytedata;
            }
            catch
            {
                return null;
            }
            finally
            {
                if (bmpdata != null)
                    bitmap.UnlockBits(bmpdata);
            }
        }

        public Bitmap ImagePtrToBitmap(IntPtr pImage, int width, int height, PixelFormat pixelFormat)
        {
            int bitsPerPixel = ((int)pixelFormat & 0xff00) >> 8;
            int bytesPerPixel = (bitsPerPixel + 7) / 8;
            int stride = 4 * ((width * bytesPerPixel + 3) / 4);

            Bitmap image = new Bitmap(width, height, stride, pixelFormat, pImage);
            return image;
        }

        public IntPtr BitmapToImagePtr(Bitmap bitmap)
        {
            BitmapData bmpdata = null;
            IntPtr ptr = new IntPtr();
            try
            {
                bmpdata = bitmap.LockBits(new Rectangle(0, 0, bitmap.Width, bitmap.Height), ImageLockMode.ReadOnly, bitmap.PixelFormat);
                int numbytes = bmpdata.Stride * bitmap.Height;
                byte[] bytedata = new byte[numbytes];
                ptr = bmpdata.Scan0;

                if (bmpdata != null)
                    bitmap.UnlockBits(bmpdata);
                return ptr;
            }
            catch
            {
                return ptr;
            }
        }
    }
}
