# Architecture Decisions

This file records approved technical decisions. Do not treat proposals as approved decisions.

## Status key
- **Not decided:** Requires project inspection and/or user approval.
- **Proposed:** A recommendation exists but is not approved.
- **Approved:** Explicitly approved by the user or confirmed from the existing project.

## Current decisions

| Topic | Status | Decision |
|---|---|---|
| Game perspective | Approved | First-person |
| Player modes | Approved | Single-player and two-player co-op |
| Setting | Approved | Isolated small town and surrounding forest |
| Horror direction | Approved | Psychological, survival, atmospheric; suspense is primary |
| Creature direction | Approved | Several creatures; primary creature is humanoid; limited direct interaction |
| Encounter architecture | Approved direction | Mix authored trigger-based encounters and autonomous AI behavior |
| Flashlight | Approved | Toggle on/off; unlimited battery |
| Player movement | Approved direction | First person with a shared full-body character, jumping and unlimited running while Shift is held. Both land speeds increased by 25%. No health bar. |
| Doors | Approved | Players operate unlocked doors. Some properties and parked cars are locked by design. Players cannot lock or barricade doors. |
| Weapons | Approved | No weapons |
| Valley weather, December 16, 2026 | Approved for this environment pass | Persist the dark rainstorm, distance fog and wet surfaces in playable areas and survey views. Keep the earlier presets for base scene studies. A scripted weather cycle remains undecided. |
| Multiplayer world events | Approved | Shared consistent world; no asymmetric hallucinations |
| Story | Approved | Unresolved mystery, environmental storytelling, ambiguous multiple endings |
| Unity version | Approved | Existing HorrorGame editor is 6000.7.0f1 |
| Render pipeline | Approved | Existing project uses HDRP 17.7.0 |
| Input system | Approved | Existing project uses Input System 6.7.0 |
| Networking solution | Approved for the two-player test | Unity Netcode for GameObjects. Installed 2.14.0 with Unity Transport for a local direct-IP prototype. |
| Target platforms/hardware | Not decided | Ask user |
| Blender version and export workflow | Not decided | Inspect installed tools and choose with user |
| Asset sourcing/licensing policy | Proposed | Prefer original or clearly licensed assets; document provenance |
| CI/build pipeline | Not decided | Inspect repository and user workflow |

## December 16–17, 2026 • Leave a Light

| Subject | Status | Decision and consequence |
| --- | --- | --- |
| Night and lighting | Requested by the user | Hold at night after an early fade. The opening and night durations are tunable. Preserve stable puzzle circuits alongside independent failures and flicker. |
| Investigation | Requested by the user, details implemented for playtesting | Two routes can be interleaved. The shared journal carries evidence, five addresses and a vehicle gain keys, and the final choice remains ambiguous. Progress lives for the session. |
| Encounters | Requested by the user, tuning under review | One host directs the shared scene. The local camera renders one of two variants from replicated state. Use time and evidence to control escalating encounters. |
| Sound | Requested by the user | Use original adaptive music and synthesized mechanical and environmental takes. Preserve local distance and occlusion. |

[Implementation notes](Night.md) record ownership, perception, transitions and test boundaries. Both players need the same protocol 9 build.

## Decision record template
For each significant decision, add:
- ID and date
- Status
- Context/problem
- Options considered
- Decision and rationale
- Consequences/tradeoffs
- Approver
- Affected systems/documents
