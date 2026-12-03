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

        internal DialogueStage(DialoguePresentation presentation)
        {
            this.presentation = presentation;
        }

        internal void ApplyTags(IEnumerable<string> tags)
        {
            string speaker = null;
            string emote = null;
            bool castChanged = false;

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
                        castChanged = true;
                        break;

                    case "right":
                        SetSide(SlotsPerSide, value);
                        castChanged = true;
                        break;

                    case "background":
                        SetBackground(value);
                        break;
                }
            }

            if (speaker != null)
            {
                Speaker = FindCharacter(speaker);
                SpeakerName = Speaker != null ? Speaker.DisplayName : speaker;
                if (Speaker == null && !string.IsNullOrWhiteSpace(speaker))
                {
                    Debug.LogWarning($"Dialogue character '{speaker}' was not found in the presentation catalog.");
                }
            }

            if (emote != null && Speaker != null)
            {
                SetEmote(Speaker, emote);
            }

            if (speaker != null || castChanged)
            {
                WarnIfSpeakerHasNoSlot();
            }
        }

        internal DialogueCharacter CharacterAt(int index)
        {
            if (slots[index] != null)
            {
                return slots[index];
            }

            if (Speaker == null || Array.IndexOf(slots, Speaker) >= 0)
            {
                return null;
            }

            return Array.IndexOf(slots, null) == index ? Speaker : null;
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
                string characterId = id.Trim();
                if (characterId.Length == 0)
                {
                    continue;
                }

                DialogueCharacter character = FindCharacter(characterId);
                if (character == null)
                {
                    Debug.LogWarning($"Dialogue character '{characterId}' was not found in the presentation catalog.");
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
            if (string.IsNullOrEmpty(id) || presentation == null)
            {
                return null;
            }

            return presentation.FindCharacter(id);
        }

        void SetBackground(string id)
        {
            Background = null;
            if (string.IsNullOrWhiteSpace(id) || string.Equals(id, "none", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            if (presentation != null && presentation.TryFindBackground(id, out Texture2D image))
            {
                Background = image;
                return;
            }

            Debug.LogWarning($"Dialogue background '{id}' was not found in the presentation catalog.");
        }

        void SetEmote(DialogueCharacter character, string emote)
        {
            if (string.IsNullOrWhiteSpace(emote) || string.Equals(emote, "normal", StringComparison.OrdinalIgnoreCase))
            {
                emotes.Remove(character);
                return;
            }

            if (!character.HasExpression(emote))
            {
                Debug.LogWarning($"Dialogue character '{character.Id}' has no portrait for emote '{emote}'; using the default portrait.");
            }

            emotes[character] = emote;
        }

        void WarnIfSpeakerHasNoSlot()
        {
            if (Speaker == null || Array.IndexOf(slots, Speaker) >= 0)
            {
                return;
            }

            if (Array.IndexOf(slots, null) >= 0)
            {
                return;
            }

            Debug.LogWarning($"Dialogue speaker '{Speaker.Id}' cannot be displayed because all four portrait slots are occupied.");
        }
    }
}
