using UnityEngine;

namespace AF
{
    public sealed class TutorialWalk : MonoBehaviour
    {
        [SerializeField] TutorialMessage tutorialMessage;
        [TextArea][SerializeField] string message;

        bool hasShown = false;
        bool hasHidden = false;

        void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player") && !hasShown)
            {
                Debug.Log("message");
                hasShown = true;
                tutorialMessage.Show(message);
            }
        }

        void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("Player") && hasShown && !hasHidden)
            {
                hasHidden = true;
                tutorialMessage.Hide();
            }
        }
    }
}
