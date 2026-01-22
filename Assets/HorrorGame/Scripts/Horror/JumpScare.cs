using UnityEngine;
using System.Collections;
using HorrorGame.Player;

namespace HorrorGame.Horror
{
    public class JumpScare : MonoBehaviour
    {
        [Header("Trigger Settings")]
        [SerializeField] private TriggerType triggerType = TriggerType.OnEnter;
        [SerializeField] private bool oneTimeOnly = true;
        [SerializeField] private float triggerDelay = 0f;
        [SerializeField] private string requiredEvent = "";

        [Header("Scare Object")]
        [SerializeField] private GameObject scareObject;
        [SerializeField] private float scareObjectDuration = 2f;
        [SerializeField] private bool destroyScareObject = false;

        [Header("Audio")]
        [SerializeField] private AudioClip scareSound;
        [SerializeField] private float scareVolume = 1f;
        [SerializeField] private AudioClip buildupSound;

        [Header("Visual Effects")]
        [SerializeField] private bool flashScreen = true;
        [SerializeField] private Color flashColor = Color.white;
        [SerializeField] private float flashDuration = 0.1f;
        [SerializeField] private bool shakeCamera = true;
        [SerializeField] private float shakeIntensity = 0.3f;
        [SerializeField] private float shakeDuration = 0.5f;

        [Header("Player Effects")]
        [SerializeField] private float fearIncrease = 0.3f;
        [SerializeField] private float sanityDrain = 15f;
        [SerializeField] private bool freezePlayerDuring = false;

        [Header("Events")]
        [SerializeField] private string triggerEventOnScare = "";

        private bool hasTriggered = false;
        private AudioSource audioSource;

        public enum TriggerType
        {
            OnEnter,
            OnLook,
            OnInteract,
            OnEvent,
            Manual
        }

        private void Awake()
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 0.5f;

            if (scareObject != null)
            {
                scareObject.SetActive(false);
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (triggerType != TriggerType.OnEnter) return;
            if (!other.CompareTag("Player")) return;

            TryTriggerScare();
        }

        private void OnTriggerStay(Collider other)
        {
            if (triggerType != TriggerType.OnLook) return;
            if (!other.CompareTag("Player")) return;

            // Check if player is looking at scare point
            if (FirstPersonController.Instance != null)
            {
                Transform cam = Camera.main.transform;
                Vector3 toScare = (transform.position - cam.position).normalized;
                float dot = Vector3.Dot(cam.forward, toScare);

                if (dot > 0.8f)
                {
                    TryTriggerScare();
                }
            }
        }

        public void TryTriggerScare()
        {
            if (hasTriggered && oneTimeOnly) return;

            // Check for required event
            if (!string.IsNullOrEmpty(requiredEvent))
            {
                if (HorrorGameManager.Instance == null ||
                    !HorrorGameManager.Instance.HasTriggeredEvent(requiredEvent))
                {
                    return;
                }
            }

            StartCoroutine(TriggerScareSequence());
        }

        private IEnumerator TriggerScareSequence()
        {
            hasTriggered = true;

            // Delay before scare
            if (triggerDelay > 0)
            {
                if (buildupSound != null)
                {
                    audioSource.PlayOneShot(buildupSound);
                }
                yield return new WaitForSeconds(triggerDelay);
            }

            // Freeze player if configured
            if (freezePlayerDuring && FirstPersonController.Instance != null)
            {
                FirstPersonController.Instance.CanMove = false;
            }

            // Show scare object
            if (scareObject != null)
            {
                scareObject.SetActive(true);
            }

            // Play scare sound
            if (scareSound != null)
            {
                audioSource.PlayOneShot(scareSound, scareVolume);
            }

            // Screen flash
            if (flashScreen && GameUI.Instance != null)
            {
                GameUI.Instance.FlashScreen(flashColor, flashDuration);
            }

            // Camera shake
            if (shakeCamera)
            {
                StartCoroutine(CameraShake());
            }

            // Apply player effects
            ApplyPlayerEffects();

            // Trigger event
            if (!string.IsNullOrEmpty(triggerEventOnScare) && HorrorGameManager.Instance != null)
            {
                HorrorGameManager.Instance.TriggerEvent(triggerEventOnScare);
            }

            // Wait for scare duration
            yield return new WaitForSeconds(scareObjectDuration);

            // Hide/destroy scare object
            if (scareObject != null)
            {
                if (destroyScareObject)
                {
                    Destroy(scareObject);
                }
                else
                {
                    scareObject.SetActive(false);
                }
            }

            // Unfreeze player
            if (freezePlayerDuring && FirstPersonController.Instance != null)
            {
                FirstPersonController.Instance.CanMove = true;
            }

            // Destroy trigger if one-time
            if (oneTimeOnly)
            {
                Destroy(gameObject);
            }
        }

        private void ApplyPlayerEffects()
        {
            if (FirstPersonController.Instance != null)
            {
                FirstPersonController.Instance.AddFear(fearIncrease);
            }

            if (PlayerHealth.Instance != null)
            {
                PlayerHealth.Instance.DrainSanity(sanityDrain);
            }
        }

        private IEnumerator CameraShake()
        {
            Transform cam = Camera.main?.transform;
            if (cam == null) yield break;

            Vector3 originalPos = cam.localPosition;
            float elapsed = 0f;

            while (elapsed < shakeDuration)
            {
                float x = Random.Range(-1f, 1f) * shakeIntensity;
                float y = Random.Range(-1f, 1f) * shakeIntensity;

                cam.localPosition = originalPos + new Vector3(x, y, 0);

                elapsed += Time.deltaTime;
                yield return null;
            }

            cam.localPosition = originalPos;
        }

        // For manual trigger from other scripts
        public void Trigger()
        {
            if (triggerType == TriggerType.Manual || triggerType == TriggerType.OnEvent)
            {
                TryTriggerScare();
            }
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = hasTriggered ? Color.gray : Color.red;
            Gizmos.DrawWireSphere(transform.position, 0.5f);

            if (scareObject != null)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawLine(transform.position, scareObject.transform.position);
            }
        }
    }
}
