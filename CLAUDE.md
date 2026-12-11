# CLAUDE.md — Certification Expiry sandbox

Sandbox repo for a 3-hour dry run of the agentic initiative workflow. The feature is fictional (Acme Learn). Nothing here ships.

## Read first
- PRD: `docs/prd/02-prd-official-template.md`
- Decisions and today's slice: `docs/decisions.md`. If a decision is still PROPOSED, ask before building on it.
- Only build E1 and E2. E3 (dashboard reminder marker, flag `reminderRules`) is **out of scope** (set 2026-12-11): do not build it, test it or add its flag. Everything else in the PRD is out of scope today.

## Stack
- API: ASP.NET Core 10 minimal API in `src/CertExpiry.Api`, EF Core with SQLite.
- Tests: xUnit + WebApplicationFactory in `tests/CertExpiry.Api.Tests`. Use `ApiFactory` and `CreateClientAs(userId)`.
- Web: React 18 + Vite + TypeScript in `web/`. Unit tests with Vitest + Testing Library. Browser tests with Playwright in `web/e2e`.

## Commands
- API: `dotnet run --project src/CertExpiry.Api` (http://localhost:5080)
- API tests: `dotnet test`
- Web: `cd web && npm run dev` (http://localhost:5173, proxies /api to the API)
- Web checks: `cd web && npm run typecheck && npm test`
- Browser tests: `cd web && npm run e2e` (starts both servers)

## Branches
- `develop` is the shared working branch. Everyone can commit and push to it, directly or by merging an epic branch into it. CI runs on every push to `develop`.
- `main` is protected. Change it only by a pull request from `develop` (or an epic branch). CI must pass and one person other than the author must approve. Merge `develop` into `main` when its CI is green.
- Keep `develop` working: pull before you push, run the tests first, never force-push, never delete it.

## Rules
1. **Tests first.** Write failing tests from the PRD acceptance criteria (or QA's Given/When/Then scenarios), then the code. Run them and show they fail before implementing.
2. **One worktree per epic.** `git worktree add ../wt-E1 -b epic/E1-learner-expiry-view`. Do not edit files outside your epic's worktree.
3. **Feature flags stay off.** Put each epic behind its flag in `src/CertExpiry.Api/flags.json` (`FeatureFlags.cs`). The flag stays `false` when you merge. Endpoints return 404 when their flag is off; the UI hides the section.
4. **Time.** Never use `DateTime.Now` or `DateTime.Today`. Inject `TimeProvider` and use `OrgClock.Today(time, org.TimeZoneId)`. Tests use `FakeTimeProvider` (fixed at 2026-12-08 15:00 UTC in `ApiFactory`).
5. **Sign-in is fake.** The caller sends `X-User-Id`. Use `CurrentUserAccessor`. Check roles: learners see only their own certifications; only TrainingAdmin changes reminder settings.
6. **Database.** It is rebuilt and reseeded from `SeedData.cs` on every API start, so there are no migrations. To add a column, change the entity and restart. Add seed rows only if a test needs them.
7. **Urgency colours** are the CSS variables in `web/src/styles.css`: critical at 7 days or fewer, warning at 8 to 30, neutral above 30.
8. **Contracts.** When you add or change an API response, update the matching TypeScript type in `web/src/api.ts` in the same PR.
9. **PRs** use `.github/pull_request_template.md`. Run `/pr-review-toolkit:review-pr` and `/security-review` before asking for human review.

## Seed users (X-User-Id)
1 Tom (TrainingAdmin) · 2 Maria (Manager) · 3 Asha (Learner, every expiry scenario) · 4 Ben (nothing expiring) · 5 Dev (no manager) · 6 Carl (deactivated)
