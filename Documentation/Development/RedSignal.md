# Red Signal

17 December 2026 · Alder Reach · Unity 6000.7.0f1 · HDRP · LAN and Relay protocol 12

## Play

Use [the current setup guide](Player.md#set-up-co-op). All five computers need this update. Import the cumulative Unity package once into an existing co-op project. The full project ZIP is for a fresh installation. Keep the host's scene and project link. The package leaves a recipient’s saved scene and encounter timings alone.

- Scroll either way to switch the right hand between the flashlight and flare pistol. The light remembers its switch position. Left click fires toward the centre of the view. Right mouse still raises the radio. E still interacts.
- Each walker gets one flare per life. Only the player who respawns reloads. Unused rounds never stack. Firing again replaces your previous signal if it is still burning. Disconnecting removes that walker and any active flare. Reconnecting creates a fresh walker. The shot burns for at most 18 seconds. A wall, tree or slope can cut the flight short or block the sightline. For a long signal, choose open sky.
- The host sets the pace. The saved development scene at installation used signs at 1 minute, hunt at 3 and climax at 5. The original distribution scene uses 2.8, 11 and 19 minutes. Evidence can advance these stages. The time marks unlock behaviour. They do not guarantee an immediate charge.
- During the hunt a committed attacker can follow through a doorway, break a viable front window, cross a hall, or reach through car glass. There is one candidate breakable front pane per residence. The approach, clearance and landing must work. Public buildings use their entrances. A closed door delays pursuit. Reaching a wall alone cannot trigger a catch. Climax adds room ambushes.
- The heartbeat follows the current target and builds as the threat approaches. A confirmed catch drives a face lunge and a loud sound specific to the attacker. Start at a low volume. A teammate can be next while the victim returns to Route 6. The game keeps clues and grants nine seconds of protection after the 2.45-second recovery. When no eligible teammate remains the encounter can end.

## Try it with a group

1. Have one walker stay at the river truss or Hemlock Lookout. Another fires up from the road by the market. Try a second player's round against the ground. Compare the reflection, sparks and burned cartridge. Open M before scrolling to check that map use does not fire the gun.
2. Once a pursuit is underway, run toward 153 River Road. Aim the light at the front room. Close the exterior door and retreat through an interior door. The stalker can choose a different route on another attempt. To escape, break sight and turn off a predictable path. The Veil still responds to being watched.
3. Keep a second living walker close. Let the first be caught. Only that player should see the close-up. Listen for the change of target, then check the journal, equipment and respawn point. A newly joined player should see the same damaged window. If both walkers fired earlier, only the respawned walker should have 1/1. Fire again, switch to the flashlight and back, then try another shot. The counter should stay at 0/1 even after the light burns out. Repeat with an unused shot at death and confirm the counter stops at 1/1.

## Implementation

- **Pursuit** — NightPresence, PresenceHunt, PresenceShelter, PresenceSites, PresenceEntry, StalkerPath, PresenceSash and PresenceSplinters track the route, target, door and selected glass. The chase budget starts at 78 seconds, gains 18 seconds at climax and can extend with fresh contact. The pursuer can still lose a trail and search. The encounter uses one shared creature.
- **Player and network** — AlderGame, AlderOnlineMenu, ReachPlayer, ReachRecovery, ReachEncounter, ReachSignal and PlayerPose handle controls, the session, victim identity and equipment. The host validates the shot and computes its path at launch. Later movement of a blocking door cannot alter that path. SignalPistol, SignalLight and SignalEmber draw the model, burn, streak and lighting.
- **Image** — PredatorView, ApparitionForms and ApparitionMasks light the wet features, detail the jaws and suppress the duplicate world body during a victim’s close-up. RainCeiling and PassingFront layer independently moving clouds over the HDRI. NightShift and DarkHours use the actual beam state.
- **Sound** — NightScore and the ten new Ogg assets under Assets/AlderReach/Resources/RedSignal add four kill sounds, three pulse samples and three 72-second tracks. Half of a Bell, Under the Sluice and Ledger of Ice rotate with the original score.

## Checks and limits

| Check | Observed |
| --- | --- |
| Pursuit | 26 passes. The runner covered 302.3 m in 50.3 simulated seconds. The same attacker took a second target. All four forms entered via doors and glass. Routes included a bedroom, washroom, 163 to 177 River Road, market, shed, six civic sites and an occupied car. A closed wall and shut door blocked a grab. |
| Equipment and recovery | 11 input checks used simulated Unity keyboard and mouse state with game focus supplied to the input handler. Five more checked overdue recovery, snapshot handling and world mesh restoration for every form. A downward round struck the road in about 20 ms. These original checks predate the per-life refill. |
| Audio | 132 checks passed. The pulse rose from 69 to 128 BPM with source gain from 0.0395 to 0.142. Offline stress mixes included 768 overlaps. Their measured maximum was −1.67 dBTP, excluding voice and other world audio. Physical headphone levels depend on the listener’s hardware. |
| Co-op | All 44 LAN checks passed. A live Relay run used one host and four guests, with 22 recorded passes. A sixth user was refused until a place opened. The host’s target change, persistent broken pane, stage, independent cartridges, impacts and death were shared. Synthetic speech used 8 proximity routes and 20 radio routes. |
| Visual review | Reviewed Direct3D 12 Play Mode frames at dusk and night, all four kill views, the door and window animations and the pistol. The rising flare was visible at the truss (212 m), the lookout (828 m) and from an elevated test view roughly 1.4 km away. Nearby foliage at North Spur partly hid the core. |
| Distribution | The package was imported by Unity into a separate protocol 11 Online project. Alder Reach entered and exited Play Mode. All 57 installed files matched the tested copy and both existing scenes kept their hashes. The full project archive passed content and CRC checks for 1,629 files. |

The tests used one Windows PC with separate network endpoints. They did not cover separate household machines or physical microphones. Pursuit checks advanced simulation in fixed steps, accelerated ordinary door swings and staged encounters. Relay checks injected host state for the target switch and damage. Navigation and rendered break-ins were tested separately. Coverage is representative. Some terrain, furniture arrangements and lines of sight can still block an approach. No Play Mode tests ran inside the user's working scene.

## Louder kill sounds

The audio-only update remasters Bite, Glaze, Maw and Friction for the victim. The original death timing, teammate cue, heartbeat, music and protocol 12 stay unchanged. Anyone with the original Red Signal package can optionally import **Alder Reach - Louder Kills.unitypackage** afterward to hear the same change. The earlier listening sample and base downloads retain the original mix.

The four imported 3.36-second stereo clips gained 6.22 to 6.95 LU integrated. Their loudest 400 ms gained 4.47 to 5.06 LU. All 768 simulated overlaps passed four-times oversampled peak checks. The highest measured peak was −1.22 dBTP. These checks exclude unrelated world audio and microphones. Start at low volume when testing.
