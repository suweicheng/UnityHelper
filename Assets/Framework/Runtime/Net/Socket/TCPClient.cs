using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Net.Sockets;
using System.Net;

namespace su
{
    public class TCPClient : MonoBehaviour
    {
        public Socket Client;

        public string IP;
        public int Port;

        #region Unity API

        private void OnDestroy()
        {
            if (null != Client && Client.Connected)
            {
                Client.Close();
                Client.Shutdown(SocketShutdown.Both);
            }
        }

        #endregion


        #region public

        public void Connect()
        {
            Client = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

            var ipEndpoint = new IPEndPoint(IPAddress.Parse(IP), Port);

            //Client.BeginConnect(ipEndpoint, );
        } 

        public void Received()
        { 
        
        }

        public void Send()
        { 
            
        }

        public bool IsConnected()
        {
            return null != Client && Client.Connected;
        }

        #endregion
    }
}
