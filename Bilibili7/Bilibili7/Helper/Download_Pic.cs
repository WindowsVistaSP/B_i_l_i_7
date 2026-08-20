using System;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Ink;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.IO;

namespace Bilibili7.Helper
{
    public class Download_Pic
    {
        public const bool Is_enabled = true;//是否直接将图片保存到缓存里

        public static void Download(Image image, string url)
        {
            WebClient client = new WebClient();

            client.Headers[HttpRequestHeader.UserAgent] = Headers.UserAgent;
            client.Headers[HttpRequestHeader.Referer] = Headers.Referer;

            client.OpenReadCompleted += (sender, e) =>
            {
                if (e.Error == null && !e.Cancelled && e.Result != null)
                {
                    try
                    {
                        Deployment.Current.Dispatcher.BeginInvoke(() =>
                        {
                            /*
                            BitmapImage bitmap = new BitmapImage();
                            bitmap.SetSource(e.Result);
                            */
                            image.Source = LoadAndResizeImage(e.Result, 456, 221);

                        });
                    }
                    catch
                    {
                    }
                }
                else
                {
                }
            };

            try
            {
                client.OpenReadAsync(new Uri(url, UriKind.Absolute));
            }
            catch
            {
            }
        }

        private static BitmapImage LoadAndResizeImage(Stream imageStream, int maxWidth, int maxHeight)//压缩图片
        {
            try
            {
                BitmapImage original = new BitmapImage();
                original.CreateOptions = BitmapCreateOptions.BackgroundCreation;
                original.SetSource(imageStream);

                int originalWidth = original.PixelWidth;
                int originalHeight = original.PixelHeight;

                double ratio = Math.Min(
                    (double)maxWidth / originalWidth,
                    (double)maxHeight / originalHeight
                );

                if (ratio >= 1)
                {
                    return original;
                }

                int newWidth = (int)(originalWidth * ratio);
                int newHeight = (int)(originalHeight * ratio);

                WriteableBitmap wb = new WriteableBitmap(newWidth, newHeight);

                Image tempImage = new Image();
                tempImage.Source = original;
                tempImage.Width = newWidth;
                tempImage.Height = newHeight;

                wb.Render(tempImage, null);
                wb.Invalidate();

                BitmapImage result = new BitmapImage();
                using (MemoryStream ms = new MemoryStream())
                {
                    wb.SaveJpeg(ms, newWidth, newHeight, 0, 70);
                    ms.Seek(0, SeekOrigin.Begin);
                    result.SetSource(ms);
                }

                original = null;
                GC.Collect();

                return result;
            }
            catch
            {
                return null;
            }
        }
    }
}
