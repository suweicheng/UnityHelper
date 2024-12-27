using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace su
{
    /// <summary>
    /// OnAwake
    /// OnInitUI
    /// RegisterUIEvent
    /// OnStart
    /// OnRelease
    /// </summary>
    public abstract class UIPanelBase : UIBase, IPanelBase
    {
        public abstract string Name { get; }

        public abstract void OnShow(object data1 = null, object data2 = null);

        public abstract float OnClose();

        protected override void OnAwake()
        {

        }

        protected override void OnStart()
        {

        }

        protected override void InitUI()
        {

        }

        protected override void RegisterUIEvents()
        {
            //UIPanelManagerBase.GetInstance().RegisterUIEvents
        }

        protected override void OnRelease()
        {

        }


    }


}