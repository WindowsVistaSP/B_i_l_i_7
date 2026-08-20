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
    public class Video_Info_Models
    {
        public static string[] Get_Video_Info(string aid_bvid, bool Is_bvid)
        {
            string json = Helper.Get_Json.Get(Service.Video_Info_Values.Base_Url(aid_bvid, Is_bvid));

            string[] return_temp = new string[7];
            return_temp[0] = Helper.Read_Json.Get_Json_Value(json, Service.Video_Info_Values.Bvid);
            return_temp[1] = Helper.Read_Json.Get_Json_Value(json, Service.Video_Info_Values.Cid);
            return_temp[2] = Helper.Read_Json.Get_Json_Value(json, Service.Video_Info_Values.Title);
            return_temp[3] = Helper.Read_Json.Get_Json_Value(json, Service.Video_Info_Values.Pic).Replace("\\u0026", "&");
            return_temp[4] = Helper.Read_Json.Get_Json_Value(json, Service.Video_Info_Values.Pubdate);
            return_temp[5] = Helper.Read_Json.Get_Json_Value(json, Service.Video_Info_Values.View);
            return_temp[6] = Helper.Read_Json.Get_Json_Value(json, Service.Video_Info_Values.Name);
            return return_temp;
        }
    }
}
