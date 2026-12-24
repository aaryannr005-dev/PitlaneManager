# Phase 1 Package 01: Core Career Loop

**Status:** Owner-approved design baseline  
**Applies to:** Version 1.0 Driver Career  
**Related documents:** `V1_SCOPE.md`, `CORE_GAMEPLAY.md`, `GAME_SYSTEMS.md`, `DECISIONS_AND_OPEN_QUESTIONS.md`

This document records the approved Core Career Loop decisions for V1.0. It defines the intended player-facing structure, not implementation architecture or final balance values. Where a detail is explicitly marked open, it must not be treated as settled.

## 1. Career entry and starting scenarios

### Standard route
- The standard Driver Career begins in karting.
- The player begins as an emerging driver and builds results, reputation, experience and opportunities through competition.

### Alternative established-junior scenarios
- The game may offer alternative starting scenarios for an already-established junior driver.
- These scenarios must differ meaningfully in starting attributes, reputation and finances.
- They are alternative entry situations, not guaranteed shortcuts to a higher category.
- Exact scenario count, values and availability remain subject to progression and economy design.

## 2. Opportunity-driven progression

- Career advancement is open and opportunity-driven rather than a guaranteed linear promotion ladder.
- Opportunities may arrive through scouting, direct applications and selection trials.
- The player can apply, accept an invitation, attend a trial or wait for other opportunities.
- A promotion is never guaranteed solely because the player won a championship.
- Eligibility and selection may consider performance, reputation, experience and available seats.
- Promotions are expected primarily between seasons. Exceptional mid-season opportunities may occur.
- The game should communicate why an opportunity is or is not available where practical.

## 3. Calendar and time progression

- Career time advances through a calendar.
- The player controls when to advance time, allowing them to review offers, training, finances and world events before moving on.
- AI drivers and teams continue to evolve as the calendar advances.
- No compulsory daily logins or real-world waiting timers are part of this design baseline.
- Exact time-step controls and event scheduling are to be detailed in the Living Motorsport World package.

## 4. Race weekend loop

The standard professional race weekend follows this sequence:

1. **Preparation:** Review event information and make available preparations.
2. **Practice:** Learn the circuit and prepare for qualifying and the race.
3. **Qualifying:** Complete one timed qualifying session.
4. **Race:** Compete in the scheduled race.
5. **Post-race press conference:** Select responses to questions.
6. **Results and progression:** Review results, rewards, championship standings and career consequences.

Karting may use a simplified weekend structure appropriate to its level and event format. The exact karting session structure remains to be specified in the Driving and Racing package.

## 5. Qualifying and race distances

- V1.0 uses one timed qualifying session per category.
- The fastest qualifying driver starts first. The remaining grid follows qualifying order.
- Elimination-style qualifying is not required for V1.0.
- Initial race-distance design targets:
  - Karting: approximately 10–15 laps.
  - OW4: approximately 20–25 laps.
- These lap ranges are approved starting points for design and balancing, not a claim that every event must use one fixed distance. Circuit length and event design may inform the final choice.

## 6. Championships and scoring

- Each category has a separate Drivers' Championship and Teams' Championship.
- Karting season target: 6 rounds.
- OW4 season target: 8 rounds.
- The Teams' Championship aggregates the results of the drivers representing each team.
- Championship tie-break order: most wins, then most second places, then most third places, continuing through finishing positions as needed.

### OW4 points

Use the 2026 Formula 1 Grand Prix points scale as the V1.0 OW4 reference:

| Position | Points |
|---:|---:|
| 1st | 25 |
| 2nd | 18 |
| 3rd | 15 |
| 4th | 12 |
| 5th | 10 |
| 6th | 8 |
| 7th | 6 |
| 8th | 4 |
| 9th | 2 |
| 10th | 1 |

There is no fastest-lap bonus and no points for positions outside the top 10.

### Karting points

- Karting must use a coherent championship-specific points table.
- There is no single universal karting points system established by this decision.
- Research and selection of a suitable official championship reference remain open. Do not copy the OW4 table into karting by default.

## 7. Team structure and privateer exception

### Standard team structure
- Both Karting and OW4 use two drivers per conventional team.
- OW4 grid target: 10 teams and 20 drivers.
- Karting grid target: 16 drivers, with the privateer exception below.

### Approved Karting privateer arrangement
The owner selected the independent-entry arrangement:

- Seven conventional two-driver teams provide 14 drivers.
- The player may enter as a solo privateer, occupying one driver slot.
- A separate AI privateer occupies the final driver slot.
- Total Karting grid: 16 drivers.
- The player privateer and AI privateer are separate independent entries. They are **not teammates**.
- The arrangement does not create a ninth conventional team or add grid slots.

**Open classification detail:** The exact treatment of the two independent privateer entries in the Teams' Championship and team classification still requires a decision. Their independent-entry status is confirmed; championship accounting must not be invented or assumed in implementation.

## 8. Career opportunities and contracts

- The player may receive multiple team offers at the same time.
- The player can compare offers before deciding.
- Available actions include accepting, rejecting, negotiating or waiting.
- Offers may expire or be withdrawn while the player waits.
- Contracts may include:
  - Salary.
  - Contract duration.
  - Performance bonuses.
  - Team or driver expectations.
  - Sponsorship and promotional obligations.
- Negotiation strength depends on reputation, performance and market demand.
- Excessive demands may result in a reduced offer or the team withdrawing.
- Contracts can be signed flexibly during a season when opportunities arise. Renewals and transfers are expected to occur mostly in the off-season.
- Contract termination and early departure must follow defined contract conditions. Detailed clauses and consequences belong in the Team Management package.

## 9. Reputation

- Use one unified overall Reputation score.
- Reputation represents the player's overall standing with teams, sponsors, the public and relevant individuals.
- Do not create separate team, sponsor, public and individual reputation meters for V1.0.
- Reputation can influence opportunities, selection, contract negotiations and responses from the world.
- Race performance and conduct can affect reputation.
- Post-race press-conference choices may increase or decrease reputation depending on the response and context.
- Exact scoring, thresholds and decay rules remain for later balancing.

## 10. Post-race press conference

- After the race, the player receives a press-conference sequence.
- Questions are answered through multiple-choice responses.
- Responses can affect the unified Reputation score positively or negatively.
- Questions and response options should reflect relevant race or career events where practical.
- The detailed question pool, dialogue writing and scoring rules remain to be designed.

## 11. Off-season loop

During the off-season, the player may:
- Review and negotiate contracts.
- Apply for available seats.
- Attend selection trials.
- Train and develop skills.
- Review finances and sponsorship.
- Receive and assess scouting offers.
- Follow AI transfers, recruitment and other world developments.
- Prepare for the next season.

The calendar should make the off-season feel like an active career-planning period rather than an empty pause.

## 12. Rewards and progression consequences

- Performance-based rewards may include Credits and Reputation.
- Reward events include race wins, podiums, championship results and team championship achievements.
- Exact reward amounts, starting balances, expenses and pacing are not defined here. They belong in the Economy Design package.
- Personal and team accounting may be tracked separately while using the same shared Credits currency system.
- No real-money currency purchases are part of the V1.0 baseline.

## 13. AI career and championship development

The player is one participant in a wider motorsport world. AI drivers and teams must not exist only to serve the player's progression.

The V1.0 career loop should support:
- AI drivers earning championship points.
- AI driver development, improvement and decline over time.
- Teams recruiting, releasing and replacing drivers.
- AI driver transfers and seat changes.
- Changes in team competitiveness.
- Championship tables that update from event results.
- New opportunities emerging as seats and market conditions change.

The depth and frequency of these changes must remain appropriate to V1.0 scope and will be detailed in the Living Motorsport World package.

## 14. Retirement and career continuity

- Retirement may be voluntary or arise from career circumstances.
- The player's achievements and career history must be preserved.
- The save should continue after the driver retires.
- A later manager continuation within the same save is a possible direction, but the exact transition, inheritance and management systems are not yet decided.
- Retirement must not erase the player's driver legacy.

## 15. Dependencies and package boundaries

This package establishes the career loop but intentionally leaves detailed design to the relevant Phase 1 packages:

| Related package | Owns the detailed design for |
|---|---|
| Driving and Racing | Session rules, driving experience, race formats and event details |
| Driver Progression | Attributes, training, development, starting profiles and skill balance |
| Economy Design | Credits values, salaries, rewards, expenses, affordability and pacing |
| Team Management | Team operations, contracts, sponsorship obligations and management actions |
| Living Motorsport World | Calendar events, AI market activity, transfers, news and world evolution |
| Lifestyle and Town | Town activities and their relationship to career and reputation |
| Art Direction and Content | Fictional categories, teams, drivers, circuits and presentation |

## 16. Confirmed decisions versus unresolved details

The career structure, progression principles, race-weekend sequence, season lengths, qualifying approach, championship structure, reputation model, offer/contract principles, off-season activities, AI career evolution and retirement continuity above are the owner-approved Package 01 baseline.

The following remain open and must be resolved in their relevant packages:
- Karting points reference and exact scoring table.
- Privateer treatment in the Teams' Championship and team classification.
- Exact starting values, attributes, rewards, salaries, prices and progression pace.
- Exact contract clauses, termination consequences and offer expiry rules.
- Detailed karting weekend sessions and event-by-event lap distances.
- Press-conference question pool and reputation scoring.
- Exact retirement-to-manager transition, if included in a later update.
- Implementation depth and frequency of AI world changes.

No engine, implementation architecture, paid service, release date or additional V1.0 scope is approved by this document.
