using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace su
{
    public static class DataConverter
    {
        /// <summary>
        /// 十六进制字符串转字节数组
        /// </summary>
        /// <param name="hexString"></param>
        /// <returns></returns>
        public static byte[] HexString2HexBytes(string hexString)
        {
            hexString = hexString.Replace(" ", "").Replace("-", "");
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

        /// <summary>
        /// 字符串转十六进制字节数组
        /// </summary>
        /// <param name="hexString"></param>
        /// <returns></returns>
        public static byte[] ToHexBytes(this string hexString)
        {
            return HexString2HexBytes(hexString);
        }

        /// <summary>
        /// ASCII转字符串
        /// </summary>
        /// <returns></returns>
        public static string ASCII2String(byte[] bytes)
        {
            int len = bytes.Length;
            string str = "";

            for (int j = 0; j < len; j++)
            {
                if (bytes[j] != 0)
                {
                    if (bytes[j] > 1 && bytes[j] < 127)//是ASCII码，直接转
                    {
                        str += Encoding.Default.GetString(bytes, j, 1);
                        j++;
                    }
                    else
                    {
                        byte[] tmp = new byte[2];
                        tmp[0] = bytes[j];
                        tmp[1] = bytes[j + 1];
                        str += Encoding.Default.GetString(tmp, 0, 2);
                        j = j + 2;
                    }
                }
                else
                {
                    j++;
                }
            }

            return str;
        }

        public static string Str2ASCII(String str)
        {
            try
            {
                //这里我们将采用2字节一个汉字的方法来取出汉字的16进制码
                byte[] textbuf = Encoding.Default.GetBytes(str);
                //用来存储转换过后的ASCII码
                string textAscii = string.Empty;

                for (int i = 0; i < textbuf.Length; i++)
                {
                    textAscii += textbuf[i].ToString("X");
                }
                return textAscii;
            }
            catch (Exception ex)
            {
                //Log.WriteLog4("含中文字符串转ASCII异常" + ex.Message);
            }
            return "";
        }

        public static string ASCII2Str(string textAscii)
        {
            try
            {
                int k = 0;//字节移动偏移量

                byte[] buffer = new byte[textAscii.Length / 2];//存储变量的字节

                for (int i = 0; i < textAscii.Length / 2; i++)
                {
                    //每两位合并成为一个字节
                    buffer[i] = byte.Parse(textAscii.Substring(k, 2), System.Globalization.NumberStyles.HexNumber);
                    k = k + 2;
                }
                //将字节转化成汉字
                return Encoding.Default.GetString(buffer);
            }
            catch (Exception ex)
            {
                //Log.WriteLog4("ASCII转含中文字符串异常" + ex.Message);
            }
            return "";
        }

    }
}