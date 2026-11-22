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
