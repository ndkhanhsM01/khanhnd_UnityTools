
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace MTools.ColorPicker
{
    public class SquarePicker : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IBeginDragHandler, IEndDragHandler, IDragHandler
    {
        [SerializeField] private RectTransform handler;
        [SerializeField] private RectTransform area;
        [SerializeField] private Vector2 _value;
        public UnityEvent<Vector2> EvtValueChanged;

        // cached values
        private Vector2 handlerPos;


        public Vector2 Value
        {
            get => _value;
            private set
            {
                _value = value;
                _value.x = Mathf.Clamp01(_value.x);
                _value.y = Mathf.Clamp01(_value.y);
                EvtValueChanged?.Invoke(_value);
            }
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
            RectTransformUtility.ScreenPointToLocalPointInRectangle(area, screenPoint, null, out handlerPos);
            handlerPos.x = Mathf.Clamp(handlerPos.x, area.rect.xMin, area.rect.xMax);
            handlerPos.y = Mathf.Clamp(handlerPos.y, area.rect.yMin, area.rect.yMax);
            handler.anchoredPosition = handlerPos;
            CaculateValueByHandler();
        }
        private void CaculateValueByHandler()
        {
            Vector2 newValue = Value;
            newValue.x = (handlerPos.x - area.rect.xMin) / area.rect.width;
            newValue.y = (handlerPos.y - area.rect.yMin) / area.rect.height;
            Value = newValue;
        }
    }
}
