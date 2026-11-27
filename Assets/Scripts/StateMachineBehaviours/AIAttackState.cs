namespace AF
{
    using System.Collections.Generic;
    using UnityEngine;

    public sealed class AIAttackState : StateMachineBehaviour
    {
        [SerializeField, Min(0f)] float damage = 15f;

        AIBrain brain;

        public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            brain ??= animator.GetComponentInParent<AIBrain>();
            brain.SetHitboxDamage(damage);
        }

        public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            brain.EndAttack();
        }
    }
}
