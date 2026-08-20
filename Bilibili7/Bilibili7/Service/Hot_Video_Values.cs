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
    public class Hot_Video_Values
    {
        public static string Aid(int i)
        {
            return "data.list[" + i + "].aid";
        }

        public static string Pic(int i)
        {
            return "data.list[" + i + "].pic";
        }

        public static string Title(int i)
        {
            return "data.list[" + i + "].title";
        }

        public static string Pubdate(int i)
        {
            return "data.list[" + i + "].pubdate";
        }

        public static string View(int i)
        {
            return "data.list[" + i + "].stat.view";
        }

        public static string Name(int i)
        {
            return "data.list[" + i + "].owner.name";
        }

        public static string Base_Url(int page)
        {
            return "https://api.bilibili.com/x/web-interface/popular?ps=20&pn=" + page;
        }
    }
}
