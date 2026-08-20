using System;
using System.IO;
using System.IO.IsolatedStorage;
using System.Text;
using ICSharpCode.SharpZipLib.GZip;
using ICSharpCode.SharpZipLib.Zip;
using ICSharpCode.SharpZipLib.Zip.Compression;
using ICSharpCode.SharpZipLib.Zip.Compression.Streams;

namespace Bilibili7.Helper
{
    public class Read_GZIP
    {
        //借助了SharpZipLib
        public static string Read_Gzip(byte[] data)
        {
            try
            {
                // 创建 InflaterInputStream，不校验
                using (MemoryStream ms = new MemoryStream(data))
                using (InflaterInputStream inflater = new InflaterInputStream(ms, new Inflater(true)))
                using (StreamReader reader = new StreamReader(inflater, Encoding.UTF8))
                {
                    return reader.ReadToEnd();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Deflate 解压失败: " + ex.Message);
                return null;
            }
        }
          
    }
}
