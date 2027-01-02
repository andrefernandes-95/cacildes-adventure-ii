using System;
using UnityEngine;

namespace AF
{
    [RequireComponent(typeof(HealthModule))]
    public sealed class EnemyLoot : MonoBehaviour
    {

        [Serializable]
        sealed class LootEntry
        {
            public ItemDefinition item;
            [Min(1)] public int quantity = 1;
            [Range(0f, 1f)] public float chance = 1f;
        }

        [Header("Optional References")]
        [SerializeField] GoldPickup coinPrefab;
        [SerializeField] Transform dropPoint;

        [Header("Rewards")]
        [SerializeField, Min(0)] int coinValue = 25;
        [SerializeField] LootEntry[] loot = Array.Empty<LootEntry>();

        HealthModule healthModule;

        void Awake()
        {
            healthModule = GetComponent<HealthModule>();
        }

        void OnEnable()
        {
            healthModule.onDeath += DropRewards;
        }

        void OnDisable()
        {
            healthModule.onDeath -= DropRewards;
        }

        void DropRewards()
        {
            Vector3 position = transform.position + Vector3.up * 0.5f;

            if (dropPoint != null)
            {
                position = dropPoint.position;
            }

            if (coinPrefab != null && coinValue > 0)
            {
                GoldPickup coin = Instantiate(coinPrefab, position, Quaternion.identity);
                coin.Initialize(coinValue);
            }

            foreach (LootEntry entry in loot)
            {
                if (entry == null || entry.item == null)
                {
                    continue;
                }

                if (entry.chance <= 0f)
                {
                    continue;
                }

                if (entry.chance < 1f && UnityEngine.Random.value >= entry.chance)
                {
                    continue;
                }

                ItemPickup prefab = entry.item.DropPrefab;
                if (prefab == null || prefab.Item != entry.item)
                {
                    continue;
                }

                Vector2 offset = UnityEngine.Random.insideUnitCircle * 0.5f;
                Vector3 dropPosition = position + new Vector3(offset.x, 0f, offset.y);

                ItemPickup pickup = Instantiate(prefab, dropPosition, Quaternion.identity);
                pickup.InitializeDrop(entry.quantity);
            }
        }

    }
}