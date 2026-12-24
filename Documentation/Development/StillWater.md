# Still Water

Alder Reach • 24 December 2026 • Protocol 17

## Installation

On another computer with Fault Line, leave Play mode. Choose **Assets → Import Package → Custom Package**. Open **Alder Reach - Still Water.unitypackage**, import all seven scripts and wait for compilation. Use the existing Alder Reach scene. Everyone needs the same version. See [Player](Player.md) for the earlier package order.

## The well

The first accepted jump fixes the number of people in the cutscene. The host counts as one. People who join while the sequence is playing see the same cast and continue from the same point as the group. Someone leaving cannot cut off the remaining jumps.

| Players present at entry | Jumps | Time to the pool, including the title |
| --- | --- | --- |
| 1 | 1 | 10.08 s |
| 2 | 2 | 12.56 s |
| 3 | 3 | 15.04 s |
| 4 | 4 | 17.52 s |
| 5 | 5 | 20.00 s |

Each subsequent jump starts 2.48 seconds after the last. The opening, shaft and chapter title retain their pacing. The cave flood timer starts at arrival, so all groups get the same hour underground. The return through the grate is unchanged.

## Sound

Water remains visible. Water impacts, isolated drips, spray accents, wading clips and wet boot layers stay silent, including at well entry, pool arrival and recovery after a missed jump. Regular ground contacts, breathing, equipment and creature cues remain in place. Rain, wind, roof patter and flowing river ambience continue in town. The outdoor storm mixer pauses in the cavern and returns on the way out.

## Implementation

- `AlderGame.cs` and `CreationPassage.cs` synchronize the number of jumpers in the same host update as the start time. The message layout changes in protocol 17.
- `CreationFilm.cs` builds a matching number of unnetworked stand-ins using the player rig. It conceals the actual player models during the sequence, then restores their renderers. `CreationConsole.cs` uses the corresponding arrival time for the chapter title and tutorial.
- `CreationSound.cs`, `PlayerFoley.cs` and `Soundscape.cs` remove water impact playback while keeping the source assets and visual simulation.

## Verification

The solo player jumped over the actual rim using the movement controller. The test observed one actor taking off, descending below the rim and disappearing into the shaft. The controllable walker arrived in the pool after 10.085 game seconds with 3,599.995 seconds on the flood timer.

Separate Unity Transport clients in one Windows editor exercised every party size in the table. The checks counted instantiated bodies on each client, observed each takeoff and fall, verified that the temporary bodies were removed and checked the remaining players at the pool. A fourth client joined partway through the three-person film and the fifth client left during the five-person film. Both films kept their initial cast. The test reset the shared chapter state between party sizes.

Audio checks inspected playback paths, loaded cue slots, the active storm mixer and foot contacts from dry ground through immersion. Recovery after a missed jump produced no water impact. The checks did not include a listening session, a standalone player build or multiple physical computers.

In a separate two-player run, the guest triggered the cutscene, completed four repairs, recovered at the checkpoint after a capture and opened the grate. Both players returned to the valley. The storm mixer resumed without splash voices. The test advanced the repair count and tide after the checkpoint check.
