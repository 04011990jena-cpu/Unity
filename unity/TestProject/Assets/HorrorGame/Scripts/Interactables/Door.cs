using UnityEngine;
using System.Collections;
using HorrorGame.Player;

namespace HorrorGame.Interactables
{
    public class Door : InteractableBase
    {
        [Header("Door Settings")]
        [SerializeField] private bool isLocked = false;
        [SerializeField] private string requiredKeyId = "";
        [SerializeField] private bool startsOpen = false;

        [Header("Animation")]
        [SerializeField] private float openAngle = 90f;
        [SerializeField] private float openSpeed = 2f;
        [SerializeField] private bool openInward = true;
        [SerializeField] private Transform pivotPoint;

        [Header("Audio")]
        [SerializeField] private AudioClip openSound;
        [SerializeField] private AudioClip closeSound;
        [SerializeField] private AudioClip lockedSound;
        [SerializeField] private AudioClip unlockSound;
        [SerializeField] private AudioClip creakSound;

        [Header("Events")]
        [SerializeField] private string triggerEventOnOpen = "";

        private bool isOpen;
        private bool isAnimating;
        private Quaternion closedRotation;
        private Quaternion openRotation;

        protected override void Awake()
        {
            base.Awake();

            if (pivotPoint == null)
            {
                pivotPoint = transform;
            }

            closedRotation = pivotPoint.localRotation;

            float direction = openInward ? -1f : 1f;
            openRotation = closedRotation * Quaternion.Euler(0, openAngle * direction, 0);

            isOpen = startsOpen;
            if (startsOpen)
            {
                pivotPoint.localRotation = openRotation;
            }

            UpdatePrompt();
        }

        private void UpdatePrompt()
        {
            if (isLocked && !string.IsNullOrEmpty(requiredKeyId))
            {
                interactionPrompt = "Locked - Requires key";
            }
            else
            {
                interactionPrompt = isOpen ? "Press E to close" : "Press E to open";
            }
        }

        protected override void OnInteract(FirstPersonController player)
        {
            if (isAnimating) return;

            if (isLocked)
            {
                if (!string.IsNullOrEmpty(requiredKeyId) && PlayerInventory.Instance != null)
                {
                    if (PlayerInventory.Instance.HasItem(requiredKeyId))
                    {
                        Unlock();
                        PlayerInventory.Instance.RemoveItem(requiredKeyId);
                        return;
                    }
                }

                if (lockedSound != null)
                {
                    audioSource.PlayOneShot(lockedSound);
                }

                if (GameUI.Instance != null)
                {
                    GameUI.Instance.ShowMessage("The door is locked.");
                }
                return;
            }

            ToggleDoor();
        }

        public void Unlock()
        {
            isLocked = false;

            if (unlockSound != null)
            {
                audioSource.PlayOneShot(unlockSound);
            }

            if (GameUI.Instance != null)
            {
                GameUI.Instance.ShowMessage("Door unlocked!");
            }

            UpdatePrompt();
        }

        public void Lock()
        {
            isLocked = true;
            UpdatePrompt();
        }

        public void ToggleDoor()
        {
            if (isOpen)
            {
                CloseDoor();
            }
            else
            {
                OpenDoor();
            }
        }

        public void OpenDoor()
        {
            if (isOpen || isAnimating) return;
            StartCoroutine(AnimateDoor(true));
        }

        public void CloseDoor()
        {
            if (!isOpen || isAnimating) return;
            StartCoroutine(AnimateDoor(false));
        }

        private IEnumerator AnimateDoor(bool opening)
        {
            isAnimating = true;

            AudioClip soundToPlay = opening ? openSound : closeSound;
            if (soundToPlay != null)
            {
                audioSource.PlayOneShot(soundToPlay);
            }

            // Random creak
            if (creakSound != null && Random.value > 0.5f)
            {
                audioSource.PlayOneShot(creakSound, 0.5f);
            }

            Quaternion startRot = pivotPoint.localRotation;
            Quaternion endRot = opening ? openRotation : closedRotation;

            float elapsed = 0f;
            float duration = 1f / openSpeed;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                t = t * t * (3f - 2f * t); // Smoothstep

                pivotPoint.localRotation = Quaternion.Slerp(startRot, endRot, t);
                yield return null;
            }

            pivotPoint.localRotation = endRot;
            isOpen = opening;
            isAnimating = false;

            UpdatePrompt();

            // Trigger event
            if (opening && !string.IsNullOrEmpty(triggerEventOnOpen))
            {
                if (HorrorGameManager.Instance != null)
                {
                    HorrorGameManager.Instance.TriggerEvent(triggerEventOnOpen);
                }
            }
        }

        public void SetLocked(bool locked, string keyId = "")
        {
            isLocked = locked;
            requiredKeyId = keyId;
            UpdatePrompt();
        }
    }
}
