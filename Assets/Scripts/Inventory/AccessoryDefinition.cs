namespace AF
{
    using UnityEngine;

    [CreateAssetMenu(fileName = "New Accessory", menuName = "AF/Items/Accessory")]
    public sealed class AccessoryDefinition : ItemDefinition
    {
        [Header("Bonuses")]
        [SerializeField, Min(0f)] float bonusMaxHealth;

        public float BonusMaxHealth => bonusMaxHealth;

    }
}
