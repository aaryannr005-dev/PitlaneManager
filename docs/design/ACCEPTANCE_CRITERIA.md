# Phase 1: V1.0 Acceptance Criteria

**Status:** Complete draft for owner review  
**Purpose:** Observable conditions for considering V1.0 features complete.  
**Note:** These are design acceptance criteria, not evidence that implementation or testing has occurred. Numerical performance thresholds await Phase 2.

## 1. Career and saves
- [ ] Multiple independent career saves can be created.
- [ ] Each save retains its own world, calendar, finances, contracts, teams, results and history.
- [ ] Standard Driver Career begins in Karting.
- [ ] Approved starting backgrounds create distinct but viable profiles.
- [ ] Player can review calendar, inbox, news, offers and finances before advancing time.
- [ ] Time advances only when player chooses; no real-world daily login/waiting timer.
- [ ] Retirement preserves career history and does not erase the save.

## 2. Championships and events
- [ ] Karting has 16 entries: 14 drivers in seven teams plus two separate privateers.
- [ ] OW4 has 20 entries across ten two-driver teams.
- [ ] Karting has six rounds; OW4 has eight.
- [ ] Separate Drivers' and Teams' Championships exist for each category.
- [ ] OW4 uses approved 2026 F1 GP points, with no fastest-lap bonus.
- [ ] Karting uses the owner-approved points table.
- [ ] Privateer classification follows an explicit owner-approved rule.
- [ ] Championship tie-break uses wins, seconds, thirds and subsequent positions.
- [ ] Qualifying order determines the grid.
- [ ] Race distances follow approved category targets unless an event is specifically configured otherwise.

## 3. Driving
- [ ] Touchscreen controls support steering, throttle and brake.
- [ ] Acceleration, braking, steering and traction behave consistently.
- [ ] Karting and OW4 feel meaningfully different.
- [ ] First- and third-person cameras are available and do not alter physics.
- [ ] Basic dry tyre grip and wear are represented and visible.
- [ ] Assists are configurable and have no undisclosed reward penalty.
- [ ] Track limits, collisions and penalties are consistent.
- [ ] Penalties and official results are clearly explained.
- [ ] Player can progress without being forced into lifestyle activities.

## 4. Simulation
- [ ] Every event can be driven or simulated.
- [ ] Simulation considers driver, vehicle, team, circuit and condition factors.
- [ ] No single attribute guarantees victory.
- [ ] Results are plausible in repeatable test scenarios.
- [ ] Driven and simulated races use the same sporting rules and points.
- [ ] Simulation remains a legitimate progression path.
- [ ] Any driven-race reward bonus is modest and disclosed.

## 5. Driver progression
- [ ] Attributes have clear player-facing definitions.
- [ ] Backgrounds are distinct but viable.
- [ ] Racing contributes to development.
- [ ] Training is optional and limited.
- [ ] Repetition cannot be exploited for unlimited growth.
- [ ] Permanent skill is distinguishable from temporary form.
- [ ] Promotion considers multiple factors and explains key reasons.
- [ ] Career records persist across seasons and reloads.

## 6. Contracts, teams and sponsors
- [ ] Multiple offers can be viewed and compared.
- [ ] Offer expiry/withdrawal is communicated.
- [ ] Salary, duration, bonuses, expectations and obligations are visible before signing.
- [ ] Negotiation has understandable outcomes.
- [ ] Payments follow the documented schedule.
- [ ] Sponsor obligations and consequences are visible.
- [ ] Team upgrades show costs and effects.
- [ ] Team management does not require a Team Principal career.
- [ ] Teammate results count toward Teams' Championship.
- [ ] AI teams recruit/replace drivers consistently.
- [ ] Privateers are not treated as an extra conventional team.

## 7. Credits economy
- [ ] Credits is the single currency denomination.
- [ ] Each save has an independent economy.
- [ ] Personal/team balances are distinguishable if separate ledgers are used.
- [ ] Transactions show source, destination, amount, date and reason.
- [ ] Purchases cannot spend from the wrong account.
- [ ] Save/reload cannot duplicate rewards/payments.
- [ ] Contract and sponsor payments match agreements.
- [ ] Warnings precede avoidable financial lockouts.
- [ ] Multi-season test careers avoid runaway inflation and unavoidable soft locks.
- [ ] No real-money currency purchase or advertising is required.

## 8. Living world
- [ ] Calendar advancement processes relevant AI events.
- [ ] AI drivers develop, transfer, lose seats and retire.
- [ ] AI teams recruit and replace drivers.
- [ ] Championship tables update after each event.
- [ ] News/inbox items derive from actual world events.
- [ ] Opportunities emerge from world changes.
- [ ] The world evolves without the player entering every race.
- [ ] No continuous internet or daily login is required.
- [ ] AI processing remains within mobile performance budgets.

## 9. Lifestyle and town
- [ ] Player can enter/leave the compact town without blocking career progression.
- [ ] Important career functions remain accessible from the hub.
- [ ] Walking and any included personal-car controls work on target touch devices.
- [ ] Exploration is quick and travel is not compulsory.
- [ ] NPC recognition reflects unified Reputation.
- [ ] Optional activities are not mandatory gates.
- [ ] Town meets agreed mobile performance targets.
- [ ] Business ownership is not required for V1.0.

## 10. Art, audio and accessibility
- [ ] Vehicles, circuits, teams and sponsors use original/licensed identities.
- [ ] Asset provenance and licences are recorded.
- [ ] HUD and menus are legible on supported phone sizes.
- [ ] Touch targets and control layouts are usable.
- [ ] Important status is not conveyed by colour alone.
- [ ] Audio communicates key race/UI events.
- [ ] Visual quality settings are scalable.
- [ ] Performance claims are based on real-device profiling.

## 11. Save, privacy and offline
- [ ] Save slots are isolated and versioned.
- [ ] Interrupted saves do not silently erase the last valid career.
- [ ] Migration tests exist before shipping save-format changes.
- [ ] Core single-player play works offline unless separately approved.
- [ ] Accounts, analytics and cloud services require privacy review and approval.
- [ ] No secrets or personal data enter the repository.

## 12. Performance and release
- [ ] Phase 2 establishes minimum/recommended Android targets.
- [ ] Frame time, memory, loading, storage, heat and battery are measured on real devices.
- [ ] Sustained performance is checked after thermal soak.
- [ ] Low-memory and app-resume scenarios are tested.
- [ ] iOS build/publishing requirements are verified before release commitment.
- [ ] No release-blocking stability, save-loss, privacy or security defects remain.
- [ ] Publishing and launch require separate explicit owner approval.

## 13. Phase 1 exit gate
Phase 1 closes only when all eight packages are reviewed; owner decisions are recorded; V1.0 requirements and deferred features are consistent; every system has purpose, boundaries, dependencies and acceptance criteria; technical unknowns are carried into Phase 2; and the owner explicitly approves the baseline. This design gate does not mean implementation or tests are complete.