namespace AF
{
    using UnityEngine;

    [CreateAssetMenu(fileName = "New Spell", menuName = "AF/Items/Spell")]
    public sealed class SpellDefinition : ItemDefinition
    {
        [Header("Casting")]
        [SerializeField, Min(0f)] float manaCost = 10f;

        [Header("Projectile")]
        [SerializeField, Min(0f)] float damage = 20f;
        [SerializeField] GameObject projectilePrefab;

        public float ManaCost => manaCost;
        public float Damage => damage;
        public GameObject ProjectilePrefab => projectilePrefab;

    }
}
