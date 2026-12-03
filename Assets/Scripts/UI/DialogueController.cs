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
        const string EnteringPortraitClass = "dialogue-portrait--entering";

        [Header("Optional References")]
        [SerializeField] MenuController menuController;
        [SerializeField] PlayerLocomotion playerLocomotion;
        [SerializeField] ThirdPersonCamera thirdPersonCamera;
        [SerializeField] HealthModule playerHealth;
        [Tooltip("Uses the shared dialogue presentation if left empty.")]
        [SerializeField] DialoguePresentation presentation;

        PanelRenderer panelRenderer;
        VisualElement overlay;
        VisualElement backdrop;
        VisualElement[] portraits;
        Label speakerLabel;
        Label lineLabel;
        ScrollView lineScroll;
        ScrollView choices;
        Button continueButton;
        Button skipButton;

        Story story;
        DialogueStage stage;
        string line;
        int closedFrame = -1;
        CursorLockMode previousCursorLock;
        bool previousCursorVisibility;
        bool previousMovement;
        bool previousCamera;

        internal event Action Closed;

        internal bool IsReady
        {
            get
            {
                return overlay != null;
            }
        }

        public bool IsOpen
        {
            get
            {
                return story != null;
            }
        }

        public bool BlocksGameplayInput
        {
            get
            {
                return IsOpen || Time.frameCount == closedFrame;
            }
        }

        void OnEnable()
        {
            panelRenderer = GetComponent<PanelRenderer>();
            panelRenderer.RegisterUIReloadCallback(OnUIReload);

            if (playerHealth != null)
            {
                playerHealth.onDeath += Close;
            }
        }

        void OnDisable()
        {
            Dismiss();
            panelRenderer.UnregisterUIReloadCallback(OnUIReload);
            UnbindUI();

            if (playerHealth != null)
            {
                playerHealth.onDeath -= Close;
            }
        }

        void Update()
        {
            if (IsOpen && Keyboard.current?.escapeKey.wasPressedThisFrame == true)
            {
                Close();
            }
        }

        public bool TryStart(InkFile inkFile, string knot = null)
        {
            if (!isActiveAndEnabled || !IsReady)
            {
                return false;
            }

            if (BlocksGameplayInput)
            {
                return false;
            }

            if (menuController != null && menuController.IsGameplayInputBlocked)
            {
                return false;
            }

            if (playerHealth != null && playerHealth.IsDead)
            {
                return false;
            }

            if (inkFile == null || !inkFile.isCompiled)
            {
                return false;
            }

            try
            {
                var newStory = new Story(inkFile.storyJson);
                if (!string.IsNullOrWhiteSpace(knot))
                {
                    newStory.ChoosePathString(knot.Trim());
                }

                if (presentation == null)
                {
                    presentation = Resources.Load<DialoguePresentation>("DialoguePresentation");
                }

                if (presentation == null)
                {
                    Debug.LogWarning("No dialogue presentation catalog is assigned or available in Resources.", this);
                }

                stage = new DialogueStage(presentation);
                line = string.Empty;
                story = newStory;

                if (menuController != null)
                {
                    menuController.SetDialogueController(this);
                }

                LockControls();
                Step();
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
            if (Dismiss())
            {
                Closed?.Invoke();
            }
        }

        bool Dismiss()
        {
            if (!IsOpen)
            {
                return false;
            }

            story = null;
            stage = null;
            closedFrame = Time.frameCount;

            if (playerLocomotion != null)
            {
                playerLocomotion.SetIsEnabled(previousMovement);
            }

            if (thirdPersonCamera != null)
            {
                thirdPersonCamera.SetIsEnabled(previousCamera);
            }

            Cursor.lockState = previousCursorLock;
            Cursor.visible = previousCursorVisibility;

            if (overlay != null)
            {
                overlay.style.display = DisplayStyle.None;
            }

            return true;
        }

        void LockControls()
        {
            previousCursorLock = Cursor.lockState;
            previousCursorVisibility = Cursor.visible;

            if (playerLocomotion != null)
            {
                previousMovement = playerLocomotion.IsEnabled;
                playerLocomotion.SetIsEnabled(false);
            }

            if (thirdPersonCamera != null)
            {
                previousCamera = thirdPersonCamera.IsEnabled;
                thirdPersonCamera.SetIsEnabled(false);
            }

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        void OnContinue()
        {
            if (!IsOpen)
            {
                return;
            }

            if (choices.childCount > 0)
            {
                choices[0].Focus();
                return;
            }

            Step();
        }

        void Step(int? choiceIndex = null)
        {
            if (!IsOpen)
            {
                return;
            }

            try
            {
                if (choiceIndex.HasValue)
                {
                    story.ChooseChoiceIndex(choiceIndex.Value);
                    line = string.Empty;
                }

                while (story.canContinue)
                {
                    string nextLine = story.Continue().Trim();
                    stage.ApplyTags(story.currentTags);

                    if (nextLine.Length == 0)
                    {
                        continue;
                    }

                    line = nextLine;
                    Render();
                    return;
                }

                if (story.currentChoices.Count > 0)
                {
                    Render();
                    return;
                }

                Close();
            }
            catch (Exception exception)
            {
                HandleStoryError(exception);
            }
        }

        void OnUIReload(PanelRenderer renderer, VisualElement root, int version)
        {
            VisualElement newOverlay = root.Q("DialogueOverlay");
            if (newOverlay == null || newOverlay == overlay)
            {
                return;
            }

            UnbindUI();
            root.pickingMode = PickingMode.Ignore;
            overlay = newOverlay;
            overlay.RegisterCallback<NavigationCancelEvent>(OnCancel);
            backdrop = overlay.Q("DialogueBackdrop");
            portraits = new VisualElement[DialogueStage.SlotCount];

            for (int i = 0; i < portraits.Length; i++)
            {
                portraits[i] = overlay.Q($"DialoguePortrait{i}");
            }

            speakerLabel = overlay.Q<Label>("DialogueSpeaker");
            lineLabel = overlay.Q<Label>("DialogueLine");
            lineScroll = overlay.Q<ScrollView>("DialogueLineScroll");
            choices = overlay.Q<ScrollView>("DialogueChoices");
            continueButton = overlay.Q<Button>("DialogueContinue");
            skipButton = overlay.Q<Button>("DialogueSkip");
            continueButton.clicked += OnContinue;
            skipButton.clicked += Close;

            overlay.style.display = IsOpen ? DisplayStyle.Flex : DisplayStyle.None;
            if (IsOpen)
            {
                Render();
            }
        }

        void UnbindUI()
        {
            if (overlay == null)
            {
                return;
            }

            overlay.UnregisterCallback<NavigationCancelEvent>(OnCancel);
            continueButton.clicked -= OnContinue;
            skipButton.clicked -= Close;
            choices.Clear();
            overlay = null;
        }

        void OnCancel(NavigationCancelEvent evt)
        {
            if (!IsOpen)
            {
                return;
            }

            evt.StopPropagation();
            Close();
        }

        void Render()
        {
            if (overlay == null)
            {
                return;
            }

            bool opening = overlay.style.display == DisplayStyle.None;
            overlay.style.display = DisplayStyle.Flex;
            speakerLabel.text = stage.SpeakerName;
            speakerLabel.style.display = string.IsNullOrEmpty(stage.SpeakerName) ? DisplayStyle.None : DisplayStyle.Flex;
            lineLabel.text = line;
            lineScroll.style.display = string.IsNullOrEmpty(line) ? DisplayStyle.None : DisplayStyle.Flex;
            lineScroll.scrollOffset = Vector2.zero;
            RenderStage(opening);

            choices.Clear();
            choices.scrollOffset = Vector2.zero;
            bool canContinue = story.canContinue;
            bool hasChoices = !canContinue && story.currentChoices.Count > 0;
            choices.style.display = hasChoices ? DisplayStyle.Flex : DisplayStyle.None;
            continueButton.text = canContinue || hasChoices ? "Continue" : "Finish";

            if (hasChoices)
            {
                foreach (Choice choice in story.currentChoices)
                {
                    int index = choice.index;
                    var button = new Button(() =>
                    {
                        Step(index);
                    });
                    button.text = choice.text;
                    button.AddToClassList("dialogue-choice");
                    button.AddToClassList("game-ui-font");
                    choices.Add(button);
                }
            }

            Button buttonToFocus = continueButton;
            buttonToFocus.schedule.Execute(() =>
            {
                if (!IsOpen || overlay == null)
                {
                    return;
                }

                if (continueButton != buttonToFocus)
                {
                    return;
                }

                buttonToFocus.Focus();
            });
        }

        void RenderStage(bool opening)
        {
            SetImage(backdrop, stage.Background);
            for (int i = 0; i < portraits.Length; i++)
            {
                DialogueCharacter character = stage.CharacterAt(i);
                VisualElement slot = portraits[i];
                Texture2D image = stage.PortraitFor(character);
                SetImage(slot, image);
                slot.EnableInClassList("dialogue-portrait--listener", character != stage.Speaker);

                if (image == null)
                {
                    slot.userData = null;
                    slot.RemoveFromClassList(EnteringPortraitClass);
                    continue;
                }

                bool sameCharacter = ReferenceEquals(slot.userData, character);
                slot.userData = character;

                if (!opening && sameCharacter)
                {
                    continue;
                }

                slot.AddToClassList(EnteringPortraitClass);
                slot.schedule.Execute(() =>
                {
                    if (ReferenceEquals(slot.userData, character))
                    {
                        slot.RemoveFromClassList(EnteringPortraitClass);
                    }
                }).StartingIn(35);
            }
        }

        static void SetImage(VisualElement element, Texture2D image)
        {
            element.style.display = image != null ? DisplayStyle.Flex : DisplayStyle.None;
            element.style.backgroundImage = image != null ? new StyleBackground(image) : StyleKeyword.None;
        }

        void HandleStoryError(Exception exception)
        {
            Debug.LogException(exception, this);
            Dismiss();
        }
    }
}
