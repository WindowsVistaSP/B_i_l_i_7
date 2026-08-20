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
    public class Hot_Video_Models
    {

        public static List<string[]> Get_Hot_Video(int page)
        {


            string json = Helper.Get_Json.Get(Service.Hot_Video_Values.Base_Url(page));
            List<string[]> return_temp_list = new List<string[]>();
            for (int i = 0; i < 20; i++)
            {
                string[] return_temp = new string[6];
                return_temp[0] = Helper.Read_Json.Get_Json_Value(json, Service.Hot_Video_Values.Aid(i));
                return_temp[1] = Helper.Read_Json.Get_Json_Value(json, Service.Hot_Video_Values.Title(i));
                return_temp[2] = Helper.Read_Json.Get_Json_Value(json, Service.Hot_Video_Values.Pic(i)).Replace("\\u0026", "&");
                return_temp[3] = Helper.Read_Json.Get_Json_Value(json, Service.Hot_Video_Values.Pubdate(i));
                return_temp[4] = Helper.Read_Json.Get_Json_Value(json, Service.Hot_Video_Values.View(i));
                return_temp[5] = Helper.Read_Json.Get_Json_Value(json, Service.Hot_Video_Values.Name(i));
                return_temp_list.Add(return_temp);
            }
            return return_temp_list;
        }
    }
}
