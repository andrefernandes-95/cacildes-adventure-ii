using Ink.UnityIntegration;
using UnityEngine;

namespace AF
{
    public sealed class DialogueInteractor : MonoBehaviour, IInteractable
    {
        [SerializeField] DialogueController dialogueController;
        [SerializeField] InkFile dialogueFile;
        [SerializeField] Transform popupPosition;

        public Vector3 InteractionPosition
        {
            get
            {
                return popupPosition != null ? popupPosition.transform.position : transform.position + transform.up;
            }
        }

        public bool CanInteract
        {
            get
            {
                if (!isActiveAndEnabled)
                {
                    return false;
                }

                if (!dialogueController.IsAvailable)
                {
                    return false;
                }

                if (dialogueFile == null)
                {
                    return false;
                }

                if (!dialogueFile.isCompiled)
                {
                    return false;
                }

                return true;
            }
        }

        public string GetPromptText()
        {
            return "[E] Talk";
        }

        public bool TryInteract(GameObject actor)
        {
            Debug.Log("CanInteract::" + CanInteract);
            if (!CanInteract)
            {
                return false;
            }

            dialogueController.StartDialogue(dialogueFile);
            return dialogueController.IsOpen;
        }
    }
}
