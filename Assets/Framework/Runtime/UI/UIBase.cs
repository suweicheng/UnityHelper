using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace su
{
    public abstract class UIBase : MonoBehaviour
    {
        #region Unity API

        private void Awake()
        {
            OnAwake();
            InitUI();
            RegisterUIEvents();
        }

        private void Start()
        {
            OnStart();
        }

        private void OnDestroy()
        {
            OnRelease();
        }

        #endregion

        #region private

        protected abstract void OnAwake();

        protected abstract void OnStart();

        protected abstract void InitUI();

        protected abstract void RegisterUIEvents();

        protected abstract void OnRelease();

        #endregion

    }
}