namespace AF
{
    using System.Collections;
    using UnityEngine;
    using UnityEngine.UIElements;

    public static class UITransitions
    {
        public static IEnumerator PopIn(VisualElement element, float duration)
        {
            if (element == null)
            {
                yield break;
            }

            element.style.display = DisplayStyle.Flex;
            yield return Animate(element, duration, 0f, 1f, 0.94f, 1f);
        }

        public static IEnumerator PopOut(VisualElement element, float duration)
        {
            if (element == null)
            {
                yield break;
            }

            float opacity = element.resolvedStyle.opacity;
            float scale = element.style.scale.value.value.x;
            if (scale <= 0f)
            {
                scale = 1f;
            }

            yield return Animate(element, duration, opacity, 0f, scale, 0.96f);
            element.style.display = DisplayStyle.None;
        }

        static IEnumerator Animate(VisualElement element, float duration, float startOpacity, float endOpacity, float startScale, float endScale)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                float progress = Mathf.Clamp01(elapsed / duration);
                float eased = 1f - (1f - progress) * (1f - progress);
                SetAppearance(element, Mathf.Lerp(startOpacity, endOpacity, eased), Mathf.Lerp(startScale, endScale, eased));
                yield return null;
                elapsed += Time.unscaledDeltaTime;
            }

            SetAppearance(element, endOpacity, endScale);
        }

        static void SetAppearance(VisualElement element, float opacity, float scale)
        {
            element.style.opacity = opacity;
            element.style.scale = new Scale(new Vector3(scale, scale, 1f));
        }
    }
}
