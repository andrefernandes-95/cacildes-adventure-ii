namespace AF
{
    using System.Collections.Generic;
    using UnityEngine;

    public sealed class AIHitState : StateMachineBehaviour
    {
        AIBrain brain;


        public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            brain ??= animator.GetComponentInParent<AIBrain>();
            brain.ExitHitState();
        }
    }
}
