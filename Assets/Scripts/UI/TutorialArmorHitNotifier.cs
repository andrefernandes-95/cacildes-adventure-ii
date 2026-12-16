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
            }
        }

        void OnDisable()
        {

            foreach (HealthModule healthModule in armors)
            {
                healthModule.onHit -= OnHit;
            }
        }

        void OnHit(Vector3 _)
        {
            tutorialTrigger.CompleteTutorial();
        }
    }
}