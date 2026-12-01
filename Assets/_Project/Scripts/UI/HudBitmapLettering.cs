using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UrbanClash.UI
{
    public sealed class HudBitmapLettering : MaskableGraphic
    {
        [System.Serializable]
        private sealed class AtlasInfo
        {
            public string glyphs;
            public float[] advances;
        }

        private const int Columns = 16;
        private const int CellSize = 64;
        private static Texture2D atlas;
        private static AtlasInfo info;
        private TextMeshProUGUI source;
        private string previous;

        public override Texture mainTexture => atlas != null ? atlas : base.mainTexture;

        public static void Bind(TextMeshProUGUI label)
        {
            if (label == null || label.transform.Find("Bitmap Lettering") != null) return;
            if (atlas == null)
            {
                atlas = Resources.Load<Texture2D>("BooBooHo/RevisedUI/UrbanGlyphs");
                var data = Resources.Load<TextAsset>("BooBooHo/FinalUI/Metrics");
                if (data != null) info = JsonUtility.FromJson<AtlasInfo>(data.text);
            }
            if (atlas == null || info == null) return;

            var status = label.GetComponent<StatusLettering>();
            if (status != null)
            {
                status.enabled = false;
                var oldImage = label.transform.Find("StatusLettering")?.GetComponent<Image>();
                if (oldImage != null) oldImage.enabled = false;
            }

            var node = new GameObject("Bitmap Lettering", typeof(RectTransform), typeof(HudBitmapLettering));
            node.transform.SetParent(label.transform, false);
            var rect = (RectTransform)node.transform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            var lettering = node.GetComponent<HudBitmapLettering>();
            lettering.raycastTarget = false;
            lettering.source = label;
            label.enabled = false;
        }

        private void LateUpdate()
        {
            if (source == null) return;
            if (previous == source.text && color == source.color) return;
            previous = source.text;
            color = source.color;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            if (source == null || info == null || string.IsNullOrEmpty(source.text)) return;

            var lines = new List<List<(int glyph, Color tint)>> { new List<(int, Color)>() };
            string text = source.text.Replace("\\n", "\n");
            Color tint = color;
            for (int i = 0; i < text.Length; i++)
            {
                if (text[i] == '<')
                {
                    int end = text.IndexOf('>', i + 1);
                    if (end > i)
                    {
                        string tag = text.Substring(i + 1, end - i - 1);
                        if (tag.StartsWith("color=") && ColorUtility.TryParseHtmlString(tag.Substring(6), out var custom))
                        {
                            tint = custom;
                            tint.a *= color.a;
                        }
                        else if (tag == "/color") tint = color;
                        i = end;
                        continue;
                    }
                }
                if (text[i] == '\n')
                {
                    lines.Add(new List<(int, Color)>());
                    continue;
                }
                int glyph = info.glyphs.IndexOf(text[i]);
                lines[lines.Count - 1].Add((glyph >= 0 ? glyph : info.glyphs.IndexOf('?'), tint));
            }

            float widest = 1f;
            var widths = new float[lines.Count];
            for (int line = 0; line < lines.Count; line++)
            {
                foreach (var item in lines[line]) widths[line] += info.advances[item.glyph];
                widest = Mathf.Max(widest, widths[line]);
            }

            Rect bounds = rectTransform.rect;
            float size = Mathf.Min(source.fontSize / 39f,
                Mathf.Max(0f, bounds.width - 6f) / widest,
                Mathf.Max(0f, bounds.height - 3f) / (52f * lines.Count));
            float y = bounds.center.y + (lines.Count - 1) * 25f * size;
            for (int line = 0; line < lines.Count; line++)
            {
                float x = bounds.center.x - widths[line] * size * 0.5f;
                foreach (var item in lines[line])
                {
                    if (info.glyphs[item.glyph] != ' ')
                        DrawGlyph(mesh, item.glyph, item.tint, x - 3f * size, y - 32f * size, size);
                    x += info.advances[item.glyph] * size;
                }
                y -= 50f * size;
            }
        }

        private static void DrawGlyph(VertexHelper mesh, int index, Color tint, float x, float y, float size)
        {
            float left = (index % Columns * CellSize + 0.5f) / atlas.width;
            float right = left + (CellSize - 1f) / atlas.width;
            float top = 1f - (index / Columns * CellSize + 0.5f) / atlas.height;
            float bottom = top - (CellSize - 1f) / atlas.height;
            float extent = size * CellSize;
            int start = mesh.currentVertCount;
            mesh.AddVert(new Vector2(x, y), tint, new Vector2(left, bottom));
            mesh.AddVert(new Vector2(x, y + extent), tint, new Vector2(left, top));
            mesh.AddVert(new Vector2(x + extent, y + extent), tint, new Vector2(right, top));
            mesh.AddVert(new Vector2(x + extent, y), tint, new Vector2(right, bottom));
            mesh.AddTriangle(start, start + 1, start + 2);
            mesh.AddTriangle(start, start + 2, start + 3);
        }
    }
}
