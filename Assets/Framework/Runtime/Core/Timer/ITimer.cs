using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace su
{

    public interface ITimer
    {
        float Delay { get; set; }
        TimerEvent TimerEvent { get; set; }

        bool Loop { get; set; }
    }
}