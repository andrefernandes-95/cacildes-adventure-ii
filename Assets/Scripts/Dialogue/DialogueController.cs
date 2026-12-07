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

        VisualElement root;
        Button dialogueButtonPanel;
        Label dialogueText;

        Story story;

        public bool IsOpen
        {
            get
            {
                return story != null;
            }
        }

        void OnEnable()
        {
            panelRenderer.RegisterUIReloadCallback(OnUIReload);
        }

        void OnDisable()
        {
            panelRenderer.UnregisterUIReloadCallback(OnUIReload);

            UnregisterDialogueButtonPanel();

            CloseDialogue();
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

            dialogueButtonPanel.clicked += ContinueDialogue;
            dialogueButtonPanel.RegisterCallback<FocusOutEvent>(OnDialogueFocusOut);
            root.style.display = DisplayStyle.None;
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
            ContinueDialogue();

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

            dialogueText.text = story.Continue().Trim();
            dialogueButtonPanel.Focus();
            cursorManager.ShowCursor();
        }

        void CloseDialogue()
        {
            story = null;
            root.style.display = DisplayStyle.None;
            cursorManager.HideCursor();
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
