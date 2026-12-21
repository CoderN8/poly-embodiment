# ADR 0001 — Unity editor and render pipeline baseline

Date: 2026-12-21  
Status: Proposed, pending local smoke test

## Decision

| Setting | Pin or initial value |
|---|---|
| Editor | 6000.3.31f1 (Unity 6.3 LTS) |
| Editor revision | 52445af23368 |
| Render pipeline | com.unity.render-pipelines.universal 17.3.0 |
| Template | Universal 3D |
| Renderer | Forward (Forward+ can be evaluated later) |
| Render Graph | Enabled (no compatibility mode) |
| Color space | Linear |
| First target | Windows x64 standalone, Mono, Direct3D 11 |
| VRM candidate | UniVRM v0.131.5 (VRM 1.0) |

The exact URP version is taken from Unity's 6000.3 Graphics package manifest. Pin the actual generated project files after verifying the template and Package Manager, rather than constructing Unity settings files by hand.

## Rationale

Unity 6.3 LTS has a more mature release history than the newly released 6.7 LTS and is still within its published support window (through December 2027). Unity 6.0 LTS has passed its published standard support window. We do not need to trade away maintained editor support merely to accommodate a future display.

URP is the preferred renderer for the desktop avatar and potential light-field presentation. It supports performant 3D scenes without requiring HDRP. The current UniVRM source contains a VRM 1.0 MToon URP shader, but separate model-import and runtime/build tests are required.

## Compatibility is conditional

| Dependency | Evidence | Treatment |
|---|---|---|
| UniVRM v0.131.5 | Current release family documents Unity 2022.3 LTS or later; VRM 1.0 package available | Candidate, smoke-test both rendering and expressions |
| ChatdollKit v0.8.16 | Its documented demo specifies the Built-in Render Pipeline and UniVRM v0.127.2, plus uLipSync v3.1.0 and UniTask 2.5.4 | Run in a separate disposable Built-in project using documented dependencies. Evaluate reusable voice/animation components; no wholesale import into the main project yet |
| uLipSync | Upstream supports audio analysis and VRM; tested full stack not established | Evaluate v3.1.0 against the chosen avatar and URP, separately from ChatdollKit |
| Looking Glass 3.2.8 | Vendor offers a stable 3.x download; precise 6.3 compatibility has not been established | Optional integration spike when needed |
| Looking Glass 4.0 beta | Vendor documents Unity 6000.0.39f1–6000.1.4f and URP 17.0.4–17.1, Forward/Forward+ and Render Graph | Do not assume support for 6000.3 or 17.3. Keep out of main. Evaluate in a separate project using an explicitly supported editor/pipeline or a newer verified vendor release |

No available documentation establishes a single version combination supported by all four dependencies. Favor maintained desktop development and a replaceable renderer; avoid coupling intelligence or behavioral state to a specific display SDK. A successful editor import is not proof of compatibility in a standalone player.

## Reproducibility and local qualification (E-01)

1. Create the Hub-generated Unity project at `Unity/` with the pinned editor and Universal 3D template.
2. Check ProjectVersion.txt, manifest.json, and packages-lock.json; select URP Forward/Render Graph and Linear color space. Confirm a clean editor console.
3. Add UniVRM v0.131.5 through Package Manager using the release's exact Git tag:
   - https://github.com/vrm-c/UniVRM.git?path=/Packages/UniGLTF#v0.131.5
   - https://github.com/vrm-c/UniVRM.git?path=/Packages/VRM10#v0.131.5
   Verify each package resolves; if paths or dependencies fail, stop and consult that release's installation instructions rather than silently upgrading.
4. Import a licensed VRM 1.0 test avatar. Confirm MToon appearance, transparent hair/eyelashes, lighting, gaze, expression weights, blink and mouth shapes as supported by the asset.
5. Build and launch the Windows standalone executable with no shader/compiler errors and confirm the same rendering. Test switching to a second compatible model before marking E-01 complete.
6. Save generated pin/lock files and versioned project assets with their .meta files. No generated caches, local test logs, restricted assets or keys.
7. Evaluate lip-sync, ChatdollKit and holographic compatibility on separate review branches or disposable projects; record exact tested versions and results.

Keep lighting and post-processing simple initially. Do not let a third-party demo inject provider-specific APIs or credentials into the primary project. Do not distribute the vendor's proprietary Looking Glass package unless permitted.

## Sources (checked 2026-12-21)

- [Unity editor release 6000.3.31f1](https://unity.com/releases/editor/whats-new/6000.3.31f1)
- [Unity 6 support](https://unity.com/releases/unity-6/support)
- [Unity 6.7 LTS announcement](https://unity.com/blog/unity-6.7-lts-is-now-available)
- [Unity Graphics URP package manifest for 6000.3](https://github.com/Unity-Technologies/Graphics/blob/6000.3/staging/Packages/com.unity.render-pipelines.universal/package.json)
- [UniVRM release v0.131.5](https://github.com/vrm-c/UniVRM/releases/tag/v0.131.5)
- [UniVRM VRM 1.0 URP shader](https://github.com/vrm-c/UniVRM/blob/master/Packages/VRM10/MToon10/Shaders/vrmc_materials_mtoon_urp.shader)
- [ChatdollKit setup instructions](https://github.com/uezo/ChatdollKit#-setup-new-project)
- [uLipSync](https://github.com/hecomi/uLipSync)
- [Looking Glass Unity Plugin download and requirements](https://lookingglassfactory.com/software/looking-glass-unity-plugin)
- [Looking Glass 4.x migration and render requirements](https://lfdocs.lookingglassfactory.com/software/index/unity-plugin-4.0-alpha/migrating-from-unity-plugin-v3.x-to-v4.0)

## Validation status

Research and configuration recommendation only. No Unity runtime, package import, player build, live audio/camera test, or holographic hardware test has been performed. Change the pin only through a reviewed compatibility test; retain test evidence.
