using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using su;
using System.Threading;

public class HttpServer : MonoSingleton<HttpServer>
{
    public HttpListener httpListener;

    public int Port;

    #region Unity API

    protected override void Awake()
    {
        base.Awake();

        StartServer(Port);

    }

    private void Update()
    {
        if (!httpListener.IsListening)
        {
            StartServer(Port);
        }
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();

        if (null != httpListener)
        {
            httpListener.Stop();
            httpListener.Close();
        }
    }

    #endregion

    #region Public

    private Dictionary<string, Func<string, ResponseMessage>> m_mapPostJsonCallback = new Dictionary<string, Func<string, ResponseMessage>>();
    private Dictionary<string, Func<PostFormData, ResponseMessage>> m_mapPostFormCallback = new Dictionary<string, Func<PostFormData, ResponseMessage>>();


    public void AddPostJsonCallback(string url, Func<string, ResponseMessage> callback)
    {
        m_mapPostJsonCallback[url] = callback;
    }

    public void RemovePostJsonCallback(string url)
    {
        if (m_mapPostJsonCallback.ContainsKey(url))
        {
            m_mapPostJsonCallback.Remove(url);
        }
    }

    public void AddPostFormCallback(string url, Func<PostFormData, ResponseMessage> callback)
    {
        m_mapPostFormCallback[url.Trim()] = callback;
    }

    public void RemovePostFormCallback(string url)
    {
        if (m_mapPostFormCallback.ContainsKey(url))
        {
            m_mapPostFormCallback.Remove(url);
        }
    }

    public void RemoveListener(string url)
    {
        if (m_mapPostJsonCallback.ContainsKey(url))
        {
            m_mapPostJsonCallback.Remove(url);
        }
    }

    #endregion

    public void StartServer(int port)
    {
        httpListener = new HttpListener();
        httpListener.Prefixes.Add("http://*:" + port + "/");
        httpListener.Start();

        httpListener.BeginGetContext(OnReceived, httpListener);

    }

    private void OnReceived(IAsyncResult ar)
    {
        HttpListener listener = ar.AsyncState as HttpListener;

        if (listener.IsListening)
        {
            listener.BeginGetContext(OnReceived, listener);

            HttpListenerContext context = listener.EndGetContext(ar);

            HttpListenerRequest req = context.Request;
            HttpListenerResponse resp = context.Response;

            ResponseMessage msg = new ResponseMessage();

            if (req.HttpMethod == HttpMethod.POST)
            {
                string url = req.RawUrl.Split('?')[0].TrimEnd('/');

                if (req.ContentType.Contains(ContentType.multipart_form_data))
                {
                    HttpPostFormDataHelper h = new HttpPostFormDataHelper();
                    var list = h.GetData(req, ref msg);

                    if (m_mapPostFormCallback.ContainsKey(url))
                    {
                        var callback = m_mapPostFormCallback[url];
                        msg = callback.Invoke(list);
                    }
                    else
                    {
                        msg = ResponseMessage.HttpNotFound();
                    }

                }
                else if (req.ContentType.Contains(ContentType.application_json))
                {
                    StreamReader sr = new StreamReader(req.InputStream);

                    try
                    {
                        string result = sr.ReadToEnd();

                        if (m_mapPostJsonCallback.ContainsKey(url))
                        {
                            var callback = m_mapPostJsonCallback[url];
                            msg = callback.Invoke(result);
                        }
                        else
                        {
                            msg.SetErrorMessage("404");
                        }
                    }
                    catch (Exception e)
                    {
                        msg.SetErrorMessage(e.Message);
                    }


                }
            }
            else if (req.HttpMethod == HttpMethod.GET)
            {
                //var callback = m_mapPostJsonCallback
            }

            Thread.Sleep(10000);

            //跨域
            resp.AddHeader("Access-Control-Allow-Origin", "*");
            Stream ss = resp.OutputStream;
            byte[] buffer = Encoding.UTF8.GetBytes(JsonUtility.ToJson(msg));
            ss.Write(buffer, 0, buffer.Length);
            ss.Close();

            resp.Close();
        }


    }

}


public static class StreamHelper
{
    public static byte[] ReadLine(this Stream stream)
    {
        MemoryStream ms = new MemoryStream();
        while (true)
        {
            int data = stream.ReadByte();
            if (data == 10)
                break;
            ms.WriteByte((byte)data);
        }

        ms.Position = 0;
        byte[] datas = new byte[ms.Length];
        ms.Read(datas, 0, datas.Length);

        return datas;

    }

    public static string ReadLine(this Stream stream, Encoding encoding)
    {
        return encoding.GetString(stream.ReadLine());

    }
}


public class HttpPostFormDataHelper
{
    public PostFormData GetData(HttpListenerRequest req, ref ResponseMessage msg)
    {
        PostFormData formDatas = new PostFormData();
        try
        {
            m_boundary = req.ContentType.Split('=')[1];

            Stream stream = req.InputStream;
            PostFormDataItem data = new PostFormDataItem();

            byte[] dataLine = ReadLine(stream);

            while (true)
            {
                //2.
                data = new PostFormDataItem();
                MemoryStream ms = new MemoryStream();
                dataLine = ReadLine(stream);

                string content_disposition = Encoding.UTF8.GetString(dataLine);
                string[] contents = content_disposition.Split(';');

                data.ContentDisposition = contents[0].Split(':')[1];
                data.FieldName = contents[1].Split('=')[1].TrimEnd().TrimStart('"').TrimEnd('"');

                if (contents.Length > 2)
                {
                    data.IsFile = true;

                    data.Filename = contents[2].Split('=')[1].TrimEnd().TrimStart('"').TrimEnd('"');

                    dataLine = ReadLine(stream);

                    data.ContentType = Encoding.UTF8.GetString(dataLine).Split(':')[1].Trim();
                }


                //3.blank
                dataLine = ReadLine(stream);

                //4.data
                dataLine = ReadLine(stream);

                while (!IsEnd(dataLine) && !IsNextData(dataLine))
                {
                    ms.Write(dataLine, 0, dataLine.Length);

                    dataLine = ReadLine(stream);

                }

                if (IsNextData(dataLine) || IsEnd(dataLine))
                {
                    ms.Position = 0;
                    byte[] datas = new byte[ms.Length - 2];
                    ms.Read(datas, 0, datas.Length);

                    data.Datas = datas;

                    ms.Dispose();

                    formDatas.Add(data);

                    if (IsNextData(dataLine))
                    {
                        //Debug.Log("Next Data");
                    }
                    else
                    {
                        break;
                    }

                }

            }
        }
        catch (Exception e)
        {
            msg.SetErrorMessage(e.Message);
        }

        return formDatas;
    }


    private string m_boundary;
    private bool IsEnd(byte[] data)
    {
        return Encoding.UTF8.GetString(data).Trim() == ("--" + m_boundary + "--").Trim();
    }

    private bool IsNextData(byte[] data)
    {
        return Encoding.UTF8.GetString(data).Trim() == ("--" + m_boundary).Trim();
    }

    private byte[] ReadLine(Stream SourceStream)
    {
        var resultStream = new MemoryStream();
        while (true)
        {
            int data = SourceStream.ReadByte();
            resultStream.WriteByte((byte)data);
            if (data == 10)
                break;
        }
        resultStream.Position = 0;
        byte[] dataBytes = new byte[resultStream.Length];
        resultStream.Read(dataBytes, 0, dataBytes.Length);

        return dataBytes;
    }
}


public class ResponseMessage
{
    public string err_code = "0";
    public string err_msg = "";

    public ResponseMessage()
    {
        err_code = "0";
        err_msg = "";
    }

    public ResponseMessage(string code, string msg)
    {
        this.err_code = code;
        this.err_msg = msg;
    }

    public static ResponseMessage HttpNotFound()
    {
        return new ResponseMessage("404", "404 Not Found");
    }

    public static ResponseMessage Error(string msg)
    {
        return new ResponseMessage("1", msg);
    }

    public void SetErrorMessage(string msg)
    {
        err_code = "1";
        err_msg = msg;
    }

}

public class PostFormData : List<PostFormDataItem>
{
    public PostFormDataItem this[string field]
    {
        get
        {
            return Find(a => a.FieldName == field);
        }
    }
}

public class PostFormDataItem
{
    public string ContentDisposition;
    public string FieldName;

    public bool IsFile;
    public string Filename;

    public string ContentType;

    public byte[] Datas;

    public string GetValue()
    {
        return Encoding.UTF8.GetString(Datas);
    }
}


public class ContentType
{
    public static string application_json = "application/json";
    public static string multipart_form_data = "multipart/form-data";
}

public class HttpMethod
{
    public static string POST = "POST";
    public static string GET = "GET";
}