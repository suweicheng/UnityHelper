using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using uPLibrary.Networking.M2Mqtt;
using uPLibrary.Networking.M2Mqtt.Messages;
using uPLibrary.Networking.M2Mqtt.Utility;
using uPLibrary.Networking.M2Mqtt.Exceptions;
using su;
using System.Net;
using System;
using System.Linq;
using System.Text;
using static uPLibrary.Networking.M2Mqtt.MqttClient;
using System.Text.RegularExpressions;

namespace su
{
    public enum QosLevel : byte
    {
        AtMostOnce = 0x00,
        AtLeastOnce = 0x01,
        ExactlyOnce = 0x02
    }

    public class MQTTManager : MonoSingleton<MQTTManager>
    {
        public string IP = "127.0.0.1";
        public int Port = 1883;

        public string Username = "admin";
        public string Password = "admin";

        public bool AutoConnect = true;

        private MqttClient client;

        private Dictionary<string, List<Action<MqttMsgPublishEventArgs>>> m_mapMQTTCallback = new Dictionary<string, List<Action<MqttMsgPublishEventArgs>>>();

        private Queue<Action> m_callbackQueue = new Queue<Action>();

        public float CheckConnectTime = 60;
        private float m_timer = 0;
        private bool m_onConnect = false;


        #region Unity API

        protected override void Awake()
        {
            base.Awake();

            if (AutoConnect)
            {
                Connect();
            }

        }

        private void Update()
        {
            if (m_onConnect)
            {
                m_timer += Time.deltaTime;
                if (m_timer > CheckConnectTime)
                { 
                    
                }
            }
        }

        public void FixedUpdate()
        {
            if (m_callbackQueue.Count > 0)
            {
                m_callbackQueue.Dequeue()?.Invoke();
            }

        }

        public void Destroy()
        {
            if (null != client && client.IsConnected)
            {
                client.Disconnect();
            }
        }

        #endregion

        /// <summary>
        /// MQTT 订阅回调
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void MqttMsgPublishReceived(object sender, MqttMsgPublishEventArgs e)
        {
            //Debug.Log(e.Topic + ":" + Encoding.UTF8.GetString(e.Message));

            foreach (var item in m_mapMQTTCallback)
            {
                if (Regex.IsMatch(e.Topic, item.Key))
                {
                    foreach (var callback in m_mapMQTTCallback[item.Key])
                    {
                        m_callbackQueue.Enqueue(() =>
                        {
                            callback.Invoke(e);
                        });
                    }
                }
            }

        }

        #region public

        /// <summary>
        /// init 
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="port"></param>
        /// <param name="username"></param>
        /// <param name="password"></param>
        public void Init(string ip, int port, string username = null, string password = null)
        {
            this.IP = ip;
            this.Port = port;
            this.Username = username;
            this.Password = password;
        }

        public bool IsConnected { get => null != client && client.IsConnected; }

        public void Connect()
        {
            client = new MqttClient(IPAddress.Parse(IP).ToString(), Port, false, null);
            string clientId = Guid.NewGuid().ToString();

            try
            {
                client.Connect(clientId, Username, Password);
                client.MqttMsgPublishReceived += MqttMsgPublishReceived;
            }
            catch (Exception e)
            {
                Debug.Log(e.Message);
            }

        }

        #region Publish

        public void Publish(string topic, string msg)
        {
            if (client.IsConnected)
            {
                client.Publish(topic, Encoding.UTF8.GetBytes(msg));
            }
        }

        public void Publish(string topic, byte[] msg)
        {
            if (client.IsConnected)
            {
                client.Publish(topic, msg);
            }
        }

        #endregion

        #region Publish Reveiced

        public void AddMqttPublishReceived(MqttMsgPublishEventHandler callback)
        {
            if (client.IsConnected)
            {
                client.MqttMsgPublishReceived += callback;
            }
        }

        public void RemoveMqttPublishReceived(MqttMsgPublishEventHandler callback)
        {
            if (client.IsConnected)
            {
                client.MqttMsgPublishReceived -= callback;
            }
        }

        #endregion
       

        public void Subscribe(string topic, QosLevel qosLevels)
        {
            client.Subscribe(new string[] { topic }, new byte[] { (byte)qosLevels });
        }

        public void Subscribe(string[] topics, QosLevel qosLevels)
        {
            int len = topics.Length;
            byte[] qLevels = new byte[len];
            for (int i = 0; i < qLevels.Length; i++)
            {
                qLevels[i] = (byte)qosLevels;
            }

            client.Subscribe(topics, qLevels);
        }

        public void Subscribe(string[] topics, QosLevel[] qosLevels)
        {
            if (topics.Length != qosLevels.Length)
            {
                Debug.LogError("topics and qos levels lists length don't match");
            }

            byte[] qLevels = new byte[topics.Length];
            for (int i = 0; i < qLevels.Length; i++)
            {
                qLevels[i] = (byte)qosLevels[i];
            }

            client.Subscribe(topics, qLevels);
        }

        public void Subscribe(Dictionary<string, QosLevel> topics)
        {
            foreach (var item in topics)
            {
                if (null != item.Key) Subscribe(item.Key, item.Value);
            }
        }

        public void Subscribe(string topic, QosLevel qosLevels, Action<MqttMsgPublishEventArgs> callback)
        {
            Subscribe(topic, qosLevels);

            RegisterCallback(topic, callback);
        }

        public void Unsubscribe(string topic)
        {
            client.Unsubscribe(new string[] { topic });
        }

        public void Unsubscribe(string[] topics)
        {
            client.Unsubscribe(topics);
        }

        public void Unsubscribe(string topic, Action<MqttMsgPublishEventArgs> callback)
        {
            Unsubscribe(topic);

            RemoveCallback(topic, callback);

        } 

        /// <summary>
        /// 
        /// </summary>
        /// <param name="topic"></param>
        /// <param name="callback"></param>
        public void RegisterCallback(string topic, Action<MqttMsgPublishEventArgs> callback)
        {
            var key = ConvertTopic(topic);

            if (!m_mapMQTTCallback.ContainsKey(key))
            {
                m_mapMQTTCallback.Add(key, new List<Action<MqttMsgPublishEventArgs>>() { });
            }

            if (!m_mapMQTTCallback[key].Exists(c => c == callback))
            {
                m_mapMQTTCallback[key].Add(callback);
            }

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="topic"></param>
        /// <param name="callback"></param>
        public void RemoveCallback(string topic, Action<MqttMsgPublishEventArgs> callback)
        {
            var key = ConvertTopic(topic);

            if (m_mapMQTTCallback.ContainsKey(key))
            {
                if (m_mapMQTTCallback[key].Contains(callback))
                {
                    m_mapMQTTCallback[key].Remove(callback);
                }
            }
        }

        public void RegisterCallback(Dictionary<string, Action<MqttMsgPublishEventArgs>> callbacks)
        {
            foreach (var item in callbacks)
            {
                var topic = item.Key;
                var callback = item.Value;

                RegisterCallback(topic, callback);
            }
        }

        public void RemoveCallback(Dictionary<string, Action<MqttMsgPublishEventArgs>> callbacks)
        {
            foreach (var item in callbacks)
            {
                var topic = item.Key;
                var callback = item.Value;

                RemoveCallback(topic, callback);
            }
        }

        public void ClearCallback(string topic)
        {
            var key = ConvertTopic(topic);

            if (m_mapMQTTCallback.ContainsKey(key))
            {
                m_mapMQTTCallback.Remove(key);
            }
        }

        #endregion

        private string ConvertTopic(string topic)
        {
            return topic.Replace("+", @"\S*").Replace("#", @"\S*");
        }
    }
}