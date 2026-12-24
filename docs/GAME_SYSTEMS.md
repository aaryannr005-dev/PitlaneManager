# Game Systems

This document is the initial systems map. It describes proposed responsibilities and dependencies, not a final software architecture. The engine and implementation technology remain undecided.

## 1. System map

| System | Responsibility | Main dependencies |
|---|---|---|
| Save and profile | Multiple independent saves, settings, career identity, backups | Data model, persistence |
| World clock and calendar | Days, weeks, seasons, event scheduling | Save state, event system |
| Career state | Driver/owner status, career history, retirement transition | Save, calendar, economy |
| Driver attributes | Skills, development, potential and experience | Training, race results |
| Vehicle and physics | Vehicle configuration, handling, assists and damage | Vehicle data, input, track |
| Race event | Sessions, rules, grid, results and penalties | Physics or race simulation, AI |
| Race simulation | Resolve non-driven races using driver/team/car/event factors | Attributes, vehicle, strategy |
| AI drivers and teams | Independent careers, decisions, transfers and retirements | Calendar, contracts, race results |
| Team operations | Team identity, entries, facilities, staff and objectives | Economy, contracts, events |
| Contracts and market | Driver/staff offers, negotiation, terms and expiry | Reputation, finances, AI |
| Economy and ledger | Shared Credits currency, income, expenses, balances and transactions | All purchasable systems |
| Sponsorship | Sponsor offers, obligations, payouts and reputation | Team/driver reputation, calendar |
| Reputation and respect | Public standing, trust, recognition and opportunities | Results, conduct, activities |
| Lifestyle | Homes, personal cars, businesses and lifestyle rating | Economy, world, reputation |
| Open world | Walkable/drivable town, locations, NPCs and interactions | Player profile, vehicles, world |
| News and inbox | Event-driven messages and summaries | World events, career, AI |
| Training activities | Limited minigames and attribute improvement | Driver attributes, calendar |
| Progression and unlocks | Eligibility, category access, milestones and opportunities | Career, reputation, contracts |
| Audio, UI and accessibility | Presentation, controls, settings and feedback | Shared game state |

## 2. Core data concepts

The eventual data model should represent at least:
- Save slot and save version.
- Player identity, career route and background.
- Current date, season and calendar events.
- Drivers, attributes, experience and career history.
- Teams, ownership, staff and delegated team principals.
- Vehicles, categories, setups and condition.
- Championships, circuits, event formats and results.
- Contracts, clauses, expiry dates and obligations.
- Sponsors, agreements and payments.
- Credits balances and financial ledgers.
- Properties, personal vehicles and businesses.
- Reputation, respect, lifestyle rating and relationships.
- News, inbox messages, objectives and world events.

Use stable identifiers for entities. Avoid relying on display names as unique identifiers.

## 3. Economy design principles

- **Credits (CR)** is the working name for the primary in-game currency. The final name, icon and presentation can be decided during detailed design.
- Version 1.0 uses one shared currency system across all career modes. Independent currency systems for different career modes are deferred to a possible later update.
- Each save retains its own world state and progression. Shared currency means the same currency rules and denomination are used, not that balances are shared between separate save files.
- Personal and team/business accounting may use separate balances or ledgers while still using Credits. This is an accounting distinction, not a second currency.
- Potential income sources include race rewards, championship results, contracts, sponsorship and business revenue as those systems are introduced.
- Potential expenses include entry fees, equipment, training, travel, team operations, facilities and lifestyle purchases as those systems are introduced.
- Every transaction should be recorded with a source, destination, amount and reason.
- Income and expenses must be understandable to the player.
- Respect/reputation is earned, not directly bought.
- Businesses can produce recurring revenue but also carry operating costs and risk.
- Version 1.0 has no real-money purchases or advertisements. Credits are earned through gameplay.
- Exact rewards, prices, starting balances, progression pacing and anti-exploit rules require Phase 1 design and later balancing.

## 4. Race outcome principles

Driven races should reflect player inputs and vehicle behaviour. Simulated races should use a consistent outcome model based on relevant factors such as:
- Driver attributes and current form.
- Vehicle performance and reliability.
- Team capability and upgrades.
- Circuit and category characteristics.
- Weather and track conditions.
- Setup and strategy.
- Incidents, consistency and controlled randomness.

No single statistic should guarantee victory. The system should produce explainable outcomes and be testable through repeatable scenarios.

Manual driving should earn somewhat greater rewards than simulation, but simulation remains a valid progression path. Exact reward differences require playtesting.

## 5. Vehicle physics principles

Target believable, skill-based handling rather than claiming professional-grade engineering accuracy. Candidate features:
- Tyre grip, wear, temperature and compound behaviour.
- Braking, traction and weight transfer.
- Suspension and vehicle balance.
- Aerodynamic effects where relevant.
- Powertrain characteristics, including electric energy deployment where relevant.
- Weather and track surface effects.
- Category-specific handling and rules.
- Configurable driving assists and camera options.

The V1.0 baseline prioritises core handling, basic tyre grip and wear, and dry-weather racing. More advanced physics and environmental effects can be added after the core model is proven.

Physics should be developed and validated by vehicle category. A kart, oval stock car, GT car and high-downforce prototype should not feel identical.

## 6. Living-world simulation

Use a controlled simulation of relevant drivers, teams, contracts and events. Not every NPC needs full simulation at all times. The implementation should prioritise meaningful world changes and mobile performance.

The V1.0 baseline aims for foundational AI driver/team changes and event-driven news. Advanced multi-season economics and deep independent AI management can grow later.

World events should produce structured facts that can be used by the news/inbox system. Avoid disconnected random news.

## 7. Mobile-first open world

The first explorable town should be compact and purposeful. The balanced V1.0 baseline targets one small area with a few meaningful locations, walking and driving, and limited optional activities.

Prioritise:
- Stable performance on supported mobile devices.
- Short travel distances and optional activities.
- Responsive UI for touchscreens.
- Streaming or loading strategies appropriate to the selected engine.

Do not begin with a huge seamless open world. Prove one small area first.

## 8. Save integrity and compatibility

- Multiple saves must remain isolated.
- Important progress should be saved safely and predictably.
- Save data needs versioning and migration plans.
- Never silently discard a player's save after an update.
- Test interrupted saves, corrupted data handling and migration between versions.
- Cloud saves are a possible future feature, not an initial dependency.

## 9. Privacy and online services

Prefer local-first functionality where practical. Before introducing accounts, analytics, telemetry, cloud saves, multiplayer or external AI services, document the data collected, purpose, retention, security and applicable consent requirements. Do not upload player data or user files to third-party services without an approved reason and clear disclosure.

## 10. Performance and scalability

Mobile performance is a design constraint from the beginning. Profile representative devices early. Use scalable quality settings, controlled AI simulation, efficient assets and bounded world complexity. Do not assume high-end PC performance is representative of mobile performance.

## 11. Major dependencies

A sensible dependency order is:
1. Save model, calendar and data definitions.
2. One controllable vehicle and a test circuit.
3. Basic race event and results.
4. Driver attributes and race simulation.
5. One complete driver career loop.
6. Contracts, basic team management and Credits economy.
7. AI world simulation and dynamic news.
8. A small open-world slice.
9. Additional disciplines and expanded content.

This is a proposed order and will be refined after engine evaluation and prototype results.
