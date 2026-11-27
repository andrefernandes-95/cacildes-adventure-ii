namespace AF
{
    using UnityEngine;
    using UnityEngine.UIElements;

    public sealed class InteractionView : MonoBehaviour
    {
        [Header("Dependencies")]
        [SerializeField] InteractionModule interactionModule;

        [Header("Prefab")]
        [SerializeField] PanelRenderer panelInstance;

        [Header("Input")]
        [SerializeField] string bindingGroup = "Keyboard&Mouse";

        [Header("World Space")]
        [SerializeField] Vector3 worldOffset = new(0f, 0.5f, 0f);

        VisualElement prompt;
        Label displayName;

        void OnEnable()
        {
            panelInstance.RegisterUIReloadCallback(OnUIReload);
        }

        void LateUpdate()
        {
            Refresh();
        }

        void OnDisable()
        {
            panelInstance.UnregisterUIReloadCallback(OnUIReload);

            Hide();

            prompt = null;
            displayName = null;
        }

        void OnUIReload(PanelRenderer renderer, VisualElement root, int version)
        {
            root.pickingMode = PickingMode.Ignore;

            prompt = root.Q<VisualElement>("PickupPrompt");
            displayName = root.Q<Label>("PickupName");

            Refresh();
        }

        void Refresh()
        {
            if (prompt == null)
            {
                return;
            }

            IInteractable target = interactionModule.CurrentTarget;

            if (target == null)
            {
                Hide();
                return;
            }

            transform.SetPositionAndRotation(target.InteractionPosition + worldOffset, Camera.main.transform.rotation);

            displayName.text = target.GetPromptText();
            prompt.style.display = DisplayStyle.Flex;
        }

        void Hide()
        {
            if (prompt != null)
            {
                prompt.style.display = DisplayStyle.None;
            }
        }
    }
}
