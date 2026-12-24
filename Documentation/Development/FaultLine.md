# Fault Line

Alder Reach • Chapter 1.5 and the mill road • Protocol 16

## Playing with the update

Your host and all guests need the same update. On a computer running **Pale Echoes**, leave Play mode and choose **Assets → Import Package → Custom Package**. Open **Alder Reach - Fault Line.unitypackage**, import all items and let Unity compile. Use the same Alder Reach scene. See [Player](Player.md) for the earlier package order. No scene, account information or test scripts are in this update.

## Underground

All thirteen hunters are in the galleries when you enter. Look between timbers, behind the edge of the rock shelf or up at the hanging rail. Their hiding places stay put for the whole descent. Footsteps can draw one into the open. It checks for a clear view and warns its target before closing in. Follow the warning until the creature goes back behind cover.

| Hunter | Look for | How to get past it |
| --- | --- | --- |
| Wick | A pale shoulder emerging from the screen | Use **F** to switch off the beam. Wait until the Wick has lost interest. |
| Treadler | A figure coming out beside the broken stone | Release **Shift** and walk. |
| Rafter | A body hanging beneath the overhead track | Stop moving. Let it climb back. |

After a capture, you wake up by your party’s next unfinished regulator. If another player solved it during the fade, you catch up with them. Each of the 40 controls and the outfall has five separate standing positions. Completed repairs and collected evidence stay with the party. You get one flare and nine seconds of protection. A failed jump still puts you back at the crossing. Checkpoints last until the session ends.

## Driving North Spur 06

Take key **06** in the mill office. Press **E** at the left front door. Accelerate with **W**, steer with **A/D**, brake with **Space** and reverse with **S**. The front wheels straighten quickly when you release the steering keys. The driver's eye follows the pitch and bank of the wagon. After you stop moving the mouse for 0.85 seconds while rolling forward, the view settles back to straight ahead. You can look freely in reverse, at a stop and as a passenger.

Each headlamp has a 58° beam, a 164 metre range limit and a peak setting of 620,000 candela in HDRP. The flashlight’s range limit is 64 metres. Rain, fog and obstructions still limit visibility. Each reflector dims independently at close obstacles and recovers smoothly. Your own flashlight keeps its switch setting and stops illuminating the dashboard while you drive.

## Art and engineering

- **Stone** • The roof follows irregular fracture lines across adjacent bands. Weathered ledges, side cuts, iron-rich seams, calcite and hanging mineral deposits break up the silhouette. The survey frames have grain along their members, straps, bolts and drying splits. Cave rock materials use world-space triplanar projection to wrap the surfaces of overhangs. The supplied geometry retains its own UVs.
- **Sources** • The three CC0 scans are Poly Haven’s [Rock Face 03](https://polyhaven.com/a/rock_face_03), [Cliff Side](https://polyhaven.com/a/cliff_side) and [Rock 06](https://polyhaven.com/a/rock_06). Each family under `Assets/AlderReach/Resources/Creation/Stone` contains a 2K base colour, a 2K OpenGL tangent normal and a 1K linear HDRP mask. The mask packs a nonmetal surface, ambient occlusion, full detail and inverse roughness.
- **Systems** • `Karst*.cs` and `FaultSurface.cs` construct the terrain and its finishes. `Brood*.cs`, `Creation*.cs` and `AlderGame.cs` share fixed homes, hunter movement, victim identity, sight checks and recovery. The host keeps nearby collision geometry available around distant guests. `Spur*.cs`, `ReachPlayer.cs` and `ReachAccess.cs` handle the vehicle and driver's lights. The networking update changes the shared state layout.

## Checks in Unity 6000.7.0f1

| Test | Result |
| --- | --- |
| Solo traversal | The Play Mode controller went from the pool to the outfall, made all 12 jumps, completed 40 panels with 725 guided operations and returned to River Road. The accelerated simulation covered 3,729 seconds through the end of the return. The separate entry check used a running jump over the well rim. |
| Recovery | All 205 placements settled on solid ground with clearance and an interaction prompt. The closest pair of slots was 0.734 metres apart. The catch route test kept evidence after all 13 deaths. |
| Monsters | All 13 started in their dens and passed both the escape and capture runs. The separate delayed-update replay kept the same three representative bodies visible through 960 sampled frames. |
| Co-op | Five local Unity Transport endpoints agreed on the 13 locations. A late guest, reader immunity, simultaneous hunts in different galleries, victim identity, physical contact and return to the first regulator passed. A separate guest solved the first four repairs and was caught, then resumed at regulator 05 with the wagon key, evidence and flare intact. A late joiner arrived alongside. With the repair count advanced for the exit test, the flood interlock, group ascent and manhole return all passed. |
| Wagon | The 1.37 km run reached the transmitter. 39 route and occupancy checks plus 23 handling and lighting checks passed. The camera measured 0° of heading error at the mill and on a 13.8° incline about 496 metres into the route. Independent glare reduction was tested with a post in front of one lamp. A separate five-player run passed 19 checks, including all five seats, guest driving, braking, late arrival and transfer of the wheel. |
| Geometry | 3,297 checks across the cave and 12 gaps passed. All ten specimen tables were accessible. |

### Rendering cost and remaining limits

The editor captured 24 matched views with the flashlight on at 1120 × 660. Each included 19 warm-up frames and 67 timed samples. The median across view medians changed from 10.93 to 11.51 ms per frame. The corresponding median of the 95th-percentile times changed from 13.25 to 14.42 ms. These are short editor samples with the main control and encounter loops paused for a consistent view. The full simulated route measured 11.86 ms median and 15.71 ms at the 95th percentile.

This run used scripted input in the Windows Unity editor. It does not measure a standalone build, independent physical machines or a connection across the internet. Visible sharp junctions between some stone shelves and deep contact shadows can still occur under direct flashlight inspection. The gallery shows unretouched Play Mode views.
