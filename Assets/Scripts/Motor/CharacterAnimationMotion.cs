using UnityEngine;

namespace AF
{
    public sealed class CharacterAnimationMotion : MonoBehaviour, IAnimationEventReceiver
    {
        [SerializeField] CharacterControllerMotor characterControllerMotor;
        [SerializeField] MeleeWeaponCombatModule meleeCombatModule;
        [SerializeField] WeaponVisualModule weaponVisualModule;
        [SerializeField] Animator animator;
        [SerializeField] PushModule pushModule;

        bool useRootMotion = false;

        void Awake()
        {
            animator.updateMode = AnimatorUpdateMode.Normal;
            animator.applyRootMotion = true;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        }

        void OnAnimatorMove()
        {
            if (pushModule != null && pushModule.IsGrabbing)
            {
                Vector3 blockMovement = pushModule.GetBlockDisplacement();
                characterControllerMotor.ApplyPushMovement(blockMovement);
                return;
            }

            characterControllerMotor.ApplyFrameMovement(animator.deltaPosition, useRootMotion);
        }

        public void SetUseRootMotion(bool value)
        {
            useRootMotion = value;
        }

        public void EnableRootMotion()
        {
            SetUseRootMotion(true);
        }

        public void DisableRootMotion()
        {
            SetUseRootMotion(false);
        }

        public void OpenHitbox()
        {
            weaponVisualModule.OpenHitbox();
        }

        public void CloseHitbox()
        {
            weaponVisualModule.CloseHitbox();
        }
    }
}
