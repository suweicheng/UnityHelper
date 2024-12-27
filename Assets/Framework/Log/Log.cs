using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace su
{
    public class L
    {
        public static bool EnableLog = true;
        public static bool EnableStack = true;
        public static bool EnableSave = true;

        public static bool EnableTime = true;

        public static string LogTimeFormat = "HH:mm:ss";//yyyy-MM-dd HH:mm:ss.fff

        private static StreamWriter m_writer;

        private static string logUrl = "";

        static L()
        {
            Init();
        }

        public static void Init()
        {
            var dirUrl = Application.persistentDataPath + "/Log";
            logUrl = dirUrl + "/log_" + DateTime.Now.ToString("yyyy_MM_dd") + ".txt";

            if (!Directory.Exists(dirUrl))
            {
                Directory.CreateDirectory(dirUrl);
            }

            if (!File.Exists(logUrl))
            {
                File.Create(logUrl).Dispose();
            }

            Log("Start Application");

        }

        public static void Log(object obj)
        {
            var message = "【Log】" + GetLogTime() + " " + obj.ToString();

            if (EnableLog)
            {
                Debug.Log(message);
            }

            LogToFile(message);
        }

        public static void LogWarning(object obj)
        {
            var message = "【Warning】" + GetLogTime() + " " + obj.ToString();

            if (EnableLog)
            {
                Debug.Log(message);
            }

            LogToFile(message);
        }

        public static void LogException(object obj)
        {
            var message = "【Exception】" + GetLogTime() + " " + obj.ToString();

            if (EnableLog)
            {
                Debug.Log(message);
            }

            LogToFile(message);
        }

        public static void LogError(object obj)
        {
            var message = "【Error】" + GetLogTime() + " " + obj.ToString();

            if (EnableLog)
            {
                Debug.Log(message);
            }

            LogToFile(message);

        }

        private static void LogToFile(string message)
        {
            if (!EnableSave) return;

            m_writer = File.AppendText(logUrl);
            m_writer.WriteLine(message);

            if (L.EnableStack) m_writer.WriteLine(StackTraceUtility.ExtractStackTrace());

            m_writer.Flush();
            m_writer.Dispose();
            m_writer.Close();

        }

        private static string GetLogTime()
        {
            return EnableTime ? "【" + DateTime.Now.ToString(LogTimeFormat) + "】" : "";
        }

    }
}


