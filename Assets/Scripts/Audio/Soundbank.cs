namespace AF
{
    using UnityEngine;

    [CreateAssetMenu(menuName = "AF/Audio/Soundbank")]
    public sealed class Soundbank : ScriptableObject
    {
        [Header("UI")]
        public AudioClip MenuOpen;
        public AudioClip MenuClose;
        public AudioClip Prompt;
        public AudioClip DialogueContinue;
        public AudioClip TutorialAlert;
        public AudioClip ButtonFocus;
        public AudioClip ButtonClick;
        [Header("Pickups")]
        public AudioClip Gold;

    }
}
