using UnityEngine;

namespace AF
{
    public sealed class PlayAudioTag : MonoBehaviour
    {
        [SerializeField] AudioData audioData;
        AudioSource audioSource;

        [Range(0f, 1f)][SerializeField] float spatialBlend = 1f;

        void Awake()
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.spatialBlend = spatialBlend;
            audioSource.playOnAwake = false;
        }

        void Start()
        {
            if (audioData != null)
            {
                audioData.Play(audioSource);
            }
        }
    }
}