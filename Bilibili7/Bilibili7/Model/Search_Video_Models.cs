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
using System.Collections.Generic;

namespace Bilibili7.Model
{
    public class Search_Video_Models
    {
        public static List<string[]> Get_Search_Video(string keyword, int page,string type)
        {
            string json = Helper.Get_Json.Get(Service.Search_Video_Values.Base_Url(keyword, page));

            List<string[]> return_temp_list = new List<string[]>();
            for (int i = 0; i < 20; i++)
            {
                string[] return_temp = new string[6];
                return_temp[0] = Helper.Read_Json.Get_Json_Value(json, Service.Search_Video_Values.Bvid(i));
                return_temp[1] = Helper.Read_Json.Get_Json_Value(json, Service.Search_Video_Values.Title(i)).Replace("\\u003cem class=\\\"keyword\\\"\\u003e", "").Replace("\\u003c/em\\u003e", "");
                return_temp[2] = "http:" + Helper.Read_Json.Get_Json_Value(json, Service.Search_Video_Values.Pic(i)).Replace("\\u0026", "&");
                return_temp[3] = Helper.Read_Json.Get_Json_Value(json, Service.Search_Video_Values.Pubdate(i));
                return_temp[4] = Helper.Read_Json.Get_Json_Value(json, Service.Search_Video_Values.View(i));
                return_temp[5] = Helper.Read_Json.Get_Json_Value(json, Service.Search_Video_Values.Name(i));
                return_temp_list.Add(return_temp);

                if (!Helper.Download_Pic.Is_enabled)
                {
                    Helper.Download_File.Download(return_temp[2], type, i);
                }
            }
            return return_temp_list;
        }
    }
}
