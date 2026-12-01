# Code ledger: MindPuck.Unity

Every tracked source file and the ticket in this repo's tree that accounts for it (MAT-T484; method:
`mindattic-agent-standard/docs/build-up.md`). Regenerate with
`tickets ledger MindPuck.Unity`. Rows marked `assigned`
are written by agents and kept on regeneration; a folder row (ending in `/`) covers every file under it.

**Accounted: 14 of 14 files (100%).** Unseated: 0. Unaccounted: 0.

## Assigned

| Path | Ticket | How | Note |
|---|---|---|---|
| `Assets/MindPuck/Core/` | MPU-T19 | assigned | the web core ported 1:1 (rng, geometry, nav grid, level, level gen, physics, bot); physics, pars and bot serve all three schemes of F1.1 (R1); a deliberate cross-language port of MindPuck.Web, not R14 duplication |
| `Assets/MindPuck/Editor/ProjectSetup.cs` | MPU-T2 | assigned | generates the scene, the two template materials and build settings (the port's scaffolding) |
| `Assets/MindPuck/Game/` | MPU-T19 | assigned | the code-built table, materials, meshes and the game shell (MindPuckGame mirrors the web's main.ts: gaze client, modes, HUD); every file serves the feature's schemes together (R1); history credits MPU-T4/T5 were partial |
| `Assets/MindPuck/Tests/CoreTests.cs` | MPU-T19 | assigned | NUnit tests of the ported core across all schemes |

## Every file

| Path | Status | Ticket | From | Other tickets in its history |
|---|---|---|---|---|
| `Assets/MindPuck/Core/Bot.cs` | accounted | MPU-T19 | assigned |  |
| `Assets/MindPuck/Core/Geometry.cs` | accounted | MPU-T19 | assigned |  |
| `Assets/MindPuck/Core/Level.cs` | accounted | MPU-T19 | assigned |  |
| `Assets/MindPuck/Core/LevelGen.cs` | accounted | MPU-T19 | assigned |  |
| `Assets/MindPuck/Core/NavGrid.cs` | accounted | MPU-T19 | assigned |  |
| `Assets/MindPuck/Core/Physics.cs` | accounted | MPU-T19 | assigned |  |
| `Assets/MindPuck/Core/Rng.cs` | accounted | MPU-T19 | assigned |  |
| `Assets/MindPuck/Editor/ProjectSetup.cs` | accounted | MPU-T2 | assigned |  |
| `Assets/MindPuck/Game/GameBootstrap.cs` | accounted | MPU-T19 | assigned |  |
| `Assets/MindPuck/Game/GameMaterials.cs` | accounted | MPU-T19 | assigned |  |
| `Assets/MindPuck/Game/MeshBuilder.cs` | accounted | MPU-T19 | assigned |  |
| `Assets/MindPuck/Game/MindPuckGame.cs` | accounted | MPU-T19 | assigned |  |
| `Assets/MindPuck/Game/TableView.cs` | accounted | MPU-T19 | assigned |  |
| `Assets/MindPuck/Tests/CoreTests.cs` | accounted | MPU-T19 | assigned |  |
