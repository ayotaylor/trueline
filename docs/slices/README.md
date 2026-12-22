# Build plan: vertical slices

Each slice is a thin, end-to-end piece of the app (domain → API → screen → tests) that leaves the app working and deployable. Build them in order: each one depends only on slices before it.

Expect 1–3 sessions per slice on Pro.

## The loop

### Plan the slice

1. Run `claude` in the repo folder.
2. Run `/plan-slice N` (normal mode; plan mode isn't needed here). Claude writes `docs/slices/NN-name.md` from [the template](_template.md): goal, scope, done-when list, out of scope, and numbered tasks.
3. Review the tasks and ask for changes until they're right. Every task that needs you (an account, a secret, a phone check) must say so in its text, e.g. "(you: create the account)".
4. Claude asks, then commits the spec as `slice N: spec and tasks`, and pushes once you approve.

### Build, one task at a time

5. Say: *"Continue slice N from the first unticked task. Check `git status` first for unfinished work."* For real code, switch to plan mode first (Shift+Tab); tiny tasks (a tick, a doc fix, a one-line change) don't need it.
6. Review Claude's plan for the task and approve it.
7. Claude builds it and runs the task's **Check:**.
8. Once the check passes:
   - If the task taught something later tasks need (a command, a workaround, a surprise), Claude writes it down in `CLAUDE.md`, the slice spec or an ADR.
   - Claude ticks the task's box and asks to commit as `slice N.M: description`.
   - Claude asks to push, then checks the CI run with `gh`. Fix a red run before moving on.
9. Run `/clear`.
10. Repeat steps 5–9 until every task is ticked.

### Finish the slice

11. The last task, *Verify and deploy*, goes through every done-when item. Deploys happen through CI on each push to `main`, so this means checking the live link, not deploying by hand.
12. At the checkpoints (after slices 6 and 9), review `CLAUDE.md` as a whole, beyond the lessons already added in step 8.
13. Start the next slice at step 2.

**If you hit your Pro limit:** stop. In the next window, start again at step 5. The ticked boxes show which task is next, and `git status` shows any half-finished work.

**Tests first** for slices 2–6, 11 and 14, where the business rules live.

**Checkpoints:** after slice 6 and after slice 9, stop and update CLAUDE.md with anything learned.

---

## Foundation

### 0. Walking skeleton
Repo, .NET solution, Postgres, Expo app (web + phone), health check end to end, CI, Claude Code hooks, and a deployed live link.
*Spec:* `00-walking-skeleton.md`

### 1. Contractor sign-in and project creation
Sign in with an emailed code; create a project with text job details; list and open projects.
*Spec:* `01-contractor-signin-projects.md`

## The agreement core

### 2. Manual brief editing
Tasks (phase, effort, wait, dependencies, crew, licensed flag), success criteria with check methods, materials with quantities and who supplies them, prices entered by the contractor (fixed, or hours × rate). Every field records its source. Sending is blocked while anything lacks a price.

### 3. Send a version and invite the client
Immutable JSON snapshot per sent version. Event log starts here (first event: version sent). Client invite by link and QR code; client signs in with an emailed code; client sees a read-only view.

### 4. Negotiation
Client edits under role rules (scope, criteria, own available days; comments only on prices, materials and contractor days). Client-added tasks arrive unpriced. Turn-based versions. Generic snapshot diff for "what changed".

### 5. Scheduler
Pure function: phases, dependencies, effort, waiting time, crew size, both sides' available days, project buffer. Schedule stored in every version; schedule screen.

### 6. Signing
Capped items (allowances; estimates at +15% default) and "up to" totals. Milestones with payment method (escrow, record-only, cash). Schedule approval, cleared only when the schedule changes. Cash acknowledgment. Both sides sign the same version.

> **Checkpoint:** the app is a complete agreement tool without AI. Update CLAUDE.md.

## The AI

### 7. Drafting through the interfaces (stub provider)
`IJobInterviewer`, `IBriefDrafter` with the stub provider. Follow-up questions, gap-filling that never overwrites input, the four quantity calculators, permit and inspection tasks for licensed work. The five sample briefs in `/docs/samples`.

### 8. Real provider and evals
`IChatClient`-based provider selected by config. Draft provenance (provider, model, prompt version). Eval suite over the sample jobs. The contractor's past sent briefs used as examples.

### 9. Commonly-missed check and guides
`IDraftReviewer` second pass. Five curated guides with AI-personalized tips.

> **Checkpoint:** update CLAUDE.md.

## Doing the work

### 10. Uploads
Photos and video for job details and evidence; direct-to-storage upload URLs; camera on phone.

### 11. Task review
Submit a task with evidence per criterion; review window (72h default, 2–7 days); deadline sweeper; reminders; automatic acceptance; in-app notifications from the event log; push notifications.

### 12. Issues
Issue tied to a criterion; fix with new evidence and a fresh window; re-raise; anything else becomes a change request.

### 13. Change orders
Post-signing versions with a reason; slip detection in the sweeper; schedule-only change order for a missed completion date.

## Money

### 14. Ledger and payments (no Stripe)
Append-only ledger. Record-only and cash payments. Deposit as milestone 0. Holds during open issues; partial release. Capped items paid at actual cost up to their caps.

### 15. Escrow in Stripe test mode

## Finish

### 16. Email notifications
Key events by email through the `IEmailSender` interface.

### 17. Demo polish
Seeded sample projects, one-tap "sign in as contractor / client", README, ADRs, live link.
