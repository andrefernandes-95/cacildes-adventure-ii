using UnityEngine;
using UnityEngine.InputSystem;

namespace AF
{
    public sealed class PlayerLocomotion : MonoBehaviour
    {

        [Header("Dependencies")]
        [SerializeField] CharacterControllerMotor characterControllerMotor;
        [SerializeField] Transform cameraTarget;

        [Header("Input Actions")]
        [SerializeField] InputActionReference move;
        [SerializeField] InputActionReference jump;

        bool isEnabled = true;
        public bool IsEnabled => isEnabled;

        void OnEnable()
        {
            move?.action?.Enable();
            jump?.action?.Enable();
        }

        void OnDisable()
        {
            move?.action?.Disable();
            jump?.action?.Disable();
        }

        void Update()
        {
            if (characterControllerMotor == null || cameraTarget == null)
            {
                return;
            }

            Vector2 moveInput = IsEnabled && move != null ? move.action.ReadValue<Vector2>() : Vector2.zero;
            bool jumpPressed = IsEnabled && jump != null && jump.action.WasPressedThisFrame();

            characterControllerMotor.Move(moveInput, cameraTarget.eulerAngles.y, false, jumpPressed);
        }

        public void SetIsEnabled(bool value)
        {
            this.isEnabled = value;
        }

    }
}
