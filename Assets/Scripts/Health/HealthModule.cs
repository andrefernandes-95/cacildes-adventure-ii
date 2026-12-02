using System;
using UnityEngine;
using UnityEngine.Events;

namespace AF
{
    public sealed class HealthModule : MonoBehaviour
    {
        [SerializeField, Min(1f)] float maxHealth = 100f;
        float equipmentHealthBonus;
        float equipmentDefense;

        public event Action<Vector3> onHit;
        public event Action<HealthModule> onDamagedBy;
        public event Action onDeath;
        public event Action onChange;

        public float MaxHealth => maxHealth + equipmentHealthBonus;

        public float Current
        {
            get;
            private set;
        }

        public bool IsDead => Current <= 0;

        void Awake()
        {
            Revive();
        }

        public void TakeDamage(float amount, Vector3 hitPosition, HealthModule attacker = null)
        {
            if (IsDead || amount <= 0)
            {
                return;
            }

            if (equipmentDefense > 0f)
            {
                float minimumDamage = Mathf.Min(1f, amount);
                amount = Mathf.Max(minimumDamage, amount - equipmentDefense);
            }

            SetCurrentHealth(Mathf.Max(0, Current - amount));

            Debug.Log($"{gameObject.name} took {Current - amount} DMG. Current health: {Current}");

            if (attacker != null && !IsDead)
            {
                onDamagedBy?.Invoke(attacker);
            }

            onHit?.Invoke(hitPosition);

            if (IsDead)
            {
                onDeath?.Invoke();
            }
        }

        public void Revive()
        {
            SetCurrentHealth(MaxHealth);
        }

        public void SetEquipmentBonuses(float healthBonus, float defense)
        {
            healthBonus = Mathf.Max(0f, healthBonus);
            defense = Mathf.Max(0f, defense);
            if (equipmentHealthBonus == healthBonus && equipmentDefense == defense)
            {
                return;
            }

            equipmentHealthBonus = healthBonus;
            equipmentDefense = defense;
            SetCurrentHealth(Mathf.Min(Current, MaxHealth));
        }

        public void SetCurrentHealth(float value)
        {
            Current = value;
            onChange?.Invoke();
        }
    }
}
