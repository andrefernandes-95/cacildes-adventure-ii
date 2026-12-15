using System;
using System.Collections.Generic;
using UnityEngine;

namespace AF
{
    [RequireComponent(typeof(EntityId))]
    public sealed class SaveableEntity : MonoBehaviour
    {
        public string EntityId
        {
            get
            {
                return GetComponent<EntityId>().Id;
            }
        }

        public void RestoreState(EntitySaveData entitySaveData)
        {
            MonoBehaviour[] components = GetComponents<MonoBehaviour>();

            foreach (ComponentSaveData componentData in entitySaveData.components)
            {
                bool found = false;

                foreach (MonoBehaviour component in components)
                {
                    if (component is not ISaveable saveable)
                    {
                        continue;
                    }

                    if (saveable.SaveKey != componentData.key)
                    {
                        continue;
                    }

                    saveable.RestoreState(componentData.state);
                    found = true;
                    break;
                }

                if (!found)
                {
                    Debug.LogWarning($"Save component '{componentData.key}' was not found on '{gameObject.name}'", this);
                }
            }
        }

        public EntitySaveData CaptureState()
        {
            EntityId entity = GetComponent<EntityId>();

            if (entity == null || string.IsNullOrEmpty(entity.Id))
            {
                throw new InvalidOperationException($"Entity '{gameObject.name}' has no ID");
            }

            EntitySaveData entitySaveData = new();
            entitySaveData.entityId = entity.Id;

            HashSet<string> keys = new();

            MonoBehaviour[] components = GetComponents<MonoBehaviour>();
            foreach (MonoBehaviour component in components)
            {
                if (component is not ISaveable saveable)
                {
                    continue;
                }

                string key = saveable.SaveKey;

                if (string.IsNullOrEmpty(key))
                {
                    throw new InvalidOperationException($"A save component on '{gameObject.name}' has no key.");
                }

                if (!keys.Add(key))
                {
                    throw new InvalidOperationException($"Duplicate key '{key}' on '{gameObject.name}'.");
                }

                ComponentSaveData componentSaveData = new();
                componentSaveData.key = key;
                componentSaveData.state = saveable.CaptureState();

                entitySaveData.components.Add(componentSaveData);
            }

            return entitySaveData;
        }
    }
}