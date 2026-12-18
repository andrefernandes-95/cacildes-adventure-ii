using System;
using UnityEngine;
using UnityEngine.Events;

namespace AF
{
    public sealed class Chest : MonoBehaviour, IInteractable, ISaveable
    {
        [Header("Loot")]
        [SerializeField] ItemDefinition item;
        [SerializeField, Min(1)] int quantity = 1;

        [Header("Optional References")]
        [SerializeField] Animator animator;

        [Header("Events")]
        [SerializeField] UnityEvent onChestOpen;

        [Header("Audio")]
        [SerializeField] AudioData ChestOpenAudioData;

        AudioSource audioSource;

        bool isOpen;

        [Serializable]
        sealed class ChestState
        {
            public bool isOpen;
        }

        string ISaveable.SaveKey => "chest";

        public Vector3 InteractionPosition => transform.position + transform.up;

        public bool CanInteract => !isOpen && item != null;

        void Awake()
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.spatialBlend = 1f;
            audioSource.playOnAwake = false;
        }

        string ISaveable.CaptureState()
        {
            return JsonUtility.ToJson(new ChestState { isOpen = isOpen });
        }

        void ISaveable.RestoreState(string state)
        {
            ChestState chestState = JsonUtility.FromJson<ChestState>(state);
            isOpen = chestState.isOpen;
            RefreshVisuals();
        }

        public string GetPromptText()
        {
            return "[E] Open Chest";
        }

        public bool TryInteract(GameObject actor)
        {
            if (!CanInteract)
            {
                return false;
            }

            if (!actor.TryGetComponent(out InventoryModule inventoryModule))
            {
                return false;
            }

            if (!inventoryModule.AddItem(item, quantity))
            {
                return false;
            }

            isOpen = true;
            RefreshVisuals();

            if (ChestOpenAudioData != null)
            {
                ChestOpenAudioData.Play(audioSource);
            }

            return true;
        }

        void RefreshVisuals()
        {
            if (animator != null)
            {
                animator.SetBool("isOpen", isOpen);
            }
        }

        /// <summary>
        /// UnityEvent
        /// </summary>
        public void OnChestOpened()
        {
            onChestOpen?.Invoke();
        }
    }
}