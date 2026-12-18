using UnityEngine;

namespace AF
{
    public sealed class PushModule : MonoBehaviour
    {
        [Header("Dependencies")]
        [SerializeField] PlayerLocomotion playerLocomotion;
        [SerializeField] Animator animator;

        [Header("Grab")]
        [SerializeField, Min(0f)] float grabDistance = 0.5f;

        [Header("Movement")]
        [SerializeField, Min(0f)] float moveSpeed = 2f;
        Vector3 previousBlockPosition;

        Pushable currentPushable;
        Transform currentGrabPoint;
        bool locomotionWasEnabled;

        Vector2 moveInput;

        AudioSource audioSource;
        float nextTimeToPlayAudio;

        public bool IsGrabbing
        {
            get
            {
                return currentPushable != null;
            }
        }

        void Awake()
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 1f;
        }

        public bool TryGrab(Pushable pushable, Transform grabPoint)
        {
            if (IsGrabbing)
            {
                return false;
            }

            float distance = Vector3.Distance(transform.position, grabPoint.position);
            if (distance > grabDistance)
            {
                return false;
            }

            currentPushable = pushable;
            currentGrabPoint = grabPoint;
            previousBlockPosition = currentPushable.transform.position;

            locomotionWasEnabled = playerLocomotion.IsEnabled;
            playerLocomotion.SetIsEnabled(false);

            CharacterController cc = GetComponent<CharacterController>();
            Vector3 displacement = currentGrabPoint.position - transform.position;
            displacement.y = 0f;
            cc.Move(displacement);

            transform.rotation = currentGrabPoint.transform.rotation;

            Rigidbody body = currentPushable.Rigidbody;
            body.isKinematic = false;

            animator.SetBool("IsGrabbing", true);

            PlayMovingAudio();
            return true;
        }

        void FixedUpdate()
        {
            if (!IsGrabbing)
            {
                return;
            }

            Vector3 worldDirection = transform.right * moveInput.x + transform.forward * moveInput.y;
            worldDirection.y = 0f;
            worldDirection = Vector3.ClampMagnitude(worldDirection, 1f);

            Rigidbody body = currentPushable.Rigidbody;
            Vector3 velocity = worldDirection * moveSpeed;

            velocity.y = body.linearVelocity.y;
            body.linearVelocity = velocity;

            TickMovingAudio();

            float distance = Vector3.Distance(
                transform.position,
                currentGrabPoint.position
            );

            if (distance > grabDistance)
            {
                Release();
            }
        }

        void TickMovingAudio()
        {
            if (currentPushable == null)
            {
                return;
            }

            if (Time.time > nextTimeToPlayAudio)
            {
                PlayMovingAudio();

                nextTimeToPlayAudio = Time.time + currentPushable.IntervalBetweenAudio;
            }
        }

        void PlayMovingAudio()
        {
            if (moveInput.x != 0 || moveInput.y != 0)
            {
                currentPushable.PushAudioData.Play(audioSource);
            }
        }

        public Vector3 GetBlockDisplacement()
        {
            if (!IsGrabbing)
            {
                return Vector3.zero;
            }

            Vector3 currentPosition = currentPushable.transform.position;
            Vector3 displacement = currentPosition - previousBlockPosition;

            previousBlockPosition = currentPosition;

            displacement.y = 0f;
            return displacement;
        }

        public void Release()
        {
            if (!IsGrabbing)
            {
                return;
            }

            Rigidbody body = currentPushable.Rigidbody;
            body.linearVelocity = new Vector3(0f, body.linearVelocity.y, 0f);
            body.isKinematic = true;

            currentPushable = null;
            currentGrabPoint = null;
            moveInput = Vector2.zero;

            animator.SetBool("IsGrabbing", false);
            playerLocomotion.SetIsEnabled(locomotionWasEnabled);
        }

        public void SetMoveInput(Vector2 input)
        {
            moveInput = Vector2.ClampMagnitude(input, 1f);
        }

        void OnDisable()
        {
            Release();
        }

    }
}
