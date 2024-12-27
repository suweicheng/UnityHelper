using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace su.Encrypt
{
    public static class DESEncrypt
    {
        public static string Encrypt(string stringToEncrypt, string sKey)
        {
            if (sKey.Length < 8) sKey = sKey.PadRight(8, '0');
            else if (sKey.Length > 8) sKey = sKey.Substring(0, 8);

            DESCryptoServiceProvider des = new DESCryptoServiceProvider();
            byte[] inputByteArray = Encoding.UTF8.GetBytes(stringToEncrypt);
            des.Key = Encoding.UTF8.GetBytes(sKey);
            des.IV = Encoding.UTF8.GetBytes(sKey);

            MemoryStream ms = new MemoryStream();
            CryptoStream cs = new CryptoStream(ms, des.CreateEncryptor(), CryptoStreamMode.Write);
            cs.Write(inputByteArray, 0, inputByteArray.Length);
            cs.FlushFinalBlock();

            StringBuilder ret = new StringBuilder();
            foreach (byte b in ms.ToArray())
            {
                ret.AppendFormat("{0:X2}", b);
            }
            ret.ToString();

            return ret.ToString();
        }


        public static string Decrypt(string stringToDecrypt, string sKey)
        {
            if (sKey.Length < 8) sKey = sKey.PadRight(8, '0');
            else if (sKey.Length > 8) sKey.Substring(0, 8);

            byte[] inputByteArray = new byte[stringToDecrypt.Length / 2];
            for (int x = 0; x < stringToDecrypt.Length / 2; x++)
            {
                int i = (Convert.ToInt32(stringToDecrypt.Substring(x * 2, 2), 16));
                inputByteArray[x] = (byte)i;
            }

            DESCryptoServiceProvider des = new DESCryptoServiceProvider();
            des.Key = Encoding.UTF8.GetBytes(sKey);
            des.IV = Encoding.UTF8.GetBytes(sKey);

            MemoryStream ms = new MemoryStream();
            CryptoStream cs = new CryptoStream(ms, des.CreateDecryptor(), CryptoStreamMode.Write);

            try
            {
                cs.Write(inputByteArray, 0, inputByteArray.Length);
                cs.FlushFinalBlock();
            }
            catch (Exception e)
            {
                return e.ToString();
            }

            //StringBuilder ret = new StringBuilder();
            return Encoding.Default.GetString(ms.ToArray());
        }


        public static string DesEncrypt(this string str, string key)
        {
            return DESEncrypt.Encrypt(str, key);
        }

        public static string DesDecrypt(this string str, string key)
        {
            return DESEncrypt.Decrypt(str, key);
        }

    }

    public static class AESEncrypt
    { 
        
    }

}


