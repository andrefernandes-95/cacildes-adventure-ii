namespace AF
{
    using System;
    using System.Collections;
    using UnityEngine;
    using UnityEngine.UIElements;

    [RequireComponent(typeof(PanelRenderer))]
    public sealed class TutorialMessageSequence : MonoBehaviour
    {
        [Header("Messages")]
        [SerializeField, TextArea] string[] messages;

        [Header("Transitions")]
        [SerializeField, Min(0f)] float transitionDuration = 0.2f;
        [SerializeField, Min(0f)] float delayBetweenMessages = 0.4f;

        [Header("Optional References")]
        [Tooltip("Overrides the built-in notification tone when assigned.")]
        [SerializeField] AudioClip notificationSound;

        public event Action<int> MessageChanged;
        public int CurrentIndex { get; private set; } = -1;

        PanelRenderer panel;
        AudioSource audioSource;
        AudioClip generatedSound;
        VisualElement banner;
        Label messageLabel;
        bool started;
        int pendingIndex = -1;
        Coroutine transition;
        Coroutine popAnimation;

        void Awake()
        {
            panel = GetComponent<PanelRenderer>();
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            if (notificationSound == null)
            {
                generatedSound = CreateNotificationSound();
            }
        }

        void OnEnable()
        {
            panel.RegisterUIReloadCallback(OnUIReload);
            if (started && pendingIndex >= 0)
            {
                if (transition == null)
                {
                    transition = StartCoroutine(AdvanceMessage());
                }
            }
        }

        void Start()
        {
            started = true;
            ShowMessage(0);
        }

        void OnDisable()
        {
            StopAnimations();
            panel.UnregisterUIReloadCallback(OnUIReload);
            banner = null;
            messageLabel = null;
        }

        void OnDestroy()
        {
            if (generatedSound != null)
            {
                Destroy(generatedSound);
            }
        }

        void OnUIReload(PanelRenderer renderer, VisualElement root, int version)
        {
            StopAnimations();
            root.pickingMode = PickingMode.Ignore;
            banner = root.Q("TutorialBanner");
            messageLabel = root.Q<Label>("TutorialMessage");
            RefreshView();
            if (started && pendingIndex >= 0)
            {
                transition = StartCoroutine(AdvanceMessage());
            }
        }

        public void CompleteCurrentMessage()
        {
            if (!started || CurrentIndex < 0)
            {
                return;
            }

            pendingIndex = CurrentIndex + 1;
            CurrentIndex = -1;
            StopAnimations();
            transition = StartCoroutine(AdvanceMessage());
        }

        IEnumerator AdvanceMessage()
        {
            yield return UITransitions.PopOut(banner, transitionDuration);

            if (pendingIndex < messages.Length && delayBetweenMessages > 0f)
            {
                yield return new WaitForSecondsRealtime(delayBetweenMessages);
            }

            int nextIndex = pendingIndex;
            pendingIndex = -1;
            transition = null;
            ShowMessage(nextIndex);
        }

        void StopAnimations()
        {
            if (transition != null)
            {
                StopCoroutine(transition);
                transition = null;
            }

            if (popAnimation != null)
            {
                StopCoroutine(popAnimation);
                popAnimation = null;
            }
        }

        void ShowMessage(int index)
        {
            if (messages == null)
            {
                CurrentIndex = -1;
                RefreshView();
                return;
            }

            CurrentIndex = index < messages.Length ? index : -1;
            RefreshView();
            if (CurrentIndex < 0)
            {
                return;
            }

            AudioClip sound = notificationSound != null ? notificationSound : generatedSound;
            audioSource.PlayOneShot(sound);
            popAnimation = StartCoroutine(UITransitions.PopIn(banner, transitionDuration));
            MessageChanged?.Invoke(CurrentIndex);
        }

        void RefreshView()
        {
            if (banner == null || messageLabel == null)
            {
                return;
            }

            banner.style.display = CurrentIndex >= 0 ? DisplayStyle.Flex : DisplayStyle.None;
            if (CurrentIndex >= 0)
            {
                messageLabel.text = messages[CurrentIndex];
                banner.style.opacity = 1f;
                banner.style.scale = new Scale(Vector3.one);
            }
        }

        static AudioClip CreateNotificationSound()
        {
            const int sampleRate = 44100;
            const float duration = 0.35f;
            float[] samples = new float[(int)(sampleRate * duration)];
            for (int i = 0; i < samples.Length; i++)
            {
                float time = (float)i / sampleRate;
                float envelope = Mathf.Exp(-time * 9f) * Mathf.Min(1f, time * 90f);
                samples[i] = Mathf.Sin(2f * Mathf.PI * 440f * time) * envelope * 0.22f;
            }

            AudioClip clip = AudioClip.Create("Tutorial notification", samples.Length, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}
