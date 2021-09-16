using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace su
{
    public abstract class UIPanelBase : UIBase, IPanelBase
    {
        public abstract string Name { get; }

        public abstract float OnShow(object data1 = null, object data2 = null);

        public abstract float OnClose();

        protected override void OnAwake()
        {

        }

        protected override void OnStart()
        {

        }

        protected override void OnRelease()
        {

        }


    }

    public interface IPanelBase
    {
        string Name { get; }

        float OnShow(object data1, object data2);

        float OnClose();
    }
}