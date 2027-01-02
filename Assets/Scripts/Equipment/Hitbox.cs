using System;
using System.Collections.Generic;
using UnityEngine;

namespace AF
{
    [RequireComponent(typeof(Collider))]
    public sealed class Hitbox : MonoBehaviour
    {
        readonly HashSet<HealthModule> hitTargets = new();

        bool isOpen;
        float damage;
        Collider collider;
        Transform owner;
        AITag ownerTag;

        AudioSource audioSource;

        public event Action OnHitboxOpen;

        void Awake()
        {
            collider = GetComponent<Collider>();
            Close();

            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.spatialBlend = 1f;
            audioSource.playOnAwake = false;
        }

        public void Open(Transform owner, float hitboxDamage, AudioClip hitSound, AITag ownerTag = null)
        {
            if (isOpen)
            {
                return;
            }

            hitTargets.Clear();

            this.owner = owner;
            this.damage = hitboxDamage;
            this.audioSource.clip = hitSound;
            this.ownerTag = ownerTag;

            isOpen = true;
            collider.enabled = true;
            OnHitboxOpen?.Invoke();
        }

        public void Close()
        {
            isOpen = false;
            collider.enabled = false;
        }

        void OnTriggerEnter(Collider other)
        {
            TryHit(other);
        }

        void OnTriggerStay(Collider other)
        {
            TryHit(other);
        }

        void TryHit(Collider other)
        {
            if (!isOpen)
            {
                return;
            }

            HealthModule target = other.GetComponentInParent<HealthModule>();

            if (target == null || hitTargets.Contains(target))
            {
                return;
            }

            if (target.transform.root == owner.transform.root)
            {
                return;
            }

            if (target.TryGetComponent(out AITag aITag) && ownerTag != null && ownerTag.IsFriendly(aITag))
            {
                return;
            }

            if (hitTargets.Add(target))
            {
                target.TakeDamage(damage, other.ClosestPoint(transform.position), owner.GetComponentInParent<HealthModule>());
                audioSource.Play();
            }
        }
    }
}
