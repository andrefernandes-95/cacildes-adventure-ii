using UnityEngine;

namespace AF
{
    public sealed class FootstepSurface : MonoBehaviour
    {
        [SerializeField] AudioData sounds;
        public AudioData Sounds => sounds;
    }
}
