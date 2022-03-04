using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace su
{

    public abstract class UIPanelManagerBase<T> : MonoSingleton<T> where T : MonoSingleton<T>
    {
        protected Dictionary<string, IPanelBase> m_mapPanels = new Dictionary<string, IPanelBase>();
        protected IPanelBase m_currentPanel;

        protected Dictionary<IPanelBase, Coroutine> m_mapOnClose = new Dictionary<IPanelBase, Coroutine>();

        public List<UIPanelBase> Panels;

        #region Unity API

        protected override void Awake()
        {
            base.Awake();

            if (null != Panels && Panels.Count > 0)
            {
                foreach (var item in Panels)
                {
                    RegisterPanel(item);
                }
            }
        }

        public virtual void Start()
        {
            ShowDefaultUI();
        }

        #endregion

        public abstract void ShowDefaultUI();

        #region public

        public void RegisterPanel(IPanelBase panel)
        {
            if (null == panel) return;
            if (m_mapPanels.ContainsKey(panel.Name)) return;

            m_mapPanels[panel.Name] = panel;
            ((Component)panel).gameObject.SetActive(false);
        }

        public void RemovePanel(IPanelBase panel)
        {
            if (null == panel || !m_mapPanels.ContainsKey(panel.Name)) return;

            m_mapPanels.Remove(panel.Name);
        }
       
        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="data1"></param>
        /// <param name="data2"></param>
        /// <param name="ingoreCurrent"></param>
        public virtual void OnShow(string name, object data1 = null, object data2 = null, bool ingoreCurrent = false)
        {
            if (null != m_currentPanel && !ingoreCurrent && m_currentPanel.Name == name) return;

            IPanelBase panel;
            if (m_mapPanels.TryGetValue(name, out panel))
            {
                //忽略当前UI,避免重新打开当前UI
                //跨层级UI调用,父层UI不刷新
                if (!ingoreCurrent || m_currentPanel?.Name != name)
                {
                    if (m_mapOnClose.ContainsKey(panel))
                    {
                        var coroutine = m_mapOnClose[panel];
                        if (null != coroutine)
                        {
                            StopCoroutine(m_mapOnClose[panel]);
                        }
                    }

                    OnClose();
                }

                m_currentPanel = panel;
                ((Component)m_currentPanel)?.GetComponent<RectTransform>()?.SetAsLastSibling();
                ((Component)m_currentPanel)?.gameObject?.SetActive(true);
                m_currentPanel?.OnShow(data1, data2);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public virtual void OnClose()
        {
            if (null == m_currentPanel) return;

            DelayClose(m_currentPanel);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="panel"></param>
        /// <param name="closeImmediate"></param>
        public void OnClose(IPanelBase panel, bool closeImmediate = true)
        {
            if (null == panel) return;

            IPanelBase p;
            if (m_mapPanels.TryGetValue(panel.Name, out p))
            {
                if (null != p)
                { 
                    if (closeImmediate) CloseImmediate(p);
                    else DelayClose(p);

                }
            }

        }

        public bool IsCurrent(string name)
        {
            return m_currentPanel?.Name == name;
        }

        public IPanelBase GetCurrentPanel()
        {
            return m_currentPanel;
        }

        #endregion

        #region MyRegion

        /// <summary>
        /// Close Panel 
        /// </summary>
        /// <param name="panel"></param>
        protected void DelayClose(IPanelBase panel)
        {
            var coroutine = StartCoroutine(DelayCloseCoroutine(panel));

            m_mapOnClose[panel] = coroutine;

        }

        /// <summary>
        /// Close Panel Immediate
        /// </summary>
        /// <param name="panel"></param>
        protected void CloseImmediate(IPanelBase panel)
        {
            panel.OnClose();
            ((Component)panel)?.gameObject?.SetActive(false);

            if (panel == m_currentPanel) m_currentPanel = null;
        }

        /// <summary>
        /// Delay Close Coroutine
        /// </summary>
        /// <param name="panel"></param>
        /// <returns></returns>
        protected IEnumerator DelayCloseCoroutine(IPanelBase panel)
        {
            if (null == panel) yield break;

            var delay = panel.OnClose();
            if (delay == 0)
            {
                ((Component)panel)?.gameObject?.SetActive(false);

                yield break;
            }

            yield return new WaitForSeconds(delay);
            ((Component)panel)?.gameObject?.SetActive(false);
            if (panel == m_currentPanel) m_currentPanel = null;
        }

        #endregion

    }
}