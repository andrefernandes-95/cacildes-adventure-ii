namespace AF
{
    using UnityEngine;

    [CreateAssetMenu(fileName = "New Consumable", menuName = "AF/Items/Consumable")]
    public sealed class ConsumableDefinition : ItemDefinition
    {
        [Header("Resource Recovery")]
        [SerializeField, Min(0f)] float restoreHealth;

        public float RestoreHealth => restoreHealth;

    }
}
