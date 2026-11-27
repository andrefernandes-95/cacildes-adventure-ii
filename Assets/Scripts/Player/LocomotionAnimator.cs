using UnityEngine;

namespace AF
{
    public sealed class LocomotionAnimator : MonoBehaviour
    {
        [Header("Dependencies")]
        [SerializeField] Animator animator;
        [SerializeField] CharacterController characterController;
        [SerializeField] CharacterControllerMotor characterControllerMotor;


        const string horizontalParameter = "Horizontal";
        const string verticalParameter = "Vertical";
        const string isGroundedParameter = "IsGrounded";
        const string verticalSpeedParameter = "VerticalSpeed";


        [Header("Settings")]
        [SerializeField, Min(0f)] float dampTime = 0.1f;

        int horizontalHash;
        int verticalHash;
        int isGroundedHash;
        int verticalSpeedHash;

        void Awake()
        {
            horizontalHash = Animator.StringToHash(horizontalParameter);
            verticalHash = Animator.StringToHash(verticalParameter);
            isGroundedHash = Animator.StringToHash(isGroundedParameter);
            verticalSpeedHash = Animator.StringToHash(verticalSpeedParameter);
        }

        void LateUpdate()
        {
            if (animator == null || characterController == null || characterControllerMotor == null)
            {
                return;
            }

            Vector3 worldVelocity = characterController.velocity;
            worldVelocity.y = 0f;

            Vector3 localVelocity = characterController.transform.InverseTransformDirection(worldVelocity);

            float horizontal = Mathf.Clamp(localVelocity.x / characterControllerMotor.RunSpeed, -1f, 1f);

            float vertical = Mathf.Clamp(localVelocity.z / characterControllerMotor.RunSpeed, -1f, 1f);

            animator.SetFloat(horizontalHash, horizontal, dampTime, Time.deltaTime);
            animator.SetFloat(verticalHash, vertical, dampTime, Time.deltaTime);

            animator.SetBool(isGroundedHash, characterControllerMotor.IsGrounded);
            animator.SetFloat(verticalSpeedHash, characterControllerMotor.VerticalSpeed);
        }
    }
}
