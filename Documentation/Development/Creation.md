# Chapter 1.5 • The Creation

This optional chapter begins behind Hal Moss's house. The surface investigation, the wagon and the cavern all support one to five players. Start in the existing Alder Reach scene. [Player setup](Player.md) covers the update and connections. The [spoiler guide](Walkthrough.md) gives the safe combination, exact addresses, mill answer and final choices.

## Before jumping

Read Hal's sitting room note at 171 River Road. Find the paper taped beside the bedroom safe. It gives two addresses. The two households can be searched in either order. Use **E** at each piece of evidence so the whole party can look it up with **H**. Read the wall first when assembling the number, followed by the three circles in paper order. Type the six digits at the safe or select wheels with **A/D** and change them with **W/S**. Press **E** to try the handle.

The safe contains a shed key, six dated pages and four prints. **E** advances the pages. The key is already shared. The main investigation continues through the shed. The unmarked well is open from the start, once per round. You can enter before finding the safe.

**Agree as a group before jumping.** Run toward the centre of the well in the southwest yard of 171 and press **Space** before the rim. One person entering brings the whole party. Each connected player at that instant gets one jump in the film. A solo player sees one jump. Later arrivals and departures leave the shot unchanged. Allow an uninterrupted session of at least one hour below. Keep the host running. Checkpoints work in the current round and do not create a disk save.

## Downstream

Look up from the pool for the shaft. Wade toward the warm lights. The route runs for about 1.7 km past a survey gallery, a submerged bell chamber, a hoist, fossils, an exchange, a silver seam, the nursery, isolation ward and storm works. Four repairs open each successive gate. The player who finishes a repair advances the group. Anyone can work on a panel independently.

| Action | Input |
|---|---|
| Find the next regulator | Follow the amber light and distance marker |
| Inspect a specimen table, work a regulator or crawl under the grate | Look at it and press **E** |
| Select and operate a control | **WASD** or arrows, then **E** |
| Undo or restart the current repair | **Backspace** or **R** |
| See a maintenance hint | **H** |
| Follow a guided solution | Press **H** again within nine seconds. If needed this restarts that panel. Follow the amber outline. |
| Put the panel down | **Esc**. An unfinished attempt stays available to its player. |
| Read recovered records | **J** or **M**, then **A/D** for entries and **W/S** for chambers |
| Cross a broken span | Hold **Shift** and **W**, then jump just before each yellow edge |
| Talk | Nearby voice and hold-right-button radio follow the surface controls |

Use **F** to search the unlit galleries. Each chamber contains a different specimen on a workbench. Press **E** to read its label, then **E** again to put it down. These experiments show how the growth learned to imitate people. Watch the gaps between timbers, the shoulders of the path and the tracks overhead. Each hunter waits in its own hiding place. A warning names the creature that has picked you out.

The Treadler listens for running. Walk. The Wick follows a lit beam. Switch it off with **F**. When the Rafter drops, stop moving. A fall returns you to the approach. After a capture you wake up facing the next unsolved regulator. After repair 40 you wake up at the grate. You keep the group’s completed repairs and evidence, receive one flare and have nine seconds of protection.

## The outfall

The downstream current takes 60 minutes of the host's game clock to subside, starting at the pool. It runs in parallel with the puzzles. A fast group may finish the repairs before then. The ledger shows the remaining time. After repair 40 the final four regulators each contain two additional evidence sheets. These investigations are optional and stay accessible even at low water. They deal with return times through different pipes, damaged negatives, missing sound edits and property belonging to six beds.

Mark a row with **A/D** and move with **W/S**. Use **H** for a hint, **Backspace** to erase one mark, **R** to clear an unfinished sheet and **E** to file it. A completed pair opens a memo. Finish all four for the dispatch transcript. Each player keeps their own annotations for this round. These cases do not change the exit or the ending.

Once all 40 repairs are done and the flood interlock releases, use **E** near the bottom of the broken bars. Everyone crawls out together in the return sequence. You will be beside a manhole on River Road. Press **M** to resume the next surface lead. The sky continues to darken, but the encounter director discounts the time spent underground.

## The mill office wagon

The **FLEET** rack above the three gauges in the mill office holds key **06** from the start. Press **E** to take it for everyone. The amber estate waits about 33 metres east of the office. **E** at the left front door takes the wheel. The right front door takes one passenger. Use the back doors for the other three. The centre seat fills when the outside place on that side is occupied. The map tracks the wagon after it moves. Keep following the clues to Spool 7 before the final transmission.

Drive with **W**, steer with **A/D**, slow and reverse with **S**, and brake with **Space**. **E** while moving parks the wagon. **E** when stopped steps out. If the driver leaves, a remaining passenger can claim the empty wheel with **R** at a full stop. The driver’s view settles along the wagon when moving forward. The twin headlights replace the driver’s flashlight until dismount. Take the spur down to Route 6, turn left, then turn left up North Spur. Park by the relay and finish the approach on foot.

## Design references

- The isolation bank uses a cross-shaped contact pattern inspired by [Simon Tatham's Flip](https://www.chiark.greenend.org.uk/~sgtatham/puzzles/doc/flip.html). Pipe topology, numbered strata and vent sightlines also draw on the rules in the [logic puzzle collection](https://www.chiark.greenend.org.uk/~sgtatham/puzzles/index.html).
- The cisterns adapt the pour-until-full-or-empty constraint in [Australian National University's water jug exercise](https://science.anu.edu.au/engagement/science-lab-experiments-home-school/can-you-solve-water-jug-puzzle).
- [Scott Nicholson's escape-room design paper](https://scottnicholson.com/pubs/askwhy.pdf#page=17) informed the connection between each task and the place where it appears. The controls and records belong to the water district. A person repairing a line discovers how it came to carry a voice.

The boards, writing, meshes and sound generators are original project work. The cabin, actors, surface creatures in the photographs and valley materials come from the existing game. [Pale Echoes](PaleEchoes.md) documents the previous update. [Fault Line](FaultLine.md) covers the current cave, hunters, shared checkpoints and wagon.

## Implementation and checks

The original release checks below are historical. See [Fault Line](FaultLine.md) for the cave and [Still Water](StillWater.md) for the well sequence.

- Surface changes live in the player scripts under `Assets/AlderReach/Player/Scripts`. The `Neighbour` files add the physical evidence and a shared safe. The existing 23 case anchors keep their IDs. The host checks the submitted code, the two discoveries, the note, position and sight. Four spare bits preserve progress across a respawn or a late join.
- `SpurCrew`, `SpurRoad`, `SpurWagon`, `SpurBody` and `SpurSound` handle seating, road contact, lighting, steering and audio. Only the driver sends controls. The host owns the pose, seats, brakes and key check. Four contact samples and collision tests guide a road vehicle. Rollover and damage simulation are outside this model.
- `CreationPassage` uses the existing networked walkers. The shared phases cover surface, descent, underground, ascent and returned. The original scene stays loaded so the party retains evidence, keys, vehicle state and voice. `Karst` builds the separate underground route at runtime and activates nearby sections. `CreationFilm` uses one copy of the original rig per player at entry and drives the camera for descent and ascent. `CreationFauna` synchronizes underground targets. `CreationSound` retains seven cue slots. The two water cues are retired.
- `SluiceBoard`, `CreationConsole`, `CreationLog` and `CreationArchive` contain the main repairs, records and optional files. The host checks range, order and a bounded replay of the operations against a fresh board. It rejects stale submissions. Peers receive the shared count, from which they can recover the records. The ten rule families cover connecting pipes, decanting, contact switches, reading strata, mirrors, counterweights, sliding plates, sealing leaks, sightlines and linked bells.
- `Assets/AlderReach/Resources/Creation` holds the Blender mesh streams and printed exhibits. The chapter needs the existing valley, player, HDRP and co-op packages. No new packages or external services are required. The family update excludes the Unity scene so each computer keeps its own scene settings. The host sets the encounter pace.

## Verification on December 23

Tests used Unity 6000.7.0f1 in the saved Alder Reach scene, plus focused C# checks. Three active specialists and the lead checked the Unity and Blender MCP endpoints. The saved scene retained the owner's timing values of 1.5, 5, 13 and 19 minutes. Clues can advance phases earlier.

| Check | Outcome |
|---|---|
| Safe | The numerical check evaluated every six-digit entry. One code passed. In Play Mode, 31 checks covered both search orders, range, prerequisites, printed evidence, the key and reset. |
| Story | 82 complete scripted routes across the three existing endings. All 23 original page IDs retained. |
| Machinery | All 40 repairs solved in 725 legal operations on the guided routes. Checks included invalid submissions, undo, reset and the flood interlock. |
| Cavern | 3,297 geometry checks, 12 parkour runs and inspection of 13 locations and camera angles. Camera inspection caught a tree cutting across a shot of the well. The amended reverse shot was recaptured. |
| Optional exhibits | Each of eight sheets had a unique solution across 423,380 candidate filings. All 24 cabinet orders passed. The Play Mode component check passed 34 assertions. |
| Creatures and sound | Tested escape, deliberate capture, checkpoint recovery and evidence retention for each of the three creatures. Sample checks confirmed nine non-silent clips with absolute peaks at or below 0.91. They do not establish listening quality. |
| Wagon | The mill drive covered 1,370.17 m in 7,496 controller steps with five occupied seats. Tested key rejection, passenger controls, reversing, brake, steering and blocked doors with a clear fallback. |
| Multiplayer | Unity Transport sessions on one computer covered separate clue collection, a late join, radio and proximity samples, shared descent and return, respawn, a guest driver and five distinct seats. A passenger could claim the empty wheel while stopped. Duplicate claims were refused. |
| Continuous crossings | Both automated runs completed the route and returned through the manhole. The first exposed repeated ambushes during log reading. The second took 3,750.8 simulated seconds from controller start to return, traversing 1,810.95 m with 12 jumps, 18 threat responses and no captures or fall resets. |

The crossing scripts compressed game time and used the actual movement controller, station inspections and valid repair sequences with scripted delays. The separate creature checks forced encounters. The route clock excludes the staged start and the cutscene before the pool. These are regression checks. Human solving time, perceived fear, standalone frame rate and a real multi-computer Relay session remain unmeasured.
