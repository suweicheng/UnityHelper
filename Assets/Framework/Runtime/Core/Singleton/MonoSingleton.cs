using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace su
{

    public class MonoSingleton<T> : MonoBehaviour where T : MonoSingleton<T>
    {
		protected static readonly object m_staticSyncRoot = new object();

		[SerializeField]
		protected bool m_dontDestroyOnLoad = false;

		protected static volatile T m_instance;

		public static T GetInstance()
		{
			if (null == m_instance)
			{
				lock (m_staticSyncRoot)
				{
					if (null == m_instance)
					{
						T[] array = FindObjectsOfType<T>();
						if (array == null || array.Length == 0)
						{
							GameObject gameObject = new GameObject(typeof(T).FullName);
							m_instance = gameObject.AddComponent<T>();
							Debug.Log("【MonoSingleton】 Create Singleton 【" + gameObject.name + "】");
						}
						else if (array.Length == 1)
						{
							m_instance = array[0];
						}
						else
						{
							Debug.LogError("单例【" + typeof(T) + "】在场景中存在多个");
						}
					}
				}
			}

			return m_instance;
		}

		protected virtual void Awake()
		{
			if (null == m_instance)
			{
				m_instance = (T)(this);
			}

			if (MonoSingleton<T>.GetInstance() != this)
			{
				GameObject.Destroy(this.gameObject);
			}

			if (m_dontDestroyOnLoad)
			{
				DontDestroyOnLoad(gameObject);
			}
		}

		protected virtual void OnDestroy()
		{
			if (!m_dontDestroyOnLoad)
			{
				m_instance = null;

				Destroy(this);
			}
		}


	}
}