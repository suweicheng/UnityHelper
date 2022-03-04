using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using System.Threading;

namespace su
{

    public class TimerManager : MonoSingleton<TimerManager>
    {
        private Dictionary<ITimer, float> m_timers = new Dictionary<ITimer, float>();
        private List<ITimer> m_tmpTimers = new List<ITimer>();

        #region Unity API

        private void Update()
        {
            lock (m_staticSyncRoot)
            {
                foreach (var item in m_timers.Keys)
                {
                    if (m_timers[item] <= Time.time)
                    {
                        m_tmpTimers.Add(item);
                    }
                }

                for (int i = 0; i < m_tmpTimers.Count; i++)
                {
                    var timer = m_tmpTimers[i];

                    if (null != timer.TimerEvent)
                    {
                        timer.TimerEvent.Invoke();
                    }

                    if (timer.Loop)
                    {
                        m_timers[timer] = timer.Delay + Time.time;
                    }
                    else
                    {
                        m_timers.Remove(timer);
                    }
                }

                m_tmpTimers.Clear();
            }
        }

        protected override void OnDestroy()
        {
            this.Clear();

            base.OnDestroy();
        }

        #endregion

        #region Public

        public static TimerSequence Sequence()
        {
            return new TimerSequence();
        }

        public ITimer Add(ITimer timer)
        {
            lock (m_staticSyncRoot)
            {
                m_timers.Add(timer, timer.Delay + Time.time);
            }

            return timer;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="delay"></param>
        /// <param name="e"></param>
        /// <param name="loop"></param>
        /// <returns></returns>
        public ITimer Add(float delay, TimerEvent e, bool loop = false)
        {
            Timer timer = new Timer(delay, e, loop);

            lock (m_staticSyncRoot)
            {
                m_timers.Add(timer, delay + Time.time);
            }

            return timer;
        }

        public void Remove(ITimer timer)
        {
            lock (m_staticSyncRoot)
            {
                if (m_timers.ContainsKey(timer))
                {
                    m_timers.Remove(timer);
                }
            }
        }

        public void RemoveAll()
        {
            lock (m_staticSyncRoot)
            {
                m_timers.Clear();
            }
        }

        public void Clear()
        {
            lock (m_staticSyncRoot)
            {
                m_timers.Clear();
            }
        }

        public void Kill(ITimer timer)
        {
            lock (m_staticSyncRoot)
            {
                if (m_timers.ContainsKey(timer))
                {
                    m_timers.Remove(timer);
                }

            }
        }

        public void KillAll()
        {
            lock (m_staticSyncRoot)
            {
                m_timers.Clear();
            }
        }

        #endregion

        public class Timer : ITimer
        {
            public Timer(float delay, TimerEvent e, bool loop)
            {
                this.Delay = delay;
                this.TimerEvent = e;
                this.Loop = loop;
            }

            public float Delay { get; set; }
            public TimerEvent TimerEvent { get; set; }
            public bool Loop { get; set; }

        }
    }
}