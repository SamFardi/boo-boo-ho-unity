using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UrbanClash.Models;

namespace UrbanClash.UI
{
    public partial class UIManager
    {
        private CanvasGroup turnNotice;
        private Image turnNoticeBackground;
        private Image turnNoticeIcon;
        private TextMeshProUGUI turnNoticeRole;
        private TextMeshProUGUI turnNoticePlayer;
        private Coroutine turnNoticeMotion;

        public void ShowTurnNotice(PlayerState player, bool playerOne, bool attacking)
        {
            HideTurnNotice();
            if (player == null || !PrepareTurnNotice()) return;

            var accent = attacking ? new Color(1f, 0.66f, 0.28f) : new Color(0.44f, 0.92f, 1f);
            turnNoticePlayer.text = player.playerLabel.ToUpperInvariant();
            if (player.characterData != null)
                turnNoticePlayer.text += "  /  " + player.characterData.characterName.ToUpperInvariant();
            turnNoticeRole.text = attacking ? "GILIRAN SERANG" : "GILIRAN BERTAHAN";
            turnNoticeRole.color = accent;
            turnNoticeBackground.color = Color.Lerp(Color.white, accent, 0.27f);
            turnNoticeIcon.sprite = attacking ? hitIcon : blockIcon;
            turnNoticeIcon.enabled = turnNoticeIcon.sprite != null;
            var rect = (RectTransform)turnNotice.transform;
            var hud = (RectTransform)battleHUDPanel.transform;
            var card = playerOne ? player1Card : player2Card;
            float maxX = Mathf.Max(0f, (hud.rect.width - rect.rect.width) * 0.5f - 24f);
            float cardX = card != null
                ? hud.InverseTransformPoint(card.transform.position).x
                : (playerOne ? -1f : 1f) * maxX;
            float x = Mathf.Clamp(cardX, -maxX, maxX);
            turnNoticeMotion = StartCoroutine(AnimateTurnNotice(rect, x));
        }

        public void HideTurnNotice()
        {
            if (turnNoticeMotion != null)
            {
                StopCoroutine(turnNoticeMotion);
                turnNoticeMotion = null;
            }
            if (turnNotice != null) turnNotice.gameObject.SetActive(false);
        }

        private bool PrepareTurnNotice()
        {
            if (turnNotice != null) return true;
            if (battleHUDPanel == null || turnBannerText == null || turnBannerText.font == null) return false;
            var art = Resources.Load<Sprite>("BooBooHo/Presentation/TurnNotice");
            if (art == null) return false;

            var root = new GameObject("Turn Notice", typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
            var rect = (RectTransform)root.transform;
            rect.SetParent(battleHUDPanel.transform, false);
            rect.sizeDelta = new Vector2(420f, 106f);
            turnNotice = root.GetComponent<CanvasGroup>();
            turnNotice.blocksRaycasts = false;
            turnNotice.interactable = false;
            turnNoticeBackground = root.GetComponent<Image>();
            turnNoticeBackground.sprite = art;
            turnNoticeBackground.raycastTarget = false;

            var icon = new GameObject("Phase Icon", typeof(RectTransform), typeof(Image));
            var iconRect = (RectTransform)icon.transform;
            iconRect.SetParent(rect, false);
            iconRect.anchoredPosition = new Vector2(-155f, 0f);
            iconRect.sizeDelta = new Vector2(51f, 51f);
            turnNoticeIcon = icon.GetComponent<Image>();
            turnNoticeIcon.raycastTarget = false;
            turnNoticeIcon.preserveAspect = true;

            turnNoticePlayer = CreateTurnNoticeText(rect, "Active Player", 19f, 16f);
            turnNoticeRole = CreateTurnNoticeText(rect, "Active Phase", 28f, -14f);
            root.SetActive(false);
            return true;
        }

        private TextMeshProUGUI CreateTurnNoticeText(RectTransform parent, string name, float size, float y)
        {
            var node = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            var rect = (RectTransform)node.transform;
            rect.SetParent(parent, false);
            rect.anchoredPosition = new Vector2(28f, y);
            rect.sizeDelta = new Vector2(310f, 30f);
            var label = node.GetComponent<TextMeshProUGUI>();
            label.font = turnBannerText.font;
            label.fontStyle = FontStyles.Bold;
            label.fontSize = size;
            label.alignment = TextAlignmentOptions.Center;
            label.textWrappingMode = TextWrappingModes.NoWrap;
            label.raycastTarget = false;
            return label;
        }

        private IEnumerator AnimateTurnNotice(RectTransform rect, float x)
        {
            var center = new Vector2(0f, 218f);
            rect.anchoredPosition = center;
            turnNotice.alpha = 0f;
            turnNotice.gameObject.SetActive(true);

            const float duration = 1.65f;
            for (float elapsed = 0f; elapsed < duration; elapsed += Time.deltaTime)
            {
                float slide = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.16f, 0.53f, elapsed));
                rect.anchoredPosition = center + new Vector2(x * slide, 132f * slide);
                rect.localScale = Vector3.one * Mathf.Lerp(1.06f, 0.88f, slide);
                turnNotice.alpha = Mathf.InverseLerp(0f, 0.12f, elapsed) *
                    (1f - Mathf.InverseLerp(1.36f, duration, elapsed));
                yield return null;
            }
            turnNotice.gameObject.SetActive(false);
            turnNoticeMotion = null;
        }
    }
}
