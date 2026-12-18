using UnityEngine;
using UnityEngine.InputSystem;

namespace AF
{
    public sealed class PlayerLocomotion : MonoBehaviour
    {

        [Header("Dependencies")]
        [SerializeField] CharacterControllerMotor characterControllerMotor;
        [SerializeField] DodgeModule dodgeModule;
        [SerializeField] Transform cameraTarget;
        [SerializeField] PushModule pushModule;

        [Header("Input Actions")]
        [SerializeField] InputActionReference move;
        [SerializeField] InputActionReference jump;
        [SerializeField] InputActionReference dodge;

        bool isEnabled = true;
        public bool IsEnabled => isEnabled;

        void OnEnable()
        {
            move?.action?.Enable();
            jump?.action?.Enable();
            dodge?.action?.Enable();
        }

        void OnDisable()
        {
            move?.action?.Disable();
            jump?.action?.Disable();
            dodge?.action?.Disable();
        }

        void Update()
        {
            if (characterControllerMotor == null || cameraTarget == null)
            {
                return;
            }

            Vector2 moveInput = Vector2.zero;

            if (move != null)
            {
                moveInput = move.action.ReadValue<Vector2>();
            }

            if (pushModule != null && pushModule.IsGrabbing)
            {
                pushModule.SetMoveInput(moveInput);
                characterControllerMotor.Move(Vector2.zero, cameraTarget.eulerAngles.y, false, false);
                return;
            }

            if (!IsEnabled)
            {
                moveInput = Vector2.zero;
            }

            bool jumpPressed = IsEnabled && jump != null && jump.action.WasPressedThisFrame();
            bool dodgePressed = IsEnabled && dodge != null && dodge.action.WasPressedThisFrame();

            characterControllerMotor.Move(moveInput, cameraTarget.eulerAngles.y, false, jumpPressed);

            if (dodgePressed)
            {
                dodgeModule.TryDodge(moveInput, cameraTarget.eulerAngles.y);
            }
        }

        public void SetIsEnabled(bool value)
        {
            this.isEnabled = value;
        }

    }
}
