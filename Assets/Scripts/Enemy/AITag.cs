using UnityEngine;

namespace AF
{
    public sealed class AITag : MonoBehaviour
    {
        [SerializeField] string tag;

        public string Tag => tag;

        public bool IsFriendly(AITag source)
        {
            return source.Tag.Equals(Tag);
        }
    }
}