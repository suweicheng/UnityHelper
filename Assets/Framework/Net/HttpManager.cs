using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using System.Linq;
using su;

public class HttpManager : MonoSingleton<HttpManager>
{
    /// <summary>
    /// second
    /// </summary>
    public int Timeout = 1;

    private Queue<Action> m_queue = new Queue<Action>();

    #region Unity API

    private void Update()
    {
        while (m_queue.Count > 0)
        {
            m_queue.Dequeue().Invoke();
        }
    }

    #endregion

    public UnityWebRequest InitRequest(string url, string Method, Dictionary<string, string> headers = null)
    {
        UnityWebRequest request = new UnityWebRequest(url, Method);
        if (null != headers)
        {
            foreach (var item in headers)
            {
                request.SetRequestHeader(item.Key, item.Value);
            }
        }
        request.downloadHandler = new DownloadHandlerBuffer();
        request.timeout = Timeout;

        return request;
    }

    public void Get(UnityWebRequest request, Action<string> completed, Action<string> error)
    {
        StartCoroutine(SendRequest(request, completed, error));
    }

    public void Get(string url, Action<string> completed = null, Action<string> error = null)
    {
        UnityWebRequest request = InitRequest(url, "GET");

        Get(request, completed, error);
    }

    public void Post(string url, Dictionary<string, string> parameter = null)
    {
        WWWForm form = new WWWForm();
        foreach (var item in parameter)
        {
            form.AddField(item.Key, item.Value);
        }

        var request = new UnityWebRequest
        {
            url = url,
            method = "POST",
            downloadHandler = new DownloadHandlerBuffer()
        };

        request.SetRequestHeader("X-Requested-With", "XmlHttpRequest");
        request.SetRequestHeader("Content-Type", "application/json");
        request.timeout = Timeout;

        if (url.ToLower().StartsWith("https"))
        {
            request.certificateHandler = new CustomCertificatetHandler();
        }

        StartCoroutine(SendRequest(request));
    }

    private IEnumerator SendRequest(UnityWebRequest request, Action<string> completed = null, Action<string> error = null)
    {
        yield return request.SendWebRequest();

        if (request.isHttpError || request.isNetworkError)
        {
            m_queue.Enqueue(()=> 
            {
                error?.Invoke(request.error);
            });
        }
        else if (request.responseCode >= 200 && request.responseCode < 300)
        {
            m_queue.Enqueue(() =>
            {
                completed?.Invoke(request.downloadHandler.text);
            });
        }
        else
        {
            m_queue.Enqueue(() =>
            {
                error?.Invoke(request.downloadHandler.text);
            });
            
        }
    }

}

public class CustomCertificatetHandler : CertificateHandler
{
    protected override bool ValidateCertificate(byte[] certificateData)
    {
        return true;
    }
}
