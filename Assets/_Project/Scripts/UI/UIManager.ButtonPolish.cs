using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UrbanClash.UI
{
    public partial class UIManager
    {
        private CanvasGroup pauseVisibility;
        private Image lockLettering;
        private Sprite lockPlayerOne;
        private Sprite lockPlayerTwo;

        private void PrepareButtonAndModalPolish()
        {
            foreach (var button in new[] { playButton, menuHowToPlayButton, menuSettingsButton, menuExitButton,
                resumeButton, pauseHowToPlayButton, pauseSettingsButton, pauseQuitToMenuButton,
                closeSettingsButton, closeCaraBermainButton, lockCharacterButton, continueToInitiativeButton })
                StyleButton(button, 306f, 50f);

            foreach (var button in new[] { selectKarbooButton, selectThorbooButton, selectAnubooButton,
                confirmQuitYesButton, confirmQuitNoButton })
                StyleButton(button, 204f, 50f);

            PrepareLockLettering();
            StyleButton(rollInitiativeButton, 354f, 52f);
            StyleButton(pauseButton, 190f, 50f);
            StyleButton(rollButton, 376f, 54f);
            StyleButton(confirmButton, 416f, 54f);
            StyleButton(timbangNasibButton, 256f, 48f);
            StyleButton(cancelTimbangNasibButton, 106f, 46f);
            if (cancelTimbangNasibButton != null)
                ((RectTransform)cancelTimbangNasibButton.transform).anchoredPosition = new Vector2(192f, -45f);

            StyleButton(reselectCardsButton, 212f, 52f);
            StyleButton(rematchButton, 166f, 52f);
            StyleButton(gameOverMenuButton, 192f, 52f);
            PlaceResultButton(reselectCardsButton, -211f);
            PlaceResultButton(rematchButton, -7f);
            PlaceResultButton(gameOverMenuButton, 186f);

            var frame = Resources.Load<Sprite>("BooBooHo/RevisedUI/ModalFrame");
            StyleModal(pauseModal, "PauseFrame", frame);
            if (pauseModal != null)
                pauseVisibility = pauseModal.GetComponent<CanvasGroup>() ?? pauseModal.AddComponent<CanvasGroup>();
            StyleModal(settingsModal, "SettingsFrame", frame);
            StyleModal(caraBermainModal, "InstructionsFrame", frame);
            if (caraBermainContentText != null)
            {
                Image rulesArt = caraBermainContentText.transform.Find("RulesLettering")?.GetComponent<Image>();
                if (rulesArt != null) rulesArt.sprite = Resources.Load<Sprite>("BooBooHo/RevisedUI/Rules") ?? rulesArt.sprite;
            }

            foreach (var label in new[] { masterValText, musicValText, sfxValText })
                HudBitmapLettering.Bind(label);
            if (settingsModal != null)
                foreach (var label in settingsModal.GetComponentsInChildren<TextMeshProUGUI>(true))
                    if (label.name.EndsWith("Caption", System.StringComparison.Ordinal))
                        HudBitmapLettering.Bind(label);

            foreach (var slider in new[] { masterSlider, musicSlider, sfxSlider })
                StyleSlider(slider);
        }

        private void PrepareLockLettering()
        {
            if (lockCharacterButtonText == null) return;
            lockPlayerOne = Resources.Load<Sprite>("BooBooHo/RevisedUI/Text_KUNCI_PILIHAN_P1");
            lockPlayerTwo = Resources.Load<Sprite>("BooBooHo/RevisedUI/Text_KUNCI_PILIHAN_P2");
            if (lockPlayerOne == null || lockPlayerTwo == null) return;
            var node = new GameObject("Player Lock Lettering", typeof(RectTransform), typeof(Image));
            node.transform.SetParent(lockCharacterButtonText.transform, false);
            lockLettering = node.GetComponent<Image>();
            FitLettering(lockLettering, lockPlayerOne);
            var bitmap = lockCharacterButtonText.transform.Find("Bitmap Lettering");
            if (bitmap != null) bitmap.gameObject.SetActive(false);
        }

        private void RefreshLockLettering(int playerIndex)
        {
            if (lockLettering != null) lockLettering.sprite = playerIndex == 1 ? lockPlayerOne : lockPlayerTwo;
        }

        private void UpdatePauseModalVisibility()
        {
            if (pauseVisibility == null) return;
            bool covered = (settingsModal != null && settingsModal.activeSelf)
                || (caraBermainModal != null && caraBermainModal.activeSelf)
                || (confirmQuitModal != null && confirmQuitModal.activeSelf);
            pauseVisibility.alpha = covered ? 0f : 1f;
            pauseVisibility.blocksRaycasts = !covered;
            pauseVisibility.interactable = !covered;
        }

        private static void StyleButton(Button button, float width, float height)
        {
            if (button == null) return;
            var rect = (RectTransform)button.transform;
            rect.sizeDelta = new Vector2(width, height);
            var highlight = button.transform.Find("FocusHighlight")?.GetComponent<Image>();
            if (highlight != null) highlight.gameObject.SetActive(false);
            button.gameObject.AddComponent<ButtonSilhouetteFocus>();

            var label = button.GetComponentInChildren<TextMeshProUGUI>(true);
            if (label == null) return;
            var labelRect = label.rectTransform;
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = new Vector2(24f, 9f);
            labelRect.offsetMax = new Vector2(-24f, -9f);
            label.fontSize = width < 120f ? 19f : 26f;

            var lettering = label.transform.Find("Lettering")?.GetComponent<Image>();
            if (lettering != null)
            {
                // The menu already has individually illustrated lettering.
                if (button.name.StartsWith("menu", System.StringComparison.Ordinal) || button.name == "playButton")
                {
                    lettering.preserveAspect = true;
                    lettering.rectTransform.offsetMin = new Vector2(5f, 2f);
                    lettering.rectTransform.offsetMax = new Vector2(-5f, -2f);
                    return;
                }
                lettering.enabled = false;
            }
            string key = label.text.Trim().ToUpperInvariant().Replace(' ', '_');
            var fixedArt = Resources.Load<Sprite>("BooBooHo/RevisedUI/Text_" + key);
            if (fixedArt != null && button.name != "rollInitiativeButton")
            {
                if (lettering == null)
                {
                    var node = new GameObject("Fixed Lettering", typeof(RectTransform), typeof(Image));
                    node.transform.SetParent(label.transform, false);
                    lettering = node.GetComponent<Image>();
                }
                FitLettering(lettering, fixedArt);
                label.enabled = false;
                return;
            }
            HudBitmapLettering.Bind(label);
        }

        private static void FitLettering(Image image, Sprite sprite)
        {
            image.rectTransform.anchorMin = Vector2.zero;
            image.rectTransform.anchorMax = Vector2.one;
            image.rectTransform.offsetMin = new Vector2(0f, 4f);
            image.rectTransform.offsetMax = new Vector2(0f, -4f);
            image.sprite = sprite;
            image.preserveAspect = true;
            image.raycastTarget = false;
            image.enabled = true;
        }

        private static void PlaceResultButton(Button button, float x)
        {
            if (button != null)
                ((RectTransform)button.transform).anchoredPosition = new Vector2(x, -201f);
        }

        private static void StyleModal(GameObject modal, string frameName, Sprite frame)
        {
            if (modal == null) return;
            var backdrop = modal.GetComponent<Image>();
            if (backdrop != null) backdrop.color = new Color(0.012f, 0.024f, 0.038f, 0.63f);
            var art = modal.transform.Find(frameName)?.GetComponent<Image>();
            if (art != null && frame != null) art.sprite = frame;
        }

        private static void StyleSlider(Slider slider)
        {
            if (slider == null) return;
            var track = slider.transform.Find("Background")?.GetComponent<Image>();
            if (track != null)
            {
                track.rectTransform.offsetMin = new Vector2(0f, -7f);
                track.rectTransform.offsetMax = new Vector2(0f, 7f);
                track.rectTransform.anchorMin = new Vector2(0f, 0.5f);
                track.rectTransform.anchorMax = new Vector2(1f, 0.5f);
            }

            if (slider.fillRect != null)
            {
                var fill = slider.fillRect.GetComponent<Image>();
                if (fill != null)
                {
                    fill.sprite = Resources.Load<Sprite>("BooBooHo/RevisedUI/SliderFill");
                    fill.color = Color.white;
                    fill.type = Image.Type.Simple;
                }
                slider.fillRect.anchorMin = new Vector2(slider.fillRect.anchorMin.x, 0.5f);
                slider.fillRect.anchorMax = new Vector2(slider.fillRect.anchorMax.x, 0.5f);
                slider.fillRect.offsetMin = new Vector2(0f, -6f);
                slider.fillRect.offsetMax = new Vector2(0f, 6f);
            }
            if (slider.handleRect != null)
            {
                slider.handleRect.anchorMin = new Vector2(slider.handleRect.anchorMin.x, 0.5f);
                slider.handleRect.anchorMax = new Vector2(slider.handleRect.anchorMax.x, 0.5f);
                slider.handleRect.anchoredPosition = Vector2.zero;
                slider.handleRect.sizeDelta = new Vector2(27f, 28f);
                var thumb = slider.handleRect.GetComponent<Image>();
                var artwork = Resources.Load<Sprite>("BooBooHo/RevisedUI/SliderThumb");
                if (thumb != null && artwork != null) thumb.sprite = artwork;
            }
        }
    }
}
