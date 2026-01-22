using UnityEngine;
using HorrorGame.Player;
using HorrorGame.Story;

namespace HorrorGame.Interactables
{
    public class CollectibleNote : InteractableBase
    {
        [Header("Note Settings")]
        [SerializeField] private string noteId;
        [SerializeField] private string noteTitle;
        [TextArea(5, 15)]
        [SerializeField] private string noteContent;

        [Header("Note Display")]
        [SerializeField] private Sprite noteImage;
        [SerializeField] private AudioClip paperSound;
        [SerializeField] private AudioClip readingAmbience;

        [Header("Pickup Behavior")]
        [SerializeField] private bool destroyOnPickup = true;
        [SerializeField] private bool canReread = true;

        [Header("Story Trigger")]
        [SerializeField] private string triggerEventOnRead = "";

        private bool hasBeenRead = false;

        protected override void Awake()
        {
            base.Awake();
            singleUse = !canReread;

            if (string.IsNullOrEmpty(interactionPrompt))
            {
                interactionPrompt = "Press E to read note";
            }
        }

        private void Start()
        {
            // Check if already collected
            if (HorrorGameManager.Instance != null && HorrorGameManager.Instance.HasCollectedNote(noteId))
            {
                if (destroyOnPickup)
                {
                    Destroy(gameObject);
                }
                else
                {
                    hasBeenRead = true;
                }
            }
        }

        protected override void OnInteract(FirstPersonController player)
        {
            // Play paper sound
            if (paperSound != null)
            {
                audioSource.PlayOneShot(paperSound);
            }

            // Show the note UI
            if (GameUI.Instance != null)
            {
                GameUI.Instance.ShowNote(noteTitle, noteContent, noteImage, OnNoteClosed);
            }

            // Freeze player while reading
            player.Freeze();

            // Play reading ambience
            if (readingAmbience != null && !audioSource.isPlaying)
            {
                audioSource.clip = readingAmbience;
                audioSource.loop = true;
                audioSource.Play();
            }

            // Register collection
            if (!hasBeenRead)
            {
                hasBeenRead = true;

                if (HorrorGameManager.Instance != null)
                {
                    HorrorGameManager.Instance.CollectNote(noteId);
                }

                // Trigger event
                if (!string.IsNullOrEmpty(triggerEventOnRead))
                {
                    if (HorrorGameManager.Instance != null)
                    {
                        HorrorGameManager.Instance.TriggerEvent(triggerEventOnRead);
                    }
                }
            }
        }

        private void OnNoteClosed()
        {
            // Stop reading ambience
            if (audioSource.isPlaying && audioSource.clip == readingAmbience)
            {
                audioSource.Stop();
            }

            // Unfreeze player
            if (FirstPersonController.Instance != null)
            {
                FirstPersonController.Instance.Unfreeze();
            }

            // Destroy note if configured
            if (destroyOnPickup && hasBeenRead)
            {
                Destroy(gameObject, 0.1f);
            }
        }

        // Helper method to set up note from story data
        public void SetupFromNoteData(NoteData data)
        {
            noteId = data.noteId;
            noteTitle = data.noteTitle;
            noteContent = data.noteContent;
            noteImage = data.noteImage;

            if (data.readingAudio != null)
            {
                readingAmbience = data.readingAudio;
            }
        }

        // Helper method to set up note from default story
        public void SetupFromDefaultStory(string id)
        {
            foreach (var note in DefaultStory.Notes)
            {
                if (note.Id == id)
                {
                    noteId = note.Id;
                    noteTitle = note.Title;
                    noteContent = note.Content;
                    return;
                }
            }
            Debug.LogWarning($"Note with ID '{id}' not found in DefaultStory");
        }
    }
}
