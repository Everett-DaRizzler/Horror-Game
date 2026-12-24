# Inside Alder Reach

Open the HorrorGame project and choose **Alder Reach → Open the valley**. The equipped scene is `Assets/AlderReach/Valley/Alder Reach.unity`. Press Play, then click in the Game view. See [player controls](Player.md) for the map, flashlight, radio and co-op controls.

## A short route

1. At the Route 6 shelter, walk to **153 or 155 River Road**. Aim at the door from within 2.55 metres. Press **E** and let the door swing. If you stand in its path it will wait for you to move.
2. Use the wall switches inside. Try the bedroom and washroom doors, then leave by the back. At **159 River Road** the handle rattles and both entrances stay locked until a shared key is found.
3. At the market, aim at a front door or side window of the blue Coastline wagon. Press **E** to sit on the side you face. Look around and press **E** again to leave. The exit check looks for ground, headroom and other players beside the vehicle. Both front seats can be used at once.
4. On Cedar Avenue, visit 105 for the upright piano, 107 for the writing table and 109 for the television. Look for the potting trays, fishing tackle, timber and bicycle repairs in the workshops.
5. Visit the hall, lookout, mill tally office, relay, pump house and ranger office. Use the ranger desk map to bring up the field map.

## What works

| Area | Scope |
| --- | --- |
| Homes | 41 furnished homes with sitting rooms, kitchens, bedrooms and washrooms. 31 unlocked properties and ten locked front and back. |
| Other doors | 16 yard workshops, seven door leaves across six landmarks and six locked service entrances or bays. The market's glass door uses its original separate hinge. |
| Lighting | 164 residential switches and six landmark switches. Each responds to **E** and has a moving rocker. Local lamps and work lights may remain on independently. |
| Cars | Eight parked vehicles. Five admit the player and three start locked. The investigation opens one more vehicle. |
| Pace | Walking rises from 1.75 to 2.1875 m/s and running from 4.65 to 5.8125 m/s on level ground. Hold either Shift key in any movement direction. There is no stamina value, fatigue slowdown or recovery delay. Breathing follows movement. Water still slows travel. |
| Terrain | Road profiles use horizontal distance with eased landings. A contoured gravel surface replaces the mill slab. The pump intake has 288 individually grounded blocks and a fitted channel bed. |

[The Imitation](Night.md) adds five house keys and one car key. Some switches click without restoring power. Key 06 in the mill office unlocks the drivable five-seat amber wagon. The other cars are stationary. Entering a seat skips the door animation. Props such as tools, books and appliances are scenery. Layouts and furniture families repeat across the streets. Door, lamp and seat state belongs to the session.

## Authoring and verification

The equipped scene contains the saved interaction registry and generated meshes. Keep the scene and its referenced banks together. The earlier base-scene builders do not reconstruct the entire furnished valley on their own.

- Run **Alder Reach → Player → Check doors, cars and switches** in Edit mode. The check covers all 371 interaction entries, the 70 hardware takes, the shared market hinge and the ranger map reference. It also checks that front and rear locks agree. Keep the order of `AlderGame.access` identical on both peers. The snapshot holds up to 512 entries.
- Use **Alder Reach → Check scene references** and **Alder Reach → Player → Check player references** after moving assets. Run **Alder Reach → Storm → Check active valley** to check the environment.
- The December 16 editor sweep used the character controller and camera raycasts at each doorway, switch and front seat. The isolated crossing tests advanced hinges directly to the end of their swing. Separate real-time captures checked the animated entry into the house, bedroom, mill office and pump house. A second pass approached all 62 unlocked front and rear doors from the garden.
- The outdoor test followed all 29 route centre lines. Separate probes checked the mill edge, terrain coverage and channel surfaces. The room survey used the same camera positions before and after repairs to the ceiling, porch and shed floor. Some inspection cameras switch on lights and can see locked interiors.
- Two Unity Netcode peers in one editor checked shared state and seat ownership. This is a local simulation. Two separate standalone clients and physical microphones have not been tested in this pass.

## Results on the earlier furnished scene

| Editor check | Result |
| --- | --- |
| Character controller | Cleared all 167 unlocked hinges in both directions. All 26 locked doors blocked traversal. All 62 garden approaches passed. |
| Lights and seats | Operated all 170 switches. Occupied and exited ten seats, with six denied attempts on the three locked vehicles. |
| Movement | Reached 5.8125 m/s. Minimum measured speed after acceleration was 5.8122 m/s in a 21-second run. |
| Roads and trails | 6.874 km on 29 routes with zero stalls. All 28,812 probes found a road surface. At 30 samples another collider lay above it, including cars, edge guards and the pump gantry. |
| Ground and water | 65,536 terrain probes found no gaps. All 6,144 channel samples found water. The mill yard passed 10,707 perimeter checks during construction. |
| Co-op | All 22 loopback assertions passed, including shared lights, doors, simultaneous use of different seats, duplicate seat denial and independent exit. |
| Scene references | 317 dependencies. No invalid references or references to temporary review scenes. |

The screenshots cover every porch, sitting room and workshop, plus selected kitchens, bedrooms, washrooms, public rooms, vehicles and landscape repairs. Some repeated layouts and angular cloth silhouettes are still visible. A section of the pump walkway shows texture stretching up close. Camera samples cannot rule out every small intersection, especially off the tested paths.
