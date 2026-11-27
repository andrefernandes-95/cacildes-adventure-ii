namespace AF
{
    using UnityEngine;

    public abstract class ItemDefinition : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField] string displayName;
        [TextArea(2, 5)][SerializeField] string description;
        [SerializeField] Sprite icon;

        public string DisplayName => displayName;
        public string Description => description;
        public Sprite Icon => icon;
    }
}
