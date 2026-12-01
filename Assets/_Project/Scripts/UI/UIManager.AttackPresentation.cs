using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UrbanClash.Models;

namespace UrbanClash.UI
{
    public partial class UIManager
    {
        private const string AttackArtPath = "BooBooHo/Presentation/";
        private readonly Sprite[] attackSprites = new Sprite[3];
        private GameObject attackLayer;

        private void LoadAttackPresentation()
        {
            attackSprites[(int)CharacterType.Karboo] = Resources.Load<Sprite>(AttackArtPath + "KarbooBlades");
            attackSprites[(int)CharacterType.Thorboo] = Resources.Load<Sprite>(AttackArtPath + "ThorbooHammer");
            attackSprites[(int)CharacterType.Anuboo] = Resources.Load<Sprite>(AttackArtPath + "AnubooSand");

            var resultArt = Resources.Load<Sprite>(AttackArtPath + "VictoryPanel");
            var panel = winnerPortrait != null ? winnerPortrait.transform.parent.GetComponent<Image>() : null;
            if (panel != null && resultArt != null)
            {
                panel.sprite = resultArt;
                panel.color = Color.white;
                panel.type = Image.Type.Sliced;
            }
        }

        public IEnumerator PlayCharacterAttack(CharacterType character, bool p1Attacking)
        {
            ClearCharacterAttack();
            var source = p1Attacking ? player1Card : player2Card;
            var target = p1Attacking ? player2Card : player1Card;
            int index = (int)character;
            var sprite = index >= 0 && index < attackSprites.Length ? attackSprites[index] : null;
            var hud = battleHUDPanel != null ? battleHUDPanel.transform as RectTransform : null;
            if (source == null || target == null || sprite == null || hud == null)
            {
                PlayAttackPunch(p1Attacking);
                yield return new WaitForSeconds(0.2f);
                yield break;
            }

            Vector2 start = CardCenter(hud, (RectTransform)source.transform);
            Vector2 end = CardCenter(hud, (RectTransform)target.transform);
            float direction = end.x >= start.x ? 1f : -1f;
            PlayAttackPunch(p1Attacking);
            var layer = new GameObject("Character Attack", typeof(RectTransform));
            attackLayer = layer;
            var layerRect = (RectTransform)layer.transform;
            layerRect.SetParent(hud, false);
            layerRect.anchorMin = layerRect.anchorMax = hud.pivot;
            layerRect.sizeDelta = Vector2.zero;

            int count = character == CharacterType.Anuboo ? 5 : character == CharacterType.Karboo ? 2 : 1;
            var pieces = new Image[count];
            for (int i = 0; i < pieces.Length; i++)
            {
                var item = new GameObject("Attack Sprite", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                item.transform.SetParent(layerRect, false);
                var image = item.GetComponent<Image>();
                image.raycastTarget = false;
                image.preserveAspect = true;
                image.sprite = sprite;
                pieces[i] = image;
            }

            float duration = character == CharacterType.Thorboo ? 0.64f : character == CharacterType.Anuboo ? 0.7f : 0.56f;
            try
            {
                for (float elapsed = 0; elapsed < duration; elapsed += Time.deltaTime)
                {
                    if (layer == null) yield break;
                    for (int i = 0; i < pieces.Length; i++)
                    {
                        float delay = i * (character == CharacterType.Anuboo ? 0.064f : 0.085f);
                        float t = Mathf.Clamp01((elapsed - delay) / (duration - delay));
                        UpdateAttackSprite(character, pieces[i], i, t, direction, start, end);
                    }
                    yield return null;
                }
            }
            finally
            {
                if (layer != null)
                {
                    layer.SetActive(false);
                    Destroy(layer);
                }
                if (attackLayer == layer) attackLayer = null;
            }
        }

        private static Vector2 CardCenter(RectTransform hud, RectTransform card)
        {
            return hud.InverseTransformPoint(card.TransformPoint(card.rect.center));
        }

        private static void UpdateAttackSprite(CharacterType type, Image image, int index, float progress,
            float direction, Vector2 start, Vector2 end)
        {
            float arc = Mathf.Sin(progress * Mathf.PI);
            var rect = image.rectTransform;
            float alpha = Mathf.Clamp01(progress * 13f) * Mathf.Lerp(1f, 0.64f, progress);
            Vector2 position;
            switch (type)
            {
                case CharacterType.Karboo:
                    position = Vector2.Lerp(start, end, progress);
                    position.y += (index == 0 ? 55f : -65f) * arc;
                    rect.localRotation = Quaternion.Euler(0, 0, -direction * (progress * 470f + index * 90f));
                    rect.sizeDelta = Vector2.one * Mathf.Lerp(168f, 246f, arc);
                    if (index == 1) alpha *= 0.55f;
                    break;
                case CharacterType.Thorboo:
                    position = Vector2.Lerp(start, end, progress * progress);
                    position.y += 160f * arc;
                    rect.localRotation = Quaternion.Euler(0, 0, direction * Mathf.Lerp(43f, -102f, progress));
                    rect.sizeDelta = Vector2.one * Mathf.Lerp(190f, 315f, arc);
                    break;
                default:
                    position = Vector2.Lerp(start, end, Mathf.SmoothStep(0f, 1f, progress));
                    position.y += (index - 2) * 38f * arc;
                    rect.localRotation = Quaternion.Euler(0, 0, direction * (index - 2) * 6f);
                    rect.sizeDelta = Vector2.one * Mathf.Lerp(132f, 310f, progress);
                    alpha *= index == 0 ? 1f : 0.48f;
                    break;
            }

            rect.anchoredPosition = position;
            rect.localScale = new Vector3(direction, 1f, 1f);
            image.color = new Color(1f, 1f, 1f, alpha);
        }

        private void ClearCharacterAttack()
        {
            if (attackLayer == null) return;
            attackLayer.SetActive(false);
            Destroy(attackLayer);
            attackLayer = null;
        }
    }
}
