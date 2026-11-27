using UnityEngine;

namespace AF
{
    public sealed class Billboard : MonoBehaviour
    {
        void LateUpdate()
        {
            transform.SetPositionAndRotation(transform.position, Camera.main.transform.rotation);
        }

    }
}