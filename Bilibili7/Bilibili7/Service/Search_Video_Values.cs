using System;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Ink;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

namespace Bilibili7.Service
{
    public class Search_Video_Values
    {
        public static string Bvid(int i)
        {
            return "data.result[11].data[" + i + "].bvid";
        }

        public static string Title(int i)
        {
            return "data.result[11].data[" + i + "].title";
        }

        public static string Pic(int i)
        {
            return "data.result[11].data[" + i + "].pic";
        }

        public static string Pubdate(int i)
        {
            return "data.result[11].data[" + i + "].pubdate";
        }

        public static string View(int i)
        {
            return "data.result[11].data[" + i + "].play";
        }

        public static string Name(int i)
        {
            return "data.result[11].data[" + i + "].author";
        }

        public static string Base_Url(string keyword, int page)
        {
            return "https://api.bilibili.com/x/web-interface/search/all/v2?keyword=" + HttpUtility.UrlEncode(keyword) + "&search_type=video&page=" + page;
        }
    }
}
