using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UrbanClash.UI
{
    [RequireComponent(typeof(Button))]
    public sealed class ButtonSilhouetteFocus : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        private Button button;
        private Image glow;
        private bool hovered;

        private void Awake()
        {
            button = GetComponent<Button>();
            var node = new GameObject("Silhouette Focus", typeof(RectTransform), typeof(Image));
            node.transform.SetParent(transform, false);
            node.transform.SetAsFirstSibling();
            glow = node.GetComponent<Image>();
            glow.raycastTarget = false;
            glow.enabled = false;
            var rect = glow.rectTransform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(-2f, -1f);
            rect.offsetMax = new Vector2(2f, 1f);
        }

        private void OnDisable()
        {
            hovered = false;
            if (glow != null) glow.enabled = false;
        }

        public void OnPointerEnter(PointerEventData eventData) => hovered = true;
        public void OnPointerExit(PointerEventData eventData) => hovered = false;

        private void LateUpdate()
        {
            var events = EventSystem.current;
            bool focused = hovered || (events != null && events.currentSelectedGameObject == gameObject);
            glow.enabled = focused && button.IsInteractable() && button.image != null;
            if (!glow.enabled) return;

            // The body sprite supplies the alpha mask for every button shape.
            glow.sprite = button.image.overrideSprite;
            float pulse = 0.25f + 0.09f * Mathf.Sin(Time.unscaledTime * 7f);
            glow.color = new Color(0.44f, 1f, 0.95f, pulse);

        }
    }
}
