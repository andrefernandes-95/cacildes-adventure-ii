namespace AF
{
    using System;
    using UnityEngine;

    public sealed class ItemPickup : MonoBehaviour, IInteractable, ISaveable
    {
        [SerializeField] ItemDefinition item;
        [SerializeField, Min(1)] int quantity = 1;

        bool collected;

        public ItemDefinition Item => item;
        public int Quantity => quantity;

        [SerializeField] Vector3 interactionOffset;

        public Vector3 InteractionPosition
        {
            get
            {
                return transform.position + interactionOffset;
            }
        }
        public bool CanInteract => isActiveAndEnabled && !collected && item != null;

        public bool IsDrop
        {
            get;
            private set;
        }

        public string SaveKey
        {
            get
            {
                return "item-pickup";
            }
        }

        [Serializable]
        sealed class PickupState
        {
            public bool collected;
            public Vector3 position;
            public Quaternion rotation;
        }

        public void InitializeDrop(int amount)
        {
            IsDrop = true;
            quantity = amount;
        }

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

            if (IsDrop)
            {
                Destroy(gameObject);
            }

            return true;
        }

        public string GetPromptText()
        {
            return $"E) Pick {item.DisplayName}";
        }

        public string CaptureState()
        {
            PickupState state = new();
            state.collected = collected;
            state.position = transform.position;
            state.rotation = transform.rotation;
            return JsonUtility.ToJson(state);
        }

        public void RestoreState(string state)
        {
            PickupState newState = JsonUtility.FromJson<PickupState>(state);
            collected = newState.collected;
            transform.SetPositionAndRotation(newState.position, newState.rotation);
            gameObject.SetActive(!collected);
        }
    }
}
