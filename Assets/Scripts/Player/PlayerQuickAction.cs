using UnityEngine;
using UnityEngine.InputSystem;

namespace AF
{
    public sealed class PlayerQuickAction : MonoBehaviour
    {
        [SerializeField] InventoryModule inventoryModule;
        [SerializeField] HealthModule healthModule;
        [SerializeField] MenuController menuController;
        [SerializeField] MeleeWeaponCombatModule meleeWeaponCombatModule;

        [SerializeField] InputActionReference[] slotActions = new InputActionReference[InventoryModule.favoriteSlotCount];

        void OnEnable()
        {
            foreach (InputActionReference reference in slotActions)
            {
                reference?.action?.Enable();
            }
        }

        void OnDisable()
        {
            foreach (InputActionReference reference in slotActions)
            {
                reference?.action?.Disable();
            }
        }

        void LateUpdate()
        {
            if (menuController.IsGameplayInputBlocked || healthModule.IsDead)
            {
                return;
            }

            int count = Mathf.Min(slotActions.Length, InventoryModule.favoriteSlotCount);

            for (int i = 0; i < count; i++)
            {
                if (slotActions[i]?.action?.WasPressedThisFrame() != true)
                {
                    continue;
                }

                UseFavorite(i);
                return;
            }
        }

        void UseFavorite(int slot)
        {
            switch (inventoryModule.GetFavorite(slot))
            {
                case WeaponDefinition weaponDefinition:
                    if (!meleeWeaponCombatModule.IsAttacking && inventoryModule.Weapon != weaponDefinition)
                    {
                        inventoryModule.EquipWeapon(weaponDefinition);
                    }
                    break;
                case ShieldDefinition shieldDefinition:
                    if (inventoryModule.Shield != shieldDefinition)
                    {
                        inventoryModule.EquipShield(shieldDefinition);
                    }
                    break;
                case ConsumableDefinition consumableDefinition:
                    UseConsumable(consumableDefinition);
                    break;
            }
        }

        void UseConsumable(ConsumableDefinition consumableDefinition)
        {
            if (!inventoryModule.HasItem(consumableDefinition))
            {
                return;
            }

            if (consumableDefinition.TryUse(gameObject))
            {
                inventoryModule.RemoveItem(consumableDefinition);
            }
        }
    }
}
