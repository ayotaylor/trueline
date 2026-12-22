# 3. Hosting: Fly.io, Neon and Cloudflare Pages

- **Status:** Accepted
- **Date:** 2026-12-21

## Context

Trueline is a portfolio project with a public demo. It needs three things hosted:

- the API, as a container (ASP.NET Core on .NET 10);
- a managed PostgreSQL database;
- the Expo web build, as a static single-page site.

The demo gets little traffic, so the goal is the lowest cost that still feels like a working product: close to $0 a month, deploys from CI on every push to `main`, and no servers to look after. A short delay on the first request after a quiet spell is acceptable; a demo link that takes half a minute to respond is not.

Candidates considered: Azure Container Apps, Google Cloud Run, Fly.io, Render, Railway, Koyeb and Northflank for the API; Neon, or the API host's own database, for Postgres; Cloudflare Pages, EAS Hosting and Netlify for the web build.

## Decision

| Piece | Host | Plan and setup | Expected cost |
|---|---|---|---|
| API container | **Fly.io** | One `shared-cpu-1x` Machine with 512 MB in US East (`iad`), stopped automatically when idle and started on the next request. Deployed from the repo's Dockerfile with `flyctl deploy`. | $0–3.69 / month |
| PostgreSQL | **Neon** | Free plan, AWS `us-east-1`, next to Fly's `iad`. | $0 |
| Web build | **Cloudflare Pages** | Free plan. CI uploads the output of `npx expo export --platform web` with `wrangler`. | $0 |

**Estimated total: $0–4 a month.**

### Why these

- **Fly.io** runs our Docker image as is and stops it when idle. A stopped Machine costs only its root filesystem ($0.15 per GB-month), and it starts again in about a second. A started 512 MB Machine costs $3.69 for a full month, so even an always-on API stays under the $5 of monthly usage that Fly's Free plan reportedly includes (announced November 2026). 512 MB rather than 256 MB, because 256 MB is tight for .NET. It has the simplest setup of the options: one CLI, one config file (`fly.toml`), one API token in CI.
- **Neon**'s Free plan has no end date: 100 compute hours and 1 GB of storage per project each month, pausing after 5 idle minutes. That is ample for a demo. Fly's own managed Postgres costs around $38 a month, and Render's free database expires after 30 days.
- **Cloudflare Pages** serves static files free with no request limit, allows 500 builds a month, and serves a single-page build without extra configuration.

### Alternatives not chosen

- **Google Cloud Run:** the most generous documented free tier (2M requests and 180k vCPU-seconds a month), so likely $0. Not chosen because its setup is heavier: a Google Cloud project with billing turned on, Artifact Registry, and keyless CI login from GitHub. It is the first choice if Fly's pricing changes.
- **Azure Container Apps:** a monthly free allowance (180k vCPU-seconds) would likely make it $0, but the setup is the heaviest (resource group, Container Apps environment, registry credentials, Azure login for CI), and a .NET container starting from zero typically takes several seconds.
- **Render:** the free tier sleeps after 15 minutes and starts slowly (often 30 seconds or more); a machine that never sleeps costs $7 a month.
- **Railway:** the Hobby plan costs $5 a month, and the free plan gives only $1 of usage.
- **Koyeb:** one free instance, but with 0.1 vCPU, which makes .NET start slowly, and an unclear card requirement.
- **Northflank:** a free Sandbox plan with 2 services, but most of its limits are only reported by third parties.
- **EAS Hosting** (web build): 100k free requests a month would be enough, but Cloudflare's unlimited static requests are more generous.
- **Netlify** (web build): its free plan now runs on credits, with metered bandwidth, and pauses projects when they run out.

## Consequences

- **Cold starts.** The first request after a quiet spell waits for the Fly Machine to start and Neon to resume: roughly 1–3 seconds. Requests after that are fast.
- **Three accounts**, each set up by hand, not by Claude: Fly.io (a card is required even on the Free plan), Neon and Cloudflare. CI needs a Fly API token and a Cloudflare API token and account ID as GitHub secrets; the Neon connection string is stored as a Fly secret (`ConnectionStrings__Default`).
- **CORS.** The API must allow the Cloudflare Pages address through `Cors:AllowedOrigins`, set as an environment variable on Fly (`Cors__AllowedOrigins__0`).
- **Migrations** run against Neon as part of deployment, not when the API starts.
- **Neon's limits.** Running out of compute hours or transfer pauses the database until the next month. A real user base means moving to Neon's paid Launch plan ($0.106 per compute hour) or another host.
- **Pricing evidence is mostly secondary.** Most figures above come from third-party summaries dated 2026, not from the providers' own pricing pages, and the details of Fly's Free plan could only be partly confirmed. Check each provider's pricing page when creating the accounts, and revisit this decision if any of them changes its free allowance.

### Sources (checked 2026-12-21)

- Fly.io: [resource pricing](https://docs.fly.io/about/pricing), [Introducing the Free plan](https://fly.io/changelog/introducing-the-free-plan.md), [pricing explained (Ownkube)](https://ownkube.io/compare/fly-io-pricing-explained)
- Neon: [Free plan limits and quotas](https://neon.com/faqs/free-plan-limits-and-quotas), [pricing and example bills (Fastero)](https://fastero.com/blog/neon-pricing)
- Cloudflare Pages: [free plans compared](https://formsubmit.app/blog/netlify-vs-vercel-vs-cloudflare-pages), [for a static site](https://www.sofast.host/blog/cloudflare-pages-vs-netlify/)
- Google Cloud Run: [pricing](https://cloud.google.com/run/pricing)
- Azure Container Apps: [pricing (DevZero)](https://www.devzero.io/blog/azure-container-apps-pricing), [free grant (freetier.co)](https://freetier.co/directory/products/azure-container-apps)
- Render and Railway: [compared (Instapods)](https://instapods.com/compare/railway-vs-render/), [compared (Bootstrap)](https://bootstrap.build/articles/render-vs-railway/)
- Koyeb: [instance types](https://www.koyeb.com/docs/reference/instances), [scale to zero](https://www.koyeb.com/docs/run-and-scale/scale-to-zero)
- Northflank: [pricing](https://www.northflank.com/pricing)
- EAS Hosting: [Expo pricing](https://expo.dev/pricing), [billing plans](https://docs.expo.dev/billing/plans/)
