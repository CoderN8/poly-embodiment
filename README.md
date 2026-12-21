# Poly Embodiment

An independent, interchangeable 3D presentation surface for the Cognitive Control Plane (CCP). The first milestone is a desktop VRM character rendered locally; it does not require a live CCP connection or holographic hardware.

## Development baseline

- Unity **6000.3.31f1** (Unity 6.3 LTS).
- Universal 3D template, **Universal Render Pipeline 17.3.0**, 3D Forward renderer, Render Graph enabled, Linear color space.
- Primary target: Windows x64 standalone; Mono initially and Direct3D 11 as a conservative graphics baseline.
- UniVRM 1.0: evaluate v0.131.5, with both glTF and VRM packages pinned to the same release.
- ChatdollKit and Looking Glass are isolated compatibility experiments, not required dependencies of the core project.

See [ADR 0001](docs/adr/0001-unity-rendering-baseline.md) for the source-backed compatibility decision and validation gates.

## Local project initialization

1. Install Unity 6000.3.31f1 through the [official release page](https://unity.com/releases/editor/whats-new/6000.3.31f1) or Unity Hub's archive. Install Windows Build Support as needed, along with your preferred C# editor.
2. In Unity Hub, create a project using the Universal 3D template. Set the project name to `Unity`, and the location to the root of your cloned poly-embodiment repository, so the generated project is at `poly-embodiment/Unity/`. Do not overwrite the repository root or initialize a second Git repository.
3. Verify the URP package in Package Manager is 17.3.0. Set the renderer to Forward, Render Graph to enabled, and color space to Linear. Start with Windows x64, Mono and Direct3D 11. These are proposed defaults; verify in the editor.
4. Commit the generated `Unity/Assets/` (including .meta files), `Unity/Packages/manifest.json`, `Unity/Packages/packages-lock.json`, and `Unity/ProjectSettings/` after reviewing them for secrets and restricted content. The editor-generated ProjectVersion.txt is the authoritative Unity version pin.
5. Follow the validation sequence in the ADR before installing additional packages into the main project.

The initial repository contains only documentation and Git hygiene. The Unity project has not been generated or tested here.

## Boundaries

The presentation surface is not the intelligence or the canonical CCP schema. Keep provider-specific services, rendering, and local sensors in this repository; use CCP through versioned governed interfaces when available. Use only synthetic data in CCP mock tests. No personal likenesses, voice clones, private vault data, credentials or unlicensed character/animation assets in the public repository.

Apache License 2.0 applies to original repository code; see [LICENSE](LICENSE). Dependency and asset licenses remain separate.
