using UnityEngine;
using System.Collections;

namespace HorrorGame.Horror
{
    [RequireComponent(typeof(Light))]
    public class FlickeringLight : MonoBehaviour
    {
        [Header("Flicker Settings")]
        [SerializeField] private float minIntensity = 0f;
        [SerializeField] private float maxIntensity = 1f;
        [SerializeField] private float flickerSpeed = 0.1f;
        [SerializeField] private float flickerChance = 0.1f;

        [Header("Flicker Pattern")]
        [SerializeField] private FlickerPattern pattern = FlickerPattern.Random;
        [SerializeField] private AnimationCurve customPattern;

        [Header("Audio")]
        [SerializeField] private AudioClip buzzSound;
        [SerializeField] private AudioClip flickerSound;
        [SerializeField] private float audioVolume = 0.3f;

        [Header("Horror Triggers")]
        [SerializeField] private bool canTriggerScareOnFlicker = false;
        [SerializeField] private float scareChance = 0.05f;
        [SerializeField] private GameObject[] scareObjects;

        private Light targetLight;
        private AudioSource audioSource;
        private float baseIntensity;
        private bool isFlickering = false;
        private float flickerTimer = 0f;

        public enum FlickerPattern
        {
            Random,
            Pulse,
            Erratic,
            Custom
        }

        private void Awake()
        {
            targetLight = GetComponent<Light>();
            baseIntensity = targetLight.intensity;

            audioSource = GetComponent<AudioSource>();
            if (audioSource == null && (buzzSound != null || flickerSound != null))
            {
                audioSource = gameObject.AddComponent<AudioSource>();
                audioSource.loop = true;
                audioSource.spatialBlend = 1f;
            }
        }

        private void Start()
        {
            if (buzzSound != null && audioSource != null)
            {
                audioSource.clip = buzzSound;
                audioSource.volume = audioVolume;
                audioSource.Play();
            }

            StartCoroutine(FlickerRoutine());
        }

        private IEnumerator FlickerRoutine()
        {
            while (true)
            {
                switch (pattern)
                {
                    case FlickerPattern.Random:
                        yield return RandomFlicker();
                        break;
                    case FlickerPattern.Pulse:
                        yield return PulseFlicker();
                        break;
                    case FlickerPattern.Erratic:
                        yield return ErraticFlicker();
                        break;
                    case FlickerPattern.Custom:
                        yield return CustomFlicker();
                        break;
                }
            }
        }

        private IEnumerator RandomFlicker()
        {
            yield return new WaitForSeconds(Random.Range(0.5f, 3f));

            if (Random.value < flickerChance)
            {
                int flickerCount = Random.Range(2, 6);
                for (int i = 0; i < flickerCount; i++)
                {
                    targetLight.intensity = Random.Range(minIntensity, maxIntensity);
                    PlayFlickerSound();
                    yield return new WaitForSeconds(Random.Range(0.02f, flickerSpeed));
                }

                targetLight.intensity = baseIntensity;
                CheckForScare();
            }
        }

        private IEnumerator PulseFlicker()
        {
            float elapsed = 0f;
            float duration = Random.Range(1f, 3f);

            while (elapsed < duration)
            {
                float t = elapsed / duration;
                float intensity = Mathf.Lerp(minIntensity, maxIntensity, Mathf.Sin(t * Mathf.PI * 4f) * 0.5f + 0.5f);
                targetLight.intensity = intensity;
                elapsed += Time.deltaTime;
                yield return null;
            }

            targetLight.intensity = baseIntensity;
            yield return new WaitForSeconds(Random.Range(2f, 5f));
        }

        private IEnumerator ErraticFlicker()
        {
            yield return new WaitForSeconds(Random.Range(0.1f, 1f));

            if (Random.value < flickerChance * 2f)
            {
                float duration = Random.Range(0.5f, 2f);
                float elapsed = 0f;

                while (elapsed < duration)
                {
                    targetLight.intensity = Random.value > 0.3f ? maxIntensity : minIntensity;
                    float wait = Random.Range(0.01f, 0.1f);
                    elapsed += wait;
                    yield return new WaitForSeconds(wait);
                }

                PlayFlickerSound();
                targetLight.intensity = baseIntensity;
                CheckForScare();
            }
        }

        private IEnumerator CustomFlicker()
        {
            if (customPattern == null || customPattern.length == 0)
            {
                yield return RandomFlicker();
                yield break;
            }

            float duration = customPattern.keys[customPattern.length - 1].time;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                float normalizedTime = elapsed / duration;
                float curveValue = customPattern.Evaluate(normalizedTime);
                targetLight.intensity = Mathf.Lerp(minIntensity, maxIntensity, curveValue);
                elapsed += Time.deltaTime;
                yield return null;
            }

            targetLight.intensity = baseIntensity;
            yield return new WaitForSeconds(Random.Range(3f, 8f));
        }

        private void PlayFlickerSound()
        {
            if (flickerSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(flickerSound, audioVolume);
            }
        }

        private void CheckForScare()
        {
            if (!canTriggerScareOnFlicker || scareObjects == null || scareObjects.Length == 0) return;

            if (Random.value < scareChance)
            {
                GameObject scare = scareObjects[Random.Range(0, scareObjects.Length)];
                if (scare != null)
                {
                    scare.SetActive(true);
                    StartCoroutine(DisableScareAfterDelay(scare, Random.Range(0.5f, 2f)));
                }
            }
        }

        private IEnumerator DisableScareAfterDelay(GameObject obj, float delay)
        {
            yield return new WaitForSeconds(delay);
            if (obj != null)
            {
                obj.SetActive(false);
            }
        }

        public void TriggerIntenseFlicker(float duration)
        {
            StartCoroutine(IntenseFlickerRoutine(duration));
        }

        private IEnumerator IntenseFlickerRoutine(float duration)
        {
            float elapsed = 0f;

            while (elapsed < duration)
            {
                targetLight.intensity = Random.value > 0.3f ? maxIntensity : 0f;
                float wait = Random.Range(0.02f, 0.08f);
                elapsed += wait;
                yield return new WaitForSeconds(wait);
            }

            targetLight.intensity = baseIntensity;
        }

        public void TurnOff()
        {
            StopAllCoroutines();
            targetLight.intensity = 0f;
        }

        public void TurnOn()
        {
            targetLight.intensity = baseIntensity;
            StartCoroutine(FlickerRoutine());
        }
    }
}
