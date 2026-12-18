# Trueline

Project management for contractors and their clients. A homeowner and a contractor agree on exactly what a job is, what it costs and when it happens, then run the job against that agreement until both say it's done and the money is released. Backend in .NET 10 with PostgreSQL; one Expo app for iOS, Android and web. See [CLAUDE.md](CLAUDE.md) for architecture and rules, and [docs/slices](docs/slices) for the build plan.

## Run locally

Prerequisites: Docker, .NET 10 SDK, Node.js (LTS).

1. Start Postgres:

   ```sh
   docker compose up -d
   ```

   Defaults (local only): database, user and password `trueline` on `localhost:5433` (5433 avoids clashing with a locally installed Postgres). Override with `POSTGRES_*` environment variables.

2. API: _coming in slice 0.3–0.4._
3. App: _coming in slice 0.6–0.7._
