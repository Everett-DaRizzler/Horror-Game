# Horror Game — Codex Agent Team

This bundle contains a project-scoped Codex team for a first-person psychological/survival/atmospheric horror game.

## Contents
- `AGENTS.md` — always-on project-wide instructions for Codex.
- `Documentation/GameRequirements.md` — approved creative direction and game requirements.
- `Documentation/Development/AgentCollaborationProtocol.md` — ownership, task lifecycle, handoffs, and conflict prevention.
- `Documentation/Development/ArchitectureDecisions.md` — approved vs undecided technical choices.
- `Documentation/Development/ImplementationStatus.md` — initial project status and next steps.
- `.codex/agents/*.toml` — 14 custom project-scoped agent definitions (13 specialists + Lead Development & Integration).

## Install into your repository
1. Create/open your Unity project repository.
2. Extract this bundle into the repository root, preserving the `.codex` folder.
3. Confirm that `AGENTS.md`, `Documentation/`, and `.codex/agents/` are directly inside the repository root.
4. Open that repository in Codex and ensure the project is trusted so project-scoped Codex configuration can load.
5. Start a new Codex session or reload the project if needed.
6. Ask Codex to list/recognize the custom agents and perform a read-only project discovery.

Codex project-scoped custom agents are defined as separate TOML files in `.codex/agents/`. Each file includes `name`, `description`, and `developer_instructions`. They inherit the parent session's permissions, model/provider, and MCP configuration unless supported settings are explicitly configured. This bundle intentionally avoids pinning a model, sandbox, or approval policy so it can inherit your current Codex setup.

## First prompt to use in Codex
Use `START_HERE_CODEX_PROMPT.md`.

## Important
- These files configure agent instructions; they do not install Blender, Unity packages, assets, or a Unity MCP bridge.
- They do not create the Unity project or automatically grant agents separate filesystem permissions. Custom agent role files are instructions/configuration, not security boundaries.
- Do not assume Unity version, render pipeline, networking, input system, target platform, or Blender workflow. Inspect first.
- Do not add packages, change the render pipeline, install MCP providers, purchase assets, or make destructive changes without approval.
- The current Codex configuration format is documented by OpenAI and may evolve. If Codex reports a schema issue, check its current Subagents documentation before changing the files.
