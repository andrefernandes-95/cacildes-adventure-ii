using UnityEngine;

namespace AF
{
    public sealed class HitDropSpawner : MonoBehaviour, ISaveable
    {
        [SerializeField] HealthModule healthModule;
        [SerializeField] GameObject dropPrefab;
        [SerializeField] Transform spawnPoint;

        [Header("Drop")]
        [SerializeField, Min(0f)] float upwardForce = 4f;
        [SerializeField, Min(0f)] float sidewaysForce = 2f;

        [Header("Drop Limit")]
        [SerializeField, Min(0)] int maxDrops = 5;
        int dropsSpawned;

        [Header("Persistence")]
        public string SaveKey => "drop-spawner";

        [System.Serializable]
        sealed class DropSpawnerState
        {
            public int dropsSpawned;
        }

        void OnEnable()
        {
            healthModule.onHit += SpawnDrop;
        }

        void OnDisable()
        {
            healthModule.onHit -= SpawnDrop;
        }

        void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player") && other.TryGetComponent(out DodgeModule dodgeModule) && dodgeModule.IsDodging)
            {
                SpawnDrop(other.transform.position);
            }
        }
        void SpawnDrop(Vector3 hitPosition)
        {
            if (dropsSpawned >= maxDrops)
            {
                return;
            }

            GameObject drop = Instantiate(dropPrefab, spawnPoint.position, Quaternion.identity);

            if (!drop.TryGetComponent(out Rigidbody rigidbody))
            {
                Destroy(drop.gameObject);
                return;
            }

            Vector3 randomDirection = Random.insideUnitCircle;
            Vector3 impulse = new Vector3(randomDirection.x * sidewaysForce, upwardForce, randomDirection.y * sidewaysForce);
            rigidbody.AddForce(impulse, ForceMode.Impulse);
            dropsSpawned++;
        }

        public string CaptureState()
        {
            DropSpawnerState state = new DropSpawnerState();
            state.dropsSpawned = dropsSpawned;
            return JsonUtility.ToJson(state);
        }

        public void RestoreState(string state)
        {
            DropSpawnerState savedState = JsonUtility.FromJson<DropSpawnerState>(state);

            if (savedState == null)
            {
                Debug.LogError("Could not restore drop spawner state", this);
                return;
            }

            dropsSpawned = savedState.dropsSpawned;
        }
    }
}
