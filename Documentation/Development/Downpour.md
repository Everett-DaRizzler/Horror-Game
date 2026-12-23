# Downpour

This December 22, 2026 pass concentrates on a walkable slice of Alder Reach and the person you play. Start at Route 6, cross to Alder Market and look back through the window. Head north along River Road into a furnished home. Compare the bridge over Fern Creek, the view from Hemlock Lookout, the sawmill and the pump house. The storm, vegetation, walking and equipment changes also work outside this route.

## Playing and sharing

Open the repository's `HorrorGame` folder in Unity 6000.7.0f1. Choose **Alder Reach → Open the valley**, press Play and click the Game view. The changes appear in Play Mode. [Controls and connection instructions](Player.md) are unchanged. In first person your head casts a shadow. Look at a nearby teammate to see the full face, wet hair, eyelid movement and speech. Try a sideways walk, a sprint to the store, a return to walking indoors and a radio call. Check the boot prints as the soles dry.

Use **Alder Reach - Downpour.unitypackage** on other computers with the current Alder Reach co-op project. Back up local edits, exit Play Mode, then use **Assets → Import Package → Custom Package** and import the full list. The update includes the prior Imitation package. Start from an existing game project with its original scene and mesh banks. Keep your project link. For a new installation follow [Set up co-op](Player.md#set-up-co-op). Everyone should use the same revision. The network protocol remains 13.

## Where the detail comes from

- **Walker.** `WetPortrait` reads two levels of the new 14-part facial asset from `Resources/Portrait` and fits the existing head rig. The close head has 218,919 triangles. The distant and shadow head has 6,274. These counts exclude clothing and gear. The changeover is at 5.7 m on approach and 6.5 m on retreat. Two short, shadowless reflections fade before the switch. Gaze and alarm ride on top of blink and jaw motion. A hidden sighting cannot trigger the chase expression. `ColdAir` samples the second swell of the existing breath sounds. It emits brief condensation from a nearby exterior head outdoors. Seated, indoor and incapacitated players do not emit it.
- **Equipment and movement.** `FieldKit`, `FieldHands`, `FieldClothes`, `FieldFinish`, `FieldCords` and `FieldDevices` fit the first-person and exterior rigs. Wrist blending extends into the sleeve. A second set of finger poses closes around the gear. The flashlight, pistol, radio and pocket use existing controls. `PlayerPose` accounts for stride direction, heel roll, weight shifts, contact, landing and approach to a stop. `PlayerFoley` supplies the same wetness reading for the tread sounds and `WetTracks`. The 48-print pool resets between rounds.
- **Sky, water and glass.** `RainCeiling` draws moving cloud and bands of mist behind the world. `DownpourField` and `RoofWater` maintain a pool of up to 16,112 world-space trajectories, 414 drips and 188 rings. The trajectory checks roofs and obstructions. `RainSkin` handles surface reflections and wakes. `RainGlass` draws actual pane submeshes so a moving door or broken sash carries the change. `DarkHours` and `ReachBeam` adjust local light and the torch. The existing HDRP camera keeps temporal antialiasing with revised history and sharpening.
- **Land and buildings.** `Roadside` reads 39,816 rooted placements. `WoodStand`, `MeadowField` and `LitterField` submit to the active camera before rendering. `TimberLine` and `TimberShoots` add varied stands and relief. The camera chooses detail by distance. Distant tree shadows thin between 51 and 59 m. `InteriorPatina` refits 41 sofas, 24 chairs, 133 wall surfaces and the market counter. `FoundryFit` adds six assemblies to the existing machinery, including three cable drums and two gauges. These are static details. The lift remains parked and the dials do not simulate pressure.
- **Presence and sound.** Four creature forms have revised surface, silhouette, limb and wet-contact responses. Shared chase rules and outcomes stay with the existing gameplay code. `Soundscape` and `PlayerFoley` use 21 new WAVs across tread spray and rain on roofs and panes. Windows, enclosure, wetness, effort and the existing speech ducking determine the mix.

## Validation

| Coverage | Result in the test project |
| --- | --- |
| Scene inventory | 41 homes, 16 sheds, 167 door leaves, 8 cars, 170 switches, 23 story sites, 266 lights and 6 crossings |
| Walker | 13 portrait checks, 19 movement checks and an outdoor-to-indoor boot transfer and round reset |
| Rain sound | 15 checks, including broken windows, enclosure, vehicle roof and speech ducking |
| Creatures | 26 rig, material and motion checks plus four wet-impact checks. Each form also had a controlled full-night reveal |
| Investigation | 144 states and 352 transitions. Layout passed 270 checks. Main route passed 250, pump route 285 and shelter route 270 |
| Multiplayer | One host and four local clients passed 90 session checks and 17 simultaneous join, late-join and recovery checks. There were five first-person shadow heads and 20 visible teammate heads across the test stations |
| Review | 38 paired 720p cameras, ten separate AI concepts, twelve 1080p takes and a 63-second Unity sequence. The comparison baseline includes corrected timing for the previous three vegetation layers so both views show the existing forest |

These are automated Play Mode tests. The story tests placed the player at each site on verified ground and used the real clue and lock logic. They did not walk uninterrupted between every clue. Five local peers ran in one Unity process. Voice tests used a generated signal. No five-computer test, fresh internet Relay session, headset listening session or standalone player build was performed for this pass.

The offline review film uses a fixed time step with 1,512 Unity frames. Its audio was edited separately from existing game effects and music. The actual live mix reacts to room, window, voice and encounter state. The concept illustrations served as lighting and material targets. They are separate from the captures and are absent from the game package.

## Cost and compatibility

The cumulative package is 130,228,129 bytes. Unity imported it into a separate copy of the previous protocol 13 project. The import preserved the scene and passed verification of the 151 affected paths, including folder and asset GUIDs. The updated copy started twice, drew the same five-expression close head and switched to a two-expression first-person shadow. The review contains the actual starting views and the import test records.

The starting view got more expensive. In that same Windows batch editor on an RTX 4050 Laptop GPU, we rendered the active first-person camera at 1280 × 720 with the standard 67° lens. Each sample used 72 frames after 30 warm-up frames. We excluded the first shader compilation. The editor used two job workers and the main editor remained open.

| Starting view | Median frame time | 90th percentile |
| --- | ---: | ---: |
| Earlier game | 57.11 ms | 65.70 ms |
| First run after import | 84.74 ms | 96.21 ms |
| Second run after import | 80.62 ms | 88.84 ms |

The second run corresponds to roughly 12 frames per second in this test, down from roughly 18. The earlier batch camera missed some existing instanced vegetation, so restoring that coverage is part of the measured difference. Memory pressure and background imports also affected these tests. Changing the camera smoothing alone did not recover the lost time in the separate road test. The next performance check should profile foliage submission, wet surface passes and the cost of HDRP at the actual player's resolution with only one process running. These results do not establish performance in a standalone build.

## Handoff

The implementation adds scripts and resource assets beneath `Assets/AlderReach`. Keep their Unity metadata. The runtime reads baked root positions, facial geometry and texture maps. Three small `Lit` material examples in `Resources/Fieldkit` preserve otherwise absent shader combinations for HDRP. No new package dependencies, project settings, scene changes, network objects or control bindings are required. The review folder contains an asset list and selected authoring recipes in `Authoring.zip`, plus test reports under `Tests`. Temporary camera, animation and test drivers stay outside the main project.

Thin strands and high-contrast leaves can still shimmer, especially at 720p. Some hard-surface joins remain obvious at arm’s length. A flashlight held close to the pressure gauge can wash out part of the dial. The rain clips against geometry at droplet creation. A door moving after that may briefly differ from the original trajectory. Foot placement on irregular terrain and all possible interior lighting combinations were not exhaustively tested. Distant landscape layers add depth without adding playable terrain.
