using System.Collections;
using Ink.Runtime;
using Ink.UnityIntegration;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace AF
{
    public sealed class DialogueController : MonoBehaviour
    {
        [Header("Components")]
        [SerializeField] PanelRenderer panelRenderer;
        [SerializeField] CursorManager cursorManager;
        [SerializeField] Soundbank soundbank;
        [SerializeField] InputActionReference interactInput;

        [Header("Data")]
        [SerializeField] CharacterData[] characters;
        AudioSource audioSource;
        VisualElement root;
        Button dialogueButtonPanel;

        Label characterText;
        Label dialogueText;
        VisualElement portrait;

        Story story;

        float timeForNextInteraction;
        float cooldownForNextInteraction = 0.25f;

        public bool IsOpen
        {
            get
            {
                return story != null;
            }
        }

        public bool IsAvailable
        {
            get
            {
                if (IsOpen)
                {
                    return false;
                }

                return Time.time >= timeForNextInteraction;
            }
        }

        void Awake()
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.volume = 0.5f;
        }

        void OnEnable()
        {
            panelRenderer.RegisterUIReloadCallback(OnUIReload);

            interactInput.action.performed += OnInteract;
        }

        void OnDisable()
        {
            panelRenderer.UnregisterUIReloadCallback(OnUIReload);

            UnregisterDialogueButtonPanel();

            CloseDialogue();

            interactInput.action.performed -= OnInteract;
        }

        void OnInteract(InputAction.CallbackContext ctx)
        {
            if (ctx.performed)
            {
                ContinueDialogue();
            }
        }

        void UnregisterDialogueButtonPanel()
        {
            if (dialogueButtonPanel != null)
            {
                dialogueButtonPanel.clicked -= ContinueDialogue;

                dialogueButtonPanel.UnregisterCallback<FocusOutEvent>(OnDialogueFocusOut);
            }
        }

        void OnUIReload(PanelRenderer panelRenderer, VisualElement root, int version)
        {
            UnregisterDialogueButtonPanel();

            this.root = root;
            dialogueButtonPanel = root.Q<Button>("DialogueButtonPanel");
            dialogueText = root.Q<Label>("DialogueText");
            characterText = root.Q<Label>("CharacterText");
            portrait = root.Q<VisualElement>("CharacterPortrait");
            portrait.style.display = DisplayStyle.None;

            dialogueButtonPanel.clicked += ContinueDialogue;
            dialogueButtonPanel.RegisterCallback<FocusOutEvent>(OnDialogueFocusOut);
            root.style.display = DisplayStyle.None;
        }

        CharacterData FindCharacter(string id)
        {
            foreach (CharacterData characterData in characters)
            {
                if (characterData == null)
                {
                    continue;
                }

                if (string.Equals(characterData.Id, id, System.StringComparison.OrdinalIgnoreCase))
                {
                    return characterData;
                }
            }

            return null;
        }

        public void StartDialogue(InkFile inkFile)
        {
            if (inkFile == null || !inkFile.isCompiled)
            {
                Debug.LogWarning("Dialogue file is missing or not compiled", this);
                return;
            }

            if (dialogueButtonPanel == null)
            {
                Debug.LogWarning("Dialogue UI is not ready yet", this);
                return;
            }

            story = new Story(inkFile.storyJson);
            root.style.display = DisplayStyle.Flex;

            audioSource.PlayOneShot(soundbank.DialogueContinue);

            ContinueDialogue();
        }

        void ShowLine(string line)
        {
            int separator = line.IndexOf(':');

            if (separator < 0)
            {
                characterText.text = string.Empty;
                dialogueText.text = line;
                return;
            }

            string id = line.Substring(0, separator).Trim();
            CharacterData characterData = FindCharacter(id);

            if (characterData == null)
            {
                Debug.LogWarning($"Dialogue character '{id}' was not found", this);

                characterText.text = string.Empty;
                dialogueText.text = line;
                return;
            }

            string dialogue = line.Substring(separator + 1).Trim();
            characterText.text = characterData.DisplayName;
            dialogueText.text = dialogue;

            if (characterData.Portrait != null)
            {
                portrait.style.backgroundImage = new StyleBackground(characterData.Portrait);
                portrait.style.display = DisplayStyle.Flex;
            }
            else
            {
                portrait.style.display = DisplayStyle.None;
            }
        }

        void ContinueDialogue()
        {
            if (story == null)
            {
                return;
            }

            if (!story.canContinue)
            {
                CloseDialogue();
                return;
            }

            string line = story.Continue().Trim();
            ShowLine(line);

            dialogueButtonPanel.Focus();
            cursorManager.ShowCursor();

            audioSource.PlayOneShot(soundbank.DialogueContinue);
        }

        void CloseDialogue()
        {
            story = null;
            root.style.display = DisplayStyle.None;
            cursorManager.HideCursor();

            timeForNextInteraction = Time.time + cooldownForNextInteraction;
        }

        void OnDialogueFocusOut(FocusOutEvent evt)
        {
            if (!IsOpen)
            {
                return;
            }

            Button btn = dialogueButtonPanel;

            btn.schedule.Execute(() =>
            {
                if (!IsOpen)
                {
                    return;
                }

                if (btn != dialogueButtonPanel)
                {
                    return;
                }

                btn.Focus();
            });
        }
    }
}
