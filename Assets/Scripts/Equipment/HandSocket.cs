using UnityEngine;

namespace AF
{
    public sealed class HandSocket : MonoBehaviour
    {
        [SerializeField] Transform modelRoot;

        [SerializeField] bool isRightHand = true;
        [SerializeField] string targetBoneName = "prop_r";

        void OnEnable()
        {
            AttachSocket();
        }

        void OnDisable()
        {
        }

        void AttachSocket()
        {
            AttachToModel(modelRoot);
        }

        public bool AttachToModel(Transform model)
        {
            if (model == null)
            {
                return false;
            }

            Transform target = Utils.FindChildRecursive(model, targetBoneName);
            if (target == null)
            {
                return false;
            }

            transform.SetParent(target, false);
            transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
            return true;
        }
    }
}
