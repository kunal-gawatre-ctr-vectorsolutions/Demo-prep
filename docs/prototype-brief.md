# Prototype brief: Certification Expiry Reminders (Stage 4)

Source: `docs/prd/02-prd.md`, `docs/decisions.md`, urgency tokens in `web/src/styles.css`.
Note: the Guide refers to a lean PRD and a wireframe brief that are not in this repo. This brief is derived from the full PRD. Treat the screen and email list below as a proposal for review.

## Prompt to give the UX tool

> Read `docs/prd/02-prd.md`, `docs/decisions.md` and `web/src/styles.css`. Build a throwaway clickable prototype of the whole feature: the 4 screens and 2 emails below. Use the urgency colours from the CSS variables. Use the seed data in `docs/decisions.md` for every example. Do not add anything out of scope (PRD Section 2, Out of Scope). Where the brief and the PRD disagree, or the PRD is silent, list each conflict instead of choosing.

## Rules for the prototype
- Throwaway: no backend, no real routing needed. Click-through only. Do not put it under `src/` or `web/src/`; use `docs/prototype/`.
- Urgency colours: critical `#b91c1c` (7 days or fewer, or lapsed), warning `#b45309` (8 to 30 days), neutral `#4b5563` (more than 30 days). Do not use colour alone: show the days-left text too.
- "Today" is 2026-12-08, counted in the org time zone (America/New_York).
- Web only, desktop and mobile widths. Accessible and localisable text (no text in images).
- Each screen shows its feature flag as a small label, so reviewers see which epic it belongs to.

## Screens

### S1. Learner expiry view (dashboard section) — Epic E1, flag `learnerExpiryView`
- Lists certifications expiring in the next 90 days, soonest first.
- Row: certification name, expiry date, days left, urgency indicator, **Renew** button.
- States to draw: populated list, "nothing expiring" empty state, loading, error.
- Example data (Asha): Forklift Operator 5 days (critical), First Aid 25 (warning), Ladder Safety 40 (neutral, no Renew), OSHA 10 80 (neutral).
- Not shown in the list: Confined Space Entry (lapsed) and Hazmat Awareness (no expiry date), per decision 3.
- Ladder Safety has no renewal course: hide Renew and show "Contact your training admin to renew." (decision 2).

### S2. Certification detail — Epic E1
- Opens from a row in S1.
- Shows issue date, expiry date, days left, and renewal history (earlier records of the same type, newest first, decision 4). **Renew** button as in S1.
- States: with history (First Aid), without history (Forklift), no renewal course (Ladder Safety).

### S3. Admin reminder settings — Epic E2, flag `adminReminderSettings`
- Visible to Training Admin only (Tom). Other roles see no access.
- Lists the organization's certification types, each with an on/off toggle. Settings apply to the whole organization.
- Show: saved state, saving, error, and a note that turning a type on does not send reminders for intervals already passed.
- States: all off (default), some on.

### S4. Admin email preview — Epic E2 (conflict, see below)
- From S3, the admin previews the reminder email learners will receive (S5 content).
- PRD use case 4 includes this; decision 5 puts the preview out of today's build. Draw it, mark it "not in today's slice".

## Emails

### E-1. Learner reminder email — Epic E3 rules (no sending today)
- Sent at 60, 30 and 7 days before expiry, one certification per email.
- Content: certification name, expiry date, days left, one **Renew** button linking to the renewal course.
- Draw the 60, 30 and 7-day variants (urgency colour by days left).

### E-2. Manager weekly digest — parked (PRD use case 3)
- One email per manager per week. Table: team member, certification, expiry date, status.
- Certifications expiring within 30 days or already lapsed. Lapsed rows first. No email when nothing to report.
- Example: Maria's team (Asha, Carl is deactivated, Ben has nothing).
- Draw for completeness; digest is parked in today's slice (`docs/decisions.md`).

## Known conflicts to log in the Go Forward notes (`04-go-forward.md`)
1. Email preview (S4): in the PRD, out of today's slice (decision 5).
2. Digest (E-2) and sending are parked, but the Guide says 2 emails.
3. Reminder emails are E3 "rules only, no sending". The prototype shows the email, but today's build does not send it.
4. Lean PRD and wireframe brief are missing from the repo, so the screen list is inferred.
5. PRD open questions that change the screens: learners with no manager (Dev) in the digest, deactivated learners (Carl) still getting reminders, combining same-day reminders into one email, indirect reports in the digest.
6. Time zone basis for "days left" is decision 1 (PROPOSED), so the day counts in the prototype depend on it.

## Exit check
Everyone can click through S1 to S4 and see both emails. Every conflict above is either resolved or written down.
