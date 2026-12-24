# Phase 1 Package 06: Living Motorsport World

**Status:** Complete design draft for owner review  
**Applies to:** V1.0 Driver Career

## 1. Goals
The player is one participant in a wider fictional motorsport world. AI drivers and teams should make understandable changes and create opportunities without requiring a costly simulation of every person. The world should feel alive through meaningful events, not constant notifications.

## 2. Calendar and time
Package 01 confirms player-controlled calendar advancement and no compulsory daily login. Proposed model: dated events; player advances to the next chosen date/activity; relevant AI, contract and world events process during that step. Race weekends, deadlines, offers and trials appear in the calendar. Off-season supports applications, training, finances and transfers. No real-time clock is needed.

## 3. Event-driven simulation
Structured world events are the source of truth: race result, contract signed/expired, transfer, driver replacement, promotion, seat loss, championship lead change, new eligible talent or sponsor agreement. News and inbox items derive from these events, not disconnected random headlines.

## 4. AI driver model
Active AI drivers and a bounded candidate pool need stable IDs, category/seat, core attributes/potential, current form, contract status/expiry, recent results and career record. Not every background NPC needs a complete profile. New talent may enter at season boundaries.

## 5. AI team model
Active teams need stable IDs, category, two conventional driver seats, basic performance/reliability, simplified financial health, recruitment needs and sponsor state where relevant. V1.0 does not require deep independent financial simulation for every organisation.

## 6. Transfers and seat market
At appropriate windows, teams assess drivers and vacancies. Expiring contracts create possible seats. Selection considers performance, reputation, attributes, demand and availability. Drivers may renew, move, be released or retire. Avoid implausible mass transfers and respect visible contract terms. Player offers follow Package 01.

## 7. Competitive evolution
AI development and team competitiveness change gradually through driver ability/form, vehicle/team performance, circuit suitability, reliability and controlled variation. Avoid rubber-banding that secretly boosts rivals. Standings and recent results should explain the competitive picture.

## 8. News and inbox
News is a world summary; inbox contains actionable/personal messages. Examples: race winner and standings change (news); contract offer, renewal, trial, sponsor request or deadline (inbox). Each item has a source event and date. Suppress repetitive low-value items and allow review of archived messages.

## 9. Rivalries
V1.0 may use lightweight rivalries based on repeated meaningful competition. They can frame news or press-conference prompts, but must not secretly distort physics/results. Deep personality and relationship trees are deferred.

## 10. Performance
Simulate active championship participants and relevant candidates. Process events when time advances, not continuously per frame. Use stable IDs/seeds where repeatability matters. Bound candidate-pool size and retained history.

## 11. Acceptance tests
- Calendar advancement processes scheduled and relevant AI events.
- AI drivers develop, transfer, lose seats and retire.
- AI teams recruit/replace drivers.
- Championship tables update after events.
- Contract expiry/transfer windows are respected.
- News/inbox entries correspond to real world events.
- World evolves even when the player does not enter every race.
- No daily login or continuous internet dependency.
- Simulation remains within mobile performance budgets.

## 12. Open items
Exact calendar dates/season spacing; reserve/candidate count; new talent frequency; age and retirement simulation; transfer windows and offer expiry; lightweight rivalries; history retention; AI update frequency and performance budget.