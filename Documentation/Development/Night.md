# Leave a Light

Open **Alder Reach → Open the valley** in the HorrorGame project. Play the scene at `Assets/AlderReach/Valley/Alder Reach.unity`. Click the Game view once. Look for an orange paper at the Route 6 shelter. Read it and look across the road. The player can ignore both introductory papers, take either route first, split the work with a partner and return to earlier leads. Start a new session for a fresh round. There is no disk save.

| Input | Use |
| --- | --- |
| E | Examine a paper, turn in a choice, operate a switch, open a door, sit down or get out |
| J | Open the shared papers or return to the object being examined |
| A and D, or left and right | Browse papers, pick an answer or select a dial wheel |
| W and S, or up and down | Change the selected digit |
| Esc | Put away the current paper |
| M, then Tab | Switch between the field map and a town directory with the player's position and heading |
| F | Toggle the flashlight. Put a paper down first. |
| Right mouse held | Use the radio, including while reading |

See [Player](Player.md) for walking, running, jumping and connection instructions. **E** remains the interaction key. There is no stamina limit, combat, health bar or human NPC in the valley. A few lights flicker. The game contains sudden sounds, rapid movement and brief interruptions to lighting.

## Investigation

Twenty-three registered sites include two introductions, two chains of evidence, a comparison, two final choices and five optional reports. Keys work at either entrance. Wrong answers leave every object available. Some locks never have a key. The last choice explicitly warns that it ends the round for everyone and starts on the option to keep exploring. After the final image and card, E lets you stay in the valley. The record and outcome remain fixed until a new round.

The [story ledger](LeaveALight.md) and [solutions](Walkthrough.md) contain spoilers. The street names and addresses are authoritative. West and east are the names on the rounds. On the field map +Z points east and −X points north.

AlderGame owns a NightShift on the local camera. Leaf order is shared with the anchors in the scene. NightReader and StreetDirectory draw the book and maps, while NightBook holds the state transitions and NightCopy supplies the writing. The owner uses the same centre ray as the front doors. The normal reach is 2.55 m. FileRpc accepts a page index and a proposed action from its owner only. The host checks the nearest physical point, seat or line of sight, the 2.84 m upper bound, dependencies, light settings and answer. The slightly longer bound tolerates body and camera movement between messages. Seen and solved are independent masks. Never shuffle the IDs or the 371 access entries on one peer alone.

Protocol 9 uses the host walker's NetworkVariables for the round and encounter. The client applies the key state before the door bits on late join. The first accepted final choice fixes the outcome and server time. A peer who joins late sees the current state. Audible perspective and local controls are per listener. The vehicle, switches, creature, discoveries and conclusion are shared. The local owner still supplies movement as in the existing trusted LAN test.

## Time and light

The opening is already wet. DarkHours fades from 21 to 119 seconds by default and stays at night. Sky illumination goes from 181 to 18.1 lux. Sun intensity falls from 39 to 4.15 lux. Fog distance falls to 88.6% of the starting distance. Precipitation and wet surfaces continue. The scene profile is cloned before adjusting the volume. A session resets to its own start time. A joining client uses server time.

The baked array controls 266 light sources. There are 28 failed wall switches and three dead street lamps. Forty-five indoor lights and seven streetlights have intermittent supply. An intact rocker can still move on a dead circuit. Four puzzle switches are wired to stable fixtures. Flicker is calculated from seed and time on each peer. The flashlight adjusts its focus with the surface in front of the walker. Nearby surfaces receive dim bounced light. The terminal sequence uses physical lights and only steers the gaze of a nearby walker. [Interior fittings](Interiors.md) covers domestic detail and the local shadow budget.

## Creature direction

There are two rigged variants. One may be present at a time. Tune the NightPresence component on the scene camera. Set sequenceSeed to a nonzero value for repeatable random choices with the same player behaviour. Zero selects a fresh seed.

| Phase | Starts when the first condition is met | Behaviour |
| --- | --- | --- |
| First signs | A suitable viewpoint and the opening delay | A crossing behind cover or a distant shape, typically 34–61 m out. Looking straight at it or catching it in the beam can drive it away. |
| Closer | 2.8 minutes or three progression marks | Shorter, slower approaches. A shape can stop, watch and shadow someone. |
| Hunt | 11 minutes or a carbon copy with at least eight progression marks | A subset of appearances can lead to sprints, searches and close calls. |
| Late | 19 minutes or both carbon copies | Shorter intervals, a higher chance of pursuit and more nearby sounds. |
| Conclusion | A ticket is accepted | New encounters stop. The same event plays at the selected place for both players. |

The host selects an eligible grounded observer outdoors. Six authored crossings can occur once each. Candidate starts are checked against both players' sightlines and proximity. Outside authored encounters the director samples the periphery, road and cover near the observer. The audience can miss a crossing entirely. Reading, using a map, sitting in a car or entering deeper water protects a walker. The other player can still be pursued.

The actor starts in Cross. It can enter Still, Shadow or Rush. It hunts by sight, light and motion. The base alert range is 27 m, a torch cast can extend that to 41 m, and running or speaking can be noticed within 11 or 14 m. Perception tests obstruction. It can change focus to the other player. Search starts after loss of sight or a blocked route, samples near the last known position, allows one reacquisition and expires after 4.9 s by default. Rush lasts up to roughly 10–14 seconds. Reach requires a clear line and comparable height within 2.43 m. Contact has no damage. Withdraw favours trees, walls and turns. Fold is a crouch under cover. The actor must get out of sight or beyond the distant limit to retire. A failed appearance retries after a delay.

StalkerPath uses physics checks against outdoor surfaces, a water-depth limit, the packed forest trunks and a body sweep. It checks the floor between steps, including the plank seams, and uses a bounded incremental local grid search when the direct path fails. It rejects the narrow cavities between the market canopy braces. Motion advances by distance and time, with separate rates for a charge and a retreat. The network sends a pose, current state, shared movement distance, encounter serial and timestamped sound cue. The local skeleton solves its feet and bends, turns and reaches from that state. Client positions ease toward received positions. No baked NavMesh or extra package is needed.

## Sound

Two Suns has three phase-aligned stereo loops of 72 seconds each at 44.1 kHz. The opening drone leaves gaps. A motif gains prominence with progress, and a close pursuit introduces a third layer. A nearby shock briefly cuts the mix back. Reading and speaking lower the score. A separate 23-second piece follows the final cue. The state machine avoids replaying expired cues for late joiners.

The 70 hardware takes and 14 encounter recordings are original synthesized 48 kHz mono PCM. Variations include latch tension, release, wood or metal travel and final frame contact, working and defective switches, vehicle handling, settling upholstery, paper, keys, steps, air and branches. The hinges only play a closing impact once they reach the frame. Ear-level distance, obstruction and room response affect playback. The game still uses the existing storm, footsteps and player voice system. There is no sampled actor dialogue.

## Rebuilding and checking

Use the equipped scene as delivered. For reconstruction on an independent copy of the furnished scene, complete [interior assembly](Interiors.md) first. Use a fresh identity root and Kit bank for each stage, flush meshes, save assets, and save to a new scene between stages. Run InvestigationBuilder, then HoursBuilder and HardwareBuilder, then PresenceBuilder and ScoreBuilder. Run NightAudit.Finish once to widen the five narrow bedroom hinges and tune the terminal light. Use the existing generated assets and WAV files in Storm. Avoid appending a second stage to an already equipped scene.

Run **Alder Reach → Player → Check investigation and night** in Edit mode. The command also checks the entry registry. It verifies anchor order, home references, key pairs, the puzzle lights, terminal fixtures, two skinned creatures, crossings and audio. Follow it with the [play checks](NightChecks.md). The development build list opens the equipped valley. The startup check loads that scene and verifies references after a fresh import.
