namespace AF
{
    using UnityEngine;

    [CreateAssetMenu(fileName = "New Weapon", menuName = "AF/Items/Weapon")]
    public sealed class WeaponDefinition : ItemDefinition
    {
        [Header("Weapon")]
        [SerializeField] bool isRange = false;
        [SerializeField] bool useTwoHands = false;
        [SerializeField, Min(0)] float damage = 10f;

        [Header("Visual")]
        [SerializeField] GameObject equippedPrefab;
        [SerializeField] Vector3 positionOffset;
        [SerializeField] Vector3 rotationOffset;

        [Header("Animations")]
        [SerializeField] string[] attackAnimations;

        [Header("VFX")]
        [SerializeField] GameObject trailEffect;

        [Header("SFX")]
        [SerializeField] AudioClip swing;
        [SerializeField] AudioClip hit;

        public bool IsRange => isRange;
        public bool UseTwoHands => useTwoHands;
        public float Damage => damage;
        public GameObject EquippedPrefab => equippedPrefab;
        public Vector3 PositionOffset => positionOffset;
        public Vector3 RotationOffset => rotationOffset;
        public string[] AttackAnimations => attackAnimations;
        public GameObject TrailEffect => trailEffect;
        public AudioClip Swing => swing;
        public AudioClip Hit => hit;

    }
}
