using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

namespace AF
{
    public sealed class InventoryModule : MonoBehaviour
    {
        [Header("Item Catalog")]
        [SerializeField] ItemDefinition[] itemCatalog;

        public const int favoriteSlotCount = 8;
        public int FavoriteSlotCount => favoriteSlotCount;

        readonly Dictionary<ItemDefinition, int> inventory = new();

        readonly HashSet<SpellDefinition> knownSpells = new();

        readonly ItemDefinition[] favorites = new ItemDefinition[favoriteSlotCount];

        public event Action Changed;

        public IReadOnlyDictionary<ItemDefinition, int> Inventory => inventory;
        public IReadOnlyCollection<SpellDefinition> KnownSpells => knownSpells;

        public event Action<ItemDefinition, int> OnItemAdded;

        public WeaponDefinition Weapon
        {
            get;
            private set;
        }

        public ShieldDefinition Shield
        {
            get;
            private set;
        }

        public ArmorDefinition Armor
        {
            get;
            private set;
        }

        public AccessoryDefinition Accessory1
        {
            get;
            private set;
        }

        public AccessoryDefinition Accessory2
        {
            get;
            private set;
        }

        public int GetQuantity(ItemDefinition item)
        {
            if (item == null)
            {
                return 0;
            }

            return inventory.TryGetValue(item, out int quantity) ? quantity : 0;
        }

        public bool HasItem(ItemDefinition item)
        {
            return GetQuantity(item) > 0;
        }

        public bool AddItem(ItemDefinition item, int quantity = 1)
        {
            if (item == null || quantity <= 0)
            {
                return false;
            }

            // We learn spells separately
            if (item is SpellDefinition)
            {
                return false;
            }

            inventory[item] = GetQuantity(item) + quantity;

            if (Array.IndexOf(favorites, item) < 0)
            {
                int freeSlot = Array.FindIndex(favorites, favorite => favorite == null);
                if (freeSlot >= 0)
                {
                    favorites[freeSlot] = item;
                }
            }

            Changed?.Invoke();
            OnItemAdded?.Invoke(item, quantity);
            return true;
        }

        public bool RemoveItem(ItemDefinition item, int quantity = 1)
        {
            if (item == null || quantity <= 0)
            {
                return false;
            }

            int current = GetQuantity(item);
            int equipped = GetEquippedCount(item);

            int availableToRemove = current - equipped;

            if (quantity > availableToRemove)
            {
                return false;
            }

            int remaining = current - quantity;

            if (remaining == 0)
            {
                inventory.Remove(item);

                // Clear favorites if removing the last item of its kind
                for (int i = 0; i < favorites.Length; i++)
                {
                    if (favorites[i] == item)
                    {
                        favorites[i] = null;
                    }
                }
            }
            else
            {
                inventory[item] = remaining;
            }

            Changed?.Invoke();
            return true;
        }

        int GetEquippedCount(ItemDefinition item)
        {
            int count = 0;

            if (Weapon == item)
            {
                count++;
            }

            if (Shield == item)
            {
                count++;
            }

            if (Armor == item)
            {
                count++;
            }

            if (Accessory1 == item)
            {
                count++;
            }

            if (Accessory2 == item)
            {
                count++;
            }

            return count;
        }

        public bool EquipWeapon(WeaponDefinition weapon)
        {
            if (!HasItem(weapon))
            {
                return false;
            }

            Weapon = weapon;
            Changed?.Invoke();
            return true;
        }

        public bool EquipShield(ShieldDefinition shield)
        {
            if (!HasItem(shield))
            {
                return false;
            }

            Shield = shield;
            Changed?.Invoke();
            return true;
        }

        public bool EquipArmor(ArmorDefinition armor)
        {
            if (!HasItem(armor))
            {
                return false;
            }

            Armor = armor;
            Changed?.Invoke();
            return true;
        }

        public bool EquipAccessory(AccessoryDefinition accessory, int slot)
        {
            if (accessory == null)
            {
                return false;
            }

            if (slot != 0 && slot != 1)
            {
                return false;
            }

            int quantity = GetQuantity(accessory);
            if (quantity == 0)
            {
                return false;
            }

            AccessoryDefinition otherAccessory = slot == 0
                ? Accessory2
                : Accessory1;

            bool sameAccessoryInOtherSlot = otherAccessory == accessory;


            if (sameAccessoryInOtherSlot && quantity < 2)
            {
                return false;
            }

            if (slot == 0)
            {
                Accessory1 = accessory;
            }
            else
            {
                Accessory2 = accessory;
            }

            Changed?.Invoke();
            return true;
        }

        public void UnequipWeapon()
        {
            if (Weapon == null)
            {
                return;
            }

            Weapon = null;
            Changed?.Invoke();
        }

        public void UnequipShield()
        {
            if (Shield == null)
            {
                return;
            }

            Shield = null;
            Changed?.Invoke();
        }

        public void UnequipArmor()
        {
            if (Armor == null)
            {
                return;
            }

            Armor = null;
            Changed?.Invoke();
        }

        public void UnequipAccessory(int slot)
        {
            if (slot == 0 && Accessory1 != null)
            {
                Accessory1 = null;
            }
            else if (slot == 1 && Accessory2 != null)
            {
                Accessory2 = null;
            }
            else
            {
                return;
            }

            Changed?.Invoke();
        }

        public bool KnowsSpell(SpellDefinition spell)
        {
            return spell != null && knownSpells.Contains(spell);
        }

        public bool LearnSpell(SpellDefinition spell)
        {
            if (spell == null)
            {
                return false;
            }

            if (!knownSpells.Add(spell))
            {
                return false;
            }

            Changed?.Invoke();
            return true;
        }

        public ItemDefinition GetFavorite(int slot)
        {
            if (!IsValidFavoriteSlot(slot))
            {
                return null;
            }

            return favorites[slot];
        }

        public bool AssignFavorite(int slot, ItemDefinition item)
        {
            if (!IsValidFavoriteSlot(slot))
            {
                return false;
            }

            if (item == null)
            {
                return false;
            }

            if (!IsAvailableForFavorite(item))
            {
                return false;
            }

            favorites[slot] = item;
            Changed?.Invoke();
            return true;
        }

        public bool ClearFavorite(int slot)
        {
            if (!IsValidFavoriteSlot(slot))
            {
                return false;
            }

            if (favorites[slot] == null)
            {
                return false;
            }

            favorites[slot] = null;
            Changed?.Invoke();
            return true;
        }

        public bool IsAvailableForFavorite(ItemDefinition item)
        {
            if (item is SpellDefinition spellDefinition)
            {
                return KnowsSpell(spellDefinition);
            }

            if (item is WeaponDefinition || item is ShieldDefinition || item is ConsumableDefinition)
            {
                return HasItem(item);
            }

            return false;
        }

        static bool IsValidFavoriteSlot(int slot)
        {
            return slot >= 0 && slot < favoriteSlotCount;
        }

        public bool TryDrop(ItemDefinition item)
        {
            if (item == null)
            {
                return false;
            }

            if (item.DropPrefab == null)
            {
                return false;
            }

            ItemPickup prefab = item.DropPrefab;

            if (prefab.Item != item)
            {
                return false;
            }

            if (!prefab.gameObject.activeSelf)
            {
                return false;
            }

            Vector3 position = transform.position + transform.forward * 0.9f + Vector3.up * 0.8f;
            ItemPickup drop = Instantiate(prefab, position, transform.rotation);
            drop.InitializeDrop(1);

            if (!RemoveItem(item))
            {
                drop.gameObject.SetActive(false);
                Destroy(drop.gameObject);
                return false;
            }

            return true;
        }

        public ItemDefinition FindItem(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return null;
            }

            foreach (ItemDefinition itemDefinition in itemCatalog)
            {
                if (itemDefinition != null && itemDefinition.SaveId.Equals(id))
                {
                    return itemDefinition;
                }
            }

            Debug.LogWarning($"Unknown item id: {id}");

            return null;
        }

        public void CaptureInventory(SaveData data)
        {
            data.inventory.Clear();

            foreach (var entry in inventory)
            {
                ItemDefinition item = entry.Key;

                if (FindItem(item.SaveId) != item)
                {
                    Debug.LogWarning($"Invalid save ID for {item.name}");
                    continue;
                }

                SavedItem savedItem = new();
                savedItem.itemId = item.SaveId;
                savedItem.quantity = entry.Value;
                data.inventory.Add(savedItem);
            }

            data.equippedWeaponId = Weapon?.SaveId;
            data.favoriteIds = new string[favorites.Length];
            for (int i = 0; i < favorites.Length; i++)
            {
                data.favoriteIds[i] = favorites[i]?.SaveId;
            }
        }

        public void RestoreInventory(SaveData data)
        {
            Dictionary<ItemDefinition, int> restored = new();

            foreach (SavedItem savedItem in data.inventory)
            {
                ItemDefinition item = FindItem(savedItem.itemId);

                if (item == null || savedItem.quantity <= 0)
                {
                    continue;
                }

                restored.Add(item, savedItem.quantity);
            }

            WeaponDefinition weaponDefinition = FindItem(data.equippedWeaponId) as WeaponDefinition;

            ItemDefinition[] restoredFavorites = new ItemDefinition[favorites.Length];
            int count = Mathf.Min(favorites.Length, data.favoriteIds.Length);
            for (int i = 0; i < count; i++)
            {
                ItemDefinition item = FindItem(data.favoriteIds[i]);

                if (item != null && restored.ContainsKey(item))
                {
                    restoredFavorites[i] = item;
                }
            }

            inventory.Clear();
            foreach (var entry in restored)
            {
                inventory.Add(entry.Key, entry.Value);
            }

            Weapon = weaponDefinition;
            Array.Copy(restoredFavorites, favorites, favorites.Length);
            Changed?.Invoke();
        }
    }
}
