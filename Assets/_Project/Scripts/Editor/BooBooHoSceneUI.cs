using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UrbanClash.Managers;
using UrbanClash.Models;
using UrbanClash.UI;

namespace UrbanClash.Editor
{
    public static partial class UrbanClashSceneBuilder
    {
        private static readonly Color PanelColor = new Color(0.045f, 0.085f, 0.10f, 0.98f);
        private static readonly Color ButtonColor = new Color(0.09f, 0.43f, 0.40f);
        private static readonly Color TitleColor = new Color(1f, 0.77f, 0.35f);

        private static void WireBooBooHo(SerializedObject ui, Transform canvas, GameObject gameOver,
            Button rematch, Sprite[] dice, SoundManager sound)
        {
            var titleFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/_Project/Fonts/BarlowCondensed-Bold SDF.asset");
            var bodyFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/_Project/Fonts/Barlow-Medium SDF.asset");

            Sprite Art(string sheet, string name) => GetBooBooHoSprite(sheet, name);

            void Skin(Image image, string sheet, string name)
            {
                image.sprite = Art(sheet, name);
                image.color = Color.white;
            }

            Image BoundImage(string field) => (Image)ui.FindProperty(field).objectReferenceValue;
            Button BoundButton(string field) => (Button)ui.FindProperty(field).objectReferenceValue;

            void UseFixedLettering(TextMeshProUGUI text, string value)
            {
                string spriteName = System.Text.RegularExpressions.Regex.Replace(
                    value.ToUpperInvariant(), "[^A-Z0-9]+", "_").Trim('_');
                var graphic = CreateUIElement("Lettering", text.transform);
                var rect = (RectTransform)graphic.transform;
                SetStretchFull(rect);
                rect.offsetMin = new Vector2(6, 1);
                rect.offsetMax = new Vector2(-6, -1);
                var image = graphic.AddComponent<Image>();
                image.sprite = Art("FixedText", spriteName);
                image.preserveAspect = true;
                image.raycastTarget = false;
                text.enabled = false;
            }

            void Bind(string field, Object value) => ui.FindProperty(field).objectReferenceValue = value;
            Button ButtonAt(Transform parent, string field, string label, float x, float y, float width = 260)
            {
                var button = CreateStyledButton(field, parent, new Vector2(x, y), new Vector2(width, 44),
                    ButtonColor, label, titleFont);
                button.GetComponentInChildren<TextMeshProUGUI>().fontSize = width < 190 ? 19 : 23;
                var image = button.GetComponent<Image>();
                image.sprite = Art("Controls", field == "playButton" ? "PrimaryButton" : "SecondaryButton");
                image.color = Color.white;
                var colors = button.colors;
                colors.normalColor = Color.white;
                colors.highlightedColor = new Color(1f, 0.93f, 0.79f);
                colors.pressedColor = new Color(0.77f, 0.77f, 0.77f);
                button.colors = colors;
                if (!string.IsNullOrEmpty(label) && field != "rollInitiativeButton")
                    UseFixedLettering(button.GetComponentInChildren<TextMeshProUGUI>(), label);
                var focusObject = CreateUIElement("FocusHighlight", button.transform);
                var focusRect = (RectTransform)focusObject.transform;
                SetStretchFull(focusRect);
                focusRect.offsetMin = new Vector2(-6, -5);
                focusRect.offsetMax = new Vector2(6, 5);
                var focusImage = focusObject.AddComponent<Image>();
                focusImage.sprite = Art("UIHighlights", "Focus");
                focusImage.raycastTarget = false;
                focusImage.enabled = false;
                var focus = new SerializedObject(button.gameObject.AddComponent<UIFocusHighlight>());
                focus.FindProperty("highlightImage").objectReferenceValue = focusImage;
                focus.ApplyModifiedPropertiesWithoutUndo();
                Bind(field, button);
                return button;
            }
            TextMeshProUGUI Label(Transform parent, string field, string value, float x, float y,
                float width, float height, int size, bool heading = false)
            {
                var node = CreateUIElement(field, parent);
                Place((RectTransform)node.transform, x, y, width, height);
                var label = node.AddComponent<TextMeshProUGUI>();
                label.font = heading ? titleFont : bodyFont;
                label.fontSize = size;
                label.color = heading ? TitleColor : Color.white;
                label.alignment = TextAlignmentOptions.Center;
                label.raycastTarget = false;
                label.text = value;
                if (!string.IsNullOrEmpty(value) && value != "?")
                    UseFixedLettering(label, value);
                if (ui.FindProperty(field) != null) Bind(field, label);
                return label;
            }
            Transform Panel(string field, bool modal = false)
            {
                var node = CreateUIElement(field, canvas);
                SetStretchFull((RectTransform)node.transform);
                node.AddComponent<Image>().color = modal ? new Color(0.025f, 0.045f, 0.055f, 0.98f) : PanelColor;
                Bind(field, node);
                node.SetActive(false);
                return node.transform;
            }
            Image Picture(Transform parent, string field, Sprite sprite, float x, float y, float size)
            {
                var node = CreateUIElement(field, parent);
                Place((RectTransform)node.transform, x, y, size, size);
                var image = node.AddComponent<Image>();
                image.sprite = sprite;
                image.preserveAspect = true;
                image.raycastTarget = false;
                if (ui.FindProperty(field) != null) Bind(field, image);
                return image;
            }

            void ScreenTitle(Transform parent, string name, float y, float width, float height)
            {
                var title = Picture(parent, name + "Title", Art("ScreenTitles", name), 0, y, width);
                Place(title.rectTransform, 0, y, width, height);
            }

            var battle = CreateUIElement("BattleHUD", canvas);
            SetStretchFull((RectTransform)battle.transform);
            for (int i = canvas.childCount - 2; i >= 0; i--)
            {
                Transform child = canvas.GetChild(i);
                if (child.gameObject != gameOver && child.name != "Background")
                {
                    child.SetParent(battle.transform, false);
                    child.SetAsFirstSibling();
                }
            }
            Bind("battleHUDPanel", battle);
            var tray = battle.transform.Find("DiceTray");
            UseFixedLettering(tray.Find("TrayTitle").GetComponent<TextMeshProUGUI>(), "PILIH 3 DADU");
            Skin(tray.Find("SelectedAreaBox").GetComponent<Image>(), "BattleUI", "SelectedTray");
            Skin(tray.Find("RolledPoolBox").GetComponent<Image>(), "BattleUI", "RolledTray");
            tray.Find("SelectedAreaBox/Border").gameObject.SetActive(false);
            tray.Find("RolledPoolBox/Border").gameObject.SetActive(false);
            foreach (var (zoneName, heading) in new[] { ("SelectedAreaBox", "SelectedDice"), ("RolledPoolBox", "RolledDice") })
            {
                var zone = tray.Find(zoneName);
                zone.Find("Label").gameObject.SetActive(false);
                var headingArt = Picture(zone, heading + "Heading", Art("Lettering", heading), 0, 0, 165);
                var headingRect = headingArt.rectTransform;
                headingRect.anchorMin = headingRect.anchorMax = new Vector2(0.5f, 1f);
                headingRect.sizeDelta = new Vector2(179, 33);
                headingRect.anchoredPosition = new Vector2(0, -18);
                var diceRow = (RectTransform)zone.Find(zoneName == "SelectedAreaBox" ? "SelectedDiceContainer" : "RolledDiceContainer");
                diceRow.anchorMax = new Vector2(1f, 0.77f);
            }
            Skin(tray.Find("WarningToast").GetComponent<Image>(), "OverlayUI", "WarningToast");
            Skin(BoundImage("turnBannerBg"), "Controls", "TurnBanner");
            var resolution = (GameObject)ui.FindProperty("combatBannerRoot").objectReferenceValue;
            Skin(resolution.GetComponent<Image>(), "OverlayUI", "Resolution");
            foreach (var (field, sprite) in new[] { ("rollButton", "RollButton"), ("confirmButton", "ConfirmButton") })
            {
                var action = BoundButton(field);
                Skin(action.GetComponent<Image>(), "BattleUI", sprite);
                var actionLabel = action.GetComponentInChildren<TextMeshProUGUI>();
                actionLabel.font = titleFont;
                actionLabel.fontSize = 25;
                actionLabel.enableAutoSizing = true;
                actionLabel.fontSizeMin = 18;
                actionLabel.fontSizeMax = 25;
                action.transition = Selectable.Transition.SpriteSwap;
                action.spriteState = new SpriteState
                {
                    disabledSprite = Art("BattleUI", "DisabledButton"),
                    highlightedSprite = Art("BattleUI", sprite),
                    pressedSprite = Art("BattleUI", sprite),
                    selectedSprite = Art("BattleUI", sprite)
                };
            }
            ButtonAt(battle.transform, "pauseButton", "PAUSE", 755, 395, 170);
            foreach (string field in new[] { "player1Card", "player2Card" })
            {
                var card = (Component)ui.FindProperty(field).objectReferenceValue;
                var state = new SerializedObject(card);
                state.FindProperty("attackBadgeSprite").objectReferenceValue = Art("Controls", "AttackBadge");
                state.FindProperty("defenseBadgeSprite").objectReferenceValue = Art("Controls", "DefenseBadge");
                state.ApplyModifiedPropertiesWithoutUndo();
                var hp = (Image)state.FindProperty("hpFillImage").objectReferenceValue;
                if (hp != null)
                {
                    var frame = hp.transform.parent.GetComponent<Image>();
                    frame.sprite = Art("Controls", "HpFrame");
                    frame.color = Color.white;
                    var fill = hp.rectTransform;
                    fill.offsetMin = new Vector2(5, 3);
                    fill.offsetMax = new Vector2(-5, -3);
                }
            }

            var menu = Panel("mainMenuPanel");
            var logo = Picture(menu, "Wordmark", Art("Logo", "Wordmark"), 0, 221, 560);
            Place((RectTransform)logo.transform, 0, 221, 560, 244);
            ButtonAt(menu, "playButton", "MAIN", 0, 28);
            ButtonAt(menu, "menuHowToPlayButton", "CARA BERMAIN", 0, -28);
            ButtonAt(menu, "menuSettingsButton", "PENGATURAN", 0, -84);
            ButtonAt(menu, "menuExitButton", "KELUAR", 0, -140).gameObject.SetActive(
                EditorUserBuildSettings.activeBuildTarget != BuildTarget.WebGL);

            var select = Panel("characterSelectPanel");
            ScreenTitle(select, "CharacterSelect", 218, 440, 82);
            Label(select, "charSelectInstructionText", "", 0, 170, 720, 32, 20);
            string[] names = { "Karboo", "Thorboo", "Anuboo" };
            for (int i = 0; i < names.Length; i++)
            {
                string name = names[i];
                float x = (i - 1) * 220;
                var data = AssetDatabase.LoadAssetAtPath<CharacterData>($"Assets/_Project/Scripts/Models/{name}Data.asset");
                var highlight = Picture(select, name.ToLowerInvariant() + "PreviewHighlight", Art("UIHighlights", "SelectedCard"), x, 53, 174);
                highlight.preserveAspect = false;
                Picture(select, name + "Portrait", data.characterSprite, x, 53, 148);
                ButtonAt(select, $"select{name}Button", name.ToUpperInvariant(), x, -53, 190);
            }
            Label(select, "selectedCharNameText", "", 0, -101, 620, 35, 28, true);
            Label(select, "selectedCharDescText", "", 0, -150, 690, 60, 20);
            Bind("lockCharacterButtonText", ButtonAt(select, "lockCharacterButton", "", 0, -217).GetComponentInChildren<TextMeshProUGUI>());

            var matchup = Panel("matchupPreviewPanel");
            ScreenTitle(matchup, "Matchup", 187, 440, 82);
            foreach (int player in new[] { 1, 2 })
            {
                float x = player == 1 ? -210 : 210;
                var frame = Picture(matchup, $"MatchupFrame{player}", Art("Panels", player == 1 ? "PlayerOne" : "PlayerTwo"), x, -7, 240);
                Place((RectTransform)frame.transform, x, -7, 240, 300);
                frame.preserveAspect = false;
            }
            Picture(matchup, "p1MatchupPortrait", null, -210, 40, 178);
            Picture(matchup, "p2MatchupPortrait", null, 210, 40, 178);
            Label(matchup, "Versus", "VS", 0, 40, 90, 60, 48, true);
            Label(matchup, "p1MatchupName", "", -210, -95, 300, 95, 24);
            Label(matchup, "p2MatchupName", "", 210, -95, 300, 95, 24);
            ButtonAt(matchup, "continueToInitiativeButton", "LANJUT", 0, -205);

            var initiative = Panel("initiativePanel");
            var initiativeArt = Picture(initiative, "InitiativeFrame", Art("Panels", "Initiative"), 0, 3, 650);
            Place((RectTransform)initiativeArt.transform, 0, 3, 650, 184);
            initiativeArt.preserveAspect = false;
            var initiativeTitle = Picture(initiative, "InitiativeTitle", Art("Lettering", "Initiative"), 0, 192, 280);
            Place((RectTransform)initiativeTitle.transform, 0, 192, 280, 82);
            Label(initiative, "initiativeStatusText", "", 0, 115, 830, 75, 27);
            foreach (int player in new[] { 1, 2 })
            {
                float x = player == 1 ? -157 : 157;
                Label(initiative, $"P{player}Label", $"PLAYER {player}", x, 60, 230, 46, 32, true);
                Picture(initiative, $"DieSlotP{player}", Art("Controls", "DiceSlot"), x, -7, 96);
                Picture(initiative, $"p{player}InitiativeDieImage", dice[0], x, -7, 83).gameObject.SetActive(false);
                Label(initiative, $"p{player}InitiativeRollText", "?", x, -7, 85, 80, 45);
            }
            ButtonAt(initiative, "rollInitiativeButton", "KOCOK DADU", 0, -171, 330);

            var hud = CreateUIElement("Defense HUD", battle.transform);
            Place((RectTransform)hud.transform, 0, 305, 610, 150);
            Skin(hud.AddComponent<Image>(), "BattleUI", "DefenseReadout");
            Bind("defenseHudRoot", hud);
            Label(hud.transform, "lockedAtkText", "", -150, 50, 298, 28, 22);
            Label(hud.transform, "tentativeDefText", "", 150, 50, 298, 28, 22);
            Label(hud.transform, "bonusBreakdownText", "", -150, 21, 298, 28, 22);
            Label(hud.transform, "estimatedDamageText", "", 150, 21, 298, 28, 22);
            Label(hud.transform, "defenseQuotaText", "", 0, -8, 330, 26, 22);
            Bind("timbangNasibButtonText", ButtonAt(hud.transform, "timbangNasibButton", "", 0, -45, 218).GetComponentInChildren<TextMeshProUGUI>());
            ButtonAt(hud.transform, "cancelTimbangNasibButton", "BATAL", 118, -45, 95);
            Bind("timbangNasibTargetingPrompt", Label(hud.transform, "Targeting", "Pilih dadu dari kolam", -70, -45, 210, 28, 18).gameObject);

            var result = gameOver.transform;
            result.SetAsLastSibling();
            var victoryFrame = Picture(result.Find("GameOverBox"), "VictoryArt", Art("Panels", "Victory"), 0, 20, 262);
            victoryFrame.transform.SetAsFirstSibling();
            var oldWinnerTitle = (TextMeshProUGUI)ui.FindProperty("gameOverTitleText").objectReferenceValue;
            oldWinnerTitle.enabled = false;
            ScreenTitle(oldWinnerTitle.transform.parent, "Winner", 204, 330, 68);
            var oldRematch = (RectTransform)rematch.transform;
            rematch.transform.SetParent(result, false);
            Place(oldRematch, 0, -190, 162, 44);
            Skin(rematch.image, "Controls", "PrimaryButton");
            var rematchColors = rematch.colors;
            rematchColors.normalColor = Color.white;
            rematchColors.highlightedColor = new Color(1f, 0.93f, 0.79f);
            rematchColors.pressedColor = new Color(0.77f, 0.77f, 0.77f);
            rematch.colors = rematchColors;
            var rematchText = rematch.GetComponentInChildren<TextMeshProUGUI>();
            rematchText.text = "REMATCH";
            UseFixedLettering(rematchText, "REMATCH");
            ButtonAt(result, "reselectCardsButton", "PILIH ULANG KARTU", -179, -190, 183);
            ButtonAt(result, "gameOverMenuButton", "MENU UTAMA", 179, -190, 172);

            var pause = Panel("pauseModal", true);
            var pauseArt = Picture(pause, "PauseFrame", Art("Panels", "Pause"), 0, 0, 700);
            Place((RectTransform)pauseArt.transform, 0, 0, 700, 430);
            pauseArt.preserveAspect = false;
            ScreenTitle(pause, "Pause", 150, 270, 74);
            ButtonAt(pause, "resumeButton", "LANJUT MAIN", 0, 55);
            ButtonAt(pause, "pauseHowToPlayButton", "CARA BERMAIN", 0, -2);
            ButtonAt(pause, "pauseSettingsButton", "PENGATURAN", 0, -59);
            ButtonAt(pause, "pauseQuitToMenuButton", "KELUAR KE MENU", 0, -116);

            var howTo = Panel("caraBermainModal", true);
            var instructions = Picture(howTo, "InstructionsFrame", Art("OverlayUI", "Instructions"), 0, 6, 1020);
            Place((RectTransform)instructions.transform, 0, 6, 1020, 518);
            instructions.preserveAspect = false;
            ScreenTitle(howTo, "Instructions", 213, 390, 65);
            Label(howTo, "caraBermainContentText", "", 0, 8, 860, 333, 19);
            ButtonAt(howTo, "closeCaraBermainButton", "KEMBALI", 0, -212);

            var settings = Panel("settingsModal", true);
            var settingsArt = Picture(settings, "SettingsFrame", Art("Panels", "Settings"), 0, 0, 710);
            Place((RectTransform)settingsArt.transform, 0, 0, 710, 430);
            settingsArt.preserveAspect = false;
            ScreenTitle(settings, "Settings", 160, 365, 72);
            string[] channels = { "master", "music", "sfx" };
            string[] captions = { "Master", "Musik", "Efek suara" };
            for (int i = 0; i < channels.Length; i++)
            {
                string channel = channels[i];
                float y = 67 - i * 60;
                Label(settings, channel + "Caption", captions[i], -244, y, 145, 36, 24);
                Label(settings, channel + "ValText", "", 244, y, 105, 36, 24);
                var slider = DefaultControls.CreateSlider(new DefaultControls.Resources());
                slider.name = channel + "Slider";
                slider.transform.SetParent(settings, false);
                Place((RectTransform)slider.transform, 0, y, 310, 28);
                var volume = slider.GetComponent<Slider>();
                Skin(slider.transform.Find("Background").GetComponent<Image>(), "OverlayUI", "SliderTrack");
                Skin(volume.handleRect.GetComponent<Image>(), "OverlayUI", "SliderThumb");
                Bind(channel + "Slider", volume);
            }
            ButtonAt(settings, "closeSettingsButton", "KEMBALI", 0, -164);

            var quit = Panel("confirmQuitModal", true);
            var quitFrame = Picture(quit, "ExitFrame", Art("OverlayUI", "ExitConfirm"), 0, 0, 680);
            Place((RectTransform)quitFrame.transform, 0, 0, 680, 310);
            quitFrame.preserveAspect = false;
            Label(quit, "Heading", "KELUAR DARI DUEL?", 0, 67, 740, 75, 52, true);
            Label(quit, "Description", "Progres duel ini akan direset.", 0, 0, 650, 45, 25);
            ButtonAt(quit, "confirmQuitYesButton", "KELUAR", -120, -82, 200);
            ButtonAt(quit, "confirmQuitNoButton", "BATAL", 120, -82, 200);

            var effect = Picture(battle.transform, "CombatEffect", null, 0, -310, 138);
            effect.gameObject.SetActive(false);
            Bind("combatEffect", effect);

            string[] effects = { "Landing", "Roll", "PairBonus", "Reroll", "Hit", "Block" };
            var effectSprites = ui.FindProperty("combatEffectSprites");
            effectSprites.arraySize = effects.Length;
            for (int i = 0; i < effects.Length; i++)
                effectSprites.GetArrayElementAtIndex(i).objectReferenceValue = Art("VFX", effects[i]);
            var skillButton = (Button)ui.FindProperty("timbangNasibButton").objectReferenceValue;
            var skillIcon = Picture(skillButton.transform, "SkillIcon", Art("CombatIcons", "TimbangNasib"), -84, 0, 26);
            skillIcon.transform.SetAsFirstSibling();

            Bind("hitIcon", Art("CombatIcons", "Hit"));
            Bind("blockIcon", Art("CombatIcons", "Block"));

            var rulesLabel = (TextMeshProUGUI)ui.FindProperty("caraBermainContentText").objectReferenceValue;
            var rulesArt = Picture(rulesLabel.transform, "RulesLettering", Art("RulesText", "Rules"), 0, 0, 1);
            SetStretchFull(rulesArt.rectTransform);
            rulesLabel.enabled = false;

            var statusSprites = System.Array.FindAll(
                AssetDatabase.LoadAllAssetsAtPath("Assets/_Project/Sprites/BooBooHoStatusText.png"),
                item => item is Sprite);
            void UseStatusLettering(TextMeshProUGUI label)
            {
                var icon = Picture(label.transform, "StatusLettering", null, 0, 0, 1);
                SetStretchFull(icon.rectTransform);
                icon.enabled = false;
                var binding = new SerializedObject(label.gameObject.AddComponent<StatusLettering>());
                binding.FindProperty("label").objectReferenceValue = label;
                binding.FindProperty("lettering").objectReferenceValue = icon;
                var sprites = binding.FindProperty("sprites");
                sprites.arraySize = statusSprites.Length;
                for (int i = 0; i < statusSprites.Length; i++)
                    sprites.GetArrayElementAtIndex(i).objectReferenceValue = statusSprites[i];
                binding.ApplyModifiedPropertiesWithoutUndo();
            }

            foreach (string field in new[] { "rollButtonText", "confirmButtonText", "lockCharacterButtonText",
                "timbangNasibButtonText", "combatResultText" })
                UseStatusLettering((TextMeshProUGUI)ui.FindProperty(field).objectReferenceValue);
            UseStatusLettering(BoundButton("rollInitiativeButton").GetComponentInChildren<TextMeshProUGUI>());
            foreach (string cardField in new[] { "player1Card", "player2Card" })
            {
                var card = new SerializedObject(ui.FindProperty(cardField).objectReferenceValue);
                foreach (string textField in new[] { "roleBadgeText", "playerLabelText", "characterNameText", "floatingDamageText" })
                    UseStatusLettering((TextMeshProUGUI)card.FindProperty(textField).objectReferenceValue);
            }
            foreach (var label in battle.GetComponentsInChildren<TextMeshProUGUI>(true))
                if (label.enabled && (label.text == "BOO BOO HO" || label.text == "VS") &&
                    label.GetComponent<StatusLettering>() == null)
                    UseStatusLettering(label);

            var faces = ui.FindProperty("diceFaceSprites");
            faces.arraySize = dice.Length;
            for (int i = 0; i < dice.Length; i++)
                faces.GetArrayElementAtIndex(i).objectReferenceValue = dice[i];

            var audio = new SerializedObject(sound);
            void Audio(string field, string path) => audio.FindProperty(field).objectReferenceValue =
                AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/_Project/Audio/" + path + ".wav");
            Audio("menuMusic", "Music/Menu_Loop");
            Audio("battleMusic", "Music/Battle_Loop");
            Audio("rollClip", "SFX/Roll");
            Audio("landingClip", "SFX/Landing");
            Audio("selectClip", "SFX/Select");
            Audio("confirmClip", "SFX/Confirm");
            Audio("passiveClip", "SFX/Passive");
            Audio("rerollClip", "SFX/Anuboo_Reroll");
            Audio("hitClip", "SFX/Hit");
            Audio("heavyHitClip", "SFX/Heavy_Hit");
            Audio("blockClip", "SFX/Block");
            Audio("victoryClip", "SFX/Victory");
            audio.ApplyModifiedPropertiesWithoutUndo();
        }

        private static Sprite GetBooBooHoSprite(string sheet, string name)
        {
            foreach (var asset in AssetDatabase.LoadAllAssetsAtPath($"Assets/_Project/Sprites/BooBooHo{sheet}.png"))
                if (asset is Sprite sprite && sprite.name == name) return sprite;
            throw new System.InvalidOperationException($"Missing sprite {sheet}/{name}");
        }

        [MenuItem("Boo Boo Ho/Build WebGL")]
        public static void BuildWeb()
        {
            BuildAll();
            UrbanClash.Tests.UrbanClashCoreTests.RunAllTestsManual();
            PlayerSettings.productName = "Boo Boo Ho";
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.decompressionFallback = true;
            var result = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { "Assets/_Project/Scenes/BattleScene.unity" },
                locationPathName = "Builds/BooBooHo-Web",
                target = BuildTarget.WebGL,
                options = BuildOptions.None
            });
            if (result.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
                throw new System.InvalidOperationException($"WebGL build failed: {result.summary.result}");
        }

        private static void Place(RectTransform rect, float x, float y, float width, float height)
        {
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(x, y);
            rect.sizeDelta = new Vector2(width, height);
        }
    }
}

