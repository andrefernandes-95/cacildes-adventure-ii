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

        [Header("Required References")]
        [SerializeField] InventoryModule inventoryModule;

        private ScrollView itemList;
        private VisualElement itemIcon;
        private Label itemName;
        private Label itemDescription;
        private Label listTitle;
        private Button clearSlot;
        private Button equipButton;
        private Button weaponSlot;
        private Button shieldSlot;
        private Button armorSlot;
        private Button accessorySlot;
        private Button accessory2Slot;

        private Button selectedTab;
        private Button selectedItemButton;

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
            listTitle = root.Q<Label>("ListTitle");
            clearSlot = root.Q<Button>("ClearSlotBTN");
            equipButton = root.Q<Button>("EquipBTN");
            weaponSlot = root.Q<Button>("WeaponBTN");
            shieldSlot = root.Q<Button>("ShieldBTN");
            armorSlot = root.Q<Button>("ArmorBTN");
            accessorySlot = root.Q<Button>("AccessoryBTN");
            accessory2Slot = root.Q<Button>("Accessory2BTN");

            inventoryModule.Changed += OnInventoryChanged;
            clearSlot.clicked += ClearCurrentSlot;
            equipButton.clicked += EquipSelected;

            BindCategory(root, "WeaponBTN", ItemCategory.Weapon);
            BindCategory(root, "ShieldBTN", ItemCategory.Shield);
            BindCategory(root, "ArmorBTN", ItemCategory.Armor);
            BindCategory(root, "AccessoryBTN", ItemCategory.Accessory);
            BindCategory(root, "Accessory2BTN", ItemCategory.Accessory2);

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

        public void FocusSelectedSlot()
        {
            if (selectedTab == null)
            {
                return;
            }

            selectedTab.schedule.Execute(() =>
            {
                if (selectedTab != null)
                {
                    selectedTab.Focus();
                }
            });
        }

        void ShowCategory(ItemCategory itemCategory)
        {
            currentCategory = itemCategory;
            favoriteSlot = -1;
            selectedItem = GetEquippedItem();
            listTitle.text = itemCategory.ToString().ToUpperInvariant();
            clearSlot.text = "Unequip";
            equipButton.text = "Equip selected";
            RefreshItems();
        }

        void ShowHotkeyOptions(int hotkeyNumber)
        {
            favoriteSlot = hotkeyNumber - 1;
            selectedItem = inventoryModule.GetFavorite(favoriteSlot);
            listTitle.text = "QUICK SLOT " + hotkeyNumber;
            clearSlot.text = "Clear quick slot";
            equipButton.text = "Assign selected";
            RefreshItems();
        }

        void ClearList()
        {
            itemList.Clear();
            selectedItemButton = null;
            itemName.text = "No item selected";
            itemDescription.text = "";
        }

        public void Unbind()
        {
            if (inventoryModule != null)
            {
                inventoryModule.Changed -= OnInventoryChanged;
            }

            if (clearSlot != null)
            {
                clearSlot.clicked -= ClearCurrentSlot;
            }

            if (equipButton != null)
            {
                equipButton.clicked -= EquipSelected;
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
            clearSlot = null;
            equipButton = null;
            listTitle = null;

            selectedTab = null;
            selectedItemButton = null;
        }

        void OnInventoryChanged()
        {
            RefreshItems();
        }

        void RefreshItems()
        {
            RefreshSlots();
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

        void RefreshSlots()
        {
            weaponSlot.text = SlotText("Weapon", inventoryModule.Weapon);
            shieldSlot.text = SlotText("Shield", inventoryModule.Shield);
            armorSlot.text = SlotText("Armor set", inventoryModule.Armor);
            accessorySlot.text = SlotText("Accessory 1", inventoryModule.Accessory1);
            accessory2Slot.text = SlotText("Accessory 2", inventoryModule.Accessory2);
        }

        static string SlotText(string label, ItemDefinition item)
        {
            if (item == null)
            {
                return label + "  —  Empty";
            }

            return label + "  —  " + item.DisplayName;
        }

        void ClearCurrentSlot()
        {
            if (favoriteSlot >= 0)
            {
                inventoryModule.ClearFavorite(favoriteSlot);
                selectedItem = null;
                RefreshItems();
                return;
            }

            switch (currentCategory)
            {
                case ItemCategory.Weapon:
                    inventoryModule.UnequipWeapon();
                    break;
                case ItemCategory.Shield:
                    inventoryModule.UnequipShield();
                    break;
                case ItemCategory.Armor:
                    inventoryModule.UnequipArmor();
                    break;
                case ItemCategory.Accessory:
                    inventoryModule.UnequipAccessory(0);
                    break;
                case ItemCategory.Accessory2:
                    inventoryModule.UnequipAccessory(1);
                    break;
            }
        }

        void EquipSelected()
        {
            if (selectedItem == null)
            {
                return;
            }

            if (!ActivateItem(selectedItem))
            {
                itemDescription.text = "Could not use this item in this slot.";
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
            bool equipped = favoriteSlot < 0 && item == GetEquippedItem();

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
            row.RegisterCallback<FocusEvent>(evt =>
            {
                SelectRow(item, row);
            });

            row.clickable.clickedWithEventInfo += evt =>
            {
                bool sameRow = selectedItemButton == row;
                SelectRow(item, row);

                bool doubleClick = sameRow && evt is IPointerEvent { clickCount: 2 };
                if (doubleClick || evt is NavigationSubmitEvent)
                {
                    EquipSelected();
                    selectedItemButton?.Focus();
                }
            };

            itemList.Add(row);

            if (selectedItem == item)
            {
                SelectRow(item, row);
            }
        }

        ItemDefinition GetEquippedItem()
        {
            return currentCategory switch
            {
                ItemCategory.Weapon => inventoryModule.Weapon,
                ItemCategory.Shield => inventoryModule.Shield,
                ItemCategory.Armor => inventoryModule.Armor,
                ItemCategory.Accessory => inventoryModule.Accessory1,
                ItemCategory.Accessory2 => inventoryModule.Accessory2,
                _ => null
            };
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
                AccessoryDefinition accessoryDefinition => inventoryModule.EquipAccessory(accessoryDefinition, currentCategory == ItemCategory.Accessory ? 0 : 1),
                _ => false
            };
        }
    }
}
