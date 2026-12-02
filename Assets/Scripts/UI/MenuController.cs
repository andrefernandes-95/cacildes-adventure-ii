namespace AF
{
    using UnityEngine;
    using UnityEngine.InputSystem;
    using UnityEngine.UIElements;

    public sealed class MenuController : MonoBehaviour
    {
        public enum MenuPage
        {
            Equipment,
            System
        }

        [Header("Views")]
        [SerializeField] PanelRenderer panelRenderer;
        [SerializeField] EquipmentView equipmentView;

        [Header("Dependencies")]
        [SerializeField] PlayerLocomotion playerLocomotion;
        [SerializeField] ThirdPersonCamera thirdPersonCamera;

        [Header("Optional References")]
        [SerializeField] DialogueController dialogue;

        [Header("Input Actions")]
        [SerializeField] InputActionReference toggleMenuAction;
        InputAction toggleAction;

        bool isOpen;

        MenuNavbar menuNavbar;
        MenuPage currentPage = MenuPage.Equipment;

        // Root
        VisualElement menuRoot;
        // Pages
        VisualElement equipmentPage;

        // Previous Flags
        CursorLockMode previousCursorLockMode;
        bool previousCursorVisible;
        bool previousPlayerLocomotionEnabled;
        bool previousThirdPersonCameraEnabled;

        public bool IsOpen
        {
            get
            {
                return isOpen;
            }
        }

        public bool IsGameplayInputBlocked
        {
            get
            {
                if (isOpen)
                {
                    return true;
                }

                return dialogue != null && dialogue.BlocksGameplayInput;
            }
        }

        internal void SetDialogueController(DialogueController controller)
        {
            dialogue = controller;
        }

        void OnEnable()
        {
            toggleAction = toggleMenuAction.action;
            toggleAction.performed += OnToggleMenu;
            toggleAction.Enable();
            panelRenderer.RegisterUIReloadCallback(OnUIReload);
        }

        void OnDisable()
        {
            CloseMenu();

            if (panelRenderer != null)
            {
                panelRenderer.UnregisterUIReloadCallback(OnUIReload);
            }

            toggleAction.performed -= OnToggleMenu;
            toggleAction.Disable();
            toggleAction = null;

            UnbindUI();
        }

        void OnUIReload(PanelRenderer renderer, VisualElement root, int version)
        {
            UnbindUI();

            menuRoot = root;
            equipmentPage = root.Q<VisualElement>("EquipmentPage");

            menuNavbar = new MenuNavbar(root, SelectPage);
            equipmentView.Bind(equipmentPage);

            RefreshUI();
        }

        void UnbindUI()
        {
            menuNavbar?.Dispose();
            menuNavbar = null;

            equipmentView.Unbind();
            equipmentPage = null;
            menuRoot = null;
        }

        void OnToggleMenu(InputAction.CallbackContext context)
        {
            if (dialogue != null && dialogue.BlocksGameplayInput)
            {
                return;
            }

            if (isOpen)
            {
                CloseMenu();
            }
            else
            {
                OpenMenu();
            }
        }

        void OpenMenu()
        {
            if (isOpen)
            {
                return;
            }

            isOpen = true;
            previousCursorLockMode = UnityEngine.Cursor.lockState;
            previousCursorVisible = UnityEngine.Cursor.visible;

            UnityEngine.Cursor.lockState = CursorLockMode.None;
            UnityEngine.Cursor.visible = true;

            OnOpenMenu();
            RefreshUI();
            if (currentPage == MenuPage.Equipment)
            {
                equipmentView.FocusSelectedSlot();
            }
        }

        void CloseMenu()
        {
            if (!isOpen)
            {
                return;
            }

            isOpen = false;

            UnityEngine.Cursor.lockState = previousCursorLockMode;
            UnityEngine.Cursor.visible = previousCursorVisible;

            OnCloseMenu();
            RefreshUI();
        }

        void OnOpenMenu()
        {
            previousThirdPersonCameraEnabled = thirdPersonCamera.IsEnabled;
            thirdPersonCamera.SetIsEnabled(false);

            previousPlayerLocomotionEnabled = playerLocomotion.IsEnabled;
            playerLocomotion.SetIsEnabled(false);
        }

        void OnCloseMenu()
        {
            playerLocomotion.SetIsEnabled(previousPlayerLocomotionEnabled);
            thirdPersonCamera.SetIsEnabled(previousThirdPersonCameraEnabled);
        }

        void SelectPage(MenuPage page)
        {
            currentPage = page;
            RefreshUI();
            if (currentPage == MenuPage.Equipment)
            {
                equipmentView.FocusSelectedSlot();
            }
        }

        void RefreshUI()
        {
            if (menuRoot == null)
            {
                return;
            }

            menuRoot.style.display = isOpen ? DisplayStyle.Flex : DisplayStyle.None;

            if (equipmentPage != null)
            {
                equipmentPage.style.display = currentPage == MenuPage.Equipment ? DisplayStyle.Flex : DisplayStyle.None;
            }

            menuNavbar?.SetSelected(currentPage);
        }
    }
}
