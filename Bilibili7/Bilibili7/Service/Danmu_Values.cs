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
    public class Danmu_Values
    {
        public const string Ab = "p";
        public const string El = "d";

        public static string Base_Url(string cid)
        {
            return "https://api.bilibili.com/x/v1/dm/list.so?oid=" + cid;
            //return "https://comment.bilibili.com/" + cid + ".xml";
        }
    }
}
