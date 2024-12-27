using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace su
{
    public class PoolManager : MonoSingleton<PoolManager>
    {
        public List<Pool> Pools;

        private Dictionary<string, IPool> m_mapPools = new Dictionary<string, IPool>();

        #region Unity API

        protected override void Awake()
        {
            base.Awake();

            if (null == Pools) Pools = new List<Pool>();

            foreach (var item in Pools)
            {
                if (null != item) Create(item);
            }
        }

        protected override void OnDestroy()
        {
            m_mapPools.Clear();

            base.OnDestroy();
        }

        #endregion

        public bool Create(string name, GameObject prefab, int capacity = 10, bool parentOnCache = true)
        {
            if (m_mapPools.ContainsKey(name)) return false;

            Pool pool = new Pool(name, prefab, capacity, parentOnCache);

            return Create(pool);
        }

        public bool Create(IPool pool)
        {
            if (m_mapPools.ContainsKey(pool.Name)) return false;

            m_mapPools[pool.Name] = pool;

            return true;
        }

        public GameObject Spawn(string name)
        {
            if (!Contains(name)) return null;

            IPool pool = m_mapPools[name];

            return pool.Spawn();
        }

        public bool Despawn(GameObject go)
        {
            if (null == go) return false;
            if (!Contains(go.name)) return false;

            return m_mapPools[go.name].Despawn(go);
        }

        public void DespawnAll(string name)
        {
            if (Contains(name))
            {
                m_mapPools[name].DespawnAll();
            }
        }

        public void Clear(string name)
        {
            if (Contains(name))
            {
                m_mapPools[name]?.Clear();

                m_mapPools.Remove(name);
            }
        }

        public void ClearAll()
        {
            foreach (var item in m_mapPools)
            {
                item.Value?.Clear();
            }

            m_mapPools.Clear();
        }

        public bool Contains(string name)
        {
            return m_mapPools.ContainsKey(name);
        }
    }

    [System.Serializable]
    public class Pool : IPool
    {
        public Pool(string name, GameObject prefab, int capacity, bool parentOnCache)
        {
            m_name = name;
            m_prefab = prefab;
            m_capacity = capacity;
            m_parentOnCache = parentOnCache;

            m_cacheQueue = new Queue<GameObject>(capacity);
            m_actives = new List<GameObject>();
        }

        protected string m_name;
        protected GameObject m_prefab;
        protected int m_capacity;
        protected bool m_parentOnCache;

        public string Name => m_name;

        public GameObject Prefab => m_prefab;

        public int Capacity => m_capacity;

        public bool ParentOnCache => m_parentOnCache;

        protected Queue<GameObject> m_cacheQueue = new Queue<GameObject>();
        protected List<GameObject> m_actives = new List<GameObject>();

        public void Clear()
        {
            while (m_cacheQueue.Count > 0)
            {
                var obj = m_cacheQueue.Dequeue();
                GameObject.Destroy(obj);
            }

            if (m_actives.Count > 0)
            {
                for (int i = m_actives.Count - 1; i >= 0; i--)
                {
                    GameObject go = m_actives[i];
                    if (null != go)
                    {
                        GameObject.Destroy(go);
                    }
                }
            }

            m_cacheQueue.Clear();
            m_actives.Clear();
        }

        public bool Despawn(GameObject go)
        {
            if (null == go) return false;
            if (go.name != m_name) return false;

            if (!m_actives.Contains(go)) return false;

            go.SetActive(false);
            if (!m_parentOnCache)
            {
                go.transform.SetParent(null);
            }

            m_actives.Remove(go);
            m_cacheQueue.Enqueue(go);

            return true;
        }

        public void DespawnAll()
        {
            for (int i = m_actives.Count - 1; i >= 0; i--)
            {
                Despawn(m_actives[i]);
            }
        }

        public GameObject Spawn()
        {
            GameObject go = null;
            while (m_cacheQueue.Count != 0)
            {
                go = m_cacheQueue.Dequeue();
                if (null != go)
                {
                    break;
                }
            }

            if (null == go) go = Create();

            m_actives.Add(go);
            go.SetActive(true);

            return go;
        }

        protected GameObject Create()
        {
            if (null == m_prefab) return null;

            GameObject go = Object.Instantiate(m_prefab);
            go.name = m_name;

            return go;
        }
    }
}
