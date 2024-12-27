using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using su;
using SnmpSharpNet;
using System.Net;
using System;

public class SNMPManager : MonoSingleton<SNMPManager>
{
    public string IP;
    public int Port;
    public string community;

    private UdpTarget snmp;
    private AgentParameters param;
    private Pdu pdu;

    private Queue<Action> m_callback = new Queue<Action>();


    #region Unity API

    protected override void Awake()
    {
        base.Awake();

        InitSNMP();
    }

    private void Update()
    {
        while (m_callback.Count > 0)
        {
            var callback = m_callback.Dequeue();
            if (null != callback)
            {
                callback.Invoke();
            }

        }
    }


    #endregion


    private void InitSNMP()
    {
        snmp = new UdpTarget(IPAddress.Parse(IP), Port, 2000, 1);
        pdu = new Pdu(PduType.Get);

        param = new AgentParameters(new OctetString(community));
        param.Version = SnmpVersion.Ver2;

    }


    public void Request(List<string> oids, Action<List<string>> callback, Action<string> error = null)
    {
        var snmp = new UdpTarget(IPAddress.Parse(IP), Port, 2000, 1);
        pdu = new Pdu(PduType.Get);

        var param = new AgentParameters(new OctetString(community));
        param.Version = SnmpVersion.Ver2;

        oids.ForEach(a =>
        {
            pdu.VbList.Add(a);
        });

        snmp.RequestAsync(pdu, param, (result, package) =>
        {
            if (result == AsyncRequestResult.NoError)
            {
                try
                {
                    SnmpV2Packet pkt = package as SnmpV2Packet;

                    List<string> data = new List<string>();
                    for (int i = 0; i < pkt.Pdu.VbList.Count; i++)
                    {
                        data.Add(pkt.Pdu.VbList[i].Value.ToString());
                    }

                    m_callback.Enqueue(() =>
                    {
                        callback(data);
                    });
                }
                catch (Exception e)
                {
                    if (null != error) error(e.Message.ToString());
                }
            }
            else
            {
                m_callback.Enqueue(() =>
                {
                    if (null != error) error(result.ToString());
                });
            }

            snmp.Close();
            snmp.Dispose();
        });
    }
}
