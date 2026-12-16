using System;
using UnityEngine;

namespace AF
{
    public sealed class TutorialProgress : MonoBehaviour, ISaveable
    {
        [Serializable]
        sealed class TutorialState
        {
            public bool completed;
        }

        bool completed;

        public bool IsCompleted
        {
            get
            {
                return completed;
            }
        }

        public string SaveKey => "tutorial-progress";

        public void Complete()
        {
            completed = true;
        }

        public string CaptureState()
        {
            TutorialState state = new();
            state.completed = completed;
            return JsonUtility.ToJson(state);
        }

        public void RestoreState(string state)
        {
            TutorialState tutorialState = JsonUtility.FromJson<TutorialState>(state);
            if (tutorialState == null)
            {
                Debug.LogError("Could not restore tutorial state.", this);
                return;
            }

            completed = tutorialState.completed;
        }
    }
}