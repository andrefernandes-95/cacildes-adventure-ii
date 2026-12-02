namespace AF
{
    using UnityEngine;

    public sealed class ArmorVisualModule : MonoBehaviour
    {
        [Header("Required References")]
        [SerializeField] InventoryModule inventory;
        [SerializeField] Transform modelRoot;
        [SerializeField] Transform defaultModel;
        [SerializeField] Animator animator;
        [SerializeField] HandSocket handSocket;

        ArmorDefinition displayedArmor;
        GameObject armorModel;

        void OnEnable()
        {
            inventory.Changed += Refresh;
            Refresh();
        }

        void OnDisable()
        {
            inventory.Changed -= Refresh;
            RestoreDefaultModel();
        }

        void Refresh()
        {
            ArmorDefinition armor = inventory.Armor;
            if (armor == displayedArmor)
            {
                return;
            }

            if (armor == null)
            {
                RestoreDefaultModel();
                return;
            }

            if (armor.EquippedPrefab == null)
            {
                Debug.LogWarning("Armor has no character model: " + armor.name, armor);
                RestoreDefaultModel();
                displayedArmor = armor;
                return;
            }

            GameObject nextModel = Instantiate(armor.EquippedPrefab, modelRoot);
            if (!handSocket.AttachToModel(nextModel.transform))
            {
                Debug.LogError("Armor model is missing the weapon hand bone: " + armor.name, armor);
                Destroy(nextModel);
                RestoreDefaultModel();
                displayedArmor = armor;
                return;
            }

            defaultModel.gameObject.SetActive(false);
            if (armorModel != null)
            {
                armorModel.SetActive(false);
                Destroy(armorModel);
            }

            armorModel = nextModel;
            displayedArmor = armor;
            animator.Rebind();
        }

        void RestoreDefaultModel()
        {
            defaultModel.gameObject.SetActive(true);
            handSocket.AttachToModel(defaultModel);

            if (armorModel != null)
            {
                armorModel.SetActive(false);
                Destroy(armorModel);
                armorModel = null;
                animator.Rebind();
            }

            displayedArmor = null;
        }
    }
}
