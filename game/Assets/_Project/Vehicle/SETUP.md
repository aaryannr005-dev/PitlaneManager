# Kart Controller Setup (Sprint 01)

## 1. Create the Kart GameObject
1. In your Unity 6.7 LTS scene, create an empty GameObject named `Kart`.
2. Add a `BoxCollider` sized to the kart chassis (suggested starting size: `1.2 x 0.6 x 1.9`, center `0, 0.3, 0`).
3. Add a `Rigidbody`:
   - **Mass**: `150`
   - **Linear Damping**: `0.05`
   - **Angular Damping**: `2.5`
   - **Use Gravity**: Enabled
   - **Interpolate**: `Interpolate`
   - **Collision Detection**: `Continuous`
   - **Constraints**: Freeze Rotation `X` and `Z` (optional for extra stability on flat prototype tracks).
4. Add a child visual mesh/cube aligned with the collider so forward is `+Z`.

## 2. Add Components
1. Add `KeyboardKartInputProvider` (`PitlaneManager.Input`) to `Kart`.
2. Add `KartController` (`PitlaneManager.Vehicle`) to `Kart`.
3. Drag `KeyboardKartInputProvider` into `KartController`'s **Input Provider Behaviour** slot (or leave empty—it auto-resolves via `GetComponent<IKartInputProvider>()`).

## 3. Create & Assign `KartHandlingConfig`
1. In the Project window, right-click inside `Assets/_Project/Vehicle/` (or a `Data/` folder) → **Create → Pitlane Manager → Kart Handling Config**.
2. Assign the asset to `KartController`'s **Config** slot.
3. If left unassigned, `KartController` falls back to sensible hardcoded defaults.

## 4. Validation Checklist
- [ ] Play mode starts with zero console errors or warnings.
- [ ] **W / Up Arrow** accelerates smoothly up to `maxSpeedMs` (~90 km/h with defaults).
- [ ] **S / Down Arrow** brakes when moving forward and transitions into reverse when near a stop.
- [ ] **A / D** or **Left / Right Arrow** steers left/right while moving; does not spin in place when stationary.
- [ ] Releasing throttle coasts to a stop via `rollingDrag`.
- [ ] Lateral grip dampens sideways sliding during cornering without jitter.
- [ ] `IKartTelemetry` properties (`SpeedKmh`, `SpeedMs`, `Throttle`, `Brake`, `Steer`, `IsGrounded`) report live values for camera/UI integration.
