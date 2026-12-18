namespace AF
{
    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.Events;

    public sealed class MeleeWeaponCombatModule : MonoBehaviour
    {
        [Header("Dependencies")]
        [SerializeField] InventoryModule inventoryModule;
        [SerializeField] WeaponVisualModule weaponVisualModule;
        [SerializeField] Animator animator;
        [SerializeField] PushModule pushModule;

        [Header("Unarmed")]
        [SerializeField] WeaponDefinition unarmedWeapon;

        [Header("Combo")]
        [SerializeField, Min(0f)] float comboCooldown = 0.4f;

        [Header("Animator States")]
        [SerializeField] List<int> hashedAttacks = new();
        [SerializeField, Min(0f)] float blendDuration = 0.1f;
        [SerializeField, Range(0f, 1f)] float chainAt = 0.65f;

        int comboIndex = 0;
        bool hasComboQueued = false;

        float nextAttackTime;
        bool IsLastAttack => comboIndex >= hashedAttacks.Count - 1;

        public bool IsAttacking
        {
            get;
            private set;
        }


        void Awake()
        {
            CollectAttackHashes();
        }

        void CollectAttackHashes()
        {
            hashedAttacks.Clear();

            WeaponDefinition weaponDefinition = GetWeaponDefinition();

            if (weaponDefinition == null)
            {
                return;
            }

            foreach (string attackAnimation in weaponDefinition.AttackAnimations)
            {
                hashedAttacks.Add(Animator.StringToHash(attackAnimation));
            }
        }

        void OnEnable()
        {
            inventoryModule.Changed += OnInventoryChanged;
        }

        void OnDisable()
        {
            inventoryModule.Changed -= OnInventoryChanged;
        }

        public bool TryAttack()
        {
            if (Time.time < nextAttackTime || (IsAttacking && IsLastAttack))
            {
                return false;
            }

            if (pushModule.IsGrabbing)
            {
                return false;
            }

            if (IsAttacking)
            {
                // Is Already Comboing
                if (hasComboQueued)
                {
                    return false;
                }

                // Perform combo
                hasComboQueued = true;
                return true;
            }

            // Start Attack
            WeaponDefinition weapon = GetWeaponDefinition();

            if (weapon == null || weapon.IsRange)
            {
                return false;
            }

            IsAttacking = true;

            PlayAttack();
            return true;
        }

        public WeaponDefinition GetWeaponDefinition()
        {
            if (inventoryModule.Weapon != null)
            {
                return inventoryModule.Weapon;
            }

            return unarmedWeapon;
        }

        void PlayAttack()
        {
            int idx = comboIndex % hashedAttacks.Count;
            animator.CrossFadeInFixedTime(hashedAttacks[idx], blendDuration, 0, 0f);
        }

        public void FinishAttack()
        {
            if (IsAttacking && IsLastAttack)
            {
                nextAttackTime = Time.time + comboCooldown;
            }

            IsAttacking = false;
            comboIndex = 0;
            hasComboQueued = false;
        }

        void OnInventoryChanged()
        {
            CollectAttackHashes();
        }

        public bool AttemptCombo(AnimatorStateInfo stateInfo)
        {
            if (!IsAttacking)
            {
                return false;
            }

            if (IsLastAttack)
            {
                return false;
            }

            if (!hasComboQueued)
            {
                return false;
            }

            if (stateInfo.normalizedTime > chainAt)
            {
                PerformCombo();
                return true;
            }

            return false;
        }

        void PerformCombo()
        {
            hasComboQueued = false;
            comboIndex++;
            PlayAttack();
        }

    }
}
