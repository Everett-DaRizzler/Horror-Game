# First Codex Prompt — Project Discovery and Agent Setup

You are working in the repository that contains this horror game's Codex agent team.

Read these files first:
- `AGENTS.md`
- `Documentation/GameRequirements.md`
- `Documentation/Development/AgentCollaborationProtocol.md`
- `Documentation/Development/ArchitectureDecisions.md`
- `Documentation/Development/ImplementationStatus.md`

Use the `lead_development` agent as coordinator. This first task is READ-ONLY: do not modify project files, install packages, create assets, change Unity settings, or alter Git configuration.

Please:
1. Confirm which custom agents Codex recognizes from `.codex/agents/`.
2. Inspect the repository and determine whether a Unity project already exists.
3. If it exists, report the Unity version, render pipeline, package manifest, input system, networking packages/evidence, build targets, folder structure, existing scenes, test setup, and any existing Blender/asset pipeline documentation.
4. Check whether a Unity MCP bridge is already present in project packages/configuration. Do not install or recommend a second bridge before checking.
5. Identify missing or ambiguous technical decisions.
6. Produce a prioritized setup recommendation with options and tradeoffs for the user to approve.
7. Do not invent results for anything you cannot inspect. Clearly mark each finding as confirmed, inferred, or unknown.

Return:
- Project discovery report
- Existing architecture summary
- Custom agent recognition status
- Risks and blockers
- Recommended next milestone
- Decisions requiring user approval

Do not begin feature implementation until the user approves the foundation.
