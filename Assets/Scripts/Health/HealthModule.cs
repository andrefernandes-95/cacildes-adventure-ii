using System;
using UnityEngine;
using UnityEngine.Events;

namespace AF
{
    public sealed class HealthModule : MonoBehaviour
    {
        [SerializeField, Min(1f)] float maxHealth = 100f;

        public event Action<Vector3> onHit;
        public event Action<HealthModule> onDamagedBy;
        public event Action onDeath;
        public event Action onChange;

        public float MaxHealth => maxHealth;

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
            SetCurrentHealth(maxHealth);
        }

        public void SetCurrentHealth(float value)
        {
            Current = value;
            onChange?.Invoke();
        }

        public void Heal(float amount)
        {
            if (IsDead)
            {
                return;
            }

            if (amount <= 0)
            {
                return;
            }

            SetCurrentHealth(Mathf.Min(Current + amount, MaxHealth));
        }
    }
}
