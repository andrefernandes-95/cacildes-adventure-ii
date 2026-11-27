namespace AF
{
    using Ink.UnityIntegration;
    using UnityEngine;

    [DisallowMultipleComponent]
    public sealed class DialogueInteractable : MonoBehaviour, IInteractable
    {
        [Header("Required References")]
        [SerializeField] InkFile story;

        [Header("Settings")]
        [SerializeField] string entryKnot;
        [SerializeField] string promptText = "Talk";

        [Header("Optional References")]
        [Tooltip("Uses a dialogue controller from the scene if left empty.")]
        [SerializeField] DialogueController dialogue;
        [Tooltip("Uses this object's position if left empty.")]
        [SerializeField] Transform interactionPoint;

        void Awake()
        {
            if (dialogue == null)
            {
                dialogue = FindFirstObjectByType<DialogueController>();
            }
        }

        public bool CanInteract
        {
            get
            {
                if (!isActiveAndEnabled || dialogue == null)
                {
                    return false;
                }

                if (!dialogue.isActiveAndEnabled || dialogue.BlocksGameplayInput)
                {
                    return false;
                }

                return story != null && story.isCompiled;
            }
        }

        public Vector3 InteractionPosition
        {
            get
            {
                return interactionPoint != null ? interactionPoint.position : transform.position;
            }
        }

        public string GetPromptText()
        {
            return $"E) {promptText}";
        }

        public bool TryInteract(GameObject actor)
        {
            if (!CanInteract)
            {
                return false;
            }

            return dialogue.TryStart(story, entryKnot);
        }
    }
}
