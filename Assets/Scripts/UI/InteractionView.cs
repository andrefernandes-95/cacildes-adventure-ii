namespace AF
{
    using UnityEngine;
    using UnityEngine.UIElements;

    public sealed class InteractionView : MonoBehaviour
    {
        [Header("Dependencies")]
        [SerializeField] InteractionModule interactionModule;
        [SerializeField] Soundbank soundbank;

        [Header("Prefab")]
        [SerializeField] PanelRenderer panelInstance;

        [Header("Input")]
        [SerializeField] string bindingGroup = "Keyboard&Mouse";

        VisualElement prompt;
        Label displayName;

        AudioSource audioSource;
        bool hasPlayed = false;

        void Awake()
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.volume = 0.5f;
        }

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

            transform.SetPositionAndRotation(target.InteractionPosition, Camera.main.transform.rotation);

            displayName.text = target.GetPromptText();
            prompt.style.display = DisplayStyle.Flex;

            if (!hasPlayed)
            {
                hasPlayed = true;
                audioSource.PlayOneShot(soundbank.Prompt);
            }
        }

        void Hide()
        {
            if (prompt != null)
            {
                prompt.style.display = DisplayStyle.None;
            }

            hasPlayed = false;
        }
    }
}
