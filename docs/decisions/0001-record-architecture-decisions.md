# 1. Record architecture decisions

- **Status:** Accepted
- **Date:** 2026-12-22

## Context

Trueline is built in small vertical slices over a long period, partly by an AI coding assistant that starts each session without memory of earlier ones. Decisions that shape the code (the stack, module boundaries, hosting, how AI is used) need to be written down where both people and the assistant will find them, together with the reasons, so they aren't re-argued or quietly undone later.

`CLAUDE.md` holds the rules that must always be followed. It doesn't say why a rule exists, which alternatives were rejected, or what a decision costs.

## Decision

Record each significant architecture decision as an architecture decision record (ADR) in `docs/decisions/`.

- **File name:** `NNNN-short-title.md`, numbered in order (`0001`, `0002`, …). Numbers are never reused.
- **Sections:** a title (`# N. Title`), then **Status** and **Date**, then **Context** (the problem and constraints), **Decision** (what was chosen and why, including the alternatives not chosen) and **Consequences** (what follows, good and bad).
- **Status** is one of: Proposed, Accepted, or Superseded by ADR N.
- **Accepted ADRs are not rewritten.** To change a decision, write a new ADR and mark the old one "Superseded by ADR N". Fixing a typo or a broken link is fine.
- **When to write one:** whenever a decision isn't covered by `CLAUDE.md`, or changes something it says. The assistant proposes the ADR; the owner approves it before anything in `docs/decisions/` is added or changed.
- **Keep `CLAUDE.md` in step:** when an ADR changes a rule, update `CLAUDE.md` in the same change.

## Consequences

- The reasons behind the architecture survive between sessions, and new contributors (human or AI) can read the history instead of guessing.
- Each significant decision takes a short document and an approval step, which slows those decisions down a little.
- `CLAUDE.md` stays short: it states the rules, and the ADRs explain them.
