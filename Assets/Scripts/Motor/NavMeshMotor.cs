using UnityEngine;
using UnityEngine.AI;

namespace AF
{
    public sealed class NavMeshMotor : MonoBehaviour
    {
        [SerializeField, Min(0.05f)] float repathInterval = 0.2f;
        [SerializeField] NavMeshAgent agent;

        [SerializeField, Min(0.1f)] float walkSpeed = 1.5f;
        [SerializeField, Min(0.1f)] float runSpeed = 3.5f;

        float nextRepathTime;

        bool IsReady => agent != null && agent.isActiveAndEnabled && agent.isOnNavMesh;

        public float Speed => IsReady ? agent.velocity.magnitude : 0f;

        public void MoveTo(Vector3 destination, bool run = false)
        {
            if (!IsReady || Time.time < nextRepathTime)
            {
                return;
            }

            agent.speed = run ? runSpeed : walkSpeed;

            nextRepathTime = Time.time + repathInterval;

            if (agent.SetDestination(destination))
            {
                agent.isStopped = false;
            }
        }

        public void Stop()
        {
            if (IsReady)
            {
                agent.isStopped = true;
            }

            nextRepathTime = 0f;
        }

        public float LocomotionBlend
        {
            get
            {
                float speed = Speed;
                if (speed <= walkSpeed)
                {
                    return 0.5f * Mathf.InverseLerp(0f, walkSpeed, speed);
                }

                return 0.5f + 0.5f * Mathf.InverseLerp(walkSpeed, runSpeed, speed);
            }
        }

        public void FaceTowards(Vector3 position)
        {
            if (!IsReady)
            {
                return;
            }

            Vector3 direction = position - transform.position;
            direction.y = 0;
            if (direction.sqrMagnitude < 0.001f)
            {
                return;
            }

            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(direction), agent.angularSpeed * Time.deltaTime);
        }

        public bool HasDirectPathTo(Vector3 destination)
        {
            return IsReady && !agent.Raycast(destination, out _);
        }
    }
}
