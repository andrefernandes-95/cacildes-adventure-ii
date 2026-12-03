namespace AF
{
    using System;
    using UnityEngine;

    [CreateAssetMenu(fileName = "DialoguePresentation", menuName = "AF/Dialogue/Presentation")]
    public sealed class DialoguePresentation : ScriptableObject
    {
        [Serializable]
        struct Background
        {
            public string id;
            public Texture2D image;
        }

        [Header("Optional References")]
        [SerializeField] DialogueCharacter[] characters = Array.Empty<DialogueCharacter>();
        [SerializeField] Background[] backgrounds = Array.Empty<Background>();

        internal DialogueCharacter FindCharacter(string id)
        {
            foreach (DialogueCharacter character in characters)
            {
                if (character == null)
                {
                    continue;
                }

                if (string.Equals(character.Id, id, StringComparison.OrdinalIgnoreCase))
                {
                    return character;
                }
            }

            return null;
        }

        internal bool TryFindBackground(string id, out Texture2D image)
        {
            foreach (Background background in backgrounds)
            {
                if (string.Equals(background.id, id, StringComparison.OrdinalIgnoreCase))
                {
                    image = background.image;
                    return image != null;
                }
            }

            image = null;
            return false;
        }
    }
}
