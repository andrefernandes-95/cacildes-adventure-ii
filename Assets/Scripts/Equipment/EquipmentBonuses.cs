namespace AF
{
    using UnityEngine;

    [RequireComponent(typeof(InventoryModule), typeof(HealthModule))]
    public sealed class EquipmentBonuses : MonoBehaviour
    {
        InventoryModule inventory;
        HealthModule health;

        void Awake()
        {
            inventory = GetComponent<InventoryModule>();
            health = GetComponent<HealthModule>();
        }

        void OnEnable()
        {
            inventory.Changed += Refresh;
            Refresh();
        }

        void OnDisable()
        {
            inventory.Changed -= Refresh;
            health.SetEquipmentBonuses(0f, 0f);
        }

        void Refresh()
        {
            float defense = 0f;
            if (inventory.Armor != null)
            {
                defense = inventory.Armor.Defense;
            }

            float healthBonus = 0f;
            if (inventory.Accessory1 != null)
            {
                healthBonus += inventory.Accessory1.BonusMaxHealth;
            }

            if (inventory.Accessory2 != null)
            {
                healthBonus += inventory.Accessory2.BonusMaxHealth;
            }

            health.SetEquipmentBonuses(healthBonus, defense);
        }
    }
}
