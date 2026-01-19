using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace MTools.ColorPicker
{
    public class Slider : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IBeginDragHandler, IEndDragHandler, IDragHandler
    {
        [SerializeField] private RectTransform bar;
        [SerializeField] private RectTransform handler;
        [SerializeField] private float min = 0f;
        [SerializeField] private float max = 1f;
        [SerializeField] private float _value;
        public UnityEvent<float> EvtValueChanged;

        // cached values
        private Vector2 handlerPos;
        //private float minHandlerPosition, maxHandlerPosition;

        // slider's value
        public float Value
        {
            get
            {
                return _value; 
            }
            private set
            {
                _value = Mathf.Clamp(value, min, max);
                EvtValueChanged?.Invoke(_value);
            }
        }
        private void Awake()
        {
            handlerPos = handler.anchoredPosition;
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
            RectTransformUtility.ScreenPointToLocalPointInRectangle(bar, screenPoint, null, out Vector2 point);
            SetPositionHandler(point.x);
        }

        private void SetPositionHandler(float xPos)
        {
            handlerPos.x = Mathf.Clamp(xPos, bar.rect.xMin, bar.rect.xMax);
            handler.anchoredPosition = handlerPos;
            CaculateValueByHandler();
        }
        private void CaculateValueByHandler()
        {
            float percent = (handlerPos.x - bar.rect.xMin)/bar.rect.width;
            Value = percent * (max - min);
        }
    }
}