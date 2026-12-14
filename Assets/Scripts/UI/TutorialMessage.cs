using UnityEngine;
using UnityEngine.UIElements;

namespace AF
{
    public sealed class TutorialMessage : MonoBehaviour
    {
        [SerializeField] PanelRenderer panelRenderer;
        [SerializeField] Soundbank soundbank;

        AudioSource audioSource;

        VisualElement root;
        Label messageLabel;

        void Awake()
        {
            audioSource = gameObject.AddComponent<AudioSource>();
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

        void OnUIReload(PanelRenderer renderer, VisualElement newRoot, int version)
        {
            root = newRoot;
            messageLabel = root.Q<Label>("TutorialMessage");
            Hide();
        }

        public void Show(string message)
        {
            if (messageLabel == null)
            {
                Debug.LogWarning("Tutorial UI is not ready", this);
                return;
            }

            messageLabel.text = message;
            root.RemoveFromClassList("tutorial-message--hidden");

            if (soundbank.TutorialAlert != null)
            {
                audioSource.PlayOneShot(soundbank.TutorialAlert);
            }
        }

        public void Hide()
        {
            if (root == null)
            {
                return;
            }

            root.AddToClassList("tutorial-message--hidden");
            audioSource.PlayOneShot(soundbank.MenuClose);
        }
    }
}
