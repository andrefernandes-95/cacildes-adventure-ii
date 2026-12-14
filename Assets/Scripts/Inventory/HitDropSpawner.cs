using UnityEngine;

namespace AF
{
    public sealed class HitDropSpawner : MonoBehaviour
    {
        [SerializeField] HealthModule healthModule;
        [SerializeField] GameObject dropPrefab;
        [SerializeField] Transform spawnPoint;

        [Header("Drop")]
        [SerializeField, Min(0f)] float upwardForce = 4f;
        [SerializeField, Min(0f)] float sidewaysForce = 2f;

        void OnEnable()
        {
            healthModule.onHit += SpawnDrop;
        }

        void OnDisable()
        {
            healthModule.onHit -= SpawnDrop;
        }

        void SpawnDrop(Vector3 hitPosition)
        {
            GameObject drop = Instantiate(dropPrefab, spawnPoint.position, Quaternion.identity);

            if (!drop.TryGetComponent(out Rigidbody rigidbody))
            {
                Destroy(drop.gameObject);
                return;
            }

            Vector3 randomDirection = Random.insideUnitCircle;
            Vector3 impulse = new Vector3(randomDirection.x * sidewaysForce, upwardForce, randomDirection.y * sidewaysForce);
            rigidbody.AddForce(impulse, ForceMode.Impulse);
        }
    }
}
