using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UrbanClash.UI
{
    public partial class UIManager
    {
        private enum InitiativeArt { PromptP1, PromptP2, Tie, WinP1, WinP2 }
        private const string InitiativeArtPath = "BooBooHo/Initiative/";
        private readonly Sprite[] initiativeStates = new Sprite[5];
        private Sprite initiativeWaitingDie;
        private Image initiativeStateArt;
        private Image initiativeFirstStrike;
        private TextMeshProUGUI initiativeWinnerName;
        private Image initiativeWinnerArt;

        private void PrepareInitiativePresentation()
        {
            if (initiativePanel == null || initiativeStatusText == null) return;

            var parent = initiativePanel.transform;
            var tray = parent.Find("InitiativeFrame")?.GetComponent<Image>();
            var trayArt = Resources.Load<Sprite>(InitiativeArtPath + "Tray");
            initiativeWaitingDie = Resources.Load<Sprite>(InitiativeArtPath + "WaitingDie");

            if (tray != null && trayArt != null)
            {
                tray.sprite = trayArt;
                PlaceInitiativeArt(tray.rectTransform, 0f, -5f, 720f, 230f);
                PositionInitiativeSlot(parent, 1, p1InitiativeDieImage, p1InitiativeRollText, -174f);
                PositionInitiativeSlot(parent, 2, p2InitiativeDieImage, p2InitiativeRollText, 174f);

                var title = parent.Find("InitiativeTitle") as RectTransform;
                if (title != null) PlaceInitiativeArt(title, 0f, 247f, 280f, 73f);
                PlaceInitiativeArt(initiativeStatusText.rectTransform, 0f, 176f, 720f, 67f);
                if (rollInitiativeButton != null)
                    PlaceInitiativeArt(rollInitiativeButton.transform as RectTransform, 0f, -188f, 330f, 44f);
            }

            initiativeStates[(int)InitiativeArt.PromptP1] = Resources.Load<Sprite>(InitiativeArtPath + "PromptP1");
            initiativeStates[(int)InitiativeArt.PromptP2] = Resources.Load<Sprite>(InitiativeArtPath + "PromptP2");
            initiativeStates[(int)InitiativeArt.Tie] = Resources.Load<Sprite>(InitiativeArtPath + "Tie");
            initiativeStates[(int)InitiativeArt.WinP1] = Resources.Load<Sprite>(InitiativeArtPath + "WinP1");
            initiativeStates[(int)InitiativeArt.WinP2] = Resources.Load<Sprite>(InitiativeArtPath + "WinP2");

            initiativeStateArt = CreateInitiativeArt(parent, "Initiative Status Lettering", 176f, 490f, 44f);
            initiativeFirstStrike = CreateInitiativeArt(parent, "First Strike Lettering", -180f, 320f, 27f);
            initiativeFirstStrike.sprite = Resources.Load<Sprite>(InitiativeArtPath + "FirstStrike");

            initiativeWinnerArt = CreateInitiativeArt(parent, "Winner Name Lettering", -143f, 225f, 38f);
            var winnerNode = new GameObject("Initiative Winner Name", typeof(RectTransform), typeof(TextMeshProUGUI));
            winnerNode.transform.SetParent(parent, false);
            initiativeWinnerName = winnerNode.GetComponent<TextMeshProUGUI>();
            PlaceInitiativeArt(initiativeWinnerName.rectTransform, 0f, -143f, 520f, 38f);
            initiativeWinnerName.font = initiativeStatusText.font;
            initiativeWinnerName.fontSize = 27f;
            initiativeWinnerName.fontStyle = FontStyles.Bold;
            initiativeWinnerName.alignment = TextAlignmentOptions.Center;
            initiativeWinnerName.raycastTarget = false;
            initiativeWinnerName.enabled = false;
        }

        private static void PositionInitiativeSlot(Transform panel, int player, Image die,
            TextMeshProUGUI fallback, float x)
        {
            var previousSlot = panel.Find($"DieSlotP{player}");
            if (previousSlot != null) previousSlot.gameObject.SetActive(false);
            var label = panel.Find($"P{player}Label") as RectTransform;
            if (label != null) PlaceInitiativeArt(label, x, 132f, 198f, 35f);
            if (die != null)
            {
                die.preserveAspect = true;
                PlaceInitiativeArt(die.rectTransform, x, -5f, 114f, 114f);
            }
            if (fallback != null)
                PlaceInitiativeArt(fallback.rectTransform, x, -5f, 114f, 114f);
        }

        private void SetInitiativeStatusArt(InitiativeArt state, string winnerName = null)
        {
            if (initiativeStateArt == null) return;
            var sprite = initiativeStates[(int)state];
            initiativeStateArt.sprite = sprite;
            initiativeStateArt.enabled = sprite != null;
            initiativeStatusText.enabled = sprite == null;

            bool winnerVisible = sprite != null && !string.IsNullOrEmpty(winnerName);
            string winnerKey = winnerVisible ? winnerName.ToUpperInvariant() : string.Empty;
            initiativeWinnerArt.sprite = winnerVisible ? Resources.Load<Sprite>(InitiativeArtPath + winnerKey) : null;
            initiativeWinnerArt.enabled = initiativeWinnerArt.sprite != null;
            initiativeWinnerName.enabled = winnerVisible && !initiativeWinnerArt.enabled;
            initiativeWinnerName.text = winnerKey;
            initiativeWinnerName.color = state == InitiativeArt.WinP2
                ? new Color(0.45f, 0.93f, 1f) : new Color(1f, 0.83f, 0.48f);
            initiativeFirstStrike.enabled = winnerVisible && initiativeFirstStrike.sprite != null;
        }

        private static Image CreateInitiativeArt(Transform parent, string name, float y, float width, float height)
        {
            var node = new GameObject(name, typeof(RectTransform), typeof(Image));
            node.transform.SetParent(parent, false);
            var image = node.GetComponent<Image>();
            PlaceInitiativeArt(image.rectTransform, 0f, y, width, height);
            image.preserveAspect = true;
            image.raycastTarget = false;
            image.enabled = false;
            return image;
        }

        private static void PlaceInitiativeArt(RectTransform rect, float x, float y, float width, float height)
        {
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(x, y);
            rect.sizeDelta = new Vector2(width, height);
        }
    }
}
