
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace MTools.ColorPicker
{
    public class RingPicker : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IBeginDragHandler, IEndDragHandler, IDragHandler
    {
        [SerializeField] private RectTransform handler;
        [SerializeField] private RectTransform ring;
        [SerializeField] private float radius = 250f;
        [SerializeField] private float _value;
        public UnityEvent<float> EvtValueChanged;

        // cached values
        private Vector2 dragPos;
        private Vector2 handlerPos;


        public float Value
        {
            get => _value;
            private set
            {
                if (value < 0f)
                    _value = value + 360f;
                else
                    _value = value;
                EvtValueChanged?.Invoke(_value);
            }
        }
        private void OnValidate()
        {
            SetPositionHandler(Vector2.right);
        }
        public void OnBeginDrag(PointerEventData eventData)
        {

        }

        public void OnDrag(PointerEventData eventData)
        {
            SetPositionHandler(eventData.position);
        }

        public void OnEndDrag(PointerEventData eventData)
        {

        }

        public void OnPointerDown(PointerEventData eventData)
        {
            SetPositionHandler(eventData.position);
        }

        public void OnPointerUp(PointerEventData eventData)
        {

        }
        private void SetPositionHandler(Vector2 screenPoint)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(ring, screenPoint, null, out dragPos);
            float rad = Mathf.Atan2(dragPos.y, dragPos.x);

            handlerPos.x = Mathf.Cos(rad) * radius;
            handlerPos.y = Mathf.Sin(rad) * radius;

            handler.anchoredPosition = handlerPos;
            Value = rad * Mathf.Rad2Deg;
        }
    }
}
