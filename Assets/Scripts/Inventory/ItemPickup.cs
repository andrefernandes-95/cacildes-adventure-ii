namespace AF
{
    using UnityEngine;

    public sealed class ItemPickup : MonoBehaviour, IInteractable
    {
        [SerializeField] ItemDefinition item;
        [SerializeField, Min(1)] int quantity = 1;

        bool collected;

        public ItemDefinition Item => item;
        public int Quantity => quantity;

        public Vector3 InteractionPosition => transform.position;

        public bool CanInteract => isActiveAndEnabled && !collected && item != null;

        public bool TryInteract(GameObject actor)
        {
            if (!actor.TryGetComponent(out InventoryModule inventory))
            {
                return false;
            }

            if (!CanInteract)
            {
                return false;
            }

            collected = true;

            if (!inventory.AddItem(item, quantity))
            {
                collected = false;
                return false;
            }

            gameObject.SetActive(false);
            Destroy(gameObject);
            return true;
        }

        public string GetPromptText()
        {
            return $"E) Pick {item.DisplayName}";
        }
    }
}
