using System;
using System.IO;
using System.Net;
using System.Threading;
using System.Windows;
using System.IO.IsolatedStorage;

namespace Bilibili7.Helper
{
    public class Download_File
    {
        public static string Make_Path(string type, int num)
        {
            string file_path = "temp_" + type + "_" + num;
            if (type == "E")
            {
                file_path += ".mp4";
            }
            else
            {
                file_path += ".jpg";
            }
            return file_path;
        }

        public static void Download(string url)
        {
            string file_path = "temp.mp4";

            Exception exception = null;
            AutoResetEvent waitHandle = new AutoResetEvent(false);
            byte[] fileData = null;

            WebClient client = new WebClient();

            client.Headers[HttpRequestHeader.UserAgent] = Headers.UserAgent;
            client.Headers[HttpRequestHeader.Referer] = Headers.Referer;

            client.OpenReadCompleted += (sender, e) =>
            {
                if (e.Error != null)
                {
                    exception = e.Error;
                }
                else if (e.Cancelled)
                {
                    exception = new Exception("下载被取消");
                }
                else
                {
                    try
                    {
                        using (Stream stream = e.Result)
                        {
                            using (MemoryStream ms = new MemoryStream())
                            {
                                byte[] buffer = new byte[8192];
                                int bytesRead;
                                while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) > 0)
                                {
                                    ms.Write(buffer, 0, bytesRead);
                                }
                                fileData = ms.ToArray();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        exception = ex;
                    }
                }
                waitHandle.Set();
            };

            try
            {
                client.OpenReadAsync(new Uri(url));
            }
            catch (Exception ex)
            {
                throw new Exception("启动下载失败: " + ex.Message);
            }

            if (!waitHandle.WaitOne(300000))
            {
                client.CancelAsync();
                throw new TimeoutException("下载超时（5分钟）");
            }

            if (exception != null)
            {
                throw new Exception("下载失败: " + exception.Message);
            }

            if (fileData == null || fileData.Length == 0)
            {
                throw new Exception("下载的数据为空");
            }

            // 保存到独立存储
            try
            {
                using (IsolatedStorageFile storage = IsolatedStorageFile.GetUserStoreForApplication())
                {
                    string directory = Path.GetDirectoryName(file_path);
                    if (!string.IsNullOrEmpty(directory) && !storage.DirectoryExists(directory))
                    {
                        storage.CreateDirectory(directory);
                    }

                    using (IsolatedStorageFileStream fileStream = new IsolatedStorageFileStream(
                        file_path, FileMode.Create, FileAccess.Write, storage))
                    {
                        fileStream.Write(fileData, 0, fileData.Length);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("保存文件到独立存储失败: " + ex.Message);
            }
        }

        public static void Download(string url, string type, int num)
        {
            string file_path = Make_Path(type, num);

            Exception exception = null;
            AutoResetEvent waitHandle = new AutoResetEvent(false);
            byte[] fileData = null;

            WebClient client = new WebClient();

            client.Headers[HttpRequestHeader.UserAgent] = Headers.UserAgent;
            client.Headers[HttpRequestHeader.Referer] = Headers.Referer;

            client.OpenReadCompleted += (sender, e) =>
            {
                if (e.Error != null)
                {
                    exception = e.Error;
                }
                else if (e.Cancelled)
                {
                    exception = new Exception("下载被取消");
                }
                else
                {
                    try
                    {
                        using (Stream stream = e.Result)
                        {
                            using (MemoryStream ms = new MemoryStream())
                            {
                                byte[] buffer = new byte[8192];
                                int bytesRead;
                                while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) > 0)
                                {
                                    ms.Write(buffer, 0, bytesRead);
                                }
                                fileData = ms.ToArray();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        exception = ex;
                    }
                }
                waitHandle.Set();
            };

            try
            {
                client.OpenReadAsync(new Uri(url));
            }
            catch (Exception ex)
            {
                throw new Exception("启动下载失败: " + ex.Message);
            }

            if (!waitHandle.WaitOne(120000))
            {
                client.CancelAsync();
                throw new TimeoutException("下载超时（2分钟）");
            }

            if (exception != null)
            {
                throw new Exception("下载失败: " + exception.Message);
            }

            if (fileData == null || fileData.Length == 0)
            {
                throw new Exception("下载的数据为空");
            }

            // 保存到独立存储
            try
            {
                using (IsolatedStorageFile storage = IsolatedStorageFile.GetUserStoreForApplication())
                {
                    string directory = Path.GetDirectoryName(file_path);
                    if (!string.IsNullOrEmpty(directory) && !storage.DirectoryExists(directory))
                    {
                        storage.CreateDirectory(directory);
                    }

                    using (IsolatedStorageFileStream fileStream = new IsolatedStorageFileStream(
                        file_path, FileMode.Create, FileAccess.Write, storage))
                    {
                        fileStream.Write(fileData, 0, fileData.Length);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("保存文件到独立存储失败: " + ex.Message);
            }
        }

        // 从独立存储读取文件
        public static string ReadFileFromIsolatedStorage(string fileName)
        {
            using (IsolatedStorageFile storage = IsolatedStorageFile.GetUserStoreForApplication())
            {
                if (storage.FileExists(fileName))
                {
                    using (IsolatedStorageFileStream fileStream = new IsolatedStorageFileStream(
                        fileName, FileMode.Open, FileAccess.Read, storage))
                    using (StreamReader reader = new StreamReader(fileStream))
                    {
                        return reader.ReadToEnd();
                    }
                }
                return null;
            }
        }

        // 检查文件是否存在于独立存储
        public static bool FileExistsInIsolatedStorage(string fileName)
        {
            using (IsolatedStorageFile storage = IsolatedStorageFile.GetUserStoreForApplication())
            {
                return storage.FileExists(fileName);
            }
        }

        // 删除独立存储中的文件
        public static void DeleteFileFromIsolatedStorage(string fileName)
        {
            using (IsolatedStorageFile storage = IsolatedStorageFile.GetUserStoreForApplication())
            {
                if (storage.FileExists(fileName))
                {
                    storage.DeleteFile(fileName);
                }
            }
        }

        // 获取文件列表
        public static string[] GetFilesInIsolatedStorage()
        {
            using (IsolatedStorageFile storage = IsolatedStorageFile.GetUserStoreForApplication())
            {
                return storage.GetFileNames("*");
            }
        }
    }
}
