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
    public class Video_Info_Values
    {
        public const string Pic = "data.pic";
        public const string Title = "data.title";
        public const string Pubdate = "data.pubdate";
        public const string View = "data.stat.view";
        public const string Name = "data.owner.name";
        public const string Cid = "data.pages[0].cid";
        public const string Bvid = "data.bvid";

        public static string Base_Url(string aid_bvid, bool Is_bvid)
        {
            if (Is_bvid)
            {
                return "http://api.bilibili.com/x/web-interface/view?bvid=" + aid_bvid;
            }
            else
            {
                return "http://api.bilibili.com/x/web-interface/view?aid=" + aid_bvid;
            }
        }
    }
}
