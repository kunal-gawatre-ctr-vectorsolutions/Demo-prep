# Certification Expiry sandbox

Starter repo for the 3-hour agentic workflow dry run. It builds the slice in `docs/decisions.md` from the PRD in `docs/prd/02-prd-official-template.md`.

## Before the clock starts

Needs the .NET 8 SDK and Node 22.

```bash
dotnet restore
dotnet test                      # 7 skeleton tests should pass

cd web
npm ci
npm run typecheck && npm test    # 1 test should pass
npx playwright install chromium
npm run e2e                      # starts API + web, 1 browser test should pass
```

Then push to GitHub, check that CI is green, turn on branch protection for `main` (CI must pass, 1 approval), and create the branch `planning/ACME-CERT-EXPIRY-cert-expiry` for the planning files.

## Run it

```bash
dotnet run --project src/CertExpiry.Api   # http://localhost:5080
cd web && npm run dev                      # http://localhost:5173
```

Open http://localhost:5173 and pick a seed user from "Signed in as".

## What is already here

| Part | Where | Notes |
|---|---|---|
| Data model | `src/CertExpiry.Api/Data/Entities.cs` | Organization (with time zone), User (role, manager, active), CertificationType (renewal course link), Certification (issued, expires) |
| Seed data | `src/CertExpiry.Api/Data/SeedData.cs` | Dates relative to today; one scenario per open decision |
| Fake sign-in | `src/CertExpiry.Api/Auth/CurrentUserAccessor.cs` | `X-User-Id` header |
| Org clock | `src/CertExpiry.Api/Time/OrgClock.cs` | "Today" in the org's time zone |
| Feature flags | `src/CertExpiry.Api/flags.json` | All off |
| Test harness | `tests/CertExpiry.Api.Tests/ApiFactory.cs` | In-memory SQLite, fixed clock |
| Web shell | `web/src/App.tsx` | User switcher and one placeholder card per epic |
| CI | `.github/workflows/ci.yml` | API, web and end-to-end jobs |

What is not here on purpose: the epics themselves. They are built during the run.
