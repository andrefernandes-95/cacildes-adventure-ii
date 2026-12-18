using UnityEngine;

namespace AF
{
    public sealed class TutorialArmorHitNotifier : MonoBehaviour
    {
        [SerializeField] HealthModule[] armors;
        [SerializeField] TutorialTrigger tutorialTrigger;

        void OnEnable()
        {
            foreach (HealthModule healthModule in armors)
            {
                healthModule.onHit += OnHit;
                healthModule.onDeath += OnDeath;
            }
        }

        void OnDisable()
        {

            foreach (HealthModule healthModule in armors)
            {
                healthModule.onHit -= OnHit;
                healthModule.onDeath -= OnDeath;
            }
        }

        void OnHit(Vector3 _)
        {
            tutorialTrigger.CompleteTutorial();
        }
        void OnDeath()
        {
            tutorialTrigger.CompleteTutorial();
        }
    }
}