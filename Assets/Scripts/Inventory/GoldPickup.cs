using UnityEngine;

namespace AF
{
    public sealed class GoldPickup : MonoBehaviour
    {
        [SerializeField, Min(1)] int amount = 10;

        bool collected;

        [SerializeField] float delayToPickup = 0f;

        float timePickupIsAllowed;

        void OnEnable()
        {
            timePickupIsAllowed = Time.time + delayToPickup;
        }

        void OnTriggerEnter(Collider other)
        {
            if (Time.time < timePickupIsAllowed)
            {
                return;
            }

            if (collected)
            {
                return;
            }

            GoldWallet goldWallet = other.GetComponentInParent<GoldWallet>();
            if (goldWallet == null)
            {
                return;
            }

            collected = true;
            goldWallet.Add(amount);
            Destroy(gameObject);
        }

        public void Initialize(int value)
        {
            amount = value;
        }

        void OnTriggerStay(Collider other)
        {
            OnTriggerEnter(other);
        }
    }
}
