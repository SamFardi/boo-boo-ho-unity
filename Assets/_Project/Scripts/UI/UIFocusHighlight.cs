using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UrbanClash.UI
{
    public sealed class UIFocusHighlight : MonoBehaviour, IPointerEnterHandler,
        IPointerExitHandler, ISelectHandler, IDeselectHandler
    {
        [SerializeField] private Image highlightImage;
        private Selectable selectable;
        private bool hovered;
        private bool selected;

        private void Awake() => selectable = GetComponent<Selectable>();

        private void OnDisable()
        {
            hovered = false;
            selected = false;
            Refresh();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            hovered = true;
            Refresh();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            hovered = false;
            Refresh();
        }

        public void OnSelect(BaseEventData eventData)
        {
            selected = true;
            Refresh();
        }

        public void OnDeselect(BaseEventData eventData)
        {
            selected = false;
            Refresh();
        }

        private void Refresh()
        {
            if (highlightImage != null)
                highlightImage.enabled = selectable != null && selectable.IsInteractable() && (hovered || selected);
        }
    }
}
