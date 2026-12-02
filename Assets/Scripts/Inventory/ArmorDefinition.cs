namespace AF
{
    using UnityEngine;

    [CreateAssetMenu(fileName = "New Armor", menuName = "AF/Items/Armor")]
    public sealed class ArmorDefinition : ItemDefinition
    {
        [Header("Defense")]
        [SerializeField, Min(0f)] float defense;

        [Header("Visual")]
        [Tooltip("Full character model using the same rig and weapon hand bone as the default model.")]
        [SerializeField] GameObject equippedPrefab;

        public float Defense => defense;
        public GameObject EquippedPrefab => equippedPrefab;

    }
}
