using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace su
{
    [RequireComponent(typeof(Text))]
    public class UITypewriter : MonoBehaviour
    {
        private Text m_text;
        
        public string FullText;
        public float Duration;  //打字机时长

        public bool AutoPlay;

        private float m_step;   // 每个字符的时间
        private float m_timer;

        public bool Active { get => m_active; }
        private bool m_active = false;

        #region Unity API

        private void Awake()
        {
            m_text = this.GetComponent<Text>();

            Init();

            if (AutoPlay)
            {
                m_active = true;
            }
        }

        private void FixedUpdate()
        {
            if (m_active)
            {
                m_timer += Time.deltaTime;
                if (m_timer > m_step)
                {
                    //
                    var len = m_text.text.Length + 1;
                    if (len > FullText.Length) Finsh();
                    else m_text.text = FullText.Substring(0, len);

                    m_timer = 0;
                }
            }
        }

        #endregion

        #region public

        public void SetData(string text, float? duration = null, bool? active = null)
        {
            FullText = text;
            Duration = duration ?? Duration;
            m_active = active ?? m_active;

            Init();
        }

        public void Resume()
        {
            m_text.text = "";
        }

        public void Stop()
        {
            
        }

        public void Finsh()
        {
            m_active = false;
            m_timer = 0;

            m_text.text = FullText;
        }

        #endregion

        private void Init()
        {
            m_step = Duration / FullText.Length;
            m_timer = 0;
        }
    }
}