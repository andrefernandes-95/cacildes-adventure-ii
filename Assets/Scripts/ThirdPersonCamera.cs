namespace AF
{
    using UnityEngine;
    using UnityEngine.InputSystem;

    public sealed class ThirdPersonCamera : MonoBehaviour
    {
        [Header("Input Actions")]
        [SerializeField] InputActionReference mouseLook;

        [Header("Sensitivity")]
        [SerializeField, Min(0f)] float mouseSensitivity = 0.12f;

        [SerializeField] bool invertY = false;

        [Header("Vertical Limits")]
        [SerializeField] float minPitch = -30f;
        [SerializeField] float maxPitch = 90f;

        float yaw;
        float pitch;

        bool isEnabled = true;
        public bool IsEnabled => isEnabled;

        void Awake()
        {
            Vector3 initialRotation = transform.eulerAngles;
            yaw = initialRotation.y;
            pitch = Mathf.DeltaAngle(0f, initialRotation.x);
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        }

        void OnEnable()
        {
            mouseLook?.action?.Enable();
        }

        void OnDisable()
        {
            mouseLook?.action?.Disable();
        }

        void LateUpdate()
        {
            if (!IsEnabled)
            {
                return;
            }

            Vector2 mouseDelta = mouseLook != null ? mouseLook.action.ReadValue<Vector2>() : Vector2.zero;

            Vector2 rotationFromMouse = mouseDelta * mouseSensitivity;
            Vector2 rotation = rotationFromMouse;
            yaw = Mathf.Repeat(yaw + rotation.x, 360);

            float verticalDirection = invertY ? 1f : -1f;
            pitch += rotation.y * verticalDirection;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

            transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
        }

        public void SetIsEnabled(bool value)
        {
            this.isEnabled = value;
        }

    }
}
