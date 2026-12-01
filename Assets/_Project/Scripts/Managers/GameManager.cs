using System;
using System.Collections;
using UnityEngine;
using UrbanClash.Models;
using UrbanClash.UI;

namespace UrbanClash.Managers
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Character Templates")]
        [SerializeField] private CharacterData karbooData;
        [SerializeField] private CharacterData thorbooData;
        [SerializeField] private CharacterData anubooData;

        [Header("Core Systems")]
        [SerializeField] private TurnManager turnManager;
        [SerializeField] private UIManager uiManager;
        [SerializeField] private DiceController diceController;

        [Header("Runtime State")]
        [SerializeField] private PlayerState player1 = new PlayerState();
        [SerializeField] private PlayerState player2 = new PlayerState();

        private int currentAttackScore = 0;
        private int currentDefenseScore = 0;
        private int lockedAttackScore = 0;
        private bool hasRolledCurrentPhase = false;
        private bool isGamePaused = false;

        public PlayerState Player1 => player1;
        public PlayerState Player2 => player2;
        public CharacterData KarbooData => karbooData;
        public CharacterData ThorbooData => thorbooData;
        public CharacterData AnubooData => anubooData;
        public bool IsGamePaused => isGamePaused;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Start()
        {
            InitializeGame();
        }

        public void InitializeGame()
        {
            // Bind TurnManager
            if (turnManager != null)
            {
                turnManager.OnStateChanged -= HandleTurnStateChanged;
                turnManager.OnStateChanged += HandleTurnStateChanged;
            }

            // Bind UIManager events
            if (uiManager != null)
            {
                uiManager.OnMainMenuStartClicked -= HandleStartCharacterSelect;
                uiManager.OnMainMenuStartClicked += HandleStartCharacterSelect;

                uiManager.OnP1CharacterLocked -= HandleP1CharacterLocked;
                uiManager.OnP1CharacterLocked += HandleP1CharacterLocked;

                uiManager.OnP2CharacterLocked -= HandleP2CharacterLocked;
                uiManager.OnP2CharacterLocked += HandleP2CharacterLocked;

                uiManager.OnMatchupContinueClicked -= HandleMatchupContinueClicked;
                uiManager.OnMatchupContinueClicked += HandleMatchupContinueClicked;

                uiManager.OnInitiativeRollClicked -= HandleInitiativeRollClicked;
                uiManager.OnInitiativeRollClicked += HandleInitiativeRollClicked;

                uiManager.OnRollClicked -= HandleRollClicked;
                uiManager.OnRollClicked += HandleRollClicked;

                uiManager.OnConfirmClicked -= HandleConfirmClicked;
                uiManager.OnConfirmClicked += HandleConfirmClicked;

                uiManager.OnTimbangNasibClicked -= HandleTimbangNasibClicked;
                uiManager.OnTimbangNasibClicked += HandleTimbangNasibClicked;

                uiManager.OnCancelTimbangNasibClicked -= HandleCancelTimbangNasibClicked;
                uiManager.OnCancelTimbangNasibClicked += HandleCancelTimbangNasibClicked;

                uiManager.OnRematchClicked -= HandleRematchClicked;
                uiManager.OnRematchClicked += HandleRematchClicked;

                uiManager.OnReselectCardsClicked -= HandleReselectCardsClicked;
                uiManager.OnReselectCardsClicked += HandleReselectCardsClicked;

                uiManager.OnReturnToMenuClicked -= HandleReturnToMenuClicked;
                uiManager.OnReturnToMenuClicked += HandleReturnToMenuClicked;

                uiManager.OnPauseClicked -= HandlePauseClicked;
                uiManager.OnPauseClicked += HandlePauseClicked;

                uiManager.OnResumeClicked -= HandleResumeClicked;
                uiManager.OnResumeClicked += HandleResumeClicked;
            }

            // Bind DiceController events
            if (diceController != null)
            {
                diceController.OnSelectionChanged -= HandleDiceSelectionChanged;
                diceController.OnSelectionChanged += HandleDiceSelectionChanged;

                diceController.OnQuotaExceeded -= HandleQuotaExceeded;
                diceController.OnQuotaExceeded += HandleQuotaExceeded;
            }

            // Start in Main Menu
            SoundManager.Instance?.PlayMenuMusic();
            turnManager?.GoToMainMenu();
        }

        private void HandleStartCharacterSelect()
        {
            turnManager?.StartCharacterSelect();
        }

        private void HandleP1CharacterLocked(CharacterData selected)
        {
            player1.Initialize("Player 1", selected != null ? selected : karbooData);
            turnManager?.AdvanceAfterP1Selected();
        }

        private void HandleP2CharacterLocked(CharacterData selected)
        {
            player2.Initialize("Player 2", selected != null ? selected : thorbooData);
            turnManager?.AdvanceAfterP2Selected();
        }

        private void HandleMatchupContinueClicked()
        {
            turnManager?.StartInitiativeRoll();
        }

        private int firstInitiativeRoll;

        private void HandleInitiativeRollClicked()
        {
            StartCoroutine(InitiativeRollRoutine());
        }

        private IEnumerator InitiativeRollRoutine()
        {
            uiManager?.SetInitiativeRollInteractable(false);
            SoundManager.Instance?.PlayRoll();

            int roll = UnityEngine.Random.Range(1, 7);
            if (firstInitiativeRoll == 0)
            {
                firstInitiativeRoll = roll;
                uiManager?.AnimateInitiativeRoll(roll, 0);
                yield return new WaitForSeconds(0.9f);
                uiManager?.SetInitiativePrompt(2);
                uiManager?.SetInitiativeRollInteractable(true);
                yield break;
            }
            int p1Roll = firstInitiativeRoll;
            int p2Roll = roll;
            firstInitiativeRoll = 0;

            uiManager?.AnimateInitiativeRoll(p1Roll, p2Roll);
            yield return new WaitForSeconds(1.2f);

            bool isResolved = turnManager.ResolveInitiative(p1Roll, p2Roll);
            if (!isResolved)
            {
                // Tie! Reroll prompt
                uiManager?.SetInitiativePrompt(1);
                uiManager?.ShowInitiativeTieBanner(p1Roll, p2Roll);
                yield return new WaitForSeconds(1.5f);
                uiManager?.SetInitiativeRollInteractable(true);
            }
            else
            {
                int winner = turnManager.InitiativeWinner;
                PlayerState winnerPlayer = (winner == 1) ? player1 : player2;
                uiManager?.ShowInitiativeWinnerBanner(winner, winnerPlayer.playerLabel, winnerPlayer.characterData.characterName, p1Roll, p2Roll);

                yield return new WaitForSeconds(1.8f);

                // Transition to battle!
                SoundManager.Instance?.PlayBattleMusic();
                uiManager?.BindPlayers(player1, player2);
                turnManager?.StartCombatAfterInitiative();
            }
        }

        private void HandleTurnStateChanged(TurnState newState, int round)
        {
            hasRolledCurrentPhase = false;
            diceController?.ClearDice();
            uiManager?.SetRound(round);
            uiManager?.HideCombatResolution();
            uiManager?.HideTurnNotice();

            switch (newState)
            {
                case TurnState.MainMenu:
                    uiManager?.ShowMainMenuPanel();
                    SoundManager.Instance?.PlayMenuMusic();
                    break;

                case TurnState.CharacterSelectP1:
                    uiManager?.ShowCharacterSelectPanel(1);
                    break;

                case TurnState.CharacterSelectP2:
                    uiManager?.ShowCharacterSelectPanel(2);
                    break;

                case TurnState.MatchupPreview:
                    uiManager?.ShowMatchupPreview(player1, player2);
                    break;

                case TurnState.InitiativeRoll:
                    firstInitiativeRoll = 0;
                    uiManager?.ShowInitiativePanel(player1, player2);
                    break;

                case TurnState.Player1Attack:
                    SetupAttackPhase(player1, player2, true);
                    break;

                case TurnState.Player2Defense:
                    SetupDefensePhase(player2, player1, false);
                    break;

                case TurnState.CombatResolveP1:
                    StartCoroutine(CombatResolveRoutine(player1, player2, true));
                    break;

                case TurnState.Player2Attack:
                    SetupAttackPhase(player2, player1, false);
                    break;

                case TurnState.Player1Defense:
                    SetupDefensePhase(player1, player2, true);
                    break;

                case TurnState.CombatResolveP2:
                    StartCoroutine(CombatResolveRoutine(player2, player1, false));
                    break;

                case TurnState.GameOver:
                    PlayerState winner = player1.IsAlive ? player1 : player2;
                    uiManager?.ShowGameOver(winner);
                    break;
            }
        }

        private void SetupAttackPhase(PlayerState attacker, PlayerState defender, bool isP1Attacking)
        {
            attacker.ResetPhaseSkillFlag();
            defender.ResetPhaseSkillFlag();

            int rollCount = attacker.characterData.GetRollCount(true);
            int quota = attacker.characterData.GetDraftQuota(true);

            string title = $"{attacker.playerLabel.ToUpper()} ({attacker.characterData.characterName.ToUpper()}) — SERANG!";
            string instruction = $"Kocok {rollCount} dadu dan pilih {quota} dadu untuk menyerang lawan!";
            Color bannerColor = new Color(0.85f, 0.2f, 0.15f, 0.95f);

            uiManager?.ShowBattlePanel();
            uiManager?.SetTurnHeader(title, instruction, bannerColor);
            uiManager?.SetActivePlayerCard(isP1Attacking, !isP1Attacking, isP1Attacking ? "PENYERANG" : "BERTAHAN", isP1Attacking ? "BERTAHAN" : "PENYERANG");
            uiManager?.ShowTurnNotice(attacker, isP1Attacking, true);
            uiManager?.ShowRollButton(true, "KOCOK DADU SERANG");
            uiManager?.ShowConfirmButton(false);
            uiManager?.UpdateQuotaStatus(0, quota, 0, true);
            uiManager?.HideDefenseHud();
        }

        private void SetupDefensePhase(PlayerState defender, PlayerState attacker, bool isP1Defending)
        {
            int rollCount = defender.characterData.GetRollCount(false);
            int quota = defender.characterData.GetDraftQuota(false);

            string title = $"{defender.playerLabel.ToUpper()} ({defender.characterData.characterName.ToUpper()}) — BERTAHAN!";
            string instruction = $"Kocok {rollCount} dadu dan pilih {quota} dadu untuk menahan serangan lawan!";
            Color bannerColor = new Color(0.15f, 0.5f, 0.9f, 0.95f);

            uiManager?.ShowBattlePanel();
            uiManager?.SetTurnHeader(title, instruction, bannerColor);
            uiManager?.SetActivePlayerCard(isP1Defending, !isP1Defending, isP1Defending ? "BERTAHAN" : "PENYERANG", isP1Defending ? "PENYERANG" : "BERTAHAN");
            uiManager?.ShowTurnNotice(defender, isP1Defending, false);
            uiManager?.ShowRollButton(true, "KOCOK DADU BERTAHAN");
            uiManager?.ShowConfirmButton(false);
            uiManager?.UpdateQuotaStatus(0, quota, 0, false);

            // Defense HUD Info
            uiManager?.ShowDefenseHud(lockedAttackScore, 0, 0, lockedAttackScore, 0, quota, defender, diceReady: false);
        }

        private void HandleRollClicked()
        {
            if (hasRolledCurrentPhase || diceController == null || diceController.IsRolling) return;

            uiManager?.HideTurnNotice();
            hasRolledCurrentPhase = true;
            uiManager?.ShowRollButton(false);

            bool isAttacking = turnManager.IsAttackingPhase();
            PlayerState activePlayer = turnManager.IsPlayer1Active() ? player1 : player2;

            int rollCount = activePlayer.characterData.GetRollCount(isAttacking);
            int quota = activePlayer.characterData.GetDraftQuota(isAttacking);

            uiManager?.PlayEffect(UIManager.BattleEffect.Roll);
            diceController.RollDice(rollCount, quota, isAttacking, () =>
            {
                uiManager?.PlayEffect(UIManager.BattleEffect.Landing);
                string confirmLabel = isAttacking ? $"KONFIRMASI SERANGAN (0/{quota})" : $"KONFIRMASI PERTAHANAN (0/{quota})";
                uiManager?.ShowConfirmButton(true, confirmLabel);
                uiManager?.SetConfirmInteractable(false);

                if (!isAttacking)
                {
                    UpdateLiveDefenseHud(0, quota, 0);
                }
            });
        }

        private void HandleDiceSelectionChanged(int selected, int quota, int sum)
        {
            if (!hasRolledCurrentPhase || !turnManager.IsCombatPhase()) return;
            bool isAttacking = turnManager.IsAttackingPhase();
            PlayerState activePlayer = turnManager.IsPlayer1Active() ? player1 : player2;

            int[] selectedValues = diceController != null ? diceController.GetSelectedValues() : new int[0];
            int passiveBonus = activePlayer.characterData.CalculatePassiveBonus(selectedValues, isAttacking, activePlayer.timbangNasibUsedInCurrentPhase);

            int totalScore = sum + passiveBonus;

            uiManager?.UpdateQuotaStatus(selected, quota, totalScore, isAttacking);

            if (!isAttacking)
            {
                UpdateLiveDefenseHud(selected, quota, sum);
            }

            bool isReady = (selected == quota);
            string actionText = isAttacking ? "SERANGAN" : "PERTAHANAN";
            string bonusStr = passiveBonus > 0 ? $" (+{passiveBonus} Bonus)" : "";
            string label = isReady
                ? $"KUNCI {actionText} (TOTAL: {totalScore}{bonusStr})"
                : $"PILIH {quota - selected} DADU LAGI";

            uiManager?.ShowConfirmButton(true, label);
            uiManager?.SetConfirmInteractable(isReady);
        }

        private void UpdateLiveDefenseHud(int selected, int quota, int rawSum)
        {
            PlayerState defender = turnManager.IsPlayer1Active() ? player1 : player2;
            int[] selectedValues = diceController != null ? diceController.GetSelectedValues() : new int[0];

            int passiveBonus = defender.characterData.CalculatePassiveBonus(selectedValues, false, defender.timbangNasibUsedInCurrentPhase);
            int totalDef = rawSum + passiveBonus;
            int estimatedDamage = Mathf.Max(0, lockedAttackScore - totalDef);

            uiManager?.ShowDefenseHud(lockedAttackScore, totalDef, passiveBonus, estimatedDamage, selected, quota, defender);
        }

        private void HandleTimbangNasibClicked()
        {
            PlayerState defender = turnManager.IsPlayer1Active() ? player1 : player2;
            if (!hasRolledCurrentPhase || diceController == null || diceController.IsRolling ||
                !defender.CanUseTimbangNasib(turnManager.IsDefendingPhase())) return;

            uiManager?.SetTimbangNasibTargetingMode(true);
            diceController?.StartTimbangNasibTargeting(
                onTargetSelected: (targetDie) =>
                {
                    // Reroll target die
                    uiManager?.PlayEffect(UIManager.BattleEffect.Reroll);
                    diceController.RerollTargetDie(targetDie, () =>
                    {
                        defender.UseTimbangNasib();
                        SoundManager.Instance?.PlayBonus();
                        uiManager?.SetTimbangNasibTargetingMode(false);
                        UpdateLiveDefenseHud(diceController.SelectedCount, diceController.TargetQuota, diceController.CurrentSelectedSum);
                        HandleDiceSelectionChanged(diceController.SelectedCount, diceController.TargetQuota, diceController.CurrentSelectedSum);
                    });
                },
                onCancel: () =>
                {
                    uiManager?.SetTimbangNasibTargetingMode(false);
                }
            );
        }

        private void HandleCancelTimbangNasibClicked()
        {
            diceController?.CancelTimbangNasibTargeting();
            uiManager?.SetTimbangNasibTargetingMode(false);
        }

        private void HandleQuotaExceeded(string message)
        {
            uiManager?.ShowToastWarning(message);
        }

        private void HandleConfirmClicked()
        {
            if (diceController == null || diceController.IsRolling || diceController.IsInTimbangNasibMode ||
                !diceController.IsQuotaMet || !turnManager.IsCombatPhase()) return;

            SoundManager.Instance?.PlayConfirm();
            diceController.LockInteraction();
            uiManager?.ShowConfirmButton(false);

            PlayerState activePlayer = turnManager.IsPlayer1Active() ? player1 : player2;
            bool isAttacking = turnManager.IsAttackingPhase();
            int[] selectedValues = diceController.GetSelectedValues();
            int passiveBonus = activePlayer.characterData.CalculatePassiveBonus(selectedValues, isAttacking, activePlayer.timbangNasibUsedInCurrentPhase);
            int total = diceController.CurrentSelectedSum + passiveBonus;
            if (passiveBonus > 0 && !activePlayer.timbangNasibUsedInCurrentPhase)
                uiManager?.PlayEffect(UIManager.BattleEffect.PairBonus);

            if (turnManager.CurrentState == TurnState.Player1Attack)
            {
                currentAttackScore = total;
                lockedAttackScore = total;
                turnManager.AdvanceAfterPlayer1Attack();
            }
            else if (turnManager.CurrentState == TurnState.Player2Defense)
            {
                currentDefenseScore = total;
                turnManager.AdvanceAfterPlayer2Defense();
            }
            else if (turnManager.CurrentState == TurnState.Player2Attack)
            {
                currentAttackScore = total;
                lockedAttackScore = total;
                turnManager.AdvanceAfterPlayer2Attack();
            }
            else if (turnManager.CurrentState == TurnState.Player1Defense)
            {
                currentDefenseScore = total;
                turnManager.AdvanceAfterPlayer1Defense();
            }
        }

        private IEnumerator CombatResolveRoutine(PlayerState attacker, PlayerState defender, bool isP1Attacking)
        {
            uiManager?.HideDefenseHud();
            int rawDamage = currentAttackScore - currentDefenseScore;
            int finalDamage = Mathf.Max(0, rawDamage);

            CharacterType character = attacker.characterData.characterType;
            SoundManager.Instance?.PlayCharacterAttackStart(character);
            if (uiManager != null)
                yield return uiManager.PlayCharacterAttack(character, isP1Attacking);
            else
                yield return new WaitForSeconds(0.2f);

            if (finalDamage > 0)
                SoundManager.Instance?.PlayCharacterAttackImpact(character, finalDamage >= 6);
            else
                SoundManager.Instance?.PlayBlock();

            // Apply damage
            defender.TakeDamage(finalDamage);
            uiManager?.UpdatePlayerHp(!isP1Attacking, defender.currentHp, defender.maxHp);
            uiManager?.PlayDamageReaction(!isP1Attacking, finalDamage);

            // Show resolution banner for 1.2 - 1.5 seconds
            uiManager?.ShowCombatResolution(
                $"{attacker.playerLabel} ({attacker.characterData.characterName})",
                currentAttackScore,
                $"{defender.playerLabel} ({defender.characterData.characterName})",
                currentDefenseScore,
                finalDamage
            );

            yield return new WaitForSeconds(1.4f);

            // Advance state
            if (turnManager.CurrentState == TurnState.CombatResolveP1)
            {
                turnManager.AdvanceAfterCombatResolveP1(defender.IsAlive);
            }
            else if (turnManager.CurrentState == TurnState.CombatResolveP2)
            {
                turnManager.AdvanceAfterCombatResolveP2(defender.IsAlive);
            }
        }

        private void HandleRematchClicked()
        {
            player1.ResetState();
            player2.ResetState();
            uiManager?.HideGameOver();
            uiManager?.BindPlayers(player1, player2);
            turnManager?.StartInitiativeRoll();
        }

        private void HandleReselectCardsClicked()
        {
            player1.ResetState();
            player2.ResetState();
            uiManager?.HideGameOver();
            turnManager?.StartCharacterSelect();
        }

        private void HandleReturnToMenuClicked()
        {
            StopAllCoroutines();
            Time.timeScale = 1f;
            isGamePaused = false;
            player1.ResetState();
            player2.ResetState();
            uiManager?.HideGameOver();
            uiManager?.HidePauseModal();
            turnManager?.GoToMainMenu();
        }

        private void HandlePauseClicked()
        {
            if (isGamePaused) return;
            isGamePaused = true;
            Time.timeScale = 0f;
            uiManager?.ShowPauseModal();
        }

        private void HandleResumeClicked()
        {
            isGamePaused = false;
            Time.timeScale = 1f;
            uiManager?.HidePauseModal();
        }
    }
}
