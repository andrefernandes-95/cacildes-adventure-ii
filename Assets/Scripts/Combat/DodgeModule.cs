using UnityEngine;
using UnityEngine.InputSystem;

namespace AF
{
    public sealed class DodgeModule : MonoBehaviour
    {
        [SerializeField] Animator animator;
        [SerializeField] CharacterControllerMotor motor;
        [SerializeField] CharacterAnimationMotion characterAnimationMotion;
        [SerializeField] MeleeWeaponCombatModule meleeWeaponCombatModule;

        [Header("Sounds")]
        [SerializeField] AudioData dodgeAudio;

        [Header("Animation")]
        [SerializeField] string dodgeState = "Base Layer.Dodge";
        [SerializeField, Min(0f)] float blendDuration = 0.1f;

        AudioSource audioSource;

        void Awake()
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.spatialBlend = 1f;
        }

        public bool IsDodging
        {
            get;
            private set;
        }

        public bool TryDodge(Vector2 moveInput, float cameraYaw)
        {
            if (IsDodging)
            {
                return false;
            }

            if (!motor.IsGrounded)
            {
                return false;
            }

            if (meleeWeaponCombatModule.IsAttacking)
            {
                return false;
            }

            int stateHash = Animator.StringToHash(dodgeState);
            if (!animator.HasState(0, stateHash))
            {
                return false;
            }

            Vector3 direction = GetDirection(moveInput, cameraYaw);

            transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
            IsDodging = true;
            characterAnimationMotion.SetUseRootMotion(true);

            animator.CrossFadeInFixedTime(stateHash, blendDuration, 0, 0f);
            dodgeAudio.Play(audioSource);
            return true;
        }

        Vector3 GetDirection(Vector2 moveInput, float cameraYaw)
        {
            Vector3 direction = new Vector3(moveInput.x, 0f, moveInput.y);
            if (direction.magnitude < 0.001f)
            {
                return transform.forward;
            }

            direction = Quaternion.Euler(0f, cameraYaw, 0f) * direction.normalized;
            return direction;
        }

        public void FinishDodge()
        {
            if (!IsDodging)
            {
                return;
            }

            IsDodging = false;
            characterAnimationMotion.SetUseRootMotion(false);
        }

        void OnDisable()
        {
            FinishDodge();
        }
    }
}