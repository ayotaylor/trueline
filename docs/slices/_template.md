# Slice N: Name

## Goal

One paragraph: what works at the end of this slice that didn't before.

## In scope

What the slice includes, grouped by area (domain, API, app, tests, infrastructure).

## Done when

- [ ] Observable outcomes that prove the slice is finished.

## Out of scope

What is deliberately left for later slices (name the slice).

## Tasks

Rules:
- Numbered `N.M` (slice number, task number). Never renumber a task once work has started; add new tasks at the end, or as `N.Ma` if order matters.
- Each task is one commit and fits in one session.
- Ordered so each task depends only on tasks above it.
- Tasks that add business rules write the tests first.
- Each task has a **Check:** line saying how to verify it.
- The last task is always: verify every "Done when" item and deploy.
- Tick the box when the task is committed. Commit message: `slice N.M: short description`.

- [ ] **N.1 Task name.** What to do.
  **Check:** how to verify it.
- [ ] **N.2 Task name.** What to do.
  **Check:** how to verify it.
- [ ] **N.X Verify and deploy.** Go through every "Done when" item; deploy to the live link.
  **Check:** all boxes in "Done when" are ticked.

## Notes for Claude

Anything specific to this slice: approvals needed, decisions to stop for, patterns to follow.
