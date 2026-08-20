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
    public class Danmu_Models
    {
        public static List<string[]> Get_Danmu(string cid)
        {
            string xml = Helper.Get_Xml.Get(Service.Danmu_Values.Base_Url(cid));
            List<string[]> return_temp_list = Helper.Read_Xml.Get_Xml_Value(xml, Service.Danmu_Values.El, Service.Danmu_Values.Ab);
            //System.Diagnostics.Debug.WriteLine(return_temp_list.Count);
            return return_temp_list;
        }
    }
}
