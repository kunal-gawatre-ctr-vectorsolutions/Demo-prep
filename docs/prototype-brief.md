# Prototype brief: Certification Expiry Reminders (Stage 4)

Source: `docs/prd/02-prd-official-template.md`, `docs/decisions.md`, urgency tokens in `web/src/styles.css`.

**Scope change 2026-12-09:** no email or SMS. Reminders show on the learner dashboard only, and the expiry view is the notification. The manager digest is dropped. This brief now has 3 screens and no emails.

Note: the Guide refers to a lean PRD and a wireframe brief that are not in this repo. This brief is derived from the full PRD. Treat the screen list below as a proposal for review.

## Prompt to give the UX tool

> Read `docs/prd/02-prd-official-template.md`, `docs/decisions.md` and `web/src/styles.css`. Build a throwaway clickable prototype of the whole feature: the 3 screens below. Use the urgency colours from the CSS variables. Use the seed data in `docs/decisions.md` for every example. Do not add anything out of scope (the PRD "Not in scope" list), including email, SMS, push and any manager view. Where the brief and the PRD disagree, or the PRD is silent, list each conflict instead of choosing.

## Rules for the prototype
- Throwaway: no backend, no real routing needed. Click-through only. Keep it in `docs/prototype/`, not under `src/` or `web/src/`.
- Urgency colours: critical `#b91c1c` (7 days or fewer, or lapsed), warning `#b45309` (8 to 30 days), neutral `#4b5563` (more than 30 days). Do not use colour alone: show the days-left text too.
- "Today" is 2026-12-08, counted in the org time zone (America/New_York).
- Web only, desktop and mobile widths. Accessible and localisable text (no text in images).
- Each screen shows its feature flag as a small label, so reviewers see which epic it belongs to.

## Screens

### S1. Learner expiry view with reminders (dashboard section) — Epic E1 (flag `learnerExpiryView`). The reminder marker is E3, out of scope for the build (2026-12-11); the prototype still shows it
- Lists certifications expiring in the next 90 days, soonest first.
- Row: certification name, expiry date, days left, urgency indicator, **Renew** button.
- Reminder: a row shows a reminder marker ("7-day", "30-day" or "60-day") once the certification reaches 60, 30 or 7 days before expiry, but only for certification types with reminders turned on (S3). This marker is the notification. There is no separate notification list, email or SMS.
- States to draw: populated list, "nothing expiring" empty state, loading, error.
- Example data (Asha): Forklift Operator 5 days (critical, 7-day reminder), First Aid 25 (warning, 30-day reminder), Ladder Safety 40 (neutral, no Renew), OSHA 10 80 (neutral, no reminder yet).
- Not shown in the list: Confined Space Entry (lapsed) and Hazmat Awareness (no expiry date), per decision 3.
- Ladder Safety has no renewal course: hide Renew and show "Contact your training admin to renew." (decision 2).

### S2. Certification detail — Epic E1, flag `learnerExpiryView`
- Opens from a row in S1.
- Shows issue date, expiry date, days left, and renewal history (earlier records of the same type, newest first, decision 4). **Renew** button as in S1.
- States: with history (First Aid), without history (Forklift), no renewal course (Ladder Safety).

### S3. Admin reminder settings — Epic E2, flag `adminReminderSettings`
- Visible to Training Admin only (Tom). Other roles see no access.
- Lists the organization's certification types, each with an on/off toggle. Settings apply to the whole organization.
- Show: saved state, saving, error, and a note that turning a type on does not show reminders for intervals already passed.
- No email preview.
- States: all off (default), some on.

## Out of this prototype (removed 2026-12-09)
Reminder email, manager weekly digest and admin email preview. Email, SMS and push are out of scope in the PRD.

## Known conflicts and open points to log in the Go Forward notes (`04-go-forward.md`)
1. Dismissing a reminder: decided 2026-12-09. A marker cannot be dismissed (PRD decision 24).
2. Reminder marker versus admin setting: a certification inside 60 days but of a type with reminders off shows no marker.
3. The lean PRD and wireframe brief are missing from the repo, so the screen list is inferred.
4. Time zone basis for "days left" is decision 1 (DECIDED 2026-12-09): org time zone, valid through the end of the expiry day.
5. A deactivated learner cannot sign in, so they see no reminders (PRD decision 4).
6. The Guide mentions "2 emails". With email out of scope, that line in the Guide no longer applies.

## Exit check
Everyone can click through S1 to S3 and see the reminder marker on the dashboard. Every conflict above is either resolved or written down.
