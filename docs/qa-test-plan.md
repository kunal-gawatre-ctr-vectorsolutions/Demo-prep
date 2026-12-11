# QA test plan: Certification Expiry Reminders

Status: DRAFT. Based on `docs/prd/02-prd-official-template.md`, `docs/decisions.md` and the seed data in `src/CertExpiry.Api/Data/SeedData.cs`. The API endpoints do not exist yet, so this plan is at behaviour level. Turn each case into Given/When/Then when the stories are written.

## 1. Scope
- **In:** E1 learner expiry view and detail, E2 admin reminder settings. Each sits behind a feature flag.
- **Out:** E3 dashboard reminder marker (out of scope 2026-12-11; section 3 "E3" is kept for reference and is not run). Email, SMS, push and the manager digest (removed 2026-12-09). Check that none of them appears anywhere.
- **Test levels:** xUnit API tests, Vitest UI tests and Playwright browser scenarios. Run locally, then in CI.

## 2. Environment and data
- Run locally: API on http://localhost:5080, web on http://localhost:5173. The database is rebuilt and reseeded on every API start.
- Automated tests use a fixed clock of 2026-12-08 15:00 UTC (10:00 in America/New_York). Manual tests use the real date, and the seed dates are relative to it.
- Flags: test each epic with its flag OFF (default) and ON. Never commit a flag set to `true`.
- Seed users (`X-User-Id`):

| User | Use |
|---|---|
| Asha (3) | every expiry case |
| Ben (4) | nothing expiring |
| Dev (5) | no manager |
| Carl (6) | deactivated |
| Tom (1) | Training Admin |
| Maria (2) | Manager role (no manager features today) |

## 3. Test cases

### Flags and access
- Flag OFF: the endpoint returns 404 and the UI section is hidden (E1, E2).
- A learner sees only their own certifications. Changing `X-User-Id` must not expose another user's data.
- Only Tom (TrainingAdmin) can change reminder settings. Learner and Manager get a forbidden response and no controls.
- Carl (deactivated) is treated as not signed in. A missing or unknown `X-User-Id` is rejected.

### E1 learner expiry view (Asha, flag ON)
- Lists only items expiring within 90 days, soonest first: Forklift 5, First Aid 25, Ladder Safety 40, OSHA 10 80 days.
- Not listed: Confined Space Entry (lapsed) and Hazmat Awareness (no expiry date) (decision 3).
- Each row shows days left and an urgency colour: critical at 7 days or fewer, warning at 8 to 30, neutral above 30. Days-left text is always shown, not colour alone.
- Boundaries (use extra test data or a fake clock): 7 and 8 days, 30 and 31 days, 90 and 91 days, expires today (0 days), expired yesterday.
- Renew opens the correct renewal course. Ladder Safety has no course: Renew is hidden and it shows "Contact your training admin to renew." (decision 2).
- Ben sees the "nothing expiring" state. Also test the loading and error states.

### E1 detail view
- Shows issue date, expiry date and days left.
- Renewal history: First Aid shows its earlier record, newest first (decision 4). Forklift shows "no earlier records".

### Time and time zone
- Days left is counted in the org time zone (America/New_York), not UTC (decision 1, DECIDED).
- A certification is valid through the end of its expiry day.
- Test near the day change: 04:30 UTC is still the previous day in New York.
- If the clock can be set, check across a daylight-saving change.

### E2 admin settings (Tom, flag ON)
- Lists every certification type of the org, each with an on/off toggle.
- Toggling saves, survives a reload, and shows saving, saved and error states.
- Settings apply to the whole organization, not per user.
- There is no email preview.
- Turning a type on shows no reminder for intervals that have already passed.

### E3 reminder marker (flag ON) — OUT OF SCOPE (2026-12-11), reference only, do not run
- The marker shows the tightest interval reached (decision 7): 60-day for 31 to 60 days left, 30-day for 8 to 30, 7-day for 7 or fewer; none above 60 days. Check the boundaries 61, 60, 31, 30, 8, 7 and 0 days. Only for types with reminders ON.
- A marker has no dismiss control (decision 6).
- A type with reminders OFF shows no marker (Ladder Safety at 40 days, if off).
- Turning a type off removes the marker. No marker for lapsed items.
- A certification already inside 7 days when reminders start is not backfilled with earlier intervals.
- Marker state is correct for every customer, including organizations with 50,000+ learners.

### Contract and regression
- Each API response matches its TypeScript type in `web/src/api.ts`.
- The existing skeleton tests still pass (7 API, 1 Vitest, 1 Playwright at the time of writing).
- `flags.json` still has every flag `false` at merge.

### Non-functional
- Accessibility: keyboard use, visible focus, contrast of the three urgency colours, screen-reader labels (days left, toggle state).
- Responsive: desktop and a phone-width browser.
- Security: authorization on every endpoint, no data for other users, no sensitive data in URLs or logs.
- Performance: the view loads quickly for a learner with many certifications.

## 4. Open points that block or change test cases
- Decisions 1 to 7 in `docs/decisions.md` are DECIDED (2026-12-09). Nothing blocks writing the cases below.
- Marker rule: "reached 60, 30, 7 days" could mean a band (for example 8 to 30 days is the "30-day" marker) or the exact day. The prototype uses bands.
- Still open in the PRD: none for E1 and E2.

## 5. Exit criteria
- Every acceptance criterion has a passing test.
- No open severity-1 or severity-2 defects.
- CI is green (API, web, e2e) and the PRs are reviewed.
- `/security-review` findings are addressed.
- Flags are still off at merge.
