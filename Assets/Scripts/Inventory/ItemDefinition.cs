namespace AF
{
    using UnityEngine;

    public abstract class ItemDefinition : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField] string displayName;
        [TextArea(2, 5)][SerializeField] string description;
        [SerializeField] Sprite icon;

        [Header("Persistence")]
        [SerializeField] string saveId;

        [Header("Optional References")]
        [SerializeField] ItemPickup dropPrefab;

        public string DisplayName => displayName;
        public string Description => description;
        public Sprite Icon => icon;

        public string SaveId
        {
            get
            {
                return saveId;
            }
        }

        public ItemPickup DropPrefab
        {
            get
            {
                return dropPrefab;
            }
        }
    }
}
