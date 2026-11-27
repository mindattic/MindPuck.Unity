---
layer: bible
status: living
---
# MindPuck.Unity — Project Bible

> Single source of truth for what MindPuck.Unity IS, is NOT, and the rules that keep it coherent.
> README says how to build and run it; the rules themselves are in MindPuck.Web's `docs/DESIGN.md`;
> the finish line lives in `docs/RELEASE.md`.

## 1. The one sentence {#MPU-§1}
The Unity 6 port of MindPuck: the same gaze-driven puck game, rules ported one file for one file from
MindPuck.Web's TypeScript core to C#.

## 2. The product promise {#MPU-§2}
- The same three control schemes (magnetic, steer, repulsor; F1), the same solver-proven levels and pars.
- Gaze from MindAttic.Webcam through the `com.mindattic.eyetracker` package; the mouse stands in when no
  tracker is connected.
- Nothing in the scene is authored by hand; everything is built from code at runtime.

## 3. What it is NOT {#MPU-§3}
- Not the canonical game: MindPuck.Web is. This port is frozen and takes no new features.
- Not a WebGL build: the gaze client's `ClientWebSocket` does not run in WebGL.
- Not a camera app: no camera code runs inside Unity.

## 4. Architecture canon {#MPU-§4}
```
 tracker page --> Webcam bridge (ws://localhost:8787/gaze) --> com.mindattic.eyetracker --> MindPuckGame
                                                                         MindPuck.Core (rules, no engine refs)
```
### 4.1 Assemblies
| Path | Role |
|---|---|
| `Assets/MindPuck/Core` (`MindPuck.Core`) | Port of `MindPuck.Web/src/core`, `noEngineReferences` |
| `Assets/MindPuck/Game` (`MindPuck.Game`) | Camera, table, meshes, loop, IMGUI HUD |
| `Assets/MindPuck/Editor` (`MindPuck.Editor`) | Scene, template materials, build settings, Windows build |
| `Assets/MindPuck/Tests` (`MindPuck.Tests`) | NUnit EditMode tests for the core |

### 4.2 Domain model
Same as MindPuck.Web: table 16 x 9 (table x = world +X, table y = world -Z), `Level`, `GazeMode`, `PuckSim`.

### 4.3 Key services
`PuckSim.Advance` (120 Hz), `LevelGen.GenerateLevel` on a worker thread, `Solver.SolveLevel`,
`ProjectSetup.CreateScene` / `BuildWindows`.

## 5. The Laws {#MPU-§5}
Inherits `MindAttic.HouseRules.md` by reference.
1. **The core is a port, not a design.** Same constants, same order of random draws, `double` everywhere,
   `Math.Floor(x + 0.5)` for JavaScript rounding. {#MPU-LAW-1}
2. **Frozen.** Rule changes land in MindPuck.Web first and are ported only on the owner's request. {#MPU-LAW-2}
3. **Gaze package changes are commits in MindAttic.Webcam**, which must be cloned beside this repo. {#MPU-LAW-3}
4. **Tests are NUnit** and run only when the owner asks. {#MPU-LAW-4}

## 6. Verified state {#MPU-§6}
- Port with core tests and generated scene (MPU-T2, `d6caf79`); magnetic (MPU-T3), steer (MPU-T4), steer
  anchoring (MPU-T5, `11e7bf1`).
- 44/44 tests green at `7a28547` (MS-1 check 2, 2026-11-20).

## 7. Active frontier {#MPU-§7}
`docs/RELEASE.md`: shared milestone MS-1; this repo's part is the frozen port on the run menu.

## 8. Quality bar {#MPU-§8}
The project compiles in Unity 6000.4.3f1, the Windows player builds, and the core still matches the web
core for the same seed.

## 9. Glossary {#MPU-§9}
See MindPuck.Web `docs/BIBLE.md` §9 (par, hold, steer anchor, bridge).
