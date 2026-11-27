namespace AF
{
    using UnityEngine;

    public interface IInteractable
    {
        Vector3 InteractionPosition { get; }
        public string GetPromptText();
        bool CanInteract { get; }
        bool TryInteract(GameObject actor);
    }
}
