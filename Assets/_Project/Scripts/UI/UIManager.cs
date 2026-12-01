using TMPro;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UrbanClash.Managers;
using UrbanClash.Models;

namespace UrbanClash.UI
{
    public partial class UIManager : MonoBehaviour
    {
        [Header("Main Menu Panel")]
        [SerializeField] private GameObject mainMenuPanel;
        [SerializeField] private Button playButton;
        [SerializeField] private Button menuHowToPlayButton;
        [SerializeField] private Button menuSettingsButton;
        [SerializeField] private Button menuExitButton;

        [Header("Character Select Panel")]
        [SerializeField] private GameObject characterSelectPanel;
        [SerializeField] private TextMeshProUGUI charSelectTitleText;
        [SerializeField] private TextMeshProUGUI charSelectInstructionText;
        [SerializeField] private Button selectKarbooButton;
        [SerializeField] private Button selectThorbooButton;
        [SerializeField] private Button selectAnubooButton;
        [SerializeField] private Image karbooPreviewHighlight;
        [SerializeField] private Image thorbooPreviewHighlight;
        [SerializeField] private Image anubooPreviewHighlight;
        [SerializeField] private TextMeshProUGUI selectedCharNameText;
        [SerializeField] private TextMeshProUGUI selectedCharDescText;
        [SerializeField] private Button lockCharacterButton;
        [SerializeField] private TextMeshProUGUI lockCharacterButtonText;

        [Header("Matchup Preview Panel")]
        [SerializeField] private GameObject matchupPreviewPanel;
        [SerializeField] private Image p1MatchupPortrait;
        [SerializeField] private TextMeshProUGUI p1MatchupName;
        [SerializeField] private Image p2MatchupPortrait;
        [SerializeField] private TextMeshProUGUI p2MatchupName;
        [SerializeField] private Button continueToInitiativeButton;

        [Header("Initiative Panel")]
        [SerializeField] private GameObject initiativePanel;
        [SerializeField] private TextMeshProUGUI initiativeStatusText;
        [SerializeField] private Image p1InitiativeDieImage;
        [SerializeField] private TextMeshProUGUI p1InitiativeRollText;
        [SerializeField] private Image p2InitiativeDieImage;
        [SerializeField] private TextMeshProUGUI p2InitiativeRollText;
        [SerializeField] private Button rollInitiativeButton;
        [SerializeField] private Sprite[] diceFaceSprites;

        [Header("Battle HUD Panel")]
        [SerializeField] private GameObject battleHUDPanel;
        [SerializeField] private CardController player1Card;
        [SerializeField] private CardController player2Card;
        [SerializeField] private TextMeshProUGUI roundText;
        [SerializeField] private TextMeshProUGUI turnBannerText;
        [SerializeField] private TextMeshProUGUI instructionText;
        [SerializeField] private Image turnBannerBg;
        [SerializeField] private Button pauseButton;

        [Header("Battle Action Controls")]
        [SerializeField] private Button rollButton;
        [SerializeField] private TextMeshProUGUI rollButtonText;
        [SerializeField] private Button confirmButton;
        [SerializeField] private TextMeshProUGUI confirmButtonText;
        [SerializeField] private TextMeshProUGUI quotaStatusText;
        [SerializeField] private TextMeshProUGUI warningToastText;

        [Header("Defense HUD Info Box")]
        [SerializeField] private GameObject defenseHudRoot;
        [SerializeField] private TextMeshProUGUI lockedAtkText;
        [SerializeField] private TextMeshProUGUI tentativeDefText;
        [SerializeField] private TextMeshProUGUI bonusBreakdownText;
        [SerializeField] private TextMeshProUGUI estimatedDamageText;
        [SerializeField] private TextMeshProUGUI defenseQuotaText;
        [SerializeField] private Button timbangNasibButton;
        [SerializeField] private TextMeshProUGUI timbangNasibButtonText;
        [SerializeField] private Button cancelTimbangNasibButton;
        [SerializeField] private GameObject timbangNasibTargetingPrompt;

        [Header("Combat Resolution Banner")]
        [SerializeField] private GameObject combatBannerRoot;
        [SerializeField] private TextMeshProUGUI combatAtkText;
        [SerializeField] private TextMeshProUGUI combatDefText;
        [SerializeField] private TextMeshProUGUI combatFormulaText;
        [SerializeField] private TextMeshProUGUI combatResultText;

        [Header("Game Over Modal")]
        [SerializeField] private GameObject gameOverRoot;
        [SerializeField] private TextMeshProUGUI gameOverTitleText;
        [SerializeField] private TextMeshProUGUI gameOverWinnerText;
        [SerializeField] private Image winnerPortrait;
        [SerializeField] private Button rematchButton;
        [SerializeField] private Button reselectCardsButton;
        [SerializeField] private Button gameOverMenuButton;

        [Header("Pause Modal")]
        [SerializeField] private GameObject pauseModal;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button pauseHowToPlayButton;
        [SerializeField] private Button pauseSettingsButton;
        [SerializeField] private Button pauseQuitToMenuButton;

        [Header("Settings Modal")]
        [SerializeField] private GameObject settingsModal;
        [SerializeField] private Slider masterSlider;
        [SerializeField] private Slider musicSlider;
        [SerializeField] private Slider sfxSlider;
        [SerializeField] private TextMeshProUGUI masterValText;
        [SerializeField] private TextMeshProUGUI musicValText;
        [SerializeField] private TextMeshProUGUI sfxValText;
        [SerializeField] private Button closeSettingsButton;

        [Header("Cara Bermain Modal")]
        [SerializeField] private GameObject caraBermainModal;
        [SerializeField] private TextMeshProUGUI caraBermainContentText;
        [SerializeField] private Button closeCaraBermainButton;

        [Header("Confirm Quit Modal")]
        [SerializeField] private GameObject confirmQuitModal;
        [SerializeField] private Button confirmQuitYesButton;
        [SerializeField] private Button confirmQuitNoButton;

        // Events
        public event Action OnMainMenuStartClicked;
        public event Action<CharacterData> OnP1CharacterLocked;
        public event Action<CharacterData> OnP2CharacterLocked;
        public event Action OnMatchupContinueClicked;
        public event Action OnInitiativeRollClicked;
        public event Action OnRollClicked;
        public event Action OnConfirmClicked;
        public event Action OnTimbangNasibClicked;
        public event Action OnCancelTimbangNasibClicked;
        public event Action OnRematchClicked;
        public event Action OnReselectCardsClicked;
        public event Action OnReturnToMenuClicked;
        public event Action OnPauseClicked;
        public event Action OnResumeClicked;

        private CharacterData tempSelectedChar;
        private int selectingPlayerIndex = 1;
        private Coroutine toastCoroutine;
        private Coroutine initiativeAnimCoroutine;
        [SerializeField] private Image combatEffect;
        [SerializeField] private Sprite[] combatEffectSprites;
        [SerializeField] private Sprite hitIcon;
        [SerializeField] private Sprite blockIcon;
        private Coroutine effectAnimation;

        public enum BattleEffect { Landing, Roll, PairBonus, Reroll, Hit, Block }

        public void PlayEffect(BattleEffect effect)
        {
            if (combatEffect == null || combatEffectSprites == null || (int)effect >= combatEffectSprites.Length)
                return;
            if (effectAnimation != null) StopCoroutine(effectAnimation);
            effectAnimation = StartCoroutine(AnimateEffect(effect));
        }

        private IEnumerator AnimateEffect(BattleEffect effect)
        {
            combatEffect.sprite = combatEffectSprites[(int)effect];
            combatEffect.gameObject.SetActive(true);
            const float duration = 0.55f;
            for (float elapsed = 0f; elapsed < duration; elapsed += Time.deltaTime)
            {
                float progress = elapsed / duration;
                if (progress > 0.45f && (effect == BattleEffect.Hit || effect == BattleEffect.Block))
                    combatEffect.sprite = effect == BattleEffect.Hit ? hitIcon : blockIcon;
                combatEffect.color = new Color(1f, 1f, 1f, 1f - progress);
                combatEffect.rectTransform.localScale = Vector3.one * Mathf.Lerp(0.72f, 1.16f, progress);
                yield return null;
            }
            combatEffect.gameObject.SetActive(false);
            effectAnimation = null;
        }

        private void Awake()
        {
            if (menuExitButton != null)
                menuExitButton.gameObject.SetActive(Application.platform != RuntimePlatform.WebGLPlayer);
            LoadAttackPresentation();
            PrepareInitiativePresentation();
            PrepareFinalPresentation();
            RegisterButtonCallbacks();
            InitializeSettingsSliders();
            PopulateCaraBermainText();
        }

        private void RegisterButtonCallbacks()
        {
            // Main menu
            if (playButton != null) playButton.onClick.AddListener(() => { SoundManager.Instance?.PlayButtonClick(); OnMainMenuStartClicked?.Invoke(); });
            if (menuHowToPlayButton != null) menuHowToPlayButton.onClick.AddListener(() => { SoundManager.Instance?.PlayButtonClick(); ShowCaraBermainModal(); });
            if (menuSettingsButton != null) menuSettingsButton.onClick.AddListener(() => { SoundManager.Instance?.PlayButtonClick(); ShowSettingsModal(); });
            if (menuExitButton != null) menuExitButton.onClick.AddListener(() => { SoundManager.Instance?.PlayButtonClick(); Application.Quit(); });

            // Character select
            if (selectKarbooButton != null) selectKarbooButton.onClick.AddListener(() => SelectCharacterCard(GameManager.Instance?.KarbooData));
            if (selectThorbooButton != null) selectThorbooButton.onClick.AddListener(() => SelectCharacterCard(GameManager.Instance?.ThorbooData));
            if (selectAnubooButton != null) selectAnubooButton.onClick.AddListener(() => SelectCharacterCard(GameManager.Instance?.AnubooData));
            if (lockCharacterButton != null) lockCharacterButton.onClick.AddListener(LockCurrentSelectedCharacter);

            // Matchup
            if (continueToInitiativeButton != null) continueToInitiativeButton.onClick.AddListener(() => { SoundManager.Instance?.PlayButtonClick(); OnMatchupContinueClicked?.Invoke(); });

            // Initiative
            if (rollInitiativeButton != null) rollInitiativeButton.onClick.AddListener(() => { SoundManager.Instance?.PlayButtonClick(); OnInitiativeRollClicked?.Invoke(); });

            // Battle
            if (rollButton != null) rollButton.onClick.AddListener(() => { SoundManager.Instance?.PlayButtonClick(); OnRollClicked?.Invoke(); });
            if (confirmButton != null) confirmButton.onClick.AddListener(() => { SoundManager.Instance?.PlayConfirm(); OnConfirmClicked?.Invoke(); });
            if (timbangNasibButton != null) timbangNasibButton.onClick.AddListener(() => { SoundManager.Instance?.PlayButtonClick(); OnTimbangNasibClicked?.Invoke(); });
            if (cancelTimbangNasibButton != null) cancelTimbangNasibButton.onClick.AddListener(() => { SoundManager.Instance?.PlayButtonClick(); OnCancelTimbangNasibClicked?.Invoke(); });
            if (pauseButton != null) pauseButton.onClick.AddListener(() => { SoundManager.Instance?.PlayButtonClick(); OnPauseClicked?.Invoke(); });

            // Game over
            if (rematchButton != null) rematchButton.onClick.AddListener(() => { SoundManager.Instance?.PlayButtonClick(); OnRematchClicked?.Invoke(); });
            if (reselectCardsButton != null) reselectCardsButton.onClick.AddListener(() => { SoundManager.Instance?.PlayButtonClick(); OnReselectCardsClicked?.Invoke(); });
            if (gameOverMenuButton != null) gameOverMenuButton.onClick.AddListener(() => { SoundManager.Instance?.PlayButtonClick(); OnReturnToMenuClicked?.Invoke(); });

            // Pause
            if (resumeButton != null) resumeButton.onClick.AddListener(() => { SoundManager.Instance?.PlayButtonClick(); OnResumeClicked?.Invoke(); });
            if (pauseHowToPlayButton != null) pauseHowToPlayButton.onClick.AddListener(() => { SoundManager.Instance?.PlayButtonClick(); ShowCaraBermainModal(); });
            if (pauseSettingsButton != null) pauseSettingsButton.onClick.AddListener(() => { SoundManager.Instance?.PlayButtonClick(); ShowSettingsModal(); });
            if (pauseQuitToMenuButton != null) pauseQuitToMenuButton.onClick.AddListener(() => { SoundManager.Instance?.PlayButtonClick(); ShowConfirmQuitModal(); });

            // Settings
            if (closeSettingsButton != null) closeSettingsButton.onClick.AddListener(() => { SoundManager.Instance?.PlayButtonClick(); HideSettingsModal(); });

            // Cara Bermain
            if (closeCaraBermainButton != null) closeCaraBermainButton.onClick.AddListener(() => { SoundManager.Instance?.PlayButtonClick(); HideCaraBermainModal(); });

            // Confirm Quit
            if (confirmQuitYesButton != null) confirmQuitYesButton.onClick.AddListener(() => { SoundManager.Instance?.PlayButtonClick(); HideConfirmQuitModal(); OnReturnToMenuClicked?.Invoke(); });
            if (confirmQuitNoButton != null) confirmQuitNoButton.onClick.AddListener(() => { SoundManager.Instance?.PlayButtonClick(); HideConfirmQuitModal(); });
        }

        private void InitializeSettingsSliders()
        {
            if (masterSlider != null)
            {
                masterSlider.value = SoundManager.Instance != null ? SoundManager.Instance.MasterVolume : 1f;
                masterSlider.onValueChanged.AddListener((v) =>
                {
                    SoundManager.Instance?.SetMasterVolume(v);
                    if (masterValText != null) masterValText.text = $"{Mathf.RoundToInt(v * 100)}%";
                });
                if (masterValText != null) masterValText.text = $"{Mathf.RoundToInt(masterSlider.value * 100)}%";
            }

            if (musicSlider != null)
            {
                musicSlider.value = SoundManager.Instance != null ? SoundManager.Instance.MusicVolume : 0.8f;
                musicSlider.onValueChanged.AddListener((v) =>
                {
                    SoundManager.Instance?.SetMusicVolume(v);
                    if (musicValText != null) musicValText.text = $"{Mathf.RoundToInt(v * 100)}%";
                });
                if (musicValText != null) musicValText.text = $"{Mathf.RoundToInt(musicSlider.value * 100)}%";
            }

            if (sfxSlider != null)
            {
                sfxSlider.value = SoundManager.Instance != null ? SoundManager.Instance.SfxVolume : 1f;
                sfxSlider.onValueChanged.AddListener((v) =>
                {
                    SoundManager.Instance?.SetSfxVolume(v);
                    if (sfxValText != null) sfxValText.text = $"{Mathf.RoundToInt(v * 100)}%";
                });
                if (sfxValText != null) sfxValText.text = $"{Mathf.RoundToInt(sfxSlider.value * 100)}%";
            }
        }

        private void PopulateCaraBermainText()
        {
            if (caraBermainContentText == null) return;
            caraBermainContentText.text =
                "<b>ATURAN PERMAINAN BOO BOO HO (Local PvP):</b>\n\n" +
                "1. <b>Pemilihan Kartu:</b> Player 1 lalu Player 2 memilih satu dari tiga kartu (Karboo, Thorboo, Anuboo). Pertandingan kartu sama (mirror match) diperbolehkan.\n" +
                "2. <b>Lemparan Inisiatif:</b> Di awal duel, kedua pemain melempar 1 D6. Angka tertinggi menyerang duluan. Jika seri, lemparan diulang sampai ada pemenang.\n" +
                "3. <b>Fase Giliran:</b> Setiap giliran, karakter melempar 6 dadu D6 dan memilih tepat 3 dadu terbaik. Pilihan bebas diubah sebelum menekan 'Konfirmasi'.\n" +
                "4. <b>Perhitungan Damage:</b> Damage = max(0, Serangan - Pertahanan). Jika pertahanan lebih besar atau sama, damage = 0 (TERTAHAN PENUH).\n" +
                "5. <b>Karakter & Pasif:</b>\n" +
                "   • <b>Karboo (13 HP):</b> Pasangan angka sama memberi +1 pada serang ATAU bertahan (maks 1x per fase).\n" +
                "   • <b>Thorboo (12 HP):</b> Pasangan angka sama memberi +2 saat SERANG saja (maks 1x per fase).\n" +
                "   • <b>Anuboo (14 HP):</b> Skill 'Timbang Nasib' (maks 2x per duel, 1x saat bertahan). Mengganti 1 dadu kolam yang belum dipilih dengan D6 baru, dan memberi +2 Pertahanan fase tersebut.\n" +
                "6. <b>Pilihan Selesai Duel:</b>\n" +
                "   • <b>Rematch:</b> Duel ulang dengan kartu yang sama, HP & skill direset penuh, inisiatif dilempar ulang.\n" +
                "   • <b>Pilih Ulang Kartu:</b> Kembali ke pemilihan karakter untuk P1 dan P2.";
        }

        #region Navigation & Panels

        private void HideAllPanels()
        {
            if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
            if (characterSelectPanel != null) characterSelectPanel.SetActive(false);
            if (matchupPreviewPanel != null) matchupPreviewPanel.SetActive(false);
            if (initiativePanel != null) initiativePanel.SetActive(false);
            if (battleHUDPanel != null) battleHUDPanel.SetActive(false);
            if (combatBannerRoot != null) combatBannerRoot.SetActive(false);
            if (gameOverRoot != null) gameOverRoot.SetActive(false);
            if (pauseModal != null) pauseModal.SetActive(false);
            if (settingsModal != null) settingsModal.SetActive(false);
            UpdatePauseModalVisibility();
            if (caraBermainModal != null) caraBermainModal.SetActive(false);
            UpdatePauseModalVisibility();
            if (confirmQuitModal != null) confirmQuitModal.SetActive(false);
            UpdatePauseModalVisibility();
            if (warningToastText != null) warningToastText.gameObject.SetActive(false);
        }

        public void ShowMainMenuPanel()
        {
            ClearCharacterAttack();
            HideAllPanels();
            if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
        }

        public void ShowCharacterSelectPanel(int playerIndex)
        {
            HideAllPanels();
            selectingPlayerIndex = playerIndex;
            if (characterSelectPanel != null) characterSelectPanel.SetActive(true);

            if (charSelectTitleText != null)
                charSelectTitleText.text = $"PILIHAN KARAKTER — PLAYER {playerIndex}";
            if (charSelectInstructionText != null)
                charSelectInstructionText.text = $"Pemain {playerIndex}: Pilih 1 dari 3 karakter andalanmu:";
            if (lockCharacterButtonText != null)
            {
                lockCharacterButtonText.text = $"KUNCI PILIHAN P{playerIndex}";
                RefreshLockLettering(playerIndex);
            }

            // Default select Karboo
            SelectCharacterCard(GameManager.Instance?.KarbooData);
        }

        private void SelectCharacterCard(CharacterData data)
        {
            if (data == null) return;
            tempSelectedChar = data;
            SoundManager.Instance?.PlaySelect();

            if (selectedCharNameText != null)
                selectedCharNameText.text = $"{data.characterName.ToUpper()} ({data.maxHp} HP)";
            if (selectedCharDescText != null)
                selectedCharDescText.text = data.passiveDescription;

            if (karbooPreviewHighlight != null) karbooPreviewHighlight.gameObject.SetActive(data.characterType == CharacterType.Karboo);
            if (thorbooPreviewHighlight != null) thorbooPreviewHighlight.gameObject.SetActive(data.characterType == CharacterType.Thorboo);
            if (anubooPreviewHighlight != null) anubooPreviewHighlight.gameObject.SetActive(data.characterType == CharacterType.Anuboo);
        }

        private void LockCurrentSelectedCharacter()
        {
            SoundManager.Instance?.PlayConfirm();
            if (selectingPlayerIndex == 1)
            {
                OnP1CharacterLocked?.Invoke(tempSelectedChar);
            }
            else
            {
                OnP2CharacterLocked?.Invoke(tempSelectedChar);
            }
        }

        public void ShowMatchupPreview(PlayerState p1, PlayerState p2)
        {
            HideAllPanels();
            if (matchupPreviewPanel != null) matchupPreviewPanel.SetActive(true);

            if (p1MatchupPortrait != null && p1.characterData != null)
                p1MatchupPortrait.sprite = p1.characterData.characterSprite;
            if (p1MatchupName != null && p1.characterData != null)
                p1MatchupName.text = $"{p1.playerLabel}\n<color=#FFD700>{p1.characterData.characterName.ToUpper()}</color>\n({p1.maxHp} HP)";

            if (p2MatchupPortrait != null && p2.characterData != null)
                p2MatchupPortrait.sprite = p2.characterData.characterSprite;
            if (p2MatchupName != null && p2.characterData != null)
                p2MatchupName.text = $"{p2.playerLabel}\n<color=#44AAFF>{p2.characterData.characterName.ToUpper()}</color>\n({p2.maxHp} HP)";
        }

        public void ShowInitiativePanel(PlayerState p1, PlayerState p2)
        {
            HideAllPanels();
            if (initiativePanel != null) initiativePanel.SetActive(true);

            if (initiativeAnimCoroutine != null)
            {
                StopCoroutine(initiativeAnimCoroutine);
                initiativeAnimCoroutine = null;
            }
            SetInitiativePrompt(1);
            SetInitiativeDiceDisplay(0, 0);

            SetInitiativeRollInteractable(true);
        }

        public void SetInitiativePrompt(int player)
        {
            if (initiativeStatusText != null)
                initiativeStatusText.text = $"Player {player}, lempar dadu inisiatif.";
            SetInitiativeStatusArt(player == 1 ? InitiativeArt.PromptP1 : InitiativeArt.PromptP2);
            if (rollInitiativeButton != null)
                rollInitiativeButton.GetComponentInChildren<TextMeshProUGUI>().text = $"KOCOK DADU P{player}";
        }

        public void SetInitiativeRollInteractable(bool interactable)
        {
            if (rollInitiativeButton != null)
            {
                rollInitiativeButton.interactable = interactable;
                rollInitiativeButton.gameObject.SetActive(interactable);
            }
        }

        public void AnimateInitiativeRoll(int p1Value, int p2Value)
        {
            if (initiativeAnimCoroutine != null) StopCoroutine(initiativeAnimCoroutine);
            initiativeAnimCoroutine = StartCoroutine(InitiativeAnimRoutine(p1Value, p2Value));
        }

        private IEnumerator InitiativeAnimRoutine(int p1Val, int p2Val)
        {
            float elapsed = 0f;
            float duration = 0.8f;
            while (elapsed < duration)
            {
                elapsed += 0.08f;
                int r1 = UnityEngine.Random.Range(1, 7);
                int r2 = UnityEngine.Random.Range(1, 7);
                SetInitiativeDiceDisplay(p2Val == 0 ? r1 : p1Val, p2Val == 0 ? 0 : r2);
                yield return new WaitForSeconds(0.08f);
            }
            SetInitiativeDiceDisplay(p1Val, p2Val);
            SoundManager.Instance?.PlayLanding();
            initiativeAnimCoroutine = null;
        }

        private void SetInitiativeDiceDisplay(int v1, int v2)
        {
            DisplayInitiativeDie(p1InitiativeDieImage, p1InitiativeRollText, v1);
            DisplayInitiativeDie(p2InitiativeDieImage, p2InitiativeRollText, v2);
        }

        private void DisplayInitiativeDie(Image image, TextMeshProUGUI label, int value)
        {
            bool hasSprite = image != null && diceFaceSprites != null &&
                value >= 1 && value <= diceFaceSprites.Length && diceFaceSprites[value - 1] != null;
            if (image != null)
            {
                bool showWaiting = value == 0 && initiativeWaitingDie != null;
                image.gameObject.SetActive(hasSprite || showWaiting);
                if (showWaiting) image.sprite = initiativeWaitingDie;
                if (hasSprite) image.sprite = diceFaceSprites[value - 1];
            }
            if (label != null)
            {
                label.gameObject.SetActive(!hasSprite && (image == null || value != 0 || initiativeWaitingDie == null));
                label.text = value == 0 ? "?" : value.ToString();
            }
        }

        public void ShowInitiativeTieBanner(int p1Val, int p2Val)
        {
            SoundManager.Instance?.PlayReject();
            if (initiativeStatusText != null)
                initiativeStatusText.text = $"<color=#FFAA00>SERI! ({p1Val} vs {p2Val}) Player 1 lempar ulang!</color>";
            SetInitiativeStatusArt(InitiativeArt.Tie);
        }

        public void ShowInitiativeWinnerBanner(int winnerIndex, string winnerLabel, string charName, int p1Val, int p2Val)
        {
            SoundManager.Instance?.PlayBonus();
            if (initiativeStatusText != null)
            {
                string color = winnerIndex == 1 ? "#FFAA55" : "#53E2EE";
                initiativeStatusText.text = $"<color={color}>{winnerLabel} ({charName.ToUpperInvariant()}) MENANG INISIATIF ({p1Val} vs {p2Val})!\nMENYERANG PERTAMA!</color>";
            }
            SetInitiativeStatusArt(winnerIndex == 1 ? InitiativeArt.WinP1 : InitiativeArt.WinP2, charName);
        }

        public void ShowBattlePanel()
        {
            if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
            if (characterSelectPanel != null) characterSelectPanel.SetActive(false);
            if (matchupPreviewPanel != null) matchupPreviewPanel.SetActive(false);
            if (initiativePanel != null) initiativePanel.SetActive(false);
            if (gameOverRoot != null) gameOverRoot.SetActive(false);

            if (battleHUDPanel != null) battleHUDPanel.SetActive(true);
        }

        #endregion

        #region Battle HUD & Defense Breakdown

        public void BindPlayers(PlayerState p1, PlayerState p2)
        {
            if (player1Card != null) player1Card.BindCharacter(p1.playerLabel, p1.characterData, p1.currentHp, p1.maxHp);
            if (player2Card != null) player2Card.BindCharacter(p2.playerLabel, p2.characterData, p2.currentHp, p2.maxHp);
        }

        public void UpdatePlayerHp(bool isPlayer1, int currentHp, int maxHp)
        {
            if (isPlayer1 && player1Card != null) player1Card.UpdateHp(currentHp, maxHp);
            else if (!isPlayer1 && player2Card != null) player2Card.UpdateHp(currentHp, maxHp);
        }

        public void SetRound(int round)
        {
            if (roundText != null) roundText.text = $"ROUND {round}";
        }

        public void SetTurnHeader(string bannerTitle, string instruction, Color bannerColor)
        {
            if (turnBannerText != null) turnBannerText.text = bannerTitle;
            if (instructionText != null) instructionText.text = instruction;
            if (turnBannerBg != null) turnBannerBg.color = bannerColor;
        }

        public void SetActivePlayerCard(bool p1Active, bool p2Active, string p1Role, string p2Role)
        {
            Color atkColor = new Color(0.9f, 0.25f, 0.15f, 0.95f);
            Color defColor = new Color(0.15f, 0.55f, 0.95f, 0.95f);
            Color idleColor = new Color(0.2f, 0.2f, 0.2f, 0.6f);

            if (player1Card != null)
            {
                player1Card.SetActiveTurn(p1Active);
                Color c1 = p1Role == "PENYERANG" ? atkColor : (p1Role == "BERTAHAN" ? defColor : idleColor);
                player1Card.SetRole(p1Role, c1);
            }

            if (player2Card != null)
            {
                player2Card.SetActiveTurn(p2Active);
                Color c2 = p2Role == "PENYERANG" ? atkColor : (p2Role == "BERTAHAN" ? defColor : idleColor);
                player2Card.SetRole(p2Role, c2);
            }
        }

        public void ShowRollButton(bool show, string label = "KOCOK DADU")
        {
            if (rollButton != null)
            {
                rollButton.gameObject.SetActive(show);
                rollButton.interactable = show;
            }
            if (rollButtonText != null) rollButtonText.text = label;
        }

        public void ShowConfirmButton(bool show, string label = "KONFIRMASI")
        {
            if (confirmButton != null) confirmButton.gameObject.SetActive(show);
            if (confirmButtonText != null) confirmButtonText.text = label;
        }

        public void SetConfirmInteractable(bool interactable)
        {
            if (confirmButton != null) confirmButton.interactable = interactable;
        }

        public void UpdateQuotaStatus(int selected, int quota, int currentSum, bool isAttacking)
        {
            if (quotaStatusText != null)
            {
                string typeLabel = isAttacking ? "Serangan" : "Pertahanan";
                quotaStatusText.text = $"Pilihan: {selected}/{quota} Dadu  |  Total {typeLabel}: <color=#FFD700>{currentSum}</color>";
            }
        }

        public void ShowDefenseHud(int lockedAtk, int tentDef, int bonus, int estDamage, int drafted, int quota, PlayerState defender, bool diceReady = true)
        {
            if (defenseHudRoot != null) defenseHudRoot.SetActive(true);

            if (lockedAtkText != null)
                lockedAtkText.text = $"Serangan Terkunci: <color=#FF4444>{lockedAtk}</color>";
            if (tentativeDefText != null)
                tentativeDefText.text = $"Pertahanan Sementara: <color=#44AAFF>{tentDef}</color>";
            if (bonusBreakdownText != null)
                bonusBreakdownText.text = bonus > 0 ? $"Bonus Aktif: <color=#22FF66>+{bonus}</color>" : "Bonus: 0";
            if (estimatedDamageText != null)
            {
                if (estDamage > 0)
                    estimatedDamageText.text = $"Estimasi Damage: <color=#FF2222>{estDamage} HP</color>";
                else
                    estimatedDamageText.text = "Estimasi Damage: <color=#22FF66>0 (TERTAHAN)</color>";
            }
            if (defenseQuotaText != null)
                defenseQuotaText.text = $"Kuota: {drafted}/{quota}";

            // Anuboo Skill button & charges
            bool isAnuboo = defender.characterData != null && defender.characterData.characterType == CharacterType.Anuboo;
            if (timbangNasibButton != null)
            {
                timbangNasibButton.gameObject.SetActive(isAnuboo);
                if (isAnuboo)
                {
                    bool canUse = defender.CanUseTimbangNasib(isDefending: true);
                    timbangNasibButton.interactable = canUse && diceReady;
                    if (timbangNasibButtonText != null)
                    {
                        timbangNasibButtonText.text = $"TIMBANG NASIB ({defender.timbangNasibCharges}/2)";
                    }
                }
            }

            if (cancelTimbangNasibButton != null) cancelTimbangNasibButton.gameObject.SetActive(false);
            if (timbangNasibTargetingPrompt != null) timbangNasibTargetingPrompt.SetActive(false);
        }

        public void HideDefenseHud()
        {
            if (defenseHudRoot != null) defenseHudRoot.SetActive(false);
        }

        public void SetTimbangNasibTargetingMode(bool isTargeting)
        {
            if (cancelTimbangNasibButton != null)
                cancelTimbangNasibButton.gameObject.SetActive(isTargeting);
            if (timbangNasibTargetingPrompt != null)
                timbangNasibTargetingPrompt.SetActive(isTargeting);
            if (timbangNasibButton != null)
                timbangNasibButton.gameObject.SetActive(!isTargeting);
        }

        public void ShowToastWarning(string message)
        {
            if (warningToastText == null) return;
            if (toastCoroutine != null) StopCoroutine(toastCoroutine);
            toastCoroutine = StartCoroutine(ToastRoutine(message));
        }

        private IEnumerator ToastRoutine(string msg)
        {
            warningToastText.gameObject.SetActive(true);
            warningToastText.text = msg;
            yield return new WaitForSeconds(1.8f);
            warningToastText.gameObject.SetActive(false);
        }

        public void PlayAttackPunch(bool p1Attacking)
        {
            if (p1Attacking && player1Card != null) player1Card.PlayAttackPunch(true);
            else if (!p1Attacking && player2Card != null) player2Card.PlayAttackPunch(false);
        }

        public void PlayDamageReaction(bool victimIsPlayer1, int damage)
        {
            var victim = victimIsPlayer1 ? player1Card : player2Card;
            if (victim == null) return;

            var effect = damage > 0 ? BattleEffect.Hit : BattleEffect.Block;
            var burst = combatEffectSprites != null && combatEffectSprites.Length > (int)effect
                ? combatEffectSprites[(int)effect] : null;
            victim.PlayDamageReaction(damage, victimIsPlayer1, burst, damage > 0 ? hitIcon : blockIcon);
        }

        public void ShowCombatResolution(string atkName, int atkSum, string defName, int defSum, int finalDamage)
        {
            if (combatBannerRoot == null) return;
            combatBannerRoot.SetActive(true);

            if (combatAtkText != null) combatAtkText.text = $"{atkName}\n<color=#FF4444>{atkSum} ATK</color>";
            if (combatDefText != null) combatDefText.text = $"{defName}\n<color=#44AAFF>{defSum} DEF</color>";
            if (combatFormulaText != null) combatFormulaText.text = $"{atkSum} Serang - {defSum} Tahan";

            if (combatResultText != null)
            {
                if (finalDamage > 0)
                    combatResultText.text = $"<color=#FF2222>{finalDamage} DAMAGE!</color>";
                else
                    combatResultText.text = "<color=#22FF66>TERTAHAN PENUH! (0 DAMAGE)</color>";
            }
        }

        public void HideCombatResolution()
        {
            if (combatBannerRoot != null) combatBannerRoot.SetActive(false);
        }

        public void ShowGameOver(PlayerState winner)
        {
            if (gameOverRoot == null) return;
            gameOverRoot.SetActive(true);

            if (gameOverTitleText != null)
                gameOverTitleText.text = "KO! PERTARUNGAN SELESAI";

            if (gameOverWinnerText != null)
            {
                string cName = winner.characterData != null ? winner.characterData.characterName : "Champion";
                gameOverWinnerText.text = $"{winner.playerLabel} ({cName.ToUpper()}) MENANG!";
            }

            if (winnerPortrait != null && winner.characterData != null && winner.characterData.characterSprite != null)
            {
                winnerPortrait.sprite = winner.characterData.characterSprite;
                winnerPortrait.gameObject.SetActive(true);
            }

            SoundManager.Instance?.PlayVictory();
        }

        public void HideGameOver()
        {
            if (gameOverRoot != null) gameOverRoot.SetActive(false);
        }

        #endregion

        #region Modals (Pause, Settings, Cara Bermain, Confirm Quit)

        public void ShowPauseModal()
        {
            if (pauseModal != null) pauseModal.SetActive(true);
        }

        public void HidePauseModal()
        {
            if (pauseModal != null) pauseModal.SetActive(false);
        }

        public void ShowSettingsModal()
        {
            if (settingsModal != null) settingsModal.SetActive(true);
            UpdatePauseModalVisibility();
        }

        public void HideSettingsModal()
        {
            if (settingsModal != null) settingsModal.SetActive(false);
            UpdatePauseModalVisibility();
        }

        public void ShowCaraBermainModal()
        {
            if (caraBermainModal != null) caraBermainModal.SetActive(true);
            UpdatePauseModalVisibility();
        }

        public void HideCaraBermainModal()
        {
            if (caraBermainModal != null) caraBermainModal.SetActive(false);
            UpdatePauseModalVisibility();
        }

        public void ShowConfirmQuitModal()
        {
            if (confirmQuitModal != null) confirmQuitModal.SetActive(true);
            UpdatePauseModalVisibility();
        }

        public void HideConfirmQuitModal()
        {
            if (confirmQuitModal != null) confirmQuitModal.SetActive(false);
            UpdatePauseModalVisibility();
        }

        #endregion
    }
}
