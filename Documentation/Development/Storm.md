# Alder Reach in the storm

## Play and review

Open **Alder Reach → Open the valley** in the HorrorGame editor. Play starts at the Route 6 shelter. The scene is `Assets/AlderReach/Valley/Alder Reach.unity`. Use **F8** while playing solo to enter or leave the survey. The ten saved views are listed in [Alder Reach](AlderReach.md). They all keep the dark storm. [Player controls](Player.md) cover movement, radio, light, local multiplayer and swimming.

The earlier **Build new scene** command builds a separate base study. Use the already equipped valley for this version. Keep the Valley, Storm, Player, Art, Scripts and Editor directories and their .meta files together. Scene references include mesh, volume and texture subassets in the binary banks. The banks are named for their construction pass and several passes contribute to one system.

## Recheck after editing

1. Save and reopen the valley. Run **Alder Reach → Check scene references**, **Alder Reach → Player → Check player references** and **Alder Reach → Storm → Check active valley**. Check the Console and `Library/AlderStatus.txt`. The storm check includes shader slots, ground coverage counts, tree clearance, flow boundaries, the weather profile, sound connections and ground-scatter sources.
2. Enter Play Mode at the shelter. Look at the wet reflections, run across the road and step inside the market. Listen for rain moving from pavement to roof. Check the shop door, map, radio and flashlight. Wetness stays at 1 and the sky disc stays hidden. The directional light in the saved scene is set to 39 lux.
3. In solo survey mode, visit the truss, creek and pump. Look for advection, broken foam behind stones, mist and water moving under the crossings. The storm check can be repeated during play to compare live flow phases and surface heights.
4. Use **Alder Reach → Capture ten views in Play Mode** to regenerate the ten 1920 × 1080 survey PNGs. The command replaces the numbered images under `Library/AlderViews`. Keep the survey active and the Game view running. The tool uses the regular Game camera, allowing the dynamic woodland, weather and ground cover time to settle.
5. For a two-peer check, use matching versions and the [local network instructions](Player.md). Compare wading, swimming, flashlight, radio and exit from water on both peers. Branches in the stream, spray, airborne leaves and rain impacts are cosmetic and simulated locally. They do not change shared game state.

## Changes by area

- **River Road and Cedar Avenue** have weathered paving, new intersections, eroded edges, drains, 11 service covers and a less uniform verge. The market has a service yard and stocked shelves. The common has benches, a notice case, wet footpaths and fenced lots. Eight parked vehicles use three body types and furnished cabins. Aim at either front door of an unlocked parked vehicle and press **E** to sit in it. See [entry and controls](Player.md).
- **The truss and river** use a continuous 4,096 m main channel, with separate water at Fern Creek and the pump. The flow uses shaped surfaces, animated displacement, advected texture layers, local spray and contact ripples. Rigid bodies and player movement can trigger impacts. The swimmer uses depth-dependent motion and the current. This is a real-time approximation. There is no volume-conserving fluid solver.
- **The hall, mill, relay, lookout, ranger station and pump works** have additional service details. The mountain platforms have rock fill, cover and constrained approaches. The perimeter uses solid slopes behind the walkable land and a distant skyline. All 41 homes have furnished interiors. Ten properties have locked front and rear doors.
- **Ground and forest** combine 112 connected ground tiles, 29 graded roads and trails, 182,947 planted tree records and 120 shared woodland models. The loader varies mesh detail with distance. Nearby foliage and windfall follow terrain, with local collision around the player for trunks. Mist layers and an upland volume maintain atmospheric depth.
- **Audio** keeps rain, roof patter, branches and the river current. [Still Water](StillWater.md) removes water impacts, droplets, spray and wet footstep accents. The flow, storm and equipment remain audible from one player listener. Game audio is generated locally. The external concept photos and comparison images are reference material and are not rendered as scene backdrops.

## Prior storm checks on December 16, 2026, before the interior pass

The saved-scene check found 287 dependencies, no draft scene references, no missing scripts or invalid mesh and material assignments. The scene inventory includes inactive objects, detail levels and repeated instances. Its triangle total does not describe live frame cost.

| Check | Observed in Editor Play Mode |
| --- | --- |
| Camera weather | 180 guide captures, including 58 road views, all with active fog, wetness 1, sun disc hidden and a nonzero rain streak count. Thirteen were sheltered. The rain system also draws streaks outdoors beyond sheltered cameras. |
| Ground | No missing ground hits at 65,536 positions in a regular grid. |
| Roads | All 28,815 sampled road-surface hits found the graded road. Thirty rays found additional geometry above it, including parked cars, guardrails and the pump platform. |
| Locomotion | The actual walker followed each of 29 route centre lines in sequence, with a separate start for each route. 105,405 movement steps covered 6,879 m without a recorded stall. All ten landmark starts were grounded. |
| Water | All 6,144 channel probes returned water. The main surface had 18,415 matched boundary samples. The player and moving rigid bodies registered impacts with live spray and rings. |
| River exits | Starting in the current, 34 of 48 reached land directly. The other 14 needed a change of heading, including backing out from rocks. This tests routes to shore, not every possible landing. |
| Co-op | The two local Unity Transport peers exchanged position, equipment, market door, synthetic radio audio and depth. The final two-peer run received 24 test packets and decoded 7,680 samples in each direction. Remote swimming started and stopped correctly. No live microphone or second machine was used. |

All 26 player and co-op checks passed after removing the draft scenes. The temporary sampling and automation scripts were then removed. The editor successfully recompiled and launched the equipped valley again with zero Console errors. The persistent storm check passed during play. The three inspection menus and ten-view capture remain in the editor. The original scene list references a missing sample scene. No shipping scene selection was made. The survey does not certify every foot placement, hardware performance, LAN latency or visual parity with photography. Repetition in tree crowns, rock profiles and building exteriors, and the appearance of close foliage cards, water crests and reflections remain visible in places.
