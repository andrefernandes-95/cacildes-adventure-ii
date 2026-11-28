namespace AF
{
    using UnityEngine;
    using UnityEngine.SceneManagement;
    using UnityEngine.UIElements;

    [RequireComponent(typeof(PanelRenderer))]
    public sealed class TitleScreenController : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] string introScene = "00-Intro";

        PanelRenderer panel;
        VisualElement root;
        VisualElement menu;
        VisualElement options;
        Button newGame;
        Button continueGame;
        Button loadGame;
        Button optionsButton;
        Button exit;
        Button back;
        Slider volume;

        void OnEnable()
        {
            panel = GetComponent<PanelRenderer>();
            panel.RegisterUIReloadCallback(OnUIReload);
        }

        void OnDisable()
        {
            panel.UnregisterUIReloadCallback(OnUIReload);
            Unbind();
        }

        void OnUIReload(PanelRenderer renderer, VisualElement newRoot, int version)
        {
            Unbind();
            root = newRoot;
            menu = root.Q("TitleMenu");
            options = root.Q("OptionsPanel");
            newGame = root.Q<Button>("NewGame");
            continueGame = root.Q<Button>("Continue");
            loadGame = root.Q<Button>("LoadGame");
            optionsButton = root.Q<Button>("Options");
            exit = root.Q<Button>("Exit");
            back = root.Q<Button>("Back");
            volume = root.Q<Slider>("MasterVolume");

            continueGame.SetEnabled(false);
            loadGame.SetEnabled(false);
            newGame.clicked += StartNewGame;
            optionsButton.clicked += ShowOptions;
            exit.clicked += ExitGame;
            back.clicked += ShowMenu;
            volume.SetValueWithoutNotify(AudioListener.volume);
            volume.RegisterValueChangedCallback(OnVolumeChanged);
            root.RegisterCallback<NavigationCancelEvent>(OnCancel);
            ShowMenu();
        }

        void Unbind()
        {
            if (root == null)
            {
                return;
            }

            newGame.clicked -= StartNewGame;
            optionsButton.clicked -= ShowOptions;
            exit.clicked -= ExitGame;
            back.clicked -= ShowMenu;
            volume.UnregisterValueChangedCallback(OnVolumeChanged);
            root.UnregisterCallback<NavigationCancelEvent>(OnCancel);
            root = null;
        }

        void StartNewGame()
        {
            SceneManager.LoadScene(introScene);
        }

        void ShowOptions()
        {
            menu.style.display = DisplayStyle.None;
            options.style.display = DisplayStyle.Flex;
            volume.SetValueWithoutNotify(AudioListener.volume);
            volume.schedule.Execute(() =>
            {
                volume.Focus();
            });
        }

        void ShowMenu()
        {
            options.style.display = DisplayStyle.None;
            menu.style.display = DisplayStyle.Flex;
            newGame.schedule.Execute(() =>
            {
                newGame.Focus();
            });
        }

        void OnVolumeChanged(ChangeEvent<float> change)
        {
            AudioListener.volume = change.newValue;
        }

        void OnCancel(NavigationCancelEvent evt)
        {
            if (options.style.display != DisplayStyle.Flex)
            {
                return;
            }

            evt.StopPropagation();
            ShowMenu();
        }

        void ExitGame()
        {
            Application.Quit();
        }
    }
}
