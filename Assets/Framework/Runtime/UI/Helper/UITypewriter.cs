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

        private float m_step;   // 每个字符的时间
        private float m_timer;

        public bool Active { get => m_active; }
        private bool m_active = false;

        #region Unity API

        private void Awake()
        {
            m_text = this.GetComponent<Text>();
        }

        private void Update()
        {
            if (m_active)
            {
                m_timer += Time.deltaTime;
            }
        }

        #endregion


        #region public

        public void SetData(string text, float duration, bool active)
        {
            FullText = text;
            Duration = duration;
            m_active = active;

            m_step = FullText.Length / Duration;
        }

        public void Resume()
        { 
            
        }

        public void Stop()
        { 
        
        }

        public void Finsh()
        {
            m_text.text = FullText;
        }

        #endregion
    }
}