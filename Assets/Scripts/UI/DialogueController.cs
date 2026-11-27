namespace AF
{
    using System;
    using Ink.Runtime;
    using Ink.UnityIntegration;
    using UnityEngine;
    using UnityEngine.InputSystem;
    using UnityEngine.UIElements;
    using Cursor = UnityEngine.Cursor;

    [RequireComponent(typeof(PanelRenderer))]
    public sealed class DialogueController : MonoBehaviour
    {
        [Serializable]
        struct Portrait
        {
            public string id;
            public Texture2D image;
        }

        [SerializeField] MenuController menuController;
        [SerializeField] PlayerLocomotion playerLocomotion;
        [SerializeField] ThirdPersonCamera thirdPersonCamera;
        [SerializeField] HealthModule playerHealth;
        [SerializeField] Portrait[] portraits = Array.Empty<Portrait>();

        PanelRenderer panelRenderer;
        VisualElement overlay;
        Image portrait;
        Label speakerLabel;
        Label lineLabel;
        ScrollView lineScroll;
        ScrollView choices;
        Button continueButton;
        Button closeButton;

        Story story;
        string speaker;
        string portraitId;
        string line;
        int closedFrame = -1;
        CursorLockMode previousCursorLock;
        bool previousCursorVisibility;
        bool previousMovement;
        bool previousCamera;

        public bool IsOpen => story != null;
        public bool BlocksGameplayInput => IsOpen || Time.frameCount == closedFrame;

        void OnEnable()
        {
            panelRenderer = GetComponent<PanelRenderer>();
            panelRenderer.RegisterUIReloadCallback(OnUIReload);

            if (playerHealth != null)
                playerHealth.onDeath += Close;
        }

        void OnDisable()
        {
            Close();
            panelRenderer.UnregisterUIReloadCallback(OnUIReload);
            UnbindUI();

            if (playerHealth != null)
                playerHealth.onDeath -= Close;
        }

        void Update()
        {
            if (IsOpen && Keyboard.current?.escapeKey.wasPressedThisFrame == true)
                Close();
        }

        public bool TryStart(InkFile inkFile, string knot = null)
        {
            if (!isActiveAndEnabled || BlocksGameplayInput || overlay == null ||
                menuController == null || playerLocomotion == null || thirdPersonCamera == null ||
                menuController.IsOpen || (playerHealth != null && playerHealth.IsDead) ||
                inkFile == null || !inkFile.isCompiled)
                return false;

            try
            {
                var newStory = new Story(inkFile.storyJson);
                if (!string.IsNullOrWhiteSpace(knot))
                    newStory.ChoosePathString(knot.Trim());

                speaker = string.Empty;
                portraitId = string.Empty;
                line = string.Empty;
                story = newStory;
                LockControls();
                Advance();
                return IsOpen;
            }
            catch (Exception exception)
            {
                HandleStoryError(exception);
                return false;
            }
        }

        public void Close()
        {
            if (!IsOpen)
                return;

            story = null;
            closedFrame = Time.frameCount;
            playerLocomotion.SetIsEnabled(previousMovement);
            thirdPersonCamera.SetIsEnabled(previousCamera);
            Cursor.lockState = previousCursorLock;
            Cursor.visible = previousCursorVisibility;

            if (overlay != null)
                overlay.style.display = DisplayStyle.None;
        }

        void LockControls()
        {
            previousMovement = playerLocomotion.IsEnabled;
            previousCamera = thirdPersonCamera.IsEnabled;
            previousCursorLock = Cursor.lockState;
            previousCursorVisibility = Cursor.visible;

            playerLocomotion.SetIsEnabled(false);
            thirdPersonCamera.SetIsEnabled(false);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        void Advance()
        {
            if (!IsOpen)
                return;

            try
            {
                while (story.canContinue)
                {
                    string nextLine = story.Continue().Trim();
                    foreach (string tag in story.currentTags)
                        ReadTag(tag);

                    if (nextLine.Length == 0)
                        continue;

                    line = nextLine;
                    Render();
                    return;
                }

                if (story.currentChoices.Count > 0)
                    Render();
                else
                    Close();
            }
            catch (Exception exception)
            {
                HandleStoryError(exception);
            }
        }

        void Choose(int index, Story displayedStory)
        {
            if (story != displayedStory || story.canContinue)
                return;

            try
            {
                story.ChooseChoiceIndex(index);
                line = string.Empty;
                Advance();
            }
            catch (Exception exception)
            {
                HandleStoryError(exception);
            }
        }

        void ReadTag(string tag)
        {
            int separator = tag.IndexOf(':');
            if (separator < 0)
                return;

            string key = tag.Substring(0, separator).Trim();
            string value = tag.Substring(separator + 1).Trim();

            if (key.Equals("speaker", StringComparison.OrdinalIgnoreCase))
                speaker = value;
            else if (key.Equals("portrait", StringComparison.OrdinalIgnoreCase))
                portraitId = value;
        }

        void OnUIReload(PanelRenderer renderer, VisualElement root, int version)
        {
            VisualElement newOverlay = root.Q("DialogueOverlay");
            if (newOverlay == null || newOverlay == overlay)
                return;

            UnbindUI();
            root.pickingMode = PickingMode.Ignore;
            overlay = newOverlay;
            overlay.RegisterCallback<NavigationCancelEvent>(OnCancel);
            portrait = overlay.Q<Image>("DialoguePortrait");
            portrait.scaleMode = ScaleMode.ScaleToFit;
            speakerLabel = overlay.Q<Label>("DialogueSpeaker");
            lineLabel = overlay.Q<Label>("DialogueLine");
            lineScroll = overlay.Q<ScrollView>("DialogueLineScroll");
            choices = overlay.Q<ScrollView>("DialogueChoices");
            continueButton = overlay.Q<Button>("DialogueContinue");
            closeButton = overlay.Q<Button>("DialogueClose");
            continueButton.clicked += Advance;
            closeButton.clicked += Close;

            overlay.style.display = IsOpen ? DisplayStyle.Flex : DisplayStyle.None;
            if (IsOpen)
                Render();
        }

        void UnbindUI()
        {
            if (overlay == null)
                return;

            overlay.UnregisterCallback<NavigationCancelEvent>(OnCancel);
            continueButton.clicked -= Advance;
            closeButton.clicked -= Close;
            choices.Clear();
            overlay = null;
        }

        void OnCancel(NavigationCancelEvent evt)
        {
            if (!IsOpen)
                return;

            evt.StopPropagation();
            Close();
        }

        void Render()
        {
            if (overlay == null)
                return;

            overlay.style.display = DisplayStyle.Flex;
            speakerLabel.text = speaker;
            speakerLabel.style.display = string.IsNullOrEmpty(speaker) ? DisplayStyle.None : DisplayStyle.Flex;
            lineLabel.text = line;
            lineScroll.style.display = string.IsNullOrEmpty(line) ? DisplayStyle.None : DisplayStyle.Flex;
            lineScroll.scrollOffset = Vector2.zero;
            portrait.image = FindPortrait();
            portrait.style.display = portrait.image == null ? DisplayStyle.None : DisplayStyle.Flex;

            choices.Clear();
            choices.scrollOffset = Vector2.zero;
            bool hasChoices = !story.canContinue && story.currentChoices.Count > 0;
            choices.style.display = hasChoices ? DisplayStyle.Flex : DisplayStyle.None;
            continueButton.style.display = hasChoices ? DisplayStyle.None : DisplayStyle.Flex;
            continueButton.text = story.canContinue ? "Continuar" : "Terminar";

            Button firstButton = hasChoices ? null : continueButton;
            if (hasChoices)
            {
                Story displayedStory = story;
                foreach (Choice choice in story.currentChoices)
                {
                    int index = choice.index;
                    var button = new Button(() => Choose(index, displayedStory)) { text = choice.text };
                    button.AddToClassList("dialogue-choice");
                    choices.Add(button);
                    firstButton ??= button;
                }
            }

            firstButton?.schedule.Execute(() => firstButton.Focus());
        }

        Texture2D FindPortrait()
        {
            if (string.IsNullOrEmpty(portraitId) || portraitId.Equals("none", StringComparison.OrdinalIgnoreCase))
                return null;

            foreach (Portrait candidate in portraits)
            {
                if (string.Equals(candidate.id, portraitId, StringComparison.OrdinalIgnoreCase))
                    return candidate.image;
            }

            return null;
        }

        void HandleStoryError(Exception exception)
        {
            Debug.LogException(exception, this);
            Close();
        }
    }
}
