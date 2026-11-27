namespace AF
{
    using UnityEngine;

    [CreateAssetMenu(menuName = "AF/Audio/Audio Data")]
    public sealed class AudioData : ScriptableObject
    {
        [SerializeField] AudioClip[] clips;
        [SerializeField, Range(0f, 1f)] float volume = 1f;

        public void Play(AudioSource audioSource)
        {
            if (clips == null || clips.Length == 0)
            {
                return;
            }

            AudioClip clip = clips[Random.Range(0, clips.Length)];
            if (clip != null)
            {
                audioSource.PlayOneShot(clip, volume);
            }
        }
    }
}
