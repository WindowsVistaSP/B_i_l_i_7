using System;
using System.IO;
using System.Net;
using System.Threading;
using System.Windows;
using System.IO.IsolatedStorage;
using System.Text;


namespace Bilibili7.Helper
{
    public class Get_Xml
    {
        
        public static string Get(string url)
        {
            string result = null;
            Exception exception = null;
            AutoResetEvent waitHandle = new AutoResetEvent(false);

            WebClient client = new WebClient();


            client.Headers[HttpRequestHeader.UserAgent] = Headers.UserAgent;
            client.Headers[HttpRequestHeader.Referer] = Headers.Referer;
            client.Headers[HttpRequestHeader.Accept] = Headers.Accept;
            client.Headers[HttpRequestHeader.Cookie] = Headers.Cookie;

            client.OpenReadCompleted += (sender, e) =>
            {
                if (e.Error != null)
                {
                    exception = e.Error;
                }
                else if (e.Cancelled)
                {
                    exception = new Exception("请求被取消");
                }
                else
                {
                    using (Stream stream = e.Result)
                    {
                        byte[] data = ReadAllBytes(stream);
                        result = Read_GZIP.Read_Gzip(data);
                    }
                }
                waitHandle.Set();
            };

            client.OpenReadAsync(new Uri(url));

            if (!waitHandle.WaitOne(30000))
            {
                client.CancelAsync();
                throw new TimeoutException("请求超时");
            }

            if (exception != null)
            {
                throw exception;
            }

            return result;
        }

        private static byte[] ReadAllBytes(Stream stream)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                byte[] buffer = new byte[8192];
                int bytesRead;
                while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) > 0)
                {
                    ms.Write(buffer, 0, bytesRead);
                }
                return ms.ToArray();
            }
        }

    }
}
