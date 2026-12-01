using TMPro;
using System;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;

namespace UrbanClash.UI
{
    public sealed class StatusLettering : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI label;
        [SerializeField] private Image lettering;
        [SerializeField] private Sprite[] sprites;

        private string previousText;

        private void OnEnable()
        {
            previousText = null;
            Refresh();
        }

        private void LateUpdate()
        {
            if (label.text != previousText)
                Refresh();
            if (lettering.enabled)
                lettering.color = label.color;
        }

        private void Refresh()
        {
            previousText = label.text;
            string key = Regex.Replace(previousText ?? string.Empty, "<[^>]+>", string.Empty);
            key = Regex.Replace(key.ToUpperInvariant(), "[^A-Z0-9]+", "_").Trim('_');
            var sprite = Array.Find(sprites, item => item != null && item.name == key);
            lettering.sprite = sprite;
            lettering.enabled = sprite != null;
            label.enabled = sprite == null;
        }
    }
}
