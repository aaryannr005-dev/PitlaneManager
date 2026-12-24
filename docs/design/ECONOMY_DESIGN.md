# Phase 1 Package 04: Economy Design

**Status:** Complete design draft for owner review  
**Applies to:** V1.0 Driver Career and basic team management

## 1. Principles
- One currency denomination: **Credits (CR)**.
- Each save has its own independent economy.
- Personal and team accounting may use separate ledgers in the same currency.
- Credits are earned through gameplay; no real-money currency purchases in V1.0.
- Transactions are transparent and traceable.
- The economy supports career decisions without becoming a second full-time job.
- Avoid debt spirals and arbitrary bankruptcy in the first release.

## 2. Accounts
**Proposed model:** a personal balance for salary, personal bonuses and personal spending; a team operating balance for sponsor income, team bonuses, operating costs and upgrades. These are accounting balances, not separate currencies. Transfers must have a recorded reason and permitted rule; team funds cannot be freely drained into the player's pocket.

Each ledger entry records transaction ID, date, source/destination, amount, category, explanation and related event/contract/sponsor/purchase ID. Save/reload must not duplicate or lose transactions.

## 3. V1.0 income
Potential sources: driver salary, race/championship rewards, contract bonuses, sponsor payments and team championship rewards. Clearly distinguish personal income from team income.

## 4. V1.0 expenses
Keep the list limited: entry/participation costs where appropriate, team operating costs, a small set of upgrades, optional training costs only if meaningful, and personal car/home purchases only if those features are included. Avoid many small fees, detailed staff payroll, fuel, insurance and travel costs unless they create worthwhile decisions.

## 5. Starting finances
Starting balances vary by approved background/scenario. Exact CR values are not set here because they must be tested against contract, reward and expense models. No background should be an automatic best choice. A poor early result must not create an unrecoverable save.

## 6. Rewards and pacing
Rewards reflect finishing position, championship outcome, contract bonuses, sponsor obligations and milestones. No single event should create runaway wealth. Strong play should enable meaningful upgrades without trivialising later seasons. Poor seasons create pressure but not dead ends.

Simulation remains viable. Championship points/classification are identical for the same result. Driven events may receive a modest disclosed participation/performance bonus, but no large multiplier.

## 7. Contracts and sponsorship
Show salary amount, payment frequency, duration, bonuses, expectations and obligations before acceptance. Sponsor agreements may include fixed payments and clear performance/appearance objectives. Failure has proportionate consequences, not surprise loss of all financial security.

## 8. Team financial health
V1.0 uses a small set of understandable costs and upgrades. Warn before a team risks running out of Credits. **Proposed safeguard:** no complex loans, interest, investor rounds, asset seizure or permanent team bankruptcy in V1.0. Full insolvency/restructuring belongs to a later Team Principal update.

## 9. Balancing and anti-exploit
Test multiple seasons: a new player can complete the opening season without perfect results; strong players earn meaningful upgrades; poor results remain recoverable; money sources/sinks are clear. Prevent duplicate reward claims, negative prices, overflow and duplicate sponsor/contract payments after reload or event reprocessing.

## 10. Acceptance tests
- Personal/team balances are distinguishable but use Credits.
- Every transaction has a visible ledger entry.
- Save/reload cannot duplicate payments.
- Salary/bonuses pay on schedule.
- Sponsor payments match agreed conditions.
- Purchases use the correct account.
- Warnings precede avoidable financial lockouts.
- Multi-season test careers remain viable.

## 11. Open items
Starting balances; salary/reward tables; payment frequency; entry fees; exact personal/team expenses; whether home/car purchases ship; personal-to-team transfer rules; default sponsor payment destination; recurring costs.