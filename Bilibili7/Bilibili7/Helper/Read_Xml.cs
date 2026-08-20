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
using System.Xml;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Bilibili7.Helper
{
    public class Read_Xml
    {
        public static List<string[]> Get_Xml_Value(string xml, string el,string ab)
        {
            List<string[]> values = new List<string[]>();

            //System.Diagnostics.Debug.WriteLine(xml);

            //using (StringReader sr = new StringReader(Encoding.UTF8.GetBytes(xml)))
            //using (XmlReader reader = XmlReader.Create(sr))
            using (MemoryStream ms = new MemoryStream(Encoding.UTF8.GetBytes(xml)))
            using (XmlReader reader = XmlReader.Create(ms))
            {
                while (reader.Read())
                {
                    if (reader.NodeType == XmlNodeType.Element && reader.Name == el)
                    {
                        string[] p_split = reader.GetAttribute(ab).Split(new[] { "," }, StringSplitOptions.None);
                        string[] Item_temp = { p_split[0], p_split[1], p_split[2], p_split[3], reader.ReadElementContentAsString() };
                        values.Add(Item_temp);
                    }
                }
            }
            return values;
        }
    }
}
