namespace AF
{
    using UnityEngine;

    public sealed class WeaponVisualModule : MonoBehaviour
    {
        [SerializeField] InventoryModule inventoryModule;
        [SerializeField] Transform handSocket;

        WeaponDefinition displayedWeapon;
        GameObject weaponInstance;

        void OnEnable()
        {
            inventoryModule.Changed += Refresh;
            Refresh();
        }

        void OnDisable()
        {
            inventoryModule.Changed -= Refresh;

            ClearWeapon();
        }

        void Refresh()
        {
            WeaponDefinition weapon = inventoryModule.Weapon;

            if (weapon == displayedWeapon && weaponInstance != null)
            {
                // Nothing changed
                return;
            }

            ClearWeapon();

            if (weapon == null || weapon.EquippedPrefab == null)
            {
                return;
            }

            displayedWeapon = weapon;
            weaponInstance = Instantiate(weapon.EquippedPrefab);
            AttachWeapon();
        }

        public void SetHandSocket(Transform socket)
        {
            handSocket = socket;
            AttachWeapon();
        }

        void AttachWeapon()
        {
            if (weaponInstance == null)
            {
                return;
            }

            if (handSocket == null)
            {
                // Save weapon in the root while there is no character model
                weaponInstance.transform.SetParent(transform, false);
                weaponInstance.SetActive(false);
                return;
            }

            weaponInstance.transform.SetParent(handSocket, false);
            weaponInstance.transform.SetLocalPositionAndRotation(displayedWeapon.PositionOffset, Quaternion.Euler(displayedWeapon.RotationOffset));
            weaponInstance.SetActive(true);
        }

        void ClearWeapon()
        {
            if (weaponInstance != null)
            {
                weaponInstance.SetActive(false);
                Destroy(weaponInstance);
                weaponInstance = null;
            }

            displayedWeapon = null;
        }

        public void OpenHitbox()
        {
            if (weaponInstance == null)
            {
                return;
            }

            if (displayedWeapon == null)
            {
                return;
            }

            BladeTip bladeTip = weaponInstance.GetComponentInChildren<BladeTip>();
            if (bladeTip != null)
            {
                bladeTip.Open(displayedWeapon);
            }

            Hitbox hitbox = weaponInstance.GetComponentInParent<Hitbox>();
            if (hitbox != null)
            {
                hitbox.Open(transform, displayedWeapon.Damage, displayedWeapon.Hit);
            }
        }

        public void CloseHitbox()
        {
            if (weaponInstance == null)
            {
                return;
            }

            BladeTip bladeTip = weaponInstance.GetComponentInChildren<BladeTip>();
            if (bladeTip != null)
            {
                bladeTip.Close();
            }


            Hitbox hitbox = weaponInstance.GetComponentInParent<Hitbox>();
            if (hitbox != null)
            {
                hitbox.Close();
            }
        }
    }
}
