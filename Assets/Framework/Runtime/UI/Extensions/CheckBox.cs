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

        protected override void Awake()
        {
            onValueChanged.AddListener(isOn =>
            {
                targetGraphic.gameObject.SetActive(!isOn);
                graphic.gameObject.SetActive(isOn);
            });
        }

        public override void OnPointerClick(PointerEventData eventData)
        {
            if (!IsActive() || !IsInteractable()) return;

            base.OnPointerClick(eventData);

            //graphic.CrossFadeAlpha(isOn ? 1f : 0f, isOn ? 0f : 0.1f, true);
            //targetGraphic.CrossFadeAlpha(isOn ? 0f : 1f, isOn ? .1f : 0f, true);

            //graphic.gameObject.SetActive(isOn);
            //targetGraphic.gameObject.SetActive(!isOn);
        }

        public new void SetIsOnWithoutNotify(bool isOn)
        {
            if (!IsActive() || !IsInteractable()) return;
            if (base.isOn == isOn) return;

            base.SetIsOnWithoutNotify(isOn);

            //graphic.gameObject.SetActive(isOn);
            //targetGraphic.gameObject.SetActive(!isOn);
            //targetGraphic.CrossFadeAlpha(isOn ? 1f : 0f, isOn ? 0f : 0.1f, true);

            //graphic.CrossFadeAlpha(isOn ? 0f : 1f, isOn ? .1f : 0f, true);
            //targetGraphic.CrossFadeAlpha(isOn ? 1f : 0f, isOn ? 0f : 0.1f, true);
        }

        //protected override void DoStateTransition(SelectionState state, bool instant)
        //{

        //}
    }
}