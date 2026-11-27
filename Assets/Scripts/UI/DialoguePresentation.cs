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
            return FindCharacter(characters, id);
        }

        internal static DialogueCharacter FindCharacter(DialogueCharacter[] cast, string id)
        {
            foreach (DialogueCharacter character in cast)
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

        internal Texture2D FindBackground(string id)
        {
            foreach (Background background in backgrounds)
            {
                if (string.Equals(background.id, id, StringComparison.OrdinalIgnoreCase))
                {
                    return background.image;
                }
            }

            return null;
        }
    }
}
