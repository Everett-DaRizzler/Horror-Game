# Pale Echoes

Alder Reach • 23 December 2026 • Protocol 15

## Before playing

Start the existing **Alder Reach** scene. Keep the editor in Play mode for the whole session. For another computer that already has The Creation, import **Alder Reach - Pale Echoes.unitypackage** using **Assets → Import Package → Custom Package** while out of Play mode. Select everything and wait for compilation. The [player guide](Player.md) explains older projects, LAN and Relay.

- **The wagon** — Cross the truss bridge and turn north at the logging spur. In the mill tally office, look between the chalkboard and the time clock, above the three gauges. Take brass key **06** from the FLEET rack with **E**. The whole group can use the amber wagon at the gate 33 m east. The front left door is the driver's seat. The map shows the key bearing until someone takes it, then tracks the wagon.
- **The relay** — You can drive to North Spur immediately. The last transmission still needs the recording from Spool 7. The key and recording can be collected in either order without skipping or duplicating any of the case pages.
- **The well** — The opening in the yard at 171 River Road has no cover, key requirement, objective pin or interaction prompt. There is still a journal in the safe. One person jumping over the rim takes everybody below, including passengers in the wagon. Agree before jumping. The trip is available once per round before the ending. It takes at least an hour on the host's game clock. Checkpoints last for this session.
- **The return** — Complete the 40 repairs and wait for the flood interlock to release. Use **E** at the broken grate. The group emerges beside the manhole with its evidence intact. Check **M** for the next lead. Time underground still darkens the valley. The surface encounter director discounts that interval so an early visit alone cannot force the climax.

## Following the experiments

There is a specimen table on the left after the first regulator of each chamber. Aim at it, then use **E** to open or close the slip. **J** opens the recovered regulator logs. The tables add context without adding another lock to the main route. Use **F** between the working lamps.

The first two displays put a mineral replica beside an everyday object. The next three show what the growth can do with a bell, a steady water supply and a recording. The exchange connects that growth to the town's phone lines. The final four displays trace the change from a light-sensitive layer to a human face, an answering hand and an empty skin. The records explain how the search calls gave the creatures voices. The extra caller and the dates remain unresolved.

## Encounters

| Creature | What draws it | How to get away |
| --- | --- | --- |
| Treadler | Running footsteps | Drop to a walk or stop |
| Wick | Your beam | Switch it off with **F** |
| Rafter | Movement | Stop until it leaves |

The revised creatures use three Blender-built bodies and a shared articulated head with 51 joints in the rig. Approximately 80,000 triangles form each complete creature. Close-ups reuse the same meshes. The two new Sound effects are **Heel** and **Arc**. The Rafter uses the existing cave call.

Seven stretches can trigger a brief nonlethal apparition. The host chooses a moving player on the ground and shares the target, species, time and spent locations. There is a 38-second minimum separation, and active hunts can suppress an appearance. A player who joins late inherits the spent locations. Lethal contact shows the species that caught the player, then returns that player to the checkpoint. The [chapter guide](Creation.md) covers the controls and remaining machinery.

## Verification

These checks used the Unity 6000.7.0f1 editor on one computer. The saved valley scene and its encounter settings stayed unchanged.

| Test | Result |
| --- | --- |
| Investigation | 516,235 logic assertions across 1,558 routes, 23 case IDs and three outcomes. The three-house Play Mode regression passed 31 checks. |
| Key and vehicle | Pickup on a fresh round, wall and distance rejection, reset, independent tape, duplicate seating, blocked exits, braking and a 1,370 m drive with five seats occupied. |
| Five local network endpoints | A guest took the shared key, drove with a passenger and handed off the wheel. All endpoints agreed on five occupants, including late arrivals. |
| Underground networking | A guest initiated a descent with the car key and no safe progress. The host rejected distant entry and invalid puzzle submissions. The test covered shared scares, checkpoint respawn, a late third endpoint, radio and proximity packets, interlock refusal and return. The test advanced the final count and tide to exercise the return separately. |
| Cave | 3,297 geometry checks, 12 parkour paths, ten interactive exhibits, seven one-shot encounters, and the avoidance, close-up, death and recovery paths for all three species. |
| Continuous solo traversal | Two runs each covered 1,811 m in about 3,756 simulated seconds. Each completed 725 legal operations on 40 panels, cleared 12 jumps, handled 18 threat checks and triggered all seven scares. Zero fall resets and zero captures. The player returned to River Road with the first lead still open. The tests advanced game time in accelerated frames and used the real movement controller with guided puzzle inputs. |

## Frame timing

The underground camera bypasses surface foliage, street lighting and shadow updates. The lamps, collision and surface objects are still available when the party returns. The chamber title hides the initial build. Nearby rock and fixtures prepare in small steps as the player advances. A warp can require immediate construction. Repeated panel indicators share mesh data.

To compare equivalent views, each chamber run sampled 67 frames after warming up in 19 positions and light settings. Six additional angles checked the valley after returning. All used a 1120 × 660 render target and the same lighting clock. Measurements exclude camera movement, puzzle input and other controls. The gallery presents Unity captures from the visual inspection before the last scheduling change and separate views of the creatures and tables.

| Fixed camera test | Earlier project | Revised project |
| --- | --- | --- |
| Underground median of the 19 per-view frame times | 12.54 ms (79.8 FPS) | 11.13 ms (89.8 FPS) |
| Underground median of per-view 95th percentiles | 15.29 ms | 13.86 ms |
| Valley median of the six per-view frame times | 21.18 ms (47.2 FPS) | 25.58 ms (39.1 FPS) |
| Valley median of per-view 95th percentiles | 24.77 ms | 33.35 ms |

Fifteen of the nineteen cave views were faster. The six matching flashlight-off views averaged 0.007 in screen brightness compared with 0.059 lit, sampled on a grid using weighted sRGB values. These are relative image values. The outdoor result varied across sessions and all six views were slower than the initial baseline. In a fresh session the same six outdoor shots measured 24.319 ms before a brief cave visit and 24.325 ms afterward, about 41 FPS both ways. That pair did not reproduce a lasting loss on leaving the cave. The cause of the gap from the original outdoor baseline remains unresolved. A separate attempt to split foliage shadow draws did not benefit the selected views, so that change was removed.

During the two complete crossings, the median interval between measured frames moved from 13.11 to 12.72 ms. The 95th percentile moved from 16.87 to 16.60 ms. The worst interval increased from 99.05 to 230.54 ms. Five frames exceeded 48 ms on the second run, four in the first chamber. The second run also played the full descent before the measured crossing. The first run advanced past that sequence. Visibility and interaction checks were repeated after switching to incremental geometry preparation. All ten tables could be reached and inspected, and the 3,297 route checks passed again.

These figures describe scripted camera tests in the editor. Standalone performance, sustained play over Relay, subjective fear and the time a person takes to solve each repair remain unmeasured. The concept images are art direction. Some close-up silhouettes still show the construction of the meshes.
