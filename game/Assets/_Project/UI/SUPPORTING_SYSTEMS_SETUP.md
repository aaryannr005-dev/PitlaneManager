# Supporting Gameplay Systems Setup (Sprint 01)

Setup guide for the Sprint 01 camera and HUD scripts under `Assets/_Project/Camera/` and `Assets/_Project/UI/`.

---

## 1. Camera Setup (`KartFollowCamera`)

1. Select the scene's **Main Camera** GameObject.
2. Add Component → `PitlaneManager.Camera.KartFollowCamera`.
3. Assign **Target** to the root `Transform` of the player kart.
4. Optional speed FOV kick:
   - Assign **Telemetry Source** to the kart's `KartController` component (any `MonoBehaviour` implementing `PitlaneManager.Core.IKartTelemetry`).
   - Alternatively, assign **Target Rigidbody** if testing a standalone rigidbody before `KartController` is attached.
   - Adjust **Enable Speed Fov Kick**, **Base Field Of View** (`60`), **Max Fov Boost** (`12`), and **Max Speed Kmh For Fov** (`120`).
5. Framing & smoothing defaults:
   - **Follow Offset**: `(0, 3.2, -6.5)`
   - **Look At Offset**: `(0, 1.0, 4.0)`
   - **Stabilize Roll And Pitch**: `true` (recommended on mobile so kerb bumps do not tilt the horizon).
   - **Position Damping**: `10`, **Rotation Damping**: `12` (uses exponential `Mathf.Exp` damping for consistent feel across 60 Hz and 120 Hz screens).

> `KartFollowCamera` runs in `LateUpdate` and only reads transform/telemetry values; it never modifies `Rigidbody` forces, velocities, or colliders.

---

## 2. Canvas & uGUI HUD Setup

No TextMeshPro font asset setup is required; both HUD components use built-in `UnityEngine.UI.Text` (`uGUI 2.7.0`).

1. Create a Canvas: **GameObject → UI → Canvas**.
   - **Render Mode**: `Screen Space - Overlay`
   - **Canvas Scaler**:
     - **UI Scale Mode**: `Scale With Screen Size`
     - **Reference Resolution**: `1920 x 1080` (landscape)
     - **Screen Match Mode**: `Match Width Or Height` (`0.5`)
2. Create the Speed readout:
   - Right-click the Canvas → **UI → Legacy → Text** (or **UI → Text** depending on menu layout), name it `SpeedText`.
   - Anchor to bottom-right or top-center as desired, set readable font size (e.g. `42`, Best Fit optional or fixed size for batching), and **uncheck `Raycast Target`**.
   - Add Component → `PitlaneManager.UI.SpeedDisplay`.
   - **Speed Text**: assign `SpeedText` (auto-resolved from the same GameObject if left empty).
3. Create the FPS readout:
   - Right-click the Canvas → **UI → Legacy → Text**, name it `FpsText`.
   - Anchor to top-left (respecting safe area margins), set font size (e.g. `24`), and **uncheck `Raycast Target`**.
   - Add Component → `PitlaneManager.UI.FpsMonitor`.
   - **Fps Text**: assign `FpsText` (auto-resolved if left empty).
   - Defaults: `Sample Window Size = 30`, `Update Interval = 0.5s`, `Show Frame Time Ms = true`.

---

## 3. Integrating with Helium's `KartController` (`IKartTelemetry`)

`SpeedDisplay` and `KartFollowCamera` both integrate optionally with `PitlaneManager.Core.IKartTelemetry`:

```csharp
namespace PitlaneManager.Core
{
    public interface IKartTelemetry
    {
        float SpeedKmh { get; }
        float SpeedMs { get; }
        float Throttle { get; }
        float Brake { get; }
        float Steer { get; }
        bool IsGrounded { get; }
    }
}
```

- **Editor wiring**: Drag the kart's `KartController` component into **Telemetry Source** on `SpeedDisplay` and `KartFollowCamera`.
- **Runtime spawning**: Call `speedDisplay.SetSource(kartController, kartRigidbody)` and `followCamera.SetTarget(kartTransform, kartController, kartRigidbody, snapImmediately: true)`.
- **Fallback mode**: If `Telemetry Source` is unassigned, both components fall back to `Rigidbody.linearVelocity.magnitude * 3.6f` when a `Rigidbody` reference is provided, or safely report `0` / skip updates when target references are `null`.

---

## 4. Mobile Performance Notes (Samsung Galaxy A54 5G)

Target device profile: Exynos 1380, Mali-G68 MP5, 120 Hz AMOLED display.

1. **Disable `Raycast Target` on HUD `Text` elements**
   - `SpeedText` and `FpsText` are non-interactive; disabling `Raycast Target` keeps them out of `GraphicRaycaster` hit-testing during touch input.
2. **Isolate dynamic HUD from heavy static UI**
   - When additional HUD panels (menus, lap boards, touch controls) are added later, keep frequently updated text (`SpeedText`, `FpsText`) inside a dedicated child `Canvas` (sub-canvas) so their text dirtying does not rebuild static UI geometry.
3. **Update throttling & change detection**
   - `SpeedDisplay` checks at `0.08s` (~12.5 Hz) and skips `Text.text` assignment whenever the rounded integer km/h is unchanged, avoiding canvas mesh rebuilds while stopped or cruising at constant speed.
   - `FpsMonitor` refreshes at `0.5s` (2 Hz) and skips updates if both rounded FPS and `0.1 ms` frame time are unchanged.
4. **GC & allocation avoidance**
   - `FpsMonitor` uses a pre-allocated fixed `float[]` ring buffer with an O(1) running sum in `Update()` (zero allocations per frame) and formats with a reused `StringBuilder` without `float.ToString("F1")` format overhead.
   - Avoid adding `Outline` or `Shadow` components to rapidly updating `Text` elements on mobile; each effect multiplies vertex count (up to 5x) and Canvas mesh rebuild cost. Use a subtle background panel or clean contrasting font color instead.
5. **60 Hz vs 120 Hz consistency**
   - `KartFollowCamera` uses `1 - Mathf.Exp(-damping * Time.deltaTime)` so follow tightness remains identical across 60 fps and 120 fps refresh rates.
   - `SpeedDisplay` and `FpsMonitor` accumulate `Time.unscaledDeltaTime` so throttled intervals and frame-time averages remain accurate regardless of `Time.timeScale`.
