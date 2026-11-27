using UnityEngine;

namespace AF
{
    public sealed class HumanoidLocomotionState : StateMachineBehaviour
    {
        MeleeWeaponCombatModule meleeCombatModule;
        CharacterAnimationMotion characterAnimationMotion;

        public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            meleeCombatModule ??= animator.GetComponentInParent<MeleeWeaponCombatModule>();
            meleeCombatModule?.FinishAttack();

            characterAnimationMotion ??= animator.GetComponentInParent<CharacterAnimationMotion>();
            characterAnimationMotion.SetUseRootMotion(false);
        }
    }
}
