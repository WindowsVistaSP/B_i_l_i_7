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
    public class Video_Player_Values
    {
        public const string Url = "data.durl[0].url";
        //public const string Url = "data.durl[0].backup_url[0]";
        public const string Size = "data.durl[0].size";

        public static string Base_Url(string bvid, string cid)
        {
            //return "https://api.bilibili.com/x/player/playurl?cid=" + cid + "&bvid=" + bvid + "&qn=64&fnver=0&fnval=2&fourk=1";
            return "https://api.bilibili.com/x/player/playurl?cid=" + cid + "&bvid=" + bvid + "&qn=16&fnver=0&fnval=2&fourk=1";
        }
    }
}
