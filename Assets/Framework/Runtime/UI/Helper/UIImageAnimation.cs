using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using UnityEngine.Events;

namespace su
{



    [RequireComponent(typeof(RawImage))]
    public class UIImageAnimation : MonoBehaviour
    {
        private RawImage ImgSource;
        public List<Texture> Textures;

        public bool AutoPlay;
        public bool Loop;
        public bool PlayForward = true;

        [Range(1, 120)]
        [SerializeField]
        private int m_FrameRate = 25;
        public int FrameRate
        {
            get { return m_FrameRate; }
            set
            {
                m_FrameRate = value;

                m_duration = m_frameCount * 1f / FrameRate;
                m_delta = 1f / FrameRate;
            }
        }

        private int m_frameCount;
        private int m_frameIndex;
        private float m_duration;

        private bool m_started = false;     //开始播放,
        private bool m_isPlaying = false;

        private bool m_initialized = false;

        [SerializeField]
        public bool IsPlaying
        {
            get { return m_isPlaying; }
        }

        /// <summary>
        /// Frame Count
        /// </summary>
        public int FrameCount
        {
            get { return m_frameCount; }
        }

        /// <summary>
        /// Video Length (s)
        /// </summary>
        public float Duration
        {
            get { return m_duration; }
        }

        /// <summary>
        /// Current Frame Index (Start at 1)
        /// </summary>
        public int Frame
        {
            get { return m_frameIndex + 1; }
        }

        /// <summary>
        /// Current Position (0 ~ 1)
        /// </summary>
        public float Position
        {
            get
            {
                //if (!m_started) return 0;

                return Frame * 1f / FrameCount;
            }
        }

        /// <summary>
        /// Current Video Time
        /// </summary>
        public float Time
        {
            get
            {
                //if (!m_started) return 0;

                float time = Position * Duration;
                if (!PlayForward)
                {
                    return Duration - time;
                }

                return time;
            }
        }

        #region Player Event

        [Serializable] public class StartEvent : UnityEvent { }
        [Serializable] public class FrameChangeEvent : UnityEvent<int> { }
        [Serializable] public class PositionChangeEvent : UnityEvent<float> { }
        [Serializable] public class TimeChangeEvent : UnityEvent<float> { }
        [Serializable] public class PauseEvent : UnityEvent<UIImageAnimation> { }
        [Serializable] public class StopEvent : UnityEvent { }
        [Serializable] public class EndReachedEvent : UnityEvent { }


        [SerializeField] private UnityEvent OnStartedEvent = new UnityEvent();
        [SerializeField] private FrameChangeEvent OnFrameChangedEvent = new FrameChangeEvent();
        [SerializeField] private PositionChangeEvent OnPositionChangedEvent = new PositionChangeEvent();
        [SerializeField] private TimeChangeEvent OnTimeChangedEvent = new TimeChangeEvent();
        [SerializeField] private PauseEvent OnPausedEvent = new PauseEvent();
        [SerializeField] private StopEvent OnStopedEvent = new StopEvent();
        [SerializeField] private EndReachedEvent OnEndReachedEvent = new EndReachedEvent();

        #endregion

        private float m_delta;  // 1 / FrameRate
        private float m_timer;

        #region Unity API

        private void Awake()
        {
            InitPlayer();
        }

        private void Start()
        {
            if (AutoPlay)
            {
                Play();
            }
        }

        private void Update()
        {
            if (!m_isPlaying || FrameCount == 0) return;

            m_timer += UnityEngine.Time.deltaTime;
            if (m_timer >= m_delta)
            {
                m_timer = 0;

                if (PlayForward) m_frameIndex++;
                else m_frameIndex--;

                if (m_frameIndex < 0 || m_frameIndex >= FrameCount)
                {
                    if (Loop) Rewind();
                    else End();
                }
                else
                {
                    Seek(m_frameIndex);
                }

            }
        }

        #endregion

        #region Public

        public void Play(bool? forward = null)
        {
            PlayForward = forward ?? PlayForward;

            if (!m_initialized)
            {
                InitPlayer();
            }

            if (!m_started)
            {
                m_started = true;

                if (PlayForward) m_frameIndex = 0;
                else m_frameIndex = FrameCount - 1;

                SetStatus(PlayerStatus.Start);

                Seek(m_frameIndex);
            }

            this.gameObject.SetActive(true);

            m_isPlaying = true;

        }

        public void Pause()
        {
            if (IsPlaying)
            {
                m_isPlaying = false;
                SetStatus(PlayerStatus.Paused);
            }
        }

        public void Stop(bool close = false)
        {
            m_isPlaying = false;

            m_timer = 0;

            m_started = false;
            SetStatus(PlayerStatus.Stop);

            this.gameObject.SetActive(!close);
        }

        public void Rewind()
        {
            if (PlayForward)
            {
                m_frameIndex = 0;
            }
            else
            {
                m_frameIndex = FrameCount - 1;
            }

            Seek(m_frameIndex);

            m_started = true;
            m_isPlaying = true;

            this.gameObject.SetActive(true);
        }

        public void Resume()
        {
            m_started = true;
            m_isPlaying = true;

            this.gameObject.SetActive(true);
        }

        /// <summary>
        /// frame [1, FrameCount]
        /// </summary>
        /// <param name="frame"></param>
        public void Seek(int frame)
        {
            frame--;
            if (frame < 0 || frame >= FrameCount) return;

            if (frame != m_frameIndex)
            {
                m_frameIndex = frame;
                ImgSource.texture = Textures[m_frameIndex];

                SetStatus(PlayerStatus.Playing);
            }

        }

        public void End(bool close = true)
        {
            m_isPlaying = false;

            m_timer = 0;

            m_started = false;

            this.gameObject.SetActive(!close);

            SetStatus(PlayerStatus.EndReached);

        }

        #endregion

        #region Event

        #region Player Started Event

        public void AddStartedEvent(UnityAction action)
        {
            OnStartedEvent.AddListener(action);
        }

        public void RemoveStartedEvent(UnityAction action)
        {
            OnStartedEvent.RemoveListener(action);
        }

        public void RemoveAllStartedEvent()
        {
            OnStartedEvent.RemoveAllListeners();
        }

        #endregion

        #region Player Frame Changed Event

        public void AddFrameChangedEvent(UnityAction<int> action)
        {
            OnFrameChangedEvent.AddListener(action);
        }

        public void RemoveFrameChangedEvent(UnityAction<int> action)
        {
            OnFrameChangedEvent.RemoveListener(action);
        }

        public void RemoveAllFrameChangedEvent()
        {
            OnFrameChangedEvent.RemoveAllListeners();
        }

        #endregion

        #region Player Position Changed Event

        public void AddPositionChangedEvent(UnityAction<float> action)
        {
            OnPositionChangedEvent.AddListener(action);
        }

        public void RemovePositionChangedEvent(UnityAction<float> action)
        {
            OnPositionChangedEvent.RemoveListener(action);
        }

        public void RemoveAllPositionChangedEvent()
        {
            OnPositionChangedEvent.RemoveAllListeners();
        }

        #endregion

        #region Player Time Changed Event

        public void AddTimeChangedEvent(UnityAction<float> action)
        {
            OnTimeChangedEvent.AddListener(action);
        }

        public void RemoveTimeChangedEvent(UnityAction<float> action)
        {
            OnTimeChangedEvent.RemoveListener(action);
        }

        public void RemoveAllTimeChangedEvent()
        {
            OnTimeChangedEvent.RemoveAllListeners();
        }

        #endregion

        #region Player Pause Event

        public void AddPauseEvent(UnityAction<UIImageAnimation> action)
        {
            OnPausedEvent.AddListener(action);
        }

        public void RemovePauseEvent(UnityAction<UIImageAnimation> action)
        {
            OnPausedEvent.RemoveListener(action);
        }

        public void RemoveAllPauseEvent(UnityAction action)
        {
            OnPausedEvent.RemoveAllListeners();
        }

        #endregion

        #region Player Stoped Event

        public void AddStopedEvent(UnityAction action)
        {
            OnStopedEvent.AddListener(action);
        }

        public void RemoveStopedEvent(UnityAction action)
        {
            OnStopedEvent.RemoveListener(action);
        }

        public void RemoveAllStopedEvent(UnityAction action)
        {
            OnStopedEvent.RemoveAllListeners();
        }

        #endregion

        #region Player End Reached Event

        public void AddEndReachedEvent(UnityAction action)
        {
            OnEndReachedEvent.AddListener(action);
        }

        public void RemoveEndReachedEvent(UnityAction action)
        {
            OnEndReachedEvent.RemoveListener(action);
        }

        public void RemoveAllEndReachedEvent(UnityAction action)
        {
            OnEndReachedEvent.RemoveAllListeners();
        }

        #endregion

        public void RemoveAllEvents()
        {
            OnStartedEvent.RemoveAllListeners();
            OnFrameChangedEvent.RemoveAllListeners();
            OnPositionChangedEvent.RemoveAllListeners();
            OnTimeChangedEvent.RemoveAllListeners();
            OnPausedEvent.RemoveAllListeners();
            OnStopedEvent.RemoveAllListeners();
            OnEndReachedEvent.RemoveAllListeners();
        }

        #endregion

        private void InitPlayer()
        {
            if (null == ImgSource) ImgSource = this.GetComponent<RawImage>();

            m_frameCount = Textures.Count;
            m_duration = m_frameCount * 1f / FrameRate;
            m_delta = 1f / FrameRate;

            m_started = false;
            m_isPlaying = false;

            m_initialized = true;
        }

        private void SetStatus(PlayerStatus status)
        {
            switch (status)
            {
                case PlayerStatus.Start:
                    OnStartedEvent?.Invoke();
                    break;
                case PlayerStatus.Playing:
                    OnTimeChangedEvent?.Invoke(Time);
                    OnPositionChangedEvent?.Invoke(Position);
                    OnFrameChangedEvent?.Invoke(Frame);
                    break;
                case PlayerStatus.Paused:
                    OnPausedEvent?.Invoke(this);
                    break;
                case PlayerStatus.Stop:
                    OnStopedEvent?.Invoke();
                    break;
                case PlayerStatus.EndReached:
                    OnEndReachedEvent?.Invoke();
                    break;
                default:
                    break;
            }
        }


        private enum PlayerStatus
        {
            Start,
            Playing,
            Paused,
            Stop,
            EndReached
        }
    }
}