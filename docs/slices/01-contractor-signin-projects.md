# Slice 1: Contractor sign-in and project creation

## Goal

A contractor signs in with an emailed code, creates a project by typing the job details, and sees their projects in a list. This is the first real feature, so it also sets the patterns every later slice follows: domain model, use case, endpoint, generated client, screen, tests.

## In scope

### Sign-in with an emailed code
- Contractor enters an email → receives a 6-digit code → enters it → is signed in.
- First successful sign-in creates the contractor account (no separate sign-up). Clients are not handled here; they arrive by invite in slice 3.
- Code rules:
  - expires after 10 minutes
  - single use
  - at most 5 wrong attempts, then a new code is needed
  - stored hashed, never in plain text
  - requesting codes is rate-limited per email and per IP (e.g. 5 per 15 minutes)
- The request-code endpoint responds the same way whether or not the email has an account.
- Sessions:
  - opaque session token, stored hashed in a `sessions` table, 30-day sliding expiry
  - phone: token kept in `expo-secure-store`, sent as `Authorization: Bearer`
  - web: token in an httpOnly, Secure, SameSite cookie
  - API accepts either; sign-out deletes the session
- Email goes through an `IEmailSender` interface (Application). Development implementation logs the code to the console. Real email comes in slice 16.

### Contractor profile
- Display name (required on first sign-in) and business name (optional).

### Projects
- Create a project: title (required), job address (optional text), and job details as text fields: goal, rooms or areas, measurements, preferences.
- New projects have status `Draft`.
- List the signed-in contractor's projects, newest first.
- Open a project to see its details; edit the details while it's a draft.
- A contractor can only see and change their own projects.

### Domain (`Contractors.Domain`)
- `Contractor` (Id, Email, DisplayName, BusinessName?, CreatedAt)
- `Project` (Id, ContractorId, Title, Address?, JobDetails, Status, CreatedAt, UpdatedAt)
- `JobDetails` value object (Goal, Areas, Measurements, Preferences) — text for now; photos come in slice 10
- `SignInCode` rules (expiry, attempts, single use) as domain logic with no I/O

### API
| Method | Path | Purpose |
|---|---|---|
| POST | `/auth/code` | Request a sign-in code for an email |
| POST | `/auth/verify` | Verify email + code, start a session |
| POST | `/auth/signout` | End the session |
| GET | `/me` | Current contractor |
| PUT | `/me` | Update display name / business name |
| POST | `/projects` | Create a project |
| GET | `/projects` | List my projects |
| GET | `/projects/{id}` | Get one of my projects |
| PUT | `/projects/{id}` | Update job details (draft only) |

Errors use RFC 9457 problem details.

### App screens
- `(auth)/sign-in`: email field → code field, with "send a new code".
- `(auth)/profile`: display name and business name, shown on first sign-in.
- `(contractor)/projects`: list, with an empty state and a "New project" button.
- `(contractor)/projects/new`: create form.
- `(contractor)/projects/[id]`: details, with edit.
- Unauthenticated users are redirected to sign-in; signed-in users skip it.
- Mobile-first layout; on wide web screens the list and the details sit side by side.

## Tests

- **Domain (tests first):** code expires after 10 minutes; code works only once; 5 wrong attempts invalidates it; project requires a title; only drafts can be edited.
- **API integration (Testcontainers):** full sign-in flow; same response for known and unknown emails; rate limit kicks in; expired session is rejected; a contractor gets 404 for another contractor's project; create → list → get → update.
- **App:** sign-in form validation; project form validation; list empty state.
- **End to end (Playwright, web):** sign in with the code from the dev email sender → set profile → create a project → see it in the list.

## Done when

- [ ] A new contractor can sign in on web and on a phone, set a profile, create a project and see it in the list.
- [ ] All the tests above pass in CI.
- [ ] The OpenAPI spec and generated client are updated and committed.
- [ ] No code, session token or secret appears in logs except the dev email sender's code output.
- [ ] Deployed to the live link.

## Out of scope

Client accounts and invites (slice 3), briefs and tasks (slice 2), photos and uploads (slice 10), real email delivery (slice 16), the event log (slice 3), deleting projects or accounts.

## Tasks

- [ ] **1.1 Feature structure.** Propose the folder structure for one feature across Domain / Application / Infrastructure / Api / app, and wait for approval. Record it in CLAUDE.md.
  **Check:** approved and written in CLAUDE.md.
- [ ] **1.2 Sign-in code rules (tests first).** Write tests for expiry, single use and the 5-attempt limit, then implement `SignInCode` in the domain.
  **Check:** domain tests pass.
- [ ] **1.3 Contractor and project (tests first).** Write tests (title required, only drafts editable), then implement `Contractor`, `Project` and `JobDetails`.
  **Check:** domain tests pass.
- [ ] **1.4 Persistence.** EF configuration and a migration for contractors, sign-in codes (hashed), sessions (hashed tokens) and projects.
  **Check:** the migration applies; a repository round-trip test passes.
- [ ] **1.5 Email interface.** Add `IEmailSender` in Application and a development implementation that logs the code.
  **Check:** requesting a code in development prints it to the console.
- [ ] **1.6 Sign-in endpoints.** `POST /auth/code`, `POST /auth/verify`, `POST /auth/signout`; rate limiting; session authentication accepting a bearer token or a cookie; problem-details errors.
  **Check:** integration tests pass for the full flow, the same response for unknown emails, the rate limit, and expired sessions.
- [ ] **1.7 Profile endpoints.** `GET /me` and `PUT /me`.
  **Check:** integration tests pass.
- [ ] **1.8 Project endpoints.** Create, list, get and update, limited to the contractor's own projects.
  **Check:** integration tests pass, including a 404 for another contractor's project.
- [ ] **1.9 Contract and client.** Regenerate the OpenAPI spec and the app's client; commit both.
  **Check:** CI's contract check passes.
- [ ] **1.10 App sign-in.** Sign-in screens (email → code, "send a new code"), token storage (secure store on phones, cookie on web), and route guards.
  **Check:** component tests pass; sign-in works on web and on a phone.
- [ ] **1.11 Profile screen.** Shown on first sign-in; edits display name and business name.
  **Check:** component test passes; a new contractor is sent to it once.
- [ ] **1.12 Project screens.** List with empty state, create form, and detail with edit; side-by-side on wide web screens.
  **Check:** component tests pass; works on a phone and on desktop web.
- [ ] **1.13 End-to-end test.** Playwright on the web build: sign in with the dev code → set profile → create a project → see it listed.
  **Check:** passes locally and in CI.
- [ ] **1.14 Verify and deploy.** Go through every "Done when" item and deploy.
  **Check:** all boxes in "Done when" are ticked and the live link works.

## Notes for Claude

- This slice sets patterns. Before writing code, propose the folder structure for one feature across Domain / Application / Infrastructure / Api / app, and wait for approval.
- Ask before adding packages (e.g. for rate limiting or hashing); prefer what ASP.NET Core provides.
- Write the domain tests first.
