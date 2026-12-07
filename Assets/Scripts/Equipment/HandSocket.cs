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
            Transform target = Utils.FindChildRecursive(modelRoot, targetBoneName);

            if (target != null)
            {
                transform.SetParent(target);
                transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
            }
        }
    }
}
