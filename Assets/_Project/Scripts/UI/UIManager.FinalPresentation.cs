using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UrbanClash.UI
{
    public partial class UIManager
    {
        private const string FinalArt = "BooBooHo/FinalUI/";
        private Image skillBox;
        private Image skillTargetBox;
        private Sprite skillAvailable;
        private Sprite skillTargeting;
        private Sprite skillInactive;

        private void PrepareFinalPresentation()
        {
            if (mainMenuPanel != null)
            {
                var subtitle = mainMenuPanel.transform.Find("Subtitle");
                if (subtitle != null) subtitle.gameObject.SetActive(false);
                ReplaceMenuLettering(playButton, "MenuPlay");
                ReplaceMenuLettering(menuHowToPlayButton, "MenuRules");
                ReplaceMenuLettering(menuSettingsButton, "MenuSettings");
                ReplaceMenuLettering(menuExitButton, "MenuExit");
            }

            foreach (var label in new[] { charSelectInstructionText, selectedCharNameText, selectedCharDescText,
                p1MatchupName, p2MatchupName, roundText, turnBannerText, instructionText, quotaStatusText,
                confirmButtonText, lockedAtkText, tentativeDefText, bonusBreakdownText, estimatedDamageText,
                defenseQuotaText, warningToastText, combatAtkText, combatDefText, combatFormulaText,
                combatResultText, gameOverWinnerText, timbangNasibButtonText })
                HudBitmapLettering.Bind(label);

            if (winnerPortrait != null && winnerPortrait.transform.parent is RectTransform box)
            {
                box.sizeDelta = new Vector2(670f, 555f);
                box.anchoredPosition = Vector2.zero;
            }

            skillAvailable = Resources.Load<Sprite>(FinalArt + "SkillReady");
            skillTargeting = Resources.Load<Sprite>(FinalArt + "SkillActive");
            skillInactive = Resources.Load<Sprite>(FinalArt + "HudPlate");
            AddHudPlate(roundText, skillInactive, 175f, 35f);
            AddHudPlate(quotaStatusText, skillInactive, 790f, 46f);
            if (timbangNasibButton != null)
            {
                skillBox = timbangNasibButton.image;
                var rect = (RectTransform)timbangNasibButton.transform;
                rect.sizeDelta = new Vector2(270f, 46f);
            }
            if (timbangNasibTargetingPrompt != null && skillTargeting != null)
            {
                var prompt = timbangNasibTargetingPrompt.GetComponent<TextMeshProUGUI>();
                if (prompt != null)
                {
                    var oldArt = prompt.transform.Find("Lettering")?.GetComponent<Image>();
                    if (oldArt != null) oldArt.enabled = false;
                    prompt.enabled = true;
                    prompt.text = "SKILL AKTIF · PILIH DADU";
                    HudBitmapLettering.Bind(prompt);
                    var node = new GameObject("Active Skill Plate", typeof(RectTransform), typeof(Image));
                    node.transform.SetParent(prompt.transform, false);
                    node.transform.SetAsFirstSibling();
                    skillTargetBox = node.GetComponent<Image>();
                    skillTargetBox.sprite = skillTargeting;
                    skillTargetBox.raycastTarget = false;
                    var rect = skillTargetBox.rectTransform;
                    rect.anchorMin = Vector2.zero;
                    rect.anchorMax = Vector2.one;
                    rect.offsetMin = new Vector2(-18f, -7f);
                    rect.offsetMax = new Vector2(18f, 7f);
                }
            }
            PrepareButtonAndModalPolish();
        }

        private static void AddHudPlate(TextMeshProUGUI label, Sprite sprite, float width, float height)
        {
            if (label == null || sprite == null) return;
            var node = new GameObject("Lettering Plate", typeof(RectTransform), typeof(Image));
            node.transform.SetParent(label.transform, false);
            node.transform.SetAsFirstSibling();
            var image = node.GetComponent<Image>();
            image.sprite = sprite;
            image.raycastTarget = false;
            image.rectTransform.sizeDelta = new Vector2(width, height);
        }

        private static void ReplaceMenuLettering(Button button, string asset)
        {
            if (button == null) return;
            var label = button.GetComponentInChildren<TextMeshProUGUI>(true);
            var image = label != null ? label.transform.Find("Lettering")?.GetComponent<Image>() : null;
            var sprite = Resources.Load<Sprite>(FinalArt + asset);
            if (image != null && sprite != null) image.sprite = sprite;
        }

        private void UpdateSkillPresentation()
        {
            if (skillBox != null && skillAvailable != null && timbangNasibButton.gameObject.activeInHierarchy)
            {
                bool ready = timbangNasibButton.IsInteractable();
                skillBox.sprite = ready ? skillAvailable : (skillInactive != null ? skillInactive : skillAvailable);
                skillBox.color = ready ? new Color(0.82f + 0.18f * Mathf.Sin(Time.time * 5f), 1f, 0.91f) : Color.gray;
            }
            if (skillTargetBox != null && skillTargetBox.gameObject.activeInHierarchy)
                skillTargetBox.color = new Color(1f, 1f, 1f, 0.88f + 0.12f * Mathf.Sin(Time.time * 6f));
        }

        private void LateUpdate() => UpdateSkillPresentation();
    }
}
