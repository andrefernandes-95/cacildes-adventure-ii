using UnityEngine;

namespace AF
{
    public sealed class BladeTip : MonoBehaviour
    {
        [SerializeField] TrailRenderer trailRenderer;
        AudioSource audioSource;

        void Awake()
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.spatialBlend = 1f;
            audioSource.loop = false;
            audioSource.playOnAwake = false;

            Close();
        }

        public void Open(WeaponDefinition weaponDefinition)
        {
            audioSource.PlayOneShot(weaponDefinition.Swing);
            trailRenderer.emitting = true;
        }

        public void Close()
        {
            trailRenderer.emitting = false;
        }
    }
}
