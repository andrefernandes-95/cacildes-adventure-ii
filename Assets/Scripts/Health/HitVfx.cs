using UnityEngine;

namespace AF
{
    public sealed class HitVfx : MonoBehaviour
    {
        [SerializeField] HealthModule healthModule;
        [SerializeField] GameObject prefab;
        [SerializeField] float lifetime = 15f;

        void OnEnable()
        {
            healthModule.onHit += OnHit;
        }

        void OnDisable()
        {
            healthModule.onHit -= OnHit;
        }

        void OnHit(Vector3 hitPosition)
        {
            GameObject instance = Instantiate(prefab, hitPosition, Quaternion.identity);

            Destroy(instance, lifetime);
        }

        void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player") && other.TryGetComponent(out DodgeModule dodgeModule) && dodgeModule.IsDodging)
            {
                OnHit(other.transform.position);
            }
        }
    }
}
