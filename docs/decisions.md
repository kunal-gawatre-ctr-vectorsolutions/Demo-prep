# Decisions for the 3-hour dry run

Status: **PROPOSED**. Confirm or change each one in the 0:25 open-items slot, then change its status to DECIDED. Each references the open question it closes in the Decisions table of `docs/prd/02-prd-official-template.md`.

## Today's slice

| Epic | PRD user story | Flag | In today's run |
|---|---|---|---|
| E1 Learner expiry view | US-1 | `learnerExpiryView` | Yes |
| E2 Admin reminder settings | US-4 | `adminReminderSettings` | Yes |
| E3 Reminder rules: which reminders show on the dashboard (60, 30, 7 days) | US-2 | `reminderRules` | Stretch |
| Manager digest, email and SMS | US-3 (removed) | — | No: out of scope (2026-12-09) |

## Decisions

| # | Question (PRD Decisions) | Proposed decision | Status |
|---|---|---|---|
| 1 | Time zone basis for "days left" | Count days in the organization's time zone (`Organization.TimeZoneId`). A certification is valid through the end of its expiry day. Use `OrgClock.Today(timeProvider, tz)`. | PROPOSED |
| 2 | Fallback when a certification type has no linked renewal course | Hide the Renew button and show "Contact your training admin to renew." | PROPOSED |
| 3 | What counts as a suspect expiry date | A certification with no expiry date is left out of the learner expiry view. No flag is shown in this slice. | PROPOSED |
| 4 | Where renewal history comes from (gap not listed in the PRD) | Earlier certification records of the same type for the same learner, newest first. | PROPOSED |
| 5 | E2 email preview | Removed. Email and SMS are out of scope; reminders show on the dashboard only (the expiry view is the notification), and the manager digest is dropped. Set by the requester on 2026-12-09. | DECIDED |

## Seed data that exercises these decisions

Sign in as **Asha Learner (user 3)**:

| Certification | Expires | Tests |
|---|---|---|
| Forklift Operator | today + 5 | Critical colour, listed first |
| First Aid | today + 25 | Warning colour; has one earlier record (decision 4) |
| Ladder Safety | today + 40 | No renewal course (decision 2) |
| OSHA 10 | today + 80 | Inside the 90-day window |
| Confined Space Entry | today âˆ’ 10 | Lapsed: not in the "expiring" list |
| Hazmat Awareness | no date | Suspect (decision 3) |

Other users: **Ben (4)** has nothing expiring within 90 days (the "nothing expiring" state). **Dev (5)** has no manager. **Carl (6)** is deactivated and cannot sign in. **Tom (1)** is the training admin for E2. **Maria (2)** is the manager.

## Parked

Every other item in the PRD Decisions table is parked for this run, with the reason "not needed for E1, E2 or E3".
