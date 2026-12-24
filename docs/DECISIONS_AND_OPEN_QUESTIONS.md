# Decisions and Open Questions

This is the project's decision log and uncertainty register. Update it whenever a material decision is made. Do not silently convert a proposal into a confirmed decision.

## Status labels

- **Confirmed:** Explicitly chosen by the project owner.
- **Proposed:** Recommended, but not yet approved.
- **Undecided:** Requires research or discussion.
- **Deferred:** Deliberately postponed.

## Confirmed direction

| Topic | Decision |
|---|---|
| Project identity | Pitlane Manager is the current working title |
| Product | Motorsport career, management and lifestyle simulator |
| Core pillars | Motorsport; Career and business; Lifestyle and exploration |
| Initial platforms | Android and iOS are the intended initial platforms; Android is the first planned real-device benchmark target |
| PC/Steam | Deferred; not part of initial development focus |
| Release monetisation | Version 1.0 intended to be free, with no ads or in-app purchases |
| Career saves | Multiple independent saves |
| Career routes | Driver and team principal/owner |
| Driver backgrounds | Different starting profiles, including budding, naturally talented and hardworking concepts |
| Race participation | Players can drive or simulate races |
| Simulation rewards | Simulation rewards should be somewhat lower, but the difference should be modest |
| Camera | First-person and third-person options |
| Team ownership | Players may own multiple teams |
| Delegation | Owners may hire contracted team principals to manage individual teams |
| Career retirement | Retired drivers may continue the save as managers or preserve their driver legacy |
| World simulation | AI drivers and teams should evolve independently |
| Lifestyle | Houses, personal cars, businesses and activities can affect lifestyle and/or finances |
| Respect | Can be earned through achievements, conduct and activities such as charity |
| Calendar | Time progresses through days, weeks and seasons |
| Open world | Small explorable starting town, with walking and personal-car driving |
| Recognition | NPC recognition should respond to the player's reputation |
| Driving direction | Realistic-feeling physics are desired, with arcade and realistic settings |
| Visual priority | Graphics-first: visual quality and believable 3D vehicles/environments are a very high priority; mobile performance remains essential |
| Multiplayer | Undecided |

## Proposed principles

These are working recommendations, not final commitments:
- Build a compact vertical slice before expanding content.
- Use one shared cross-platform codebase if engine research supports it.
- Keep the initial experience single-player-first and avoid online dependencies.
- Make simulation a legitimate progression path.
- Use a small open-world area with purposeful locations.
- Keep the economy understandable and record transactions.
- Keep the first release scope smaller than the ultimate vision.
- **Preliminary engine frontrunner:** Unity with the Universal Render Pipeline (URP), because it appears to offer a promising balance of mobile-oriented rendering features and development demands on the currently available laptop. This is a research recommendation only, not an engine selection.

## Open product questions

### Career and progression
- Can a player change from driver to owner before formal retirement?
- What exactly carries over when a driver retires and continues as a manager?
- Can a player-created owner also drive, or are career routes distinct?
- How are driver potential, development rates, form and personality represented?
- What are the final attribute list and training limits?

### Racing
- Which one discipline is the best first playable prototype?
- Which categories and championships are essential for version 1.0?
- What race formats, weekend structures and rules are required?
- How much manual driving content is expected in the first release?
- What is the target realism level for physics and damage?
- How should assists, difficulty and reward scaling work?

### Team and business
- How many teams can a player own at once?
- What decisions remain with the owner after hiring a team principal?
- How detailed should staff, facilities, contracts and sponsor obligations be?
- How should insolvency, debt and recovery work?
- Can teams be sold, merged or closed?

### Lifestyle and world
- What locations are essential in the first town?
- How deep should walking and NPC interaction be?
- Which personal car activities are supported?
- How should lifestyle rating influence opportunities without becoming pay-to-win?
- How much of the town is available in the first release?

### Technology and production
- Which engine best supports graphics-first 3D, mobile performance and the available development hardware?
- Does Unity URP provide the best balance compared with Unreal Engine and Godot in a representative prototype?
- What minimum and recommended Android devices should be targeted?
- What Mac/Xcode access is available for iOS builds and publishing?
- What is the actual budget for assets, hardware, developer accounts and services?
- What development time and content scope are realistic?
- What save backup and cloud-save strategy, if any, is needed?

### Commercial and release
- Which countries and languages are included at launch?
- What age rating and privacy disclosures will be required?
- What support and update process can be maintained?
- Will any post-launch monetisation be considered? No decision has been made.

## Deferred decisions

- Multiplayer and online racing.
- PC/Steam port.
- Post-launch advertisements or in-app purchases.
- Cloud saves and online accounts.
- Final game title, branding and trademark clearance.
- Final engine and architecture.
- Exact version 1.0 content list and release date.

## Change log

| Date | Change |
|---|---|
| 2026-12-24 | Initial project direction and confirmed decisions recorded. |
| 2026-12-24 | Graphics-first visual priority recorded; Unity URP added as a preliminary research frontrunner only. |
