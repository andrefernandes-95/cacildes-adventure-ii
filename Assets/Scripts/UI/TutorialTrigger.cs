using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AF
{
    public class TutorialTrigger : MonoBehaviour
    {
        [SerializeField] TutorialProgress tutorialProgress;
        [SerializeField] TutorialMessage tutorialMessage;
        [TextArea][SerializeField] string message;
        [SerializeField, Min(0f)] float delay = 0.5f;
        bool isShown = false;
        Coroutine showRoutine;

        private void OnEnable()
        {
        }

        private void OnDisable()
        {
            CancelShow();

            if (isShown)
            {
                tutorialMessage.Hide();
                isShown = false;
            }
        }


        void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player"))
            {
                return;
            }

            if (isShown)
            {
                return;
            }

            if (showRoutine != null)
            {
                return;
            }

            if (tutorialProgress.IsCompleted)
            {
                return;
            }

            showRoutine = StartCoroutine(ShowTutorial());
        }

        IEnumerator ShowTutorial()
        {
            yield return new WaitForSeconds(delay);
            showRoutine = null;

            if (tutorialProgress.IsCompleted)
            {
                yield break;
            }

            tutorialMessage.Show(message);
            isShown = true;
        }

        void CancelShow()
        {
            if (showRoutine == null)
            {
                return;
            }

            StopCoroutine(showRoutine);
            showRoutine = null;
        }

        void OnTriggerExit(Collider other)
        {
            if (!other.CompareTag("Player"))
            {
                return;
            }

            CancelShow();

            if (!isShown)
            {
                return;
            }

            isShown = false;
            tutorialMessage.Hide();
        }


        public void CompleteTutorial()
        {
            if (!isShown)
            {
                return;
            }

            if (tutorialProgress.IsCompleted)
            {
                return;
            }

            isShown = false;
            tutorialMessage.Hide();
            tutorialProgress.Complete();
        }
    }
}
