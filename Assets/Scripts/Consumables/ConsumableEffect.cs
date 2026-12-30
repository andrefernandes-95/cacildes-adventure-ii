using UnityEngine;

namespace AF
{
    public abstract class ConsumableEffect : ScriptableObject
    {
        public abstract bool TryApply(GameObject target);
    }
}