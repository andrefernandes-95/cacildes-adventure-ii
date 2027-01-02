namespace AF
{
    using System;
    using UnityEngine;

    public sealed class VisionModule : MonoBehaviour
    {
        [Header("Dependencies")]
        [SerializeField] HealthModule healthModule;
        [SerializeField] Transform eyes;

        [Header("Detection Settings")]
        [SerializeField] LayerMask targetLayers;
        [SerializeField] LayerMask obstacleLayers;
        [SerializeField, Min(0f)] float range = 12f;
        [SerializeField, Range(0f, 360f)] float fieldOfView = 120f;
        [SerializeField, Min(0.05f)] float scanInterval = 0.2f;

        // Events
        public event Action<HealthModule> OnVisibleTarget;
        public event Action<HealthModule> OnTargetSpotted;

        float nextScanTime;

        bool isEnabled = true;

        public HealthModule VisibleTarget
        {
            get;
            private set;
        }

        void OnEnable()
        {
            healthModule.onDeath += OnDeath;
        }

        void OnDisable()
        {
            healthModule.onDeath -= OnDeath;
            VisibleTarget = null;
        }

        void Update()
        {
            if (!isEnabled)
            {
                return;
            }

            if (Time.time < nextScanTime)
            {
                return;
            }

            nextScanTime = Time.time + scanInterval;
            Scan();
        }

        void Scan()
        {
            Collider[] candidates = Physics.OverlapSphere(eyes.position, range, targetLayers, QueryTriggerInteraction.Collide);

            float nearestDistance = float.PositiveInfinity;
            HealthModule nearestTarget = null;

            foreach (Collider candidate in candidates)
            {
                HealthModule target = candidate.GetComponentInParent<HealthModule>();

                if (target == null)
                {
                    continue;
                }

                if (target.transform.root == transform.root)
                {
                    continue;
                }

                if (target.IsDead)
                {
                    continue;
                }

                Vector3 point = candidate.bounds.center;
                Vector3 direction = point - eyes.position;
                float distance = direction.sqrMagnitude;

                if (distance > range * range || distance >= nearestDistance)
                {
                    continue;
                }

                if (Vector3.Angle(eyes.forward, direction) > fieldOfView * 0.5f)
                {
                    continue;
                }

                if (Physics.Linecast(eyes.position, point, obstacleLayers, QueryTriggerInteraction.Ignore))
                {
                    continue;
                }

                nearestDistance = distance;
                nearestTarget = target;
            }

            HealthModule previousTarget = VisibleTarget;
            VisibleTarget = nearestTarget;

            if (nearestTarget == null)
            {
                return;
            }

            if (nearestTarget != previousTarget)
            {
                OnTargetSpotted?.Invoke(nearestTarget);
            }

            OnVisibleTarget?.Invoke(nearestTarget);

        }

        void OnDeath()
        {
            isEnabled = false;
            VisibleTarget = null;
        }
    }
}
