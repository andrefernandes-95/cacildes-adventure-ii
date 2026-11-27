using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

namespace AF
{
    public sealed class ScreenFader : MonoBehaviour
    {
        [SerializeField] PanelRenderer panelRenderer;
        [SerializeField, Min(0f)] float duration = 0.35f;
        [SerializeField] bool revealOnStart;

        VisualElement overlay;
        float opacity;

        void Awake()
        {
            opacity = revealOnStart ? 1f : 0f;
        }

        void OnEnable()
        {
            panelRenderer.RegisterUIReloadCallback(OnUIReload);
        }

        void OnDisable()
        {
            panelRenderer.UnregisterUIReloadCallback(OnUIReload);
            overlay = null;
        }

        IEnumerator Start()
        {
            if (revealOnStart)
            {
                yield return FadeFromBlack();
            }
        }

        void OnUIReload(PanelRenderer renderer, VisualElement root, int version)
        {
            root.pickingMode = PickingMode.Ignore;
            overlay = root.Q("Black");
            SetOpacity(opacity);
        }

        public IEnumerator FadeToBlack() => FadeTo(1f);
        public IEnumerator FadeFromBlack() => FadeTo(0f);

        IEnumerator FadeTo(float target)
        {
            float start = opacity;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                yield return null;
                elapsed += Time.unscaledDeltaTime;
                SetOpacity(Mathf.Lerp(start, target, elapsed / duration));
            }

            SetOpacity(target);
        }

        void SetOpacity(float value)
        {
            opacity = value;
            if (overlay == null)
            {
                return;
            }

            overlay.style.opacity = value;
            overlay.style.display = value > 0f ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }
}
