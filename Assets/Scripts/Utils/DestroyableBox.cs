using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace AF
{
    public sealed class DestroyableBox : MonoBehaviour
    {
        [SerializeField] HealthModule healthModule;

        void OnEnable()
        {
            healthModule.onDeath += OnDeath;
        }

        void OnDisable()
        {
            healthModule.onDeath -= OnDeath;
        }

        void OnTriggerStay(Collider other)
        {
            if (other.CompareTag("Player") && other.TryGetComponent(out DodgeModule dodgeModule) && dodgeModule.IsDodging && isActiveAndEnabled)
            {
                healthModule.TakeDamage(999, other.transform.position, null);
            }
        }

        void OnDeath()
        {
            gameObject.SetActive(false);
        }
    }
}