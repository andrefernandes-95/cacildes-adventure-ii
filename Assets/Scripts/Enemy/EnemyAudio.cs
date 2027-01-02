using UnityEngine;

namespace AF
{
    [RequireComponent(typeof(HealthModule), typeof(VisionModule))]
    public sealed class EnemyAudio : MonoBehaviour
    {
        [Header("Optional References")]
        [SerializeField] AudioClip idle;
        [SerializeField] AudioClip spotted;
        [SerializeField] AudioClip hit;
        [SerializeField] AudioClip death;
        [SerializeField] AudioClip attack;
        [SerializeField] AudioClip footstep;

        HealthModule healthModule;
        VisionModule visionModule;

        AudioSource healthAudioSource;
        AudioSource visionAudioSource;
        AudioSource attackAudioSource;
        AudioSource footstepAudioSource;
        AudioSource idleAudioSource;

        [SerializeField] Hitbox[] hitboxes;

        void Awake()
        {
            healthModule = GetComponent<HealthModule>();
            visionModule = GetComponent<VisionModule>();

            CreateAudioSource(out healthAudioSource);
            CreateAudioSource(out visionAudioSource);
            CreateAudioSource(out attackAudioSource);
            CreateAudioSource(out footstepAudioSource);
            CreateAudioSource(out idleAudioSource);
        }

        void CreateAudioSource(out AudioSource audioSource)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 1f;
        }

        void OnEnable()
        {
            visionModule.OnTargetSpotted += OnTargetSpotted;
            healthModule.onHit += OnHit;
            healthModule.onDeath += OnDeath;

            foreach (Hitbox hitbox in hitboxes)
            {
                hitbox.OnHitboxOpen += PlayAttack;
            }
        }

        void OnDisable()
        {
            visionModule.OnTargetSpotted -= OnTargetSpotted;
            healthModule.onHit -= OnHit;
            healthModule.onDeath -= OnDeath;

            foreach (Hitbox hitbox in hitboxes)
            {
                hitbox.OnHitboxOpen -= PlayAttack;
            }
        }

        void OnTargetSpotted(HealthModule target)
        {
            if (target.CompareTag("Player"))
            {
                visionAudioSource.PlayOneShot(spotted);
            }
        }

        void OnHit(Vector3 hitPosition)
        {
            healthAudioSource.PlayOneShot(spotted);
        }

        void OnDeath()
        {
            healthAudioSource.PlayOneShot(death);
        }

        public void PlayAttack()
        {
            if (healthModule.IsDead)
            {
                return;
            }

            attackAudioSource.PlayOneShot(attack);
        }

        public void PlayFootstep()
        {
            if (healthModule.IsDead)
            {
                return;
            }

            footstepAudioSource.PlayOneShot(footstep);
        }

        public void PlayIdle()
        {
            if (healthModule.IsDead)
            {
                return;
            }

            idleAudioSource.PlayOneShot(idle);
        }
    }
}