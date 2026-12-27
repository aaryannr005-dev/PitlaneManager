# Product Roadmap

The roadmap is milestone-based, not date-based. No release date is promised. Each phase ends with a review and an explicit decision to proceed, revise or pause.

## Guiding strategy

Preserve the full three-pillar vision while proving a small, coherent experience first. The selected V1.0 direction is **Balanced**: two racing categories, a complete driver career, basic team management, a compact lifestyle area and a foundational living AI world.

The project owner's visual priority is **graphics-first**. Visual quality and believable 3D vehicles/environments are major priorities, while mobile performance, heat, battery and device compatibility remain hard constraints.

## Phase 0 — Vision and project foundation
**Status: Complete.**

**Outcome:** A clear, version-controlled project definition and owner-approved first-release baseline.

- Established the vision, gameplay pillars, systems map, roadmap, project rules and decision log.
- Recorded the balanced V1.0 scope and its exclusions.
- Recorded development constraints, platform intentions, visual priority and economy direction.
- Confirmed a Driver Career as the V1.0 career route; a separate Team Principal career is deferred.
- Confirmed one shared Credits currency system across career modes initially.
- Marked decisions as confirmed, proposed, deferred or undecided.

## Phase 1 — Game design specification
**Status: Design packages merged; formal owner review/approval remains the baseline gate.**

**Outcome:** A detailed but prioritised game design document.

- Define the complete V1.0 driver-career loop and race-weekend structure.
- Define driver backgrounds, attributes, development and training limits.
- Specify karting and Open Wheel 4 vehicles, race formats, circuits and progression.
- Detail driving controls, assists, simulation outcomes and reward differences.
- Design the shared Credits economy, transaction types, contracts, sponsors and reputation.
- Define the minimum useful team-management feature set within Driver Career.
- Define the compact town, locations, activities and lifestyle progression.
- Specify foundational AI driver/team behaviour, calendar, news and inbox.
- Define art direction, content-production approach and realistic asset requirements.
- Separate V1.0 requirements from later ambitions and write acceptance criteria.

**Exit criteria:** Owner reviews and approves the merged design baseline; remaining proposals are accepted, revised or explicitly deferred.

## Phase 2 — Unity technical foundation and validation
**Status: In progress. Unity selected by the project owner.**

**Outcome:** A reproducible, validated Unity foundation for mobile-first development.

- Use Unity as the selected engine; Unreal and Godot are no longer active candidates.
- Evaluate Unity 6.7 LTS as the starting editor release.
- Validate Universal Render Pipeline (URP) as the mobile-first rendering pipeline.
- Verify the development laptop's exact CPU, GPU/VRAM, driver, Windows version, storage and thermal condition.
- Install Unity and Android modules only when the owner initiates/approves installation.
- Define the Unity project folder, asset organisation, Git ignore rules, visible meta files and text serialization.
- Create a small, controlled test scene with one fictional vehicle, a circuit section, lighting, camera and basic controls.
- Measure Editor responsiveness, import/shader compilation, CPU/GPU/RAM/VRAM use, frame time and thermal behaviour.
- Build and test on at least one real Android device; emulator-only testing is insufficient.
- Document Android build workflow, iOS/Mac/Xcode constraints, package compatibility, costs and risks.
- Record the evidence and obtain owner approval of the technical baseline.

**Current recommendations:** Unity 6.7 LTS for evaluation; URP as the initial rendering candidate; C# for gameplay and systems code. These recommendations do not imply that installation or benchmarking has happened.

**Exit criteria:** Unity opens reliably; the chosen URP test project runs; a test scene is committed to GitHub; an Android development build runs on a real device; performance evidence and limitations are recorded; the owner approves the technical foundation.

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

**Exit criteria:** Driving is responsive, understandable, stable and performant enough to continue.

## Phase 5 — Race event and simulation
**Outcome:** A complete race event that can be driven or simulated.

- Implement event sessions, grid, rules, timing and results.
- Add basic AI opponents.
- Build a deterministic or controllably seeded simulation model.
- Compare driven and simulated outcomes.
- Add initial strategy, tyres and incidents where feasible.

**Exit criteria:** Repeatable test events produce coherent results and can be completed in both modes.

## Phase 6 — First complete driver career loop
**Outcome:** A playable driver career from creation through several events and meaningful opportunities.

- Multiple independent save slots.
- Driver background and initial attributes.
- Karting progression and transition opportunities into Open Wheel 4.
- Calendar, event preparation and race events.
- Driver development and bounded training activities.
- Results, Credits rewards, reputation and contract opportunities.
- Basic career history and retirement placeholder.

**Exit criteria:** A player can start, progress, save, quit and resume a coherent driver career.

## Phase 7 — Basic team management and shared economy
**Outcome:** Team-management features support the driver career and the shared Credits economy works reliably.

- Basic team identity and management.
- Driver/team contracts and sponsorship agreements.
- Personal and team financial ledgers using Credits.
- A limited set of upgrades and operating costs.
- Understandable income, expenses and transaction history.
- Financial warnings and basic balancing.

**Exit criteria:** The included team features and economy function coherently without broken transactions or obvious exploits.

## Phase 8 — Foundational living world and career depth
**Outcome:** The world changes independently of the player.

- Basic AI driver development, transfers and seat changes.
- Basic team recruitment and performance changes.
- Scouting, applications and selection opportunities.
- Dynamic news, inbox and objectives.
- Seasonal progression and rivalries at an achievable scale.
- Finalise driver retirement and manager-continuation rules if included.

**Exit criteria:** The world produces believable, explainable changes that support the player's career.

## Phase 9 — Compact lifestyle and open-world slice
**Outcome:** One compact, useful explorable town.

- Walkable/drivable area.
- Basic personal-car ownership and driving.
- A small number of meaningful locations.
- A basic home and limited lifestyle progression.
- NPC recognition and optional interactions.
- A small number of optional activities.
- Business ownership is deferred unless later scope and production capacity justify it.

**Exit criteria:** The town adds value to the career and performs reliably on target mobile devices.

## Phase 10 — Content expansion and integration
**Outcome:** A coherent balanced first-release product.

- Complete the four fictional circuits and initial karting/OW4 content.
- Integrate menus, settings, tutorials, audio and accessibility.
- Balance progression, difficulty, rewards and event pacing.
- Integrate the driver career, team management, shared economy, living world and town.
- Ensure the three pillars reinforce each other.

**Exit criteria:** The approved V1.0 feature set is complete and internally consistent.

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
- Confirm current store fees, iOS Mac/Xcode access and publishing logistics.
- Submit Android and iOS builds for review.
- Prepare crash monitoring and a support/patch process.
- Launch only after explicit release approval.

**Exit criteria:** Required store approvals are received and the launch checklist is signed off.

## Post-launch direction

Only after the initial release is stable should the project evaluate:
- Additional racing disciplines and championships.
- A separate full team-principal career.
- Expanded open-world locations and lifestyle systems.
- More sophisticated physics and race strategy.
- Advanced team ownership, staff and delegation.
- Independent currency systems for different career modes.
- Cloud saves or online features.
- PC/Steam port.
- Optional monetisation.

Post-launch monetisation is not approved by this roadmap. Any proposal must preserve fair progression and receive separate approval.

## Production constraints and risks

- Current expected development availability is approximately 1–3 hours per week. Scope and milestones must be sized accordingly; dates should not be promised.
- Current development laptop: Dell Inspiron 14 5491 2-in-1, 10th-generation Intel Core i7, 16 GB RAM, NVIDIA MX230 and SSD. Exact CPU, GPU memory, driver and thermal condition remain to be verified.
- Graphics-first quality is a priority, but the current laptop and mobile targets may constrain asset complexity and iteration speed.
- High-quality 3D vehicles, circuits, environments, animations, audio and UI are a major content-production workload. Prefer a small number of polished original/licensed assets over a large quantity of mediocre content. Asset purchases require approval.
- Android and iOS are intended launch platforms. iOS development and publishing require a viable Mac/Xcode workflow and current account/fee research before a launch commitment.
- No numerical total development budget or release date has been approved.
- No paid tools, assets, services, accounts or subscriptions may be purchased without explicit approval.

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
