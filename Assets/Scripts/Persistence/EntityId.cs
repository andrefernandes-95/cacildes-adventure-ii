using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AF
{
    public sealed class EntityId : MonoBehaviour
    {
        [SerializeField] private string id;

        public string Id
        {
            get
            {
                return id;
            }
        }

#if UNITY_EDITOR
        void OnValidate()
        {
            if (!gameObject.scene.IsValid())
            {
                return;
            }

            if (string.IsNullOrEmpty(id))
            {
                GenerateId();
                return;
            }

            if (!IsUnique())
            {
                GenerateId();
            }
        }

        bool IsUnique()
        {
            EntityId[] allIdentities = Resources.FindObjectsOfTypeAll<EntityId>();

            foreach (EntityId other in allIdentities)
            {
                if (other == this)
                {
                    continue;
                }

                if (other.id == id)
                {
                    return false;
                }
            }

            return true;
        }

        void GenerateId()
        {
            id = Guid.NewGuid().ToString();
        }
#endif
    }
}
