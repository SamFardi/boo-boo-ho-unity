using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using TMPro;
using UrbanClash.Models;

namespace BooBooHo.Editor
{
    [InitializeOnLoad]
    public static class BooBooHoAssetSetup
    {


        static BooBooHoAssetSetup()
        {
            EditorApplication.delayCall += CreateTmpFontAssets;
        }

        [MenuItem("Boo Boo Ho/Setup Fonts and Characters", priority = 10)]
        public static void InitializeAssets()
        {
            AssetDatabase.Refresh();

            try
            {
                TMPro.TMP_PackageResourceImporter.ImportResources(true, false, false);
                AssetDatabase.Refresh();
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[BooBooHo] TMP ImportResources: {ex.Message}");
            }

            CreateTmpFontAssets();
            CreateAnubooSpriteIfMissing();
            CreateOrUpdateCharacterAssets();

            AssetDatabase.SaveAssets();
            Debug.Log("[BooBooHo] Asset setup completed successfully!");
        }

        public static void CreateTmpFontAssets()
        {
            EnsureFontAsset("Assets/_Project/Fonts/BarlowCondensed-Bold.ttf", "Assets/_Project/Fonts/BarlowCondensed-Bold SDF.asset");
            EnsureFontAsset("Assets/_Project/Fonts/Barlow-Medium.ttf", "Assets/_Project/Fonts/Barlow-Medium SDF.asset");
        }

        private static void EnsureFontAsset(string ttfPath, string targetAssetPath)
        {
            if (File.Exists(targetAssetPath))
            {
                // Already created
                return;
            }

            Font sourceFont = AssetDatabase.LoadAssetAtPath<Font>(ttfPath);
            if (sourceFont == null)
            {
                Debug.LogWarning($"[BooBooHo] Source font not loaded: {ttfPath}");
                return;
            }

            try
            {
                TMP_FontAsset fontAsset = TMP_FontAsset.CreateFontAsset(sourceFont);
                if (fontAsset != null)
                {
                    AssetDatabase.CreateAsset(fontAsset, targetAssetPath);
                    if (fontAsset.material != null)
                    {
                        AssetDatabase.AddObjectToAsset(fontAsset.material, fontAsset);
                    }
                    if (fontAsset.atlasTextures != null && fontAsset.atlasTextures.Length > 0 && fontAsset.atlasTextures[0] != null)
                    {
                        AssetDatabase.AddObjectToAsset(fontAsset.atlasTextures[0], fontAsset);
                    }
                    AssetDatabase.SaveAssets();
                    Debug.Log($"[BooBooHo] Created TMP Font Asset: {targetAssetPath}");
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"[BooBooHo] Error creating font asset for {ttfPath}: {ex.Message}");
            }
        }

        public static void CreateAnubooSpriteIfMissing()
        {
            string path = "Assets/_Project/Sprites/Anuboo.png";
            if (File.Exists(path))
            {
                return;
            }

            // Create a 512x512 procedural Egyptian Scarab/Shield Guardian graphic for Anuboo
            int w = 512;
            int h = 512;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            Color transparent = new Color(0, 0, 0, 0);
            Color gold = new Color(0.95f, 0.76f, 0.2f, 1f);
            Color darkGold = new Color(0.72f, 0.52f, 0.12f, 1f);
            Color emerald = new Color(0.12f, 0.72f, 0.55f, 1f);
            Color darkCharcoal = new Color(0.12f, 0.14f, 0.18f, 1f);
            Color cyanEye = new Color(0.3f, 0.95f, 1f, 1f);

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float nx = (x - w * 0.5f) / (w * 0.5f);
                    float ny = (y - h * 0.5f) / (h * 0.5f);
                    float dist = Mathf.Sqrt(nx * nx + ny * ny);

                    // Shield silhouette
                    bool insideShield = (Mathf.Abs(nx) <= (1.0f - ny * 0.45f) && ny >= -0.85f && ny <= 0.85f);
                    if (insideShield)
                    {
                        // Border
                        if (Mathf.Abs(nx) > (0.85f - ny * 0.45f) || ny > 0.75f || ny < -0.75f)
                        {
                            tex.SetPixel(x, y, gold);
                        }
                        else
                        {
                            // Inner pattern
                            if (dist < 0.35f)
                            {
                                // Scarab core
                                tex.SetPixel(x, y, emerald);
                            }
                            else if (dist < 0.42f)
                            {
                                tex.SetPixel(x, y, darkGold);
                            }
                            else
                            {
                                tex.SetPixel(x, y, darkCharcoal);
                            }

                            // Glowing eyes
                            if (ny > 0.15f && ny < 0.25f && (Mathf.Abs(nx) > 0.08f && Mathf.Abs(nx) < 0.18f))
                            {
                                tex.SetPixel(x, y, cyanEye);
                            }
                        }
                    }
                    else
                    {
                        tex.SetPixel(x, y, transparent);
                    }
                }
            }
            tex.Apply();

            byte[] pngBytes = tex.EncodeToPNG();
            File.WriteAllBytes(path, pngBytes);
            AssetDatabase.ImportAsset(path);

            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.alphaIsTransparency = true;
                importer.SaveAndReimport();
            }

            Debug.Log($"[BooBooHo] Generated placeholder sprite for Anuboo: {path}");
        }

        public static void CreateOrUpdateCharacterAssets()
        {
            Sprite karbooSprite = GetSprite("Karboo.png");
            Sprite thorbooSprite = GetSprite("Thorboo.png");
            Sprite anubooSprite = GetSprite("Anuboo.png");
            Sprite cardFrame = GetSprite("Card.png");

            // Karboo: 13 HP
            CreateOrUpdateData("Karboo", "Spartan Brawler", 13, 3, 3,
                new Color(0.95f, 0.28f, 0.2f), karbooSprite, cardFrame,
                "Pasangan: Angka sama memberi +1 pada serang atau bertahan (maks 1x/fase).");

            // Thorboo: 12 HP
            CreateOrUpdateData("Thorboo", "Glass Cannon Thunder", 12, 4, 1,
                new Color(0.2f, 0.75f, 1f), thorbooSprite, cardFrame,
                "Pasangan: Angka sama memberi +2 saat menyerang (maks 1x/fase).");

            // Anuboo: 14 HP
            CreateOrUpdateData("Anuboo", "Scarab Shield Guardian", 14, 3, 3,
                new Color(0.9f, 0.7f, 0.15f), anubooSprite, cardFrame,
                "Timbang Nasib: Reroll 1 dadu di pool, beri +2 pertahanan (maks 2x/duel & 1x/fase bertahan).");
        }

        private static Sprite GetSprite(string filename)
        {
            string path = "Assets/_Project/Sprites/" + filename;
            Sprite s = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (s != null) return s;

            UnityEngine.Object[] sub = AssetDatabase.LoadAllAssetsAtPath(path);
            foreach (var o in sub)
            {
                if (o is Sprite spr) return spr;
            }
            return null;
        }

        private static void CreateOrUpdateData(string charName, string title, int maxHp, int atk, int def,
            Color theme, Sprite sprite, Sprite frame, string desc)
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
            data.characterType = (CharacterType)Enum.Parse(typeof(CharacterType), charName);
            data.passiveDescription = desc;
            data.title = title;
            data.maxHp = maxHp;
            data.attackStat = atk;
            data.defenseStat = def;
            data.themeColor = theme;
            data.characterSprite = sprite;
            data.cardFrameSprite = frame;

            EditorUtility.SetDirty(data);
        }
    }
}
