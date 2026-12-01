using TMPro;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UrbanClash.Managers;

namespace UrbanClash.UI
{
    [RequireComponent(typeof(RectTransform))]
    [RequireComponent(typeof(LayoutElement))]
    public partial class DiceItemUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [Header("Components")]
        [SerializeField] private Image diceImage;
        [SerializeField] private Image highlightBorder;
        [SerializeField] private Sprite selectedHighlight;
        [SerializeField] private Sprite rerollHighlight;
        [SerializeField] private Image selectionBadge;
        [SerializeField] private TextMeshProUGUI valueText;
        [SerializeField] private Button button;
        [SerializeField] private LayoutElement layoutElement;

        [Header("Visual Config")]
        [SerializeField] private Color selectedBorderColor = new Color(1f, 0.85f, 0.1f, 1f); // Gold
        [SerializeField] private Color targetingBorderColor = new Color(0.12f, 0.9f, 0.65f, 1f); // Emerald Scarab
        [SerializeField] private float selectedScale = 1.08f;

        public int Value { get; private set; } = 1;
        public bool IsSelected { get; private set; } = false;
        public bool IsTargetingMode { get; private set; } = false;

        public event Action<DiceItemUI> OnClicked;

        private RectTransform rectTransform;
        private Coroutine rollCoroutine;
        private Coroutine scaleCoroutine;
        private Vector3 baseScale = Vector3.one;

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            baseScale = Vector3.one;

            if (layoutElement == null)
            {
                layoutElement = GetComponent<LayoutElement>();
                if (layoutElement == null)
                {
                    layoutElement = gameObject.AddComponent<LayoutElement>();
                }
            }

            layoutElement.minWidth = 85;
            layoutElement.minHeight = 85;
            layoutElement.preferredWidth = 85;
            layoutElement.preferredHeight = 85;

            if (button == null)
            {
                button = GetComponent<Button>();
            }

            if (button != null)
            {
                button.onClick.AddListener(HandleClick);
            }

            InitializeHover();
            SetSelected(false, true);
        }

        private void HandleClick()
        {
            OnClicked?.Invoke(this);
        }

        public void SetInteractable(bool interactable)
        {
            if (button != null)
            {
                button.interactable = interactable;
                if (!interactable) ResetHoverVisual();
            }
        }

        public void SetValue(int value, Sprite[] diceSprites)
        {
            Value = Mathf.Clamp(value, 1, 6);

            if (diceSprites != null && diceSprites.Length >= 6)
            {
                int index = Value - 1;
                if (diceImage != null && diceSprites[index] != null)
                {
                    diceImage.sprite = diceSprites[index];
                    diceImage.enabled = true;
                }
            }

            if (valueText != null)
            {
                valueText.text = Value.ToString();
                valueText.enabled = (diceImage == null || diceImage.sprite == null);
            }
        }

        public void SetSelected(bool selected, bool instant = false)
        {
            IsSelected = selected;
            IsTargetingMode = false;
            if (selected) ResetHoverVisual();

            if (highlightBorder != null)
            {
                highlightBorder.sprite = selected ? selectedHighlight : null;
                highlightBorder.color = highlightBorder.sprite != null ? Color.white : selectedBorderColor;
                highlightBorder.gameObject.SetActive(selected);
            }

            if (selectionBadge != null)
            {
                selectionBadge.gameObject.SetActive(selected);
            }

            Vector3 targetScale = selected ? (baseScale * selectedScale) : baseScale;

            if (instant)
            {
                rectTransform.localScale = targetScale;
            }
            else
            {
                if (scaleCoroutine != null) StopCoroutine(scaleCoroutine);
                scaleCoroutine = StartCoroutine(SmoothScale(targetScale, 0.12f));
            }
        }

        public void SetTargetingHighlight(bool enabled)
        {
            IsTargetingMode = enabled;
            if (enabled) ResetHoverVisual();
            if (enabled)
            {
                if (highlightBorder != null)
                {
                    highlightBorder.sprite = rerollHighlight;
                    highlightBorder.color = rerollHighlight != null ? Color.white : targetingBorderColor;
                    highlightBorder.gameObject.SetActive(true);
                }
            }
            else
            {
                SetSelected(IsSelected, false);
            }
        }

        public void PlayRollAnimation(int finalValue, Sprite[] diceSprites, float duration, Action onComplete)
        {
            if (rollCoroutine != null) StopCoroutine(rollCoroutine);
            rollCoroutine = StartCoroutine(RollRoutine(finalValue, diceSprites, duration, onComplete));
        }

        private IEnumerator RollRoutine(int finalValue, Sprite[] diceSprites, float duration, Action onComplete)
        {
            float elapsed = 0f;
            float interval = 0.05f;

            while (elapsed < duration)
            {
                int tempVal = UnityEngine.Random.Range(1, 7);
                SetValue(tempVal, diceSprites);

                float rotZ = UnityEngine.Random.Range(-14f, 14f);
                rectTransform.localEulerAngles = new Vector3(0, 0, rotZ);

                float scalePulse = UnityEngine.Random.Range(0.92f, 1.08f);
                rectTransform.localScale = baseScale * scalePulse;

                yield return new WaitForSeconds(interval);
                elapsed += interval;
                interval = Mathf.Lerp(0.04f, 0.08f, elapsed / duration);
            }

            rectTransform.localEulerAngles = Vector3.zero;
            rectTransform.localScale = baseScale;
            SetValue(finalValue, diceSprites);

            SoundManager.Instance?.PlayLanding();

            // Pop bounce on lock
            yield return SmoothScale(baseScale * 1.2f, 0.08f);
            yield return SmoothScale(baseScale, 0.08f);

            onComplete?.Invoke();
            rollCoroutine = null;
        }

        private IEnumerator SmoothScale(Vector3 target, float dur)
        {
            Vector3 start = rectTransform.localScale;
            float time = 0f;
            while (time < dur)
            {
                time += Time.deltaTime;
                rectTransform.localScale = Vector3.Lerp(start, target, time / dur);
                yield return null;
            }
            rectTransform.localScale = target;
        }
    }
}
