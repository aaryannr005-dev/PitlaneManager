# Product Roadmap

The roadmap is milestone-based, not date-based. No release date is promised. Each phase ends with a review and an explicit decision to proceed, revise or pause.

## Guiding strategy

Preserve the full three-pillar vision while proving a small, coherent experience first. Build the riskiest technical foundations early, especially mobile performance, driving physics, save integrity and the career simulation.

The project owner's confirmed visual priority is **graphics-first**: visual quality and believable 3D vehicles/environments are major priorities. This does not remove the need for mobile performance, thermal limits, battery efficiency or broad device compatibility. Engine selection must therefore be based on measured visual quality and performance, not reputation alone.

## Phase 0 — Vision and project foundation
**Outcome:** A clear, version-controlled project definition.

- Establish vision, gameplay pillars, systems map, roadmap, project rules and decision log.
- Mark decisions as confirmed, proposed or undecided.
- Define first-release principles and scope boundaries.

**Exit criteria:** Core project documents reviewed and accepted by the project owner.

## Phase 1 — Game design specification
**Outcome:** A detailed but prioritised game design document.

- Specify driver and team principal careers.
- Define the first-release career loop.
- Detail driver attributes, development and training limits.
- Specify race formats, simulation outcomes and reward differences.
- Design the economy, contracts, sponsors and reputation.
- Define the calendar, AI world, news and inbox.
- Specify lifestyle/open-world activities and their gameplay benefits.
- Define category-specific requirements and long-term content.
- Separate version 1.0 requirements from later ambitions.

**Exit criteria:** Every proposed system has purpose, inputs, outputs, dependencies and priority.

## Phase 2 — Technical research and engine selection
**Outcome:** An evidence-based technology decision.

- Compare Unity (with URP as the initial Unity candidate), Unreal Engine and Godot.
- Evaluate visual quality for realistic-looking vehicles, circuits, lighting, materials and environments.
- Compare mobile rendering paths: Unity URP, Unreal's mobile rendering options and Godot Mobile/Compatibility renderers. Do not assume desktop-only rendering features will be available or practical on phones.
- Assess editor responsiveness and iteration speed on the project owner's actual laptop.
- Review RAM, GPU memory, graphics API/driver compatibility, shader compilation, import times and build times.
- Compare vehicle physics tooling, input, camera systems, UI, asset ecosystem, profiling, automation, documentation, licensing and costs.
- Build the same small, controlled benchmark scene in the leading candidates after obtaining approval. It should include one representative fictional racing vehicle, a compact circuit, road/kerb materials, lighting and shadows, a follow camera, and basic acceleration, braking and steering.
- Use the same or equivalent assets, resolution, scene complexity and visual targets where practical.
- Record editor usability, visual result, frame rate, frame-time consistency, memory use, GPU/CPU load, thermal behaviour and Android build performance. Record settings and device details so results are reproducible.
- Test on a real Android device as well as the development laptop. An editor-only result is insufficient.
- Confirm Android and iOS build workflows and hardware requirements.
- Investigate iOS signing/build requirements and access to suitable Mac/Xcode tooling.
- Estimate storage, performance and development costs.

**Preliminary direction:** Unity URP is the current research frontrunner because it appears to balance mobile rendering support and a manageable editor workflow better than a full high-end Unreal workflow on the available laptop. Godot remains the lightweight comparison candidate. Unreal remains in the shortlist because graphics quality is a top priority. This is not a selection and must be validated by the benchmark.

**Exit criteria:** Engine selected with a documented rationale, known limitations and a tested mobile build path. Do not commit before the benchmark and owner approval.

## Phase 3 — Architecture and development environment
**Outcome:** A reproducible project foundation.

- Establish the project structure and cross-platform approach.
- Set up source control, branching, review and backup practices.
- Define data ownership, save versioning and configuration strategy.
- Set up build automation and basic tests where practical.
- Establish mobile input, UI scaling and performance budgets.

**Exit criteria:** A clean build can be produced reproducibly for at least one target device.

## Phase 4 — Driving and physics vertical slice
**Outcome:** One fun, controllable vehicle on one small test circuit.

- Implement acceleration, braking, steering and camera controls.
- Add a first tyre/grip model and vehicle balance.
- Test assists and arcade/realistic settings.
- Profile performance on representative mobile hardware.
- Iterate handling from recorded tests and player feedback.

**Exit criteria:** Driving is responsive, understandable, stable and performant enough to continue. This is a prototype, not a claim of professional simulation accuracy.

## Phase 5 — Race event and simulation
**Outcome:** A complete race weekend that can be driven or simulated.

- Implement event sessions, grid, rules, timing and results.
- Add basic AI opponents.
- Build a deterministic or controllably seeded simulation model.
- Compare driven and simulated outcomes.
- Add initial strategy, tyres and incidents where feasible.

**Exit criteria:** Repeatable test events produce coherent results and can be completed in both modes.

## Phase 6 — First complete career loop
**Outcome:** A playable driver career from creation through several events and a meaningful opportunity.

- Multiple save slots.
- Driver background and initial attributes.
- Calendar, event preparation and race weekends.
- Driver development and bounded minigames.
- Results, rewards, reputation and contract opportunities.
- Basic career history and retirement placeholder.

**Exit criteria:** A player can start, progress, save, quit and resume a coherent career.

## Phase 7 — Teams, contracts and economy
**Outcome:** A functioning team principal and ownership foundation.

- Team creation and ownership.
- Driver/staff recruitment and contract lifecycle.
- Sponsorship agreements.
- Personal and team financial ledgers.
- Facilities/upgrades and operating costs.
- Basic delegation to contracted team principals.
- Financial warnings and insolvency handling.

**Exit criteria:** A small team can be established, operated and evaluated financially without exploits or broken transactions.

## Phase 8 — Living world and career depth
**Outcome:** The world changes independently of the player.

- AI driver development, transfers and retirement.
- Team recruitment and changing performance.
- Scouting, applications and selection.
- Dynamic news, inbox and objectives.
- Seasonal progression and rivalries.
- Driver retirement and manager continuation.

**Exit criteria:** Multiple seasons produce believable, explainable world changes.

## Phase 9 — Lifestyle and open-world vertical slice
**Outcome:** One compact, useful explorable town.

- Walkable/drivable area.
- Personal car ownership and driving.
- A small number of meaningful locations.
- Housing and lifestyle rating.
- NPC recognition and optional interactions.
- One or more optional activities/business systems.

**Exit criteria:** The town adds value to the career and performs reliably on target mobile devices.

## Phase 10 — Content expansion and integration
**Outcome:** A coherent first-release product.

- Select the disciplines and content that fit the release budget.
- Add appropriate vehicles, circuits, teams and fictional identities.
- Integrate menus, settings, tutorials, audio and accessibility.
- Balance progression, difficulty, rewards and event pacing.
- Ensure the three pillars reinforce each other.

**Exit criteria:** The planned version 1.0 feature set is complete and internally consistent.

## Phase 11 — Mobile optimisation and quality assurance
**Outcome:** A stable release candidate.

- Test supported Android and iOS devices.
- Profile frame rate, memory, loading, storage and battery impact.
- Test touch controls, camera options and accessibility.
- Test saves, migrations, interrupted sessions and edge cases.
- Conduct closed testing and resolve critical defects.
- Review privacy, security, age rating and store requirements.

**Exit criteria:** No known release-blocking defects; performance and compatibility targets are met.

## Phase 12 — Store preparation and launch
**Outcome:** A compliant, supportable first public release.

- Prepare store listings, screenshots, descriptions and support contact.
- Prepare privacy disclosures and data safety information.
- Complete adult-operated developer account and legal requirements.
- Submit Android and iOS builds for review.
- Prepare crash monitoring and a support/patch process.
- Launch only after explicit release approval.

**Exit criteria:** Both stores approve the release and the launch checklist is signed off.

## Post-launch direction

Only after the initial release is stable should the project evaluate:
- Additional racing disciplines and championships.
- Expanded open-world locations and lifestyle systems.
- More sophisticated physics and race strategy.
- More advanced team ownership and delegation.
- Cloud saves or online features.
- PC/Steam port.
- Optional monetisation.

Post-launch monetisation is not approved by this roadmap. Any proposal must preserve fair progression and receive separate approval.

## Milestone governance

At the end of every phase, publish:
- What was completed.
- What changed from the plan.
- Tests and evidence.
- Known issues and risks.
- Cost and quota impact.
- Decisions needed.
- Recommendation: proceed, revise or pause.

Do not start the next major phase automatically.
