using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace AF
{
    public sealed class MenuNavbar : IDisposable
    {
        const string IS_SELECTED = "is-selected";

        readonly Button equipmentButton;
        readonly Button systemButton;

        readonly Action<MenuController.MenuPage> onPageSelected;

        public MenuNavbar(VisualElement root, Action<MenuController.MenuPage> onPageSelected)
        {
            this.onPageSelected = onPageSelected;

            equipmentButton = root.Q<Button>("EquipmentButton");
            systemButton = root.Q<Button>("SystemButton");

            equipmentButton.clicked += OnEquipmentClicked;
            systemButton.clicked += OnSystemClicked;
        }

        public void SetSelected(MenuController.MenuPage page)
        {
            if (equipmentButton != null)
            {
                equipmentButton.EnableInClassList(IS_SELECTED, page == MenuController.MenuPage.Equipment);
            }

            if (systemButton != null)
            {
                systemButton.EnableInClassList(IS_SELECTED, page == MenuController.MenuPage.System);
            }
        }

        void OnEquipmentClicked()
        {
            onPageSelected?.Invoke(MenuController.MenuPage.Equipment);
        }

        void OnSystemClicked()
        {
            onPageSelected?.Invoke(MenuController.MenuPage.System);
        }

        public void Dispose()
        {
            if (equipmentButton != null)
            {
                equipmentButton.clicked -= OnEquipmentClicked;
            }

            if (systemButton != null)
            {
                systemButton.clicked -= OnSystemClicked;
            }
        }
    }
}
