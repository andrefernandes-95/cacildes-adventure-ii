using UnityEngine;

namespace AF
{
    [CreateAssetMenu(menuName = "AF/Consumable Effects/Heal")]
    public sealed class HealEffect : ConsumableEffect
    {
        [SerializeField, Min(1f)] float amount = 50f;

        public override bool TryApply(GameObject target)
        {
            if (!target.TryGetComponent(out HealthModule healthModule))
            {
                return false;
            }

            if (healthModule.IsDead)
            {
                return false;
            }

            if (healthModule.Current >= healthModule.MaxHealth)
            {
                return false;
            }

            healthModule.Heal(amount);
            return true;
        }
    }
}
