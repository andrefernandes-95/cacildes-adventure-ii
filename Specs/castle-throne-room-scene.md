# Castle throne room scene

**Status:** In progress

**Last updated:** 2026-12-03

## Goal and audience

- Give the player a castle entrance and a long hall leading to the king's throne, built from the project's Synty assets.
- Duplicate the existing Maerimond Memory scene so the player, camera, and tutorial presentation carry over.

## Scope and acceptance

- [ ] Create a separate scene from Maerimond Memory without modifying the original.
- [ ] Place Cacildes near the entrance, facing a walkable long hall and the king's position.
- [ ] Use existing Synty assets for the castle architecture and throne area.
- [ ] Show the movement tutorial automatically, dismissing it when the player walks; do not show Maerimond-specific messages.
- [ ] Check scene references, player starting location, walkability, and tutorial behavior.
- **Out of scope:** King dialogue, combat, and save progression; a king position does not imply a finished NPC.

## Decisions

- Keep the new scene and commercial Synty assets local under the existing Git ignore rules.
- Reuse the current tutorial message presentation. Use a scene-specific movement trigger rather than the Maerimond-specific tutorial.
- Use the existing Unity version and avoid modifying the original scene or shared prefabs.

## Plan

- [x] Inspect the source scene, player, tutorial, and available Synty assets.
- [ ] Add a small reusable movement tutorial component.
- [ ] Duplicate the scene and build and wire the castle.
- [ ] Validate the scene and record any remaining limitations.

## Changes and progress

- 2026-12-03 — Confirmed the source scene contains the Core player prefab and tutorial presentation; identified modular Synty architecture and props.

## Validation and remaining work

- **Checks:** Pending.
- **Not verified / limitations:** Pending.
