using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace GlobalUI
{
    public class SimpleDragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        public Action OnBeginDragAction;
        public Action<PointerEventData> OnEndDragAction;

        private Canvas _canvas;
        private RectTransform _rect;
        private Vector2 _startLocalPos;
        private Transform _startParent;

        private void Awake()
        {
            _rect = GetComponent<RectTransform>();
        }

        public void Initialize(Canvas canvas)
        {
            _canvas = canvas;
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (_canvas == null)
            {
                return;
            }
            _startLocalPos = _rect.localPosition;
            _startParent = _rect.parent;
            _rect.SetParent(_canvas.transform, true);
            OnBeginDragAction?.Invoke();
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (_canvas == null)
            {
                return;
            }
            Vector2 pos;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _canvas.transform as RectTransform,
                eventData.position,
                _canvas.worldCamera,
                out pos);
            _rect.localPosition = pos;
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (_canvas == null)
            {
                return;
            }
            OnEndDragAction?.Invoke(eventData);
            if (_rect.parent == _canvas.transform)
            {
                _rect.SetParent(_startParent, false);
                _rect.localPosition = _startLocalPos;
            }
        }
    }
}


