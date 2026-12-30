using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace AF
{
    public sealed class EquipmentView : MonoBehaviour
    {
        private enum ItemCategory
        {
            Weapon,
            Shield,
            Armor,
            Accessory,
            Accessory2,
            Consumable,
            Spell
        }

        [Header("Dependencies")]
        [SerializeField] InventoryModule inventoryModule;

        private ScrollView itemList;
        private VisualElement itemIcon;
        private Label itemName;
        private Label itemDescription;

        private Button selectedTab;
        private Button selectedItemButton;

        private Button equipItemButton;
        private Button dropItemButton;

        private readonly List<Action> unbindActions = new();

        const string IS_SELECTED = "is-selected";


        ItemCategory currentCategory;
        ItemDefinition selectedItem;
        int favoriteSlot = -1;

        public void Bind(VisualElement root)
        {
            Unbind();

            itemList = root.Q<ScrollView>("ItemList");

            itemIcon = root.Q<VisualElement>("ItemIcon");
            itemName = root.Q<Label>("ItemName");
            itemDescription = root.Q<Label>("ItemDescription");

            inventoryModule.Changed += OnInventoryChanged;

            BindCategory(root, "WeaponBTN", ItemCategory.Weapon);
            BindCategory(root, "ShieldBTN", ItemCategory.Shield);
            BindCategory(root, "ArmorBTN", ItemCategory.Armor);
            BindCategory(root, "AccessoryBTN", ItemCategory.Accessory);

            BindHotkey(root, "Hotkey1BTN", 1);
            BindHotkey(root, "Hotkey2BTN", 2);
            BindHotkey(root, "Hotkey3BTN", 3);
            BindHotkey(root, "Hotkey4BTN", 4);

            Button weaponButton = root.Q<Button>("WeaponBTN");

            if (weaponButton != null)
            {
                SelectTab(weaponButton);
            }

            ShowCategory(ItemCategory.Weapon);

            equipItemButton = root.Q<Button>("EquipItemButton");
            equipItemButton.clicked += EquipSelectedItem;
            equipItemButton.style.display = DisplayStyle.None;

            dropItemButton = root.Q<Button>("DropItemButton");
            dropItemButton.clicked += DropSelectedItem;
            dropItemButton.SetEnabled(false);
            equipItemButton.style.display = DisplayStyle.None;
        }

        void BindCategory(VisualElement root, string buttonName, ItemCategory category)
        {
            Button button = root.Q<Button>(buttonName);

            Action handler = () =>
            {
                SelectTab(button);
                ShowCategory(category);
            };

            button.clicked += handler;
            unbindActions.Add(() => button.clicked -= handler);
        }

        void BindHotkey(VisualElement root, string buttonName, int hotkeyNumber)
        {
            Button button = root.Q<Button>(buttonName);

            Action handler = () =>
            {
                SelectTab(button);
                ShowHotkeyOptions(hotkeyNumber);
            };

            button.clicked += handler;
            unbindActions.Add(() => button.clicked -= handler);
        }

        void SelectTab(Button button)
        {
            selectedTab?.RemoveFromClassList(IS_SELECTED);

            selectedTab = button;
            selectedTab.AddToClassList(IS_SELECTED);
        }

        void ShowCategory(ItemCategory itemCategory)
        {
            currentCategory = itemCategory;
            favoriteSlot = -1;
            selectedItem = null;
            RefreshItems();
        }

        void ShowHotkeyOptions(int hotkeyNumber)
        {
            favoriteSlot = hotkeyNumber - 1;
            selectedItem = inventoryModule.GetFavorite(favoriteSlot);
            RefreshItems();
        }

        void ClearList()
        {
            itemList.Clear();
            selectedItemButton = null;
            itemName.text = "No item selected";
            itemDescription.text = "";

            if (equipItemButton != null)
            {
                equipItemButton.style.display = DisplayStyle.None;
            }

            if (dropItemButton != null)
            {
                dropItemButton.style.display = DisplayStyle.None;
            }
        }

        public void Unbind()
        {
            if (inventoryModule != null)
            {
                inventoryModule.Changed -= OnInventoryChanged;
            }

            foreach (Action unbind in unbindActions)
            {
                unbind();
            }

            unbindActions.Clear();

            itemList?.Clear();
            selectedTab?.RemoveFromClassList(IS_SELECTED);

            itemList = null;
            itemName = null;
            itemDescription = null;

            selectedTab = null;
            selectedItemButton = null;

            if (dropItemButton != null)
            {
                dropItemButton.clicked -= DropSelectedItem;
                dropItemButton = null;
            }

            if (equipItemButton != null)
            {
                equipItemButton.clicked -= EquipSelectedItem;
                equipItemButton = null;
            }
        }

        void OnInventoryChanged()
        {
            RefreshItems();
        }

        void RefreshItems()
        {
            ClearList();
            itemIcon.style.display = DisplayStyle.None;

            foreach (var entry in inventoryModule.Inventory)
            {
                ItemDefinition item = entry.Key;

                bool show = favoriteSlot >= 0
                    ? inventoryModule.IsAvailableForFavorite(item)
                    : MatchesCategory(item);

                if (show)
                {
                    AddItemRow(item, entry.Value);
                }
            }

            if (favoriteSlot >= 0)
            {
                foreach (SpellDefinition spell in inventoryModule.KnownSpells)
                {
                    AddItemRow(spell, 0);
                }
            }

            if (selectedItemButton == null)
            {
                selectedItem = null;
            }
        }

        bool MatchesCategory(ItemDefinition itemDefinition)
        {
            return currentCategory switch
            {
                ItemCategory.Weapon => itemDefinition is WeaponDefinition,
                ItemCategory.Shield => itemDefinition is ShieldDefinition,
                ItemCategory.Armor => itemDefinition is ArmorDefinition,
                ItemCategory.Accessory or ItemCategory.Accessory2 => itemDefinition is AccessoryDefinition,
                _ => false
            };
        }

        void AddItemRow(ItemDefinition item, int quantity)
        {
            bool equipped =
                favoriteSlot < 0
                && (
                    item == inventoryModule.Weapon
                    || item == inventoryModule.Shield
                    || item == inventoryModule.Armor
                    || (currentCategory == ItemCategory.Accessory && item == inventoryModule.Accessory1)
                    || (currentCategory == ItemCategory.Accessory2 && item == inventoryModule.Accessory2)
                );

            var row = new Button();
            row.style.flexDirection = FlexDirection.Row;
            row.style.alignItems = Align.Center;
            row.style.justifyContent = Justify.SpaceBetween;

            var titleLabel = new Label();
            var quantityLabel = new Label();
            var equippedLabel = new Label();

            VisualElement titleAndQuantity = new();
            row.Add(titleAndQuantity);
            titleAndQuantity.style.flexDirection = FlexDirection.Row;
            titleAndQuantity.style.alignItems = Align.Center;

            VisualElement icon = new();
            icon.style.width = 50;
            icon.style.height = 50;
            icon.style.backgroundImage = new StyleBackground(item.Icon);
            titleAndQuantity.Add(icon);

            titleLabel.text = item.DisplayName;
            titleAndQuantity.Add(titleLabel);

            if (quantity > 0)
            {
                quantityLabel.text = "x" + quantity.ToString();
                titleAndQuantity.Add(quantityLabel);
            }

            if (equipped)
            {
                equippedLabel.text = "(Equipped)";
                row.Add(equippedLabel);
            }

            titleLabel.AddToClassList("subtitle");
            quantityLabel.AddToClassList("subtitle");
            equippedLabel.AddToClassList("subtitle");

            row.AddToClassList("primary-button");
            row.AddToClassList("item-button");

            row.clickable.clickedWithEventInfo += evt =>
            {
                bool sameRow = selectedItemButton == row;
                SelectRow(item, row);

                bool doubleClick = sameRow && evt is IPointerEvent { clickCount: 2 };
                if (doubleClick || evt is NavigationSubmitEvent)
                {
                    if (!ActivateItem(item))
                    {
                        itemDescription.text = "Could not use this item in this slot";
                    }
                }
            };

            itemList.Add(row);

            if (selectedItem == item)
            {
                SelectRow(item, row);
            }
        }

        void SelectRow(ItemDefinition item, Button row)
        {
            selectedItemButton?.RemoveFromClassList(IS_SELECTED);
            selectedItemButton = row;
            selectedItemButton.AddToClassList(IS_SELECTED);
            selectedItem = item;

            if (item.Icon != null)
            {
                itemIcon.style.backgroundImage = new StyleBackground(item.Icon);
                itemIcon.style.display = DisplayStyle.Flex;
            }
            else
            {
                itemIcon.style.display = DisplayStyle.None;
            }

            itemName.text = item.DisplayName;
            itemDescription.text = $"{item.Description}";
            if (item is WeaponDefinition weapon)
            {
                itemDescription.text += $"\nDamage: {weapon.Damage}";
            }

            if (item is WeaponDefinition)
            {
                equipItemButton.style.display = DisplayStyle.Flex;
            }
            else
            {
                equipItemButton.style.display = DisplayStyle.None;
            }

            dropItemButton.style.display = DisplayStyle.Flex;
        }

        bool ActivateItem(ItemDefinition item)
        {
            if (favoriteSlot >= 0)
            {
                return inventoryModule.AssignFavorite(favoriteSlot, item);
            }

            return item switch
            {
                WeaponDefinition weaponDefinition => inventoryModule.EquipWeapon(weaponDefinition),
                ShieldDefinition shieldDefinition => inventoryModule.EquipShield(shieldDefinition),
                ArmorDefinition armorDefinition => inventoryModule.EquipArmor(armorDefinition),
                AccessoryDefinition accessoryDefinition => inventoryModule.EquipAccessory(accessoryDefinition, currentCategory == ItemCategory.Accessory ? 1 : 0),
                _ => false
            };
        }

        void DropSelectedItem()
        {
            if (selectedItem == null || favoriteSlot >= 0)
            {
                return;
            }

            if (!inventoryModule.TryDrop(selectedItem))
            {
                itemDescription.text = "Unequip this item before dropping it";
                return;
            }
        }

        void EquipSelectedItem()
        {
            if (selectedItem == null)
            {
                return;
            }

            ActivateItem(selectedItem);
        }
    }
}
