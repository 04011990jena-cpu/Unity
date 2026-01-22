using UnityEngine;
using System.Collections.Generic;

namespace HorrorGame.Player
{
    public class PlayerInventory : MonoBehaviour
    {
        public static PlayerInventory Instance { get; private set; }

        [System.Serializable]
        public class InventoryItem
        {
            public string id;
            public string displayName;
            public Sprite icon;
            public int quantity;

            public InventoryItem(string id, string name, Sprite icon, int qty = 1)
            {
                this.id = id;
                this.displayName = name;
                this.icon = icon;
                this.quantity = qty;
            }
        }

        [SerializeField] private int maxSlots = 10;
        [SerializeField] private List<InventoryItem> items = new List<InventoryItem>();

        public List<InventoryItem> Items => items;
        public int MaxSlots => maxSlots;

        public delegate void InventoryChangedHandler();
        public event InventoryChangedHandler OnInventoryChanged;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        public bool AddItem(string id, string name, Sprite icon, int quantity = 1)
        {
            // Check if item already exists
            InventoryItem existing = items.Find(i => i.id == id);
            if (existing != null)
            {
                existing.quantity += quantity;
                OnInventoryChanged?.Invoke();
                return true;
            }

            // Check if inventory is full
            if (items.Count >= maxSlots)
            {
                if (GameUI.Instance != null)
                {
                    GameUI.Instance.ShowMessage("Inventory full!");
                }
                return false;
            }

            // Add new item
            items.Add(new InventoryItem(id, name, icon, quantity));
            OnInventoryChanged?.Invoke();
            return true;
        }

        public bool RemoveItem(string id, int quantity = 1)
        {
            InventoryItem item = items.Find(i => i.id == id);
            if (item == null) return false;

            item.quantity -= quantity;

            if (item.quantity <= 0)
            {
                items.Remove(item);
            }

            OnInventoryChanged?.Invoke();
            return true;
        }

        public bool HasItem(string id)
        {
            return items.Exists(i => i.id == id && i.quantity > 0);
        }

        public int GetItemQuantity(string id)
        {
            InventoryItem item = items.Find(i => i.id == id);
            return item?.quantity ?? 0;
        }

        public void Clear()
        {
            items.Clear();
            OnInventoryChanged?.Invoke();
        }
    }
}
