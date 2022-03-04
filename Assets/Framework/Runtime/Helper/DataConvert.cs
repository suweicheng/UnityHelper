using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace su
{
    public static class DataConvert
    {
        /// <summary>
        /// 十六进制字符串转字节数组
        /// </summary>
        /// <param name="hexString"></param>
        /// <returns></returns>
        public static byte[] HexString2HexBytes(string hexString)
        {
            hexString = hexString.Replace(" ", "").Replace("-","");
            if ((hexString.Length % 2) != 0) hexString += " ";

            byte[] returnBytes = new byte[hexString.Length / 2];
            for (int i = 0; i < returnBytes.Length; i++)
            {
                returnBytes[i] = Convert.ToByte(hexString.Substring(i * 2, 2), 16);
            }

            return returnBytes;
        }

        /// <summary>
        /// 字节数组转十六进制字符串
        /// 1111 => []
        /// </summary>
        /// <param name="bytes"></param>
        /// <param name="split">分隔符</param>
        /// <returns></returns>
        public static string Bytes2HexString(byte[] bytes, string split = "")
        {
            return BitConverter.ToString(bytes).Replace("-", split);
        }

        /// <summary>
        /// 获取长度
        ///     中文：2
        ///     其他：1
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static int GetLength(this string str)
        {
            if (str.Length == 0) return 0;

            byte[] s = System.Text.Encoding.ASCII.GetBytes(str);
            int len = s.Length;
            for (int i = 0; i < s.Length; i++)
            {
                if ((int)s[i] == 63)
                {
                    len += 1;
                }
            }

            return len;
        }
    }
}