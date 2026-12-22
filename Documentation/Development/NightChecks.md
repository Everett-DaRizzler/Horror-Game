# Leave a Light • Verification

> Historical release. The current investigation is [The Imitation](TheImitation.md). See [its checks](ImitationChecks.md) for the current version.

**December 17, 2026** · Windows · Unity 6000.7.0f1 · HDRP 17.7.0 · Direct3D 12 · Netcode for GameObjects 2.14.0 · protocol 9

Start with [playing the investigation](Night.md) and [the walker controls](Player.md). The route logs, [story ledger](LeaveALight.md) and [walkthrough](Walkthrough.md) contain spoilers. The saved scene is `Assets/AlderReach/Valley/Alder Reach.unity`. Its original scene GUID was preserved. I replaced the one missing OutdoorsScene entry in the development build list with this equipped valley. The input settings reference is unchanged. No platform or package change was needed.

## Repeating the checks

1. Open the valley from the **Alder Reach** menu. In Edit mode use **Player → Check investigation and night**, **Check scene references**, **Player → Check player references** and **Storm → Check active valley**. The first includes the door registry. For a closed project the equivalent batch invocation is `Unity.exe -batchmode -projectPath "<absolute path to HorrorGame>" -force-d3d12 -executeMethod Alder.NightAudit.VerifyStartup -quit -logFile "<absolute log path>"`. It loads the first enabled scene, checks it and leaves it unchanged.
2. From the repository root run `pwsh -NoProfile -File Documentation/Development/Checks/Test-NightBook.ps1`. It compiles the current game's rules and copy with a minimal serialization interface stub. It does not start a network.
3. Run `node Documentation/Development/Checks/progression.mjs`. This separate model has its own expected answers and state graph. An optional path argument to the exported `places.txt` adds a check of the physical addresses against that snapshot. Treat the snapshot as historical if the scene changes.
4. Press Play. Read the shelter notice using **E**, check the checkout and press **M**, then **Tab**. Start from one address and confirm that a locked entrance in the other round stays locked. Revisit a clue via **J**, enter an incorrect answer and retry. Switch rounds halfway through. Reach the final choice, back out, then finish. Start fresh and reverse the order and final destination. The walkthrough gives both routes.
5. For a partner test use the [LAN setup](Player.md). Agree to use the same build. Have one player find a spare key while the other waits outside its address. Compare journals, hinges, lights and seats. Take turns reading the directory outdoors during an encounter. Check both perspectives, then disconnect and check for fresh solo state.
6. Compare the shelter at arrival, after 70 seconds and after 120 seconds. Try the lamp in a dark bedroom. Walk the main road at several viewing angles, try backing away and break sight at a corner. Keep one run outdoors past minute 19 without solving the story. The exact encounter sequence varies. Assess timing with a first-time human player as well.

## Saved scene and interiors

The last cold editor run loaded the scene through the build list after archiving temporary scripts, scene drafts and unused review banks outside Assets. Startup, storm, entry, investigation and player checks passed and the editor returned 0. The inventory has 17,066 mesh renderers, 1,192 materials, 347 lights, 4,762 mesh colliders including 4,678 active, and 441 dependencies. There were zero missing scripts, invalid assignments or draft references. The inventory counts 39,262,639 triangles before culling and includes repeated meshes. The saved scene and project assets were also checked against the test copy using 888 SHA-256 digests including metadata and the transferred code.

I split a 157,223,092-byte interior bank before delivery. The larger of the two resulting files is 81,012,340 bytes. I moved 21 textures and updated 228 material bindings in a test project. After a cold reload, 84 textures matched over all 816 mip levels using GPU readback and SHA-256. All 1,016 related material links and 133 identities in the original bank also matched. Only the bank files changed in the scene dependency graph. The Unity scene itself retained the same hash. The new file increased the dependency count from 440 to 441. All four routes passed again with the split textures. The shared asset generator now counts RGBA32 texture pixels as well as mesh vertices when starting a fresh bank.

The [interior survey](Interiors.md) covers 399 pairs of views, 17 photographic concept boards and 155 distinct source angles. It includes every home and shed and seven public or industrial sites. Bright inspection lighting and a hidden walker make the comparisons repeatable. The new investigation and darkening were added after this survey. The separate first-person captures show the playable lighting. Small details and lighting differ from the studies. For example, one shed study adds a window absent in its physical wall. Floor plans, furniture and fabric families still repeat. A short 15-frame sample at each of the survey views gave about 22–43 fps, median 31, in that editor setup. These are short observations on a development machine.

## Three layers of puzzle testing

| Method | Coverage | Result |
| --- | --- | --- |
| Actual C# rule test | 16,992,000 calls across 23 sites, including invalid submissions | Matched 7,552 projected states and 38,336 progress transitions |
| Independent model | 7,937,152 checks and 215,552 ordered action pairs | Both outcomes reachable from every unfinished projected state, 3,432 shortest routes |
| Unity Play Mode | West first, east first and mixed staged visits | All 23 sites on each pass. 198, 200 and 200 checks passed, including locks, missing prerequisites and retries |

The projections count acquired records and outcomes. They omit local cursor positions and movement. Four additional Play Mode runs drove the actual character controller from the shelter, with the normal camera interaction tests and no repositioning between objectives. Each read nine papers, submitted eight solutions, used the car, opened 15 or 16 doors and reached the chosen conclusion.

| First round | Finish A | Finish B |
| --- | ---: | ---: |
| West | 1,244.23 m | 1,534.91 m |
| East | 1,324.73 m | 1,615.42 m |

These routes advance movement and hinges in accelerated steps and call the handlers behind **E**. They test reachability, transitions and geometry. They do not measure how long a newcomer takes to infer a solution or reproduce a full real-time session. The separate entry sweep passed 167 working hinges in both directions, 26 locked leaves, 170 switches, ten accessible seats and six denied seats. All 62 initially open garden approaches passed. The registry includes 41 homes, 16 sheds and eight vehicles. Five bedroom doors now open farther to clear the bed edges.

## Pacing and movement

A test copy with the same scene and gameplay code ran the director at eight locations over 24 simulated periods of 25 minutes. The totals were 974 appearances, 803 visual detections, 323 pursuits and 319 reaches, with no detected overlaps or discontinuous steps. Separate moving tests advanced the controller and director at 30 Hz on the road and bridge. Twelve seeds covered 22 minutes each, 52.95 km in total and 168 bridge crossings. The walker varied pace and gaze, changed the flashlight and used the map. No tested path stalled, warped or registered body contact. The smallest measured 3D separation was 0.969 m.

| Elapsed minutes, no evidence | Fright cues per minute | Rush starts per minute |
| --- | ---: | ---: |
| 0–2.8 | 0.15 | 0 |
| 2.8–11 | 0.33 | 0 |
| 11–19 | 1.35 | 0.86 |
| 19–22 | 1.97 | 1.19 |

Rates use time across all twelve moving runs. First visual detection varied from 12.07 to 71.60 seconds. The first pursuit came between 11:04 and 11:49. Progress can advance these timings. The 238 cues include glass, branches, locks and close calls. A cue may be heard without seeing anything. There were 126 pursuits and 111 close reaches. The scripted walker did not register a visual detection during 61 of those 111 encounters. It scans ahead without reacting to sounds. This makes human review of the scares and the directional mix important. Path fixes covered the market canopy, ditches, plank gaps and exits from the bridge. The entire off-road forest has not been exhaustively traversed.

## Co-op, audio and timing

Two Netcode managers over localhost passed late join, invalid range, shared keys, paired locks, switches, both conclusions, return to solo, position, equipment, swimming, synthetic radio packets, seat contention and independent exits. A first market-door test moved the guest 17 m and tried the door before the host saw the new position. It failed both door assertions. Waiting for the replicated position fixed the test. At 0.88 m the rerun passed all 22 checks. The game's interaction range stayed unchanged. A separate accelerated encounter test delivered both appearances and retreats, a rush and the close cue, with zero invalid poses. The secondary camera was disabled for those in-process checks.

Two separate Unity editors then ran with both game cameras active over loopback. The host took the first paper, the guest joined, read the next one, then shut and reopened the market door. Both cameras showed the other walker. The guest opened the directory while the host remained exposed. With only the encounter delays shortened for the test, both games activated a single matching model, showed a crossing and withdrawal, then a second crossing, chase, reach and withdrawal. Both returned to zero models, with zero recorded mismatches. Both audio systems registered the cues. The guest later found the spare while the host waited at the locked door. The host opened it and both games showed the same open entrance. Both measured sky 18.1 and sun 4.15 at full night. Leaving reset each journal. The guest logged a full receive queue while its first HDRP frame warmed up. Subsequent events and state agreed. Windows also blocked some cached Burst libraries and Unity reported recompilation.

The mechanical and encounter sounds are synthesized. The original score uses three aligned loops plus a coda. Verified clip references, camera mixes and recorded excerpts. No live microphone, separate physical computers, packet-loss stress, packaged executable or target-hardware frame budget was tested. Session state resets on leaving. Visual similarity, audio realism and fear still need personal judgment.
