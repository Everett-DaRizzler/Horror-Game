# Alder Reach environment

## Start here

Open the HorrorGame folder with Unity 6000.7.0f1. Select **Alder Reach → Open the valley** or open `Assets/AlderReach/Valley/Alder Reach.unity`. Press Play and focus the Game view. You start on foot. See [Playing as the walker](Player.md) for gameplay and two-player controls. Press **F8** in solo to enter the survey mode described below. Use a 16∶9 aspect ratio to reproduce the reference framing.

The active valley starts in a dark storm. Rain, fog and wet materials persist across the valley, including after switching views. Roofs and overhangs shelter the player and change the sound mix. The numbered keys move the camera.

| Key | Viewpoint | What to inspect |
| --- | --- | --- |
| 1 | Route 6 shelter | Rain, gutter runoff and wet reflections across River Road |
| 2 | Alder Market | The wet street from inside the shop |
| 3 | Truss bridge | Heavy rain on the steel and water below |
| 4 | Community hall | Wet parking lot and lit assembly room |
| 5 | Fern Creek footbridge | Deep shade, rain and a light on the deck |
| 6 | Lookout cabin | The valley under cloud from the lookout deck |
| 7 | Mill yard | Work lamps under the saw shed and rain on the log deck |
| 8 | Relay station | Exposed ridge under low cloud |
| 9 | Pump house | Intake works and service platform |
| 0 | Ranger office | Rain outside the lit office |

Hold the right mouse button to look around. W, A, S and D move the survey camera. Q descends, E ascends and Shift increases speed. R restores the current view. The camera flies through surfaces, so use it to inspect the valley and buildings from multiple angles. Return to the walker with **F8**. The earlier lighting profiles are retained for the separate base generator. The equipped scene uses the persistent profile assigned to `AlderWeather.storm`.

## Project layout

- `Assets/AlderReach/Art` holds shared surface maps, cubemaps, foliage and sign assets. The Poly Haven source list is in `Art/PolyHaven.txt`.
- `Assets/AlderReach/Valley` holds the handoff scene, ten volume profiles and binary mesh banks. The banks contain geometry, materials and textures. Preserve the banks and their Unity metadata together with the scene.
- `Assets/AlderReach/Storm` contains the additional mesh banks, storm volumes, textures, woodland data and original environmental audio. Keep it with the Valley folder. See [Storm checks](Storm.md) for the expanded survey and test limits.
- `Assets/AlderReach/Scripts` contains the survey camera, rain and splash emitter, weather controls, moving water and mesh bank type.
- `Assets/AlderReach/Editor` contains the geometry generators, terrain, road network, materials and scene tools. The modeling tools generate mesh groups for each building or area. Most individual parts are batched into those meshes.
- The existing High Fidelity HDRP preset has screen-space reflections enabled. Other quality tiers can have a different appearance.

## Editing and checks

Use the saved scene to play. The old generator creates a fresh base study without the storm layers, walker or hand edits. Save manual edits before generating a variation. **Alder Reach → Build new scene** generates a separate World directory and opens the new scene. It uses the generators and shared art in this project. It does not read the last scene's hand edits. Keep the generated folder intact to retain subasset references.

**Alder Reach → Storm → Check active valley** checks weather, water, vegetation, terrain, audio and scene references. Run it in the saved valley in Edit Mode. **Alder Reach → Check scene references** checks mesh assignments, supporting shaders, material slots, missing components, bookmarks, volume components, rain and water references. It reports scene totals in the Console. **Alder Reach → Capture ten views in Play Mode** writes ten 1920 × 1080 PNGs under `Library/AlderViews`. Capture replaces the numbered PNGs at that path and returns to the first location. Keep Play Mode running. The tool renders through the Game camera so the procedural forest, ground plants and windfall appear in the pictures.

## Scope and limitations

The storm pass extends wooded ground, routes, the river and contact effects across the 4,096 m square terrain. The ten major sites and residential district have been dressed for on-foot views. Several buildings remain exterior shells. Some plant silhouettes, roof edges and rock formations still repeat. Dynamic branches, individual splashes and windblown leaves are local visual effects. There are no human NPCs or automatic story clock.

The equipped scene was tested in Editor Play Mode. The original build list still references the absent `Assets/OutdoorsScene.unity`. Use **Open the valley** for this scene. No standalone build, agreed frame-rate budget or full off-road collision certification is included.

## Asset provenance

The site models, prop meshes, road network, terrain, texture masks and lighting were generated for this project. Two distant tree cutouts were generated for this environment. Photographic material and sky sources came from [Poly Haven](https://polyhaven.com/license) under CC0. See the asset list for individual links. The ten reference photographs are separate comparison material. The Unity views are rendered from scene geometry.

