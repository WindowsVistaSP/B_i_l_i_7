using System;
using System.IO;
using System.Net;
using System.Threading;
using System.Windows;
using System.IO.IsolatedStorage;

namespace Bilibili7.Helper
{
    public class Get_Json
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

            client.DownloadStringCompleted += (sender, e) =>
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
                    result = e.Result;
                }
                waitHandle.Set();
            };

            client.DownloadStringAsync(new Uri(url));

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
    }
}
