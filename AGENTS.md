# AGENTS.md — Cacildes Adventure 2

Write game code a teammate can understand, debug, and change under pressure. Production quality means predictable behavior, clear ownership, good tools for authors, and reliable builds. Keep the design as small as the feature allows.

## Spec-driven development

- For implementation work, create or update one feature spec in `Specs/` before changing the implementation. Use `Specs/_template.md` and name the file with a short, descriptive kebab-case name. Keep the goal, player impact, acceptance criteria, decisions, plan, changes, and validation together in that one file.
- Reuse the existing spec for follow-up work on the same feature. Update it as decisions are made and work is verified; record meaningful outcomes and open issues, not a transcript. Keep small changes short, and omit sections that do not apply. Research, reviews, and answers that do not change the project do not need a spec.
- Begin with observable player or developer needs, and avoid inventing an audience, feature, or requirement. State assumptions and ask when an answer materially changes the design. Separate confirmed behavior from proposals and record unresolved choices.
- Plan against the actual Unity project and existing systems. Identify affected scenes, assets, input, UI, saves, and integration points when relevant. Record whether required files are ignored by Git and any manual setup, missing content, or limitations.
- Implement within the agreed scope and keep working autonomously. Record changes and test results, including failures and work that remains unverified. Mark criteria and tasks complete only when supported by evidence; update the spec when the scope or decision changes.
- Write specs in English by default. Keep the wording concrete and brief, and apply the design and Unity rules below. A spec is not a request for approval unless the user or a higher-priority instruction requires one.

## Design

- **SOLID as a checklist.** Give a module one reason to change. Extend through a clear seam when a second case exists. Keep substitutes compatible, interfaces small, and policy independent of engine details.
- **KISS and YAGNI.** Solve the current problem with the least machinery that makes it clear. Start with a concrete class and a direct call. Add a layer when it removes a real dependency, enables a useful test, or supports an existing second implementation.
- **One responsibility and one source of truth.** Give each system a clear owner. Split a class when its responsibilities change for different reasons. Size alone is a signal to look at the design. Gameplay owns decisions, UI displays state and sends intents, animation and audio react to outcomes.
- **DRY for rules.** Share rules that must evolve together. Keep unrelated code separate even when it looks similar today. Use names from the game instead of generic helpers or manager classes.
- **Composition and dependency injection.** Compose small components. Pass dependencies into plain C# objects through constructors. Wire scene and prefab dependencies through serialized fields or an explicit setup method. A concrete dependency is fine. Add a narrow interface when callers need a genuine substitute or boundary. Use inheritance only for a real subtype that can honor the same contract, or when Unity requires it.
- **Keep dependencies one-way.** Keep gameplay decisions independent of UI Toolkit, Animators, and scene loading. Hide engine details behind the component that owns the integration. Avoid global mutable state, service locators, and broad event buses. Prefer direct calls for commands and events for facts that already happened.
- **Make state and failures observable.** Keep shared `ScriptableObject` definitions as authoring data. Give each actor or session its own runtime state. Validate required data at the boundary, log a useful error with object or asset context, and make failure leave the game in a valid state.

## C# style

- Always use braces for control-flow blocks, including early returns. Write methods and computed properties with explicit block bodies. Give each statement its own line.
- Keep an `if` to one or two conditions. Use sequential guard clauses for distinct failure cases and a named predicate when it expresses a game rule. Leave the main path at low indentation.
- Use descriptive names and small methods with a clear purpose. Prefer straightforward loops and switches. Comment the reason for a decision, constraint, or workaround.
- Keep unrelated formatting out of a change. Use English for code, Inspector labels, and default player-facing text.

## Unity boundaries

- Use the Editor version in `ProjectSettings/ProjectVersion.txt`. Match the existing Input System, UI Toolkit, and Ink workflows.
- Make Inspector dependencies obvious. Group required references under `[Header("Required References")]` when helpful. Group optional serialized references under `[Header("Optional References")]` and use a tooltip when their fallback needs explanation. A reference is optional only if the component works without it.
- Use `GetComponent` with `[RequireComponent]` for required components on the same object. Wire cross-object dependencies explicitly. Keep any scene-wide lookup or resource fallback at the setup boundary and explain what happens when it fails.
- Keep subscriptions, input ownership, and asynchronous work tied to their lifetime. Pair setup with teardown. Restore cursor, input, hitboxes, and other temporary state on cancellation, interruption, scene changes, and errors.
- Put Ink story flow in `.ink`, authored portraits in character assets, and appearance in UXML/USS. Keep the controller focused on connecting these pieces. Use the same ownership boundaries for combat, inventory, AI, and other features.
- Preserve Unity asset GUIDs and paired `.meta` files. Treat renamed serialized fields, Animator parameters, animation events, and Ink tags as content contracts with existing assets and saves.
- Keep generated Unity files and commercial packs out of Git. Follow the existing `.gitignore` for local scenes and artwork. Apply package changes through supported package workflows so edits survive a reimport.

## Verify before handing off

- Test rules and state transitions in isolation when practical. Use Edit Mode for logic and Play Mode for scene wiring, animation, physics, input, and UI lifecycles.
- Verify the happy path and the edge that matters most to the change. For example, check attack interruption, a missing content reference, or dialogue Skip followed by restored input.
- Measure performance with the Unity Profiler before adding pooling, caching, jobs, or other complexity. Keep known hot paths free of unnecessary allocations and repeated lookups.
- Review the final diff for accidental scene, prefab, package, or Git changes. Report what ran and what remains unverified. Keep fixes tied to the actual problem.
