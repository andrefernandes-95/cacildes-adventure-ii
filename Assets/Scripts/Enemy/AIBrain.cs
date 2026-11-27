using UnityEngine;

namespace AF
{
    public sealed class AIBrain : MonoBehaviour
    {
        [Header("Dependencies")]
        [SerializeField] Animator animator;
        [SerializeField] HealthModule healthModule;
        [SerializeField] VisionModule visionModule;
        [SerializeField] NavMeshMotor navMeshMotor;
        [SerializeField] Hitbox hitbox;
        [SerializeField] AITag aITag;

        [Header("Settings")]
        [SerializeField, Min(0.1f)] float pursuitRadius = 15f;
        [SerializeField, Min(0.1f)] float attackRange = 1.8f;

        [Header("Stagger")]
        [SerializeField, Min(0.1f)] float staggerCooldown = 2f;
        float nextStaggerTime;

        [Header("Animation Parameters")]
        [SerializeField] string HasTargetParam = "HasTarget";
        int HasTargetParamHash;
        [SerializeField] string CanAttackParam = "CanAttack";
        int CanAttackParamHash;
        [SerializeField] string HitRequestedParam = "HitRequested";
        int HitRequestedParamHash;
        [SerializeField] string DeadParam = "Dead";
        int DeadParamHash;


        public HealthModule Target
        {
            get;
            private set;
        }

        public Vector3 Home
        {
            get;
            private set;
        }

        public NavMeshMotor Motor => navMeshMotor;

        float hitboxDamage;

        public bool HasTarget =>
            healthModule.IsDead == false
            && Target != null &&
            Target.IsDead == false
            && (Target.transform.position - Home).sqrMagnitude <= pursuitRadius * pursuitRadius;

        public bool IsTargetInRange => HasTarget && (Target.transform.position - transform.position).sqrMagnitude <= attackRange * attackRange;

        public bool CanAttack => IsTargetInRange && visionModule.VisibleTarget == Target;

        void Awake()
        {
            Home = transform.position;

            HasTargetParamHash = Animator.StringToHash(HasTargetParam);
            DeadParamHash = Animator.StringToHash(DeadParam);
            CanAttackParamHash = Animator.StringToHash(CanAttackParam);
            HitRequestedParamHash = Animator.StringToHash(HitRequestedParam);
        }

        void OnEnable()
        {
            visionModule.OnVisibleTarget += SetTarget;
            healthModule.onDamagedBy += SetTarget;
            healthModule.onHit += OnHit;
            healthModule.onDeath += OnDeath;
        }

        void OnDisable()
        {
            visionModule.OnVisibleTarget -= SetTarget;
            healthModule.onDamagedBy -= SetTarget;
            healthModule.onHit -= OnHit;
            healthModule.onDeath -= OnDeath;
            EndAttack();
        }

        void Update()
        {
            if (!HasTarget)
            {
                Target = null;
            }

            animator.SetBool(HasTargetParamHash, Target != null);
            animator.SetBool(CanAttackParamHash, CanAttack);
        }

        void SetTarget(HealthModule target)
        {
            if (target.TryGetComponent(out AITag targetTag) && targetTag.IsFriendly(aITag))
            {
                return;
            }

            Target = target;
        }

        void OnHit(Vector3 hitPosition)
        {
            if (healthModule.IsDead)
            {
                return;
            }

            if (IsHit())
            {
                return;
            }

            if (Time.time < nextStaggerTime)
            {
                return;
            }

            EndAttack();
            animator.SetBool(HitRequestedParamHash, true);
        }

        void OnDeath()
        {
            EndAttack();
            animator.SetBool(DeadParamHash, true);
        }

        public void EndAttack()
        {
            hitboxDamage = 0f;
            CloseHitbox();
        }

        public void OpenHitbox()
        {
            if (hitboxDamage > 0 && !healthModule.IsDead && !animator.GetBool(HitRequestedParamHash))
            {
                hitbox.Open(transform, hitboxDamage, null, aITag);
            }
        }

        public void CloseHitbox()
        {
            hitbox.Close();
        }

        public bool IsHit() => animator.GetBool(HitRequestedParamHash);

        public void SetHitboxDamage(float damage)
        {
            this.hitboxDamage = damage;
        }

        public void ExitHitState()
        {
            animator.SetBool(HitRequestedParamHash, false);
            nextStaggerTime = Time.time + staggerCooldown;
        }
    }
}
