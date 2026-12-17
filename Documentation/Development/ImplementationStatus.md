# Implementation Status

Last updated on December 16, 2026.

## Current milestone

The Alder Reach environment is available in Unity. See [Alder Reach](AlderReach.md) for the scene, controls, asset layout, build tools, and limitations. The equipped scene starts in first person. See [the player handoff](Player.md) for controls, LAN setup and test boundaries. The creative requirements remain in [Game Requirements](../GameRequirements.md).

## Furnished valley update

The [entry checks](Entry.md) cover interiors, locks, car seats, shared switches and the grades near Hemlock, North Spur, the mill and the pump house. This update supersedes the original stamina and exterior-only studies.

## Completed

- [x] Creative direction, roles and collaboration protocol documented.
- [x] Fourteen project-scoped specialist definitions installed.
- [x] Project opened from the repository in Unity 6000.7.0f1.
- [x] Existing HDRP 17.7.0 and Input System 6.7.0 identified.
- [x] Local Unity MCP connection used during integration.
- [x] Ten locations modeled within a single scene. Paths connect the town, river, industrial sites and forest.
- [x] Daylight, overcast, rain and night presets set up for visual review.
- [x] All ten reference camera views captured in Editor Play Mode at 2560 × 1440.
- [x] Reopened the saved scene after generation and verified references again after moving earlier drafts out of Assets.

- [x] Equipped the valley with the approved walker, an owner camera and the same full-body co-op prefab.
- [x] Verified walking, unlimited running, jumping, equipment, map state and market door interaction in Play Mode.
- [x] Verified movement, visibility, equipment, door state and synthetic radio audio between two local Netcode peers.
- [x] Tested short walks at all ten landmark viewpoints and added collision to the hall, lookout and relay platforms.

## Saved storm scene

- [x] Kept rain, wet surfaces and fog active on foot and at all ten landmarks. Checked 180 game camera views, including two views of every graded route.
- [x] Regraded 29 routes and the adjacent terrain. After relocating a fence at the southern bend, the walker covered 6.88 km of route centre lines without a stall.
- [x] Extended the woodland, planted banks, dressed the town and mountain sites, added vehicle interiors and tested 48 exits from the main river.
- [x] Tested the transition into and out of a swimming pose between two local Netcode peers.

The previous storm scene reference check counted 14,725 mesh renderers, 722 distinct materials, 113 lights, 4,756 mesh colliders and 287 dependencies. It found no invalid assignments or draft references. The 27,510,278 triangles include inactive objects and repeated mesh instances. Measure live frame cost separately from the scene inventory. See [Storm checks](Storm.md) for the coverage and remaining limitations.

## Earlier environment study

The earlier study contained 606 mesh renderers, 331 distinct mesh materials, 62 lights and 125 mesh colliders. The scene-wide mesh total is 2,912,571 triangles including repeated instances. The runtime walker adds up to 495,712 triangles per instance before culling. Neither figure measures per-frame rendering cost. The reference check found no invalid assignments or references into earlier generated scenes.

All 14 project roles reviewed the reference sheet against an intermediate Unity capture sheet. The team revised terrain, architecture, water, wet surfaces and weather after that review. Thirteen roles considered the tenth pass suitable as a visual prototype. After another two revisions, the materials specialist, technical artist and QA reviewer accepted the revised wet road. These reviews were visual assessments of captures. They do not certify production quality or the performance of the scene. Additional camera checks covered the town from above, secondary streets, cabin entry, industrial structures and ranger office exterior. Remaining visual differences are most apparent in the skyline, forest density, distant detail, surface transitions and wet reflections.

## Still open

- [ ] Continue checking off-road access, stairs, doorways, steep banks and movement along the edges of the graded routes.
- [ ] Verify performance and memory against agreed hardware targets, including a standalone player.
- [ ] Decide the shipping scene list. The pre-existing project settings reference a missing OutdoorsScene. The separate environment is opened directly in the editor.
- [ ] Test a real LAN connection and live microphone playback. Review production character detail, performance, audio, story progression and weather transitions.


