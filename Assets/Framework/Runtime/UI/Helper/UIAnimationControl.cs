using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using su;

public class UIAnimationControl : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerDownHandler, IPointerUpHandler
{
    public UIImageAnimation UIAnimation;

    [Header("自转延迟时间")]
    public float Delay = 5;

    [Range(0, 1)]
    [Header("帧平滑百分比")]
    public float Smooth = 0.05f;
    
    //最小像素点不移动，超过像素点开始计算移动
    [Header("移动间隔最小像素")]
    public int MoveDistance = 3;

    private int m_targetFrame;    //目标帧
    private int m_currentFrame;    //当前帧

    #region Unity API

    private void Awake()
    {
        if (null == UIAnimation) UIAnimation = this.GetComponent<UIImageAnimation>();
    }

    private void Update()
    {
        if (m_onDrag)
        {
            m_currentFrame += Mathf.RoundToInt((m_targetFrame - m_currentFrame) * Smooth);

            int frameIndex = m_currentFrame;
            while (frameIndex < 0)
            {
                frameIndex += UIAnimation.FrameCount;
            }
            frameIndex = Mathf.Abs(frameIndex % (UIAnimation.FrameCount));
            if (frameIndex == 0) frameIndex = UIAnimation.FrameCount;

            UIAnimation.Seek(frameIndex);
        }

    }

    #endregion

    #region IPointer

    private bool m_onDrag = false;

    public void OnBeginDrag(PointerEventData eventData)
    {
        m_targetFrame = UIAnimation.Frame;
        m_currentFrame = UIAnimation.Frame;

        StopAllCoroutines();
        StopCoroutine(WaitForPlay());
        UIAnimation.Pause();

        m_onDrag = true;
    }

    public void OnDrag(PointerEventData eventData)
    {
        var delta = eventData.delta.x;

        if (Mathf.Abs(delta) <= 1) return;

        int count = (Mathf.Abs((int)delta) + MoveDistance) / MoveDistance;

        if (delta > 0)
        {
            m_targetFrame += count;
        }
        else if (delta < 0)
        {
            m_targetFrame -= count;
        }

    }

    public void OnEndDrag(PointerEventData eventData)
    {
        
    }

    private int m_pointerCount;

    public void OnPointerDown(PointerEventData eventData)
    {
        StopAllCoroutines();
        StopCoroutine(WaitForPlay());
        UIAnimation.Pause();
        m_pointerCount++;

    }

    public void OnPointerUp(PointerEventData eventData)
    {
        m_pointerCount--;
        if (m_pointerCount <= 0)
        {
            m_pointerCount = 0;

            StopCoroutine(WaitForPlay());
            StopAllCoroutines();
            StartCoroutine(WaitForPlay());
        }

    }

    #endregion

    private IEnumerator WaitForPlay()
    {
        yield return new WaitForSeconds(Delay);
       
        m_onDrag = false;
        UIAnimation.Resume();
    }
}
