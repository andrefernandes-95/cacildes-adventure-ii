using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace AF
{
    public sealed class Respawnable : MonoBehaviour
    {
        [SerializeField] HealthModule healthModule;
        [SerializeField] float respawnEventDelay = 5f;
        Coroutine RespawnCoroutine;

        public UnityEvent OnDeathEvent;
        public UnityEvent OnRespawnEvent;

        [Header("Bounce Settings")]
        [SerializeField] bool useRespawnBounce = true;
        [SerializeField] float bounceScale = 1.1f;
        [SerializeField] float bounceDuration = 0.12f;

        void OnEnable()
        {
            healthModule.onDeath += OnDeath;
        }

        void OnDisable()
        {
            healthModule.onDeath -= OnDeath;
        }

        void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player") && other.TryGetComponent(out DodgeModule dodgeModule) && dodgeModule.IsDodging)
            {
                OnDeath();
            }
        }

        void OnDeath()
        {

            if (RespawnCoroutine != null)
            {
                StopCoroutine(RespawnCoroutine);
            }

            RespawnCoroutine = StartCoroutine(WaitAndRespawn());
        }

        IEnumerator WaitAndRespawn()
        {
            if (useRespawnBounce)
            {
                yield return RespawnBounce();
            }

            OnDeathEvent.Invoke();

            yield return new WaitForSeconds(respawnEventDelay);

            healthModule.Revive();
            OnRespawnEvent.Invoke();

            if (useRespawnBounce)
            {
                yield return RespawnBounce();
            }
        }

        IEnumerator RespawnBounce()
        {
            Vector3 originalScale = transform.localScale;
            Vector3 targetScale = originalScale * bounceScale;

            float time = 0f;

            while (time < bounceDuration)
            {
                time += Time.deltaTime;

                // Time Passed / Total Time (i.e. 4/10 = 0.4, 40%)
                float t = time / bounceDuration;

                transform.localScale = Vector3.Lerp(
                    originalScale,
                    targetScale,
                    t
                );

                yield return null;
            }

            time = 0f;

            while (time < bounceDuration)
            {
                time += Time.deltaTime;
                float t = time / bounceDuration;

                transform.localScale = Vector3.Lerp(
                    targetScale,
                    originalScale,
                    t
                );

                yield return null;
            }

            transform.localScale = originalScale;
        }
    }
}