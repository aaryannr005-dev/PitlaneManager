# Unity Engine Selection and Technical Validation

**Status:** Unity selected by the project owner; technical validation in progress.  
**Project stage:** Phase 2 — Unity technical foundation.  
**Decision authority:** Project owner.

## 1. Confirmed engine decision

The project owner has selected **Unity** as the engine for Pitlane Manager. Unreal Engine and Godot are no longer active engine candidates for this project.

This decision selects the engine, not every technical setting. The rendering pipeline, exact editor version, target-device profile, project architecture and performance budgets remain subject to validation.

## 2. Current recommendation

| Area | Current recommendation | Status |
|---|---|---|
| Engine | Unity | **Confirmed** |
| Editor release | Unity 6.7 LTS | Recommended starting version; install and compatibility still to be checked |
| Rendering pipeline | Universal Render Pipeline (URP) | Recommended; must be validated on the laptop and Android device |
| Primary scripting | C# | Recommended |
| Initial platform | Android first, iOS intended later | Previously confirmed product direction |
| Project workflow | Unity project stored in GitHub; Unity Editor is used to create and edit scenes/assets | Recommended |
| AI workflow | Gemini assists with code and project tasks; owner reviews changes | Current approach; more direct editor automation can be explored when Antigravity is available |

Unity announced Unity 6.7 LTS in December 2026. Unity describes it as an LTS release with two years of regular bug-fix patches and critical platform updates. The recommendation is to start evaluation with this release rather than an alpha/beta or Unity 7 preview. Confirm the exact supported modules and package compatibility in Unity Hub before installation.

Official references:
- Unity 6.7 LTS announcement: https://unity.com/blog/unity-6.7-lts-is-now-available
- Unity 6 release page: https://unity.com/releases/unity-6
- Unity editor download archive: https://unity.com/releases/editor/archive
- Unity 6 release support: https://unity.com/releases/unity-6/support

## 3. Rendering pipeline: URP

URP is the recommended starting pipeline because Pitlane Manager is intended for Android and iOS, while still prioritising believable 3D vehicles, circuits, materials and lighting.

URP is not a promise of high-end graphics on every phone. The project must use scalable quality settings and avoid assuming desktop-only rendering features.

Initial validation should cover:
- Vehicle body paint, glass, rubber, metal and interior materials.
- Directional sunlight, shadows and ambient lighting.
- Asphalt, kerbs and trackside materials.
- Reflections and post-processing at restrained mobile settings.
- Camera motion and vehicle readability at speed.
- Lower quality settings on less capable devices.

Do not enable expensive effects by default simply because they look attractive in the Editor. Measure their cost on target hardware.

## 4. Development hardware

Known development machine:
- Dell Inspiron 14 5491 2-in-1.
- 10th-generation Intel Core i7; exact model not yet verified.
- 16 GB system RAM.
- NVIDIA GeForce MX230; dedicated VRAM amount not yet verified.
- SSD storage.
- Windows.

Before benchmarking, record:
- Exact CPU model.
- MX230 dedicated VRAM and driver version.
- Windows version/build.
- Free SSD capacity.
- Laptop power mode and whether it is plugged in.
- Idle and sustained-load temperatures where safely available.

The MX230 is expected to be the main graphics constraint, but actual results must be measured. Editor performance and exported Android performance are separate tests.

## 5. Unity installation plan

When the owner is ready to install:
1. Install Unity Hub from the official Unity website.
2. Install the recommended Unity 6.7 LTS Editor release available in Hub.
3. Add **Android Build Support**, **Android SDK & NDK Tools**, and **OpenJDK** through Unity Hub.
4. Install the Visual Studio workload/components recommended by Unity for C# development, if not already present.
5. Keep the installation lean; do not install iOS build modules on Windows as a substitute for the required Mac/Xcode workflow.
6. Create the initial project using a 3D URP template only after the editor installation and available disk space have been checked.

Unity's Android workflow requires the Android Build Support module and the SDK, NDK and JDK dependencies. Unity recommends installing the matching dependencies through Unity Hub.

Official Android setup reference:
https://docs.unity3d.com/6000.1/Documentation/Manual/android-sdksetup.html

No installation has been performed by this document. The owner should initiate the installation on their machine.

## 6. Proposed Unity project structure

Keep documentation at the repository root and place the Unity project in a dedicated folder, proposed as `game/`.

Suggested Unity project layout:

```text
PitlaneManager/
├── README.md
├── docs/
│   ├── design/
│   ├── ENGINE_RESEARCH.md
│   └── UNITY_TECHNICAL_FOUNDATION.md
└── game/
    ├── Assets/
    │   ├── _Project/
    │   │   ├── Art/
    │   │   ├── Audio/
    │   │   ├── Materials/
    │   │   ├── Prefabs/
    │   │   ├── Scenes/
    │   │   ├── Scripts/
    │   │   ├── Settings/
    │   │   └── UI/
    │   └── ThirdParty/
    ├── Packages/
    └── ProjectSettings/
```

This is a proposed organisation, not a created project. Keep third-party assets clearly separated and retain their licences and provenance.

## 7. GitHub and Unity source control

GitHub remains the project's source of truth. The Unity project itself should be version-controlled, not merely exported to Unity at the end.

Recommended rules:
- Commit `Assets/`, `Packages/` and `ProjectSettings/`.
- Preserve Unity-generated `.meta` files with their matching assets.
- Set Version Control Mode to **Visible Meta Files**.
- Set Asset Serialization to **Force Text**.
- Use Unity's standard Git ignore rules for generated folders such as `Library/`, `Temp/`, `Obj/`, `Logs/` and local build output.
- Do not commit machine-specific editor caches.
- Use Git LFS only if the repository begins to contain large binary assets that need it; review storage/bandwidth limits before enabling it.
- Make changes on feature branches and use pull requests for substantial work.
- Never allow two agents or people to overwrite the same Unity scene or project settings concurrently without coordination.

Unity documentation explains that visible meta files preserve asset identifiers across machines and that text serialization makes scene/asset diffs more manageable.

References:
- Version control integration: https://docs.unity3d.com/6000.0/Documentation/Manual/Versioncontrolintegration.html
- Asset workflow and meta files: https://docs.unity3d.com/6000.0/Documentation/Manual/AssetWorkflow.html

## 8. Initial architecture direction

Do not build the full game architecture during Phase 2. The first prototype should be deliberately small.

Proposed future architecture boundaries:
- **Presentation:** scenes, cameras, UI, lighting and visual effects.
- **Vehicle:** input, vehicle controller, handling parameters, wheels and camera targets.
- **Race:** session state, track limits, timing, grid and results.
- **Career:** driver profile, contracts, progression, calendar and reputation.
- **Economy:** Credits ledger, transactions and rewards.
- **World simulation:** AI drivers, teams, transfers and calendar events.
- **Persistence:** versioned save data and migration.
- **Platform services:** input, performance settings, device capabilities and platform-specific integrations.

Keep core game rules independent from scene presentation where practical. Use data assets/configuration for tunable vehicle, driver, race and economy values rather than scattering constants across scripts. Exact patterns and packages should be selected during the architecture stage after the prototype proves the workflow.

## 9. Phase 2 benchmark

### Minimal test scene

Create one small test scene containing:
- One original low-to-medium complexity fictional test car.
- A short section of circuit with asphalt, kerbs and barriers.
- A small amount of trackside scenery.
- One directional light and controlled shadows.
- A follow camera.
- Basic acceleration, braking and steering.
- A simple speed/FPS display.

Do not build the career, full race weekend, town, save system, AI championship or final production-quality models in this benchmark.

### Benchmark sequence

1. Open the project and measure editor startup and responsiveness.
2. Import the test assets and record import/shader compilation time.
3. Navigate and play the scene in the Editor.
4. Profile CPU, GPU, memory, frame rate and frame-time stability.
5. Build an Android development build.
6. Run it on a real Android device, not only an emulator.
7. Repeat at more than one quality level and record heat/battery behaviour during a sustained session.
8. Check the same scene at a fixed resolution and camera path for visual comparison.

### Record for every run

- Unity editor version and package versions.
- Laptop CPU/GPU/driver, RAM use and power mode.
- Android device model, chipset/GPU, RAM, OS and screen resolution.
- Graphics API and quality settings.
- Average FPS and frame-time stability, including low-percentile results where available.
- CPU/GPU utilisation and memory use.
- Build size and launch time.
- Temperature, fan behaviour and battery impact.
- Visual quality notes and any rendering artefacts.
- Editor responsiveness, import time and build time.

Do not declare success based on a single FPS reading. Repeat the test under consistent conditions.

## 10. Provisional performance targets

These are **proposed validation targets**, not confirmed minimum-device promises:
- Aim for a stable 30 FPS baseline on the chosen minimum Android test device.
- Treat 60 FPS as a stretch target for capable devices and reduced scenes/settings.
- Avoid sustained thermal throttling and severe frame-time spikes.
- Establish separate low, medium and high quality profiles only after real-device evidence.
- Keep the test scene visually representative but small enough to iterate on the current laptop.

The minimum supported Android device and final frame-rate target remain open until the first real-device benchmark.

## 11. Known risks and mitigations

| Risk | Mitigation |
|---|---|
| MX230 struggles with Editor rendering or shaders | Use URP, small scenes, restrained editor settings and profile early |
| 16 GB RAM limits simultaneous tools | Close unnecessary applications; avoid oversized assets and excessive editor instances |
| Graphics-first scope exceeds mobile budgets | Build scalable quality tiers and prioritise vehicle/track readability |
| AI-generated code breaks scenes or project settings | Branches, small changes, review, test and revertable commits |
| Unity scene merge conflicts | Avoid parallel scene editing; coordinate ownership and commit frequently |
| Asset licensing or provenance problems | Use original or properly licensed assets and record sources |
| iOS build workflow unavailable on Windows | Treat iOS as a later platform validation task requiring suitable Mac/Xcode access |
| LTS release/package incompatibility | Verify packages and Android modules against the exact editor version before locking the project |

## 12. Phase 2 exit criteria

Phase 2 can close only when:
- Unity is installed and opens successfully on the development laptop.
- The chosen editor version and URP configuration are recorded.
- The test project opens reliably and is stored in GitHub with correct ignore/meta settings.
- A basic test scene runs in the Editor.
- At least one Android development build runs on a real Android device.
- Laptop and phone performance evidence is recorded.
- Known limitations and the realistic V1.0 device/performance target are documented.
- The owner approves the technical foundation.

Until these are met, Phase 2 is **in progress**, not complete.

## 13. Change log

| Date | Change |
|---|---|
| 2026-12-27 | Recorded owner selection of Unity; documented Unity 6.7 LTS recommendation, URP evaluation, source-control workflow, architecture boundaries and hands-on validation plan. |
