using TMPro;
using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UrbanClash.Managers;
using UrbanClash.Models;
using UrbanClash.UI;

namespace UrbanClash.Editor
{
    [InitializeOnLoad]
    public static partial class UrbanClashSceneBuilder
    {
        private const string PrefsKey = "UrbanClash_SceneBuilt_v2";

        static UrbanClashSceneBuilder()
        {
            EditorApplication.delayCall += CheckAndBuild;
        }

        private static void CheckAndBuild()
        {
            if (!File.Exists("Assets/_Project/Scenes/BattleScene.unity"))
            {
                BuildAll();
            }
        }

        [MenuItem("UrbanClash/Build Complete Battle Scene", priority = 1)]
        public static void BuildAll()
        {
            Debug.Log("[UrbanClash] Starting automated build of BattleScene, ScriptableObjects, and Prefabs...");

            EnsureDirectories();
            BooBooHo.Editor.BooBooHoAssetSetup.InitializeAssets();
            CharacterData karbooData = CreateOrUpdateCharacterData("Karboo", "Spartan Brawler", 13, 3, 3,
                new Color(0.95f, 0.28f, 0.2f), "Karboo.png", "Card.png");
            CharacterData thorbooData = CreateOrUpdateCharacterData("Thorboo", "Glass Cannon Thunder", 12, 4, 1,
                new Color(0.2f, 0.75f, 1f), "Thorboo.png", "Card.png");

            Sprite[] diceSprites = LoadDiceSprites();
            DiceItemUI dicePrefab = CreateDicePrefab(diceSprites);

            BuildBattleScene(karbooData, thorbooData, diceSprites, dicePrefab);

            EditorPrefs.SetBool(PrefsKey, true);
            Debug.Log("[UrbanClash] Complete Battle Scene built and configured successfully!");
        }

        private static void EnsureDirectories()
        {
            string[] dirs = {
                "Assets/_Project/Prefabs/Cards",
                "Assets/_Project/Prefabs/Dice",
                "Assets/_Project/Prefabs/UI",
                "Assets/_Project/Scenes",
                "Assets/_Project/Scripts/Models",
                "Assets/_Project/Scripts/Managers",
                "Assets/_Project/Scripts/UI"
            };

            foreach (string d in dirs)
            {
                if (!Directory.Exists(d))
                {
                    Directory.CreateDirectory(d);
                }
            }
        }

        public static Sprite GetSpriteAtPath(string relativeFileName)
        {
            string path = "Assets/_Project/Sprites/" + relativeFileName;
            Sprite spr = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (spr != null) return spr;

            UnityEngine.Object[] subAssets = AssetDatabase.LoadAllAssetsAtPath(path);
            foreach (var obj in subAssets)
            {
                if (obj is Sprite s) return s;
            }
            return null;
        }

        private static Sprite[] LoadDiceSprites()
        {
            Sprite[] sprites = new Sprite[6];
            for (int i = 1; i <= 6; i++)
            {
                sprites[i - 1] = GetSpriteAtPath(i == 2 ? "Dice_02_Final.png" : $"Dice_0{i}.png");
                if (sprites[i - 1] == null)
                {
                    // Fallback to Dice Full sub-assets if available
                    UnityEngine.Object[] fullDice = AssetDatabase.LoadAllAssetsAtPath("Assets/_Project/Sprites/Dice Full.png");
                    foreach (var obj in fullDice)
                    {
                        if (obj is Sprite s && s.name.EndsWith((i - 1).ToString()))
                        {
                            sprites[i - 1] = s;
                            break;
                        }
                    }
                }
            }
            return sprites;
        }

        private static CharacterData CreateOrUpdateCharacterData(string charName, string title, int maxHp, int atk, int def, Color theme, string spriteFile, string frameFile)
        {
            string path = $"Assets/_Project/Scripts/Models/{charName}Data.asset";
            CharacterData data = AssetDatabase.LoadAssetAtPath<CharacterData>(path);
            if (data == null)
            {
                data = ScriptableObject.CreateInstance<CharacterData>();
                AssetDatabase.CreateAsset(data, path);
            }

            data.characterId = charName.ToLower();
            data.characterName = charName;
            data.title = title;
            data.maxHp = maxHp;
            data.attackStat = atk;
            data.defenseStat = def;
            data.themeColor = theme;
            data.characterSprite = GetSpriteAtPath(spriteFile);
            data.cardFrameSprite = GetSpriteAtPath(frameFile);

            EditorUtility.SetDirty(data);
            AssetDatabase.SaveAssets();
            return data;
        }


        private static DiceItemUI CreateDicePrefab(Sprite[] diceSprites)
        {
            string prefabPath = "Assets/_Project/Prefabs/Dice/DiceItemUI.prefab";

            GameObject root = new GameObject("DiceItemUI", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button), typeof(LayoutElement));
            RectTransform rootRect = root.GetComponent<RectTransform>();
            rootRect.sizeDelta = new Vector2(85, 85);

            LayoutElement le = root.GetComponent<LayoutElement>();
            le.minWidth = 85;
            le.minHeight = 85;
            le.preferredWidth = 85;
            le.preferredHeight = 85;

            Image rootBg = root.GetComponent<Image>();
            rootBg.color = new Color(0.12f, 0.14f, 0.18f, 0.95f);

            // Highlight border
            GameObject borderObj = new GameObject("HighlightBorder", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            borderObj.transform.SetParent(root.transform, false);
            RectTransform borderRect = borderObj.GetComponent<RectTransform>();
            borderRect.anchorMin = Vector2.zero;
            borderRect.anchorMax = Vector2.one;
            borderRect.offsetMin = new Vector2(-4, -4);
            borderRect.offsetMax = new Vector2(4, 4);
            Image borderImage = borderObj.GetComponent<Image>();
            borderImage.color = new Color(0.3f, 0.35f, 0.45f, 0.6f);

            // Dice face image
            GameObject diceFaceObj = new GameObject("DiceFace", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            diceFaceObj.transform.SetParent(root.transform, false);
            RectTransform diceFaceRect = diceFaceObj.GetComponent<RectTransform>();
            diceFaceRect.anchorMin = Vector2.zero;
            diceFaceRect.anchorMax = Vector2.one;
            diceFaceRect.offsetMin = new Vector2(6, 6);
            diceFaceRect.offsetMax = new Vector2(-6, -6);
            Image diceFaceImg = diceFaceObj.GetComponent<Image>();
            diceFaceImg.preserveAspect = true;
            if (diceSprites != null && diceSprites.Length > 0 && diceSprites[0] != null)
            {
                diceFaceImg.sprite = diceSprites[0];
            }

            // Selection badge / checkmark overlay
            GameObject badgeObj = new GameObject("SelectionBadge", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            badgeObj.transform.SetParent(root.transform, false);
            RectTransform badgeRect = badgeObj.GetComponent<RectTransform>();
            badgeRect.anchorMin = new Vector2(1, 1);
            badgeRect.anchorMax = new Vector2(1, 1);
            badgeRect.pivot = new Vector2(1, 1);
            badgeRect.sizeDelta = new Vector2(26, 26);
            badgeRect.anchoredPosition = new Vector2(4, 4);
            Image badgeImg = badgeObj.GetComponent<Image>();
            badgeImg.color = new Color(1f, 0.82f, 0f, 1f); // Gold star/check indicator
            badgeObj.SetActive(false);

            // Value text fallback
            GameObject textObj = new GameObject("ValueText", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            textObj.transform.SetParent(root.transform, false);
            RectTransform textRect = textObj.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;
            TextMeshProUGUI valText = textObj.GetComponent<TextMeshProUGUI>();
            valText.font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/_Project/Fonts/Barlow-Medium SDF.asset");
            valText.fontSize = 32;
            valText.fontStyle = FontStyles.Bold;
            valText.alignment = TextAlignmentOptions.Center;
            valText.color = Color.white;
            valText.text = "1";
            valText.enabled = false;

            // Script binding
            DiceItemUI diceItem = root.AddComponent<DiceItemUI>();

            var serialized = new SerializedObject(diceItem);
            serialized.FindProperty("diceImage").objectReferenceValue = diceFaceImg;
            serialized.FindProperty("highlightBorder").objectReferenceValue = borderImage;
            serialized.FindProperty("selectedHighlight").objectReferenceValue = GetBooBooHoSprite("GameplayHighlights", "DiceSelected");
            serialized.FindProperty("rerollHighlight").objectReferenceValue = GetBooBooHoSprite("GameplayHighlights", "RerollTarget");
            borderImage.raycastTarget = false;
            borderObj.transform.SetAsLastSibling();
            serialized.FindProperty("selectionBadge").objectReferenceValue = badgeImg;
            serialized.FindProperty("valueText").objectReferenceValue = valText;
            serialized.FindProperty("button").objectReferenceValue = root.GetComponent<Button>();
            serialized.ApplyModifiedPropertiesWithoutUndo();

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
            GameObject.DestroyImmediate(root);

            return prefab.GetComponent<DiceItemUI>();
        }

        private static void BuildBattleScene(CharacterData karbooData, CharacterData thorbooData, Sprite[] diceSprites, DiceItemUI dicePrefab)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // 1. Camera
            GameObject cameraObj = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            Camera cam = cameraObj.GetComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 5f;
            cam.backgroundColor = new Color(0.08f, 0.09f, 0.12f);
            cam.clearFlags = CameraClearFlags.SolidColor;
            cameraObj.transform.position = new Vector3(0, 0, -10);

            // 2. Global Light 2D if URP
            try
            {
                Type light2DType = Type.GetType("UnityEngine.Rendering.Universal.Light2D, Unity.RenderPipelines.Universal.Runtime");
                if (light2DType != null)
                {
                    GameObject lightObj = new GameObject("Global Light 2D", light2DType);
                    lightObj.transform.position = Vector3.zero;
                }
            }
            catch { }

            // 3. EventSystem
            GameObject eventSystemObj = new GameObject("EventSystem", typeof(EventSystem));
            Type inputSystemModule = Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
            if (inputSystemModule != null)
            {
                eventSystemObj.AddComponent(inputSystemModule);
            }
            else
            {
                eventSystemObj.AddComponent<StandaloneInputModule>();
            }

            // 4. Canvas
            GameObject canvasObj = new GameObject("BattleCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasObj.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler scaler = canvasObj.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/_Project/Fonts/Barlow-Medium SDF.asset");

            // 4.1 Background Image
            GameObject bgObj = CreateUIElement("Background", canvasObj.transform);
            RectTransform bgRect = bgObj.GetComponent<RectTransform>();
            SetStretchFull(bgRect);
            Image bgImg = bgObj.AddComponent<Image>();
            Sprite bgSprite = GetSpriteAtPath("background.jpg");
            if (bgSprite != null)
            {
                bgImg.sprite = bgSprite;
                bgImg.color = new Color(0.85f, 0.85f, 0.85f, 1f);
            }
            else
            {
                bgImg.color = new Color(0.12f, 0.13f, 0.16f);
            }

            // Dark vignette overlay to heighten focus
            GameObject vignetteObj = CreateUIElement("VignetteOverlay", canvasObj.transform);
            SetStretchFull(vignetteObj.GetComponent<RectTransform>());
            Image vigImg = vignetteObj.AddComponent<Image>();
            vigImg.color = new Color(0.04f, 0.05f, 0.07f, 0.45f);

            // 4.2 Top Header
            GameObject headerObj = CreateUIElement("TopHeader", canvasObj.transform);
            RectTransform headerRect = headerObj.GetComponent<RectTransform>();
            headerRect.anchorMin = new Vector2(0f, 1f);
            headerRect.anchorMax = new Vector2(1f, 1f);
            headerRect.pivot = new Vector2(0.5f, 1f);
            headerRect.anchoredPosition = new Vector2(0, -20);
            headerRect.sizeDelta = new Vector2(-80, 140);

            // Title Banner
            GameObject titleObj = CreateUIElement("TitleText", headerObj.transform);
            RectTransform titleRect = titleObj.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0f, 1f);
            titleRect.anchorMax = new Vector2(1f, 1f);
            titleRect.pivot = new Vector2(0.5f, 1f);
            titleRect.anchoredPosition = new Vector2(0, 0);
            titleRect.sizeDelta = new Vector2(0, 36);
            TextMeshProUGUI titleTxt = titleObj.AddComponent<TextMeshProUGUI>();
            titleTxt.font = font;
            titleTxt.fontSize = 26;
            titleTxt.fontStyle = FontStyles.Bold;
            titleTxt.alignment = TextAlignmentOptions.Center;
            titleTxt.color = new Color(1f, 0.88f, 0.3f);
            titleTxt.text = "BOO BOO HO";

            // Round TextMeshProUGUI
            GameObject roundObj = CreateUIElement("RoundText", headerObj.transform);
            RectTransform roundRect = roundObj.GetComponent<RectTransform>();
            roundRect.anchorMin = new Vector2(0.5f, 1f);
            roundRect.anchorMax = new Vector2(0.5f, 1f);
            roundRect.pivot = new Vector2(0.5f, 1f);
            roundRect.anchoredPosition = new Vector2(0, -38);
            roundRect.sizeDelta = new Vector2(240, 28);
            TextMeshProUGUI roundTxt = roundObj.AddComponent<TextMeshProUGUI>();
            roundTxt.font = font;
            roundTxt.fontSize = 22;
            roundTxt.fontStyle = FontStyles.Bold;
            roundTxt.alignment = TextAlignmentOptions.Center;
            roundTxt.color = new Color(0.8f, 0.85f, 0.95f);
            roundTxt.text = "ROUND 1";

            // Turn Banner Box
            GameObject bannerBoxObj = CreateUIElement("TurnBannerBox", headerObj.transform);
            RectTransform bannerBoxRect = bannerBoxObj.GetComponent<RectTransform>();
            bannerBoxRect.anchorMin = new Vector2(0.5f, 1f);
            bannerBoxRect.anchorMax = new Vector2(0.5f, 1f);
            bannerBoxRect.pivot = new Vector2(0.5f, 1f);
            bannerBoxRect.anchoredPosition = new Vector2(0, -70);
            bannerBoxRect.sizeDelta = new Vector2(820, 56);
            Image bannerBg = bannerBoxObj.AddComponent<Image>();
            bannerBg.color = new Color(0.85f, 0.22f, 0.18f, 0.95f);

            // Banner Title
            GameObject bannerTitleObj = CreateUIElement("BannerText", bannerBoxObj.transform);
            RectTransform bannerTitleRect = bannerTitleObj.GetComponent<RectTransform>();
            bannerTitleRect.anchorMin = new Vector2(0f, 0.45f);
            bannerTitleRect.anchorMax = new Vector2(1f, 1f);
            bannerTitleRect.offsetMin = new Vector2(12, 0);
            bannerTitleRect.offsetMax = new Vector2(-12, -2);
            TextMeshProUGUI bannerTitleTxt = bannerTitleObj.AddComponent<TextMeshProUGUI>();
            bannerTitleTxt.font = font;
            bannerTitleTxt.fontSize = 28;
            bannerTitleTxt.fontStyle = FontStyles.Bold;
            bannerTitleTxt.alignment = TextAlignmentOptions.Center;
            bannerTitleTxt.color = Color.white;
            bannerTitleTxt.text = "PLAYER 1 (KARBOO) — SERANG!";

            // Subtitle / Instruction
            GameObject instructionObj = CreateUIElement("InstructionText", bannerBoxObj.transform);
            RectTransform instructionRect = instructionObj.GetComponent<RectTransform>();
            instructionRect.anchorMin = new Vector2(0f, 0f);
            instructionRect.anchorMax = new Vector2(1f, 0.45f);
            instructionRect.offsetMin = new Vector2(12, 2);
            instructionRect.offsetMax = new Vector2(-12, 0);
            TextMeshProUGUI instructionTxt = instructionObj.AddComponent<TextMeshProUGUI>();
            instructionTxt.font = font;
            instructionTxt.fontSize = 20;
            instructionTxt.alignment = TextAlignmentOptions.Center;
            instructionTxt.color = new Color(1f, 1f, 0.85f);
            instructionTxt.text = "Kocok dadu lalu pilih dadu tertinggi!";

            // 4.3 Left Player Card (Player 1 - Karboo)
            CardController p1Card = CreatePlayerCard("Player1_Card", canvasObj.transform,
                new Vector2(-540, -10), karbooData, font, true);

            // 4.4 Right Player Card (Player 2 - Thorboo)
            CardController p2Card = CreatePlayerCard("Player2_Card", canvasObj.transform,
                new Vector2(540, -10), thorbooData, font, false);

            // 4.5 Center Dice Tray
            GameObject diceTrayObj = CreateUIElement("DiceTray", canvasObj.transform);
            RectTransform diceTrayRect = diceTrayObj.GetComponent<RectTransform>();
            diceTrayRect.anchorMin = new Vector2(0.5f, 0.5f);
            diceTrayRect.anchorMax = new Vector2(0.5f, 0.5f);
            diceTrayRect.pivot = new Vector2(0.5f, 0.5f);
            diceTrayRect.anchoredPosition = new Vector2(0, -60);
            diceTrayRect.sizeDelta = new Vector2(760, 480);
            diceTrayRect.anchoredPosition = new Vector2(0, -45);

            Image trayBg = diceTrayObj.AddComponent<Image>();
            trayBg.color = new Color(0.10f, 0.12f, 0.16f, 0.94f);

            // Tray Title
            GameObject trayHeader = CreateUIElement("TrayTitle", diceTrayObj.transform);
            RectTransform trayHeaderRect = trayHeader.GetComponent<RectTransform>();
            trayHeaderRect.anchorMin = new Vector2(0f, 1f);
            trayHeaderRect.anchorMax = new Vector2(1f, 1f);
            trayHeaderRect.pivot = new Vector2(0.5f, 1f);
            trayHeaderRect.anchoredPosition = new Vector2(0, -8);
            trayHeaderRect.sizeDelta = new Vector2(0, 24);
            TextMeshProUGUI trayHeaderTxt = trayHeader.AddComponent<TextMeshProUGUI>();
            trayHeaderTxt.font = font;
            trayHeaderTxt.fontSize = 21;
            trayHeaderTxt.fontStyle = FontStyles.Bold;
            trayHeaderTxt.alignment = TextAlignmentOptions.Center;
            trayHeaderTxt.color = new Color(0.65f, 0.72f, 0.85f);
            trayHeaderTxt.text = "PILIH 3 DADU";

            // 1. Upper Zone: Selected Area (Dadu Terpilih)
            GameObject selectedBox = CreateUIElement("SelectedAreaBox", diceTrayObj.transform);
            RectTransform selectedBoxRect = selectedBox.GetComponent<RectTransform>();
            selectedBoxRect.anchorMin = new Vector2(0.02f, 0.54f);
            selectedBoxRect.anchorMax = new Vector2(0.98f, 0.94f);
            selectedBoxRect.offsetMin = Vector2.zero;
            selectedBoxRect.offsetMax = Vector2.zero;
            Image selBoxBg = selectedBox.AddComponent<Image>();
            selBoxBg.color = new Color(0.13f, 0.15f, 0.22f, 0.9f);

            GameObject selBorder = CreateUIElement("Border", selectedBox.transform);
            SetStretchFull(selBorder.GetComponent<RectTransform>());
            Image selBorderImg = selBorder.AddComponent<Image>();
            selBorderImg.color = new Color(0.95f, 0.75f, 0.2f, 0.35f);

            GameObject selHeader = CreateUIElement("Label", selectedBox.transform);
            RectTransform selHeaderRect = selHeader.GetComponent<RectTransform>();
            selHeaderRect.anchorMin = new Vector2(0f, 1f);
            selHeaderRect.anchorMax = new Vector2(1f, 1f);
            selHeaderRect.pivot = new Vector2(0.5f, 1f);
            selHeaderRect.anchoredPosition = new Vector2(0, -4);
            selHeaderRect.sizeDelta = new Vector2(0, 20);
            TextMeshProUGUI selHeaderTxt = selHeader.AddComponent<TextMeshProUGUI>();
            selHeaderTxt.font = font;
            selHeaderTxt.fontSize = 13;
            selHeaderTxt.fontStyle = FontStyles.Bold;
            selHeaderTxt.alignment = TextAlignmentOptions.Center;
            selHeaderTxt.color = new Color(1f, 0.82f, 0.2f);
            selHeaderTxt.text = "★ DADU TERPILIH (KLIK DADU UNTUK BATALKAN) ★";

            GameObject selectedContainerObj = CreateUIElement("SelectedDiceContainer", selectedBox.transform);
            RectTransform selectedContainerRect = selectedContainerObj.GetComponent<RectTransform>();
            selectedContainerRect.anchorMin = Vector2.zero;
            selectedContainerRect.anchorMax = new Vector2(1f, 0.85f);
            selectedContainerRect.offsetMin = new Vector2(10, 4);
            selectedContainerRect.offsetMax = new Vector2(-10, -4);

            HorizontalLayoutGroup selHlg = selectedContainerObj.AddComponent<HorizontalLayoutGroup>();
            selHlg.spacing = 14;
            selHlg.childAlignment = TextAnchor.MiddleCenter;
            selHlg.childControlWidth = false;
            selHlg.childControlHeight = false;
            selHlg.childForceExpandWidth = false;
            selHlg.childForceExpandHeight = false;

            // 2. Lower Zone: Rolled Dice Pool (Kolam Dadu Hasil Roll)
            GameObject rolledBox = CreateUIElement("RolledPoolBox", diceTrayObj.transform);
            RectTransform rolledBoxRect = rolledBox.GetComponent<RectTransform>();
            rolledBoxRect.anchorMin = new Vector2(0.02f, 0.17f);
            rolledBoxRect.anchorMax = new Vector2(0.98f, 0.52f);
            rolledBoxRect.offsetMin = Vector2.zero;
            rolledBoxRect.offsetMax = Vector2.zero;
            Image rolledBoxBg = rolledBox.AddComponent<Image>();
            rolledBoxBg.color = new Color(0.08f, 0.10f, 0.14f, 0.9f);

            GameObject rolledBorder = CreateUIElement("Border", rolledBox.transform);
            SetStretchFull(rolledBorder.GetComponent<RectTransform>());
            Image rolledBorderImg = rolledBorder.AddComponent<Image>();
            rolledBorderImg.color = new Color(0.3f, 0.4f, 0.55f, 0.35f);

            GameObject rolledHeader = CreateUIElement("Label", rolledBox.transform);
            RectTransform rolledHeaderRect = rolledHeader.GetComponent<RectTransform>();
            rolledHeaderRect.anchorMin = new Vector2(0f, 1f);
            rolledHeaderRect.anchorMax = new Vector2(1f, 1f);
            rolledHeaderRect.pivot = new Vector2(0.5f, 1f);
            rolledHeaderRect.anchoredPosition = new Vector2(0, -4);
            rolledHeaderRect.sizeDelta = new Vector2(0, 20);
            TextMeshProUGUI rolledHeaderTxt = rolledHeader.AddComponent<TextMeshProUGUI>();
            rolledHeaderTxt.font = font;
            rolledHeaderTxt.fontSize = 13;
            rolledHeaderTxt.fontStyle = FontStyles.Bold;
            rolledHeaderTxt.alignment = TextAlignmentOptions.Center;
            rolledHeaderTxt.color = new Color(0.7f, 0.8f, 0.95f);
            rolledHeaderTxt.text = "▼ KOLAM DADU HASIL ROLL (KLIK DADU UNTUK MEMILIH) ▼";

            GameObject rolledContainerObj = CreateUIElement("RolledDiceContainer", rolledBox.transform);
            RectTransform rolledContainerRect = rolledContainerObj.GetComponent<RectTransform>();
            rolledContainerRect.anchorMin = Vector2.zero;
            rolledContainerRect.anchorMax = new Vector2(1f, 0.85f);
            rolledContainerRect.offsetMin = new Vector2(10, 4);
            rolledContainerRect.offsetMax = new Vector2(-10, -4);

            HorizontalLayoutGroup rollHlg = rolledContainerObj.AddComponent<HorizontalLayoutGroup>();
            rollHlg.spacing = 14;
            rollHlg.childAlignment = TextAnchor.MiddleCenter;
            rollHlg.childControlWidth = false;
            rollHlg.childControlHeight = false;
            rollHlg.childForceExpandWidth = false;
            rollHlg.childForceExpandHeight = false;

            // Quota Status TextMeshProUGUI
            GameObject quotaStatusObj = CreateUIElement("QuotaStatusText", diceTrayObj.transform);
            RectTransform quotaRect = quotaStatusObj.GetComponent<RectTransform>();
            quotaRect.anchorMin = new Vector2(0f, -0.12f);
            quotaRect.anchorMax = new Vector2(1f, 0f);
            quotaRect.offsetMin = new Vector2(20, 0);
            quotaRect.offsetMax = new Vector2(-20, 0);
            TextMeshProUGUI quotaTxt = quotaStatusObj.AddComponent<TextMeshProUGUI>();
            quotaTxt.raycastTarget = false;
            quotaTxt.font = font;
            quotaTxt.fontSize = 24;
            quotaTxt.fontStyle = FontStyles.Bold;
            quotaTxt.alignment = TextAlignmentOptions.Center;
            quotaTxt.color = Color.white;
            quotaTxt.text = "Pilihan: 0 / 3 Dadu  |  Total Serangan: 0";

            // Buttons row
            GameObject buttonsRow = CreateUIElement("ButtonsRow", diceTrayObj.transform);
            RectTransform buttonsRowRect = buttonsRow.GetComponent<RectTransform>();
            buttonsRowRect.anchorMin = new Vector2(0f, 0f);
            buttonsRowRect.anchorMax = new Vector2(1f, 0.22f);
            buttonsRowRect.offsetMin = new Vector2(40, 12);
            buttonsRowRect.offsetMax = new Vector2(-40, -10);

            // Roll Button
            Button rollBtn = CreateStyledButton("RollButton", buttonsRow.transform, new Vector2(0, 0),
                new Vector2(300, 52), new Color(0.95f, 0.45f, 0.1f), "KOCOK DADU", font);

            // Confirm Button
            Button confirmBtn = CreateStyledButton("ConfirmButton", buttonsRow.transform, new Vector2(0, 0),
                new Vector2(340, 52), new Color(0.18f, 0.72f, 0.32f), "KONFIRMASI", font);
            confirmBtn.gameObject.SetActive(false);

            // Warning Toast TextMeshProUGUI
            GameObject toastObj = CreateUIElement("WarningToast", diceTrayObj.transform);
            RectTransform toastRect = toastObj.GetComponent<RectTransform>();
            toastRect.anchorMin = new Vector2(0.5f, 0.5f);
            toastRect.anchorMax = new Vector2(0.5f, 0.5f);
            toastRect.pivot = new Vector2(0.5f, 0.5f);
            toastRect.anchoredPosition = new Vector2(0, 80);
            toastRect.sizeDelta = new Vector2(420, 40);
            Image toastBg = toastObj.AddComponent<Image>();
            toastBg.color = new Color(0.85f, 0.1f, 0.1f, 0.95f);
            GameObject toastTxtObj = CreateUIElement("Text", toastObj.transform);
            SetStretchFull(toastTxtObj.GetComponent<RectTransform>());
            TextMeshProUGUI toastTxt = toastTxtObj.AddComponent<TextMeshProUGUI>();
            toastTxt.font = font;
            toastTxt.fontSize = 16;
            toastTxt.fontStyle = FontStyles.Bold;
            toastTxt.alignment = TextAlignmentOptions.Center;
            toastTxt.color = Color.white;
            toastTxt.text = "Maksimal memilih dadu tercapai!";
            toastObj.SetActive(false);

            // 4.6 Combat Resolution Banner
            GameObject combatBannerObj = CreateUIElement("CombatResolutionBanner", canvasObj.transform);
            RectTransform combatRect = combatBannerObj.GetComponent<RectTransform>();
            combatRect.anchorMin = new Vector2(0.5f, 0.5f);
            combatRect.anchorMax = new Vector2(0.5f, 0.5f);
            combatRect.pivot = new Vector2(0.5f, 0.5f);
            combatRect.anchoredPosition = new Vector2(0, 40);
            combatRect.sizeDelta = new Vector2(760, 220);

            Image combatBg = combatBannerObj.AddComponent<Image>();
            combatBg.color = new Color(0.06f, 0.08f, 0.12f, 0.97f);

            // Border
            GameObject combatBorder = CreateUIElement("Border", combatBannerObj.transform);
            SetStretchFull(combatBorder.GetComponent<RectTransform>());
            Image cBorderImg = combatBorder.AddComponent<Image>();
            cBorderImg.color = new Color(1f, 0.85f, 0.2f, 0.9f);

            // Inner content
            GameObject cContent = CreateUIElement("Content", combatBannerObj.transform);
            RectTransform cContentRect = cContent.GetComponent<RectTransform>();
            SetStretchFull(cContentRect);
            cContentRect.offsetMin = new Vector2(6, 6);
            cContentRect.offsetMax = new Vector2(-6, -6);
            Image cContentBg = cContent.AddComponent<Image>();
            cContentBg.color = new Color(0.12f, 0.14f, 0.2f, 1f);

            // Attack text
            GameObject atkTxtObj = CreateUIElement("AtkScoreText", cContent.transform);
            RectTransform atkTxtRect = atkTxtObj.GetComponent<RectTransform>();
            atkTxtRect.anchorMin = new Vector2(0.05f, 0.52f);
            atkTxtRect.anchorMax = new Vector2(0.42f, 0.92f);
            atkTxtRect.offsetMin = Vector2.zero;
            atkTxtRect.offsetMax = Vector2.zero;
            TextMeshProUGUI cAtkTxt = atkTxtObj.AddComponent<TextMeshProUGUI>();
            cAtkTxt.font = font;
            cAtkTxt.fontSize = 24;
            cAtkTxt.fontStyle = FontStyles.Bold;
            cAtkTxt.alignment = TextAlignmentOptions.Center;
            cAtkTxt.color = Color.white;
            cAtkTxt.text = "PLAYER 1\n12 ATK";

            // "VS" badge
            GameObject vsObj = CreateUIElement("VsText", cContent.transform);
            RectTransform vsRect = vsObj.GetComponent<RectTransform>();
            vsRect.anchorMin = new Vector2(0.44f, 0.52f);
            vsRect.anchorMax = new Vector2(0.56f, 0.92f);
            vsRect.offsetMin = Vector2.zero;
            vsRect.offsetMax = Vector2.zero;
            TextMeshProUGUI vsTxt = vsObj.AddComponent<TextMeshProUGUI>();
            vsTxt.font = font;
            vsTxt.fontSize = 28;
            vsTxt.fontStyle = FontStyles.Bold | FontStyles.Italic;
            vsTxt.alignment = TextAlignmentOptions.Center;
            vsTxt.color = new Color(1f, 0.85f, 0.2f);
            vsTxt.text = "VS";

            // Def text
            GameObject defTxtObj = CreateUIElement("DefScoreText", cContent.transform);
            RectTransform defTxtRect = defTxtObj.GetComponent<RectTransform>();
            defTxtRect.anchorMin = new Vector2(0.58f, 0.52f);
            defTxtRect.anchorMax = new Vector2(0.95f, 0.92f);
            defTxtRect.offsetMin = Vector2.zero;
            defTxtRect.offsetMax = Vector2.zero;
            TextMeshProUGUI cDefTxt = defTxtObj.AddComponent<TextMeshProUGUI>();
            cDefTxt.font = font;
            cDefTxt.fontSize = 24;
            cDefTxt.fontStyle = FontStyles.Bold;
            cDefTxt.alignment = TextAlignmentOptions.Center;
            cDefTxt.color = Color.white;
            cDefTxt.text = "PLAYER 2\n5 DEF";

            // Formula text
            GameObject formulaObj = CreateUIElement("FormulaText", cContent.transform);
            RectTransform formulaRect = formulaObj.GetComponent<RectTransform>();
            formulaRect.anchorMin = new Vector2(0.1f, 0.28f);
            formulaRect.anchorMax = new Vector2(0.9f, 0.50f);
            formulaRect.offsetMin = Vector2.zero;
            formulaRect.offsetMax = Vector2.zero;
            TextMeshProUGUI formulaTxt = formulaObj.AddComponent<TextMeshProUGUI>();
            formulaTxt.font = font;
            formulaTxt.fontSize = 18;
            formulaTxt.alignment = TextAlignmentOptions.Center;
            formulaTxt.color = new Color(0.8f, 0.85f, 0.9f);
            formulaTxt.text = "12 Serangan - 5 Pertahanan";

            // Result TextMeshProUGUI
            GameObject resultObj = CreateUIElement("ResultText", cContent.transform);
            RectTransform resultRect = resultObj.GetComponent<RectTransform>();
            resultRect.anchorMin = new Vector2(0.05f, 0.05f);
            resultRect.anchorMax = new Vector2(0.95f, 0.32f);
            resultRect.offsetMin = Vector2.zero;
            resultRect.offsetMax = Vector2.zero;
            TextMeshProUGUI resultTxt = resultObj.AddComponent<TextMeshProUGUI>();
            resultTxt.font = font;
            resultTxt.fontSize = 30;
            resultTxt.fontStyle = FontStyles.Bold;
            resultTxt.alignment = TextAlignmentOptions.Center;
            resultTxt.color = new Color(1f, 0.25f, 0.25f);
            resultTxt.text = "7 DAMAGE!";

            combatBannerObj.SetActive(false);

            // 4.7 Game Over Modal
            GameObject gameOverObj = CreateUIElement("GameOverModal", canvasObj.transform);
            SetStretchFull(gameOverObj.GetComponent<RectTransform>());
            Image goOverlay = gameOverObj.AddComponent<Image>();
            goOverlay.color = new Color(0.02f, 0.03f, 0.05f, 0.88f);

            GameObject goBox = CreateUIElement("GameOverBox", gameOverObj.transform);
            RectTransform goBoxRect = goBox.GetComponent<RectTransform>();
            goBoxRect.anchorMin = new Vector2(0.5f, 0.5f);
            goBoxRect.anchorMax = new Vector2(0.5f, 0.5f);
            goBoxRect.pivot = new Vector2(0.5f, 0.5f);
            goBoxRect.sizeDelta = new Vector2(580, 520);
            Image goBoxBg = goBox.AddComponent<Image>();
            goBoxBg.color = new Color(0.12f, 0.14f, 0.19f, 0.98f);

            // Title
            GameObject goTitle = CreateUIElement("Title", goBox.transform);
            RectTransform goTitleRect = goTitle.GetComponent<RectTransform>();
            goTitleRect.anchorMin = new Vector2(0f, 0.82f);
            goTitleRect.anchorMax = new Vector2(1f, 0.98f);
            goTitleRect.offsetMin = Vector2.zero;
            goTitleRect.offsetMax = Vector2.zero;
            TextMeshProUGUI goTitleTxt = goTitle.AddComponent<TextMeshProUGUI>();
            goTitleTxt.font = font;
            goTitleTxt.fontSize = 32;
            goTitleTxt.fontStyle = FontStyles.Bold;
            goTitleTxt.alignment = TextAlignmentOptions.Center;
            goTitleTxt.color = new Color(1f, 0.85f, 0.2f);
            goTitleTxt.text = "KO! PERTARUNGAN SELESAI";

            // Winner portrait
            GameObject goPortrait = CreateUIElement("WinnerPortrait", goBox.transform);
            RectTransform goPortraitRect = goPortrait.GetComponent<RectTransform>();
            goPortraitRect.anchorMin = new Vector2(0.5f, 0.5f);
            goPortraitRect.anchorMax = new Vector2(0.5f, 0.5f);
            goPortraitRect.pivot = new Vector2(0.5f, 0.5f);
            goPortraitRect.anchoredPosition = new Vector2(0, 30);
            goPortraitRect.sizeDelta = new Vector2(220, 220);
            Image goPortraitImg = goPortrait.AddComponent<Image>();
            goPortraitImg.preserveAspect = true;

            // Winner Name
            GameObject goWinner = CreateUIElement("WinnerText", goBox.transform);
            RectTransform goWinnerRect = goWinner.GetComponent<RectTransform>();
            goWinnerRect.anchorMin = new Vector2(0f, 0.18f);
            goWinnerRect.anchorMax = new Vector2(1f, 0.32f);
            goWinnerRect.offsetMin = Vector2.zero;
            goWinnerRect.offsetMax = Vector2.zero;
            TextMeshProUGUI goWinnerTxt = goWinner.AddComponent<TextMeshProUGUI>();
            goWinnerTxt.font = font;
            goWinnerTxt.fontSize = 24;
            goWinnerTxt.fontStyle = FontStyles.Bold;
            goWinnerTxt.alignment = TextAlignmentOptions.Center;
            goWinnerTxt.color = Color.white;
            goWinnerTxt.text = "PLAYER 1 (KARBOO) MENANG!";

            // Play Again Button
            Button playAgainBtn = CreateStyledButton("PlayAgainButton", goBox.transform, new Vector2(0, -200),
                new Vector2(280, 56), new Color(0.2f, 0.75f, 0.35f), "MAIN LAGI", font);

            gameOverObj.SetActive(false);

            // 5. Systems Container
            GameObject systemsObj = new GameObject("Systems");

            TurnManager turnMgr = systemsObj.AddComponent<TurnManager>();
            SoundManager soundMgr = systemsObj.AddComponent<SoundManager>();
            DiceController diceCtrl = systemsObj.AddComponent<DiceController>();
            UIManager uiMgr = systemsObj.AddComponent<UIManager>();
            GameManager gameMgr = systemsObj.AddComponent<GameManager>();

            // Wire DiceController
            var serDice = new SerializedObject(diceCtrl);
            serDice.FindProperty("dicePrefab").objectReferenceValue = AssetDatabase.LoadAssetAtPath<DiceItemUI>("Assets/_Project/Prefabs/Dice/DiceItemUI.prefab");
            serDice.FindProperty("rolledDiceContainer").objectReferenceValue = rolledContainerObj.transform;
            serDice.FindProperty("selectedDiceContainer").objectReferenceValue = selectedContainerObj.transform;
            SerializedProperty diceArrayProp = serDice.FindProperty("diceSprites");
            diceArrayProp.arraySize = 6;
            for (int i = 0; i < 6; i++)
            {
                diceArrayProp.GetArrayElementAtIndex(i).objectReferenceValue = diceSprites[i];
            }
            serDice.ApplyModifiedPropertiesWithoutUndo();

            // Wire UIManager
            var serUi = new SerializedObject(uiMgr);
            serUi.FindProperty("player1Card").objectReferenceValue = p1Card;
            serUi.FindProperty("player2Card").objectReferenceValue = p2Card;
            serUi.FindProperty("roundText").objectReferenceValue = roundTxt;
            serUi.FindProperty("turnBannerText").objectReferenceValue = bannerTitleTxt;
            serUi.FindProperty("instructionText").objectReferenceValue = instructionTxt;
            serUi.FindProperty("turnBannerBg").objectReferenceValue = bannerBg;
            serUi.FindProperty("rollButton").objectReferenceValue = rollBtn;
            serUi.FindProperty("rollButtonText").objectReferenceValue = rollBtn.GetComponentInChildren<TextMeshProUGUI>();
            serUi.FindProperty("confirmButton").objectReferenceValue = confirmBtn;
            serUi.FindProperty("confirmButtonText").objectReferenceValue = confirmBtn.GetComponentInChildren<TextMeshProUGUI>();
            serUi.FindProperty("quotaStatusText").objectReferenceValue = quotaTxt;
            serUi.FindProperty("warningToastText").objectReferenceValue = toastTxt;

            serUi.FindProperty("combatBannerRoot").objectReferenceValue = combatBannerObj;
            serUi.FindProperty("combatAtkText").objectReferenceValue = cAtkTxt;
            serUi.FindProperty("combatDefText").objectReferenceValue = cDefTxt;
            serUi.FindProperty("combatFormulaText").objectReferenceValue = formulaTxt;
            serUi.FindProperty("combatResultText").objectReferenceValue = resultTxt;

            serUi.FindProperty("gameOverRoot").objectReferenceValue = gameOverObj;
            serUi.FindProperty("gameOverTitleText").objectReferenceValue = goTitleTxt;
            serUi.FindProperty("gameOverWinnerText").objectReferenceValue = goWinnerTxt;
            serUi.FindProperty("winnerPortrait").objectReferenceValue = goPortraitImg;
            serUi.FindProperty("rematchButton").objectReferenceValue = playAgainBtn;
            WireBooBooHo(serUi, canvasObj.transform, gameOverObj, playAgainBtn, diceSprites, soundMgr);
            serUi.ApplyModifiedPropertiesWithoutUndo();

            // Wire GameManager
            var serGame = new SerializedObject(gameMgr);
            serGame.FindProperty("karbooData").objectReferenceValue = AssetDatabase.LoadAssetAtPath<CharacterData>("Assets/_Project/Scripts/Models/KarbooData.asset");
            serGame.FindProperty("thorbooData").objectReferenceValue = AssetDatabase.LoadAssetAtPath<CharacterData>("Assets/_Project/Scripts/Models/ThorbooData.asset");
            serGame.FindProperty("anubooData").objectReferenceValue = AssetDatabase.LoadAssetAtPath<CharacterData>("Assets/_Project/Scripts/Models/AnubooData.asset");
            serGame.FindProperty("turnManager").objectReferenceValue = turnMgr;
            serGame.FindProperty("uiManager").objectReferenceValue = uiMgr;
            serGame.FindProperty("diceController").objectReferenceValue = diceCtrl;
            serGame.ApplyModifiedPropertiesWithoutUndo();

            // Save Scene
            string scenePath = "Assets/_Project/Scenes/BattleScene.unity";
            EditorSceneManager.SaveScene(scene, scenePath);

            // Add to Build Settings
            var scenes = EditorBuildSettings.scenes;
            bool found = false;
            foreach (var s in scenes)
            {
                if (s.path == scenePath)
                {
                    found = true;
                    s.enabled = true;
                    break;
                }
            }
            if (!found)
            {
                var newScenes = new EditorBuildSettingsScene[scenes.Length + 1];
                newScenes[0] = new EditorBuildSettingsScene(scenePath, true);
                for (int i = 0; i < scenes.Length; i++)
                {
                    newScenes[i + 1] = scenes[i];
                }
                EditorBuildSettings.scenes = newScenes;
            }

            Debug.Log($"[UrbanClash] BattleScene created and saved to {scenePath}!");
        }

        private static CardController CreatePlayerCard(string cardName, Transform parent, Vector2 anchoredPos, CharacterData data, TMP_FontAsset font, bool isPlayer1)
        {
            GameObject cardObj = CreateUIElement(cardName, parent);
            RectTransform cardRect = cardObj.GetComponent<RectTransform>();
            cardRect.anchorMin = new Vector2(0.5f, 0.5f);
            cardRect.anchorMax = new Vector2(0.5f, 0.5f);
            cardRect.pivot = new Vector2(0.5f, 0.5f);
            cardRect.anchoredPosition = anchoredPos;
            cardRect.sizeDelta = new Vector2(340, 520);

            // Highlight border
            GameObject highlightObj = CreateUIElement("TurnHighlight", cardObj.transform);
            SetStretchFull(highlightObj.GetComponent<RectTransform>());
            highlightObj.GetComponent<RectTransform>().offsetMin = new Vector2(-6, -6);
            highlightObj.GetComponent<RectTransform>().offsetMax = new Vector2(6, 6);
            Image hlImg = highlightObj.AddComponent<Image>();
            hlImg.color = new Color(1f, 0.85f, 0.15f, 0.95f);
            highlightObj.SetActive(false);

            // Card Frame background
            GameObject frameObj = CreateUIElement("CardFrame", cardObj.transform);
            SetStretchFull(frameObj.GetComponent<RectTransform>());
            Image frameImg = frameObj.AddComponent<Image>();
            Sprite frameSprite = GetSpriteAtPath("Card.png");
            if (frameSprite != null)
            {
                frameImg.sprite = frameSprite;
                frameImg.type = Image.Type.Simple;
            }
            else
            {
                frameImg.color = new Color(0.15f, 0.17f, 0.22f);
            }

            // Role Badge (Top-left or Top-right)
            GameObject badgeObj = CreateUIElement("RoleBadge", cardObj.transform);
            RectTransform badgeRect = badgeObj.GetComponent<RectTransform>();
            badgeRect.anchorMin = new Vector2(0.5f, 1f);
            badgeRect.anchorMax = new Vector2(0.5f, 1f);
            badgeRect.pivot = new Vector2(0.5f, 1f);
            badgeRect.anchoredPosition = new Vector2(0, 18);
            badgeRect.sizeDelta = new Vector2(170, 36);
            Image badgeImg = badgeObj.AddComponent<Image>();
            badgeImg.color = new Color(0.9f, 0.25f, 0.15f, 0.95f);

            GameObject badgeTxtObj = CreateUIElement("Text", badgeObj.transform);
            SetStretchFull(badgeTxtObj.GetComponent<RectTransform>());
            TextMeshProUGUI badgeTxt = badgeTxtObj.AddComponent<TextMeshProUGUI>();
            badgeTxt.font = font;
            badgeTxt.fontSize = 18;
            badgeTxt.fontStyle = FontStyles.Bold;
            badgeTxt.alignment = TextAlignmentOptions.Center;
            badgeTxt.color = Color.white;
            badgeTxt.text = "PENYERANG";

            // Player Label (e.g. "PLAYER 1")
            GameObject pLabelObj = CreateUIElement("PlayerLabel", cardObj.transform);
            RectTransform pLabelRect = pLabelObj.GetComponent<RectTransform>();
            pLabelRect.anchorMin = new Vector2(0f, 1f);
            pLabelRect.anchorMax = new Vector2(1f, 1f);
            pLabelRect.pivot = new Vector2(0.5f, 1f);
            pLabelRect.anchoredPosition = new Vector2(0, -18);
            pLabelRect.sizeDelta = new Vector2(0, 24);
            TextMeshProUGUI pLabelTxt = pLabelObj.AddComponent<TextMeshProUGUI>();
            pLabelTxt.font = font;
            pLabelTxt.fontSize = 19;
            pLabelTxt.fontStyle = FontStyles.Bold;
            pLabelTxt.alignment = TextAlignmentOptions.Center;
            pLabelTxt.color = new Color(0.7f, 0.75f, 0.85f);
            pLabelTxt.text = isPlayer1 ? "PLAYER 1" : "PLAYER 2";

            // Character Portrait
            GameObject portraitObj = CreateUIElement("Portrait", cardObj.transform);
            RectTransform portraitRect = portraitObj.GetComponent<RectTransform>();
            portraitRect.anchorMin = new Vector2(0.5f, 0.5f);
            portraitRect.anchorMax = new Vector2(0.5f, 0.5f);
            portraitRect.pivot = new Vector2(0.5f, 0.5f);
            portraitRect.anchoredPosition = new Vector2(0, 45);
            portraitRect.sizeDelta = new Vector2(230, 230);
            Image portraitImg = portraitObj.AddComponent<Image>();
            portraitImg.preserveAspect = true;
            if (data != null && data.characterSprite != null)
            {
                portraitImg.sprite = data.characterSprite;
            }

            // Character name
            GameObject nameObj = CreateUIElement("CharacterName", cardObj.transform);
            RectTransform nameRect = nameObj.GetComponent<RectTransform>();
            nameRect.anchorMin = new Vector2(0f, 0.5f);
            nameRect.anchorMax = new Vector2(1f, 0.5f);
            nameRect.pivot = new Vector2(0.5f, 0.5f);
            nameRect.anchoredPosition = new Vector2(0, -85);
            nameRect.sizeDelta = new Vector2(0, 32);
            TextMeshProUGUI nameTxt = nameObj.AddComponent<TextMeshProUGUI>();
            nameTxt.font = font;
            nameTxt.fontSize = 29;
            nameTxt.fontStyle = FontStyles.Bold;
            nameTxt.alignment = TextAlignmentOptions.Center;
            nameTxt.color = Color.white;
            nameTxt.text = data != null ? data.characterName.ToUpper() : "CHAMPION";

            // Character title
            GameObject titleObj = CreateUIElement("CharacterTitle", cardObj.transform);
            RectTransform titleRect = titleObj.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0f, 0.5f);
            titleRect.anchorMax = new Vector2(1f, 0.5f);
            titleRect.pivot = new Vector2(0.5f, 0.5f);
            titleRect.anchoredPosition = new Vector2(0, -112);
            titleRect.sizeDelta = new Vector2(0, 20);
            TextMeshProUGUI titleTxt = titleObj.AddComponent<TextMeshProUGUI>();
            titleTxt.font = font;
            titleTxt.fontSize = 13;
            titleTxt.fontStyle = FontStyles.Italic;
            titleTxt.alignment = TextAlignmentOptions.Center;
            titleTxt.color = new Color(0.75f, 0.8f, 0.9f);
            titleTxt.text = data != null ? data.title : "Fighter";

            // HP Row
            GameObject hpRow = CreateUIElement("HpRow", cardObj.transform);
            RectTransform hpRowRect = hpRow.GetComponent<RectTransform>();
            hpRowRect.anchorMin = new Vector2(0.08f, 0f);
            hpRowRect.anchorMax = new Vector2(0.92f, 0f);
            hpRowRect.pivot = new Vector2(0.5f, 0f);
            hpRowRect.anchoredPosition = new Vector2(0, 68);
            hpRowRect.sizeDelta = new Vector2(0, 34);

            // HP Icon
            GameObject hpIconObj = CreateUIElement("HpIcon", hpRow.transform);
            RectTransform hpIconRect = hpIconObj.GetComponent<RectTransform>();
            hpIconRect.anchorMin = new Vector2(0f, 0.5f);
            hpIconRect.anchorMax = new Vector2(0f, 0.5f);
            hpIconRect.pivot = new Vector2(0f, 0.5f);
            hpIconRect.sizeDelta = new Vector2(30, 30);
            Image hpIconImg = hpIconObj.AddComponent<Image>();
            hpIconImg.sprite = GetSpriteAtPath("HP.png");
            hpIconImg.preserveAspect = true;

            // HP Bar Background
            GameObject hpBarBg = CreateUIElement("HpBarBg", hpRow.transform);
            RectTransform hpBarBgRect = hpBarBg.GetComponent<RectTransform>();
            hpBarBgRect.anchorMin = new Vector2(0.14f, 0.2f);
            hpBarBgRect.anchorMax = new Vector2(0.68f, 0.8f);
            hpBarBgRect.offsetMin = Vector2.zero;
            hpBarBgRect.offsetMax = Vector2.zero;
            Image hpBarBgImg = hpBarBg.AddComponent<Image>();
            hpBarBgImg.color = new Color(0.1f, 0.1f, 0.14f, 1f);

            // HP Bar Fill
            GameObject hpFill = CreateUIElement("HpBarFill", hpBarBg.transform);
            RectTransform hpFillRect = hpFill.GetComponent<RectTransform>();
            SetStretchFull(hpFillRect);
            Image hpFillImg = hpFill.AddComponent<Image>();
            hpFillImg.type = Image.Type.Filled;
            hpFillImg.fillMethod = Image.FillMethod.Horizontal;
            hpFillImg.fillAmount = 1f;
            hpFillImg.color = new Color(0.2f, 0.85f, 0.35f);

            // HP text
            GameObject hpTextObj = CreateUIElement("HpText", hpRow.transform);
            RectTransform hpTextRect = hpTextObj.GetComponent<RectTransform>();
            hpTextRect.anchorMin = new Vector2(0.70f, 0f);
            hpTextRect.anchorMax = new Vector2(1f, 1f);
            hpTextRect.offsetMin = Vector2.zero;
            hpTextRect.offsetMax = Vector2.zero;
            TextMeshProUGUI hpTxt = hpTextObj.AddComponent<TextMeshProUGUI>();
            hpTxt.font = font;
            hpTxt.fontSize = 21;
            hpTxt.fontStyle = FontStyles.Bold;
            hpTxt.alignment = TextAlignmentOptions.Right;
            hpTxt.color = Color.white;
            hpTxt.text = "10 / 10";

            // Stats Row (ATK & DEF icons and numbers)
            GameObject statsRow = CreateUIElement("StatsRow", cardObj.transform);
            RectTransform statsRowRect = statsRow.GetComponent<RectTransform>();
            statsRowRect.anchorMin = new Vector2(0.08f, 0f);
            statsRowRect.anchorMax = new Vector2(0.92f, 0f);
            statsRowRect.pivot = new Vector2(0.5f, 0f);
            statsRowRect.anchoredPosition = new Vector2(0, 18);
            statsRowRect.sizeDelta = new Vector2(0, 42);

            // ATK block
            GameObject atkBlock = CreateUIElement("AtkBlock", statsRow.transform);
            RectTransform atkBlockRect = atkBlock.GetComponent<RectTransform>();
            atkBlockRect.anchorMin = new Vector2(0f, 0f);
            atkBlockRect.anchorMax = new Vector2(0.48f, 1f);
            atkBlockRect.offsetMin = Vector2.zero;
            atkBlockRect.offsetMax = Vector2.zero;
            Image atkBlockBg = atkBlock.AddComponent<Image>();
            atkBlockBg.color = new Color(0.35f, 0.12f, 0.12f, 0.8f);

            GameObject atkIconObj = CreateUIElement("AtkIcon", atkBlock.transform);
            RectTransform atkIconRect = atkIconObj.GetComponent<RectTransform>();
            atkIconRect.anchorMin = new Vector2(0.08f, 0.5f);
            atkIconRect.anchorMax = new Vector2(0.08f, 0.5f);
            atkIconRect.pivot = new Vector2(0f, 0.5f);
            atkIconRect.sizeDelta = new Vector2(30, 30);
            Image atkIconImg = atkIconObj.AddComponent<Image>();
            atkIconImg.sprite = GetSpriteAtPath("Atk.png");
            atkIconImg.preserveAspect = true;

            GameObject atkTxtObj = CreateUIElement("AtkText", atkBlock.transform);
            RectTransform atkTxtRect = atkTxtObj.GetComponent<RectTransform>();
            atkTxtRect.anchorMin = new Vector2(0.42f, 0f);
            atkTxtRect.anchorMax = new Vector2(0.95f, 1f);
            atkTxtRect.offsetMin = Vector2.zero;
            atkTxtRect.offsetMax = Vector2.zero;
            TextMeshProUGUI atkTxt = atkTxtObj.AddComponent<TextMeshProUGUI>();
            atkTxt.font = font;
            atkTxt.fontSize = 24;
            atkTxt.fontStyle = FontStyles.Bold;
            atkTxt.alignment = TextAlignmentOptions.Center;
            atkTxt.color = new Color(1f, 0.8f, 0.8f);
            atkTxt.text = data != null ? data.attackStat.ToString() : "3";

            // DEF block
            GameObject defBlock = CreateUIElement("DefBlock", statsRow.transform);
            RectTransform defBlockRect = defBlock.GetComponent<RectTransform>();
            defBlockRect.anchorMin = new Vector2(0.52f, 0f);
            defBlockRect.anchorMax = new Vector2(1f, 1f);
            defBlockRect.offsetMin = Vector2.zero;
            defBlockRect.offsetMax = Vector2.zero;
            Image defBlockBg = defBlock.AddComponent<Image>();
            defBlockBg.color = new Color(0.12f, 0.22f, 0.38f, 0.8f);

            GameObject defIconObj = CreateUIElement("DefIcon", defBlock.transform);
            RectTransform defIconRect = defIconObj.GetComponent<RectTransform>();
            defIconRect.anchorMin = new Vector2(0.08f, 0.5f);
            defIconRect.anchorMax = new Vector2(0.08f, 0.5f);
            defIconRect.pivot = new Vector2(0f, 0.5f);
            defIconRect.sizeDelta = new Vector2(30, 30);
            Image defIconImg = defIconObj.AddComponent<Image>();
            defIconImg.sprite = GetSpriteAtPath("Def.png");
            defIconImg.preserveAspect = true;

            GameObject defTxtObj = CreateUIElement("DefText", defBlock.transform);
            RectTransform defTxtRect = defTxtObj.GetComponent<RectTransform>();
            defTxtRect.anchorMin = new Vector2(0.42f, 0f);
            defTxtRect.anchorMax = new Vector2(0.95f, 1f);
            defTxtRect.offsetMin = Vector2.zero;
            defTxtRect.offsetMax = Vector2.zero;
            TextMeshProUGUI defTxt = defTxtObj.AddComponent<TextMeshProUGUI>();
            defTxt.font = font;
            defTxt.fontSize = 24;
            defTxt.fontStyle = FontStyles.Bold;
            defTxt.alignment = TextAlignmentOptions.Center;
            defTxt.color = new Color(0.8f, 0.9f, 1f);
            defTxt.text = data != null ? data.defenseStat.ToString() : "3";

            // Floating damage
            GameObject floatDmgObj = CreateUIElement("FloatingDamageText", cardObj.transform);
            RectTransform floatDmgRect = floatDmgObj.GetComponent<RectTransform>();
            floatDmgRect.anchorMin = new Vector2(0.5f, 0.5f);
            floatDmgRect.anchorMax = new Vector2(0.5f, 0.5f);
            floatDmgRect.pivot = new Vector2(0.5f, 0.5f);
            floatDmgRect.anchoredPosition = new Vector2(0, 50);
            floatDmgRect.sizeDelta = new Vector2(260, 50);
            TextMeshProUGUI floatDmgTxt = floatDmgObj.AddComponent<TextMeshProUGUI>();
            floatDmgTxt.font = font;
            floatDmgTxt.fontSize = 36;
            floatDmgTxt.fontStyle = FontStyles.Bold;
            floatDmgTxt.alignment = TextAlignmentOptions.Center;
            floatDmgTxt.color = new Color(1f, 0.2f, 0.2f);
            floatDmgTxt.text = "-5 HP!";
            floatDmgObj.SetActive(false);

            // Bind CardController script
            CardController controller = cardObj.AddComponent<CardController>();
            var serCard = new SerializedObject(controller);
            serCard.FindProperty("cardFrame").objectReferenceValue = frameImg;
            serCard.FindProperty("portrait").objectReferenceValue = portraitImg;
            serCard.FindProperty("turnHighlight").objectReferenceValue = hlImg;
            serCard.FindProperty("attackHighlight").objectReferenceValue = GetBooBooHoSprite("GameplayHighlights", "Attack");
            serCard.FindProperty("defenseHighlight").objectReferenceValue = GetBooBooHoSprite("GameplayHighlights", "Defense");
            hlImg.raycastTarget = false;
            highlightObj.transform.SetAsLastSibling();
            serCard.FindProperty("roleBadgeBg").objectReferenceValue = badgeImg;
            serCard.FindProperty("roleBadgeText").objectReferenceValue = badgeTxt;

            serCard.FindProperty("playerLabelText").objectReferenceValue = pLabelTxt;
            serCard.FindProperty("characterNameText").objectReferenceValue = nameTxt;
            serCard.FindProperty("characterTitleText").objectReferenceValue = titleTxt;

            serCard.FindProperty("hpIcon").objectReferenceValue = hpIconImg;
            serCard.FindProperty("hpText").objectReferenceValue = hpTxt;
            serCard.FindProperty("hpFillImage").objectReferenceValue = hpFillImg;

            serCard.FindProperty("atkIcon").objectReferenceValue = atkIconImg;
            serCard.FindProperty("atkText").objectReferenceValue = atkTxt;

            serCard.FindProperty("defIcon").objectReferenceValue = defIconImg;
            serCard.FindProperty("defText").objectReferenceValue = defTxt;

            serCard.FindProperty("floatingDamageText").objectReferenceValue = floatDmgTxt;
            serCard.ApplyModifiedPropertiesWithoutUndo();

            return controller;
        }

        private static Button CreateStyledButton(string name, Transform parent, Vector2 pos, Vector2 size, Color bgColor, string label, TMP_FontAsset font)
        {
            GameObject btnObj = CreateUIElement(name, parent);
            RectTransform rect = btnObj.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = pos;
            rect.sizeDelta = size;

            Image btnImg = btnObj.AddComponent<Image>();
            btnImg.color = bgColor;

            Button btn = btnObj.AddComponent<Button>();
            ColorBlock cb = btn.colors;
            cb.normalColor = bgColor;
            cb.highlightedColor = Color.Lerp(bgColor, Color.white, 0.25f);
            cb.pressedColor = Color.Lerp(bgColor, Color.black, 0.25f);
            cb.disabledColor = new Color(0.35f, 0.35f, 0.35f, 0.5f);
            btn.colors = cb;

            GameObject textObj = CreateUIElement("Label", btnObj.transform);
            SetStretchFull(textObj.GetComponent<RectTransform>());
            TextMeshProUGUI txt = textObj.AddComponent<TextMeshProUGUI>();
            txt.font = font;
            txt.fontSize = 18;
            txt.fontStyle = FontStyles.Bold;
            txt.alignment = TextAlignmentOptions.Center;
            txt.color = Color.white;
            txt.text = label;

            return btn;
        }

        private static GameObject CreateUIElement(string name, Transform parent)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer));
            go.transform.SetParent(parent, false);
            return go;
        }

        private static void SetStretchFull(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
    }
}
