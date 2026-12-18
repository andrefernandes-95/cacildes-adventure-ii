using UnityEngine;

namespace AF
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class CharacterControllerMotor : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField, Min(0f)] private float runSpeed = 6f;
        [SerializeField, Min(0f)] private float acceleration = 25f;
        [SerializeField, Min(0.01f)] private float rotationSmoothTime = 0.08f;

        [Header("Jump and Gravity")]
        [SerializeField, Min(0.01f)] private float jumpHeight = 1f;
        [SerializeField] float gravity = -15f;
        [SerializeField, Min(0.01f)] float terminalVelocity = 53f; // Maximum descent velocity
        [SerializeField] AudioData jumpSound;
        AudioSource audioSource;

        [Header("Attack Rotation")]
        [SerializeField, Min(0f)] float attackTurnSpeed = 180f;

        CharacterController characterController;

        Vector3 horizontalVelocity;
        float verticalVelocity;
        float rotationVelocity;

        public bool IsGrounded => characterController.isGrounded;

        public float HorizontalSpeed => horizontalVelocity.magnitude;
        public float VerticalSpeed => verticalVelocity;
        public float RunSpeed => runSpeed;

        Vector2 requestedMove;
        float requestedCameraYaw;
        bool requestedSprint;
        bool requestedJump;

        void Awake()
        {
            characterController = GetComponent<CharacterController>();
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 1f;
        }

        public void Move(Vector2 moveInput, float cameraYaw, bool sprint, bool jumpPressed)
        {
            requestedMove = moveInput;
            requestedCameraYaw = cameraYaw;
            requestedSprint = sprint;
            requestedJump |= jumpPressed;
        }

        public void ApplyFrameMovement(Vector3 animationDisplacement, bool useRootMotion)
        {
            if (characterController.enabled)
            {
                if (useRootMotion)
                {
                    horizontalVelocity = Vector3.zero;
                    animationDisplacement.y = 0f;
                    ApplyMovement(animationDisplacement, false, Time.deltaTime);
                    RotateDuringAttack(Time.deltaTime);
                }
                else
                {
                    MoveFromInput(requestedMove, requestedCameraYaw, requestedSprint, requestedJump);
                }
            }

            requestedMove = Vector2.zero;
            requestedSprint = false;
            requestedJump = false;
        }

        public void MoveFromInput(Vector2 moveInput, float cameraYaw, bool sprint, bool jumpPressed)
        {
            float deltaTime = Time.deltaTime;

            moveInput = Vector2.ClampMagnitude(moveInput, 1f);

            Vector3 inputDirection = new Vector3(moveInput.x, 0, moveInput.y);

            Vector3 worldDirection = Quaternion.Euler(0f, cameraYaw, 0f) * inputDirection;

            float targetSpeed = sprint ? runSpeed : runSpeed;
            Vector3 targetVelocity = worldDirection * targetSpeed;

            horizontalVelocity = Vector3.MoveTowards(horizontalVelocity, targetVelocity, acceleration * Time.deltaTime);

            RotateTowardsMovement(worldDirection, deltaTime);

            Vector3 horizontalDisplacement = horizontalVelocity * deltaTime;
            ApplyMovement(horizontalDisplacement, jumpPressed, deltaTime);
        }

        void RotateTowardsMovement(Vector3 worldDirection, float deltaTime)
        {
            if (worldDirection.sqrMagnitude < 0.00001f)
            {
                return;
            }

            float targetAngle = Mathf.Atan2(worldDirection.x, worldDirection.z) * Mathf.Rad2Deg;

            float angle = Mathf.SmoothDampAngle(
                transform.eulerAngles.y,
                targetAngle,
                ref rotationVelocity,
                rotationSmoothTime,
                Mathf.Infinity,
                deltaTime
            );

            transform.rotation = Quaternion.Euler(0f, angle, 0f);
        }


        void ApplyMovement(Vector3 horizontalDisplacement, bool jumpPressed, float deltaTime)
        {

            bool grounded = characterController.isGrounded;

            if (grounded && verticalVelocity < 0f)
            {
                verticalVelocity = -2f;
            }

            if (grounded && jumpPressed)
            {
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);

                jumpSound.Play(audioSource);
            }

            verticalVelocity += gravity * deltaTime;
            verticalVelocity = Mathf.Max(verticalVelocity, -terminalVelocity);

            Vector3 displacement = horizontalDisplacement;
            displacement.y = verticalVelocity * deltaTime;


            CollisionFlags collisions = characterController.Move(displacement);

            // If hit with head, stop lifting
            if ((collisions & CollisionFlags.Above) != 0 && verticalVelocity > 0f)
            {
                verticalVelocity = 0f;
            }
        }

        void RotateDuringAttack(float deltaTime)
        {
            Vector3 inputDirection = new(requestedMove.x, 0f, requestedMove.y);
            if (inputDirection.sqrMagnitude < 0.01f)
            {
                return;
            }

            Vector3 worldDirection = Quaternion.Euler(0f, requestedCameraYaw, 0f) * inputDirection;
            Quaternion targetRotation = Quaternion.LookRotation(worldDirection, Vector3.up);

            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, attackTurnSpeed * deltaTime);
        }

        public Vector3 ApplyPushMovement(Vector3 displacement)
        {
            Vector3 startPosition = transform.position;
            if (!characterController.enabled)
            {
                return Vector3.zero;
            }

            horizontalVelocity = Vector3.zero;
            displacement.y = 0f;

            ApplyMovement(displacement, false, Time.deltaTime);

            requestedMove = Vector2.zero;
            requestedSprint = false;
            requestedJump = false;

            Vector3 actualMovement = transform.position - startPosition;
            actualMovement.y = 0;
            return actualMovement;
        }

    }
}
