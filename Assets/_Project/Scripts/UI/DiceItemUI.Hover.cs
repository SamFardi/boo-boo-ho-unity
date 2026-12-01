using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UrbanClash.UI
{
    public partial class DiceItemUI
    {
        private Image hoverRim;
        private RectTransform hoverFace;
        private Vector2 hoverFaceRest;
        private bool pointerOver;
        private float hoverProgress;

        private void InitializeHover()
        {
            if (diceImage != null && diceImage.transform != transform)
            {
                hoverFace = diceImage.rectTransform;
                hoverFaceRest = hoverFace.anchoredPosition;
            }

            var sprite = Resources.Load<Sprite>("BooBooHo/CardPolish/DiceHover");
            if (sprite == null) return;

            var node = new GameObject("Hover Rim", typeof(RectTransform), typeof(Image));
            var rect = (RectTransform)node.transform;
            rect.SetParent(transform, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(-4f, -4f);
            rect.offsetMax = new Vector2(4f, 4f);
            hoverRim = node.GetComponent<Image>();
            hoverRim.sprite = sprite;
            hoverRim.raycastTarget = false;
            hoverRim.enabled = false;
        }

        public void OnPointerEnter(PointerEventData eventData) => pointerOver = true;

        public void OnPointerExit(PointerEventData eventData) => pointerOver = false;

        private void LateUpdate()
        {
            bool canHover = button != null && button.IsInteractable() && !IsSelected && !IsTargetingMode;
            if (!canHover)
            {
                if (hoverProgress > 0f) ResetHoverVisual();
                return;
            }

            float target = pointerOver ? 1f : 0f;
            if (hoverProgress == target) return;
            hoverProgress = Mathf.MoveTowards(hoverProgress, target, Time.unscaledDeltaTime * 10f);
            float eased = Mathf.SmoothStep(0f, 1f, hoverProgress);
            if (hoverFace != null)
                hoverFace.anchoredPosition = hoverFaceRest + Vector2.up * (4f * eased);
            if (hoverRim != null)
            {
                hoverRim.enabled = hoverProgress > 0f;
                hoverRim.color = new Color(1f, 1f, 1f, eased);
                hoverRim.rectTransform.localScale = Vector3.one * Mathf.Lerp(0.96f, 1.04f, eased);
            }
        }

        private void ResetHoverVisual()
        {
            hoverProgress = 0f;
            if (hoverFace != null) hoverFace.anchoredPosition = hoverFaceRest;
            if (hoverRim != null) hoverRim.enabled = false;
        }

        private void OnDisable()
        {
            pointerOver = false;
            ResetHoverVisual();
        }
    }
}
