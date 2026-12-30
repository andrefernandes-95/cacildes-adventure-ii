namespace AF
{
    using UnityEngine;

    [CreateAssetMenu(fileName = "New Consumable", menuName = "AF/Items/Consumable")]
    public sealed class ConsumableDefinition : ItemDefinition
    {
        [SerializeField] ConsumableEffect[] effects;

        public bool TryUse(GameObject target)
        {
            if (effects == null || effects.Length == 0)
            {
                return false;
            }

            bool hasApplied = false;
            foreach (ConsumableEffect effect in effects)
            {
                if (effect == null)
                {
                    continue;
                }

                if (effect.TryApply(target))
                {
                    hasApplied = true;
                }

            }
            return hasApplied;
        }
    }
}
