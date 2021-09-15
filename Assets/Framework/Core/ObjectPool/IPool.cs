using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace su
{
    public interface IPool
    {
        string Name { get; }

        GameObject Prefab { get; }

        int Capacity { get; }

        bool ParentOnCache { get; }

        GameObject Spawn();

        bool Despawn(GameObject go);

        void DespawnAll();

        void Clear();

    }
}