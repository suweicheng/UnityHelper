using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace su
{
    public class AutoRotation : MonoBehaviour
    {
        public float Speed = 5;

        public Vector3 Orientation = Vector3.forward;
        public bool AutoPlay = true;

        //[SerializeField]
        private bool m_isPlaying = false;
        public bool IsPlaying { get { return m_isPlaying; } }

        #region Unity API

        private void Start()
        {
            if (AutoPlay)
            {
                m_isPlaying = true;
            }

            Orientation = Orientation.normalized;
        }

        private void FixedUpdate()
        {
            if (m_isPlaying)
            {
                this.transform.localEulerAngles += Orientation * Speed * Time.deltaTime;
            }

        }

        #endregion

        #region Public

        public void Play()
        {
            m_isPlaying = true;
        }

        public void Stop()
        {
            m_isPlaying = false;
        }

        #endregion
    }
}