namespace AF
{
    using UnityEngine;

    [CreateAssetMenu(fileName = "New Shield", menuName = "AF/Items/Shield")]
    public sealed class ShieldDefinition : ItemDefinition
    {
        [Header("Shield")]
        [Tooltip("% of physical damage blocked: 0 = 0%, 1 = 100%")]
        [SerializeField, Range(0f, 1f)] float physicalBlock = 0.5f;

        [Header("Visual")]
        [SerializeField] GameObject equippedPrefab;

        public float PhysicalBlock => physicalBlock;
        public GameObject EquippedPrefab => equippedPrefab;

    }
}
