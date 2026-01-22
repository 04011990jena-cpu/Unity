using UnityEngine;
using System.Collections;
using HorrorGame.Player;
using HorrorGame.Horror;

namespace HorrorGame.Interactables
{
    public class HidingSpot : InteractableBase
    {
        [Header("Hiding Settings")]
        [SerializeField] private Transform hidePosition;
        [SerializeField] private Transform exitPosition;
        [SerializeField] private float hideTransitionTime = 0.5f;

        [Header("Camera")]
        [SerializeField] private Transform hiddenCameraPosition;
        [SerializeField] private float cameraFOVWhenHiding = 40f;

        [Header("Audio")]
        [SerializeField] private AudioClip enterSound;
        [SerializeField] private AudioClip exitSound;
        [SerializeField] private AudioClip breathingSound;

        [Header("Visibility")]
        [SerializeField] private bool canBeSeen = false;
        [SerializeField] private float detectionChance = 0.3f;

        private bool isPlayerHiding = false;
        private Vector3 originalPlayerPosition;
        private Quaternion originalPlayerRotation;
        private float originalFOV;
        private AudioSource breathingSource;

        protected override void Awake()
        {
            base.Awake();

            if (hidePosition == null)
            {
                hidePosition = transform;
            }

            if (exitPosition == null)
            {
                exitPosition = transform;
            }

            // Setup breathing audio
            breathingSource = gameObject.AddComponent<AudioSource>();
            breathingSource.loop = true;
            breathingSource.spatialBlend = 0f;
            breathingSource.playOnAwake = false;

            interactionPrompt = "Press E to hide";
        }

        private void Update()
        {
            if (isPlayerHiding && Input.GetKeyDown(KeyCode.E))
            {
                ExitHiding();
            }

            // Check if entity is near while hiding
            if (isPlayerHiding && canBeSeen)
            {
                CheckForEntityDetection();
            }
        }

        protected override void OnInteract(FirstPersonController player)
        {
            if (!isPlayerHiding)
            {
                EnterHiding(player);
            }
        }

        private void EnterHiding(FirstPersonController player)
        {
            isPlayerHiding = true;

            // Store original position
            originalPlayerPosition = player.transform.position;
            originalPlayerRotation = player.transform.rotation;
            originalFOV = Camera.main.fieldOfView;

            // Disable player movement
            player.Freeze();

            // Play sound
            if (enterSound != null)
            {
                audioSource.PlayOneShot(enterSound);
            }

            // Move player
            StartCoroutine(MoveToHidingSpot(player));

            // Update prompt
            interactionPrompt = "Press E to leave hiding spot";

            // Start breathing
            if (breathingSound != null)
            {
                breathingSource.clip = breathingSound;
                breathingSource.Play();
            }

            // Notify game
            if (HorrorGameManager.Instance != null)
            {
                HorrorGameManager.Instance.TriggerEvent("player_hiding");
            }
        }

        private IEnumerator MoveToHidingSpot(FirstPersonController player)
        {
            float elapsed = 0f;
            Vector3 startPos = player.transform.position;
            Quaternion startRot = player.transform.rotation;

            Camera cam = Camera.main;
            float startFOV = cam.fieldOfView;

            while (elapsed < hideTransitionTime)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / hideTransitionTime;
                t = t * t * (3f - 2f * t); // Smoothstep

                player.transform.position = Vector3.Lerp(startPos, hidePosition.position, t);
                player.transform.rotation = Quaternion.Slerp(startRot, hidePosition.rotation, t);
                cam.fieldOfView = Mathf.Lerp(startFOV, cameraFOVWhenHiding, t);

                yield return null;
            }

            player.transform.position = hidePosition.position;
            player.transform.rotation = hidePosition.rotation;
        }

        private void ExitHiding()
        {
            if (!isPlayerHiding) return;

            isPlayerHiding = false;

            FirstPersonController player = FirstPersonController.Instance;
            if (player == null) return;

            // Play sound
            if (exitSound != null)
            {
                audioSource.PlayOneShot(exitSound);
            }

            // Stop breathing
            breathingSource.Stop();

            // Move player out
            StartCoroutine(MoveOutOfHidingSpot(player));

            // Update prompt
            interactionPrompt = "Press E to hide";
        }

        private IEnumerator MoveOutOfHidingSpot(FirstPersonController player)
        {
            float elapsed = 0f;
            Vector3 startPos = player.transform.position;
            Quaternion startRot = player.transform.rotation;

            Camera cam = Camera.main;
            float startFOV = cam.fieldOfView;

            while (elapsed < hideTransitionTime)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / hideTransitionTime;
                t = t * t * (3f - 2f * t);

                player.transform.position = Vector3.Lerp(startPos, exitPosition.position, t);
                player.transform.rotation = Quaternion.Slerp(startRot, exitPosition.rotation, t);
                cam.fieldOfView = Mathf.Lerp(startFOV, originalFOV, t);

                yield return null;
            }

            player.transform.position = exitPosition.position;
            cam.fieldOfView = originalFOV;

            // Re-enable player movement
            player.Unfreeze();
        }

        private void CheckForEntityDetection()
        {
            HorrorEntity entity = FindObjectOfType<HorrorEntity>();
            if (entity == null || !entity.IsChasing) return;

            float distance = Vector3.Distance(transform.position, entity.transform.position);
            if (distance < 3f)
            {
                // Entity is very close - chance of detection
                if (Random.value < detectionChance * Time.deltaTime)
                {
                    // Detected! Force player out
                    ExitHiding();

                    if (GameUI.Instance != null)
                    {
                        GameUI.Instance.ShowMessage("You've been found!");
                    }

                    // Add fear
                    if (FirstPersonController.Instance != null)
                    {
                        FirstPersonController.Instance.AddFear(0.5f);
                    }
                }
            }
        }

        public bool IsPlayerHiding()
        {
            return isPlayerHiding;
        }

        public void ForceExit()
        {
            if (isPlayerHiding)
            {
                ExitHiding();
            }
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.cyan;
            if (hidePosition != null)
            {
                Gizmos.DrawWireSphere(hidePosition.position, 0.3f);
            }

            Gizmos.color = Color.green;
            if (exitPosition != null)
            {
                Gizmos.DrawWireSphere(exitPosition.position, 0.3f);
            }
        }
    }
}
