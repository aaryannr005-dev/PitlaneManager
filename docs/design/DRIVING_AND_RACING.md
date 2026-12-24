# Phase 1 Package 02: Driving and Racing

**Status:** Complete design draft for owner review  
**Applies to:** V1.0 Karting and fictional Open Wheel 4 (OW4)

## 1. Design goals
Driving must be responsive and readable on touchscreens, Karting and OW4 must feel distinct, every event must be playable or simulatable, and race outcomes must be explainable. V1.0 prioritises a polished dry-weather experience over broad feature count.

## 2. V1.0 category baseline

| Feature | Karting | OW4 |
|---|---|---|
| Grid | 16 drivers | 20 drivers |
| Structure | 7 two-driver teams + 2 independent privateers | 10 two-driver teams |
| Season | 6 rounds | 8 rounds |
| Race distance target | 10–15 laps | 20–25 laps |
| Weekend | Practice, timed qualifying, final | Preparation, practice, timed qualifying, race |
| Vehicle feel | Lightweight, direct, low aero | Faster single-seater, stronger braking and aero effects |
| Setup | Very limited | Basic controlled choices |

## 3. Weekend structure
**Karting:** event briefing, optional preparation, short practice, one timed qualifying session, one final race, then results/penalties/points/rewards and press conference. Practice may be simplified, but the player needs a chance to learn the circuit.

**OW4:** preparation, practice, one timed qualifying session, race, press conference, results and progression. No elimination qualifying or mandatory sprint race in V1.0.

## 4. Driving model
Target believable, skill-based handling rather than engineering-grade simulation. Core behaviours: throttle, braking, steering, traction, tyre grip, braking stability, weight transfer, basic collision response and tyre wear. OW4 receives modest speed-dependent aerodynamic influence. Karting remains light, agile and direct; OW4 is faster, more planted at speed and more sensitive to braking and aero balance.

Advanced tyre temperature/compounds, detailed suspension, dynamic weather, complex fuel/pit strategy, engineering-grade aero and deep damage are deferred.

## 5. Touch input and camera
Baseline controls: configurable steering, separate throttle/brake, sensitivity and control placement, left/right-handed layout, and optional steering/traction/braking assistance. Tilt and external controllers are candidates, not launch requirements. Provide first-person and third-person cameras; camera selection must not affect physics.

## 6. Assists and difficulty
Use one underlying vehicle model. Proposed presets: Assisted, Balanced and Minimal, with individual toggles where practical. Accessibility assists should not carry undisclosed reward penalties. Difficulty must not secretly alter championship scoring.

## 7. Rules and incidents
V1.0 needs understandable track-limit warnings, proportionate time penalties, basic collision consequences and clear official classifications. Disqualification is reserved for severe violations. Rules must apply consistently to driven and simulated races. Avoid a complex stewarding simulation.

## 8. Tyres and setup
Use one dry tyre specification per category initially. Grip decreases gradually with wear, influenced by driving style and race distance, and condition is visible. The proposed short races do not require mandatory pit stops. OW4 may have a small set of setup presets; Karting remains simpler. Exact parameters await prototype validation.

## 9. Race simulation
Simulation inputs include driver attributes/form, vehicle and team performance, circuit characteristics, setup suitability, tyre condition, grid position, reliability, consistency and controlled randomness. No single statistic guarantees victory. Results should include plausible overtakes and incidents. A concise race summary is required; a full live race viewer is optional if affordable.

Driven and simulated events use the same sporting rules and points. Driven races may receive a modest participation/performance bonus, but simulation remains a valid progression path and the difference must be small.

## 10. Karting points research and proposal
There is no universal karting points table. FIA Karting regulations use championship-specific formats, including points for intermediate qualifying classifications and final phases. Some arrive-and-drive events use separate qualifying-heat and A/B-final scales, which do not map directly to this game's 16-driver, six-round format.

**Proposed table for owner review:** top 10 in each Karting final score 20, 16, 13, 11, 10, 8, 6, 4, 2, 1 respectively. No fastest-lap or qualifying bonus. This is a game-balance proposal, not an official FIA table. OW4 retains the already-approved 2026 F1 Grand Prix scale.

**Privateer proposal:** conventional teams contest the Teams' Championship using their two drivers. Privateers do not create a ninth team or contribute to conventional team totals. A separate Privateer Cup could recognise their results. Owner decision remains open.

## 11. Circuits and content
Four original fictional circuits. Each needs a distinct identity, readable racing line/braking references, safe runoff/barriers, defined layout/lap length and a mobile-friendly asset plan. Circuit geometry, names and visual assets must be original or licensed, not copied from real tracks.

## 12. Acceptance tests
- Complete a race in both categories.
- Drive or simulate every event.
- Karting and OW4 handling is measurably distinct.
- Qualifying determines grid order.
- Penalties alter official results consistently.
- Tyre wear has a visible effect.
- Both cameras work without altering vehicle behaviour.
- Results update correct standings.
- Simulated races use the same sporting rules and points.

## 13. Open decisions
Final Karting points/privateer classification; race lengths per circuit; touch layout and tilt/controller support; assist list/reward interaction; damage and retirement depth; tyre wear curve/setup options; live race viewer depth; final circuit layouts and category use.

## 14. Research references
- FIA Karting 2026 Specific Prescriptions: https://www.fiakarting.com/sites/default/files/2026-02/4.2_Pr%C3%A9pa%20PS2026.pdf
- 2026 FIA Karting Arrive & Drive Asia-Pacific Senior regulations: https://www.fiakarting.com/sites/default/files/2026-03/5.96%20Bis_RS%20FIA%20Karting%20Arrive%20Drive%20ASIA-PACIFIC%20Championship%20Senior_2026.pdf
- FIA International Karting Ranking explanation: https://www.fia.com/news/introduction-international-karting-ranking-computerised-results-monitoring-system
