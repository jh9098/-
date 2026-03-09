using UnityEngine;
using UnityEngine.EventSystems;

namespace OnulNori.UI.Play
{
    public class ParentGateController : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        [SerializeField] private float holdSeconds = 2f;
        [SerializeField] private GameObject popupRoot;

        private bool _isHolding;
        private float _pressedAt;

        private void Update()
        {
            if (!_isHolding)
            {
                return;
            }

            if (Time.unscaledTime - _pressedAt >= holdSeconds)
            {
                _isHolding = false;
                popupRoot.SetActive(true);
            }
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            _isHolding = true;
            _pressedAt = Time.unscaledTime;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            _isHolding = false;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _isHolding = false;
        }
    }
}
