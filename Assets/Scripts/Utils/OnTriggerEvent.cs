using System.Linq;
using UnityEngine;
using UnityEngine.Events;

namespace AF
{
    public sealed class OnTriggerEvent : MonoBehaviour
    {
        public UnityEvent OnEnter;
        public UnityEvent OnStay;
        public UnityEvent OnExit;

        public string[] tags = { "Player" };

        void OnTriggerEnter(Collider other)
        {
            if (tags.Contains(other.gameObject.tag))
            {
                OnEnter?.Invoke();
            }
        }
        void OnTriggerStay(Collider other)
        {
            if (tags.Contains(other.gameObject.tag))
            {
                OnStay?.Invoke();
            }
        }
        void OnTriggerExit(Collider other)
        {
            if (tags.Contains(other.gameObject.tag))
            {
                OnExit?.Invoke();
            }
        }
    }
}