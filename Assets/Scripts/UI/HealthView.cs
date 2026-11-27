using UnityEngine;
using UnityEngine.UIElements;

namespace AF
{
    public sealed class HealthView : MonoBehaviour
    {
        [SerializeField] PanelRenderer panelRenderer;
        [SerializeField] HealthModule healthModule;

        [Header("Settings")]
        [SerializeField, Min(0f)] float damageHold = 0.2f;
        [SerializeField, Min(0.01f)] float damageSlideSpeed = 0.8f;

        VisualElement damageFill;
        float healthFraction;
        float damagefraction;
        float holdUntil;
        VisualElement fill;


        void OnEnable()
        {
            healthModule.onChange += Refresh;
            panelRenderer.RegisterUIReloadCallback(OnUIReload);
        }
        void OnDisable()
        {
            panelRenderer.UnregisterUIReloadCallback(OnUIReload);
            healthModule.onChange -= Refresh;
            fill = null;
            damageFill = null;
        }

        void OnUIReload(PanelRenderer renderer, VisualElement root, int version)
        {
            VisualElement bar = root.Q<VisualElement>("HealthBar");

            fill = bar?.Q<VisualElement>("Fill");
            damageFill = bar?.Q<VisualElement>("DamageFill");

            healthFraction = ReadHealthFraction();
            SetDamageFill(healthFraction);

            Refresh();
        }

        float ReadHealthFraction()
        {
            return Mathf.Clamp01(healthModule.Current / healthModule.MaxHealth);
        }

        void Refresh()
        {
            if (fill == null)
            {
                return;
            }

            float next = ReadHealthFraction();

            if (next < healthFraction)
            {
                holdUntil = Time.unscaledTime + damageHold;
            }
            else if (next > healthFraction)
            {
                SetDamageFill(next);
            }

            healthFraction = next;

            fill.style.width = Length.Percent(healthFraction * 100f);
            fill.style.display = healthFraction > 0 ? DisplayStyle.Flex : DisplayStyle.None;
        }

        void LateUpdate()
        {
            if (damageFill == null || damagefraction <= healthFraction || Time.unscaledTime < holdUntil)
            {
                return;
            }

            SetDamageFill(Mathf.MoveTowards(damagefraction, healthFraction, damageSlideSpeed * Time.unscaledDeltaTime));
        }

        void SetDamageFill(float fraction)
        {
            damagefraction = fraction;

            if (damageFill != null)
            {
                damageFill.style.width = Length.Percent(fraction * 100f);
            }
        }
    }
}
