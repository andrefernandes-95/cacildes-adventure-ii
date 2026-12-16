using System.Collections;
using UnityEngine;

namespace AF
{
    public sealed class TutorialWalk : MonoBehaviour
    {
        [SerializeField] TutorialProgress tutorialProgress;
        [SerializeField] TutorialMessage tutorialMessage;
        [TextArea][SerializeField] string message;
        [SerializeField, Min(0f)] float delay = 0.5f;

        bool hasShown = false;
        bool hasHidden = false;

        void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player") && !hasShown && !tutorialProgress.IsCompleted)
            {
                hasShown = true;
                StartCoroutine(ShowTutorial());
            }
        }

        IEnumerator ShowTutorial()
        {
            yield return new WaitForSeconds(delay);

            if (!hasHidden)
            {
                tutorialMessage.Show(message);
            }
        }

        void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("Player") && !hasHidden)
            {
                hasHidden = true;
                tutorialMessage.Hide();
                tutorialProgress.Complete();
            }
        }
    }
}
