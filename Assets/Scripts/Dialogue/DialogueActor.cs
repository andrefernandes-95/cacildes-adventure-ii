using UnityEngine;

namespace AF
{
    [CreateAssetMenu(menuName = "AF/Character/Character Data")]
    public sealed class CharacterData : ScriptableObject
    {
        [SerializeField] string id;
        [SerializeField] string displayName;
        [SerializeField] Texture2D portrait;

        public string Id => id;
        public string DisplayName => displayName;
        public Texture2D Portrait => portrait;
    }
}