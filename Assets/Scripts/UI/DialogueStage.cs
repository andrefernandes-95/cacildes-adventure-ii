namespace AF
{
    using System;
    using System.Collections.Generic;
    using UnityEngine;

    internal sealed class DialogueStage
    {
        const int SlotsPerSide = 2;
        internal const int SlotCount = 2 * SlotsPerSide;

        readonly DialogueCharacter[] slots = new DialogueCharacter[SlotCount];
        readonly Dictionary<DialogueCharacter, string> emotes = new();
        readonly DialogueCharacter[] sceneCharacters;
        readonly DialoguePresentation presentation;

        internal string SpeakerName
        {
            get;
            private set;
        } = string.Empty;

        internal DialogueCharacter Speaker
        {
            get;
            private set;
        }

        internal Texture2D Background
        {
            get;
            private set;
        }

        internal DialogueStage(DialogueCharacter[] sceneCharacters, DialoguePresentation presentation)
        {
            this.sceneCharacters = sceneCharacters;
            this.presentation = presentation;
        }

        internal void ApplyTags(IEnumerable<string> tags)
        {
            string speaker = null;
            string emote = null;

            foreach (string tag in tags)
            {
                int separator = tag.IndexOf(':');
                if (separator < 0)
                {
                    continue;
                }

                string value = tag.Substring(separator + 1).Trim();
                string key = tag.Substring(0, separator).Trim().ToLowerInvariant();

                switch (key)
                {
                    case "speaker":
                        speaker = value;
                        break;

                    case "emote":
                        emote = value;
                        break;

                    case "left":
                        SetSide(0, value);
                        break;

                    case "right":
                        SetSide(SlotsPerSide, value);
                        break;

                    case "background":
                        Background = presentation == null ? null : presentation.FindBackground(value);
                        break;
                }
            }

            if (speaker != null)
            {
                Speaker = FindCharacter(speaker);
                SpeakerName = Speaker != null ? Speaker.DisplayName : speaker;
            }

            if (emote != null && Speaker != null)
            {
                emotes[Speaker] = emote;
            }
        }

        internal DialogueCharacter CharacterAt(int index)
        {
            foreach (DialogueCharacter character in slots)
            {
                if (character != null)
                {
                    return slots[index];
                }
            }

            return index == 0 ? Speaker : null;
        }

        internal Texture2D PortraitFor(DialogueCharacter character)
        {
            if (character == null)
            {
                return null;
            }

            emotes.TryGetValue(character, out string emote);
            return character.GetPortrait(emote);
        }

        void SetSide(int start, string ids)
        {
            Array.Clear(slots, start, SlotsPerSide);
            int index = start;

            foreach (string id in ids.Split(','))
            {
                DialogueCharacter character = FindCharacter(id.Trim());
                if (character == null)
                {
                    continue;
                }

                int previousSlot = Array.IndexOf(slots, character);
                if (previousSlot >= start && previousSlot < index)
                {
                    continue;
                }

                if (previousSlot >= 0)
                {
                    slots[previousSlot] = null;
                }

                slots[index] = character;
                index++;
                if (index == start + SlotsPerSide)
                {
                    break;
                }
            }
        }

        DialogueCharacter FindCharacter(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return null;
            }

            DialogueCharacter character = DialoguePresentation.FindCharacter(sceneCharacters, id);
            if (character != null || presentation == null)
            {
                return character;
            }

            return presentation.FindCharacter(id);
        }
    }
}
