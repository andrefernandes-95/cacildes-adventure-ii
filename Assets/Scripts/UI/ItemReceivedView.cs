using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

namespace AF
{
    public sealed class ItemReceivedView : MonoBehaviour
    {
        [SerializeField] PanelRenderer panelRenderer;
        [SerializeField] InventoryModule inventoryModule;

        [SerializeField] Soundbank soundbank;

        [SerializeField, Min(0f)] float displayDuration = 2f;

        VisualElement itemBox;
        VisualElement itemsList;

        Coroutine hideRoutine;

        AudioSource audioSource;

        void Awake()
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.volume = 0.5f;
        }


        void OnEnable()
        {
            panelRenderer.RegisterUIReloadCallback(OnUIReload);
            inventoryModule.OnItemAdded += Show;
        }

        void OnDisable()
        {
            inventoryModule.OnItemAdded -= Show;
            panelRenderer.UnregisterUIReloadCallback(OnUIReload);
            Hide();
        }

        void OnUIReload(
            PanelRenderer renderer,
            VisualElement root,
            int version)
        {
            Hide();

            itemBox = root.Q<VisualElement>("ItemBox");
            itemsList = root.Q<VisualElement>("ItemList");
            itemsList.Clear();
            itemBox.AddToClassList("hide");
        }

        void Show(ItemDefinition itemDefinition, int quantity)
        {
            StopHideRoutine();

            VisualElement newItem = new();
            Label itemName = new();
            itemName.AddToClassList("title");
            itemName.text = itemDefinition.DisplayName;
            if (quantity > 1)
            {
                itemName.text += $" - x{quantity}";
            }

            VisualElement icon = new();
            icon.style.width = 50;
            icon.style.height = 50;
            icon.style.backgroundImage = new StyleBackground(itemDefinition.Icon);

            newItem.Add(icon);
            newItem.Add(itemName);

            newItem.style.display = DisplayStyle.Flex;
            newItem.style.flexDirection = FlexDirection.Row;
            newItem.style.alignItems = Align.Center;

            itemsList.Add(newItem);

            hideRoutine = StartCoroutine(HideAfterDelay());
        }

        IEnumerator HideAfterDelay()
        {
            yield return new WaitForSecondsRealtime(.3f);

            itemBox.RemoveFromClassList("hide");

            yield return new WaitForSecondsRealtime(displayDuration);

            itemBox.AddToClassList("hide");

            // Match the opacity transition in ShowHide.uss
            yield return new WaitForSecondsRealtime(0.3f);

            itemsList.Clear();
            hideRoutine = null;
        }

        void Hide()
        {
            StopHideRoutine();

            if (itemBox == null)
            {
                return;
            }

            itemBox.AddToClassList("hide");
        }

        void StopHideRoutine()
        {
            if (hideRoutine == null)
            {
                return;
            }

            StopCoroutine(hideRoutine);
            hideRoutine = null;
        }
    }
}
