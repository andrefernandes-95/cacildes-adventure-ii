using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace AF
{
    public sealed class TitleScreenView : MonoBehaviour
    {
        [SerializeField] PanelRenderer panelRenderer;
        [SerializeField] CursorManager cursorManager;
        [SerializeField] string newGameScene = "King Castle";

        VisualElement root;

        Button continueButton;
        Button newGameButton;
        Button exitGameButton;

        Button lastFocusedButton;

        void OnEnable()
        {
            panelRenderer.RegisterUIReloadCallback(OnUIReload);
        }

        void OnDisable()
        {
            panelRenderer.UnregisterUIReloadCallback(OnUIReload);
        }

        void OnUIReload(
            PanelRenderer renderer,
            VisualElement newRoot,
            int version
        )
        {
            UnregisterCallbacks();

            root = newRoot;

            continueButton = root.Q<Button>("ContinueBTN");
            newGameButton = root.Q<Button>("NewGameBTN");
            exitGameButton = root.Q<Button>("ExitBTN");

            continueButton.SetEnabled(false);
            newGameButton.clicked += StartNewGame;
            exitGameButton.clicked += ExitGame;

            root.RegisterCallback<FocusInEvent>(OnFocusIn);
            root.RegisterCallback<FocusOutEvent>(OnFocusOut);

            lastFocusedButton = newGameButton;
            ScheduleFocusRestore(root);
        }

        void UnregisterCallbacks()
        {
            if (newGameButton != null)
            {
                newGameButton.clicked -= StartNewGame;
            }

            if (exitGameButton != null)
            {
                exitGameButton.clicked -= ExitGame;
            }

            if (root != null)
            {
                root.UnregisterCallback<FocusInEvent>(OnFocusIn);
                root.UnregisterCallback<FocusOutEvent>(OnFocusOut);
            }

            root = null;
            continueButton = null;
            newGameButton = null;
            exitGameButton = null;
            lastFocusedButton = null;
        }

        void OnFocusIn(FocusInEvent evt)
        {
            if (evt.target == newGameButton)
            {
                lastFocusedButton = newGameButton;
                return;
            }

            if (evt.target == exitGameButton)
            {
                lastFocusedButton = exitGameButton;
            }
        }

        void OnFocusOut(FocusOutEvent evt)
        {
            if (evt.target != newGameButton && evt.target != exitGameButton)
            {
                return;
            }

            ScheduleFocusRestore(root);
        }

        void ScheduleFocusRestore(VisualElement currentRoot)
        {
            currentRoot.schedule.Execute(() =>
            {
                if (!isActiveAndEnabled)
                {
                    return;
                }

                if (root != currentRoot)
                {
                    return;
                }

                Focusable focused = currentRoot.panel.focusController.focusedElement;
                if (focused == newGameButton || focused == exitGameButton)
                {
                    return;
                }

                if (lastFocusedButton != null)
                {
                    lastFocusedButton.Focus();
                }
            });
        }

        void StartNewGame()
        {
            SceneManager.LoadScene(newGameScene);
        }

        void ExitGame()
        {
            Application.Quit();
        }

        void Update()
        {
            if (!cursorManager.IsVisible)
            {
                cursorManager.ShowCursor();
            }
        }
    }
}
