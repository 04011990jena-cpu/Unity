using UnityEngine;
using HorrorGame.Player;

namespace HorrorGame.Interactables
{
    public abstract class InteractableBase : MonoBehaviour, IInteractable
    {
        [Header("Interaction Settings")]
        [SerializeField] protected string interactionPrompt = "Press E to interact";
        [SerializeField] protected bool singleUse = false;
        [SerializeField] protected AudioClip interactionSound;

        [Header("Highlight")]
        [SerializeField] protected bool enableHighlight = true;
        [SerializeField] protected Color highlightColor = new Color(1f, 1f, 0.5f, 1f);

        protected AudioSource audioSource;
        protected bool hasBeenUsed = false;
        protected Renderer objectRenderer;
        protected Color originalColor;

        public string InteractionPrompt => hasBeenUsed && singleUse ? "" : interactionPrompt;

        protected virtual void Awake()
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 1f;

            objectRenderer = GetComponent<Renderer>();
            if (objectRenderer != null)
            {
                originalColor = objectRenderer.material.color;
            }
        }

        public virtual void Interact(FirstPersonController player)
        {
            if (hasBeenUsed && singleUse) return;

            if (interactionSound != null)
            {
                audioSource.PlayOneShot(interactionSound);
            }

            OnInteract(player);

            if (singleUse)
            {
                hasBeenUsed = true;
            }
        }

        protected abstract void OnInteract(FirstPersonController player);

        public virtual void OnLookAt()
        {
            if (enableHighlight && objectRenderer != null && !(hasBeenUsed && singleUse))
            {
                objectRenderer.material.color = highlightColor;
            }
        }

        public virtual void OnLookAway()
        {
            if (enableHighlight && objectRenderer != null)
            {
                objectRenderer.material.color = originalColor;
            }
        }
    }
}
