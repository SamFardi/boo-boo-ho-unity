using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UrbanClash.Managers;

namespace UrbanClash.UI
{
    public class DiceController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private DiceItemUI dicePrefab;
        [SerializeField] private Transform rolledDiceContainer;
        [SerializeField] private Transform selectedDiceContainer;
        [SerializeField] private Sprite[] diceSprites = new Sprite[6];

        [Header("State")]
        [SerializeField] private int currentRollCount = 6;
        [SerializeField] private int currentQuota = 3;
        [SerializeField] private bool isRolling = false;
        [SerializeField] private bool isTargetingTimbangNasib = false;

        private readonly List<DiceItemUI> allSpawnedDice = new List<DiceItemUI>();
        private readonly List<DiceItemUI> selectedDice = new List<DiceItemUI>();
        private readonly List<DiceItemUI> rolledPoolDice = new List<DiceItemUI>();

        private Action<DiceItemUI> onTimbangNasibTargetChosen;
        private Action onTimbangNasibCancelled;

        public int CurrentSelectedSum
        {
            get
            {
                int sum = 0;
                for (int i = 0; i < selectedDice.Count; i++)
                {
                    sum += selectedDice[i].Value;
                }
                return sum;
            }
        }

        public int SelectedCount => selectedDice.Count;
        public int TargetQuota => currentQuota;
        public bool IsQuotaMet => selectedDice.Count == currentQuota;
        public bool IsRolling => isRolling;
        public bool IsInTimbangNasibMode => isTargetingTimbangNasib;

        public event Action<int, int, int> OnSelectionChanged; // (selectedCount, quota, currentSum)
        public event Action<string> OnQuotaExceeded;

        public void SetDiceSprites(Sprite[] sprites)
        {
            diceSprites = sprites;
        }

        public int[] GetSelectedValues()
        {
            int[] vals = new int[selectedDice.Count];
            for (int i = 0; i < selectedDice.Count; i++)
            {
                vals[i] = selectedDice[i].Value;
            }
            return vals;
        }

        public void ClearDice()
        {
            StopAllCoroutines();
            isRolling = false;
            CancelTimbangNasibTargeting();
            selectedDice.Clear();
            rolledPoolDice.Clear();

            for (int i = 0; i < allSpawnedDice.Count; i++)
            {
                if (allSpawnedDice[i] != null)
                {
                    Destroy(allSpawnedDice[i].gameObject);
                }
            }
            allSpawnedDice.Clear();
        }

        public void RollDice(int count, int quota, bool isAttacking, Action onComplete)
        {
            ClearDice();

            currentRollCount = count;
            currentQuota = quota;
            isRolling = true;

            StartCoroutine(RollRoutine(count, quota, onComplete));
        }

        private IEnumerator RollRoutine(int count, int quota, Action onComplete)
        {
            SoundManager.Instance?.PlayRoll();

            int completedCount = 0;
            Transform spawnTarget = rolledDiceContainer != null ? rolledDiceContainer : transform;

            for (int i = 0; i < count; i++)
            {
                DiceItemUI item = Instantiate(dicePrefab, spawnTarget);
                allSpawnedDice.Add(item);
                rolledPoolDice.Add(item);
                item.SetInteractable(false);

                int finalValue = UnityEngine.Random.Range(1, 7);
                float rollDuration = 0.35f + (i * 0.04f);

                item.OnClicked += HandleDiceClicked;
                item.PlayRollAnimation(finalValue, diceSprites, rollDuration, () =>
                {
                    completedCount++;
                });

                yield return new WaitForSeconds(0.04f);
            }

            while (completedCount < count)
            {
                yield return null;
            }

            for (int i = 0; i < allSpawnedDice.Count; i++)
            {
                allSpawnedDice[i].SetInteractable(true);
            }

            isRolling = false;
            OnSelectionChanged?.Invoke(0, currentQuota, 0);
            onComplete?.Invoke();
        }

        public void StartTimbangNasibTargeting(Action<DiceItemUI> onTargetSelected, Action onCancel)
        {
            if (isRolling) return;

            isTargetingTimbangNasib = true;
            onTimbangNasibTargetChosen = onTargetSelected;
            onTimbangNasibCancelled = onCancel;

            // Highlight only unselected dice in pool
            for (int i = 0; i < rolledPoolDice.Count; i++)
            {
                rolledPoolDice[i].SetTargetingHighlight(true);
            }

            // Dim selected dice
            for (int i = 0; i < selectedDice.Count; i++)
            {
                selectedDice[i].SetTargetingHighlight(false);
            }
        }

        public void CancelTimbangNasibTargeting()
        {
            if (!isTargetingTimbangNasib) return;

            isTargetingTimbangNasib = false;

            for (int i = 0; i < allSpawnedDice.Count; i++)
            {
                allSpawnedDice[i].SetTargetingHighlight(false);
            }

            onTimbangNasibCancelled?.Invoke();
            onTimbangNasibTargetChosen = null;
            onTimbangNasibCancelled = null;
        }

        public void RerollTargetDie(DiceItemUI targetDie, Action onComplete)
        {
            if (targetDie == null) return;

            isRolling = true;
            SoundManager.Instance?.PlayReroll();
            int newVal = UnityEngine.Random.Range(1, 7);
            targetDie.PlayRollAnimation(newVal, diceSprites, 0.45f, () =>
            {
                isRolling = false;
                onComplete?.Invoke();
            });
        }

        private void HandleDiceClicked(DiceItemUI dice)
        {
            if (isRolling || dice == null) return;

            // If in Timbang Nasib targeting mode
            if (isTargetingTimbangNasib)
            {
                if (rolledPoolDice.Contains(dice))
                {
                    // Valid target selected!
                    isTargetingTimbangNasib = false;
                    for (int i = 0; i < allSpawnedDice.Count; i++)
                    {
                        allSpawnedDice[i].SetTargetingHighlight(false);
                    }

                    var callback = onTimbangNasibTargetChosen;
                    onTimbangNasibTargetChosen = null;
                    onTimbangNasibCancelled = null;
                    callback?.Invoke(dice);
                }
                else
                {
                    // Clicked a selected die which cannot be targeted
                    SoundManager.Instance?.PlayReject();
                    OnQuotaExceeded?.Invoke("Target Timbang Nasib hanya dadu di kolam yang belum dipilih!");
                }
                return;
            }

            // Normal drafting mode
            if (dice.IsSelected)
            {
                // Move back from Selected Tray to Rolled Pool
                selectedDice.Remove(dice);
                rolledPoolDice.Add(dice);
                dice.SetSelected(false);

                if (rolledDiceContainer != null)
                {
                    dice.transform.SetParent(rolledDiceContainer, false);
                }

                SoundManager.Instance?.PlayDeselect();
            }
            else
            {
                // Try moving from Rolled Pool to Selected Tray
                if (selectedDice.Count < currentQuota)
                {
                    rolledPoolDice.Remove(dice);
                    selectedDice.Add(dice);
                    dice.SetSelected(true);

                    if (selectedDiceContainer != null)
                    {
                        dice.transform.SetParent(selectedDiceContainer, false);
                    }

                    SoundManager.Instance?.PlaySelect();
                }
                else
                {
                    SoundManager.Instance?.PlayReject();
                    OnQuotaExceeded?.Invoke($"Maksimal memilih {currentQuota} dadu! Klik dadu terpilih jika ingin menukar.");
                    return;
                }
            }

            OnSelectionChanged?.Invoke(selectedDice.Count, currentQuota, CurrentSelectedSum);
        }

        public void LockInteraction()
        {
            for (int i = 0; i < allSpawnedDice.Count; i++)
            {
                if (allSpawnedDice[i] != null)
                {
                    allSpawnedDice[i].SetInteractable(false);
                }
            }
        }

        public void UnlockInteraction()
        {
            for (int i = 0; i < allSpawnedDice.Count; i++)
            {
                if (allSpawnedDice[i] != null)
                {
                    allSpawnedDice[i].SetInteractable(true);
                }
            }
        }
    }
}
