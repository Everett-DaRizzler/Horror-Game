# Game Requirements & Creative Direction

**Document status:** Baseline v1.0 — approved creative direction  
**Project type:** First-person psychological / survival / atmospheric horror  
**Players:** Solo or co-op with up to five players, including the host.
**Target playtime:** Approximately a couple of hours; exact length remains flexible

This document is the source of truth for Codex and all specialist agents. Do not silently reinterpret or expand these requirements. If a change would materially alter the experience, ask the user.

## December 23 addition to The Imitation

The bedroom safe at 171 River Road connects three houses. Its contents include a key, a dated journal and four photographs. Jumping down the unmarked, open well at any point before the ending starts an optional chapter for the whole group. **Chapter 1.5 • The Creation** takes at least an hour, reveals how the creatures formed and returns everyone to Chapter 1 by a storm drain. Keep the party's evidence and leave the ending open to interpretation. Key 06 hangs in the mill office from the start and unlocks the wagon for two front and three rear occupants. Keep the mill recording puzzle for the final transmission. See [The Creation](Development/Creation.md).

Place the underground creatures in the environment before players arrive. Let them emerge from physical cover, pursue their targets and withdraw. Return a captured player to the next unsolved puzzle, or the outfall after all repairs. Give the cave a fractured, textured rock ceiling. The driver should face forward with the wagon when travelling straight, with headlamps substantially brighter than a handheld flashlight. See [Fault Line](Development/FaultLine.md).

Use one jumper per player present at well entry. Show one jumper when playing alone. Leave visible splashes and water motion in place but keep splash sounds out of every chapter. See [Still Water](Development/StillWater.md).

Underground, each creature hunts silently until it catches one player. At contact it screams, climbs into the rock and stays hidden for the rest of that descent. The victim returns to the party’s first unfinished regulator, including repairs made during the blackout. Working lamps light the surrounding stone while unpowered stretches stay dark. Make solid scenery block the walker. Seat the driver’s viewpoint slightly closer to the windshield and the centre of the car.

## 1. Core experience
Create a highly suspenseful horror experience. The primary source of fear is anticipation, uncertainty, and the feeling that something is wrong—not constant jumpscares or nonstop combat. The game should be frightening even during quiet moments when no creature is visible.

The desired emotional arc is:
- Initially calm, inviting, and almost ordinary.
- Gradually uneasy as environmental details and weather shift.
- Increasingly tense as creatures are glimpsed and unexplained events accumulate.
- Occasionally intense through carefully placed jumpscares and chases.
- Concludes with an escape or outcome that remains ambiguous and leaves the central mystery unresolved.

## 2. Setting and visual identity
- An isolated small town surrounded by a substantial forest.
- Places should look broadly normal and believable, not like every location is an obviously ruined horror set.
- The wrongness should come from subtle inconsistencies, absence, sound, timing, small changes, and unexplained presences.
- The world should have a wet, dark, atmospheric visual identity.
- Rain and/or fog should persist through the main horror portion of the game.
- For the current playable valley, the December 16 environment direction calls for darkness, persistent rainfall, fog and wet ground throughout the map, including the starting location. The earlier idea of a sunny opening followed by a storm is reserved for future story development.
- For the playable investigation, retain the opening light briefly. Darken the sky and landscape early, then hold at night. Leave rain and fog in place. The flashlight should help indoors and outdoors. Some fixtures and switches should fail. Selected house and street lights flicker.
- Realistic materials, natural lighting, believable geometry, and restrained environmental detail are important.

## 3. Horror and pacing
- Psychological horror, survival horror, and atmospheric horror are combined.
- Suspense is the dominant fear mechanism.
- Jumpscares and chases are occasional, purposeful accents—not the default encounter pattern.
- Use quiet, negative space, distant movement, uncertain sounds, and familiar locations that have subtly changed.
- Examples of desired events include:
  - Footsteps that seem to continue when the player stops, then disappear.
  - A door found open after players remember closing it.
  - A familiar location containing a small unexplained change on return.
  - A distant creature seen briefly through fog, which turns and runs away after a hidden trigger is crossed.
- These examples are creative targets, not mandatory scripted scenes; preserve their spirit.

## 4. Creatures
- Include a small number of creatures.
- The primary creature is humanoid.
- Creatures should generally contribute to suspense through distant sightings, partial visibility, unusual movement, presence, and uncertainty.
- They should not constantly approach, attack, or interact with players.
- Some encounters should be authored with invisible triggers and carefully directed sequences.
- Some encounters should use autonomous AI behavior.
- Combine authored encounters and AI-driven behavior without making the distinction obvious to players.
- Selected encounters may include jumpscares or chases. Include distinct threats, with one that stops while watched by any player.
- Once a chase starts, let it continue for hundreds of metres, through doors, breakable windows and occupied cars. At the climax a room opening can also trigger an ambush. A kill brings the attacker into the victim’s view with a sharp, loud accent. Only the victim returns to the start with clues intact. The attacker can continue after teammates.
- Bring out the wet silhouettes against the dark and add tonal variation to the moving storm clouds. Raise the approach sounds. Give the target a subtle heartbeat that builds with proximity. Add ominous music with sharp upper notes and deep bass.
- Keep the night dark with a small lift outdoors and deep shadows in unlit homes. Keep the existing score, rotate additional themes and mark hunts, pursuits, scares and death with sound.
- The creature AI must be configurable and documented, with clear states, transitions, perception rules, navigation, search behavior, and recovery.
- Avoid omniscient AI, unfair teleportation, and repetitive detection-radius attacks unless a specific scripted sequence is approved.

## 5. Player experience and mechanics
Current approved direction:
- First-person perspective. All co-op players use the same approved character. Partners see the full body in a dark green hoodie with the hood down, worn jeans and brown boots.
- Single-player and co-op for two to five players.
- Flashlight can be switched on and off.
- Flashlight battery does not deplete.
- Scroll to exchange the flashlight for a flare gun. Left click fires along the view. Each player gets one shot at the start and one on every respawn. Unused shots never stack. Give every player a bright red signal, a visible streak at long range and illumination on impact.
- Walk at 2.1875 m/s on clear, level ground. Hold Shift to run at 5.8125 m/s without stamina depletion. Keep jumping, water resistance and movement-responsive breathing. No health bar.
- Places to hide.
- Players can enter furnished homes, public buildings and parked cars. Pressing E opens and closes hinged doors, operates room switches, and enters or leaves front seats. Some houses and vehicles start locked.
- Players cannot lock or barricade doors under the current design.
- Nearby partners can talk hands-free after enabling their microphones. Speech fades with separation and cuts out at distance.
- Walkie-talkies for longer-range communication. Hold right mouse to draw from the left rear jeans pocket and speak into the radio with the left hand. Keep the flashlight or signal pistol in the right hand.
- M opens the town and surroundings map. F switches the flashlight, Space jumps and E interacts.
- No weapons.
- No player-specific hallucinations or events where one co-op player sees a different world event from the others.

Mechanics should support vulnerability, exploration, and cooperation rather than combat power.

## 6. Multiplayer
- Support solo play and co-op for one host and up to four guests.
- The shared world should be coherent and consistent for all players.
- Do not use asymmetric hallucinations or invisible-to-one-player world events as a horror mechanic.
- AI, scripted encounters, doors, progression, and interactable state must be designed with an explicit authority/synchronization model.
- Use Unity Netcode for GameObjects for both direct LAN play and online co-op by Unity Relay join code. Everyone in a session uses the same mode. Keep solo and LAN independent of online sign-in.

## 7. Story and mystery
- Open on a volunteer search at Route 6. The players know what to investigate. Their own identity and the cause of the disappearances remain uncertain.
- Story information is discovered through the world, locations, objects, environmental details, and optional fragments.
- Players should gradually learn fragments without receiving a definitive explanation.
- The central problem or cause must remain unresolved.
- Use [The Imitation](Development/TheImitation.md) as the main ending. Leave two quieter outcomes off the direct trail.
- Endings should be ambiguous and should not conclusively explain the mystery.
- Maintain a story bible and a ledger of known facts, rumors, contradictions, and unanswered questions.
- Do not add major lore, definitive explanations, or new central entities without user approval.

## 8. Exploration and progression
- Exploration should reveal and open new places over time.
- Players should have reasons to explore, investigate, and navigate between town and forest locations.
- Avoid turning the experience into a generic checklist simulator.
- Objectives should emerge naturally from the situation and should expose players to uncertainty and risk.
- Give the next place and room in plain language. Let a diary lead to the mill, then point the party to North Spur. Players can investigate the optional reports in any order. The final transmission leaves the central question open.

## 9. Audio identity
- Audio is a major contributor to suspense.
- Prioritize believable environmental ambience, spatial distance, footsteps, surface-specific movement, wind, rain, distant sounds, creature vocalizations, and carefully controlled silence.
- Runtime audio should support 3D positioning, distance attenuation, environmental reverb, occlusion, and dynamic transitions.
- Let the score build suspense and leave room for quiet. Use varied sounds for doors, switches and cars. Sound should not constantly announce threats or over-explain what is happening.

## 10. Visual and technical quality
- Judge the playable slice at walking distance, in first person and from a teammate’s view. Compare the same camera angles with photographic concepts and review the walker, hands, clothing and gear in motion. Wet ground, foliage, windows and indoor sound should respond to movement and shelter.
- Aim for grounded, believable realism rather than stylized or exaggerated horror.
- Geometry, proportions, surface detail, lighting, materials, weather, animation, and sound must work together.
- Build reusable systems and documented pipelines.
- Performance must be measured and optimized without sacrificing the intended atmosphere unnecessarily.
- Do not assume a specific Unity version, render pipeline, Blender version, input package, networking solution, target platform, or hardware specification. Inspect the real project and ask before foundational choices.

## 11. Current non-goals and prohibited assumptions
Unless the user explicitly changes the design:
- No weapons or combat-focused progression.
- No flashlight battery depletion.
- No door locking or barricading by players.
- No asymmetric player hallucinations.
- No constant creature pursuit or constant jumpscares.
- No definitive explanation of the central mystery.
- No assumption that all environments must be ruined, bloody, or overtly sinister.
- No unapproved render-pipeline migration, package installation, paid asset purchase, or external service.

## 12. Acceptance principles
A feature is not accepted merely because it compiles. Review it against:
- Does it support suspense and the intended emotional arc?
- Does it fit the ordinary-but-wrong world?
- Is it consistent in solo and co-op with two to five players?
- Is it reusable, configurable, and documented?
- Has it been validated in the actual project context?
- Are performance costs understood?
- Does it preserve the unresolved mystery?
