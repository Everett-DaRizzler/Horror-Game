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
| Player modes | Approved | Solo and co-op with up to five players including the host |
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
| Networking solution | Approved for LAN and online co-op | Netcode for GameObjects 2.14.0 with Unity Transport. Choose direct LAN or Unity Relay for the whole session. |
| Target platforms/hardware | Not decided | Ask user |
| Blender version and export workflow | Not decided | Inspect installed tools and choose with user |
| Asset sourcing/licensing policy | Proposed | Prefer original or clearly licensed assets; document provenance |
| CI/build pipeline | Not decided | Inspect repository and user workflow |

## December 23, 2026 • The Creation

The owner requested a shared well chapter, a three-house investigation and a locked five-seat vehicle. The implementation keeps the surface scene loaded, builds the caverns away from the valley and removes them on return. The host owns chapter transitions, validated puzzle progress and the vehicle simulation. The wire format originally moved to protocol 14. [The Creation](Creation.md) covers controls, tradeoffs and tests.

## December 24, 2026 • Still Water

When the host accepts a jump it snapshots the connected party size, including the host. Protocol 17 carries that count in the same state as the entry time. The cast and the timing of the title, loading, arrival and flood clock use the same value. Joining or leaving later does not restart the jump order. The cave's flood timer starts at the scheduled landing.

Water contacts remain visual. The player, river and cave no longer play splash clips. The outdoor mixer is tied to its observer, so it pauses during the underground portion even if mounted on a separate weather object.

## December 23, 2026 • Fault Line

A resident in each hide has a stable index for the whole descent. The host moves the hunters in world space and replicates their poses and targets on the host walker. The local camera can cull a distant rig independently of pursuit. Protocol 16 requires matching scripts. The shared repair count determines where a player wakes up. There is no separate checkpoint counter to get out of sync.

The wagon body determines the driver’s forward view. A look offset decays during forward travel after the mouse rests. Holding a glance, looking as a passenger, parking and reversing retain independent look controls. Two headlamps replace the driver's beam while seated. The flashlight switch setting belongs to the walker.

## December 23, 2026 • Pale Echoes

The host records the independent wagon key in the investigation and validates its pickup against the mill hook. The well has no prerequisite. A trip subtracts its duration from surface encounter escalation on return. Protocol 15 synchronizes the seven possible surprise encounters using the witness, time, species and a spent-location mask. A late join receives the current state. See [Pale Echoes](PaleEchoes.md).

## December 16–17, 2026 • Leave a Light

| Subject | Status | Decision and consequence |
| --- | --- | --- |
| Night and lighting | Requested by the user | Hold at night after an early fade. The opening and night durations are tunable. Preserve stable puzzle circuits alongside independent failures and flicker. |
| Investigation | Requested by the user, details implemented for playtesting | Two routes can be interleaved. The shared journal carries evidence, five addresses and a vehicle gain keys, and the final choice remains ambiguous. Progress lives for the session. |
| Encounters | Requested by the user, tuning under review | One host directs the shared scene. The local camera renders one of two variants from replicated state. Use time and evidence to control escalating encounters. |
| Sound | Requested by the user | Use original adaptive music and synthesized mechanical and environmental takes. Preserve local distance and occlusion. |

[Implementation notes](Night.md) record ownership, perception, transitions and test boundaries. This milestone used protocol 9.

## December 17, 2026 • Last Watch

The user requested nearby speech, lethal encounters, a change in shelter safety at the climax, distinct creatures, more music and a small increase in night visibility. [Last Watch](LastWatch.md) records the tuning chosen for playtesting. Protocol 10 keeps the existing trusted LAN transport, uses one voice stream with two modes and gives the host authority over the shared threat, damaged glass and per-avatar return time. This milestone used protocol 10. The shared record survives individual deaths. The two existing rigs supply four runtime forms without a scene or prefab migration.

## December 17, 2026 • Five-player LAN

The requested maximum is one host and four guests. Protocol 11 reserves the next free place when approval runs, including requests in the same network tick. The server replicates a stable starting slot per avatar. Departure frees that slot without moving current players. Proximity frames target only the eligible teammates in range. Radio frames go to all other living players. The host continues to own the investigation, encounter and access state. See [Player](Player.md#up-to-five-players-on-a-trusted-local-network).

## December 17, 2026 • Online co-op

The user approved Unity Relay so players on separate home networks can join by code without port forwarding. Unity Multiplayer Services 2.5.1 provides Relay. The game requests anonymous authentication only when someone hosts or joins online. Unity Transport uses DTLS between each participant and Relay. The player hosting the session still runs the game server for up to four guests. If the host leaves, the session ends.

Each session uses one transport mode. Direct LAN retains protocol 11 and UDP port 7777. Solo and LAN do not require a Relay allocation. See [Online co-op](Player.md#online-co-op) and [multiplayer requirements](../GameRequirements.md#6-multiplayer).

## December 17, 2026 • Red Signal

The user requested continuing pursuits through shelters, a distinct kill for each victim, a subtle proximity pulse, stronger visual and musical cues and one flare per player. The implementation extends the existing host simulation and requires protocol 12 on LAN and Relay. Each encounter carries a stable target, stage and window damage mask. The host supplies the caught player's attacker and recovery time together. This lets the victim see and hear the correct form while the shared creature changes targets.

The original release issued one cartridge per connection. The December 23 update gives each walker one shot per life. The host compares the last launch time with the recovery deadline for that walker. Both timestamps already replicate on protocol 13. A previous signal stays visible until it expires or the walker fires again. The host checks selection, ownership, aim and ammunition and sweeps the initial arc. Clients reconstruct it from time, origin, velocity and impact. This bounds bandwidth and allows late joins. Moving a door after the shot cannot change that path. Night lighting, the atmospheric shader and clip mixing are local presentation. The scene and package dependencies remain unchanged.

## December 22, 2026 • The Imitation

The user chose this story and requested clear clues, one main ending and quieter alternatives. Keep the scene’s 23 anchor IDs and host-owned seen and solved masks. Use a single ordered route with a shared next lead. Visiting a later site records a sighting. It cannot award the next key early. Additional evidence can be found in any order. A single host-confirmed choice ends the search. Protocol 13 prevents older clients from interpreting the mill visit as a finished game.

Preserve the furnished scene, project settings and mesh banks. Replace printed surfaces at runtime. Use the shared closing time for subtitle and audio timing. The practice tape uses synthetic voices and no microphone input. See [story](TheImitation.md), [testing](ImitationChecks.md) and [player instructions](Player.md).

## December 22, 2026 • Downpour

The user requested a realistic playable slice with the same character in first person and co-op. [Downpour](Downpour.md) fits new geometry and materials at runtime while preserving the scene, prefab identity and protocol 13. The local camera owns foliage, glass, rain and the shared portrait resources. Each avatar supplies its pose, equipment and foot contacts. The shared game state still determines broken panes, chase targets, doors and power. Cosmetic particles and fabric motion require no new network messages.

Keep the existing HDRP pipeline. Instance the near and distant trees from the same authored inventory. Preserve the material combinations used on the fitted walker and machinery in the build. Distance-based shadows and portrait detail reduce work, though the dense exterior still needs performance testing in a standalone build.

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
