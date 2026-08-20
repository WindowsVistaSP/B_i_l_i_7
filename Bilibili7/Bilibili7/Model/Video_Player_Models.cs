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

namespace Bilibili7.Model
{
    public class Video_Player_Models
    {
        public static string[] Get_Video_Player(string bvid, string cid)
        {
            string json = Helper.Get_Json.Get(Service.Video_Player_Values.Base_Url(bvid, cid));

            string[] return_temp = new string[2];
            return_temp[0] = Helper.Read_Json.Get_Json_Value(json, Service.Video_Player_Values.Url).Replace("\\u0026", "&");
            return_temp[1] = Helper.Read_Json.Get_Json_Value(json, Service.Video_Player_Values.Size);
            return return_temp;
        }
    }
}
