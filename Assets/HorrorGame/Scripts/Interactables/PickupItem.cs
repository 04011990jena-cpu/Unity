using UnityEngine;
using HorrorGame.Player;

namespace HorrorGame.Interactables
{
    public enum ItemType
    {
        Key,
        Flashlight,
        Battery,
        HealthKit,
        SanityPill,
        QuestItem
    }

    public class PickupItem : InteractableBase
    {
        [Header("Item Settings")]
        [SerializeField] private string itemId;
        [SerializeField] private string itemName;
        [SerializeField] private ItemType itemType;
        [SerializeField] private Sprite itemIcon;

        [Header("Effects")]
        [SerializeField] private float healthRestore = 0f;
        [SerializeField] private float sanityRestore = 0f;
        [SerializeField] private float batteryRestore = 0f;

        [Header("Pickup Settings")]
        [SerializeField] private AudioClip pickupSound;
        [SerializeField] private bool showPickupMessage = true;

        [Header("Visual")]
        [SerializeField] private bool rotateOnGround = true;
        [SerializeField] private float rotationSpeed = 30f;
        [SerializeField] private bool bobUpAndDown = true;
        [SerializeField] private float bobSpeed = 2f;
        [SerializeField] private float bobHeight = 0.1f;

        private Vector3 startPosition;

        protected override void Awake()
        {
            base.Awake();
            singleUse = true;

            if (string.IsNullOrEmpty(interactionPrompt))
            {
                interactionPrompt = $"Press E to pick up {itemName}";
            }

            startPosition = transform.position;
        }

        private void Update()
        {
            if (rotateOnGround)
            {
                transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
            }

            if (bobUpAndDown)
            {
                float newY = startPosition.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
                transform.position = new Vector3(transform.position.x, newY, transform.position.z);
            }
        }

        protected override void OnInteract(FirstPersonController player)
        {
            // Play pickup sound
            if (pickupSound != null)
            {
                AudioSource.PlayClipAtPoint(pickupSound, transform.position);
            }

            // Apply immediate effects
            ApplyEffects(player);

            // Add to inventory if applicable
            AddToInventory();

            // Show message
            if (showPickupMessage && GameUI.Instance != null)
            {
                GameUI.Instance.ShowMessage($"Picked up: {itemName}");
            }

            // Destroy the item
            Destroy(gameObject);
        }

        private void ApplyEffects(FirstPersonController player)
        {
            PlayerHealth health = player.GetComponent<PlayerHealth>();

            if (health != null)
            {
                if (healthRestore > 0)
                {
                    health.Heal(healthRestore);
                }

                if (sanityRestore > 0)
                {
                    health.RestoreSanity(sanityRestore);
                }
            }

            if (batteryRestore > 0 && Flashlight.Instance != null)
            {
                Flashlight.Instance.AddBattery(batteryRestore);
            }
        }

        private void AddToInventory()
        {
            if (PlayerInventory.Instance == null) return;

            switch (itemType)
            {
                case ItemType.Key:
                case ItemType.QuestItem:
                    PlayerInventory.Instance.AddItem(itemId, itemName, itemIcon);
                    break;

                case ItemType.Flashlight:
                    PlayerInventory.Instance.AddItem("flashlight", "Flashlight", itemIcon);
                    if (Flashlight.Instance != null)
                    {
                        Flashlight.Instance.Enable();
                    }
                    break;

                case ItemType.Battery:
                    // Already handled in ApplyEffects
                    break;

                case ItemType.HealthKit:
                case ItemType.SanityPill:
                    // Immediate use items, already handled in ApplyEffects
                    break;
            }
        }
    }
}
