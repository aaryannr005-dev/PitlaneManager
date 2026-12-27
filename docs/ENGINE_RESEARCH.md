# Engine Research and Selection Record

**Status:** Unity selected by the project owner on 2026-12-27.  
**Current phase:** Phase 2 — Unity technical foundation and validation.

## Decision

The project owner selected **Unity** as the development engine. Unreal Engine and Godot are no longer active candidates.

The current technical recommendation is:
- **Unity editor:** Unity 6.7 LTS for initial evaluation.
- **Rendering pipeline:** Universal Render Pipeline (URP), subject to hardware validation.
- **Scripting:** C#.
- **First target for hands-on testing:** Android, while iOS remains an intended platform.

Unity 6.7 LTS is a recommendation for evaluation, not a claim that it has been installed or tested. URP is also not considered fully validated until the prototype has been profiled on the development laptop and a real Android device.

## Detailed technical plan

The full technical foundation, proposed project structure, GitHub/Unity workflow, Android setup requirements, benchmark scene, measurement checklist, risks and Phase 2 exit criteria are maintained in:

- [Unity Technical Foundation](UNITY_TECHNICAL_FOUNDATION.md)

## Known development hardware

- Dell Inspiron 14 5491 2-in-1.
- 10th-generation Intel Core i7; exact model to be verified.
- 16 GB RAM.
- NVIDIA GeForce MX230; dedicated VRAM amount to be verified.
- SSD and Windows.

## Phase 2 status

**In progress.** The engine choice is settled and the technical plan is documented. Unity installation, project creation, laptop profiling and a real-device Android build have not yet been completed.

No gameplay code, paid assets, subscriptions or publishing actions are authorised by this selection record.

## Change log

| Date | Change |
|---|---|
| 2026-12-24 | Initial comparison of Unity, Unreal Engine and Godot recorded. |
| 2026-12-27 | Owner selected Unity; detailed Unity validation plan moved to UNITY_TECHNICAL_FOUNDATION.md. |
