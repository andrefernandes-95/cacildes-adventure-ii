namespace AF
{
    using UnityEngine;

    [RequireComponent(typeof(Rigidbody))]
    public sealed class Pushable : MonoBehaviour, IInteractable
    {

        [Header("Required References")]
        [SerializeField] Transform grabPoint;
        [SerializeField] AudioData pushAudioData;
        [SerializeField] float intervalBetweenAudio = 1f;

        public Vector3 InteractionPosition => grabPoint.transform.position + grabPoint.transform.up;

        public bool CanInteract => isActiveAndEnabled;
        public AudioData PushAudioData => pushAudioData;
        public float IntervalBetweenAudio => intervalBetweenAudio;

        Rigidbody rigidbody => GetComponent<Rigidbody>();

        public Rigidbody Rigidbody => rigidbody;

        public string GetPromptText()
        {
            return "[E] Grab";
        }

        public bool TryInteract(GameObject actor)
        {
            if (!actor.TryGetComponent(out PushModule pushModule))
            {
                return false;
            }
            if (grabPoint == null)
            {
                Debug.LogWarning("No grab point was found");
                return false;
            }

            return pushModule.TryGrab(this, grabPoint);
        }
    }
}