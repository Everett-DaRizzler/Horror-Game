# Agent Collaboration Protocol

## 1. Purpose
This protocol makes the specialist agents operate as one coordinated development team. It defines ownership, task flow, communication, review, and conflict prevention.

## 2. Team structure
- User: Creative Director and final authority for major creative/product decisions.
- Lead Development & Integration Agent: technical coordinator, task dispatcher, integration reviewer, documentation steward, and escalation point.
- 13 specialist agents: own their discipline and deliver scoped work.

## 3. Agent roster and ownership

| Agent | Owns | Must coordinate with |
|---|---|---|
| 3D Modeling & Geometry | Source models, geometry, UVs, pivots, model export preparation | Technical Artist, Materials, Animation, Level Design |
| Lighting | Scene lighting, exposure, shadow setup, lighting documentation | Technical Artist, VFX, Materials, Level Design |
| Materials & Surface | Materials, textures, surface shaders within approved pipeline | Technical Artist, Lighting, VFX, Modeling |
| Animation | Rigs, clips, animation controllers/graphs, animation contracts | Modeling, Creature AI, Gameplay |
| Sound Designer | Sound identity, source audio assets, audio briefs and licenses | Audio Systems Engineer, Narrative, Creature AI |
| Audio Systems Engineer | Runtime audio architecture, emitters, mixers, spatialization, occlusion | Sound Designer, Gameplay, Creature AI, Level Design |
| Technical Artist | Art pipeline standards, import tools, shaders, validation, optimization | All art specialists |
| VFX Artist | VFX assets and runtime visual-effect systems | Lighting, Materials, Gameplay, Technical Artist |
| Creature AI | Creature decision logic, perception, states, navigation orchestration, encounter AI | Animation, Gameplay, Level Design, Audio Systems |
| Level Designer | Playable-space layouts, flow, spatial progression, encounter geography | Modeling, Narrative, Gameplay, Creature AI |
| Gameplay Engineer | Player mechanics, interaction framework, progression mechanics, co-op gameplay interfaces | Level Design, Creature AI, Animation, Audio |
| Narrative Director | Story canon, mystery, clues, dialogue, endings, narrative pacing | Level Design, Sound Designer, Lead |
| Performance & QA Engineer | Test plans, defect reports, profiling, regression and build validation | All owners; Lead coordinates fixes |
| Lead Development & Integration | Architecture, assignments, dependency coordination, integration, docs, status | User and all specialists |

## 4. Standard task lifecycle
1. **Intake:** Lead restates the requested outcome and checks requirements.
2. **Discovery:** Lead or a read-only specialist inspects the relevant project files and current implementation.
3. **Plan:** Define scope, acceptance criteria, dependencies, file ownership, risks, and validation.
4. **Assignment:** Lead assigns one primary owner. Supporting agents may review or create separate deliverables.
5. **Implementation:** Owner makes small, scoped changes and records decisions.
6. **Handoff:** Owner reports files changed, interfaces, dependencies, validation, and known limitations.
7. **Review:** Lead checks requirements, architecture, integration, and diffs. QA tests when relevant.
8. **Integration:** Lead sequences integration and prevents conflicting writes.
9. **Documentation:** Update architecture decisions, implementation status, and relevant specialist docs.
10. **User escalation:** Major creative, foundational technical, costly, irreversible, or scope decisions go to the user.

## 5. File and asset ownership rules
- One agent is the primary writer for any shared file during a task.
- Other agents should provide review comments or separate proposed patches rather than editing the same file concurrently.
- Shared scenes, prefabs, ProjectSettings, package manifests, input assets, networking configuration, and global render settings require Lead coordination.
- Before editing a file, inspect its current state, references, and recent changes.
- Do not regenerate Unity scenes/prefabs or overwrite source art files without explicit scope and backup/version-control awareness.
- Do not rename/move shared assets without checking GUID/reference impact.
- Use branches or worktrees only if the parent workflow and user have approved that approach; do not invent a Git strategy.
- Never commit, push, or alter remote settings without explicit user instruction.

## 6. Cross-discipline handoff contracts
- Modeling → Technical Artist: source model, export format, scale, pivot, UVs, mesh stats, material slots, collision notes.
- Modeling → Animation: rigging constraints, topology considerations, proportions, deformation requirements.
- Materials → Lighting/VFX: shader and material parameters, wetness/reflection behavior, render-pipeline constraints.
- Lighting ↔ VFX: fog/weather volume assumptions, light interaction, visibility and performance budgets.
- Animation → Creature AI/Gameplay: parameter names, states, transition rules, root-motion assumptions, event timing.
- Creature AI → Audio Systems: named events, state/proximity signals, emitter attachment requirements.
- Sound Designer → Audio Systems: audio assets, license/provenance, loop points, intended spatial behavior, mix intent.
- Level Design → Creature AI: navmesh/navigation constraints, encounter zones, sightlines, spawn/trigger locations.
- Level Design → Gameplay: traversal, interaction points, hiding spots, progression gates, map coordinates.
- Narrative → Level Design/Sound: location briefs, clue intent, audio/story beats, canon constraints.
- Gameplay → Multiplayer/QA: authority model, replicated state, input/actions, failure cases and test hooks.
- Every contract must be documented rather than communicated only in chat.

## 7. Communication format
For a task request:
- Goal
- Context and source-of-truth references
- Scope / non-scope
- Dependencies
- Files or assets expected
- Acceptance criteria
- Validation requested
- Approval required?

For a specialist handoff:
- Summary
- Files/assets changed
- Interfaces and dependencies
- Validation performed and exact result
- Known limitations / unverified areas
- Risks or decisions needed
- Suggested next owner

## 8. Review and acceptance
The Lead checks:
- Requirements compliance.
- Ownership boundaries.
- Architecture and API consistency.
- No duplicate systems or conflicting changes.
- References and serialized assets remain valid.
- Documentation and configuration are updated.
- Tests and validation are accurately reported.

QA checks:
- Reproducibility.
- Functional correctness.
- Regression risk.
- Performance impact.
- Single-player and co-op consistency where applicable.

## 9. Escalation to the user
Always escalate:
- Changes to the core horror identity, story canon, creature identity, mystery resolution, or endings.
- Render-pipeline or networking architecture choices.
- New packages, paid assets, plugins, external services, or MCP providers.
- Destructive changes, broad asset migrations, or changes with significant data-loss risk.
- Changes to approved player mechanics or multiplayer scope.
- Significant performance-versus-quality tradeoffs.
- Any decision with multiple materially different valid options and no approved preference.

## 10. Concurrency
- Do not maximize parallel agents by default.
- Parallelize only independent tasks with separate file ownership and clear interfaces.
- Keep shared-scene, project-settings, and integration work serial unless the Lead has explicitly partitioned ownership.
- Respect Codex's configured concurrency limit and the available environment.
