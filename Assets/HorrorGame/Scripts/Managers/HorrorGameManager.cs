using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;
using HorrorGame.Story;
using HorrorGame.Player;

namespace HorrorGame
{
    public class HorrorGameManager : MonoBehaviour
    {
        public static HorrorGameManager Instance { get; private set; }

        [Header("Game State")]
        [SerializeField] private GameState currentState = GameState.Playing;

        [Header("Story")]
        [SerializeField] private StoryData storyData;

        [Header("Scene References")]
        [SerializeField] private string titleScreenScene = "TitleScreen";
        [SerializeField] private string gameOverScene = "GameOver";

        [Header("Audio")]
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource ambientSource;
        [SerializeField] private AudioClip normalAmbience;
        [SerializeField] private AudioClip scaryAmbience;
        [SerializeField] private AudioClip chaseMusic;

        [Header("Game Progress")]
        [SerializeField] private List<string> collectedNotes = new List<string>();
        [SerializeField] private List<string> triggeredEvents = new List<string>();
        [SerializeField] private int currentChapter = 0;

        public GameState CurrentState => currentState;
        public int CurrentChapter => currentChapter;
        public List<string> CollectedNotes => collectedNotes;

        public delegate void GameStateChangedHandler(GameState newState);
        public event GameStateChangedHandler OnGameStateChanged;

        public delegate void ChapterChangedHandler(int chapter);
        public event ChapterChangedHandler OnChapterChanged;

        public delegate void NoteCollectedHandler(string noteId);
        public event NoteCollectedHandler OnNoteCollected;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
                return;
            }
        }

        private void Start()
        {
            InitializeGame();
        }

        private void InitializeGame()
        {
            currentState = GameState.Playing;
            LoadProgress();

            if (ambientSource != null && normalAmbience != null)
            {
                ambientSource.clip = normalAmbience;
                ambientSource.loop = true;
                ambientSource.Play();
            }
        }

        public void SetGameState(GameState newState)
        {
            if (currentState == newState) return;

            currentState = newState;
            OnGameStateChanged?.Invoke(newState);

            switch (newState)
            {
                case GameState.Paused:
                    Time.timeScale = 0f;
                    Cursor.lockState = CursorLockMode.None;
                    Cursor.visible = true;
                    break;

                case GameState.Playing:
                    Time.timeScale = 1f;
                    Cursor.lockState = CursorLockMode.Locked;
                    Cursor.visible = false;
                    break;

                case GameState.Cutscene:
                    Time.timeScale = 1f;
                    if (FirstPersonController.Instance != null)
                        FirstPersonController.Instance.Freeze();
                    break;

                case GameState.GameOver:
                    Time.timeScale = 0f;
                    break;

                case GameState.Chase:
                    Time.timeScale = 1f;
                    PlayChaseMusic();
                    break;
            }
        }

        public void PauseGame()
        {
            if (currentState == GameState.Playing)
            {
                SetGameState(GameState.Paused);
            }
        }

        public void ResumeGame()
        {
            if (currentState == GameState.Paused)
            {
                SetGameState(GameState.Playing);
            }
        }

        public void GameOver()
        {
            SetGameState(GameState.GameOver);
            StartCoroutine(GameOverSequence());
        }

        private IEnumerator GameOverSequence()
        {
            yield return new WaitForSecondsRealtime(2f);
            Time.timeScale = 1f;
            SceneManager.LoadScene(titleScreenScene);
        }

        public void RestartGame()
        {
            Time.timeScale = 1f;
            currentChapter = 0;
            collectedNotes.Clear();
            triggeredEvents.Clear();
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            SetGameState(GameState.Playing);
        }

        public void ReturnToTitle()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(titleScreenScene);
        }

        #region Chapter System

        public void AdvanceChapter()
        {
            currentChapter++;
            OnChapterChanged?.Invoke(currentChapter);
            SaveProgress();

            if (storyData != null && currentChapter < storyData.chapters.Length)
            {
                StartCoroutine(PlayChapterIntro(storyData.chapters[currentChapter]));
            }
        }

        private IEnumerator PlayChapterIntro(ChapterData chapter)
        {
            SetGameState(GameState.Cutscene);

            // Display chapter title
            if (GameUI.Instance != null)
            {
                GameUI.Instance.ShowChapterTitle(chapter.chapterName, chapter.chapterSubtitle);
            }

            yield return new WaitForSeconds(4f);

            SetGameState(GameState.Playing);
            if (FirstPersonController.Instance != null)
                FirstPersonController.Instance.Unfreeze();
        }

        #endregion

        #region Note Collection

        public void CollectNote(string noteId)
        {
            if (!collectedNotes.Contains(noteId))
            {
                collectedNotes.Add(noteId);
                OnNoteCollected?.Invoke(noteId);
                SaveProgress();

                // Check for chapter advancement
                CheckChapterProgress();
            }
        }

        public bool HasCollectedNote(string noteId)
        {
            return collectedNotes.Contains(noteId);
        }

        private void CheckChapterProgress()
        {
            if (storyData == null) return;

            var currentChapterData = storyData.chapters[currentChapter];
            if (currentChapterData.requiredNotes.Length > 0)
            {
                bool allCollected = true;
                foreach (var noteId in currentChapterData.requiredNotes)
                {
                    if (!collectedNotes.Contains(noteId))
                    {
                        allCollected = false;
                        break;
                    }
                }

                if (allCollected)
                {
                    AdvanceChapter();
                }
            }
        }

        #endregion

        #region Event System

        public void TriggerEvent(string eventId)
        {
            if (!triggeredEvents.Contains(eventId))
            {
                triggeredEvents.Add(eventId);
                ProcessEvent(eventId);
            }
        }

        public bool HasTriggeredEvent(string eventId)
        {
            return triggeredEvents.Contains(eventId);
        }

        private void ProcessEvent(string eventId)
        {
            // Process specific story events
            switch (eventId)
            {
                case "first_scare":
                    if (PlayerHealth.Instance != null)
                        PlayerHealth.Instance.DrainSanity(20f);
                    break;

                case "entity_appears":
                    SetGameState(GameState.Chase);
                    break;

                case "entity_gone":
                    SetGameState(GameState.Playing);
                    PlayNormalAmbience();
                    break;

                case "ending_good":
                case "ending_bad":
                    StartCoroutine(PlayEnding(eventId));
                    break;
            }
        }

        private IEnumerator PlayEnding(string endingType)
        {
            SetGameState(GameState.Cutscene);

            if (GameUI.Instance != null)
            {
                string endingText = endingType == "ending_good" ?
                    "You escaped... but will the memories ever fade?" :
                    "The darkness has claimed another soul...";

                GameUI.Instance.ShowEndingText(endingText);
            }

            yield return new WaitForSeconds(5f);

            PlayerPrefs.DeleteKey("SaveExists");
            PlayerPrefs.Save();

            ReturnToTitle();
        }

        #endregion

        #region Audio

        public void PlayChaseMusic()
        {
            if (musicSource != null && chaseMusic != null)
            {
                musicSource.clip = chaseMusic;
                musicSource.loop = true;
                musicSource.Play();
            }

            if (ambientSource != null && scaryAmbience != null)
            {
                ambientSource.clip = scaryAmbience;
            }
        }

        public void PlayNormalAmbience()
        {
            if (musicSource != null)
            {
                musicSource.Stop();
            }

            if (ambientSource != null && normalAmbience != null)
            {
                ambientSource.clip = normalAmbience;
                ambientSource.Play();
            }
        }

        public void PlayScaryAmbience()
        {
            if (ambientSource != null && scaryAmbience != null)
            {
                ambientSource.clip = scaryAmbience;
                ambientSource.Play();
            }
        }

        #endregion

        #region Save/Load

        public void SaveProgress()
        {
            PlayerPrefs.SetInt("SaveExists", 1);
            PlayerPrefs.SetInt("CurrentChapter", currentChapter);
            PlayerPrefs.SetString("CollectedNotes", string.Join(",", collectedNotes));
            PlayerPrefs.SetString("TriggeredEvents", string.Join(",", triggeredEvents));
            PlayerPrefs.Save();
        }

        public void LoadProgress()
        {
            if (PlayerPrefs.HasKey("SaveExists"))
            {
                currentChapter = PlayerPrefs.GetInt("CurrentChapter", 0);

                string notesStr = PlayerPrefs.GetString("CollectedNotes", "");
                if (!string.IsNullOrEmpty(notesStr))
                {
                    collectedNotes = new List<string>(notesStr.Split(','));
                }

                string eventsStr = PlayerPrefs.GetString("TriggeredEvents", "");
                if (!string.IsNullOrEmpty(eventsStr))
                {
                    triggeredEvents = new List<string>(eventsStr.Split(','));
                }
            }
        }

        #endregion

        private void Update()
        {
            // Pause handling
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (currentState == GameState.Playing)
                {
                    PauseGame();
                }
                else if (currentState == GameState.Paused)
                {
                    ResumeGame();
                }
            }
        }
    }

    public enum GameState
    {
        Playing,
        Paused,
        Cutscene,
        GameOver,
        Chase
    }
}
