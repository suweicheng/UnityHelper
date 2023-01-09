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
                m_mapEvents.Add(key, null);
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

        public static void AddListener<T>(string key, Action<T> callback)
        {
            OnAddListenerBefore(key, callback);

            m_mapEvents[key] = (Action<T>)m_mapEvents[key] + callback;
        }

        public static void RemoveListener<T>(string key, Action<T> callback)
        {
            if (IsExist(key, callback))
            {
                m_mapEvents[key] = (Action<T>)m_mapEvents[key] - callback;
            }

            OnRemoveListenerAfter(key);
        }

        public static void AddListener<T, T1>(string key, Action<T, T1> callback)
        {
            OnAddListenerBefore(key, callback);

            m_mapEvents[key] = (Action<T, T1>)m_mapEvents[key] + callback;
        }

        public static void RemoveListener<T, T1>(string key, Action<T, T1> callback)
        {
            if (IsExist(key, callback))
            {
                m_mapEvents[key] = (Action<T, T1>)m_mapEvents[key] - callback;
            }

            OnRemoveListenerAfter(key);
        }

        public static void AddListener<T, T1, T2>(string key, Action<T, T1, T2> callback)
        {
            OnAddListenerBefore(key, callback);

            m_mapEvents[key] = (Action<T, T1, T2>)m_mapEvents[key] + callback;
        }

        public static void RemoveListener<T, T1, T2>(string key, Action<T, T1, T2> callback)
        {
            if (IsExist(key, callback))
            {
                m_mapEvents[key] = (Action<T, T1, T2>)m_mapEvents[key] - callback;
            }

            OnRemoveListenerAfter(key);
        }

        public static void RemoveListeners(string key)
        {
            if (m_mapEvents.ContainsKey(key))
            {
                m_mapEvents.Remove(key);
            }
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

        public static void Broadcast<T>(string key, T obj)
        {
            if (m_mapEvents.ContainsKey(key))
            {
                Action<T> callback = (Action<T>)m_mapEvents[key];

                callback?.Invoke(obj);
            }
        }

        public static void Broadcast<T, T1>(string key, T obj, T1 obj1)
        {
            if (m_mapEvents.ContainsKey(key))
            {
                Action<T, T1> callback = (Action<T, T1>)m_mapEvents[key];

                callback?.Invoke(obj, obj1);
            }
        }

        public static void Broadcast<T, T1, T2>(string key, T obj, T1 obj1, T2 obj2)
        {
            if (m_mapEvents.ContainsKey(key))
            {
                Action<T, T1, T2> callback = (Action<T, T1, T2>)m_mapEvents[key];

                callback?.Invoke(obj, obj1, obj2);
            }
        }

    }
}