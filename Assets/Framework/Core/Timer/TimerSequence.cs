using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace su
{

    public class TimerSequence
    {
        private List<ITimer> m_timers = new List<ITimer>();

        public TimerSequence()
        {
            m_timers = new List<ITimer>();
        }

        public TimerSequence Append(float delay, TimerEvent e)
        {
            Add(delay, e);

            return this;
        }

        public TimerSequence AppendInterval(float delay)
        {
            Add(delay, null, false);

            return this;
        }

        public TimerSequence Join(TimerEvent e)
        {
            Add(0f, e);

            return this;
        }

        public void Play()
        {
            float delay = 0;
            foreach (var item in m_timers)
            {
                delay += item.Delay;
                TimerManager.GetInstance().Add(delay, item.TimerEvent, item.Loop);
            }
        }


        private void Add(float delay, TimerEvent e, bool loop = false)
        {
            var timer = new TimerManager.Timer(delay, e, loop);

            m_timers.Add(timer);
        }

    }

}
