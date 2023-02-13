using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace su
{
    public class LogManager : MonoBehaviour
    {
        public bool EnableLog = true;
        public bool EnableSave = true;
        public bool EnableStack = true;
        public bool EnableTime = true;

        public string LogTimeFormat = "HH:mm:ss";

        public void Awake()
        {
            L.EnableLog = EnableLog;
            L.EnableSave = EnableSave;
            L.EnableStack = EnableStack;
            L.EnableTime = EnableTime;

            L.LogTimeFormat = LogTimeFormat;
        }
    }
}