
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AF
{
    public static class SceneSaveCapture
    {
        public static SceneSaveData Capture(Scene scene)
        {
            if (!scene.IsValid())
            {
                throw new InvalidOperationException("The scene is invalid.");
            }

            if (!scene.isLoaded)
            {
                throw new InvalidOperationException("The scene is not loaded.");
            }

            SceneSaveData sceneSaveData = new();
            sceneSaveData.scenePath = scene.path;

            HashSet<string> entityIds = new();
            GameObject[] roots = scene.GetRootGameObjects();

            foreach (GameObject root in roots)
            {
                foreach (ItemPickup pickup in root.GetComponentsInChildren<ItemPickup>())
                {
                    if (!pickup.IsDrop)
                    {
                        continue;
                    }

                    if (!pickup.CanInteract)
                    {
                        continue;
                    }

                    SavedDrop drop = new();
                    drop.itemId = pickup.Item.SaveId;
                    drop.quantity = pickup.Quantity;
                    drop.position = pickup.transform.position;
                    drop.rotation = pickup.transform.rotation;
                    sceneSaveData.drops.Add(drop);
                }

                SaveableEntity[] entities = root.GetComponentsInChildren<SaveableEntity>(true);

                foreach (SaveableEntity entity in entities)
                {
                    EntitySaveData entitySaveData = entity.CaptureState();

                    if (!entityIds.Add(entitySaveData.entityId))
                    {
                        throw new InvalidOperationException($"Duplicate entity ID in scene: " + $"'{entitySaveData.entityId}'");
                    }

                    sceneSaveData.entities.Add(entitySaveData);
                }
            }

            return sceneSaveData;
        }
    }
}
