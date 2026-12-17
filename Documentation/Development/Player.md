# Playing as the Alder Reach walker

Open the repository’s `HorrorGame` folder in Unity 6000.7.0f1. Choose **Alder Reach → Open the valley** and press Play. Click the Game view to give it keyboard and mouse focus. The walker starts next to the Route 6 shelter. The game starts in solo mode.

## Controls

| Input | Action |
| --- | --- |
| Mouse | Look around |
| W A S D | Walk |
| Hold either Shift key with a movement key | Run for as long as the key is held on land. Release to walk. |
| Space | Jump |
| F | Switch the right-hand flashlight on or off. It has no battery limit. |
| Hold right mouse | Lift the radio from the left rear jeans pocket. Release to put it back. |
| E | Use the door, wall switch, car door or marked object in front of you. Confirm a choice while examining it. Press E again while seated to get out. The Route 6 timetable and ranger desk map also open the field map. |
| M | Unfold or put away the illustrated map. Escape also puts it away. |
| Tab while the map is open | Switch to the town directory or back to the field map. |
| J | Review shared evidence. A/D browses the papers. Press J to return. |
| A/D and W/S | Change the selected answer or wheel, and turn the dial. Escape puts down a paper. |
| F2 or Escape | Open the co-op controls or resume. |
| F8 in solo | Switch between the walker and the [environment survey](AlderReach.md). Survey mode has its own camera controls. |

The camera follows the local player. The owner sees the arms, equipment and lower body. The head and pullover cast shadows without blocking the view. The partner sees the same rig with the face, hood, boots, hands, equipment and clothing visible. Breathing follows your pace. Running never drains a meter or requires recovery. There is no health display. The paper map is a static illustration.

## Doorways and parked cars

Walk speed is 2.1875 m/s and run speed is 5.8125 m/s after acceleration on level, dry-footed ground. Both speeds increased by 25%. The storm continues outdoors.

Near the Route 6 shelter, try **153** and **155 River Road**. Aim at a front door from within 2.55 m and press **E** to swing it open. The small switches inside the doorway control the sitting room and kitchen. The bedroom and washroom have their own switches. Front and rear locks agree. **159 River Road** is a locked example. A locked handle rattles. [Leave a Light](Night.md) adds shared keys to five addresses and one car.

Go to the blue estate wagon outside Alder Market. Aim at either front side door or its glass, then press **E**. Move the mouse to look around the parked cabin. Press **E** again to step back out. The game checks the ground and headroom beside the car, then checks the opposite side if needed. A partner can use the other seat. Driving and animated car doors are outside this pass. The burgundy saloon on River Road is locked.

## Walking through water

Keep using the movement keys in water. The player slows and raises his knees as the water deepens. In the river, the current carries him downstream as he starts swimming. Aim across the current and use a low shingle shelf to get out. If a high rock blocks the bank, back out and try farther along. The flashlight and radio remain available. This pass adds no drowning, health bar or damage.

Both clients use the same storm and share the player's depth through four bits in the existing motion packet. A partner can see wading, swimming and the transition back to walking. Use matching project versions for the two clients. Small drifting branches and individual splashes are local effects.

## Two players on a trusted local network

1. Use matching copies of this project on two computers. Open the same valley in both and press Play.
2. On one computer press **F2**, then **Host LAN** or **H**. The test uses Unity Transport on UDP port 7777.
3. On the other computer press **F2**, select the host address field with the mouse or Tab, and enter the first computer’s LAN IPv4 address. Select **Join** or press Enter. The default 127.0.0.1 only reaches the same computer.
4. Each person who wants to send voice can enable **Microphone** or press **V** in the menu. Resume play and hold the right mouse button to speak. The microphone starts off. Only the person transmitting needs to opt in. The radio animation also works in solo and with the microphone off.
5. Select **Leave session** or press **L** in the open menu to return to solo. Leaving resets microphone consent. Moving between solo and co-op resets the spawn point.

This is a direct-IP test. It does not include Internet matchmaking, relay, account authentication, transport encryption or host migration. Use a trusted LAN. Host and client independently simulate their own movement. Positions, aim, equipment and exertion are replicated. The host checks access, proximity and seat occupancy. Room switches, doors, seats, the investigation and the shared creature use protocol 9. Both players need the same furnished scene and code. Starting a new session resets these states. The game has no additional human NPCs.

## Project files

- `Assets/AlderReach/Valley/Alder Reach.unity` is the equipped scene. A single camera and listener serve each running game.
- `Assets/AlderReach/Player/Walker/Alder Walker.prefab` holds the 19-joint body. Its mesh banks and the market entrance asset must stay with their Unity metadata. The player is instantiated when the scene starts.
- `Player/Scripts` contains the controls, session menu, movement, body animation, contact sounds and voice processing. `Player/Editor` contains the clothing, head, hand and prop mesh generators. The two compact geometry files there come from the original Blender field kit.
- `Player/Art` contains the face and hand texture references generated from the approved original character. The garment maps, hair, hand poses and facial deformations are custom. The 64 mono sound clips in `Player/Foley` are original synthesized sounds.
- The installed networking package is Netcode for GameObjects 2.14.0. `Assets/DefaultNetworkPrefabs.asset` includes the current walker. The scene creates a host or client only when requested.

The original non-playable environment builder generates a separate fresh scene. Open the equipped valley to play. **Alder Reach → Player → Check player references** and **Alder Reach → Check scene references** run validation. Baking a new walker creates a new asset folder and updates the valley's player reference. Normal play needs no rebake.

## Storm validation on December 16, 2026

The later storm test exercised 48 landing attempts, including 14 that needed an angled approach or a retreat around rocks. The local two-peer test also checked transmitted depth, a visible remote swim stroke and a return to walking on land. See [Storm checks](Storm.md).

## Original walker validation on December 16, 2026

Unity Editor Play Mode covered spawning, walking, jumping and landing, the original sprint exhaustion and recovery (now removed), flashlight and radio state, the map, survey handoff, and operation of the market door. A short ground-contact and walking probe passed at each of the ten reference viewpoints. Testing did not follow every route between them.

Two Netcode managers in the same editor connected through separate Unity Transport endpoints on local loopback. The checks verified two owned and two remote copies, camera visibility, movement replication, radio and light reversal, and opening and closing the market door. The duplicate test camera and duplicate client renderers were suppressed for the host capture. The temporary test setup was removed afterwards.

A generated test signal crossed the radio in both directions and reached the playback buffer. In the final run each receiver accepted 22 packets and decoded 7,040 samples. Separate codec tests covered loss, reordering and buffer reset. Neither a physical microphone nor a second computer was used. The clips have not been evaluated on the player's sound system.

The full-detail model is 495,712 triangles per instance. Performance, production level-of-detail meshes, remote network conditions and standalone builds remain unverified. The face and clothing approximate the approved photos, with procedural movement and facial poses. The [latest verification](NightChecks.md) includes the corrected startup scene and two rendered editors on the same machine.
