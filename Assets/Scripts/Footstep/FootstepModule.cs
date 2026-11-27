namespace AF
{
    using UnityEngine;

    public sealed class FootstepModule : MonoBehaviour
    {
        [SerializeField] string leftFootBoneName;
        [SerializeField] string rightFootBoneName;
        Transform leftFoot;
        Transform rightFoot;
        [SerializeField] LayerMask ground;
        [SerializeField] AudioSource audioSource;
        [SerializeField] AudioData defaultSound;

        bool leftPlanted = true;
        bool rightPlanted = true;



        void Awake()
        {
            AddAudioSource();
            FindFeet();
        }

        void AddAudioSource()
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.spatialBlend = 1f;
            audioSource.playOnAwake = false;
        }

        void FindFeet()
        {
            leftFoot = Utils.FindChildRecursive(transform, leftFootBoneName);
            rightFoot = Utils.FindChildRecursive(transform, rightFootBoneName);
        }

        void LateUpdate()
        {
            CheckFoot(leftFoot, ref leftPlanted);
            CheckFoot(rightFoot, ref rightPlanted);
        }

        void CheckFoot(Transform foot, ref bool planted)
        {
            Vector3 origin = foot.position + Vector3.up * 0.15f;
            float distance = planted ? 0.27f : 0.20f;

            bool touching = Physics.Raycast(origin, Vector3.down, distance, ground, QueryTriggerInteraction.Ignore);

            if (touching && !planted)
            {
                defaultSound.Play(audioSource);
            }

            planted = touching;
        }
    }
}
