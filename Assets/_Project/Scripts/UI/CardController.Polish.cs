using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace UrbanClash.UI
{
    public partial class CardController
    {
        private const string PolishArt = "BooBooHo/CardPolish/";
        private readonly Sprite[] statGlyphs = new Sprite[10];
        private Image[] attackDigits;
        private Image[] defenseDigits;
        private Image impactBurst;
        private Image impactIcon;
        private float highlightStarted;
        private Quaternion restRotation;
        private Vector3 restScale;
        private Color restPortraitColor;

        private void InitializeCardPolish()
        {
            restRotation = rectTransform.localRotation;
            restScale = rectTransform.localScale;
            if (portrait != null) restPortraitColor = portrait.color;

            var outerAttack = Resources.Load<Sprite>(PolishArt + "AttackRim");
            var outerDefense = Resources.Load<Sprite>(PolishArt + "DefenseRim");
            if (turnHighlight != null && outerAttack != null && outerDefense != null)
            {
                attackHighlight = outerAttack;
                defenseHighlight = outerDefense;
                var rim = turnHighlight.rectTransform;
                rim.anchorMin = Vector2.zero;
                rim.anchorMax = Vector2.one;
                rim.offsetMin = new Vector2(-20f, -20f);
                rim.offsetMax = new Vector2(20f, 20f);
                turnHighlight.raycastTarget = false;
                turnHighlight.transform.SetAsFirstSibling();
            }

            for (int i = 0; i < statGlyphs.Length; i++)
                statGlyphs[i] = Resources.Load<Sprite>(PolishArt + "Digit" + i);

            attackDigits = BuildStatArt(atkText, "AttackBox");
            defenseDigits = BuildStatArt(defText, "DefenseBox");
            impactBurst = NewPolishImage("Local Impact Burst", transform);
            impactIcon = NewPolishImage("Local Impact Badge", transform);
            impactBurst.rectTransform.anchoredPosition = new Vector2(0f, 45f);
            impactIcon.rectTransform.anchoredPosition = new Vector2(36f, 45f);
            impactBurst.enabled = impactIcon.enabled = false;
        }

        private void LateUpdate()
        {
            if (turnHighlight == null || !turnHighlight.gameObject.activeSelf) return;
            float frame = Mathf.Sin((Time.time - highlightStarted) * 6.5f);
            turnHighlight.color = new Color(1f, 1f, 1f, 0.83f + 0.17f * frame);
            turnHighlight.rectTransform.localScale = Vector3.one * (1.003f + 0.003f * frame);
        }

        private Image[] BuildStatArt(TextMeshProUGUI label, string boxName)
        {
            if (label == null) return null;
            var box = Resources.Load<Sprite>(PolishArt + boxName);
            var background = label.transform.parent.GetComponent<Image>();
            if (box != null && background != null)
            {
                background.sprite = box;
                background.color = Color.white;
            }

            var digits = new Image[2];
            for (int i = 0; i < digits.Length; i++)
            {
                digits[i] = NewPolishImage("Stat Digit", label.transform);
                digits[i].rectTransform.sizeDelta = new Vector2(22f, 32f);
                digits[i].enabled = false;
            }
            return digits;
        }

        private void SetStatNumber(TextMeshProUGUI label, Image[] digits, int value)
        {
            if (label == null) return;
            string number = value.ToString(System.Globalization.CultureInfo.InvariantCulture);
            label.text = number;
            if (digits == null) return;

            bool useArt = number.Length <= digits.Length;
            foreach (char glyph in number)
                useArt &= glyph >= '0' && glyph <= '9' && statGlyphs[glyph - '0'] != null;

            label.enabled = !useArt;
            for (int i = 0; i < digits.Length; i++)
            {
                var digit = digits[i];
                digit.enabled = useArt && i < number.Length;
                if (!digit.enabled) continue;
                digit.sprite = statGlyphs[number[i] - '0'];
                digit.rectTransform.anchoredPosition = new Vector2((i - (number.Length - 1) * 0.5f) * 22f, 0f);
            }
        }

        private static Image NewPolishImage(string name, Transform parent)
        {
            var node = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            node.transform.SetParent(parent, false);
            var image = node.GetComponent<Image>();
            image.raycastTarget = false;
            image.preserveAspect = true;
            return image;
        }

        private IEnumerator ImpactRoutine(int damage, float direction, Sprite burst, Sprite icon)
        {
            bool blocked = damage <= 0;
            float force = blocked ? 9f : Mathf.Lerp(18f, 37f, Mathf.Clamp01(damage / 8f));
            float duration = blocked ? 0.42f : 0.54f;
            impactBurst.sprite = burst;
            impactIcon.sprite = icon;
            impactIcon.transform.SetAsLastSibling();
            if (floatingDamageText != null) floatingDamageText.transform.SetAsLastSibling();

            for (float elapsed = 0f; elapsed < duration; elapsed += Time.deltaTime)
            {
                float progress = elapsed / duration;
                float decay = 1f - progress;
                float recoil = Mathf.Sin(progress * Mathf.PI * 4.5f + 0.6f) * decay * decay;
                rectTransform.localPosition = initialLocalPos + new Vector3(direction * recoil * force, decay * recoil * 12f, 0f);
                rectTransform.localRotation = restRotation * Quaternion.Euler(0f, 0f, -direction * recoil * (blocked ? 1f : 3.2f));
                rectTransform.localScale = restScale * (1f + (blocked ? 0.025f : 0.065f) * decay);
                if (portrait != null)
                {
                    var flash = blocked ? new Color(0.6f, 0.94f, 1f) : new Color(1f, 0.34f, 0.23f);
                    portrait.color = Color.Lerp(restPortraitColor, flash, decay * decay);
                }

                if (burst != null)
                {
                    impactBurst.enabled = true;
                    impactBurst.rectTransform.sizeDelta = Vector2.one * Mathf.Lerp(115f, 325f, progress);
                    impactBurst.color = new Color(1f, 1f, 1f, decay * 0.85f);
                }
                if (icon != null)
                {
                    impactIcon.enabled = true;
                    impactIcon.rectTransform.sizeDelta = Vector2.one * Mathf.Lerp(65f, 120f, Mathf.Sin(progress * Mathf.PI));
                    impactIcon.color = new Color(1f, 1f, 1f, decay);
                }
                yield return null;
            }

            ResetImpact();
            shakeCoroutine = null;
        }

        private void ResetImpact()
        {
            rectTransform.localPosition = initialLocalPos;
            rectTransform.localRotation = restRotation;
            rectTransform.localScale = restScale;
            if (portrait != null) portrait.color = restPortraitColor;
            if (impactBurst != null) impactBurst.enabled = false;
            if (impactIcon != null) impactIcon.enabled = false;
        }

        private void OnDisable()
        {
            if (rectTransform != null) ResetImpact();
        }
    }
}
