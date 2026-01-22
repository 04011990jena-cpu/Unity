using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace HorrorGame.Utility
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Audio Sources")]
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource ambientSource;
        [SerializeField] private AudioSource sfxSource;

        [Header("Settings")]
        [SerializeField] private float masterVolume = 1f;
        [SerializeField] private float musicVolume = 0.7f;
        [SerializeField] private float sfxVolume = 1f;
        [SerializeField] private float ambientVolume = 0.8f;

        [Header("Fade Settings")]
        [SerializeField] private float defaultFadeDuration = 1f;

        private Dictionary<string, AudioClip> loadedClips = new Dictionary<string, AudioClip>();
        private Coroutine musicFadeCoroutine;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                InitializeAudioSources();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            LoadVolumeSettings();
        }

        private void InitializeAudioSources()
        {
            if (musicSource == null)
            {
                GameObject musicObj = new GameObject("MusicSource");
                musicObj.transform.SetParent(transform);
                musicSource = musicObj.AddComponent<AudioSource>();
                musicSource.loop = true;
                musicSource.playOnAwake = false;
            }

            if (ambientSource == null)
            {
                GameObject ambientObj = new GameObject("AmbientSource");
                ambientObj.transform.SetParent(transform);
                ambientSource = ambientObj.AddComponent<AudioSource>();
                ambientSource.loop = true;
                ambientSource.playOnAwake = false;
            }

            if (sfxSource == null)
            {
                GameObject sfxObj = new GameObject("SFXSource");
                sfxObj.transform.SetParent(transform);
                sfxSource = sfxObj.AddComponent<AudioSource>();
                sfxSource.playOnAwake = false;
            }
        }

        #region Volume Control

        public void SetMasterVolume(float volume)
        {
            masterVolume = Mathf.Clamp01(volume);
            AudioListener.volume = masterVolume;
            SaveVolumeSettings();
        }

        public void SetMusicVolume(float volume)
        {
            musicVolume = Mathf.Clamp01(volume);
            musicSource.volume = musicVolume;
            SaveVolumeSettings();
        }

        public void SetSFXVolume(float volume)
        {
            sfxVolume = Mathf.Clamp01(volume);
            sfxSource.volume = sfxVolume;
            SaveVolumeSettings();
        }

        public void SetAmbientVolume(float volume)
        {
            ambientVolume = Mathf.Clamp01(volume);
            ambientSource.volume = ambientVolume;
            SaveVolumeSettings();
        }

        private void LoadVolumeSettings()
        {
            masterVolume = PlayerPrefs.GetFloat("MasterVolume", 1f);
            musicVolume = PlayerPrefs.GetFloat("MusicVolume", 0.7f);
            sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 1f);
            ambientVolume = PlayerPrefs.GetFloat("AmbientVolume", 0.8f);

            AudioListener.volume = masterVolume;
            musicSource.volume = musicVolume;
            sfxSource.volume = sfxVolume;
            ambientSource.volume = ambientVolume;
        }

        private void SaveVolumeSettings()
        {
            PlayerPrefs.SetFloat("MasterVolume", masterVolume);
            PlayerPrefs.SetFloat("MusicVolume", musicVolume);
            PlayerPrefs.SetFloat("SFXVolume", sfxVolume);
            PlayerPrefs.SetFloat("AmbientVolume", ambientVolume);
            PlayerPrefs.Save();
        }

        #endregion

        #region Music

        public void PlayMusic(AudioClip clip, bool fade = true)
        {
            if (clip == null) return;

            if (fade)
            {
                if (musicFadeCoroutine != null)
                    StopCoroutine(musicFadeCoroutine);

                musicFadeCoroutine = StartCoroutine(CrossfadeMusic(clip));
            }
            else
            {
                musicSource.clip = clip;
                musicSource.Play();
            }
        }

        public void StopMusic(bool fade = true)
        {
            if (fade)
            {
                StartCoroutine(FadeOutMusic());
            }
            else
            {
                musicSource.Stop();
            }
        }

        private IEnumerator CrossfadeMusic(AudioClip newClip)
        {
            // Fade out current
            float startVolume = musicSource.volume;
            float elapsed = 0f;

            while (elapsed < defaultFadeDuration)
            {
                elapsed += Time.deltaTime;
                musicSource.volume = Mathf.Lerp(startVolume, 0, elapsed / defaultFadeDuration);
                yield return null;
            }

            // Switch clip
            musicSource.clip = newClip;
            musicSource.Play();

            // Fade in
            elapsed = 0f;
            while (elapsed < defaultFadeDuration)
            {
                elapsed += Time.deltaTime;
                musicSource.volume = Mathf.Lerp(0, musicVolume, elapsed / defaultFadeDuration);
                yield return null;
            }

            musicSource.volume = musicVolume;
        }

        private IEnumerator FadeOutMusic()
        {
            float startVolume = musicSource.volume;
            float elapsed = 0f;

            while (elapsed < defaultFadeDuration)
            {
                elapsed += Time.deltaTime;
                musicSource.volume = Mathf.Lerp(startVolume, 0, elapsed / defaultFadeDuration);
                yield return null;
            }

            musicSource.Stop();
            musicSource.volume = musicVolume;
        }

        #endregion

        #region Ambient

        public void PlayAmbient(AudioClip clip)
        {
            if (clip == null) return;

            ambientSource.clip = clip;
            ambientSource.loop = true;
            ambientSource.Play();
        }

        public void StopAmbient()
        {
            ambientSource.Stop();
        }

        public void CrossfadeAmbient(AudioClip newClip)
        {
            StartCoroutine(CrossfadeAmbientCoroutine(newClip));
        }

        private IEnumerator CrossfadeAmbientCoroutine(AudioClip newClip)
        {
            float startVolume = ambientSource.volume;
            float elapsed = 0f;

            while (elapsed < defaultFadeDuration)
            {
                elapsed += Time.deltaTime;
                ambientSource.volume = Mathf.Lerp(startVolume, 0, elapsed / defaultFadeDuration);
                yield return null;
            }

            ambientSource.clip = newClip;
            ambientSource.Play();

            elapsed = 0f;
            while (elapsed < defaultFadeDuration)
            {
                elapsed += Time.deltaTime;
                ambientSource.volume = Mathf.Lerp(0, ambientVolume, elapsed / defaultFadeDuration);
                yield return null;
            }
        }

        #endregion

        #region SFX

        public void PlaySFX(AudioClip clip, float volumeScale = 1f)
        {
            if (clip == null) return;
            sfxSource.PlayOneShot(clip, volumeScale * sfxVolume);
        }

        public void PlaySFXAtPosition(AudioClip clip, Vector3 position, float volumeScale = 1f)
        {
            if (clip == null) return;
            AudioSource.PlayClipAtPoint(clip, position, volumeScale * sfxVolume * masterVolume);
        }

        public AudioSource PlaySFXLooped(AudioClip clip, float volumeScale = 1f)
        {
            if (clip == null) return null;

            GameObject tempObj = new GameObject("TempAudio");
            AudioSource tempSource = tempObj.AddComponent<AudioSource>();
            tempSource.clip = clip;
            tempSource.volume = volumeScale * sfxVolume;
            tempSource.loop = true;
            tempSource.Play();

            return tempSource;
        }

        #endregion

        #region Utility

        public void PauseAll()
        {
            musicSource.Pause();
            ambientSource.Pause();
        }

        public void ResumeAll()
        {
            musicSource.UnPause();
            ambientSource.UnPause();
        }

        public void StopAll()
        {
            musicSource.Stop();
            ambientSource.Stop();
            sfxSource.Stop();
        }

        #endregion
    }
}
