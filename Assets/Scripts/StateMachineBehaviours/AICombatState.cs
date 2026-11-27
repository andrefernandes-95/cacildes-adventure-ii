namespace AF
{
    using System.Collections.Generic;
    using UnityEngine;

    public sealed class AICombatState : StateMachineBehaviour
    {

        [Header("Animations")]
        [SerializeField] string[] attackAnimations;
        List<int> attackHashes = new();
        bool hasCollected = false;

        [SerializeField] float attackBlendTime = 0.1f;

        AIBrain brain;

        public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            CollectHashes();

            brain ??= animator.GetComponentInParent<AIBrain>();

            if (!brain.CanAttack || brain.IsHit())
            {
                return;
            }

            Vector3 direction = brain.Target.transform.position - brain.transform.position;
            direction.y = 0;

            /*
            if (direction.sqrMagnitude > 0.0001f)
            {
                brain.transform.rotation = Quaternion.LookRotation(direction);
            }*/

            int attack = attackHashes[Random.Range(0, attackHashes.Count)];
            animator.CrossFadeInFixedTime(attack, attackBlendTime, layerIndex, 0f);
        }

        void CollectHashes()
        {
            if (hasCollected)
            {
                return;
            }
            hasCollected = true;

            foreach (string attackAnimation in attackAnimations)
            {
                attackHashes.Add(Animator.StringToHash(attackAnimation));
            }
        }

    }
}
