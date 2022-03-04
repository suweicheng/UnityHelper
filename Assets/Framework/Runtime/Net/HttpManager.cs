using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using System.Linq;

public class HttpManager : MonoBehaviour
{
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

        //UnityWebRequest.Get

        return request;
    }

    public void Get(UnityWebRequest request, Action<string> completed, Action<string> error)
    {
        StartCoroutine(SendRequest(request, completed, error));
    }

    public void Get(string url, Action<string> completed, Action<string> error)
    {
        UnityWebRequest request = InitRequest(url, "GET");


    }

    public void Post()
    {

    }

    public void Put()
    { 
    
    }

    public void Delete()
    { 
        
    }

    private IEnumerator SendRequest(UnityWebRequest request, Action<string> completed, Action<string> error)
    {
        yield return request.SendWebRequest();

        if (request.isHttpError || request.isNetworkError)
        {
            error?.Invoke(request.error);
        }
        else if (request.responseCode >= 200 && request.responseCode < 300)
        {
            completed?.Invoke(request.downloadHandler.text);
        }
        else
        {
            error?.Invoke(request.downloadHandler.text);
        }
    }

}
