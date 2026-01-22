using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

namespace HorrorGame.UI
{
    public class TitleScreenManager : MonoBehaviour
    {
        [Header("UI Panels")]
        [SerializeField] private GameObject mainMenuPanel;
        [SerializeField] private GameObject optionsPanel;
        [SerializeField] private GameObject creditsPanel;
        [SerializeField] private GameObject loadingPanel;

        [Header("Main Menu Buttons")]
        [SerializeField] private Button newGameButton;
        [SerializeField] private Button continueButton;
        [SerializeField] private Button optionsButton;
        [SerializeField] private Button creditsButton;
        [SerializeField] private Button quitButton;

        [Header("Options")]
        [SerializeField] private Slider volumeSlider;
        [SerializeField] private Slider sensitivitySlider;
        [SerializeField] private Toggle fullscreenToggle;
        [SerializeField] private Button optionsBackButton;

        [Header("Credits")]
        [SerializeField] private Button creditsBackButton;

        [Header("Loading")]
        [SerializeField] private Slider loadingBar;
        [SerializeField] private Text loadingText;

        [Header("Atmosphere")]
        [SerializeField] private AudioSource ambientAudio;
        [SerializeField] private AudioClip titleMusic;
        [SerializeField] private AudioClip menuClickSound;
        [SerializeField] private AudioClip menuHoverSound;

        [Header("Visual Effects")]
        [SerializeField] private Image fadeOverlay;
        [SerializeField] private float fadeSpeed = 1f;

        [Header("Title Animation")]
        [SerializeField] private Text titleText;
        [SerializeField] private float titleFlickerInterval = 3f;
        [SerializeField] private float flickerDuration = 0.2f;

        [Header("Scene Settings")]
        [SerializeField] private string gameSceneName = "MainGame";

        private AudioSource sfxSource;
        private bool isLoading = false;

        private void Awake()
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
        }

        private void Start()
        {
            InitializeUI();
            SetupButtonListeners();
            LoadSettings();
            StartCoroutine(TitleFlickerEffect());

            if (ambientAudio != null && titleMusic != null)
            {
                ambientAudio.clip = titleMusic;
                ambientAudio.loop = true;
                ambientAudio.Play();
            }

            // Fade in from black
            if (fadeOverlay != null)
            {
                StartCoroutine(FadeIn());
            }

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private void InitializeUI()
        {
            ShowPanel(mainMenuPanel);
            HidePanel(optionsPanel);
            HidePanel(creditsPanel);
            HidePanel(loadingPanel);

            // Check if there's a save file for continue button
            if (continueButton != null)
            {
                continueButton.interactable = PlayerPrefs.HasKey("SaveExists");
            }
        }

        private void SetupButtonListeners()
        {
            if (newGameButton != null)
                newGameButton.onClick.AddListener(OnNewGame);

            if (continueButton != null)
                continueButton.onClick.AddListener(OnContinue);

            if (optionsButton != null)
                optionsButton.onClick.AddListener(OnOptions);

            if (creditsButton != null)
                creditsButton.onClick.AddListener(OnCredits);

            if (quitButton != null)
                quitButton.onClick.AddListener(OnQuit);

            if (optionsBackButton != null)
                optionsBackButton.onClick.AddListener(OnOptionsBack);

            if (creditsBackButton != null)
                creditsBackButton.onClick.AddListener(OnCreditsBack);

            // Options sliders
            if (volumeSlider != null)
                volumeSlider.onValueChanged.AddListener(OnVolumeChanged);

            if (sensitivitySlider != null)
                sensitivitySlider.onValueChanged.AddListener(OnSensitivityChanged);

            if (fullscreenToggle != null)
                fullscreenToggle.onValueChanged.AddListener(OnFullscreenChanged);

            // Add hover sounds to buttons
            AddHoverSound(newGameButton);
            AddHoverSound(continueButton);
            AddHoverSound(optionsButton);
            AddHoverSound(creditsButton);
            AddHoverSound(quitButton);
        }

        private void AddHoverSound(Button button)
        {
            if (button == null) return;

            var eventTrigger = button.gameObject.AddComponent<UnityEngine.EventSystems.EventTrigger>();
            var entry = new UnityEngine.EventSystems.EventTrigger.Entry();
            entry.eventID = UnityEngine.EventSystems.EventTriggerType.PointerEnter;
            entry.callback.AddListener((data) => { PlayHoverSound(); });
            eventTrigger.triggers.Add(entry);
        }

        private void LoadSettings()
        {
            float volume = PlayerPrefs.GetFloat("MasterVolume", 1f);
            float sensitivity = PlayerPrefs.GetFloat("MouseSensitivity", 1f);
            bool fullscreen = PlayerPrefs.GetInt("Fullscreen", 1) == 1;

            if (volumeSlider != null) volumeSlider.value = volume;
            if (sensitivitySlider != null) sensitivitySlider.value = sensitivity;
            if (fullscreenToggle != null) fullscreenToggle.isOn = fullscreen;

            AudioListener.volume = volume;
            Screen.fullScreen = fullscreen;
        }

        private void SaveSettings()
        {
            if (volumeSlider != null)
                PlayerPrefs.SetFloat("MasterVolume", volumeSlider.value);

            if (sensitivitySlider != null)
                PlayerPrefs.SetFloat("MouseSensitivity", sensitivitySlider.value);

            if (fullscreenToggle != null)
                PlayerPrefs.SetInt("Fullscreen", fullscreenToggle.isOn ? 1 : 0);

            PlayerPrefs.Save();
        }

        #region Button Callbacks

        private void OnNewGame()
        {
            if (isLoading) return;
            PlayClickSound();
            PlayerPrefs.DeleteKey("SaveExists");
            StartCoroutine(LoadGameScene());
        }

        private void OnContinue()
        {
            if (isLoading) return;
            PlayClickSound();
            StartCoroutine(LoadGameScene());
        }

        private void OnOptions()
        {
            PlayClickSound();
            ShowPanel(optionsPanel);
            HidePanel(mainMenuPanel);
        }

        private void OnCredits()
        {
            PlayClickSound();
            ShowPanel(creditsPanel);
            HidePanel(mainMenuPanel);
        }

        private void OnQuit()
        {
            PlayClickSound();
            StartCoroutine(QuitGame());
        }

        private void OnOptionsBack()
        {
            PlayClickSound();
            SaveSettings();
            ShowPanel(mainMenuPanel);
            HidePanel(optionsPanel);
        }

        private void OnCreditsBack()
        {
            PlayClickSound();
            ShowPanel(mainMenuPanel);
            HidePanel(creditsPanel);
        }

        private void OnVolumeChanged(float value)
        {
            AudioListener.volume = value;
        }

        private void OnSensitivityChanged(float value)
        {
            // Sensitivity will be applied when game loads
        }

        private void OnFullscreenChanged(bool isFullscreen)
        {
            Screen.fullScreen = isFullscreen;
        }

        #endregion

        #region Audio

        private void PlayClickSound()
        {
            if (sfxSource != null && menuClickSound != null)
            {
                sfxSource.PlayOneShot(menuClickSound);
            }
        }

        private void PlayHoverSound()
        {
            if (sfxSource != null && menuHoverSound != null)
            {
                sfxSource.PlayOneShot(menuHoverSound, 0.5f);
            }
        }

        #endregion

        #region Panel Management

        private void ShowPanel(GameObject panel)
        {
            if (panel != null) panel.SetActive(true);
        }

        private void HidePanel(GameObject panel)
        {
            if (panel != null) panel.SetActive(false);
        }

        #endregion

        #region Coroutines

        private IEnumerator LoadGameScene()
        {
            isLoading = true;

            // Fade out
            if (fadeOverlay != null)
            {
                yield return StartCoroutine(FadeOut());
            }

            ShowPanel(loadingPanel);
            HidePanel(mainMenuPanel);

            // Start async loading
            AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(gameSceneName);
            asyncLoad.allowSceneActivation = false;

            while (!asyncLoad.isDone)
            {
                float progress = Mathf.Clamp01(asyncLoad.progress / 0.9f);

                if (loadingBar != null)
                    loadingBar.value = progress;

                if (loadingText != null)
                    loadingText.text = $"Loading... {(progress * 100):F0}%";

                if (asyncLoad.progress >= 0.9f)
                {
                    if (loadingText != null)
                        loadingText.text = "Press any key to continue...";

                    if (Input.anyKeyDown)
                    {
                        asyncLoad.allowSceneActivation = true;
                    }
                }

                yield return null;
            }
        }

        private IEnumerator FadeIn()
        {
            Color color = fadeOverlay.color;
            color.a = 1f;
            fadeOverlay.color = color;

            while (color.a > 0)
            {
                color.a -= Time.deltaTime * fadeSpeed;
                fadeOverlay.color = color;
                yield return null;
            }

            color.a = 0;
            fadeOverlay.color = color;
        }

        private IEnumerator FadeOut()
        {
            Color color = fadeOverlay.color;
            color.a = 0f;
            fadeOverlay.color = color;

            while (color.a < 1)
            {
                color.a += Time.deltaTime * fadeSpeed;
                fadeOverlay.color = color;
                yield return null;
            }

            color.a = 1;
            fadeOverlay.color = color;
        }

        private IEnumerator TitleFlickerEffect()
        {
            while (true)
            {
                yield return new WaitForSeconds(titleFlickerInterval + Random.Range(-1f, 1f));

                if (titleText != null)
                {
                    // Flicker effect
                    for (int i = 0; i < Random.Range(2, 5); i++)
                    {
                        titleText.enabled = false;
                        yield return new WaitForSeconds(Random.Range(0.02f, 0.08f));
                        titleText.enabled = true;
                        yield return new WaitForSeconds(Random.Range(0.02f, 0.08f));
                    }
                }
            }
        }

        private IEnumerator QuitGame()
        {
            if (fadeOverlay != null)
            {
                yield return StartCoroutine(FadeOut());
            }

            #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
            #else
                Application.Quit();
            #endif
        }

        #endregion
    }
}
