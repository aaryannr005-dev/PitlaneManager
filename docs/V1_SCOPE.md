# Version 1.0 Scope

**Scope direction:** Balanced  
**Status:** Owner-approved baseline; detailed design remains for Phase 1  
**Project:** Pitlane Manager (working title)

This document defines the intended boundaries of the first public release. The long-term vision remains broader. A feature described as "foundational" or "basic" must still be coherent and enjoyable, but does not imply a fully simulated or highly detailed implementation.

## 1. Product and platform

- Intended initial platforms: Android and iOS.
- Development and real-device testing priority: Android first.
- PC/Steam: deferred.
- Single-player-first; multiplayer is not a V1.0 requirement.
- Free release with no advertisements or in-app purchases initially.
- No engine has been selected.
- Multiple independent career saves, each with its own world state and progression.

## 2. Motorsport

### Included baseline
- Karting.
- Fictional Open Wheel 4 (OW4), as the first professional single-seater step.
- Four original fictional circuits.
- Dry-weather racing initially.
- Core acceleration, braking, steering and traction.
- Basic tyre grip and wear.
- First-person and third-person driving cameras.
- Accessible driving assists, with an arcade-to-more-realistic direction.
- The ability to drive races or simulate them.
- Basic AI competitors and coherent race results.

### Deferred or reduced
- Open Wheel 3, 2 and 1.
- Electric open-wheel, oval, GT, prototype and endurance categories.
- Wet weather and advanced dynamic track conditions.
- Advanced tyre temperature/compound simulation, detailed aerodynamics, complex setup engineering and deep pit strategy.
- Large numbers of circuits and extensive vehicle rosters.

## 3. Driver career

### Included baseline
- A complete driver-career progression loop.
- Multiple driver starting backgrounds: budding, naturally talented and hardworking concepts.
- Driver attributes and development through racing and limited training.
- Race events, results, standings and career progression.
- Reputation and opportunities.
- Basic applications, scouting, contracts and sponsorship opportunities where needed for progression.
- A meaningful progression path from karting towards OW4.

### To define in Phase 1
- Final driver attribute list and balancing.
- Race-weekend session structure.
- Training activity count and limits.
- Contract terms and negotiation depth.
- Progression pace, rewards and eligibility rules.
- How much of the driver retirement/manager transition is included at launch.

## 4. Team management and career routes

### Included baseline
- Basic team-management features that support the driver career.
- Team identity and a limited set of management decisions.
- Basic contracts and sponsorship.
- A small set of upgrades or team-development choices.
- Understandable income and operating expenses.

### Confirmed V1.0 boundary
A separate, fully playable Team Principal career is **not included in V1.0**. The first release focuses on the Driver Career, with basic team-management features available within that experience. A separate Team Principal career remains a possible later update and must be designed and approved separately.

Advanced staff management, multiple team ownership, delegated team principals, deep facilities, complex corporate structures and large-scale team operations are later ambitions.

## 5. Credits economy

- Use one shared Credits currency system across all career modes at launch.
- Working currency name: Credits (CR); final presentation may change.
- Credits are earned through gameplay. No real-money currency purchases in V1.0.
- Potential V1.0 sources include race rewards, championship results, contracts and sponsorship.
- Potential V1.0 expenses include entry/equipment costs, training and basic team operating costs.
- Separate personal and team accounting may be used while retaining the same currency denomination.
- Independent currency systems for different career modes are deferred to a possible later update.
- Starting balances, prices, rewards, transaction types and balancing are Phase 1 design work.

## 6. Lifestyle and exploration

### Included baseline
- One compact fictional town.
- A limited walkable and drivable area.
- Basic player movement and personal-car driving.
- A small number of meaningful locations.
- A basic home or living space.
- A few optional activities and simple reputation-aware interactions.

### Deferred
- A large seamless open world.
- Multiple cities or regions.
- Deep property investment and customisation.
- Extensive NPC schedules and dialogue.
- A broad business ownership and management simulation.
- Large collections of personal vehicles and activities.

Lifestyle should enrich the career, not become a compulsory grind.

## 7. Living world

### Included baseline
- Foundational AI driver/team changes.
- Basic recruitment, transfers or seat changes where practical.
- Championship standings that update as events occur.
- A basic calendar, news and inbox system tied to actual world events.

### Deferred
- Deep independent financial simulation for every AI team.
- Highly detailed personalities and relationships for every NPC.
- Large-scale multi-category market simulation.
- Complex world-wide economic modelling.

## 8. Visual and audio direction

- Graphics-first priority: believable, high-quality 3D vehicles, circuits, materials, lighting and environments.
- Visual quality must be balanced against sustained performance, heat, battery and memory on supported phones.
- The final art style, target fidelity, asset pipeline and minimum device targets are not yet approved.
- Prefer a small number of polished original or properly licensed assets over a large quantity of inconsistent content.
- Do not use unlicensed real-world motorsport branding, logos, liveries, vehicles, tracks, music or commercial databases.

## 9. Explicit non-goals for V1.0

- A separate playable Team Principal career.
- Multiplayer or online racing.
- PC/Steam release.
- Every long-term racing discipline.
- A giant open world.
- Advanced team-owner simulation and multiple-team empire management.
- Independent currency systems per career mode.
- Real-money purchases, advertisements or pay-to-win mechanics.
- A fixed release date before technical feasibility and production capacity are demonstrated.

## 10. Production constraints and risks

- Expected development availability is approximately 1–3 hours per week.
- Current development machine: Dell Inspiron 14 5491 2-in-1, 10th-generation Intel Core i7, 16 GB RAM, NVIDIA MX230 and SSD. Exact CPU, VRAM, driver and thermal details require verification.
- The laptop may constrain editor responsiveness, 3D asset creation and iteration speed. Benchmark rather than assume.
- Original high-quality 3D vehicles, circuits, environments, animation, audio and UI are a major production workload.
- Android and iOS are intended initial platforms. iOS requires a viable Mac/Xcode workflow and up-to-date publishing/account cost research.
- No total project budget or release date has been approved.
- Paid assets, subscriptions, services, APIs and publishing costs require explicit approval.

## 11. Scope-change rule

Any proposed addition to V1.0 must identify:
1. Player value.
2. Development and content-production effort.
3. Technical and mobile-performance impact.
4. Dependencies and risks.
5. What will be reduced or deferred to make room.

The project owner approves all material scope changes. When in doubt, protect the complete core career loop and the quality of the driving experience.
