# Brown rat diffuse texture

**Status:** Complete
**Last updated:** 2027-01-02

## Goal and audience
Provide a healthy brown rat variant for Unity using the supplied NHance diffuse atlas.

## Scope and acceptance
- [x] Heal painted wounds while preserving the original UV layout and unaffected details.
- [x] Deliver a separate 2048 × 2048 TGA with a unique Unity GUID.

## Decisions
Use a local variant under Assets/Textures/Rat, ignored by Git. Keep the vendor material, mesh, original maps and prefab intact.

## Plan
Inspect source, edit the affected areas, check dimensions and compare the output against the original.

## Changes and progress
2027-01-02 — Identified the brown diffuse map, its material and the separate normal and emission maps.
2027-01-02 — Composited the repaired areas onto the source to retain the original UV alignment. Softened corresponding relief in a copy of the normal map. M_Rat_Br.mat uses both variants and the original emission map.

## Built-in image editor prompt
Edit target: this exact square 2048x2048 game UV diffuse texture atlas. Preserve the existing layout with pixel-accurate registration. Remove only the open flesh wounds, bloody gashes, exposed ribs and red sores, filling them with seamless healthy fur in the same soft stylized hand-painted brown, taupe and beige shading, matching the local direction of the tufts and light. In particular heal the large diagonal cut in the central round patch, the red spots in the pale band at middle right, all red sores and slashes in the lower left and lower middle, and the thin cuts on the left and near the top. Keep all other pixels as close as possible, including the dark brown background, eyes and yellow glints, mouth, teeth, claws, nose, all lip and ear shapes, and all UV island borders. Do not recenter, rotate, crop, sharpen, brighten, draw new shapes, add shadows or text, or make a picture of a rat. Output only the same square flat texture atlas, full bleed.

## Validation and remaining work
Reviewed both atlases and verified lossless 2048 × 2048 TGA exports against the final PNGs. Checked GUID references and Git exclusions. Unity rendering remains unverified. Apply M_Rat_Br to the rat renderer for inspection.
