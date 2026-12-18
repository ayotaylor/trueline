# Slice 0: Walking skeleton

## Goal

Every layer exists and is connected: the Expo app (on web and on a phone) calls the .NET API, which reads from Postgres, and the result is shown on screen. CI checks every push, and the web build and API are deployed to a live link. No product features yet.

## In scope

### Repo
- Monorepo layout as in CLAUDE.md: `/api`, `/app`, `/contracts`, `/docs`.
- `.gitignore`, `.editorconfig`, root `README.md` (one paragraph + how to run locally).
- `CLAUDE.md` at the root (already written).

### Backend
- .NET 10 solution `api/Contractors.sln` with projects: `Contractors.Domain`, `Contractors.Application`, `Contractors.Infrastructure`, `Contractors.Api`, plus `Contractors.Domain.Tests` and `Contractors.Api.Tests`.
- Project references follow the dependency rule: Domain ← Application ← Infrastructure ← Api.
- Nullable enabled and warnings as errors in a shared `Directory.Build.props`.
- EF Core with Npgsql, an empty `AppDbContext` and an initial migration.
- `GET /health` returns `{ "status": "ok", "database": "ok" }`, checking the database connection.
- Configuration from `appsettings.json` + user secrets + environment variables. No secrets in the repo.
- Local Postgres via `docker-compose.yml` at the root.

### API contract
- ASP.NET Core's built-in OpenAPI generation produces the spec at build time; it's committed to `/contracts/openapi.json`.
- CI fails if the committed spec is out of date.
- The app's typed client is generated from it (`openapi-typescript` + `openapi-fetch`) into `/app/api`, via `npm run gen:api`.

### App
- Expo app in `/app` with TypeScript (strict) and Expo Router.
- Route groups created but empty: `(auth)`, `(contractor)`, `(client)`.
- One home screen that calls `/health` through the generated client with TanStack Query and shows "API: ok / Database: ok" or an error.
- API base URL from config (`EXPO_PUBLIC_API_URL`).
- Runs on web (`npx expo start` → `w`) and on a phone through Expo Go.
- Jest + React Native Testing Library set up, with one test for the home screen.

### Tests
- `Contractors.Domain.Tests`: one placeholder test so the project runs in CI.
- `Contractors.Api.Tests`: integration test for `/health` using `WebApplicationFactory` + Testcontainers Postgres.

### CI (GitHub Actions)
- On every push and PR: `dotnet build`, `dotnet test`, contract up-to-date check, `npm ci`, `tsc --noEmit`, `npm test`, and `scripts/check-slice-specs.sh` (every slice spec has numbered tasks).

### Claude Code setup
- `.claude/settings.json` with hooks: after edits, run `dotnet format` on changed C# files and Prettier on changed TS files.
- Block edits to `.env*` files and `appsettings.*.json` secrets sections.

### Deployment
- API as a container; Postgres managed; Expo web build as a static site.
- Pick the lowest-cost hosts that fit (check current pricing). Candidates: API on Azure Container Apps, Fly.io, Render or Railway; Postgres on Neon or the same host; web on EAS Hosting, Cloudflare Pages or Netlify.
- Deploy from CI on pushes to `main`.

### Decision records
- `docs/decisions/0001-record-architecture-decisions.md`
- `docs/decisions/0002-stack.md` (.NET 10, Postgres, Expo, modular monolith, provider-agnostic AI)
- `docs/decisions/0003-hosting.md` (the hosts chosen and why)

## Done when

- [ ] `docker compose up -d` then `dotnet run` starts the API locally; `/health` returns ok.
- [ ] `npx expo start` shows "API: ok / Database: ok" in a web browser and on a phone through Expo Go.
- [ ] CI is green, and fails if a test fails, a type check fails, or the committed OpenAPI spec is out of date.
- [ ] The live web link shows the same health status from the deployed API and database.
- [ ] Hooks format code after Claude edits it.
- [ ] The three ADRs are written.

## Out of scope

Authentication, any domain entities, styling beyond defaults, app store builds, email, AI, the event log.

## Tasks

- [ ] **0.1 Repo basics.** Create the folder layout (`/api`, `/app`, `/contracts`, `/docs`, `/scripts`), `.gitignore`, `.editorconfig`, a short root `README.md`, and `docker-compose.yml` with Postgres.
  **Check:** `docker compose up -d` starts Postgres and you can connect to it.
- [ ] **0.2 .NET solution.** Create `Contractors.sln` with the four projects and two test projects, references following the dependency rule, and `Directory.Build.props` (nullable, warnings as errors).
  **Check:** `dotnet build api` succeeds; Domain references nothing.
- [ ] **0.3 Database access.** Add EF Core + Npgsql, an empty `AppDbContext`, configuration from appsettings / user secrets / environment, and the initial migration.
  **Check:** the migration applies to the local database.
- [ ] **0.4 Health endpoint and tests.** Add `GET /health` with a database check; an integration test using `WebApplicationFactory` + Testcontainers; a placeholder domain test.
  **Check:** `dotnet test api` passes; `curl localhost:<port>/health` returns ok.
- [ ] **0.5 OpenAPI contract.** Generate the OpenAPI document at build time into `/contracts/openapi.json` and commit it.
  **Check:** building regenerates the file with no diff.
- [ ] **0.6 Expo app.** Create the Expo app in `/app` (TypeScript strict, Expo Router), the empty route groups, and Jest + React Native Testing Library.
  **Check:** `npx expo start` opens on web; `npm test` runs.
- [ ] **0.7 API client and home screen.** Generate the typed client (`npm run gen:api`), add TanStack Query, read `EXPO_PUBLIC_API_URL`, and show the health status on the home screen, with a test.
  **Check:** the web app shows "API: ok / Database: ok"; the test passes.
- [ ] **0.8 Phone check.** Run the app on a phone through Expo Go against the local API.
  **Check:** the phone shows the same health status.
- [ ] **0.9 Claude Code hooks.** Add `.claude/settings.json` hooks to format changed C# and TS files after edits and block edits to secret files.
  **Check:** an edit by Claude gets formatted automatically; an edit to `.env` is blocked.
- [ ] **0.10 CI.** Add the GitHub Actions workflow: build, tests, contract up-to-date check, type check, app tests, and `scripts/check-slice-specs.sh`.
  **Check:** CI is green; it goes red when a test fails or the contract is stale.
- [ ] **0.11 Choose hosting.** Compare current prices for the candidate hosts and write `docs/decisions/0003-hosting.md`. Stop and hand over any step that needs an account or payment details.
  **Check:** the ADR names the chosen hosts and estimated monthly cost.
- [ ] **0.12 Deploy.** Deploy the API container, managed Postgres and the Expo web build; deploy from CI on pushes to `main`.
  **Check:** the live web link shows "API: ok / Database: ok".
- [ ] **0.13 Decision records.** Write `0001-record-architecture-decisions.md` and `0002-stack.md`.
  **Check:** both files exist and match CLAUDE.md.
- [ ] **0.14 Verify and deploy.** Go through every "Done when" item.
  **Check:** all boxes in "Done when" are ticked.

## Notes for Claude

- Plan first; list the commands you'll run and the packages you'll add before adding them.
- Keep the home screen deliberately plain; design comes with real screens.
- If a hosting choice needs an account or payment details, stop and hand that step to me.
