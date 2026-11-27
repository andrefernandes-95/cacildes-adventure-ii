using UnityEngine;
using UnityEngine.UIElements;

namespace AF
{
    public sealed class QuickActionsView : MonoBehaviour
    {
        [SerializeField] PanelRenderer panelRenderer;
        [SerializeField] InventoryModule inventoryModule;

        VisualElement root;

        void OnEnable()
        {
            inventoryModule.Changed += Refresh;
            panelRenderer.RegisterUIReloadCallback(OnUIReload);
        }

        void OnDisable()
        {
            panelRenderer.UnregisterUIReloadCallback(OnUIReload);
            inventoryModule.Changed -= Refresh;
            root = null;
        }

        void OnUIReload(PanelRenderer renderer, VisualElement newRoot, int version)
        {
            root = newRoot;
            Refresh();
        }

        void Refresh()
        {
            if (root == null)
            {
                return;
            }

            for (int i = 0; i < inventoryModule.FavoriteSlotCount; i++)
            {
                VisualElement slot = root.Q($"Hotkey{i + 1}");
                VisualElement icon = slot?.Q("Icon");

                if (icon == null)
                {
                    continue;
                }

                ItemDefinition item = inventoryModule.GetFavorite(i);
                Sprite sprite = item != null ? item.Icon : null;
                icon.style.backgroundImage = sprite != null
                    ? new StyleBackground(sprite)
                    : new StyleBackground(StyleKeyword.None);

                Label quantity = slot.Q<Label>("Quantity");
                if (quantity != null)
                {
                    quantity.text = item is ConsumableDefinition consumable
                        ? inventoryModule.GetQuantity(consumable).ToString()
                        : string.Empty;
                }
            }
        }
    }
}