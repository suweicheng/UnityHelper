using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace su
{

    public class Gesture : MonoBehaviour
    {
        [Header("目标物体")]
        public Transform Target;
        [Header("自由模式")]
        public bool FreeMode = true;
        [Header("Y轴角度约束")]
        public Vector2 LimitYAngle = new Vector2(-20, 80);
        [Header("X轴角度约束")]
        public Vector2 LimitXAngle = new Vector2(360, 360);
        [Header("旋转速度")]
        public Vector2 SpeedAxis = new Vector2(100, 100);
        [Header("拖拽平滑度")]
        [Range(0.1f, 15)]
        public float InputLerp = 7;
        [Header("缩放约束")]
        public Vector2 DistanceClamp = new Vector2(1.5f, 5);
        [Header("当前缩放 只读")]
        public float CurrDistance = 5f;
        [Header("缩放速度")]
        [Range(1, 25)]
        public float ZoomSpeed = 7;
        [Header("鼠标滑轮灵敏度")]
        [Range(1, 10)]
        public float ScrollSensitivity = 5;

        [Header("偏移量")]
        public Vector3 Offset = new Vector3(0, 0, 0);

        [Header("是否缩放")]
        public bool CanZoom = true;
        [Header("是否旋转")]
        public bool CanRotate = true;

        [Header("自旋转")]
        public bool AutoRotate = false;
        public Vector3 AutoRotateAngle = new Vector2(0, 0);

        #region 私有变量或属性

        private float vertical;
        private float horizontal;

        private float initXAngle;

        private float y;
        private float x;

        private Quaternion CurrentRotation;
        private Vector3 CurrentPosition;

        public float distance = 0;
        private Vector3 ZoomVector;

        private Touch oldTouch1;
        private Touch oldTouch2;

        private float oldDis = 0f;
        private float newDis = 0f;
        private float scaler = 0f;

        private float MouseScrollWheel
        {
            get
            {
                if (Input.touchCount == 2)
                {
                    Touch newTouch1 = Input.GetTouch(0);
                    Touch newTouch2 = Input.GetTouch(1);
                    if (newTouch2.phase == TouchPhase.Began)
                    {
                        oldTouch1 = newTouch1;
                        oldTouch2 = newTouch2;
                    }
                    else
                    {
                        float oldDistance = Vector2.Distance(oldTouch1.position, oldTouch2.position);
                        float newDistance = Vector2.Distance(newTouch1.position, newTouch2.position);
                        oldDis = oldDistance;
                        newDis = newDistance;
                        float offset = newDistance - oldDistance;
                        float scaleFactor = offset / 2000f;
                        oldTouch1 = newTouch1;
                        oldTouch2 = newTouch2;

                        return scaleFactor;
                    }
                }
                return Input.GetAxis("Mouse ScrollWheel");
            }
        }
        private float AxisY
        {
            get
            {
                //测试
                if (Input.touchCount == 1 && Input.GetTouch(0).phase == TouchPhase.Moved)
                {
                    return (Input.GetTouch(0).deltaPosition.y * 0.1f);
                }

#if UNITY_ANDROID && !UNITY_EDITOR
            return 0;
#else
                return Input.GetAxis("Mouse Y");
#endif
            }
        }
        private float AxisX
        {
            get
            {
                //测试
                if (Input.touchCount == 1 && Input.GetTouch(0).phase == TouchPhase.Moved)
                {
                    return (Input.GetTouch(0).deltaPosition.x * 0.1f);
                }

#if UNITY_ANDROID && !UNITY_EDITOR
            return 0;
#else
                return Input.GetAxis("Mouse X");
#endif

            }
        }

        #endregion

        public BoxCollider Collider;
        public Camera MainCamera;

        [Header("重置位置时间间隔")]
        public float ResetPositionInterval = 30;
        private float m_timer = 0;

        [Header("自旋转时间间隔")]
        public float AutoRotationInterval = 10;
        private float m_autoRotationTimer = 0;
        private bool m_canAutoRotation = false;

        #region Unity API

        private void Start()
        {
            Init();
        }

        private void OnEnable()
        {
            Init();
        }

        private void Update()
        {
            if (Target == null || FreeMode == false)
            {
                return;
            }

            RaycastHit hit;
            Ray ray = MainCamera.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out hit))
            {
                if (!IsPointerOverUIObject() && hit.collider == Collider)
                {
                    InputControl();
                }
                else
                {
                    AutoRotation();
                }
            }
            else
            {
                AutoRotation();
            }

            RotationControl();

            m_timer += Time.deltaTime;
            if (Input.anyKey && !IsPointerOverUIObject())
            {
                m_timer = 0;
            }
            if (m_timer >= ResetPositionInterval)
            {
                m_timer = 0;

                if (!AutoRotate)
                {
                    ResetPosition();
                }
                else
                {
                    ResetVertical();
                }
            }

            m_autoRotationTimer += Time.deltaTime;
            if (Input.anyKey && !IsPointerOverUIObject())
            {
                m_autoRotationTimer = 0;
                m_canAutoRotation = false;
            }
            if (m_autoRotationTimer > AutoRotationInterval)
            {
                m_canAutoRotation = AutoRotate;
            }

        }

        #endregion


        public void Init()
        {
            if (null == MainCamera) MainCamera = Camera.main;

            distance = Vector3.Distance(transform.position, Target.position);
            CurrDistance = distance;
            ZoomVector = new Vector3(0f, 0f, -CurrDistance);

            Vector3 eulerAngles = transform.eulerAngles;
            horizontal = eulerAngles.y;
            vertical = eulerAngles.x;

        }

        private void InputControl()
        {
            if (CanRotate)
            {
                if (Input.GetKey(KeyCode.Mouse0))
                {
                    horizontal += ((SpeedAxis.x) * 0.02f) * AxisX;
                    vertical -= (SpeedAxis.y * 0.02f) * AxisY;
                }
                else
                {
                    AutoRotation();
                }
            }

            if (CanZoom)
            {
                distance = Mathf.Clamp(distance - (MouseScrollWheel * ScrollSensitivity), DistanceClamp.x, DistanceClamp.y);
            }

            float delta = Time.deltaTime;
            distance = (distance < 0) ? 0 : distance;
            CurrDistance = Mathf.SmoothStep(CurrDistance, distance, delta * ZoomSpeed);
            ZoomVector = new Vector3(0f, 0f, -CurrDistance);
        }

        private void AutoRotation()
        {
            if (CanRotate && AutoRotate && m_canAutoRotation)
            {
                horizontal += AutoRotateAngle.y * Time.deltaTime;
                vertical += AutoRotateAngle.x * Time.deltaTime;
            }

        }

        private void RotationControl()
        {
            //先限制角度
            vertical = ClampAngle(vertical, LimitYAngle.x, LimitYAngle.y);
            if (LimitXAngle.x < 360 && LimitXAngle.y < 360)
            {
                horizontal = ClampAngle(horizontal, (initXAngle - LimitXAngle.y), (LimitXAngle.x + initXAngle));
            }
            //计算平滑插值
            x = Mathf.Lerp(x, horizontal, Time.deltaTime * InputLerp);
            y = Mathf.Lerp(y, vertical, Time.deltaTime * InputLerp);
            //继续限制拖拽角度
            y = ClampAngle(y, LimitYAngle.x, LimitYAngle.y);
            //转换四元数
            CurrentRotation = Quaternion.Euler(y, x, 0f);
            CurrentPosition = ((CurrentRotation * ZoomVector)) + Target.position;

            transform.rotation = CurrentRotation;
            transform.position = CurrentPosition + Offset;
        }

        public void RotateX(float angle)
        {
            vertical -= angle;
        }

        public void RotateY(float angle)
        {
            horizontal -= angle;
        }

        public void Rotate(float? x = null, float? y = null)
        {
            float v = null == x ? 0 : x.Value;
            float h = null == y ? 0 : y.Value;

            vertical -= v;
            horizontal -= h;
        }

        public void Zoom(float value)
        {
            distance -= value;
        }

        public void ZoomIn(float value)
        {
            distance -= value;
        }

        public void ZoonOut(float value)
        {
            distance += value;
        }

        public void ResetPosition()
        {
            ResetVertical();
            ResetHorizontal();

        }

        public void ResetHorizontal()
        {
            var scale = Mathf.RoundToInt(horizontal / 360);
            horizontal = scale * 360;
        }

        public void ResetVertical()
        {
            var scale = Mathf.RoundToInt(vertical / 360);
            vertical = scale * 360;
        }

        private static float ClampAngle(float angle, float min, float max)
        {
            if (angle < -360)
                angle += 360;
            if (angle > 360)
                angle -= 360;
            return Mathf.Clamp(angle, min, max);
        }

        public void SetZoom(bool max)
        {
            if (max) distance = DistanceClamp.y;
            else distance = DistanceClamp.x;
        }

        public void SetAutoRotate(bool play)
        {
            AutoRotate = play;
        }


        public bool IsPointerOverUIObject()
        {
#if UNITY_EDITOR
            return EventSystem.current.IsPointerOverGameObject();
#else
        PointerEventData eventData = new PointerEventData(EventSystem.current);
        eventData.position = Input.mousePosition;

        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);
        return results.Count > 0;
#endif
        }
    }
}