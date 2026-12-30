using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AF
{
    public sealed class SaveSession
    {
        readonly string savePath;

        SaveData data = new();

        public SaveSession()
        {
            savePath = Path.Combine(Application.persistentDataPath, "save.json");
        }

        public bool HasSave
        {
            get
            {
                return File.Exists(savePath);
            }
        }

        public string SavedScenePath
        {
            get
            {
                return data.scenePath;
            }
        }

        public void CaptureScene(Scene scene)
        {
            InventoryModule inventoryModule = FindInventory(scene);
            if (inventoryModule != null)
            {
                inventoryModule.CaptureInventory(data);
            }

            SceneSaveData capturedScene = SceneSaveCapture.Capture(scene);

            for (int i = 0; i < data.scenes.Count; i++)
            {
                if (data.scenes[i].scenePath != scene.path)
                {
                    continue;
                }

                data.scenes[i] = capturedScene;
                return;
            }

            data.scenes.Add(capturedScene);
        }

        public void RestoreScene(Scene scene)
        {
            InventoryModule inventoryModule = FindInventory(scene);
            if (inventoryModule != null)
            {
                inventoryModule.RestoreInventory(data);
            }

            foreach (SceneSaveData savedScene in data.scenes)
            {
                if (savedScene.scenePath != scene.path)
                {
                    continue;
                }

                SceneSaveRestore.Restore(scene, savedScene);

                if (inventoryModule == null || savedScene.drops == null)
                {
                    return;
                }

                foreach (SavedDrop drop in savedScene.drops)
                {
                    ItemDefinition item = inventoryModule.FindItem(drop.itemId);

                    if (item == null || item.DropPrefab == null)
                    {
                        continue;
                    }

                    ItemPickup pickup = Object.Instantiate(item.DropPrefab, drop.position, drop.rotation);
                    pickup.InitializeDrop(drop.quantity);
                }

                return;
            }
        }

        public void Save(Scene currentScene)
        {
            CaptureScene(currentScene);
            data.scenePath = currentScene.path;
            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(savePath, json);
        }

        public void Load()
        {
            if (!HasSave)
            {
                throw new FileNotFoundException("No save file was found", savePath);
            }

            string json = File.ReadAllText(savePath);
            SaveData loadedData = JsonUtility.FromJson<SaveData>(json);

            if (loadedData == null)
            {
                throw new InvalidDataException("The save file is invalid");
            }
            if (loadedData.scenes == null)
            {
                throw new InvalidDataException("The saved scenes are missing");
            }

            if (string.IsNullOrWhiteSpace(loadedData.scenePath))
            {
                throw new InvalidDataException("The saved scene path is missing");
            }

            data = loadedData;
        }

        static InventoryModule FindInventory(Scene scene)
        {
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                InventoryModule inventoryModule = root.GetComponentInChildren<InventoryModule>(true);
                if (inventoryModule != null && inventoryModule.CompareTag("Player"))
                {
                    return inventoryModule;
                }
            }

            return null;
        }
    }
}
