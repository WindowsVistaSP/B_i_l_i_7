using System;
using System.IO;
using System.Net;
using System.Threading;
using System.Windows;
using System.IO.IsolatedStorage;
using System.Collections.Generic;
using System.Text;

namespace Bilibili7.Helper
{
    public class Read_Json
    {
        //鉴于wp7对json的支持并不友好,于是就直接用ai写了一个暴力解析的类
        public static string Get_Json_Value(string json, string json_path)
        {
            try
            {
                if (string.IsNullOrEmpty(json) || string.IsNullOrEmpty(json_path))
                {
                    return null;
                }

                json = json.Trim();
                string[] segments = json_path.Split('.');
                object current = ParseJson(json);

                foreach (string segment in segments)
                {
                    if (current == null)
                    {
                        return null;
                    }

                    if (segment.Contains("[") && segment.Contains("]"))
                    {
                        int startBracket = segment.IndexOf('[');
                        int endBracket = segment.IndexOf(']');
                        string propName = segment.Substring(0, startBracket);
                        string indexStr = segment.Substring(startBracket + 1, endBracket - startBracket - 1);
                        int index = Convert.ToInt32(indexStr);

                        if (!string.IsNullOrEmpty(propName))
                        {
                            if (!(current is Dictionary<string, object>))
                                return null;

                            var dict = (Dictionary<string, object>)current;
                            if (!dict.ContainsKey(propName))
                                return null;

                            current = dict[propName];
                        }

                        if (!(current is List<object>))
                            return null;

                        var list = (List<object>)current;
                        if (index < 0 || index >= list.Count)
                            return null;

                        current = list[index];
                    }
                    else
                    {
                        if (!(current is Dictionary<string, object>))
                            return null;

                        var dict = (Dictionary<string, object>)current;
                        if (!dict.ContainsKey(segment))
                            return null;

                        current = dict[segment];
                    }
                }

                if (current == null)
                    return null;

                if (current is string || current is int || current is long ||
                    current is double || current is bool || current is decimal)
                {
                    return current.ToString();
                }

                return SerializeValue(current);
            }
            catch// (Exception ex)
            {
                //System.Diagnostics.Debug.WriteLine("JSON解析错误: " + ex.Message);
                return null;
            }
        }

        private static object ParseJson(string json)
        {
            if (string.IsNullOrEmpty(json))
                return null;

            json = json.Trim();

            if (json.StartsWith("{"))
            {
                return ParseObject(json);
            }
            else if (json.StartsWith("["))
            {
                return ParseArray(json);
            }
            else
            {
                return ParseValue(json);
            }
        }

        private static Dictionary<string, object> ParseObject(string json)
        {
            var dict = new Dictionary<string, object>();
            json = json.Trim();

            if (json.StartsWith("{") && json.EndsWith("}"))
            {
                json = json.Substring(1, json.Length - 2).Trim();
            }
            else
            {
                return null;
            }

            if (string.IsNullOrEmpty(json))
                return dict;

            var pairs = SplitJson(json, ',');

            foreach (string pair in pairs)
            {
                if (string.IsNullOrWhiteSpace(pair))
                    continue;

                int colonIndex = FindColonIndex(pair);
                if (colonIndex == -1)
                    continue;

                string key = pair.Substring(0, colonIndex).Trim();
                string value = pair.Substring(colonIndex + 1).Trim();

                if (key.StartsWith("\"") && key.EndsWith("\""))
                    key = key.Substring(1, key.Length - 2);
                else if (key.StartsWith("'") && key.EndsWith("'"))
                    key = key.Substring(1, key.Length - 2);

                object parsedValue = ParseJson(value);
                dict[key] = parsedValue;
            }

            return dict;
        }

        private static List<object> ParseArray(string json)
        {
            var list = new List<object>();
            json = json.Trim();

            if (json.StartsWith("[") && json.EndsWith("]"))
            {
                json = json.Substring(1, json.Length - 2).Trim();
            }
            else
            {
                return null;
            }

            if (string.IsNullOrEmpty(json))
                return list;

            var items = SplitJson(json, ',');

            foreach (string item in items)
            {
                if (string.IsNullOrWhiteSpace(item))
                    continue;

                object parsedItem = ParseJson(item.Trim());
                list.Add(parsedItem);
            }

            return list;
        }

        private static object ParseValue(string json)
        {
            json = json.Trim();

            if (string.IsNullOrEmpty(json))
                return null;

            if (json.StartsWith("\"") && json.EndsWith("\""))
            {
                return json.Substring(1, json.Length - 2);
            }

            if (json.StartsWith("'") && json.EndsWith("'"))
            {
                return json.Substring(1, json.Length - 2);
            }

            if (json == "true")
                return true;
            if (json == "false")
                return false;
            if (json == "null")
                return null;

            // WP7兼容的数字解析
            try
            {
                // 尝试解析为整数
                if (json.IndexOf('.') == -1)
                {
                    long longValue = 0;
                    if (long.TryParse(json, out longValue))
                        return longValue;
                }
                else
                {
                    double doubleValue = 0;
                    if (double.TryParse(json, out doubleValue))
                        return doubleValue;
                }
            }
            catch
            {
                // 解析失败，返回字符串
            }

            return json;
        }

        private static string SerializeValue(object value)
        {
            if (value == null)
                return "null";

            if (value is string)
                return "\"" + value + "\"";

            if (value is bool)
                return value.ToString().ToLower();

            if (value is int || value is long || value is double || value is decimal)
                return value.ToString();

            if (value is Dictionary<string, object>)
            {
                var dict = (Dictionary<string, object>)value;
                var sb = new StringBuilder();
                sb.Append("{");
                bool first = true;
                foreach (var kvp in dict)
                {
                    if (!first) sb.Append(",");
                    sb.Append("\"").Append(kvp.Key).Append("\":");
                    sb.Append(SerializeValue(kvp.Value));
                    first = false;
                }
                sb.Append("}");
                return sb.ToString();
            }

            if (value is List<object>)
            {
                var list = (List<object>)value;
                var sb = new StringBuilder();
                sb.Append("[");
                bool first = true;
                foreach (var item in list)
                {
                    if (!first) sb.Append(",");
                    sb.Append(SerializeValue(item));
                    first = false;
                }
                sb.Append("]");
                return sb.ToString();
            }

            return value.ToString();
        }

        private static List<string> SplitJson(string json, char separator)
        {
            var result = new List<string>();
            int depth = 0;
            int start = 0;
            bool inString = false;
            char stringChar = '\0';

            for (int i = 0; i < json.Length; i++)
            {
                char c = json[i];

                if (!inString && (c == '"' || c == '\''))
                {
                    inString = true;
                    stringChar = c;
                }
                else if (inString && c == stringChar && (i == 0 || json[i - 1] != '\\'))
                {
                    inString = false;
                }

                if (inString)
                    continue;

                if (c == '{' || c == '[')
                    depth++;
                else if (c == '}' || c == ']')
                    depth--;
                else if (c == separator && depth == 0)
                {
                    string item = json.Substring(start, i - start).Trim();
                    if (!string.IsNullOrEmpty(item))
                        result.Add(item);
                    start = i + 1;
                }
            }

            string lastItem = json.Substring(start).Trim();
            if (!string.IsNullOrEmpty(lastItem))
                result.Add(lastItem);

            return result;
        }

        private static int FindColonIndex(string json)
        {
            bool inString = false;
            char stringChar = '\0';
            int depth = 0;

            for (int i = 0; i < json.Length; i++)
            {
                char c = json[i];

                if (!inString && (c == '"' || c == '\''))
                {
                    inString = true;
                    stringChar = c;
                }
                else if (inString && c == stringChar && (i == 0 || json[i - 1] != '\\'))
                {
                    inString = false;
                }

                if (inString)
                    continue;

                if (c == '{' || c == '[')
                    depth++;
                else if (c == '}' || c == ']')
                    depth--;
                else if (c == ':' && depth == 0)
                    return i;
            }

            return -1;
        }
    }
}
