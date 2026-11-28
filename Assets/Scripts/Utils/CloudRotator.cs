namespace AF
{
    using UnityEngine;

    public sealed class CloudRotator : MonoBehaviour
    {
        [Tooltip("Rotation speed around the local Y axis, in degrees per second.")]
        [SerializeField] float degreesPerSecond = 1f;

        void Update()
        {
            transform.Rotate(0f, degreesPerSecond * Time.deltaTime, 0f, Space.Self);
        }
    }
}
