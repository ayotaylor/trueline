# Trueline

Project management for contractors and their clients. A homeowner and a contractor agree on exactly what a job is, what it costs and when it happens, then run the job against that agreement until both say it's done and the money is released.

Portfolio project: private repo, polished code, low-cost live demo. Optimize for clarity and correctness over cleverness.

## Stack

- **Backend:** .NET 10, ASP.NET Core (minimal APIs), EF Core, PostgreSQL
- **Frontend:** one Expo app (React Native + TypeScript) for iOS, Android and web, used by both contractors and clients. Expo Router for navigation, TanStack Query for server state, API client generated from the OpenAPI spec
- **AI:** provider-agnostic. Capability interfaces in Application; provider access through `Microsoft.Extensions.AI` (`IChatClient`), so models and services can be swapped by configuration. A stub provider serves tests and the demo
- **Payments:** Stripe test mode only. No real money moves
- **Tests:** xUnit, Testcontainers (Postgres); Jest + React Native Testing Library (app); Playwright (web build); Maestro (mobile end-to-end, key flows only)

## Repo layout

```
/api            .NET solution
  /src
    Trueline.Domain             entities, value objects, rules. No dependencies
    Trueline.Application        use cases, ports (interfaces)
    Trueline.Infrastructure     EF Core, Stripe, Claude API, email
    Trueline.Api                endpoints, auth, background sweeper
  /tests
  /prompts      versioned prompt files for the AI capabilities
/ui             Expo app (iOS, Android, web)
  /app          Expo Router routes: (contractor)/, (client)/, (auth)/
  /components   shared UI components
  /features     feature folders matching backend modules (agreements, execution, payments, scheduling, drafting)
  /api          generated API client (do not edit by hand)
  /lib          hand-written app infrastructure (API client setup)
/contracts      OpenAPI spec, generated from the API at build time and committed; CI fails if it's out of date. The app's client is generated from it
/docs
  /decisions    architecture decision records (ADRs)
  /samples      sample briefs: AI examples, eval cases and demo data
```

## Commands

<!-- Fill in once the repo skeleton exists -->
- Build: `dotnet build api`
- Test: `dotnet test --solution api`
- App dev: `cd ui && npx expo start` (press `w` for web, or scan the QR code with a phone)
- App tests: `cd ui && npm test`
- Type check: `cd ui && npx tsc --noEmit`
- Generate API client: `cd ui && npm run gen:api` (from `/contracts/openapi.json`)

## Architecture rules

1. **Modular monolith.** Modules: Agreements, Execution, Payments, Scheduling, Drafting. Modules talk through application services or events, never through each other's tables.
2. **Versions are immutable documents.** Every sent version of an agreement is stored as one complete JSON snapshot (scope, criteria, materials, prices, schedule, field sources). Never update a sent version; create a new one. "What changed" is a generic diff of two snapshots.
3. **Proposals and change orders are the same thing.** Versions before signing are proposals; versions after signing are change orders and require a reason.
4. **Event log.** Every state change appends a domain event. Notifications, the timeline and the audit trail read from it. One background sweeper handles all deadlines (review windows, reminders, schedule slips).
5. **AI suggests, code decides.** The AI returns structured drafts only. Code validates the shape, calculates quantities, adds permit and inspection tasks for licensed work, and owns every rule about money, versions and sign-off. AI never sets prices.
6. **AI is swappable, in two layers.**
   - *Capabilities* (Application, `Trueline.Application/Drafting`): `IJobInterviewer` (follow-up questions), `IBriefDrafter` (draft brief), `IDraftReviewer` (commonly-missed check). Use cases depend only on these. Inputs and outputs are our own DTOs, never a provider's types.
   - *Providers* (Infrastructure): implementations built on `IChatClient`, selected by configuration (`Ai:Provider`, `Ai:Model`). Adding a provider means registering a new `IChatClient`; no use case changes.
   - Prompts live in versioned files under `/api/prompts`, not in code.
   - Every draft records provider, model and prompt version (draft provenance).
   - The stub provider returns canned drafts from `/docs/samples`; tests and the public demo use it.
   - Evals in `/api/tests/Evals` run the sample jobs against any configured provider, so models can be compared.
7. **Money:** `decimal` wrapped in a `Money` value object, never `double`. One ledger, append-only.
8. **Time:** store UTC; schedules work in whole days on the participants' calendars.
9. **The scheduler is a pure function.** Same inputs, same schedule. Reflow means rerunning it from today with finished tasks fixed.

## Domain glossary

- **Job details:** goal, rooms, photos/video, measurements, preferences. Entered by either side; the AI asks follow-up questions for what's missing.
- **Brief:** the drafted scope: tasks, success criteria, materials, capped items, schedule.
- **Task:** work item with a phase, effort hours, wait time, dependencies, crew size, optional licensed-work flag, and a price (fixed, or hours × rate).
- **Phase:** fixed order: demo → rough-in → inspection → prep → install → finish → punch list.
- **Success criterion:** what "done" means for a task, with a check method: photo, measurement, checklist or walkthrough.
- **Field source:** every drafted value records who set it: contractor, client or app. The app fills only empty fields and never overwrites the contractor's input.
- **Version:** an immutable sent snapshot of the brief. **Agreement** = the version both sides signed, with the client's schedule approval.
- **Capped item:** billed at actual cost with a receipt, up to a cap. An *allowance* has a cap the contractor sets; an *estimate* is capped at its amount plus a margin (15% default). Above the cap needs a change order.
- **Milestone:** a group of tasks tied to a payment. Payment method per milestone: escrow, record-only or cash ("not protected"). An optional materials deposit is milestone 0.
- **Review window:** time the client has to accept a submitted task (72h default, 2–7 days per job). Silence means automatic acceptance.
- **Issue:** a client objection tied to a specific signed criterion. Anything else is a change request.
- **Change request:** a draft change order the contractor prices and sends.

## Business rules (must always hold)

- Only the contractor starts a project.
- A version can't be sent while any task or material lacks a price.
- Client may edit scope, success criteria and their own available days; they may only comment on prices, materials and the contractor's working days. Tasks the client adds arrive unpriced.
- Signing requires both sides to sign the same version and the client to have approved its schedule. A new version clears schedule approval only if its schedule differs.
- Sign-off is judged only against the signed success criteria.
- An open issue holds its milestone's money until resolved (fix accepted, partial release agreed, or change order).
- A missed completion date requires a schedule-only change order with a reason.
- Cash milestones are acknowledged by both sides at signing.
- One client signs per project; other client-side people can view and comment.

## Coding conventions

- C#: nullable enabled, warnings as errors, file-scoped namespaces, records for value objects, no static mutable state.
- Domain layer has no framework dependencies and no I/O.
- Endpoints are thin: validate, call one application service, map the result.
- TypeScript: strict mode; API types come from the generated client, never hand-written.

## Frontend rules

- **Mobile first.** Design every screen for a phone, then widen. On-site contractor actions (today's tasks, schedule, comments, submitting a task with camera photos) must be fast on a small screen; full scope editing gets a wider layout on desktop web.
- **One codebase.** Use platform-specific files (`.web.tsx`, `.native.tsx`) only when a platform genuinely needs different behavior; prefer responsive layout.
- **Roles by route group.** Contractor and client screens live in separate Expo Router groups; shared components go in `/components`.
- **Server state in TanStack Query;** local UI state in components. No global store unless a real need appears.
- **Business rules live in the backend.** The app shows and submits; it never decides prices, versions, acceptance or money. UI checks are for convenience only.
- **Device features through Expo modules:** camera and media (`expo-image-picker` / `expo-camera`), push (`expo-notifications`), secure token storage (`expo-secure-store`; web falls back to a secure cookie).
- **Uploads go straight to object storage** with short-lived upload URLs from the API, never through the API body.
- Accessibility: every touchable has a label; text respects system font size.
- Names follow the glossary exactly (`CappedItem`, not `Allowance` or `EstimateItem`).

## How to work in this repo

- **Plan before coding** for anything beyond a small fix; wait for approval.
- **Slices are built from numbered tasks.** Every slice spec in `docs/slices/` has a `## Tasks` section of numbered tasks (`N.1`, `N.2`, …) following `docs/slices/_template.md`. Use the `/plan-slice` skill to write them. Never start building a slice whose spec has no task list.
- **The build loop** (plan, build one task at a time, finish) is in [docs/slices/README.md](docs/slices/README.md#the-loop).
- **One task at a time, in order.** Tick the task's box in the spec when it's done and commit as `slice N.M: description`. A new session continues from the first unticked task. If the plan changes, update the task list first; never renumber started tasks.
- Keep diffs small and focused.
- **Tests first for domain rules.** Every business rule above has a test named after it.
- Read only the files the task needs; don't scan the whole repo.
- Ask before: committing, pushing, adding a package, changing the OpenAPI contract, writing a database migration, or touching anything in `/docs/decisions`.
- **Commits:** always ask before committing, even when the task is done and its check passes. Commit messages have no `Co-Authored-By` trailer.
- **Pushes:** always ask before pushing. After a push, check the CI run with `gh` and fix a red run before moving on.
- Never commit secrets. Config comes from user secrets / environment variables.
- Claude Code hooks (`.claude/settings.json`, scripts in `.claude/hooks/`) format C# and TS files after every edit and refuse edits to `.env*` files (except `.env.example`) and to secrets in `appsettings*.json`.
- When a decision is made that isn't covered here, propose an ADR in `/docs/decisions`.
