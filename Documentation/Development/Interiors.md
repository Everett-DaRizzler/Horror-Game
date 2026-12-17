# Interior photography and fittings

The equipped Valley scene stores the room meshes, materials, lights and their references. The access indices and furniture collision shapes stay in place. Five inner doors now swing to 101 degrees to clear the bed corners. The new work uses HDRP Lit and Unlit and the existing Kit mesh bank convention.

## Photographic review

A camera survey from the running game established 399 viewpoints. Each of the 41 homes has two angles of each of its sitting room, kitchen, bedroom and washroom. Each of the 16 sheds has two views. The remaining views cover the market, hall, tally office and mill yard, pump gallery, North Spur, ranger station and Hemlock, as well as details and exterior checks. The views include locked properties to check what a player might see through a window or after gaining access.

The 17 photographic concept sheets were made from arrangements of 155 distinct Unity views. The sheets guide the modeling, light balance and surface work. They do not supply game textures or backgrounds. Where a generated view invents a window, loses a fixture or moves an opening, keep the playable plan. The separate local review gallery labels concept art and actual images.

The before and after pairs use 1600 × 900 camera readback from Unity Play Mode. For repeatability, survey cameras omit the walker and HUD and the inspection switches illuminate domestic rooms. Scenery moves between shots. Rain, reflections and the market door can differ. A separate aisle view looks past that door. The survey precedes the night and story sequences. Player-view recordings and tests are separate checks.

## Assembly

Reproduce on a copy of the previously equipped scene with fresh Kit banks. Never append a second set of rooms to the furnished result. The entry registry and the previous detailed near meshes are inputs. The sequence matters.

1. Run `CivicFinish.Build` on a fresh root. The seven site groups share geometry where practical. The stock changes clone the affected meshes. Shells, structural openings and collision remain as authored.
2. Run `PantryBuilder.Build` and then `InteriorLightBuilder.Build`. The first fits shelves and desk lights. The second clones the storm volume, configures occlusion, short contact shadows and glossy reflections, groups practical lights and attaches `PracticalShadows` to the camera.
3. Run `HouseWares.Build` before `InteriorFabric.Build` on the next fresh root. The first swaps the near furniture meshes with variants for the actual furniture layouts. The second assigns materials to the fitted geometry, maps surface coordinates by wall, fits the sash and window treatments, applies wood trim and workshop linings, and supplies textile, ceramic and paper variants.
4. Fit the iron and nickel supports via `HouseWaresFeet.Build`, then apply `InteriorFabric.Silvering` to the cabinets. Both methods extend the existing LOD groups with shared new geometry. Steamed, worn cabinet glass uses local highlights and a roughness map. It does not render a planar reflection. The first-person head and outer layer are shadow-only and would be missing in a second reflected camera.
5. Save the banks before saving the scene. Check access, materials, missing references and level-of-detail changes before accepting the copy. Watch kitchen headroom, door returns, the edge of the bath, stairless porch approaches and desks near windows.

Keep the Firelight room finishes asset and the mesh banks together. The original palette used a single large file. The delivered scene stores the same textures across two files. Updated Kit generation can divide an equivalent palette at different boundaries. See [verification](NightChecks.md) for texture checks.

## Runtime cost and limits

`PracticalShadows` checks the camera position and active lights roughly ten times a second. It can update sooner after a large camera move. The default six local point shadows cost at most 36 shadow faces in addition to the independent player lights and sun. Hysteresis keeps lights from alternating priority at a room boundary. Light falloff, the atlas budget and contact shadows approximate indirect light. There is no ray tracing requirement.

The furniture and finishes use shared prototypes and distance culling. Repeated floor plans and families of objects are still visible. Small props remain set dressing unless explicitly associated with a story interaction. Mesh complexity is measured before culling. Test target hardware before choosing an FPS budget. The visual targets are an art direction guide and the game still has visible differences from the photographs.
