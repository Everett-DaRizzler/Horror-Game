# Horror Game — Codex Project Instructions

This repository is the development home for a first-person psychological, survival, and atmospheric horror game set in an isolated small town and its surrounding forest.

## Source of truth
- `Documentation/GameRequirements.md` is the current creative and product requirements document.
- `Documentation/Development/AgentCollaborationProtocol.md` defines agent workflow, ownership, handoffs, and conflict prevention.
- `Documentation/Development/ArchitectureDecisions.md` records approved technical decisions.
- `Documentation/Development/ImplementationStatus.md` tracks current progress and known blockers.
- The user's explicit decisions override assumptions in these documents. Update documents when the user approves a change.

## General expectations
1. Inspect before changing. Verify the actual Unity version, render pipeline, packages, input system, networking approach, folder structure, and existing implementation.
2. Do not assume project setup or invent technical facts.
3. Preserve existing work and avoid destructive operations without explicit user approval.
4. Keep changes small, reviewable, documented, and testable.
5. Use reusable, modular systems and data-driven configuration where appropriate.
6. Keep single-player and two-player co-op behavior consistent. Do not create player-specific hallucinations or contradictory shared-world events.
7. Coordinate cross-discipline changes through the Lead Development & Integration Agent.
8. Do not add packages, paid assets, external services, MCP providers, or change the render pipeline without approval.
9. Never commit, push, publish, or change remote Git settings unless explicitly asked.
10. Report validation honestly. Distinguish tested, partially tested, and untested behavior.
11. As work progresses, remove verified obsolete game-only files and temporary builds, captures and test copies. Preserve unique source art, authoring tools, active project files, Unity metadata and user changes. Check references, including runtime resource loads, before retiring an asset. Avoid distributing duplicate packages unless requested, since the group uses Git.

## Specialist agents
Project-scoped custom agent definitions are in `.codex/agents/`.

| Agent | Main ownership |
|---|---|
| Lead Development & Integration Agent | Whole-project coordination, architecture, delegation, integration and escalation. |
| 3D Modeling & Geometry Specialist | Models, geometry, props, architecture, believable imperfections and clutter. |
| Lighting Specialist | Lighting direction, bounce, shadows, exposure and day/night lighting. |
| Materials & Surface Specialist | PBR materials, roughness, reflections, wet surfaces and weathering. |
| Animation Specialist | Rigs, natural movement, weight, transitions and creature animation. |
| Sound Designer | Creative sound identity, ambience, creature sounds, footsteps and audio assets. |
| Audio Systems Engineer | Unity audio implementation, spatialization, attenuation, reverb and occlusion. |
| Technical Artist | Art-engine pipeline, shaders, import standards, optimization and validation. |
| VFX Artist | Fog, rain, droplets, particles, smoke and real-time visual effects. |
| Creature AI Specialist | Perception, stalking, searching, chasing, retreating and scripted encounter integration. |
| Level Designer | Town/forest layouts, exploration flow, hiding spaces and encounter geography. |
| Gameplay Engineer | First-person movement, stamina, flashlight, doors, hiding, map, walkie-talkie and co-op. |
| Narrative Director | Story canon, mystery, environmental storytelling, pacing and ambiguous endings. |
| Performance & QA Engineer | Bug investigation, profiling, regression tests, multiplayer QA and build validation. |

## How to work
- For broad tasks, start with the Lead Development & Integration Agent.
- The Lead should delegate narrow tasks to specialists and coordinate dependencies.
- Specialists must stay within their domain and request cross-discipline changes through the Lead.
- Do not have multiple agents edit the same shared file, scene, prefab, or asset concurrently.
- Before implementing, provide a short plan, acceptance criteria, dependencies, and expected files.
- After implementation, provide a handoff report listing changed files, validation, limitations, and follow-up work.
- Update project documentation when architecture, interfaces, requirements, or progress materially change.

## Current project status
The project may initially be an empty Unity repository. If so, begin with project discovery and setup planning. Do not create a full game, choose a render pipeline, or install packages until the user approves the proposed foundation.
