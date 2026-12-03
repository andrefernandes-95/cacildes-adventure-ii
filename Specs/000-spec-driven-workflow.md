# Spec-driven development workflow

**Status:** Complete

**Last updated:** 2026-12-03

## Goal and audience

- Give the project developer and collaborators a compact, reviewable record for each change, from the intended outcome to implementation and verification.
- Keep the workflow suitable for the existing Unity action RPG and its small, iterative development process. The player audience has not been specified beyond the project's existing gameplay direction.

## Scope and acceptance

- [x] Each implementation change uses one feature file for its goal, acceptance criteria, decisions, plan, progress, and validation.
- [x] Follow-up work updates the existing feature file rather than creating separate plan or task files.
- [x] The workflow reflects the project's existing engineering rules and identifies Unity scene, asset, and Git limitations when relevant.
- [x] Specs and their template can be tracked without allowing commercial assets or Unity caches into Git.
- [x] Simple changes can use a short spec; research and conversation alone do not require one.

## Decisions

- Adapt the spec-driven cycle to this project instead of installing the official Spec Kit's multi-file workflow or commands. The user requested one file per spec.
- Use the existing `AGENTS.md` as the project's engineering constitution.
- Store Markdown files in root-level `Specs/`, outside Unity's asset import pipeline. English is the default for project documentation.

## Plan

- [x] Define the workflow in `AGENTS.md`.
- [x] Add a reusable single-file template.
- [x] Allow spec Markdown files in Git and verify that the existing exclusions still apply.

## Changes and progress

- 2026-12-03 — Added the workflow and template, and updated `.gitignore` to allow project specs.

## Validation and remaining work

- **Checks:** Inspect Git ignore rules for spec files, scene files, commercial assets, and generated Unity files; check the resulting diff for whitespace errors.
- **Not verified / limitations:** The workflow has not yet been exercised on a future gameplay feature.
- **Next steps:** Use the template for the next implementation request.
