using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

namespace su
{
    public class UnityThread : MonoSingleton<UnityThread>
    {
        private Queue<Action> m_actions = new Queue<Action>();

        #region Unity API

        private void Update()
        {
            while (m_actions.Count > 0)
            {
                m_actions.Dequeue()?.Invoke();
            }
        }

        #endregion

        public void RunOnUnityThread(Action action)
        {
            if (null != action)
            {
                m_actions.Enqueue(action);
            }
        }
    }
}

