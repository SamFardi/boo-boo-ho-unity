using TMPro;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UrbanClash.Models;

namespace UrbanClash.UI
{
    public partial class CardController : MonoBehaviour
    {
        [Header("Card Visuals")]
        [SerializeField] private Image cardFrame;
        [SerializeField] private Image portrait;
        [SerializeField] private Image turnHighlight;
        [SerializeField] private Sprite attackHighlight;
        [SerializeField] private Sprite defenseHighlight;
        [SerializeField] private Image roleBadgeBg;
        [SerializeField] private Sprite attackBadgeSprite;
        [SerializeField] private Sprite defenseBadgeSprite;
        [SerializeField] private TextMeshProUGUI roleBadgeText;

        [Header("TextMeshProUGUI Info")]
        [SerializeField] private TextMeshProUGUI playerLabelText;
        [SerializeField] private TextMeshProUGUI characterNameText;
        [SerializeField] private TextMeshProUGUI characterTitleText;

        [Header("Stats Displays")]
        [SerializeField] private Image hpIcon;
        [SerializeField] private TextMeshProUGUI hpText;
        [SerializeField] private Slider hpSlider;
        [SerializeField] private Image hpFillImage;

        [SerializeField] private Image atkIcon;
        [SerializeField] private TextMeshProUGUI atkText;

        [SerializeField] private Image defIcon;
        [SerializeField] private TextMeshProUGUI defText;

        [Header("Floating Feedback")]
        [SerializeField] private TextMeshProUGUI floatingDamageText;

        private RectTransform rectTransform;
        private Vector3 initialLocalPos;
        private Coroutine shakeCoroutine;
        private Coroutine damageTextCoroutine;
        private Vector2 damageTextOrigin;

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            initialLocalPos = rectTransform.localPosition;
            InitializeCardPolish();
            InitializeHealthBar();
            HudBitmapLettering.Bind(playerLabelText);
            HudBitmapLettering.Bind(characterNameText);
            HudBitmapLettering.Bind(characterTitleText);
            HudBitmapLettering.Bind(hpText);
            HudBitmapLettering.Bind(floatingDamageText);

            if (turnHighlight != null) turnHighlight.gameObject.SetActive(false);
            if (floatingDamageText != null)
            {
                damageTextOrigin = floatingDamageText.rectTransform.anchoredPosition;
                floatingDamageText.gameObject.SetActive(false);
            }
        }

        private void InitializeHealthBar()
        {
            if (hpFillImage == null) return;
            var track = hpFillImage.transform.parent.GetComponent<Image>();
            var trackArt = Resources.Load<Sprite>("BooBooHo/RevisedUI/HealthTrack");
            var fillArt = Resources.Load<Sprite>("BooBooHo/RevisedUI/HealthFill");
            if (track == null || trackArt == null || fillArt == null) return;

            track.sprite = trackArt;
            track.color = Color.white;
            track.raycastTarget = false;
            track.rectTransform.anchorMin = new Vector2(0.13f, 0.12f);
            track.rectTransform.anchorMax = new Vector2(0.69f, 0.88f);
            hpFillImage.sprite = fillArt;
            hpFillImage.raycastTarget = false;
            hpFillImage.type = Image.Type.Filled;
            hpFillImage.fillMethod = Image.FillMethod.Horizontal;
            hpFillImage.fillOrigin = (int)Image.OriginHorizontal.Left;
        }

        public void BindCharacter(string playerLabel, CharacterData data, int currentHp, int maxHp)
        {
            if (playerLabelText != null) playerLabelText.text = playerLabel;

            if (data != null)
            {
                if (characterNameText != null) characterNameText.text = data.characterName.ToUpper();
                if (characterTitleText != null) characterTitleText.text = data.title;
                if (portrait != null && data.characterSprite != null)
                {
                    portrait.sprite = data.characterSprite;
                    portrait.enabled = true;
                }
                if (cardFrame != null && data.cardFrameSprite != null)
                {
                    cardFrame.sprite = data.cardFrameSprite;
                }

                SetStatNumber(atkText, attackDigits, data.attackStat);
                SetStatNumber(defText, defenseDigits, data.defenseStat);
            }

            UpdateHp(currentHp, maxHp);
            SetRole("READY", new Color(0.2f, 0.2f, 0.2f, 0.8f));
            SetActiveTurn(false);
        }

        public void UpdateHp(int current, int max)
        {
            if (hpText != null)
            {
                hpText.text = $"{Mathf.Max(0, current)} / {max}";
            }

            float ratio = max > 0 ? (float)current / max : 0f;
            ratio = Mathf.Clamp01(ratio);

            if (hpSlider != null)
            {
                hpSlider.value = ratio;
            }

            if (hpFillImage != null)
            {
                hpFillImage.fillAmount = ratio;
                // Green -> Yellow -> Red color gradient
                if (ratio > 0.5f)
                    hpFillImage.color = Color.Lerp(Color.yellow, new Color(0.2f, 0.85f, 0.3f), (ratio - 0.5f) * 2f);
                else
                    hpFillImage.color = Color.Lerp(new Color(0.9f, 0.2f, 0.2f), Color.yellow, ratio * 2f);
            }
        }

        public void SetRole(string roleName, Color badgeColor)
        {
            if (roleBadgeText != null) roleBadgeText.text = roleName;
            if (turnHighlight != null)
            {
                turnHighlight.sprite = roleName == "PENYERANG" ? attackHighlight : defenseHighlight;
                if (turnHighlight.sprite != null) turnHighlight.color = Color.white;
            }
            if (roleBadgeBg != null)
            {
                Sprite sprite = roleName == "PENYERANG" ? attackBadgeSprite :
                    roleName == "BERTAHAN" ? defenseBadgeSprite : null;
                roleBadgeBg.sprite = sprite;
                roleBadgeBg.color = sprite != null ? Color.white : badgeColor;
                if (roleBadgeText != null)
                    roleBadgeText.color = sprite != null ? new Color(0.055f, 0.06f, 0.065f) : Color.white;
                roleBadgeBg.gameObject.SetActive(!string.IsNullOrEmpty(roleName));
            }
        }

        public void SetActiveTurn(bool isActive)
        {
            if (turnHighlight != null)
            {
                if (isActive && !turnHighlight.gameObject.activeSelf) highlightStarted = Time.time;
                turnHighlight.gameObject.SetActive(isActive);
            }
        }

        public void PlayAttackPunch(bool punchRight, float distance = 40f)
        {
            StartCoroutine(PunchRoutine(punchRight ? distance : -distance));
        }

        private IEnumerator PunchRoutine(float offset)
        {
            Vector3 target = initialLocalPos + new Vector3(offset, 0, 0);
            float elapsed = 0f;
            float dur = 0.12f;

            while (elapsed < dur)
            {
                elapsed += Time.deltaTime;
                rectTransform.localPosition = Vector3.Lerp(initialLocalPos, target, elapsed / dur);
                yield return null;
            }

            elapsed = 0f;
            while (elapsed < dur)
            {
                elapsed += Time.deltaTime;
                rectTransform.localPosition = Vector3.Lerp(target, initialLocalPos, elapsed / dur);
                yield return null;
            }

            rectTransform.localPosition = initialLocalPos;
        }

        public void PlayDamageReaction(int damage, bool victimIsPlayer1, Sprite burst, Sprite feedbackIcon)
        {
            if (shakeCoroutine != null) StopCoroutine(shakeCoroutine);
            shakeCoroutine = StartCoroutine(ImpactRoutine(damage, victimIsPlayer1 ? -1f : 1f, burst, feedbackIcon));

            if (floatingDamageText != null)
            {
                if (damageTextCoroutine != null) StopCoroutine(damageTextCoroutine);
                damageTextCoroutine = StartCoroutine(FloatingTextRoutine(damage));
            }
        }

        private IEnumerator FloatingTextRoutine(int damage)
        {
            floatingDamageText.gameObject.SetActive(true);
            floatingDamageText.text = damage > 0 ? $"-{damage} HP!" : "BLOCKED!";
            floatingDamageText.color = damage > 0 ? new Color(1f, 0.2f, 0.2f) : new Color(0.2f, 0.8f, 1f);

            RectTransform textRect = floatingDamageText.GetComponent<RectTransform>();
            Vector2 startPos = damageTextOrigin;
            Vector2 endPos = startPos + Vector2.up * 94f;

            float elapsed = 0f;
            float dur = 1.2f;

            while (elapsed < dur)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / dur;
                textRect.anchoredPosition = Vector2.Lerp(startPos, endPos, t);
                Color c = floatingDamageText.color;
                c.a = Mathf.Lerp(1f, 0f, t * t);
                floatingDamageText.color = c;
                yield return null;
            }

            floatingDamageText.gameObject.SetActive(false);
        }
    }
}
