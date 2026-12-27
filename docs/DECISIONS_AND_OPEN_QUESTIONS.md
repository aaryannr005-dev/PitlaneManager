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
| Career saves | Multiple independent saves, each with its own world state and progression |
| Career routes | V1.0 includes Driver Career only; a separate playable Team Principal career is deferred to a later update |
| Driver backgrounds | Different starting profiles, including budding, naturally talented and hardworking concepts |
| Race participation | Players can drive or simulate races |
| Simulation rewards | Simulation rewards should be somewhat lower, but the difference should be modest |
| Camera | First-person and third-person options |
| Team ownership | Players may own multiple teams in the long-term vision |
| Delegation | Owners may hire contracted team principals to manage individual teams in the long-term vision |
| Career retirement | Retired drivers may continue the save as managers or preserve their driver legacy; detailed transition rules remain open |
| World simulation | AI drivers and teams should evolve independently in the long-term vision |
| Lifestyle | Houses, personal cars, businesses and activities can affect lifestyle and/or finances |
| Respect | Can be earned through achievements, conduct and activities such as charity |
| Calendar | Time progresses through days, weeks and seasons |
| Open world | Small explorable starting town, with walking and personal-car driving |
| Recognition | NPC recognition should respond to the player's reputation |
| Driving direction | Realistic-feeling physics are desired, with arcade and realistic settings |
| Visual priority | Graphics-first: visual quality and believable 3D vehicles/environments are a very high priority; mobile performance remains essential |
| V1.0 scope direction | **Balanced** |
| V1.0 racing categories | Karting and fictional Open Wheel 4 |
| V1.0 circuit target | Four fictional circuits |
| V1.0 weather baseline | Dry-weather racing initially |
| V1.0 racing features | Core driving, basic tyre grip/wear, first-person and third-person cameras, and driven or simulated races |
| V1.0 career baseline | A complete driver career with progression and opportunities |
| V1.0 team features | Basic team management, contracts and sponsorship are included within Driver Career |
| V1.0 lifestyle baseline | One compact explorable town with a limited set of lifestyle features |
| V1.0 living world | Foundational AI driver/team changes and event-driven news |
| Currency | One shared Credits currency system across all career modes initially; independent currency systems are deferred to a possible later update |
| Economy fairness | No real-money purchases or ads in V1.0; Credits are earned through gameplay |
| Multiplayer | Not required for V1.0; remains undecided for the long-term product |
| Standard Driver Career start | The standard route begins in karting; alternative established-junior starting scenarios may be offered with different attributes, reputation and finances |
| Career progression | Opportunity-driven progression through scouting, applications and selection trials; promotions are not guaranteed by championship wins |
| Career calendar | Player-controlled calendar advancement; AI world activity continues as time advances; no compulsory daily logins |
| Race weekend | Preparation, practice, one timed qualifying session, race, post-race press conference, then results and progression; karting may be simplified |
| Qualifying | One timed session per category; fastest driver starts first; no elimination qualifying in V1.0 |
| Race-distance targets | Karting approximately 10–15 laps; OW4 approximately 20–25 laps, as initial design targets |
| Season lengths | Karting 6 rounds; OW4 8 rounds |
| Championship structure | Separate Drivers' and Teams' Championships per category; team points aggregate their drivers' results |
| OW4 scoring | 2026 Formula 1 Grand Prix points scale (25-18-15-12-10-8-6-4-2-1); no fastest-lap bonus and no points outside the top 10 |
| Championship tie-break | Most wins, then most second places, third places and subsequent finishing positions |
| Karting grid | 16 drivers: seven conventional two-driver teams (14 drivers), one solo player privateer and one separate independent AI privateer |
| Privateer relationship | Player and AI privateers are separate independent entries, not teammates; no ninth conventional team and no additional grid slots |
| Reputation | One unified overall Reputation score covering standing with teams, sponsors, the public and individuals |
| Contract offers | Multiple simultaneous offers may be compared; player may accept, reject, negotiate or wait, with offers at risk of expiry or withdrawal |
| Contract principles | Salary, duration, bonuses, expectations and sponsorship obligations may be negotiated; leverage depends on reputation, performance and market demand |
| Contract timing | Contracts may be signed during a season; renewals and transfers are expected mostly in the off-season |
| Off-season | Contracts, applications, trials, training, finances, scouting and AI world developments are part of the off-season loop |
| Career rewards | Performance-based Credits and Reputation for results and championship achievements; exact amounts remain for Economy Design |
| AI motorsport world | AI drivers develop or decline; teams recruit, release and replace drivers; competitiveness and championship standings evolve |
| Retirement continuity | Retirement may be voluntary or circumstance-driven; career history is preserved and the save continues; exact manager transition remains open |
| Game engine | **Unity selected by the project owner on 2026-12-27.** Unreal Engine and Godot are no longer active engine candidates. |
| Unity rendering pipeline | URP is the recommended starting candidate for mobile; final selection depends on prototype validation. |
| Unity editor version | Unity 6.7 LTS is recommended for initial evaluation; installation and package compatibility have not yet been verified. |

## Proposed principles

These are working recommendations, not final commitments:
- Build a compact vertical slice before expanding content.
- Use one shared cross-platform codebase.
- Keep the initial experience single-player-first and avoid online dependencies.
- Make simulation a legitimate progression path.
- Use a small open-world area with purposeful locations.
- Keep the economy understandable and record transactions.
- Keep the first release scope smaller than the ultimate vision.
- Use a Unity URP mobile-first rendering approach unless the technical benchmark reveals a material blocker.

## Open product questions

### V1.0 scope and career
- What exact features make the compact town meaningful while keeping production manageable?
- What is the minimum set of AI world changes required for V1.0?

### Career and progression
- Can a player change from driver to owner before formal retirement?
- What exactly carries over when a driver retires and continues as a manager?
- Can a player-created owner also drive, or are career routes distinct?
- How are driver potential, development rates, form and personality represented?
- What are the final attribute list and training limits?

### Racing
- What race formats and weekend structures are required for V1.0?
- What are the final layouts, identities and design requirements for the four circuits?
- What is the target realism level for physics and damage?
- How should assists, difficulty and reward scaling work?
- Which karting and OW4 vehicle models and setup options are essential?
- Which official karting championship scoring system should be used as the reference for the Karting points table?

### Team and business
- What is the minimum V1.0 team-management feature set?
- How detailed should staff, facilities, contracts and sponsor obligations be?
- How should insolvency, debt and recovery work in the long-term economy?
- Can teams be sold, merged or closed?
- How should the two independent Karting privateer entries be represented in the Teams' Championship and team classification?

### Economy
- What are the starting Credits balance, rewards, prices and progression pace?
- Which income and expense types are included in V1.0?
- Should personal and team finances use separate balances/ledgers while sharing Credits?
- How should financial failure and recovery work?

### Lifestyle and world
- What locations are essential in the first town?
- How deep should walking and NPC interaction be?
- Which personal car activities are supported?
- How should lifestyle rating influence opportunities without becoming pay-to-win?
- Are businesses excluded from V1.0 or limited to a very small feature?

### Technology and production
- What exact CPU model and MX230 VRAM configuration does the development laptop have?
- Which Android phone will be used for the first real-device benchmark?
- What minimum Android device and sustained frame-rate target should V1.0 support?
- What Mac/Xcode access is available for iOS builds and publishing?
- What is the actual budget for assets, hardware, developer accounts and services?
- What development time and content scope are realistic?
- What save backup and cloud-save strategy, if any, is needed?
- What visual art direction and asset-production workflow are achievable?
- Does URP meet the project's visual target while remaining stable on the available laptop and Android test device?

### Commercial and release
- Which countries and languages are included at launch?
- What age rating and privacy disclosures will be required?
- What support and update process can be maintained?
- Will any post-launch monetisation be considered? No decision has been made.

## Deferred decisions

- Multiplayer and online racing.
- PC/Steam port.
- Post-launch advertisements or in-app purchases.
- Independent currency systems for different career modes.
- Cloud saves and online accounts.
- Final game title, branding and trademark clearance.
- Final URP configuration and performance budgets.
- Exact prices, rewards, starting balances and economy balance.
- Final art direction and asset sourcing.
- Release date and detailed supported-device list.

## Phase 0 status

**Complete.** The owner approved the Balanced V1.0 baseline and confirmed that V1.0 will include Driver Career with basic team management, but no separate playable Team Principal career. The shared Credits direction, platform intentions, graphics-first priority and production constraints are recorded.

## Phase 1 status

**Design specification merged to main.** Package 01 Core Career Loop was owner-approved. The remaining design packages are merged as a draft specification and still require the formal owner review/approval gate. Karting privateer classification treatment and Karting scoring research remain open.

## Phase 2 status

**In progress.** Unity is selected. Unity 6.7 LTS and URP are the current recommendations for evaluation. No Unity installation, project creation, laptop benchmark or Android build has yet been completed.

## Change log

| Date | Change |
|---|---|
| 2026-12-24 | Initial project direction and confirmed decisions recorded. |
| 2026-12-24 | Graphics-first visual priority recorded; Unity URP added as a preliminary research frontrunner only. |
| 2026-12-24 | Balanced V1.0 baseline recorded: karting, OW4, four circuits, dry-weather start, driver career, basic team management, compact town and foundational living world. |
| 2026-12-24 | Shared Credits currency across career modes confirmed; independent currency systems deferred. |
| 2026-12-24 | Development constraints and production risks recorded. |
| 2026-12-24 | Separate Team Principal career explicitly deferred from V1.0; Phase 0 marked complete. |
| 2026-12-24 | Phase 1 Package 01 Core Career Loop decisions approved and documented; Karting privateer entries confirmed as separate independent entries, with classification treatment left open. |
| 2026-12-27 | Owner selected Unity; URP and Unity 6.7 LTS recorded as recommendations pending hands-on validation. |
