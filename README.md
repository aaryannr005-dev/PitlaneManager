# Pitlane Manager

> Working title. A mobile-first motorsport career, management and lifestyle simulator.

Pitlane Manager is a single-player-first game concept built around three connected pillars:

1. **Motorsport** — drive or simulate races, develop drivers and compete across fictional racing disciplines.
2. **Career and business** — build a career in motorsport, manage teams, negotiate contracts, earn reputation and grow a racing organisation.
3. **Lifestyle and exploration** — own homes and personal cars, explore a compact living world and experience life beyond competition.

The intended initial platforms are **Android and iOS**, with Android prioritised for early real-device testing. PC/Steam is deferred. Version 1.0 is intended to be free, with no advertisements or in-app purchases.

## Start here

- [Game vision](docs/GAME_VISION.md)
- [V1.0 scope](docs/V1_SCOPE.md)
- [Core gameplay](docs/CORE_GAMEPLAY.md)
- [Game systems](docs/GAME_SYSTEMS.md)
- [Product roadmap](docs/PRODUCT_ROADMAP.md)
- [Project rules](docs/PROJECT_RULES.md)
- [Decisions and open questions](docs/DECISIONS_AND_OPEN_QUESTIONS.md)
- [Engine research and validation](docs/ENGINE_RESEARCH.md)
- [Unity technical foundation](docs/UNITY_TECHNICAL_FOUNDATION.md)

## Project status

| Area | Status |
|---|---|
| High-level vision and three pillars | Established |
| V1.0 direction | Balanced scope selected; see V1.0 scope |
| Phase 0 | Complete |
| Phase 1 | Design specification merged; owner review/approval remains the formal baseline gate |
| Engine | **Unity selected by the project owner** |
| Rendering pipeline | URP recommended; hardware validation pending |
| Editor version | Unity 6.7 LTS recommended for evaluation; installation not yet verified |
| Technical benchmark | Phase 2 in progress; no laptop or Android benchmark has been run |
| Gameplay code | Not started |
| Publishing | Not started |

## V1.0 at a glance

The balanced baseline is intended to include:
- Karting and fictional Open Wheel 4.
- Four fictional circuits and dry-weather racing initially.
- Core driving, basic tyre grip and wear, first-person and third-person cameras.
- Driven races and race simulation.
- A complete driver-career progression loop.
- Basic contracts, sponsorship and team management within the driver career.
- One compact explorable town with a limited lifestyle feature set.
- A foundational living AI motorsport world.
- One shared Credits currency system across career modes.

A separate playable Team Principal career is **not included in V1.0**. It remains a possible later addition. See [V1.0 scope](docs/V1_SCOPE.md) for boundaries and exclusions.

## Working principle

Build a coherent, enjoyable and technically achievable game in small verified stages. Preserve the long-term vision, but do not attempt to implement every feature in the first release. Unity is the selected engine; renderer, architecture and performance targets must be validated before production development. See [Project Rules](docs/PROJECT_RULES.md) for approval, cost, quality and AI-agent boundaries.
