# Alder Reach performance

December 23, 2026 · Unity 6000.7.0f1 · HDRP 17.7.0 · High Fidelity

The ten measured views averaged 21.3 FPS before and 24.6 FPS after this change. At the solo spawn with the game running, the measured rate rose from 20.3 to 24.1 FPS. Frame rates still fall below 30 in the denser areas.

## Results

| View | Before FPS | After FPS | Change | Before p90 ms | After p90 ms |
| --- | ---: | ---: | ---: | ---: | ---: |
| Route 6 shelter | 22.4 | 25.6 | +14.2% | 48.8 | 43.2 |
| Alder Market | 21.3 | 24.6 | +15.4% | 53.4 | 45.4 |
| Fern Creek | 27.0 | 31.7 | +17.1% | 41.3 | 34.5 |
| Hemlock Lookout | 18.7 | 24.0 | +28.2% | 57.8 | 45.7 |
| Mill yard | 19.2 | 24.6 | +28.0% | 59.9 | 44.1 |
| Pump house | 17.6 | 20.2 | +14.9% | 63.3 | 55.3 |
| House at night | 20.9 | 24.4 | +16.4% | 52.3 | 44.0 |
| River truss | 25.7 | 27.7 | +7.8% | 41.3 | 39.4 |
| Town at night with flashlight | 17.5 | 19.4 | +10.8% | 61.4 | 58.6 |
| Walker close-up | 27.7 | 29.1 | +5.1% | 38.9 | 38.2 |
| Ten views combined | 21.3 | 24.6 | +15.9% | 51.8 | 44.8 |
| Return to Route 6 | 22.1 | 24.2 | +9.2% | 49.4 | 46.3 |
| Live solo spawn | 20.3 | 24.1 | +18.9% | 54.3 | 44.2 |

### How to read these results

Tests ran in a separate batch-mode Unity Editor on an RTX 4050 Laptop GPU and a Ryzen 7 7445HS using Direct3D 12, 11 Unity job workers and a 1280 × 720 HDRP render target. The main editor was closed. Real elapsed time was measured between rendered frames. Each timed interval produced one camera frame per update. Startup, warm-up, scene changes, screenshot reads and profiler collection were outside the timed intervals.

Each revision ran two sweeps with the same positions, lenses, storm, time-of-day presets and flashlight choices. Each view warmed for 37 frames or 62 at the start. Each sample measured 65 frames. Fixed views paused player control and encounters for repeatable framing. Animations, rain, lighting and vegetation continued. The return to the shelter is a repeatability check. The live spawn test kept gameplay and enemies active for a separate 120-frame sample after warm-up.

FPS is measured frames divided by elapsed time across both sweeps, using the same weight per view. The combined row excludes the return and live spawn. The two original sweeps measured 21.0 and 21.5 FPS. The final sweeps measured 25.2 and 24.1 FPS. The p90 columns average the individual samples' 90th-percentile frame times. Lower is better. Windows background work, shader compilation, animation phase and rain can affect individual runs. An earlier diagnostic run used two workers and a separate experiment coincided with heavy file synchronization. Both are excluded here.

For a separate movement comparison, the original nine scripts were restored in the test copy, then the optimized files were reinstalled. Both versions followed the same two paths twice with a scripted walker. Each traversal lasted about 4.3 seconds with the first five frames excluded. The camera followed the walker. Input and encounter control were paused. The earlier exploratory movement check during other work is excluded.

| Path | Before FPS | After FPS | Before p95 ms | After p95 ms |
| --- | ---: | ---: | ---: | ---: |
| Walk, jump and sprint on the road, 17.2 m | 19.4 | 23.2 | 62.9 | 50.2 |
| Walk through brush, 9.2 m | 23.6 | 27.5 | 50.8 | 43.4 |

The optimized runs still produced 11 road splash events each and bent up to 13 plants on the second path. Short samples are useful for comparison, but cannot predict long-session hitching.

## Changes

- `Player/Scripts/AlderGame.cs` uses the HDRP partial depth prepass on the storm camera. Opaque Lit geometry writes depth with the GBuffer. Alpha-tested leaves and forward materials still get their prepasses. The valley contains no HDRP decal shaders or projectors. Its wet surfaces and footprints are custom passes. Custom cameras and scenes with existing projectors retain their settings. Revisit this override before adding mesh decals or dynamically spawned projectors.
- `Scripts/DownpourField.cs` and `RoofWater.cs` batch new rain trajectories, finish the same frame, retain hit order and reuse geometry buffers. The shower retains all 16,112 drop slots. Measured rain work averaged 3.48 ms before and 2.15 ms after per frame.
- `WoodStand.cs`, `TimberLine.cs`, `LitterField.cs` and `MeadowField.cs` check transformed bounds at the edges of the camera view. Offscreen shadow casters, wind and collision tests keep their previous admission rules. `Roadside.cs` trades some retained buffer capacity for fewer allocations while travelling.
- `PracticalShadows.cs` keeps whole tree groups out of a nearby point light's shadow pass only when every transformed mesh bound misses every selected lamp. Sun and flashlight shadows retain those groups on rendering layer bit 7. A group with even one possible intersection keeps the original draw. Reserve this bit for distant vegetation shadows and review the mask if adding another shadow-casting light type.

Across the ten views, draw calls averaged 13,086 before and 9,710 after. This counts repeated passes. Global quality, HDRP assets, render scale, meshes, textures, shadow resolutions, vegetation density, authored LOD distances, network protocol 13 and controls are unchanged.

## Verification

Matched views were compared at 8 × 8 pixel block resolution and selected full frames were inspected. No obvious missing detail or broken shaders appeared. Moving rain, foliage, flicker and facial animation vary between frames. The tests also covered wet footprints, the pump runoff, vegetation response, roof sound, jump and landing, the 23-site scene audit, the clue graph, layout and main story path. A local Netcode host with four simulated clients passed 90 co-op checks and 17 connection and late-join race checks. These tests do not establish performance in a standalone build, at other resolutions or over the internet.
