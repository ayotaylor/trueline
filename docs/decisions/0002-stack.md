# 2. Stack and architecture

- **Status:** Accepted
- **Date:** 2026-12-22

## Context

Trueline is project management for contractors and their clients: both sides agree on a job's scope, price and schedule, then run the job against that agreement until the money is released. It deals with money, versioned agreements and deadlines, so correctness matters more than speed of prototyping.

It is a portfolio project built mostly by one person with an AI coding assistant. That sets the constraints:

- **Clarity and correctness over cleverness.** The code is meant to be read.
- **One person maintains it**, so the number of codebases, languages and moving parts should be small.
- **Contractors work on phones on site; clients may use a laptop.** The app must run on iOS, Android and the web.
- **A low-cost public demo**, with no real money moving.
- **AI helps draft job briefs**, but the market for models changes quickly, so the app must not be tied to one provider.

## Decision

### Backend: .NET 10, ASP.NET Core minimal APIs, EF Core, PostgreSQL

- **.NET 10 and C#:** a strong type system with nullable reference types, records for value objects, and mature tooling. Nullable is enabled and warnings are errors across the solution.
- **ASP.NET Core minimal APIs:** thin endpoints that validate, call one application service and map the result, with no controller layer to maintain. Its built-in OpenAPI generation produces the API contract.
- **EF Core with PostgreSQL (Npgsql):** migrations kept in the repo; Postgres's JSON support suits immutable agreement snapshots (each sent version is one complete JSON document).
- **Money** is `decimal` wrapped in a `Money` value object, never `double`, with one append-only ledger. **Time** is stored in UTC.

### Architecture: a modular monolith

- **One deployable API** with five modules: Agreements, Execution, Payments, Scheduling and Drafting. Modules talk through application services or events, never through each other's tables.
- **Layers per solution:** `Trueline.Domain` (entities, value objects and rules; no dependencies, no I/O) ← `Trueline.Application` (use cases and ports) ← `Trueline.Infrastructure` (EF Core, Stripe, AI providers, email) ← `Trueline.Api` (endpoints, auth, background sweeper).
- **Every state change appends a domain event**; notifications, the timeline and the audit trail read from that log, and one background sweeper handles all deadlines.
- **Why not microservices:** one person can't justify the operational cost, and the module boundaries can be enforced inside one process. A module can be split out later if it ever needs to be.

### Frontend: one Expo app for iOS, Android and web

- **Expo (React Native) with TypeScript in strict mode:** one codebase for both roles (contractor and client) on all three platforms. Contractors run it on their phones through Expo Go during development; the web build is a static site.
- **Expo Router** for navigation, with contractor, client and auth screens in separate route groups.
- **TanStack Query** for server state; local UI state stays in components, with no global store unless a real need appears.
- **API types are generated, never written by hand:** the OpenAPI document is generated from the API at build time and committed in `/contracts`; the app's typed client is generated from it with `openapi-typescript` and called through `openapi-fetch`. CI fails if either is out of date.
- **Business rules live in the backend.** The app shows and submits; it never decides prices, versions, acceptance or money.
- **Why not separate native apps and a web app:** three codebases for one person. **Why not a web app alone:** on-site work needs the camera and push notifications, and must be fast on a phone.

### AI: provider-agnostic, in two layers

- **Capabilities** are interfaces in `Trueline.Application/Drafting` (`IJobInterviewer`, `IBriefDrafter`, `IDraftReviewer`), using the app's own input and output types. Use cases depend only on these.
- **Providers** are implementations in Infrastructure built on `Microsoft.Extensions.AI` (`IChatClient`), selected by configuration (`Ai:Provider`, `Ai:Model`). Adding a provider means registering a new `IChatClient`; no use case changes.
- **AI suggests, code decides.** The AI returns structured drafts only. Code validates them, calculates quantities, adds permit and inspection tasks for licensed work, and owns every rule about money, versions and sign-off. AI never sets prices.
- Prompts are versioned files under `/api/prompts`; every draft records its provider, model and prompt version. A stub provider returns canned drafts from `/docs/samples` for tests and the public demo, and evals in `/api/tests/Evals` compare providers on the same sample jobs.

### Payments: Stripe, test mode only

No real money moves. Escrow-style milestones, record-only payments and cash ("not protected") are modelled in the app's own ledger.

### Tests

- **Backend:** xUnit, with Testcontainers running a real PostgreSQL for integration tests. Every business rule in `CLAUDE.md` gets a test named after it, written first.
- **App:** Jest and React Native Testing Library; Playwright for the web build; Maestro for a few key mobile flows end to end.
- **CI (GitHub Actions)** runs the build, both test suites, formatting, the type check and the contract checks on every push.

## Consequences

- **Two languages, C# and TypeScript**, joined by a generated contract, so a change to the API shows up as a type error in the app instead of a runtime bug.
- **One API to deploy and one database**, which keeps hosting cheap (see [ADR 0003](0003-hosting.md)). Module boundaries have to be kept by discipline and review, because a monolith doesn't enforce them by itself.
- **Expo limits native code:** Expo Go only includes the native modules it ships with. A library with its own native code would need a development build.
- **The AI layer adds indirection** (capability interfaces, providers, prompt files, evals) compared with calling one model directly. In return, models can be swapped and compared by configuration, and tests and the demo run without any AI provider.
- **.NET 10, Expo SDK 58 and TypeScript 6 are recent versions**, and some tools lag behind them. For example, `openapi-typescript` needs an npm `overrides` entry to accept TypeScript 6.
