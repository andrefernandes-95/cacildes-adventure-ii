namespace AF
{
    using System.Collections;
    using Ink.UnityIntegration;
    using UnityEngine;
    using UnityEngine.SceneManagement;

    [RequireComponent(typeof(DialogueController))]
    public sealed class DialogueAutoStart : MonoBehaviour
    {
        [Header("Required References")]
        [SerializeField] InkFile story;

        [Header("Optional Settings")]
        [Tooltip("Stays in the current scene after the dialogue closes if left empty.")]
        [SerializeField] string nextScene;

        DialogueController dialogue;
        Coroutine startup;

        void OnEnable()
        {
            dialogue = GetComponent<DialogueController>();
            startup = StartCoroutine(PlayWhenReady());
        }

        void OnDisable()
        {
            if (startup != null)
            {
                StopCoroutine(startup);
            }

            dialogue.Closed -= LoadNextScene;
        }

        IEnumerator PlayWhenReady()
        {
            yield return new WaitUntil(() =>
            {
                return dialogue.IsReady;
            });
            startup = null;

            if (!dialogue.TryStart(story))
            {
                Debug.LogError("The scene could not start its Ink dialogue.", this);
                yield break;
            }

            if (string.IsNullOrWhiteSpace(nextScene))
            {
                yield break;
            }

            dialogue.Closed += LoadNextScene;
        }

        void LoadNextScene()
        {
            dialogue.Closed -= LoadNextScene;
            SceneManager.LoadSceneAsync(nextScene);
        }
    }
}
