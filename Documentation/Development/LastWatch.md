# Last Watch

> Historical release. The current investigation is [The Imitation](TheImitation.md). See [its checks](ImitationChecks.md) for the current version.

December 17, 2026 · Alder Reach · Unity 6000.7.0f1 · original LAN protocol 10

## Playing together

This page records the original release. [Red Signal](RedSignal.md) supersedes its shelter protection, pursuit, death and networking rules. Use the [current package and setup guide](Player.md#set-up-co-op) on every computer.

Each person who wants to transmit presses **F2**, turns on **Microphone** with **V** and closes the menu. Use headphones. Nearby speech is automatic while the game has focus. In open air the level is full at 3 m, 40% at 6 m, 4% at 15 m and silent at 18 m or beyond. The sound follows the speaker's position. Obstacles can reduce the level. Hold **right mouse** to use the radio at any distance, including next to each other. Releasing it restores proximity chat. Close conversation remains possible with a paper or map open. The session menu, loss of focus, death and leaving the session stop capture. Leaving clears microphone consent.

## What to look for

The host runs one shared encounter at a time. The opening uses the Runner. Every group of four successful placements uses every form once. You can miss an appearance completely. The [encounter timeline](Night.md#creature-direction) still escalates through sightings, a hunt and the climax.

| Form | Warning | How to respond |
| --- | --- | --- |
| Runner | A ragged breath followed by a direct charge | Break line of sight and change direction. Sprint away from the grab. |
| The Veil | Porcelain chimes and a split shell over the face | Keep it in clear view. Any walker with a clear view can stop it. Trade the watch before you turn away. |
| Low Water | A low scrape that accelerates sharply inside seven metres | Aim low. Start running before it closes the gap. |
| The Listener | A reversed metal call and a crown that opens to listen | Walk quietly. Sprinting, raising the radio and operating nearby hardware draw attention. Detection uses game actions. The AI has no microphone access. |

**Hunt** starts at 11 minutes or earlier with enough evidence. Homes and occupied cars are safe through this phase. **Climax** begins at 19 minutes or when both carbon copies are filed. A pursuer can follow you through the doors of the 41 houses or break the side glass of an occupied car and thrust its head and hands into the cabin. Its feet stay on the ground outside. Use **E** to leave before it grabs you. Broken glass persists for the round. Locks still work.

An eligible bedroom or washroom opening from the hall can reveal a creature after the climax starts. It needs a hiding place concealed from all walkers and no current sighting. After the first ambush, a 37–68 second cooldown and a 58% roll control further surprises. These values and the distances above are playtest tuning.

A strike gives a short chance to get away. The host checks the victim again after 0.39 seconds, including cover and range. A catch drops only that player, briefly blacks out their view, releases the seat if needed and returns them to Route 6. Control resumes after 2.35 seconds, with nine further seconds of protection. After a death, the director delays new charges in the open for 72–96 seconds during the hunt or 39–57 seconds at the climax. A room ambush can still occur after the victim recovers. Check **J** for the journal. Papers, solved clues, keys, switches, time of night and everyone else’s position survive. Ending the session still ends the round. There is no health bar.

## Lighting and audio

The original dusk duration remains. The sky holds near 25 lux and the directional light at 5.56 lux after nightfall. The camera adapts separately in homes, leaving unlit rooms dark. A close face or side window reduces beam glare.

The original **Two Suns** alternates with **Window Salt** and **The Wheelhouse** on a 216-second cycle. **Quarry** builds under nearby hunts. The score responds to pursuit, frozen movement, voice, scares, death and the original endings. Each form has its own spatial call. Twelve original synthesized recordings are stored as Ogg files in `Assets/AlderReach/Resources/LastWatch`. All new models use procedural variations of the valley's two authored skeletons. The edit-time audit still counts two rigs and four serialized score clips.

## Implementation

All code is in `Assets/AlderReach/Player/Scripts`. No scene, prefab, package manifest or project setting changed.

- **AlderGame, RadioVoice** handle microphone consent, a single stream of 20 ms frames, per-frame radio selection, receiver panning and distance checks on both peers. The existing Unity Transport session is for a trusted LAN.
- **NightPresence, PresenceSites, PresenceHunt, PresenceShelter, StalkerPath** handle the encounter choice, perception, motion, shelter transitions and strikes. House steps and interiors use a shorter body sweep with door waypoints. Active pursuit retains a trail into a shelter at the climax.
- **ReachAccess, ReachEncounter, ReachInvestigation, ReachPlayer, ReachRecovery, PlayerPose** handle validated door openings, replicated poses and cues, individual return times, blocked inputs, the fall and recovery. The host's shared investigation remains independent of each recovery.
- **Apparition, ApparitionForms, ApparitionMasks, ApparitionMotion, PresenceGlass** build and pose the four forms and cut the correct side window on local mesh copies from a replicated bit mask.
- **DarkHours, ReachBeam, NightScore** control the grade, close-range light adjustment, new sounds and score.

## Checks

For a quick reproduction in solo or on the host, select **Alder Reach / Survey camera** during Play and set **Night Presence → Climax** to **0.2** minutes. Wait 12 seconds, then use **E** on the closed bedroom door at 153 River Road from the hallway. If an existing sighting is active, let it end. For a street test, use a fresh session, face along River Road and move past the market. Check the house and car with the default timing as well. Stop Play to restore tuning. See also [Night checks](NightChecks.md) for the earlier baseline.

Automated Unity checks ran in an isolated copy of the equipped scene. Staged cases temporarily enabled locked test destinations and accelerated door travel. A separate check opened a real hinge using the normal interaction ray and ran the attack and recovery at real time. The route tests are simulations. They do not measure framerate or how frightening a scene feels.

- Three accelerated 25-minute runs on River Road using different seeds, movement, map and radio inputs. The simulated walker covered 12,730 m with 29 pursuits and 26 deaths, each followed by a return. All four forms appeared in each run. Separate paired trials for each form confirmed that a sustained walk can be caught and sprinting away at the grab warning can break contact.
- 1,312 approaches across 41 houses, both entrances, two rooms, initial open and closed states, and all four forms. 328 room ambushes plus 82 close-range interaction rays.
- 64 parked-car attacks across two seats, eight cars and four forms. Sixteen glass cut and restoration checks. Automatic approach and catch from concealment in 41 houses and 16 occupied seats.
- 896 poses across four forms. Play-mode checks of all 12 imports, three rotating themes, hunt, chase, ambush, window, strike and death cues. Both investigation routes visited all 23 sites.
- Two Unity Netcode managers on local loopback. Synthetic speech travelled in both directions. Checks covered range cutoff, radio, a gaze from either player, shared poses, separate deaths, vacated seats and preservation of evidence. Physical microphones, two separate computers, a standalone build and WAN play were outside this run.
