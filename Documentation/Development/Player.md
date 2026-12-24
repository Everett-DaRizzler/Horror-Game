# Playing as the Alder Reach walker

Open the repository’s `HorrorGame` folder in Unity 6000.7.0f1. Choose **Alder Reach → Open the valley** and press Play. Click the Game view to give it keyboard and mouse focus. The walker starts next to the Route 6 shelter. The game starts in solo mode. There are no human NPCs.

Read the orange search notice at the shelter and the list at the checkout across the road. See [The Imitation](Night.md) for controls and [the walkthrough](Walkthrough.md) for spoilers.

In the three-house search use **H** to reopen evidence and **M → Tab** for the street directory. Decide together before jumping into the well. It takes everyone below for at least one hour of the same session. **J** and **M** open the underground records and route. The [chapter guide](Creation.md) explains the controls.

From the start, take **key 06** from the FLEET rack above the three gauges in the mill office. Anyone can collect it for the group. The driver enters the amber wagon at its front left door with **E**. Steer with **A/D**, accelerate with **W**, slow or reverse with **S** and brake with **Space**. Use **E** to park, then **E** to get out. There are three bench places behind the two front seats. If the driver leaves, a seated passenger can use **R** to take the wheel once the wagon has stopped.

While driving forward, stop moving the mouse to let the view settle straight ahead. Look around freely when parked or reversing. The twin road lamps take over from the driver’s flashlight. Leaving the wheel restores its previous switch setting.

[Downpour](Downpour.md) updates the walker and the storm. In first person, watch the right cuff and the fingers around the radio. To see facial motion, stand close to a teammate. Take a few steps inside Alder Market after crossing the wet street. The water carried indoors fades with each step.

## Controls

| Input | Action |
| --- | --- |
| Mouse | Look around |
| W A S D | Walk |
| Hold either Shift key with a movement key | Run for as long as the key is held on land. Release to walk. |
| Space | Jump |
| F | Turn the flashlight on or off while holding it. The battery lasts all night. |
| Mouse wheel | Swap the flashlight and the red signal pistol in the right hand. Putting the flashlight away hides its beam and preserves its setting. |
| Left click with signal pistol | Fire the single cartridge along your view, including straight into nearby surfaces. |
| F2, then V | Enable or mute your microphone for this session. When enabled, talk normally near a partner. |
| Hold right mouse | Use the radio at any distance. Release to put it away and return to nearby speech. |
| E | Use the door, wall switch, car door or marked object in front of you. Confirm a choice while examining it. Press E again while seated to get out. The Route 6 timetable and ranger desk map also open the field map. |
| M | See the next location, distance and direction. Tab switches to the street directory. M folds the map. |
| Tab while the map is open | Switch to the town directory or back to the field map. |
| J | Open the shared journal on the last main clue. A/D browses the papers. Press J to return. |
| A/D and W/S | Change the selected answer or wheel, and turn the dial. Escape puts down a paper. |
| F2 or Escape | Open the co-op controls or resume. |
| F8 in solo | Switch between the walker and the [environment survey](AlderReach.md). Survey mode has its own camera controls. |

The camera follows the local player. The owner sees the arms, equipment and lower body. The head and pullover cast shadows without blocking the view. The partner sees the same rig with the face, hood, boots, hands, equipment and clothing visible. Breathing follows your pace. Running never drains a meter or requires recovery. There is no health display. The paper map is a static illustration.

## Red Signal

You get one flare at the start and one each time you respawn. Unused flares never stack. Once you fire, the pistol stays empty until you die and return to the shelter. Your teammates keep their own ammo. Aim above the treetops for the longest sightline. Rain, roofs and mountains can hide a flare. The red light burns for up to 18 seconds. The count appears only with the pistol out.

During an active hunt, a closed door can buy time. A pursuer can open doors or smash a viable front window, climb in and follow you from room to room. An occupied car can also be breached. The heartbeat belongs to the targeted walker. After a catch the same creature can go after someone else. The victim returns to Route 6 with the investigation intact. The close-up and its sound arrive suddenly. Start with the volume low.

See [Red Signal](RedSignal.md) for test routes and limits.

## Flashlight and night testing

The flashlight casts a wider pool on the path and softens when you look at a nearby wall or paper. It reaches up to 64 m, with an 88° outer cone at distance that opens to 106° up close. Fog and cover still limit what you can see. Try Fern Creek and the hall at 159 River Road after two minutes of play. Press **F** to compare with the light off. The brighter edges leave the creature's existing detection angle and range unchanged.

For a quick chase test in the Unity Editor, start Play mode in solo or host a session. Select **Alder Reach / Survey camera** in the Hierarchy. In **Night Presence** under **Minutes from arrival**, set **Climax** to **0.2** during play. Walk along River Road toward the bridge with the map closed. The late phase starts at 12 seconds, and a pursuit needs an earlier appearance and a clear route. Stop Play mode to restore the scene's 19-minute setting. For normal timing and progression see [Creature direction](Night.md#creature-direction).

## Doorways and parked cars

Walk speed is 2.1875 m/s and run speed is 5.8125 m/s after acceleration on level, dry-footed ground. Both speeds increased by 25%. The storm continues outdoors.

Near the Route 6 shelter, try **153** and **155 River Road**. Aim at a front door from within 2.55 m and press **E** to swing it open. The small switches inside the doorway control the sitting room and kitchen. The bedroom and washroom have their own switches. Front and rear locks agree. **159 River Road** is a locked example. A locked handle rattles. [The Imitation](Night.md) adds shared keys to five addresses and one car.

Go to the blue estate wagon outside Alder Market. Aim at either front side door or its glass, then press **E**. Move the mouse to look around the parked cabin. Press **E** again to step back out. The game checks the ground and headroom beside the car, then checks the opposite side if needed. A partner can use the other seat. This car stays parked. Only the amber estate by the mill is drivable. The burgundy saloon on River Road is locked.

## Walking through water

Keep using the movement keys in water. The player slows and raises his knees as the water deepens. In the river, the current carries him downstream as he starts swimming. Aim across the current and use a low shingle shelf to get out. If a high rock blocks the bank, back out and try farther along. The flashlight and radio remain available. There is no drowning or health bar. See [Red Signal](RedSignal.md) for the latest contact and recovery rules.

Both clients use the same storm and share the player's depth through four bits in the existing motion packet. A partner can see wading, swimming and the transition back to walking. Use matching project versions for the two clients. Small drifting branches and individual splashes are local visual effects. Water contacts stay silent both above and below ground.

## Set up co-op

[Still Water](StillWater.md) uses **protocol 17**. Each guest who already has Fault Line (protocol 16) should back up local edits, exit Play mode and choose **Assets → Import Package → Custom Package**. Select **Alder Reach - Still Water.unitypackage**, import every item and wait for compilation to finish. Keep the original scene and Unity project link. Everyone needs matching code.

For an older distribution, reach the protocol 13 project first, import **Alder Reach - The Creation.unitypackage** followed by **Alder Reach - Pale Echoes.unitypackage** then **Alder Reach - Fault Line.unitypackage** and finally **Alder Reach - Still Water.unitypackage**. The Creation includes the flare respawn fix.

- **Existing co-op project** — Back up local edits and exit Play mode. Choose **Assets → Import Package → Custom Package** and select **Alder Reach - Downpour.unitypackage**. If Unity asks, install or upgrade Multiplayer Services 2.5.1. Import all listed items. This cumulative update keeps the scene already on that computer.
- **New player** — Extract **Alder Reach - Red Signal - Full Unity Project.zip** into a new folder. In Unity Hub, choose **Projects → Add → Add project from disk** and select the extracted `HorrorGame` folder. Then apply Downpour, The Creation, Pale Echoes, Fault Line and Still Water in order before joining anyone.

Open the project in **Unity 6000.7.0f1** with internet access for package downloads. Keep the existing Unity project link. Wait for compilation, choose **Alder Reach → Open the valley**, press Play and click the Game view.

One host can play with up to four guests. Everyone must use the same mode. If even one guest is on another network, choose **Online** for everyone, including players on the host's Wi-Fi.

## Online co-op

1. The host presses **F2 → Online (O) → Host Online (H)**. Wait for the join code. Choose **Copy code (C)** and send it privately to trusted players. Anyone with the code can try to join. Keep the game running.
2. Each guest presses **F2 → Online (O)**, clicks the join code field or presses **Tab**, then types the code or pastes with **Ctrl+V**. Choose **Join Online** or press **Enter**.
3. Press **F2** to check the connected count. The host can reopen this menu to copy the code again. **Escape** cancels a pending connection. A new session needs a new code.

Hosting or joining online starts anonymous Unity Authentication automatically. Unity Relay connects players without exchanging IP addresses or forwarding ports. A network that blocks Relay traffic or an outage can still prevent a connection.

## Up to five players on a trusted local network

1. The host presses **F2 → Local network (N) → Host LAN (H)**.
2. Guests press **F2 → Local network (N)**, click the address field or press **Tab**, then enter the host's local IPv4 address. Choose **Join LAN** or press **Enter**. The default `127.0.0.1` only reaches the same computer.

Both modes require Still Water on all computers (protocol 17). LAN uses direct UDP on port 7777. Use a trusted local network. LAN has no transport encryption and requires no Relay connection or service sign-in.

## During either session

- The microphone starts off. Each player can press **F2 → Microphone (V)** to opt in, then resume play. Speech is clear up to 3 m and fades to silence at 18 m. Hold right mouse to reach all living teammates by radio. The radio animation also works in solo and with the microphone off.
- **F2** shows the connected count. If the group is full, a player must leave before another can join. Late arrivals start at an available Route 6 spot with the group's evidence and world state. The host checks access, proximity and occupancy of each car's two front seats. Each player's computer simulates their movement and shares position, aim, equipment and exertion.
- Press **F2 → Leave session (L)** to return to solo. Leaving turns the microphone off. Changing between solo and co-op resets the spawn point. If the host chooses **End session (L)** or disconnects, the session ends for everyone. There is no host migration.

## Project files

- `Assets/AlderReach/Valley/Alder Reach.unity` is the equipped scene. A single camera and listener serve each running game.
- `Assets/AlderReach/Player/Walker/Alder Walker.prefab` holds the 19-joint body. Its mesh banks and the market entrance asset must stay with their Unity metadata. The player is instantiated when the scene starts.
- `Player/Scripts` contains the controls, session menu, movement, body animation, contact sounds and voice processing. `Player/Editor` contains the clothing, head, hand and prop mesh generators. The two compact geometry files there come from the original Blender field kit.
- `Player/Art` contains the face and hand texture references generated from the approved original character. The garment maps, hair, hand poses and facial deformations are custom. The 64 mono sound clips in `Player/Foley` are original synthesized sounds.
- Networking uses Netcode for GameObjects 2.14.0 and Unity Multiplayer Services 2.5.1. `Assets/DefaultNetworkPrefabs.asset` includes the current walker. The scene creates a host or client only when requested.

The original non-playable environment builder generates a separate fresh scene. Open the equipped valley to play. **Alder Reach → Player → Check player references** and **Alder Reach → Check scene references** run validation. Baking a new walker creates a new asset folder and updates the valley's player reference. Normal play needs no rebake.

## Storm validation on December 16, 2026

The later storm test exercised 48 landing attempts, including 14 that needed an angled approach or a retreat around rocks. The local two-peer test also checked transmitted depth, a visible remote swim stroke and a return to walking on land. See [Storm checks](Storm.md).

## Original walker validation on December 16, 2026

The [five-player milestone](ImplementationStatus.md#five-player-lan) records the LAN tests. The checks below describe the original baseline. See [Last Watch checks](LastWatch.md#checks) for protocol 10.

Unity Editor Play Mode covered spawning, walking, jumping and landing, the original sprint exhaustion and recovery (now removed), flashlight and radio state, the map, survey handoff, and operation of the market door. A short ground-contact and walking probe passed at each of the ten reference viewpoints. Testing did not follow every route between them.

Two Netcode managers in the same editor connected through separate Unity Transport endpoints on local loopback. The checks verified two owned and two remote copies, camera visibility, movement replication, radio and light reversal, and opening and closing the market door. The duplicate test camera and duplicate client renderers were suppressed for the host capture. The temporary test setup was removed afterwards.

A generated test signal crossed the radio in both directions and reached the playback buffer. In the final run each receiver accepted 22 packets and decoded 7,040 samples. Separate codec tests covered loss, reordering and buffer reset. Neither a physical microphone nor a second computer was used. The clips have not been evaluated on the player's sound system.

The original full-detail model measured 495,712 triangles per instance before the [Downpour changes](Downpour.md). Performance, production level-of-detail meshes, remote network conditions and standalone builds remain unverified. The face and clothing approximate the approved photos, with procedural movement and facial poses. The [latest verification](NightChecks.md) includes the corrected startup scene and two rendered editors on the same machine.
