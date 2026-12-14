using UnityEngine;

namespace AF
{
    public sealed class SceneMusicPlayer : MonoBehaviour
    {
        [System.Serializable]
        public class Track
        {
            public AudioClip clip;

            [Range(0f, 1f)] public float volume = 0.5f;
        }

        [Header("Playlist")]
        [SerializeField] Track[] tracks;
        [SerializeField] float intervalBetweenTracksInSeconds = 10;

        AudioSource audioSource;
        int currentTrack;
        bool playlistReady;
        bool nextTrackScheduled;
        float timeForNextTrack;
        bool isPaused;

        void Awake()
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.loop = false;
            audioSource.spatialBlend = 0f;
        }

        void Start()
        {
            if (tracks == null || tracks.Length == 0)
            {
                Debug.LogWarning("The music playlist is empty", this);
                return;
            }

            foreach (var track in tracks)
            {
                if (track.clip == null)
                {
                    Debug.LogWarning("The music playlist has a missing track", this);
                    return;
                }
            }

            playlistReady = true;
            PlayCurrentTrack();
        }

        void Update()
        {
            if (!playlistReady)
            {
                return;
            }

            if (AudioListener.pause)
            {
                return;
            }

            if (audioSource.isPlaying)
            {
                return;
            }

            if (isPaused)
            {
                return;
            }

            if (!nextTrackScheduled)
            {
                nextTrackScheduled = true;
                timeForNextTrack = Time.time + intervalBetweenTracksInSeconds;
            }

            if (Time.time >= timeForNextTrack)
            {
                PlayNextTrack();
                nextTrackScheduled = false;
            }
        }

        void PlayNextTrack()
        {
            currentTrack++;

            if (currentTrack >= tracks.Length)
            {
                currentTrack = 0;
            }

            PlayCurrentTrack();
        }

        void PlayCurrentTrack()
        {
            audioSource.clip = tracks[currentTrack].clip;
            audioSource.volume = tracks[currentTrack].volume;
            audioSource.Play();
        }

        public void Pause()
        {
            if (isPaused)
            {
                return;
            }

            isPaused = true;
            audioSource.Pause();
        }

        public void Resume()
        {
            if (!isPaused)
            {
                return;
            }

            isPaused = false;
            audioSource.UnPause();
        }

    }
}