# Implementation Status

Last updated on December 24, 2026.

## Current milestone

The Alder Reach environment is available in Unity. See [Alder Reach](AlderReach.md) for the scene, controls, asset layout, build tools, and limitations. The equipped scene starts in first person. See [the player handoff](Player.md) for controls, co-op setup and test boundaries. The creative requirements remain in [Game Requirements](../GameRequirements.md).

## The Creation

[Chapter 1.5](Creation.md) adds a route through three homes, an optional well descent with a shared return, and the five-seat mill wagon. The group uses matching Git revisions. See the [player guide](Player.md) for setup. The older packages through [Still Water](StillWater.md) cover protocol 17.

### Silent cave hunters • Protocol 18

The host runs 13 hunters. A confirmed catch ends that hunter’s pursuit for the whole group. It retraces its path, climbs through a fracture in the wall and stays hidden until a new round. Only the victim receives the local attack sound. Nearby observers hear the same creature at the catch site. The normal cave ambience stays steady during pursuit. Surface hunts retain their previous behaviour.

Working lamps illuminate a wider area without powering dead fixtures. Streamed rock shelves, boulders and equipment provide static collision surfaces even as a host leaves a guest’s gallery. Small gravel, wires and low sleepers remain decorative. The driver’s camera sits about 15 cm closer to the centre and 14 cm farther forward. The steering, passengers and physical seat anchors are unchanged.

Unity Editor checks covered the 13 hunters, 40 regulators plus the outfall in all five player positions, and all four broken crossings at three time steps. A five-player local loopback test included simultaneous hunts, a nearby witness, a repair during the blackout and a late join after a hunter withdrew. It used scripted input and advanced the shared repair count. Separate computers and live Relay remain untested for this revision.

## Flare respawn

Each walker starts and respawns with one cartridge. Firing replaces any previous signal from that walker. `ReachSignal.cs` uses existing protocol 13 timestamps. That earlier package alone is insufficient for protocol 15. The original checks below describe earlier releases.

In Unity Play Mode, 19 solo checks and 18 local multiplayer checks passed. Solo tests advanced the game clock and triggered catches through the gameplay code. A host, a guest and a late joiner on one computer verified independent ammo, duplicate request rejection and replacement beacons. No live Relay or separate computers were used in this pass.

## Performance

The [performance report](Performance.md) covers the December 23 optimization and measured frame rates. Open the main HorrorGame project for the current revision. This pass keeps the five-player protocol at 13. Previous handoffs describe historical packages and captures that have since been retired. Other computers need the updated project files to get these improvements.

## Downpour

The [visual and motion pass](Downpour.md) updates the playable walker, first-person equipment, rain, vegetation, rooms, industrial sites, creature motion and environmental sound. Use the cumulative Downpour package on an existing family co-op project. The five-player protocol remains 13. The handoff lists the measured editor performance, test coverage and limitations.

## The Imitation

The current [investigation](Night.md) replaces the previous ticket plot with 18 main stops and five optional sites. Follow the orange search notice at the Route 6 shelter. Use J for the last main clue or M for the next destination. All participants need [protocol 13](Player.md#set-up-co-op). The [verification notes](ImitationChecks.md) cover three solo outcomes, shared five-player progression and test limits.

The sections below describe earlier milestones.

## Red Signal

The [Red Signal handoff](RedSignal.md) covers longer shared pursuits, entry through doors and selected windows, the victim’s close-up, target-specific heartbeat, three additional scores, storm clouds and the one-shot signal pistol. This release used protocol 12. Use the [current co-op package](Player.md#set-up-co-op) on all computers.

The December 17 test passed 26 pursuit checks, 132 audio checks, 16 equipment and recovery checks, 44 LAN checks and a five-user live Relay run on one PC. A separate Online project imported the native update and ran the scene. The notes below describe earlier releases.

## Online co-op

The [F2 menu](Player.md#online-co-op) adds online hosting and joining by code for one host and up to four guests. Unity Multiplayer Services 2.5.1 handles Relay connections over DTLS with on-demand anonymous sign-in. The host must stay connected. All players use the same mode. Solo and direct LAN remain available without Relay.

The [setup guide](Player.md#set-up-co-op) covers the full Unity project and the smaller update for existing players. Both the game assets and package files are required.

The December 17 Play Mode check used the live Relay service from one PC. Five anonymous test users shared the same roster, positions, equipment, door and evidence. Synthetic voice reached the eight intended nearby recipients across two groups and all 20 directed radio paths, with no unintended deliveries. A sixth user was refused, joined after a slot opened and received the existing door and evidence state. The four guests returned to solo when the host left. The LAN suite passed all 44 checks again.

A separate test covered a cancelled request, retry, typed and pasted codes, return to LAN and joining after the host had stopped. A stale code can take 20 seconds to time out. These tests used independent network endpoints and one rendered world. They did not measure separate households, physical microphones or a standalone player build.

## Five-player LAN

The [LAN version](Player.md#up-to-five-players-on-a-trusted-local-network) uses protocol 11. AlderGame handles approval and the connection count. ReachRecovery and ReachAccess support assigned starting places and per-player returns. RadioVoice routes separate streams per teammate. Soundscape and RiverFlow support a full party. The LAN milestone required no new packages, scenes or prefab changes.

Two Unity Play Mode runs passed 44 group checks with separate Unity Transport endpoints on one computer. The tests included rosters from two to five, concurrent attempts at the final place, a sixth-player denial, guest shutdown, reconnect, occupied seats, late-join evidence, shared threat state, each player freezing the Veil, water tracking, isolated and simultaneous respawns, split conversation groups and all 20 directed voice paths. The existing two-player tests also passed. The group tests used one rendered world and synthetic speech. Five physical computers, headset quality and performance across a home network remain unverified.

## Last Watch

[Last Watch](LastWatch.md) adds hands-free proximity voice, four shared enemy forms, shelter pursuits at the climax, lethal contact with individual return to Route 6, new adaptive music, sound cues and night lighting adjustments. That milestone used protocol 10. Automated checks cover the occupied scene, simulated encounters, local two-peer replication and synthetic voice. Physical headsets and a two-computer playtest remain unverified for this version.

## Leave a Light

The [night investigation](Night.md) adds two linked routes, a shared journal, street directory, optional reports, two outcomes, unreliable circuits, new audio, an adaptive score and escalating creature encounters. [Interior fittings](Interiors.md) covers the photographic review. [Play checks](NightChecks.md) records the QA coverage and remaining limitations. These checks supersede the earlier asset and lock counts below.

- [x] Surveyed all 41 homes, 16 sheds and seven civic or industrial sites. Compared 399 before and after camera pairs and 17 photographic boards.
- [x] Verified both story outcomes from every unfinished projected state. Finished four controller routes and three visits to all 23 evidence sites.
- [x] Checked the early fade, light faults, original score, new hardware effects and two rigged creature variants. Tested shared progression and encounters on localhost with two separately rendered editors.
- [x] Replaced the missing development startup scene. Reopened and verified the equipped scene after archiving temporary tools and scene drafts.

## Furnished valley update

The [entry checks](Entry.md) cover interiors, locks, car seats, shared switches and the grades near Hemlock, North Spur, the mill and the pump house. This update supersedes the original stamina and exterior-only studies.

## Completed

- [x] Creative direction, roles and collaboration protocol documented.
- [x] Fourteen project-scoped specialist definitions installed.
- [x] Project opened from the repository in Unity 6000.7.0f1.
- [x] Existing HDRP 17.7.0 and Input System 6.7.0 identified.
- [x] Local Unity MCP connection used during integration.
- [x] Ten locations modeled within a single scene. Paths connect the town, river, industrial sites and forest.
- [x] Daylight, overcast, rain and night presets set up for visual review.
- [x] All ten reference camera views captured in Editor Play Mode at 2560 × 1440.
- [x] Reopened the saved scene after generation and verified references again after moving earlier drafts out of Assets.

- [x] Equipped the valley with the approved walker, an owner camera and the same full-body co-op prefab.
- [x] Verified walking, unlimited running, jumping, equipment, map state and market door interaction in Play Mode.
- [x] Verified movement, visibility, equipment, door state and synthetic radio audio between two local Netcode peers.
- [x] Tested short walks at all ten landmark viewpoints and added collision to the hall, lookout and relay platforms.

## Saved storm scene

- [x] Kept rain, wet surfaces and fog active on foot and at all ten landmarks. Checked 180 game camera views, including two views of every graded route.
- [x] Regraded 29 routes and the adjacent terrain. After relocating a fence at the southern bend, the walker covered 6.88 km of route centre lines without a stall.
- [x] Extended the woodland, planted banks, dressed the town and mountain sites, added vehicle interiors and tested 48 exits from the main river.
- [x] Tested the transition into and out of a swimming pose between two local Netcode peers.

The previous storm scene reference check counted 14,725 mesh renderers, 722 distinct materials, 113 lights, 4,756 mesh colliders and 287 dependencies. It found no invalid assignments or draft references. The 27,510,278 triangles include inactive objects and repeated mesh instances. Measure live frame cost separately from the scene inventory. See [Storm checks](Storm.md) for the coverage and remaining limitations.

## Earlier environment study

The earlier study contained 606 mesh renderers, 331 distinct mesh materials, 62 lights and 125 mesh colliders. The scene-wide mesh total is 2,912,571 triangles including repeated instances. The runtime walker adds up to 495,712 triangles per instance before culling. Neither figure measures per-frame rendering cost. The reference check found no invalid assignments or references into earlier generated scenes.

All 14 project roles reviewed the reference sheet against an intermediate Unity capture sheet. The team revised terrain, architecture, water, wet surfaces and weather after that review. Thirteen roles considered the tenth pass suitable as a visual prototype. After another two revisions, the materials specialist, technical artist and QA reviewer accepted the revised wet road. These reviews were visual assessments of captures. They do not certify production quality or the performance of the scene. Additional camera checks covered the town from above, secondary streets, cabin entry, industrial structures and ranger office exterior. Remaining visual differences are most apparent in the skyline, forest density, distant detail, surface transitions and wet reflections.

## Still open

- [ ] Continue checking off-road access, stairs, doorways, steep banks and movement along the edges of the graded routes.
- [ ] Verify performance and memory against agreed hardware targets, including a standalone player.
- [ ] Decide the shipping scene list. The development build list now opens the equipped valley and passed startup verification.
- [ ] Test a real LAN connection and live microphone playback. Review production character detail, performance, audio, story progression and weather transitions.
