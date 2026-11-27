namespace AF
{
    using Ink.UnityIntegration;
    using UnityEngine;

    [DisallowMultipleComponent]
    public sealed class DialogueInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] DialogueController dialogue;
        [SerializeField] InkFile story;
        [SerializeField] string entryKnot;
        [SerializeField] string promptText = "Conversar";
        [SerializeField] Transform interactionPoint;

        public bool CanInteract => isActiveAndEnabled && dialogue != null && dialogue.isActiveAndEnabled &&
            !dialogue.BlocksGameplayInput && story != null && story.isCompiled;

        public Vector3 InteractionPosition => interactionPoint != null ? interactionPoint.position : transform.position;

        public string GetPromptText() => $"E) {promptText}";

        public bool TryInteract(GameObject actor) => CanInteract && dialogue.TryStart(story, entryKnot);
    }
}
