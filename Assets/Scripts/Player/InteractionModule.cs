namespace AF
{
    using UnityEngine;
    using UnityEngine.InputSystem;

    public sealed class InteractionModule : MonoBehaviour
    {
        [Header("Dependencies")]
        [SerializeField] MenuController menuController;

        [Header("Optional")]
        [SerializeField] PushModule pushModule;

        [Header("Input")]
        [SerializeField] InputActionReference interactAction;

        [Header("Detection")]
        [SerializeField, Min(0.1f)] float interactionDistance = 2.5f;
        [SerializeField, Range(1f, 180f)] float viewAngle = 100f;
        [SerializeField, Min(0.02f)] float scanInterval = 0.1f;

        [SerializeField] LayerMask pickupLayers;

        InputAction interact;
        bool enabledActionHere;
        float nextScanTime;

        IInteractable currentTarget;

        public IInteractable CurrentTarget
        {
            get => IsAvailable(currentTarget) ? currentTarget : null;
            private set => currentTarget = value;
        }

        static bool IsAvailable(IInteractable target)
        {
            return target is MonoBehaviour behaviour && behaviour != null && behaviour.isActiveAndEnabled && target.CanInteract;
        }

        void OnEnable()
        {
            interact = interactAction.action;
            enabledActionHere = !interact.enabled;

            if (enabledActionHere)
            {
                interact.Enable();
            }

            nextScanTime = 0f;
        }

        void OnDisable()
        {
            CurrentTarget = null;

            if (interact != null && enabledActionHere)
            {
                interact.Disable();
            }

            interact = null;
            enabledActionHere = false;
        }

        void Update()
        {
            if (menuController.IsGameplayInputBlocked)
            {
                CurrentTarget = null;
                return;
            }

            if (pushModule != null && pushModule.IsGrabbing)
            {
                CurrentTarget = null;

                if (interact.WasPressedThisFrame())
                {
                    pushModule.Release();
                }

                return;
            }

            if (Time.time >= nextScanTime)
            {
                CurrentTarget = FindTarget();
                nextScanTime = Time.time + scanInterval;
            }

            if (!interact.WasPressedThisFrame())
            {
                return;
            }

            CurrentTarget = FindTarget();
            if (CurrentTarget == null)
            {
                return;
            }

            if (CurrentTarget.TryInteract(gameObject))
            {
                CurrentTarget = null;
                nextScanTime = 0f;
            }
        }

        IInteractable FindTarget()
        {
            Camera viewCamera = Camera.main;
            if (viewCamera == null)
                return null;

            Vector3 origin = transform.position;

            Collider[] nearby = Physics.OverlapSphere(
                origin,
                interactionDistance,
                pickupLayers,
                QueryTriggerInteraction.Collide
            );

            IInteractable bestTarget = null;
            float bestScore = float.MaxValue;

            foreach (Collider candidate in nearby)
            {
                IInteractable target = candidate.GetComponentInParent<IInteractable>();

                if (!IsAvailable(target))
                {
                    continue;
                }

                Vector3 point = target.InteractionPosition;
                float distance = Vector3.Distance(origin, point);
                if (distance > interactionDistance)
                {
                    continue;
                }

                Vector3 cameraDirection = point - viewCamera.transform.position;

                float angle = Vector3.Angle(
                    viewCamera.transform.forward,
                    cameraDirection
                );

                if (angle > viewAngle * .5f)
                {
                    continue;
                }

                float angleScore = angle / (viewAngle * 0.5f);
                float distanceScore = distance / interactionDistance;
                float score = angleScore * 2f + distanceScore;

                if (score >= bestScore)
                {
                    continue;
                }

                bestScore = score;
                bestTarget = target;
            }

            return bestTarget;
        }
    }
}
