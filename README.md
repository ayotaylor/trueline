# Trueline

Project management for contractors and their clients. A homeowner and a contractor agree on exactly what a job is, what it costs and when it happens, then run the job against that agreement until both say it's done and the money is released. Backend in .NET 10 with PostgreSQL; one Expo app for iOS, Android and web. See [CLAUDE.md](CLAUDE.md) for architecture and rules, and [docs/slices](docs/slices) for the build plan.

## Run locally

Prerequisites: Docker, .NET 10 SDK, Node.js (LTS).

1. Start Postgres:

   ```sh
   docker compose up -d
   ```

   Defaults (local only): database, user and password `trueline` on `localhost:5433` (5433 avoids clashing with a locally installed Postgres). Override with `POSTGRES_*` environment variables.

2. Set up the API (once). The connection string lives in user secrets, never in the repo:

   ```sh
   cd api
   dotnet tool restore
   dotnet user-secrets set "ConnectionStrings:Default" \
     "Host=localhost;Port=5433;Database=trueline;Username=trueline;Password=trueline" \
     --project src/Trueline.Api
   dotnet ef database update -p src/Trueline.Infrastructure -s src/Trueline.Api -- --environment Development
   ```

   Elsewhere (CI, production) set the `ConnectionStrings__Default` environment variable instead.

3. Run the API and check it:

   ```sh
   dotnet run --project api/src/Trueline.Api --launch-profile http
   curl localhost:5110/health   # {"status":"ok","database":"ok"}
   ```

   Tests: `dotnet test api` (Docker must be running; the integration tests start their own Postgres).
4. Run the app:

   ```sh
   cd ui
   npm install
   cp .env.example .env   # once; sets EXPO_PUBLIC_API_URL to the local API
   npx expo start         # press w for web, or scan the QR code with Expo Go
   ```

   With the API running, the home screen shows "API: ok / Database: ok".
   Tests: `npm test`. Type check: `npx tsc --noEmit`. After the API contract changes, regenerate the typed client with `npm run gen:api`.
