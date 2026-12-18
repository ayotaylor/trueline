---
name: plan-slice
description: Write or refresh the spec for a vertical slice, including its numbered task list. Use when starting a new slice, when asked to plan a slice, or when a slice spec has no Tasks section.
---

# Plan a slice

Input: a slice number (e.g. `/plan-slice 2`).

## Steps

1. Read `CLAUDE.md`, the slice's entry in `docs/slices/README.md`, and `docs/slices/_template.md`.
2. Read the specs of the previous one or two slices for patterns already set. Read code only where the slice touches it; don't scan the whole repo.
3. If `docs/slices/NN-*.md` doesn't exist, create it from the template. If it exists, keep its content and add or fix only what's missing.
4. Fill Goal, In scope, Done when and Out of scope from the README entry and CLAUDE.md. Ask me about anything ambiguous before writing tasks.
5. Write the **Tasks** section following the template's rules exactly:
   - numbered `N.1`, `N.2`, … with a checkbox, a bold name, what to do, and a **Check:** line
   - one commit and one session per task; split anything bigger
   - ordered by dependency: domain → persistence → API → contract and client → app screens → end-to-end tests → verify and deploy
   - domain-rule tasks write tests first
   - the last task is "Verify and deploy"
6. Show me the task list and wait for approval before building.

## While building

- Work on one task at a time, in order. Say which task you're starting ("Starting 2.4").
- When a task is done and its Check passes: tick its box in the spec and commit with `slice N.M: short description`.
- If the plan needs to change, update the Tasks section first and tell me. Never renumber started or finished tasks; add new ones at the end or as `N.Ma`.
- Before `/clear` or at the end of a session, make sure the spec shows which tasks are done, so the next session can continue from the first unticked task.
