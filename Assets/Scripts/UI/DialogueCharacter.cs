namespace AF
{
    using System;
    using UnityEngine;

    [CreateAssetMenu(fileName = "New Dialogue Character", menuName = "AF/Dialogue/Character")]
    public sealed class DialogueCharacter : ScriptableObject
    {
        [Serializable]
        struct ExpressionPortrait
        {
            public string emote;
            public Texture2D portrait;
        }

        [SerializeField, Tooltip("The name used in Ink's # speaker tag.")] string id;
        [SerializeField] string displayName;

        [Header("Optional References")]
        [SerializeField] Texture2D defaultPortrait;
        [SerializeField] ExpressionPortrait[] expressions = Array.Empty<ExpressionPortrait>();

        public string Id
        {
            get
            {
                return string.IsNullOrWhiteSpace(id) ? name : id.Trim();
            }
        }

        public string DisplayName
        {
            get
            {
                return string.IsNullOrWhiteSpace(displayName) ? name : displayName;
            }
        }

        public Texture2D GetPortrait(string emote)
        {
            if (string.IsNullOrWhiteSpace(emote))
            {
                return defaultPortrait;
            }

            if (TryGetExpression(emote.Trim(), out Texture2D portrait))
            {
                return portrait;
            }

            return defaultPortrait;
        }

        internal bool HasExpression(string emote)
        {
            return TryGetExpression(emote, out _);
        }

        bool TryGetExpression(string emote, out Texture2D portrait)
        {
            foreach (ExpressionPortrait expression in expressions)
            {
                if (expression.portrait == null)
                {
                    continue;
                }

                if (string.Equals(expression.emote?.Trim(), emote, StringComparison.OrdinalIgnoreCase))
                {
                    portrait = expression.portrait;
                    return true;
                }
            }

            portrait = null;
            return false;
        }
    }
}
