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

namespace Bilibili7.Helper
{
    public class Format_Convert
    {
        public static string Short_Date(string date)
        {
            DateTime epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            DateTime utcTime = epoch.AddSeconds(long.Parse(date));
            DateTime localTime = utcTime.ToLocalTime();

            return localTime.ToString("yyyy-MM-dd");
        }

        public static string Long_Date(string date)
        {
            DateTime epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            DateTime utcTime = epoch.AddSeconds(long.Parse(date));
            DateTime localTime = utcTime.ToLocalTime();

            return localTime.ToString("yyyy-MM-dd HH:mm:ss");
        }

        public static string View_Num(string view)
        {
            long view_temp = 0;
            try
            {
                view_temp = long.Parse(view);
            }
            catch
            {
                view_temp = 0;
            }
            if (view_temp >= 100000000)
            {
                string view_temp_temp = view_temp / 10000000 + "";
                return view_temp_temp.Insert(view_temp_temp.Length - 1, ".") +"亿";
            }
            else if (view_temp >= 10000)
            {
                string view_temp_temp = view_temp / 1000 + "";
                return view_temp_temp.Insert(view_temp_temp.Length - 1, ".") + "万";
            }
            else
            {
                return view;
            }

        }

        public static SolidColorBrush RGB_color(int rgb)
        {
            byte r = (byte)((rgb >> 16) & 0xFF);
            byte g = (byte)((rgb >> 8) & 0xFF);
            byte b = (byte)(rgb & 0xFF);
            return new SolidColorBrush(Color.FromArgb(255, r, g, b));
        }
    }
}
