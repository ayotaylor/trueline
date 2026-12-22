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

   Tests: `dotnet test --solution api` (Docker must be running; the integration tests start their own Postgres).
4. Run the app:

   ```sh
   cd ui
   npm install
   cp .env.example .env   # once; sets EXPO_PUBLIC_API_URL to the local API
   npx expo start         # press w for web, or scan the QR code with Expo Go
   ```

   With the API running, the home screen shows "API: ok / Database: ok".
   Tests: `npm test`. Type check: `npx tsc --noEmit`. After the API contract changes, regenerate the typed client with `npm run gen:api`.

5. On a phone (Expo Go, same Wi-Fi as your computer). `localhost` on the phone is the phone itself, so the API must listen on your network and the app must use your computer's address:

   ```sh
   dotnet run --project api/src/Trueline.Api --launch-profile http --urls http://0.0.0.0:5110
   ipconfig getifaddr en0   # your computer's address on macOS, e.g. 192.168.1.103
   cd ui && EXPO_PUBLIC_API_URL=http://<that address>:5110 npx expo start
   ```

   Scan the QR code. Allow incoming connections if the firewall asks. If the phone can't open `http://<that address>:5110/health` in its browser, it isn't reaching your computer: check that both are on the same network and that the address hasn't changed.

## Deployment

Every push to `main` that passes CI deploys automatically (see [ADR 0003](docs/decisions/0003-hosting.md)):

- **API** → Fly.io app `trueline-api` (<https://trueline-api.fly.dev>), built from [api/Dockerfile](api/Dockerfile) with [api/fly.toml](api/fly.toml). Before each new version starts, Fly runs the EF Core migration bundle (`/app/efbundle`) against the database.
- **Database** → Neon Postgres (AWS us-east-1). Its connection string is the Fly secret `ConnectionStrings__Default`.
- **Web app** → Cloudflare Pages project `trueline` (<https://trueline-6c4.pages.dev>; Cloudflare added the `-6c4` because `trueline.pages.dev` was taken), built with `npx expo export --platform web` and `EXPO_PUBLIC_API_URL=https://trueline-api.fly.dev`.

GitHub secrets used by CI: `FLY_API_TOKEN`, `CLOUDFLARE_API_TOKEN`, `CLOUDFLARE_ACCOUNT_ID`.

To deploy the API by hand: `flyctl deploy api --remote-only` from the repo root.
