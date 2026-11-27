namespace AF
{
    using UnityEngine;

    public sealed class AIMoveState : StateMachineBehaviour
    {
        [SerializeField] bool chaseTarget;
        [SerializeField, Min(0.1f)] float arrivalDistance = 0.5f;

        static readonly int Speed = Animator.StringToHash("Speed");
        static readonly int AtHome = Animator.StringToHash("AtHome");

        AIBrain brain;

        public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            brain = animator.GetComponentInParent<AIBrain>();

            if (!chaseTarget)
            {
                animator.SetBool(AtHome, false);
            }
        }

        public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            if (chaseTarget && !brain.HasTarget)
            {
                brain.Motor.Stop();
                return;
            }

            Vector3 destination = chaseTarget ? brain.Target.transform.position : brain.Home;
            Vector3 offset = destination - brain.transform.position;
            offset.y = 0f;


            bool arrived = chaseTarget ? brain.IsTargetInRange && brain.Motor.HasDirectPathTo(destination) : offset.sqrMagnitude <= arrivalDistance * arrivalDistance;

            if (arrived)
            {
                brain.Motor.Stop();

                if (chaseTarget)
                {
                    brain.Motor.FaceTowards(destination);
                }
                else
                {
                    animator.SetBool(AtHome, true);
                }
            }
            else
            {
                brain.Motor.MoveTo(destination, run: chaseTarget);
            }

            animator.SetFloat(Speed, brain.Motor.LocomotionBlend, 0.1f, Time.deltaTime);
        }

        public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            brain.Motor.Stop();
            animator.SetFloat(Speed, 0f);
        }
    }
}
