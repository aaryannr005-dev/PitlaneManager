# Pitlane Manager: Phase 1 Design Summary

**Status:** Consolidated draft for owner review  
**Phase:** 1 — Game Design Specification  
**Project stage:** Planning/pre-production; no gameplay code or engine selected.

## 1. Purpose
This document joins the eight design packages into one navigable V1.0 baseline. It does not override package details or convert proposals into approved decisions.

## 2. Authoritative V1.0 boundaries
- Mobile-first single-player Driver Career; Android and iOS intended, Android first for real-device testing.
- PC/Steam deferred.
- Free release with no ads or IAP initially.
- Karting and fictional OW4 only; four original fictional circuits; dry-weather baseline.
- Compact town, basic team management and foundational living world.
- Separate playable Team Principal Career excluded.
- One Credits denomination; each save has an independent economy.
- No engine/architecture selected.
- Development availability approx. 1–3 hours/week.

## 3. Eight package map
| Package | File | Responsibility |
|---|---|---|
| 01 Core Career Loop | `CAREER_DESIGN.md` | Start routes, calendar, weekend, contracts, reputation, championships, retirement |
| 02 Driving and Racing | `DRIVING_AND_RACING.md` | Controls, handling, sessions, scoring, simulation, circuits |
| 03 Driver Progression | `DRIVER_PROGRESSION.md` | Attributes, backgrounds, training, form, development |
| 04 Economy Design | `ECONOMY_DESIGN.md` | Credits, ledgers, income, expenses, contracts, balancing |
| 05 Team Management | `TEAM_MANAGEMENT.md` | Seats, contracts, sponsors, upgrades and team boundaries |
| 06 Living Motorsport World | `LIVING_WORLD.md` | Calendar, AI careers, transfers, news and inbox |
| 07 Lifestyle and Town | `LIFESTYLE_DESIGN.md` | Town, home, vehicles, activities and NPC recognition |
| 08 Art Direction and Content | `ART_DIRECTION.md` | Visual identity, asset pipeline, originality, UI/audio/performance |
Acceptance checklist: `ACCEPTANCE_CRITERIA.md`.

## 4. Career and racing baseline
Standard Driver Career begins in Karting. Karting targets six rounds; OW4 targets eight. Promotions are opportunity-driven through scouting, applications and selection, not guaranteed by a title. Weekend sequence: preparation, practice, one timed qualifying, race, press conference, results. Karting may be simplified. Player can drive or simulate.

Karting grid: 16 entries, seven conventional two-driver teams and two separate independent privateers. OW4 grid: 20 entries, ten conventional teams. OW4 points use the approved 2026 F1 GP scale with no fastest-lap bonus. Karting scoring and privateer classification still require owner decisions.

## 5. Driving and progression
Core V1.0 driving includes acceleration, braking, steering, traction, basic dry tyre grip/wear and first-/third-person cameras. Karting and OW4 must feel different. Advanced weather, deep setup, complex damage and other disciplines are deferred.

The progression draft proposes Pace, Qualifying, Racecraft, Overtaking, Defending, Consistency, Tyre Management, Technical Feedback and Concentration. A 1–100 scale is proposed, not approved. Wet-weather/endurance attributes are deferred. Budding, naturally talented and hardworking backgrounds remain the starting concepts. Training is optional; the previously discussed four-opportunity ceiling remains a proposal.

## 6. Economy and teams
Credits is the single currency denomination. The draft recommends separate personal and team ledgers. Exact balances, salaries, rewards, prices and expense rules remain open. V1.0 team management is limited to contracts, sponsorship, teammate/seat decisions, basic team health and a small upgrade set. No full owner career, staff tree or insolvency simulation.

## 7. Living world
Calendar advancement is player-controlled. Relevant AI events process when time advances. AI drivers may develop, transfer, lose seats and retire; teams recruit/replace drivers. News/inbox derives from actual world events. Focus on active championship drivers and a bounded candidate pool.

## 8. Lifestyle
One compact fictional town, basic home, limited meaningful locations, walking and potentially personal-car driving. Career functions remain accessible through the hub. NPC recognition uses unified Reputation. Business ownership and deep property investment are deferred.

## 9. Art and content
Graphics-first priority is confirmed, balanced against mobile performance. Draft recommends grounded stylised realism, original fictional identities, a few polished vehicles/circuits, scalable settings and an asset provenance/licensing register. Final style, orientation, quality tiers and asset pipeline remain open pending benchmark and owner review.

## 10. Key unresolved owner decisions
1. Karting points table and privateer classification.
2. Final attributes, rating scale and training/development pace.
3. Starting Credits, salaries, rewards, expenses and transfer rules between ledgers.
4. Team upgrade count and sponsor obligation depth.
5. AI candidate pool, transfer windows, age/retirement rules.
6. Final town locations and personal-car feature depth.
7. Art style, screen orientation and supported device tiers.
8. Remaining open items in each package.

## 11. Phase 2 handoff
Compare Unity URP, Unreal and Godot through evidence. Benchmark a fictional vehicle, small circuit, asphalt/kerbs, scenery, daylight/shadows and follow camera. Measure editor responsiveness, frame time, CPU/GPU, RAM/VRAM, build size, heat and real Android performance. No engine installation, paid asset or major implementation without explicit approval.

## 12. Phase 1 status
All eight packages and the acceptance checklist have been drafted and consolidated. Phase 1 is not formally closed until the owner reviews proposals, resolves or explicitly defers remaining decisions, updates the decision log and approves the baseline. No implementation or technical benchmark is claimed.