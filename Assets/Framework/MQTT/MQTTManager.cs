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

        public string username = "admin";
        public string password = "admin";

        public bool AutoConnect = true;

        private MqttClient client;

        private Dictionary<string, List<Action<MqttMsgPublishEventArgs>>> m_mapMQTTCallback = new Dictionary<string, List<Action<MqttMsgPublishEventArgs>>>();

        private Queue<Action> m_callbackQueue = new Queue<Action>();

        #region Unity API

        protected override void Awake()
        {
            base.Awake();

            if (AutoConnect)
            {
                client = new MqttClient(IPAddress.Parse(IP), Port, false, null);
                string clientId = Guid.NewGuid().ToString();

                try
                {
                    client.Connect(clientId, username, password);
                    client.MqttMsgPublishReceived += client_MqttMsgPublishReceived;
                }
                catch (Exception e)
                {
                    Debug.Log(e.Message);
                }
            }

        }

        public void FixedUpdate()
        {
            if (m_callbackQueue.Count > 0)
            {
                m_callbackQueue.Dequeue().Invoke();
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


        public void Connect()
        {
            client = new MqttClient(IPAddress.Parse(IP), Port, false, null);
            string clientId = Guid.NewGuid().ToString();

            try
            {
                client.Connect(clientId, username, password);
                client.MqttMsgPublishReceived += client_MqttMsgPublishReceived;
            }
            catch (Exception e)
            {
                Debug.Log(e.Message);
            }

        }



        private void client_MqttMsgPublishReceived(object sender, MqttMsgPublishEventArgs e)
        {
            if (m_mapMQTTCallback.ContainsKey(e.Topic))
            {
                foreach (var item in m_mapMQTTCallback[e.Topic])
                {
                    m_callbackQueue.Enqueue(() =>
                    {
                        item.Invoke(e);
                    });
                }
            }

        }

        public void Subscribe(string topic, QosLevel qosLevels, Action<MqttMsgPublishEventArgs> callback)
        {
            client.Subscribe(new string[] { topic }, new byte[] { (byte)qosLevels });

            if (!m_mapMQTTCallback.ContainsKey(topic))
            {
                m_mapMQTTCallback.Add(topic, new List<Action<MqttMsgPublishEventArgs>>() { });
            }

            if (!m_mapMQTTCallback[topic].Exists(c => c == callback))
            {
                m_mapMQTTCallback[topic].Add(callback);
            }

        }

        public void Unsubscribe(string topic, Action<MqttMsgPublishEventArgs> callback)
        {
            if (m_mapMQTTCallback.ContainsKey(topic))
            {
                if (m_mapMQTTCallback[topic].Contains(callback))
                {
                    m_mapMQTTCallback[topic].Remove(callback);
                }

                if (m_mapMQTTCallback[topic].Count == 0)
                {
                    client.Unsubscribe(new string[] { topic });
                }
            }
        }

        public void Unsubscribe(string topic)
        {
            client.Unsubscribe(new string[] { topic });
        }
    }
}