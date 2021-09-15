using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace su
{
    /// <summary>
    /// 消息管理
    /// </summary>
    public class MessageManager
    {
        private static Dictionary<string, Delegate> m_mapEvents = new Dictionary<string, Delegate>();

        private static void OnAddListenerBefore(string key, Delegate callback)
        {
            if (!m_mapEvents.ContainsKey(key))
            {
                m_mapEvents.Add(key, callback);
            }

            Delegate @delegate = m_mapEvents[key];
            if (null != @delegate && @delegate.GetType() != callback.GetType())
            {
                throw new Exception(string.Format("尝试为事件{0}添加不同类型的委托，当前事件所对应的委托是{1}，要添加的委托类型为{2}", key, callback.GetType(), @delegate.GetType()));
            }
        }

        private static bool IsExist(string key, Delegate callback)
        {
            if (m_mapEvents.ContainsKey(key))
            {
                Delegate @delegate = m_mapEvents[key];
                if (null == @delegate)
                {
                    return false;
                }
                else if (@delegate.GetType() != callback.GetType())
                {
                    return false;
                }

                return true;
            }

            return false;
        }

        private static void OnRemoveListenerAfter(string key)
        {
            if (null == m_mapEvents[key])
            {
                m_mapEvents.Remove(key);
            }
        }

        public static void AddListener(string key, Action callback)
        {
            OnAddListenerBefore(key, callback);

            m_mapEvents[key] = (Action)m_mapEvents[key] + callback;
        }

        public static void RemoveListener(string key, Action callback)
        {
            if (IsExist(key, callback))
            {
                m_mapEvents[key] = (Action)m_mapEvents[key] - callback;
            }

            OnRemoveListenerAfter(key);

        }

        public static void AddListener(string key, Action<object> callback)
        {
            OnAddListenerBefore(key, callback);

            m_mapEvents[key] = (Action<object>)m_mapEvents[key] + callback;
        }

        public static void RemoveListener(string key, Action<object> callback)
        {
            if (IsExist(key, callback))
            {
                m_mapEvents[key] = (Action<object>)m_mapEvents[key] - callback;
            }

            OnRemoveListenerAfter(key);
        }

        public static void AddListener(string key, Action<object, object> callback)
        {
            OnAddListenerBefore(key, callback);

            m_mapEvents[key] = (Action<object, object>)m_mapEvents[key] + callback;
        }

        public static void RemoveListener(string key, Action<object, object> callback)
        {
            if (IsExist(key, callback))
            {
                m_mapEvents[key] = (Action<object, object>)m_mapEvents[key] - callback;
            }

            OnRemoveListenerAfter(key);
        }

        public static void AddListener(string key, Action<object, object, object> callback)
        {
            OnAddListenerBefore(key, callback);

            m_mapEvents[key] = (Action<object, object, object>)m_mapEvents[key] + callback;
        }

        public static void RemoveListener(string key, Action<object, object, object> callback)
        {
            if (IsExist(key, callback))
            {
                m_mapEvents[key] = (Action<object, object, object>)m_mapEvents[key] - callback;
            }

            OnRemoveListenerAfter(key);
        }

        public static void RemoveAllListener()
        {
            m_mapEvents.Clear();
        }

        public static void Broadcast(string key)
        {
            if (m_mapEvents.ContainsKey(key))
            {
                Action callback = (Action)m_mapEvents[key];

                callback?.Invoke();
            }
        }
    
    }
}