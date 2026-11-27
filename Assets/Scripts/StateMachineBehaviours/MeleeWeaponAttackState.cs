using UnityEngine;

namespace AF
{
    public sealed class MeleeWeaponAttackState : StateMachineBehaviour
    {
        MeleeWeaponCombatModule meleeWeaponCombatModule;
        bool comboConsumed = false;

        CharacterAnimationMotion characterAnimationMotion;

        public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            meleeWeaponCombatModule ??= animator.GetComponentInParent<MeleeWeaponCombatModule>();
            comboConsumed = false;

            characterAnimationMotion ??= animator.GetComponentInParent<CharacterAnimationMotion>();
        }

        public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            if (!comboConsumed)
            {
                comboConsumed = meleeWeaponCombatModule.AttemptCombo(stateInfo);
            }
        }

        public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            // Always disable root motion when exiting to allow movement at the beginning of the next combo
            characterAnimationMotion.SetUseRootMotion(false);
        }
    }
}
