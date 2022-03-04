using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace su
{
    public class CheckBox : Toggle
    {
        public Graphic NormalGraphic;

        public override void OnPointerClick(PointerEventData eventData)
        {
            if (!IsActive() || !IsInteractable()) return;

            base.OnPointerClick(eventData);

            targetGraphic.CrossFadeAlpha(isOn ? 0f : 1f, isOn ? .1f : 0f, true);
        }

        public new void SetIsOnWithoutNotify(bool isOn)
        {
            if (!IsActive() || !IsInteractable()) return;
            if (base.isOn == isOn) return;

            base.SetIsOnWithoutNotify(isOn);

            targetGraphic.CrossFadeAlpha(isOn ? 0f : 1f, isOn ? .1f : 0f, true);
        }

        protected override void DoStateTransition(SelectionState state, bool instant)
        {

        }
    }
}