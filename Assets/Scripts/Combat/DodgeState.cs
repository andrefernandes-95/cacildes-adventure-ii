using UnityEngine;

namespace AF
{
    public sealed class DodgeState : StateMachineBehaviour
    {
        public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            if (stateInfo.normalizedTime >= 0.5f)
            {
                EndDodge(animator);
            }
        }
        public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            EndDodge(animator);
        }

        void EndDodge(Animator animator)
        {
            DodgeModule dodgeModule = animator.GetComponentInParent<DodgeModule>();
            if (dodgeModule != null)
            {
                dodgeModule.FinishDodge();
            }
        }
    }
}