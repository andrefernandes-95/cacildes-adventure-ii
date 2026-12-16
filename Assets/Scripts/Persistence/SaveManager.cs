using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Scripting.LifecycleManagement;

namespace AF
{
    [AutoStaticsCleanup]
    public sealed partial class SaveManager : MonoBehaviour
    {
        SaveSession saveSession;
        bool isLoadingScene;

        public event Action SceneReady;

        public static SaveManager Instance
        {
            get;
            private set;
        }

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;

            saveSession = new();
            DontDestroyOnLoad(gameObject);
        }

        void OnDestroy()
        {
            if (Instance != this)
            {
                return;
            }

            Instance = null;
        }

        public void SaveGame()
        {
            if (isLoadingScene)
            {
                return;
            }

            try
            {
                Scene currentScene = SceneManager.GetActiveScene();
                saveSession.Save(currentScene);
                Debug.Log("Game saved", this);
            }
            catch (Exception exception)
            {
                Debug.LogError($"Could not save game: {exception}", this);
            }
        }

        public void LoadGame()
        {
            if (isLoadingScene)
            {
                return;
            }

            try
            {
                saveSession.Load();
                string scenePath = saveSession.SavedScenePath;

                if (!Application.CanStreamedLevelBeLoaded(scenePath))
                {
                    Debug.LogError($"Saved scene cannot be loaded: {scenePath}", this);
                    return;
                }

                StartCoroutine(LoadScene(scenePath));
            }
            catch (Exception exception)
            {
                Debug.LogError($"Could not load game: {exception}", this);
            }
        }

        public void ChangeScene(string scenePath)
        {
            if (isLoadingScene)
            {
                return;
            }

            if (!Application.CanStreamedLevelBeLoaded(scenePath))
            {
                Debug.LogError($"Saved scene cannot be loaded: {scenePath}", this);
                return;
            }

            try
            {
                Scene currentScene = SceneManager.GetActiveScene();
                saveSession.CaptureScene(currentScene);
                StartCoroutine(LoadScene(scenePath));
            }
            catch (Exception exception)
            {
                Debug.LogError($"Could not change scene: {exception}", this);
            }
        }

        IEnumerator LoadScene(string scenePath)
        {
            isLoadingScene = true;

            AsyncOperation operation = SceneManager.LoadSceneAsync(scenePath);
            yield return operation;

            Scene loadedScene = SceneManager.GetActiveScene();

            try
            {
                saveSession.RestoreScene(loadedScene);
                SceneReady?.Invoke();
            }
            catch (Exception exception)
            {
                Debug.LogError($"Could not restore scene state: {exception}", this);
            }
            finally
            {
                isLoadingScene = false;
            }
        }
    }
}