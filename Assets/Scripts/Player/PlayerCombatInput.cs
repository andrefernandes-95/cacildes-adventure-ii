namespace AF
{
    using UnityEngine;
    using UnityEngine.InputSystem;

    public sealed class PlayerCombatInput : MonoBehaviour
    {
        [SerializeField] MeleeWeaponCombatModule meleeCombatModule;
        [SerializeField] MenuController menuController;
        [SerializeField] InputActionReference attackAction;

        InputAction attack;
        bool enabledActionHere;

        void OnEnable()
        {
            attack = attackAction.action;
            enabledActionHere = !attack.enabled;

            if (enabledActionHere)
            {
                attack.Enable();
            }
        }

        void OnDisable()
        {
            if (enabledActionHere)
            {
                attack.Disable();
            }

            attack = null;
        }

        void LateUpdate()
        {
            if (attack == null)
            {
                return;
            }

            if (menuController.IsGameplayInputBlocked)
            {
                return;
            }

            if (attack.WasPressedThisFrame())
            {
                meleeCombatModule.TryAttack();
            }
        }
    }
}
