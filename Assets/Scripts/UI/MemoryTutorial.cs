namespace AF
{
    using UnityEngine;

    [RequireComponent(typeof(TutorialMessageSequence))]
    public sealed class MemoryTutorial : MonoBehaviour
    {
        [Header("Required References")]
        [SerializeField] CharacterControllerMotor playerMotor;
        [SerializeField] MeleeWeaponCombatModule playerCombat;
        [SerializeField] InventoryModule playerInventory;
        [SerializeField] WeaponDefinition startingWeapon;

        [Header("Optional References")]
        [Tooltip("Assign Maerimond's health when the boss is added to the scene.")]
        [SerializeField] HealthModule maerimond;

        TutorialMessageSequence messages;
        bool bossDefeated;

        void Awake()
        {
            messages = GetComponent<TutorialMessageSequence>();
        }

        void OnEnable()
        {
            if (playerMotor != null)
            {
                playerMotor.MovedByInput += OnMoved;
            }

            if (playerCombat != null)
            {
                playerCombat.AttackStarted += OnAttack;
            }

            if (maerimond != null)
            {
                maerimond.onDeath += OnBossDefeated;
            }

            messages.MessageChanged += OnMessageChanged;
        }

        void Start()
        {
            if (playerMotor == null || playerCombat == null)
            {
                Debug.LogError("Tutorial requires the player's motor and combat components.", this);
            }

            if (maerimond == null)
            {
                Debug.LogWarning("Assign Maerimond's HealthModule to complete the final tutorial message.", this);
            }

            if (playerInventory == null || startingWeapon == null)
            {
                return;
            }

            if (playerInventory.Weapon != null)
            {
                return;
            }

            if (!playerInventory.HasItem(startingWeapon))
            {
                playerInventory.AddItem(startingWeapon);
            }

            playerInventory.EquipWeapon(startingWeapon);
        }

        void OnDisable()
        {
            if (playerMotor != null)
            {
                playerMotor.MovedByInput -= OnMoved;
            }

            if (playerCombat != null)
            {
                playerCombat.AttackStarted -= OnAttack;
            }

            if (maerimond != null)
            {
                maerimond.onDeath -= OnBossDefeated;
            }

            messages.MessageChanged -= OnMessageChanged;
        }

        void OnMoved()
        {
            if (messages.CurrentIndex == 0)
            {
                messages.CompleteCurrentMessage();
            }
        }

        void OnAttack()
        {
            if (messages.CurrentIndex == 1)
            {
                messages.CompleteCurrentMessage();
            }
        }

        void OnBossDefeated()
        {
            bossDefeated = true;
            CompleteBossMessage();
        }

        void OnMessageChanged(int index)
        {
            CompleteBossMessage();
        }

        void CompleteBossMessage()
        {
            if (bossDefeated && messages.CurrentIndex == 2)
            {
                messages.CompleteCurrentMessage();
            }
        }
    }
}
