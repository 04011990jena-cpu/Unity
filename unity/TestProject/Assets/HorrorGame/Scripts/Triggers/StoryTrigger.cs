using UnityEngine;
using HorrorGame.Player;

namespace HorrorGame.Triggers
{
    public class StoryTrigger : MonoBehaviour
    {
        [Header("Trigger Settings")]
        [SerializeField] private string eventId;
        [SerializeField] private bool oneTimeOnly = true;
        [SerializeField] private string requiredEvent = "";

        [Header("Conditions")]
        [SerializeField] private int requiredChapter = -1;
        [SerializeField] private string[] requiredNotes;

        [Header("Actions")]
        [SerializeField] private bool advanceChapter = false;
        [SerializeField] private bool activateEntity = false;
        [SerializeField] private bool deactivateEntity = false;
        [SerializeField] private GameObject[] objectsToActivate;
        [SerializeField] private GameObject[] objectsToDeactivate;

        [Header("Audio")]
        [SerializeField] private AudioClip triggerSound;

        [Header("Dialogue")]
        [SerializeField] private string[] dialogueLines;
        [SerializeField] private float dialogueDelay = 3f;

        private bool hasTriggered = false;
        private AudioSource audioSource;

        private void Awake()
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null && triggerSound != null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player")) return;
            if (hasTriggered && oneTimeOnly) return;

            if (CheckConditions())
            {
                TriggerEvent();
            }
        }

        private bool CheckConditions()
        {
            if (HorrorGameManager.Instance == null) return true;

            // Check required event
            if (!string.IsNullOrEmpty(requiredEvent))
            {
                if (!HorrorGameManager.Instance.HasTriggeredEvent(requiredEvent))
                {
                    return false;
                }
            }

            // Check chapter
            if (requiredChapter >= 0)
            {
                if (HorrorGameManager.Instance.CurrentChapter < requiredChapter)
                {
                    return false;
                }
            }

            // Check required notes
            if (requiredNotes != null && requiredNotes.Length > 0)
            {
                foreach (var noteId in requiredNotes)
                {
                    if (!HorrorGameManager.Instance.HasCollectedNote(noteId))
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        private void TriggerEvent()
        {
            hasTriggered = true;

            // Register event
            if (!string.IsNullOrEmpty(eventId) && HorrorGameManager.Instance != null)
            {
                HorrorGameManager.Instance.TriggerEvent(eventId);
            }

            // Play sound
            if (triggerSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(triggerSound);
            }

            // Advance chapter
            if (advanceChapter && HorrorGameManager.Instance != null)
            {
                HorrorGameManager.Instance.AdvanceChapter();
            }

            // Entity control
            if (activateEntity || deactivateEntity)
            {
                Horror.HorrorEntity entity = FindObjectOfType<Horror.HorrorEntity>();
                if (entity != null)
                {
                    if (activateEntity) entity.Activate();
                    if (deactivateEntity) entity.Deactivate();
                }
            }

            // Activate objects
            if (objectsToActivate != null)
            {
                foreach (var obj in objectsToActivate)
                {
                    if (obj != null) obj.SetActive(true);
                }
            }

            // Deactivate objects
            if (objectsToDeactivate != null)
            {
                foreach (var obj in objectsToDeactivate)
                {
                    if (obj != null) obj.SetActive(false);
                }
            }

            // Show dialogue
            if (dialogueLines != null && dialogueLines.Length > 0)
            {
                StartCoroutine(ShowDialogue());
            }

            // Destroy if one-time
            if (oneTimeOnly)
            {
                Destroy(gameObject, 1f);
            }
        }

        private System.Collections.IEnumerator ShowDialogue()
        {
            foreach (var line in dialogueLines)
            {
                if (UI.GameUI.Instance != null)
                {
                    UI.GameUI.Instance.ShowMessage(line);
                }
                yield return new WaitForSeconds(dialogueDelay);
            }
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = hasTriggered ? Color.gray : Color.green;
            Gizmos.DrawWireCube(transform.position, transform.localScale);
        }
    }
}
