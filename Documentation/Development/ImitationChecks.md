# The Imitation | Play Mode checks

December 22, 2026 · Windows · Unity 6000.7.0f1 · HDRP 17.7.0 · Direct3D 12 · Netcode for GameObjects 2.14.0 · LAN and Relay protocol 13

## Route checks

A separate copy of the equipped scene ran the following checks. Its scene file matched the repository byte for byte. See the [walkthrough](Walkthrough.md) to repeat the routes manually.

| Test | Result |
| --- | --- |
| State transitions | 144 reachable unfinished combinations, 352 transitions, 14 legal finishing choices across all combinations. Each unfinished combination can still reach all three endings. |
| Layout and artwork | 270 checks passed, including all 29 runtime print surfaces, the journal index, title, footer, choices and retry text. Text measured using Unity's built-in game skin. |
| Main | 250 checks passed. The route finished at North Spur with zero optional reports. Early attempts at both side endings were denied. |
| Shelter | 270 checks passed. All 23 locations visited, with the hall before the lookout. |
| Intake | 285 checks passed. All 23 locations visited, with the ranger first, the lookout before the hall and some main leads examined early. |
| Five local players | 84 checks passed. Each guest contributed. Shared state, private reading, real host checks, switches, truck, light, keys, death, reconnection, capacity, ending and matching server time all passed. |
| Upgrade and Unity Relay | Imported the cumulative package into a separate Red Signal project. Five authenticated players connected to Unity Relay. All five got the first three main leads, the 159 River key and both door unlocks. A sixth was rejected, then filled a vacancy and saw the evidence. The host ended the session. An earlier run timed out after a gap in the system clock. |

The controller tests staged the walker at the objects. They used the motor, actual focus rays, switches, seats and host-side submission checks. Progress and keys were earned in game. Wrong answers were retried. The tests used a fresh round per outcome and checked that a default selection never ends the search. Each route ran again after the journal adjustment.

## Sound and visuals

- Inspected Direct3D frames of the search notice, the bedroom drawing, Jo’s diary, the mill desk and the relay door. The scene audit passed for all 23 unique anchors and the four stable puzzle circuits.
- Measured the runtime starts of the 7.12-second practice tape, 5.92-second intake and 19-second radio/sprint sequence. Checked the main camera turn, the delayed dismissal, the end of playback and the journal reopening at the tape with North Spur next.
- The main radio and mill use processed synthetic speech. Nobody’s microphone is sampled for these clips. A text transcript and timed radio subtitles carry the dialogue.
- All 14 project role profiles were checked against the project’s MCP settings. The lead and three active subagents performed separate read-only session probes for both applications. Each reached the live Alder Reach scene and the default Blender scene. These checks establish availability at test time.

## Limits

All instances ran on one PC. The five-player route ran over local networking. The separate live Relay test covered joining, early evidence, locks, synthetic voice routes, capacity and reconnects. Separate physical computers, human puzzle comprehension, a continuous unassisted hike across the valley and every display configuration remain untested. The artwork changes at Play startup, so the editor’s design view can show earlier ink.
