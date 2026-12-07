# Dialogue actors and legacy portraits

**Status:** Complete

**Last updated:** 2026-12-03

## Goal and audience

- Let the writer place a 3D character in a scene and trigger simple Animator gestures from Ink while the existing 2D portrait dialogue remains available.
- Restore the five original character portraits with a restrained visual cleanup that preserves their identities and original art.

## Scope and acceptance

- [x] A scene character with a dialogue actor component can play a named Animator state from an Ink gesture tag.
- [x] Actor registration is explicit and optional; existing dialogue without scene actors or gesture tags works unchanged.
- [x] Missing actors or Animator states report actionable warnings without stopping dialogue.
- [x] Preserve the existing speaker, portrait, expression, background, layout, and input behavior.
- [x] Create separate revised portraits for Alcino, Cacildes, Hugo, King Merlot, and Balbino using their original images; preserve existing portraits.
- [x] Verify gesture routing, error cases, and existing dialogue in an isolated Unity project.

## Decisions

- A gesture is an Animator state name, not a new gesture asset system. Animation transitions and returning to idle are configured in each character's Animator Controller.
- Use `# gesture: StateName` for the current speaker; keep `# emote:` for 2D portrait expressions.
- The old character assets are in `Resources/Characters`; their portrait GUIDs resolve to `Graphics/Sprites/Avatar Portraits` in the October 2026 project.
- Scenes and source prefabs are Git-ignored. Scene-specific actor wiring must be performed when the intended 3D actors are available.

## Authoring

- Add `DialogueActor` to a scene character with an Animator on the same object. Assign the corresponding `DialogueCharacter` asset and configure Animator states and their transitions, including a return to idle where desired.
- Add each scene actor to the optional `Actors` list on the relevant `DialogueController`. Leave the list empty for dialogues without 3D actors.
- Add `# speaker: cacildes` and `# gesture: Wave` to Ink. The gesture is the exact state name on Animator layer 0. Portrait expressions still use `# emote:`.
- The five `*-Classic-Restored.png` images are separate alternatives under `Assets/UI/Portraits`; they have not replaced the current character portraits.

## Plan

- [x] Locate and inspect original portrait images and old gesture behavior.
- [x] Add a minimal scene actor component and route Ink gesture tags.
- [x] Generate and save portrait alternatives without overwriting existing assets.
- [x] Test routing and dialogue regressions; document setup and remaining limitations.

## Changes and progress

- 2026-12-03 — Confirmed the user wants 3D scene actors and identified all five original portrait files.
- 2026-12-03 — Added `DialogueActor` and gesture tag routing. Restored five portraits as separate assets using the originals as references.

## Validation and remaining work

- **Checks:** Unity 7000.0.0a12 in an isolated project: Play Mode gesture routing to the correct Animator, unknown state and actor warnings, and one-shot tags; existing dialogue regression with choices, portraits and control restoration.
- **Not verified / limitations:** No production character Animator or scene has been wired yet; gesture states and transitions must be authored on the selected 3D characters. Portraits need visual review in the intended dialogue UI.
