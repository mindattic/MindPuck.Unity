---
codex: 1
project: MindPuck.Unity
code: MPU
layer: stories
status: living
updated: 2026-11-19
---
<!-- GENERATED from MindAttic.Tickets/data/Tickets.db by `tickets db render`. Do not edit: this file is rewritten from the database; change stories and tickets with the tickets CLI. -->

# MindPuck.Unity — User Stories
> ✅ done (shipped & tested) · 🟡 partial · ⬜ planned. Every ✅ cites the test.

## Priority backlog
_Nothing recorded yet._

## Tickets
> Permanent log of every change and fix — this repo's ticket system. Rows are append-only: never
> delete or reword one; only move its Status (open → closed / wont-do) and fill in Ref. Status is
> a word, not a glyph, so tickets don't count toward the story index. Keep this section last.

| ID | Date | Type | Status | Summary | Ref |
|---|---|---|---|---|---|
| MPU-T1 | 2026-11-19 | docs | closed | Start the permanent ticket log in the ticket database | — |
| MPU-T2 | 2026-11-19 | feature | closed | Unity version of MindPuck on the EyeTracker Unity client (MAT-T160) | d6caf79 |
| MPU-T3 | 2026-11-19 | feature | closed | Gaze now pulls the puck to where you look (magnetic) by default; F1 switches between magnetic and the original repulsor; levels are solver-verified in both modes | c0466cb |
| MPU-T4 | 2026-11-19 | feature | closed | Third gaze mode: look at the edge of the puck and it travels that way, so you keep your eyes on the puck; F1 steps through magnetic, steer and repulsor; levels solver-verified in all three | e99f9e2 |
| MPU-T5 | 2026-11-19 | fix | closed | Match the web: steer zone widened to 2.2 to 6 radii (edited, awaiting a build: the heavy-process lease is stuck), and port the shell's steer anchoring (measure and remove the standing gaze offset from the puck) and the follow-the-dot calibration pass | 11e7bf1 |
| MPU-T6 | 2026-11-20 | fix | closed | CoreTests.cs: SteerAccel zero-at-far-range assertion needs a float tolerance, not exact 0 (found by /tests) | MindPuck.Tests.PhysicsTests.SteerAccel_IsZeroAtTheCentreFullAtTheEdgeAndFadesFarAway |
| MPU-T7 | 2026-11-22 | docs | closed | 2026-11-22 morning | — |
| MPU-T8 | 2026-11-24 | fix | wont-do | Hunt the whole repo for real bugs with no time limit and fix every confirmed one | portfolio reset: open-ended bughunt on a frozen port; real bugs get their own tickets |
| MPU-T9 | 2026-11-25 | feature | wont-do | Add run.ps1 and a generated run.bat to MindPuck.Unity over deploy-lib.ps1 Publish-Unity: Redeploy makes Development and Release Windows players in R:\MindAttic\Apps\MindPuck.Unity\{Debug,Release}. Outcome: both players exist and launch | duplicate of MAT-T291 (double-run filing by the planner, 2026-11-25) |
| MPU-T10 | 2026-11-25 | feature | closed | Add run.ps1 and a generated run.bat to MindPuck.Unity over deploy-lib.ps1 Publish-Unity: Redeploy makes Development and Release Windows players in R:\MindAttic\Apps\MindPuck.Unity\{Debug,Release}. Outcome: both players exist and launch | b9e37fdb62d11b507e52e13b777e1b39e436dc27 |
| MPU-T11 | 2026-11-27 | feature | open | The Unity port stays a faithful copy of the web rules, is playable from the run menu, and takes no new features | — |
| MPU-T12 | 2026-11-27 | feature | closed | Development and Release players install through the shared run menu | children done |
| MPU-T13 | 2026-11-27 | feature | closed | The README says the port is frozen and where rule changes are made | children done |
| MPU-T14 | 2026-11-27 | docs | closed | README and AGENTS.md: MindPuck.Unity is frozen at the web core of MindPuck.Web commit 67e8725 (steer anchoring); rule changes land in MindPuck.Web first and are ported only on the owner's request; no new features here | 1ead729 |
| MPU-T15 | 2026-11-27 | feature | wont-do | MS-1 check #4 (exists) fails: MindPuck.Unity and MindPuck.Unreal Release builds on R:\MindAttic\Apps via the run menu | portfolio reset: covered by the milestone's own tasks; the check passes when they are done (steward does not re-propose a declined check ticket) |
| MPU-T16 | 2026-11-29 | feature | closed | Replace the README-rendered GitHub Page with a marketing brochure (.github/brochure.json, shared Agency generator, MAT-T356) | fd7f433 |
| MPU-T17 | 2026-11-29 | chore | closed | README.md becomes the standard short pointer to the repo's MindAttic docs wiki page; its full content moves to docs/overview.md, the wiki front page (MAT-T355) | — |
| MPU-T18 | 2026-11-30 | feature | closed | MindPuck rules ported 1:1 to C# on the Unity gaze client, all three schemes, matching the web | built: MPU-T2..T5 |
| MPU-T19 | 2026-11-30 | feature | closed | Core rules, table and gaze client, magnetic, steer and repulsor with steer anchoring | built: d6caf79, c0466cb, e99f9e2, 11e7bf1 |
| MPU-T20 | 2026-12-01 | feature | open | Membrane of MPU-T11: the run-menu install (MPU-T12) and the freeze notice (MPU-T13) meet in one claim, the installed Release player is the port frozen at web 67e8725; prove it with one launch | — |
| MPU-T21 | 2026-12-03 | chore | closed | Commit the regenerated docs/USER_STORIES.md before the workspace reset (MAT-T541) | f5382c0 |
| MPU-T22 | 2026-12-03 | chore | open | Where a non-epic ticket filed without a parent is seated and flagged, so none enters the plan unseated; move its children to where they really belong | — |
| MPU-T23 | 2026-12-03 | chore | closed | Where a non-epic ticket filed without a parent is seated and flagged, so none enters the plan unseated; move its children to where they really belong | children done |
| MPU-T24 | 2026-12-03 | fix | open | Use the Release folder: one flat Release deploy, no C:\Apps or Debug/Release paths (MAT-T550) | — |
| MPU-T25 | 2026-12-03 | chore | open | Where a non-epic ticket filed without a parent is seated and flagged, so none enters the plan unseated; move its children to where they really belong | — |
