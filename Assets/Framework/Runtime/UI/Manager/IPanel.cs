using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace su
{

    public interface IPanelBase
    {
        string Name { get; }

        void OnShow(object data1, object data2);

        float OnClose();
    }

}
