using UnityEngine;

namespace UrbanClash.Models
{
    [CreateAssetMenu(fileName = "NewCharacter", menuName = "UrbanClash/Character Data")]
    public class CharacterData : ScriptableObject
    {
        [Header("Identity")]
        public string characterId = "karboo";
        public string characterName = "Karboo";
        public CharacterType characterType = CharacterType.Karboo;
        public string title = "Spartan Brawler";
        public Color themeColor = new Color(0.9f, 0.25f, 0.2f); // Reddish
        [TextArea(2, 4)] public string passiveDescription = "Pasangan angka sama memberi +1 pada serang atau bertahan (maks 1x/fase).";

        [Header("Stats")]
        [Range(1, 30)] public int maxHp = 13;
        [Range(1, 10)] public int attackStat = 3;
        [Range(1, 10)] public int defenseStat = 3;

        [Header("Visuals")]
        public Sprite characterSprite;
        public Sprite cardFrameSprite;

        public const int StandardRollCount = 6;
        public const int StandardDraftQuota = 3;

        /// <summary>
        /// In Boo Boo Ho: All characters roll 6 dice in each phase.
        /// </summary>
        public int GetRollCount(bool isAttacking = true)
        {
            return StandardRollCount;
        }

        /// <summary>
        /// In Boo Boo Ho: All characters pick exactly 3 dice in each phase.
        /// </summary>
        public int GetDraftQuota(bool isAttacking = true)
        {
            return StandardDraftQuota;
        }

        /// <summary>
        /// Calculates passive/skill bonus based on character identity.
        /// Karboo: pair in 3 dice gives +1 (attack or defense).
        /// Thorboo: pair in 3 dice gives +2 (attack only).
        /// Anuboo: +2 defense if Timbang Nasib was activated during this defense phase.
        /// </summary>
        public int CalculatePassiveBonus(int[] selectedDiceValues, bool isAttacking, bool timbangNasibUsedThisPhase)
        {
            if (characterType == CharacterType.Karboo)
            {
                return HasPair(selectedDiceValues) ? 1 : 0;
            }
            else if (characterType == CharacterType.Thorboo)
            {
                return (isAttacking && HasPair(selectedDiceValues)) ? 2 : 0;
            }
            else if (characterType == CharacterType.Anuboo)
            {
                return (!isAttacking && timbangNasibUsedThisPhase) ? 2 : 0;
            }

            return 0;
        }

        public static bool HasPair(int[] values)
        {
            if (values == null || values.Length < 2) return false;
            for (int i = 0; i < values.Length; i++)
            {
                for (int j = i + 1; j < values.Length; j++)
                {
                    if (values[i] == values[j]) return true;
                }
            }
            return false;
        }
    }
}
