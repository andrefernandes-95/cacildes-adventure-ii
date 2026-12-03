# Simplify dialogue authoring

**Status:** Complete

**Last updated:** 2026-12-03

## Goal and audience

- Make Ink dialogue, portraits, and backgrounds easier for the game's writer and developer to configure and debug.
- Keep existing Ink stories, choices, four portrait slots, controls, and dialogue presentation working.

## Scope and acceptance

- [x] Resolve characters from the shared dialogue presentation instead of a duplicate scene-level list.
- [x] A speaker appears automatically when no cast is configured, or in a free slot when an explicit cast omits them.
- [x] Preserve authored left/right placements. If all slots are occupied, keep them and warn that the speaker cannot be displayed.
- [x] Unknown characters, expressions, and backgrounds produce useful warnings; missing expressions use the default portrait. The `normal` emote explicitly restores it.
- [x] Existing `speaker`, `emote`, `left`, `right`, and `background` tags and `background: none` continue to work.
- [x] Verify ordinary lines, four-character layouts, missing entries, and cleanup/input behavior.

## Decisions

- Keep `DialogueCharacter` assets and one shared `DialoguePresentation` catalog; do not introduce a new authoring framework.
- Emotes remain active until changed or explicitly reset with `# emote: normal`; this preserves existing Ink behavior.
- Scene and core prefab files are Git-ignored. The existing scene-level cast is redundant with the shared catalog; inspect local wiring and preserve serialized assets and GUIDs.

## Authoring

- Add each character and background to `Assets/Dialogue/Resources/DialoguePresentation.asset`. Set the default portrait and optional expression portraits on each character asset.
- In Ink, use `# speaker: cacildes` before a line. Use `# emote: angry` to change the current speaker's portrait and `# emote: normal` to reset it.
- Use `# left: cacildes, hugo` and `# right: alcino, king` only when explicit placement is needed. Clear a side with an empty tag. Use `# background: castle` or `# background: none`.

## Plan

- [x] Inspect the existing dialogue code, Ink content, catalog, and scene references.
- [x] Simplify character lookup and add author-facing diagnostics and speaker placement.
- [x] Exercise the dialogue stage and regression-test the existing intro in an isolated Unity project.

## Changes and progress

- 2026-12-03 — Reviewed dialogue authoring and identified duplicated catalog configuration and silent missing references.
- 2026-12-03 — Removed the scene-level cast, used the shared catalog, added automatic speaker placement and warnings, and added an explicit normal-emote reset.

## Validation and remaining work

- **Checks:** Unity 7000.0.0a12 in an isolated project: catalog, automatic placement, four occupied slots, unknown references, expression fallback and reset; existing Ink dialogue with choices, four portraits, finishing, and restored controls; intro Play Mode autoplay, portrait styling, finish, and Skip.
- **Not verified / limitations:** Visual appearance was not inspected interactively in the user's open Unity project. Scene and prefab files remain local and Git-ignored; their existing duplicate cast references are no longer used.
