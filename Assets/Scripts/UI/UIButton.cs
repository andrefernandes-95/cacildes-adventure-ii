using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace AF
{
    public sealed class UIButton : MonoBehaviour
    {
        [SerializeField] Soundbank soundbank;

        [SerializeField] PanelRenderer panelRenderer;

        readonly List<Button> buttons = new();

        AudioSource audioSource;

        void Awake()
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.volume = 0.5f;
            audioSource.playOnAwake = false;
        }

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
            VisualElement root,
            int version)
        {
            UnregisterButtons();

            root.Query<Button>().ForEach(RegisterButton);
        }

        void RegisterButton(Button button)
        {
            buttons.Add(button);
            button.RegisterCallback<PointerEnterEvent>(OnPointerEnter);
            button.clicked += OnButtonClicked;
        }

        void UnregisterButtons()
        {
            foreach (Button button in buttons)
            {
                button.UnregisterCallback<PointerEnterEvent>(OnPointerEnter);
                button.clicked -= OnButtonClicked;
            }

            buttons.Clear();
        }

        void OnPointerEnter(PointerEnterEvent evt)
        {
            if (evt.pointerId != PointerId.mousePointerId)
            {
                return;
            }

            Button btn = evt.currentTarget as Button;

            if (btn == null)
            {
                return;
            }

            if (!btn.enabledInHierarchy)
            {
                return;
            }

            Play(soundbank.ButtonFocus);
        }

        void OnButtonClicked()
        {
            Play(soundbank.ButtonClick);
        }

        void Play(AudioClip clip)
        {
            if (clip == null)
            {
                return;
            }

            audioSource.PlayOneShot(clip);
        }
    }
}