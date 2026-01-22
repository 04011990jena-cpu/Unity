using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System;
using HorrorGame.Player;

namespace HorrorGame.UI
{
    public class GameUI : MonoBehaviour
    {
        public static GameUI Instance { get; private set; }

        [Header("HUD Elements")]
        [SerializeField] private GameObject hudPanel;
        [SerializeField] private Text interactionPrompt;
        [SerializeField] private Image crosshair;
        [SerializeField] private Slider staminaBar;
        [SerializeField] private Slider healthBar;
        [SerializeField] private Slider sanityBar;
        [SerializeField] private Slider batteryBar;
        [SerializeField] private Image batteryIcon;

        [Header("Message Display")]
        [SerializeField] private Text messageText;
        [SerializeField] private float messageDuration = 3f;
        [SerializeField] private float messageFadeSpeed = 2f;

        [Header("Note Display")]
        [SerializeField] private GameObject notePanel;
        [SerializeField] private Text noteTitleText;
        [SerializeField] private Text noteContentText;
        [SerializeField] private Image noteImage;
        [SerializeField] private Button closeNoteButton;

        [Header("Chapter Display")]
        [SerializeField] private GameObject chapterPanel;
        [SerializeField] private Text chapterTitleText;
        [SerializeField] private Text chapterSubtitleText;

        [Header("Ending Display")]
        [SerializeField] private GameObject endingPanel;
        [SerializeField] private Text endingText;

        [Header("Screen Effects")]
        [SerializeField] private Image fadeOverlay;
        [SerializeField] private Image flashOverlay;
        [SerializeField] private Image vignetteOverlay;
        [SerializeField] private Image bloodOverlay;

        [Header("Pause Menu")]
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button optionsButton;
        [SerializeField] private Button mainMenuButton;
        [SerializeField] private Button quitButton;

        [Header("Game Over")]
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private Text gameOverText;
        [SerializeField] private Button restartButton;
        [SerializeField] private Button gameOverMainMenuButton;

        [Header("Fear Effects")]
        [SerializeField] private float maxVignetteIntensity = 0.5f;
        [SerializeField] private Color lowSanityTint = new Color(0.5f, 0f, 0f, 0.3f);

        private Coroutine messageCoroutine;
        private Action onNoteClosed;
        private float currentVignetteIntensity;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
                return;
            }
        }

        private void Start()
        {
            InitializeUI();
            SetupButtonListeners();
            SubscribeToEvents();
        }

        private void InitializeUI()
        {
            // Hide panels
            if (notePanel != null) notePanel.SetActive(false);
            if (chapterPanel != null) chapterPanel.SetActive(false);
            if (endingPanel != null) endingPanel.SetActive(false);
            if (pausePanel != null) pausePanel.SetActive(false);
            if (gameOverPanel != null) gameOverPanel.SetActive(false);

            // Clear message
            if (messageText != null)
            {
                messageText.text = "";
                messageText.color = new Color(1, 1, 1, 0);
            }

            // Clear interaction prompt
            if (interactionPrompt != null)
            {
                interactionPrompt.text = "";
            }

            // Initialize overlays
            if (flashOverlay != null)
            {
                Color c = flashOverlay.color;
                c.a = 0;
                flashOverlay.color = c;
            }

            if (bloodOverlay != null)
            {
                Color c = bloodOverlay.color;
                c.a = 0;
                bloodOverlay.color = c;
            }
        }

        private void SetupButtonListeners()
        {
            // Note panel
            if (closeNoteButton != null)
                closeNoteButton.onClick.AddListener(CloseNote);

            // Pause menu
            if (resumeButton != null)
                resumeButton.onClick.AddListener(OnResumeClicked);

            if (mainMenuButton != null)
                mainMenuButton.onClick.AddListener(OnMainMenuClicked);

            if (quitButton != null)
                quitButton.onClick.AddListener(OnQuitClicked);

            // Game over
            if (restartButton != null)
                restartButton.onClick.AddListener(OnRestartClicked);

            if (gameOverMainMenuButton != null)
                gameOverMainMenuButton.onClick.AddListener(OnMainMenuClicked);
        }

        private void SubscribeToEvents()
        {
            if (PlayerHealth.Instance != null)
            {
                PlayerHealth.Instance.OnHealthChanged += UpdateHealthBar;
                PlayerHealth.Instance.OnSanityChanged += UpdateSanityBar;
                PlayerHealth.Instance.OnDeath += ShowGameOver;
                PlayerHealth.Instance.OnLowHealth += OnLowHealth;
            }

            if (Flashlight.Instance != null)
            {
                Flashlight.Instance.OnBatteryChanged += UpdateBatteryBar;
            }

            if (HorrorGameManager.Instance != null)
            {
                HorrorGameManager.Instance.OnGameStateChanged += OnGameStateChanged;
            }
        }

        private void Update()
        {
            UpdateInteractionPrompt();
            UpdateStaminaBar();
            UpdateFearEffects();
        }

        #region HUD Updates

        private void UpdateInteractionPrompt()
        {
            if (interactionPrompt == null) return;

            if (FirstPersonController.Instance != null)
            {
                IInteractable interactable = FirstPersonController.Instance.GetLookingAtInteractable();
                if (interactable != null && !string.IsNullOrEmpty(interactable.InteractionPrompt))
                {
                    interactionPrompt.text = interactable.InteractionPrompt;
                }
                else
                {
                    interactionPrompt.text = "";
                }
            }
        }

        private void UpdateStaminaBar()
        {
            if (staminaBar == null || FirstPersonController.Instance == null) return;

            float stamina = FirstPersonController.Instance.CurrentStamina;
            float maxStamina = FirstPersonController.Instance.MaxStamina;
            staminaBar.value = stamina / maxStamina;

            // Hide when full
            staminaBar.gameObject.SetActive(stamina < maxStamina);
        }

        private void UpdateHealthBar(float health)
        {
            if (healthBar == null || PlayerHealth.Instance == null) return;
            healthBar.value = health / PlayerHealth.Instance.MaxHealth;
        }

        private void UpdateSanityBar(float sanity)
        {
            if (sanityBar == null || PlayerHealth.Instance == null) return;
            sanityBar.value = sanity / PlayerHealth.Instance.MaxSanity;
        }

        private void UpdateBatteryBar(float percentage)
        {
            if (batteryBar == null) return;
            batteryBar.value = percentage;

            // Flash icon when low
            if (batteryIcon != null)
            {
                batteryIcon.color = percentage < 0.2f ?
                    new Color(1, 1, 1, Mathf.PingPong(Time.time * 2, 1)) :
                    Color.white;
            }
        }

        private void UpdateFearEffects()
        {
            if (FirstPersonController.Instance == null) return;

            float fear = FirstPersonController.Instance.FearLevel;

            // Vignette based on fear
            if (vignetteOverlay != null)
            {
                Color c = vignetteOverlay.color;
                c.a = Mathf.Lerp(c.a, fear * maxVignetteIntensity, Time.deltaTime * 3f);
                vignetteOverlay.color = c;
            }

            // Sanity tint
            if (PlayerHealth.Instance != null && PlayerHealth.Instance.IsLowSanity)
            {
                if (vignetteOverlay != null)
                {
                    vignetteOverlay.color = lowSanityTint;
                }
            }
        }

        #endregion

        #region Messages

        public void ShowMessage(string message)
        {
            if (messageText == null) return;

            if (messageCoroutine != null)
            {
                StopCoroutine(messageCoroutine);
            }

            messageCoroutine = StartCoroutine(DisplayMessage(message));
        }

        private IEnumerator DisplayMessage(string message)
        {
            messageText.text = message;
            Color c = messageText.color;
            c.a = 1;
            messageText.color = c;

            yield return new WaitForSeconds(messageDuration);

            // Fade out
            while (c.a > 0)
            {
                c.a -= Time.deltaTime * messageFadeSpeed;
                messageText.color = c;
                yield return null;
            }

            messageText.text = "";
        }

        #endregion

        #region Note Display

        public void ShowNote(string title, string content, Sprite image, Action onClose)
        {
            if (notePanel == null) return;

            onNoteClosed = onClose;

            if (noteTitleText != null) noteTitleText.text = title;
            if (noteContentText != null) noteContentText.text = content;

            if (noteImage != null)
            {
                if (image != null)
                {
                    noteImage.sprite = image;
                    noteImage.gameObject.SetActive(true);
                }
                else
                {
                    noteImage.gameObject.SetActive(false);
                }
            }

            notePanel.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public void CloseNote()
        {
            if (notePanel != null)
            {
                notePanel.SetActive(false);
            }

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            onNoteClosed?.Invoke();
            onNoteClosed = null;
        }

        #endregion

        #region Chapter Display

        public void ShowChapterTitle(string title, string subtitle)
        {
            if (chapterPanel == null) return;

            if (chapterTitleText != null) chapterTitleText.text = title;
            if (chapterSubtitleText != null) chapterSubtitleText.text = subtitle;

            StartCoroutine(ChapterTitleSequence());
        }

        private IEnumerator ChapterTitleSequence()
        {
            chapterPanel.SetActive(true);

            // Fade in
            CanvasGroup cg = chapterPanel.GetComponent<CanvasGroup>();
            if (cg == null) cg = chapterPanel.AddComponent<CanvasGroup>();

            cg.alpha = 0;
            while (cg.alpha < 1)
            {
                cg.alpha += Time.deltaTime;
                yield return null;
            }

            yield return new WaitForSeconds(3f);

            // Fade out
            while (cg.alpha > 0)
            {
                cg.alpha -= Time.deltaTime;
                yield return null;
            }

            chapterPanel.SetActive(false);
        }

        #endregion

        #region Ending Display

        public void ShowEndingText(string text)
        {
            if (endingPanel == null) return;

            if (endingText != null) endingText.text = text;
            endingPanel.SetActive(true);
        }

        #endregion

        #region Screen Effects

        public void FlashScreen(Color color, float duration)
        {
            if (flashOverlay == null) return;
            StartCoroutine(FlashEffect(color, duration));
        }

        private IEnumerator FlashEffect(Color color, float duration)
        {
            flashOverlay.color = color;

            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                Color c = color;
                c.a = Mathf.Lerp(1, 0, elapsed / duration);
                flashOverlay.color = c;
                yield return null;
            }

            Color final = flashOverlay.color;
            final.a = 0;
            flashOverlay.color = final;
        }

        public void FadeToBlack(float duration, Action onComplete = null)
        {
            StartCoroutine(FadeEffect(Color.black, 0, 1, duration, onComplete));
        }

        public void FadeFromBlack(float duration, Action onComplete = null)
        {
            StartCoroutine(FadeEffect(Color.black, 1, 0, duration, onComplete));
        }

        private IEnumerator FadeEffect(Color color, float startAlpha, float endAlpha, float duration, Action onComplete)
        {
            if (fadeOverlay == null) yield break;

            Color c = color;
            c.a = startAlpha;
            fadeOverlay.color = c;

            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                c.a = Mathf.Lerp(startAlpha, endAlpha, elapsed / duration);
                fadeOverlay.color = c;
                yield return null;
            }

            c.a = endAlpha;
            fadeOverlay.color = c;

            onComplete?.Invoke();
        }

        public void ShowBloodEffect()
        {
            if (bloodOverlay == null) return;
            StartCoroutine(BloodEffect());
        }

        private IEnumerator BloodEffect()
        {
            Color c = bloodOverlay.color;
            c.a = 0.5f;
            bloodOverlay.color = c;

            yield return new WaitForSeconds(0.5f);

            while (c.a > 0)
            {
                c.a -= Time.deltaTime * 0.5f;
                bloodOverlay.color = c;
                yield return null;
            }
        }

        #endregion

        #region Pause Menu

        private void OnGameStateChanged(GameState state)
        {
            if (pausePanel != null)
            {
                pausePanel.SetActive(state == GameState.Paused);
            }

            if (hudPanel != null)
            {
                hudPanel.SetActive(state == GameState.Playing || state == GameState.Chase);
            }
        }

        private void OnResumeClicked()
        {
            if (HorrorGameManager.Instance != null)
            {
                HorrorGameManager.Instance.ResumeGame();
            }
        }

        private void OnMainMenuClicked()
        {
            if (HorrorGameManager.Instance != null)
            {
                HorrorGameManager.Instance.ReturnToTitle();
            }
        }

        private void OnQuitClicked()
        {
            #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
            #else
                Application.Quit();
            #endif
        }

        #endregion

        #region Game Over

        private void ShowGameOver()
        {
            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(true);
            }

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private void OnRestartClicked()
        {
            if (HorrorGameManager.Instance != null)
            {
                HorrorGameManager.Instance.RestartGame();
            }
        }

        private void OnLowHealth()
        {
            ShowBloodEffect();
        }

        #endregion

        public void SetHUDVisible(bool visible)
        {
            if (hudPanel != null)
            {
                hudPanel.SetActive(visible);
            }
        }
    }
}
