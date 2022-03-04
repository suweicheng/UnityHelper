using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace su
{
    public class AutoDespawn : MonoBehaviour
    {
        public float Delay;

        private float m_timer = 0;

        private void Update()
        {
            m_timer += Time.deltaTime;
            if (m_timer >= Delay)
            {
                m_timer = -1000;
                PoolManager.GetInstance().Despawn(this.gameObject);
            }
        }


        private void OnDisable()
        {
            m_timer = 0;
        }
    }
}