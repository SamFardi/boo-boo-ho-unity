using System;
using UnityEngine;

namespace UrbanClash.Models
{
    [Serializable]
    public class PlayerState
    {
        public string playerLabel = "Player 1";
        public CharacterData characterData;
        public int currentHp;
        public int maxHp;

        [Header("Anuboo Skill State")]
        public int timbangNasibCharges = 2;
        public bool timbangNasibUsedInCurrentPhase = false;

        public event Action<int, int> OnHpChanged;
        public event Action<int> OnDamaged;
        public event Action<int> OnTimbangNasibChargesChanged;

        public bool IsAlive => currentHp > 0;

        public void Initialize(string label, CharacterData data)
        {
            playerLabel = label;
            characterData = data;
            maxHp = data != null ? data.maxHp : 10;
            currentHp = maxHp;
            timbangNasibCharges = 2;
            timbangNasibUsedInCurrentPhase = false;

            OnHpChanged?.Invoke(currentHp, maxHp);
            OnTimbangNasibChargesChanged?.Invoke(timbangNasibCharges);
        }

        public int TakeDamage(int rawDamage)
        {
            int actualDamage = Mathf.Max(0, rawDamage);
            currentHp = Mathf.Max(0, currentHp - actualDamage);
            OnHpChanged?.Invoke(currentHp, maxHp);
            if (actualDamage > 0)
            {
                OnDamaged?.Invoke(actualDamage);
            }
            return actualDamage;
        }

        public void ResetState()
        {
            if (characterData != null)
            {
                maxHp = characterData.maxHp;
            }
            currentHp = maxHp;
            timbangNasibCharges = 2;
            timbangNasibUsedInCurrentPhase = false;

            OnHpChanged?.Invoke(currentHp, maxHp);
            OnTimbangNasibChargesChanged?.Invoke(timbangNasibCharges);
        }

        public void ResetHp()
        {
            ResetState();
        }

        public bool CanUseTimbangNasib(bool isDefending)
        {
            return characterData != null
                && characterData.characterType == CharacterType.Anuboo
                && isDefending
                && timbangNasibCharges > 0
                && !timbangNasibUsedInCurrentPhase;
        }

        public void UseTimbangNasib()
        {
            timbangNasibCharges = Mathf.Max(0, timbangNasibCharges - 1);
            timbangNasibUsedInCurrentPhase = true;
            OnTimbangNasibChargesChanged?.Invoke(timbangNasibCharges);
        }

        public void ResetPhaseSkillFlag()
        {
            timbangNasibUsedInCurrentPhase = false;
        }
    }
}
