using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using LitJson;

namespace su
{ 
    public static class JsonDataExtensions 
    {
        /// <summary>
        /// Default string.Empty
        /// </summary>
        /// <param name="jsonData"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static string GetString(this JsonData jsonData, string key)
        {
            var jd = jsonData.GetValue(key);
            if (null != jd && jd.IsInt)
            {
                return jd.ToString();
            }

            return string.Empty;
        }

        /// <summary>
        /// Default value : 0
        /// </summary>
        /// <param name="jsonData"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static int GetInt(this JsonData jsonData, string key)
        {
            var jd = jsonData.GetValue(key);
            if (null != jd && jd.IsInt)
            {
                return int.Parse(jd.ToString());
            }

            return 0;
        }

        /// <summary>
        /// Default value : 0
        /// </summary>
        /// <param name="jsonData"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static double GetDouble(this JsonData jsonData, string key)
        {
            var jd = jsonData.GetValue(key);
            if (null != jd && jd.IsDouble)
            {
                return double.Parse(jd.ToString());
            }

            return 0;
        }

        /// <summary>
        /// Default value : 0
        /// </summary>
        /// <param name="jsonData"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static long GetLong(this JsonData jsonData, string key)
        {
            var jd = jsonData.GetValue(key);
            if (null != jd && jd.IsLong)
            {
                return long.Parse(jd.ToString());
            }

            return 0;
        }

        /// <summary>
        /// Default value : false
        /// </summary>
        /// <param name="jsonData"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static bool GetBoolean(this JsonData jsonData, string key)
        {
            var jd = jsonData.GetValue(key);
            if (null != jd && jd.IsBoolean)
            {
                return bool.Parse(jd.ToString());
            }

            return false;
        }

        /// <summary>
        /// Defaule Value : new List<T>
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="jsonData"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static List<T> GetArray<T>(this JsonData jsonData, string key)
        {
            var jd = jsonData.GetValue(key);
            if (null != jd && jd.IsArray)
            {
                return JsonMapper.ToObject<List<T>>(jd.ToJson());
            }

            return new List<T>();
        }


        private static JsonData GetValue(this JsonData jsonData, string key)
        {
            if (jsonData.ContainsKey(key))
            {
                return jsonData[key];
            }

            return null;
        }
    }

}
