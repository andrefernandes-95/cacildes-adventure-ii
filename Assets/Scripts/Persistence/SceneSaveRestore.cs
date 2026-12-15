using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AF
{
    public static class SceneSaveRestore
    {
        public static void Restore(Scene scene, SceneSaveData sceneSaveData)
        {
            if (!scene.IsValid())
            {
                throw new InvalidOperationException("This scene is invalid.");
            }
            if (!scene.isLoaded)
            {
                throw new InvalidOperationException("This scene is not loaded.");
            }
            if (sceneSaveData == null)
            {
                throw new ArgumentNullException(nameof(sceneSaveData));
            }
            if (sceneSaveData.scenePath != scene.path)
            {
                throw new InvalidOperationException("The save data belongs to a different scene");
            }

            Dictionary<string, SaveableEntity> entities = FindEntities(scene);

            foreach (EntitySaveData entitySaveData in sceneSaveData.entities)
            {
                if (!entities.TryGetValue(entitySaveData.entityId, out SaveableEntity entity))
                {
                    Debug.LogWarning($"Saved entitity '{entitySaveData.entityId}' was not found in scene '{scene.name}'");
                    continue;
                }

                entity.RestoreState(entitySaveData);
            }
        }

        static Dictionary<string, SaveableEntity> FindEntities(Scene scene)
        {
            Dictionary<string, SaveableEntity> entities = new();

            foreach (GameObject root in scene.GetRootGameObjects())
            {
                SaveableEntity[] found = root.GetComponentsInChildren<SaveableEntity>(true);

                foreach (SaveableEntity entity in found)
                {
                    string id = entity.EntityId;

                    if (string.IsNullOrWhiteSpace(id))
                    {
                        throw new InvalidOperationException($"Entity '{entity.name}' has no ID.");
                    }

                    if (!entities.TryAdd(id, entity))
                    {
                        throw new InvalidOperationException($"Duplicate entitiy id in scene: '{id}'");
                    }
                }
            }

            return entities;
        }
    }
}