# Engine Research and Benchmark Plan

**Status:** Research brief only. No engine has been selected.  
**Project stage:** Phase 0 planning; detailed evaluation and benchmark belong to Phase 2.  
**Decision authority:** Project owner.

## 1. Purpose

Choose an engine that can support Pitlane Manager's graphics-first 3D ambitions while remaining practical for development on the currently available laptop and eventual Android-first release.

The project owner's visual priority is confirmed: realistic-looking vehicles, circuits, materials, lighting and environments matter greatly. Mobile performance remains a hard constraint, not an optional afterthought.

This document records a preliminary comparison and a proposed experiment. It does not authorise engine installation, project creation, paid assets, or gameplay development.

## 2. Available development hardware

Current known development machine:

- Dell Inspiron 14 5491 2-in-1.
- 10th-generation Intel Core i7 processor.
- 16 GB RAM.
- NVIDIA GeForce MX230 dedicated graphics.
- SSD storage.
- Windows.

The exact CPU model, GPU memory configuration, driver version, Windows version, available SSD space and thermal condition should be checked before benchmarking. The MX230 is an entry-level mobile GPU and is the likely graphics bottleneck. Performance must be measured rather than inferred from specifications alone.

The laptop is the development machine, not the minimum target phone. Editor performance and exported Android performance are separate measurements.

## 3. Candidates

### Unity with Universal Render Pipeline (URP)

**Preliminary position:** Current research frontrunner; not selected.

Potential strengths:
- URP supports graphics APIs relevant to Windows and mobile, including DirectX 11/12, Vulkan, Metal and OpenGL ES 3.0+.
- Scalable rendering settings make it a plausible fit for a graphics-first mobile game.
- Large ecosystem of documentation, tools, tutorials and third-party assets.
- C# and mature profiling/development workflows.

Risks and questions:
- URP is not equivalent to desktop HDRP; visual targets must be designed around mobile constraints.
- Asset quality, shader complexity, lighting choices and optimisation will determine the final result.
- Editor responsiveness and import/build times on the MX230 remain untested.
- Asset-store purchases or paid plugins are not assumed or approved.

Official references:
- Unity 6 system requirements: https://docs.unity.com/en-us/engine/6000.7/manual/get-started/install-and-upgrade/getting-started-installing-unity/system-requirements
- URP requirements and graphics API compatibility: https://docs.unity.com/en-us/engine/6000.7/manual/render-pipelines/universal-render-pipeline/requirements

### Unreal Engine 5

**Preliminary position:** Keep in the comparison because graphics quality is a major priority, but classify as high hardware risk on the current laptop.

Potential strengths:
- High-end 3D rendering, materials, lighting and environment-production tools.
- Visual scripting through Blueprints alongside C++.
- Strong tooling for cinematic and detailed 3D presentation.

Risks and questions:
- Epic's current recommended development hardware lists 32 GB RAM and 8 GB or more graphics memory. The available laptop has 16 GB system RAM and an MX230, so it is substantially below that recommendation.
- Advanced rendering features may be unavailable or impractical on mobile targets.
- Editor responsiveness, shader compilation, asset import and packaging may be frustrating on the current machine.
- A reduced-feature workflow may still be possible, but must be demonstrated rather than assumed.

Official reference:
- Unreal Engine 5.9 hardware and software specifications: https://dev.epicgames.com/documentation/unreal-engine/hardware-and-software-specifications-for-unreal-engine?application_version=5.9

### Godot 4

**Preliminary position:** Lightweight comparison candidate and fallback.

Potential strengths:
- Free and open-source.
- Relatively lightweight editor and workflow.
- Mobile and Compatibility renderers are designed for simpler/faster or lower-end device targets.
- Open tooling and no engine royalty.

Risks and questions:
- Godot's Forward+ renderer is described as desktop-oriented; Mobile has fewer features, while Compatibility has the least advanced feature set.
- The project's desired visual ceiling and vehicle-development workflow need to be demonstrated.
- Some advanced vehicle, environment and production tooling may require more custom development or asset-pipeline work.

Official references:
- Godot 4.8 system requirements: https://docs.godotengine.org/en/4.8/about/system_requirements.html
- Godot renderer overview: https://docs.godotengine.org/en/stable/tutorials/rendering/renderers.html

## 4. Preliminary comparison

| Criterion | Unity URP | Unreal Engine 5 | Godot 4 |
|---|---|---|---|
| High-end visual ceiling | High, with deliberate pipeline design | Very high | Moderate to high, renderer-dependent |
| Mobile rendering path | Strong candidate | Possible, requires careful feature choices | Mobile and Compatibility renderers |
| Current laptop risk | Medium; benchmark required | High | Lower editor burden, 3D GPU support still matters |
| Ecosystem for 3D production | Large | Large | Smaller |
| Programming options | C# | Blueprints and C++ | GDScript and C# |
| Cost model | Free tier subject to current terms | Royalty terms subject to current licence | Free and open-source |
| Current status | Preliminary frontrunner | High-risk comparison candidate | Lightweight comparison candidate |

This table is qualitative. It is not a benchmark and should not be treated as measured performance.

## 5. Proposed controlled benchmark

After Phase 2 begins and the project owner approves, build an equivalent small test in the leading candidates.

### Scene contents

- One original fictional racing vehicle.
- One compact circuit section with asphalt and kerbs.
- A small amount of trackside scenery.
- Comparable vehicle and environment materials.
- One directional light and shadows.
- One follow camera.
- Basic acceleration, braking and steering.
- A simple HUD showing speed and frame rate.

Do not build a full race, career, save system, open world or production asset pipeline as part of this experiment.

### Fair-comparison rules

- Use the same or equivalent models, textures and scene complexity.
- Use equivalent screen resolution and quality targets.
- Record renderer settings and graphics API.
- Separate editor performance from exported build performance.
- Do not compare a fully optimised build in one engine with an unoptimised default scene in another.
- Record any engine-specific features that materially improve or limit the result.

### Measurements

Record:
- Time to open the project and reach a usable editor state.
- Scene import and shader compilation time.
- Editor responsiveness while navigating the scene.
- Average frame rate and frame-time consistency.
- CPU and GPU utilisation.
- RAM and dedicated GPU memory use.
- Laptop temperature, fan behaviour and throttling.
- Android build size, launch time and runtime performance.
- Visual quality at the same output resolution.
- Time and difficulty required to implement basic vehicle controls.

Use repeatable test conditions and record the laptop's power mode, driver version and ambient conditions where practical.

### Android test

Test on at least one real Android device. Record its exact model, chipset/GPU, RAM, OS version, screen resolution and graphics settings. An emulator result alone is insufficient.

The Android test should measure frame rate, frame pacing, memory, heat, battery impact and visual quality.

## 6. Decision method

The engine should not be selected by brand reputation or a single FPS number.

The owner should review:
1. Visual quality achieved at a sustainable frame rate.
2. Editor usability on the current laptop.
3. Exported Android performance.
4. Vehicle control and physics implementation effort.
5. Asset and environment workflow.
6. Mobile and future iOS support.
7. Documentation, debugging and testing workflow.
8. Licensing, costs and long-term maintainability.

A graphics-first result that cannot run acceptably on the intended phones is not a successful result. A lightweight engine that cannot reach the desired visual quality is not automatically successful either.

## 7. Current recommendation and status

**Current research frontrunner: Unity URP.**

Reason: On paper, it appears to provide a useful balance of mobile-oriented rendering support, 3D production ecosystem and a more manageable development workload than a high-end Unreal workflow on the available laptop.

**This is not an engine selection.** Unreal remains in the comparison because of the graphics priority. Godot remains in the comparison because of its lightweight workflow and cost advantages.

No engine installation, project initialisation, paid purchase or gameplay coding is authorised by this document.

## 8. Open questions

- What exact CPU model and MX230 VRAM configuration does the laptop have?
- Which Android phone will be used for the first real-device benchmark?
- Is a more powerful development PC a realistic future possibility, and on what budget?
- What minimum Android performance target should version 1.0 support?
- What is the acceptable trade-off between visual fidelity and device coverage?
- What Mac/Xcode access will be available if iOS builds are pursued?

## 9. Change log

| Date | Change |
|---|---|
| 2026-12-24 | Initial engine shortlist, hardware constraints and controlled benchmark plan recorded. |
