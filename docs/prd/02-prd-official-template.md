**Jira Link:** N/A (no Jira initiative; local placeholder key ACME-CERT-EXPIRY)

**Document Owner:** PM

**Last Updated:** 2026-12-09

**Kanban Status:** Draft

---

## ⭐ Critical PM Input Sections

---

## Executive Summary

Acme Learn stores certification expiry dates but does nothing with them. Learners find out about a lapse when they are turned away from a job or shift, managers find compliance gaps during audits, and training admins build expiry spreadsheets by hand (about 4 hours a month).

Certification Expiry Reminders turns stored expiry dates into action:

- Learners see what is about to expire and are reminded at 60, 30 and 7 days before expiry.
- Managers get one weekly digest of their team's expiring and lapsed certifications.
- Training admins choose which certification types send reminders.

Desired outcome: fewer certifications lapse without renewal.

> Source: Milestone Document "Certification Expiry Reminders" (Kunal Gawatre, 2026-12-08, Draft). The milestone is a test fixture for the agentic initiative planning dry run. No Clarity milestone, Jira initiative or client commitment exists behind it. Unresolved items are marked **TBD**.

## Problem

Expiry data exists but is passive. Nobody is told in time to act.

- Learners learn about a lapse only when they are turned away from a job or shift.
- Managers discover compliance gaps during audits and have no report of their own to build from.
- Training admins track expiries in hand-built spreadsheets (about 4 hours a month today).
- Customers carry compliance risk when a certification lapses unnoticed.

## Evidence

- **Quant:** About 4 hours a month of admin time spent on expiry spreadsheets. Churn risk, expected ACV and target markets are not provided. Sector: Commercial (working assumption).
- **Qual:** No quotes or anecdotes recorded yet.
- **Customers affected:** 14 requesting accounts; the largest have 50,000+ learners. 2 of the 14 are planned as pilot customers.
- **Client committed:** No. There is no client commitment behind this milestone.

---

## Personas (P-#)

- **P-1: Learner:** Needs to know which of their certifications expire soon and renew them in time. Success: renews before expiry and is never turned away from a job or shift.
- **P-2: Manager:** Needs visibility of their team's certification status so they can follow up before an audit. Success: no compliance surprises, and no report to build by hand.
- **P-3: Training Admin:** Controls which certification types send reminders. Success: learners hear only about certifications the organization requires, and expiry spreadsheets are no longer needed.

## User Stories (US-#)

- **US-1:** As a Learner (P-1), I want to see which of my certifications expire in the next 90 days, soonest first, with days left and an urgency indicator, so that I can renew them in time.
- **US-2:** As a Learner (P-1), I want to be reminded by email and in-app notification at 60, 30 and 7 days before a certification expires, with one **Renew** action, so that it does not lapse unnoticed.
- **US-3:** As a Manager (P-2), I want one weekly digest of my team's certifications that are expiring within 30 days or already lapsed, so that I can follow up before an audit.
- **US-4:** As a Training Admin (P-3), I want to turn reminders on or off for each certification type and preview the learner email, so that learners only hear about certifications the organization requires.

---

## Proposed Solution

### In scope

> Delivered as a phased rollout behind feature flags . Detailed requirements are in Key Requirements.

- **Learner expiry view:** Dashboard view listing certifications expiring within a fixed 90-day window, soonest first, with days left, urgency indicator and **Renew** link. Detail view with issue date, expiry date and renewal history. "Nothing expiring" empty state.
- **Learner reminders:** Daily job sends email and in-app notifications at 60, 30 and 7 days before expiry for types with reminders on. Each reminder covers one certification and has one **Renew** button.
- **Manager weekly digest:** One email per manager with something to report: team members with certifications expiring within 30 days or already lapsed. Lapsed rows first. No email when there is nothing to report.
- **Admin reminder settings:** Per-certification-type on/off toggle, organization-wide, with a preview of the learner email.
- **Reminder behaviour rules:**
  - Fixed 60/30/7-day intervals for every certification type.
  - Forward-only: no reminders for intervals already passed or certifications already lapsed at launch or when a type is turned on.
  - Existing learner, manager and training admin roles. Learners see only their own certifications; managers see only their own team; only training admins change settings.
  - The system flags suspect expiry dates and does not change them (a certification with no expiry date, or an expiry date that is in the past at import or more than 10 years out; the flag is shown to training admins, see Decisions).
  - All new UI and email text meets the product's accessibility bar and goes through localisation.

### Not in scope

**Explicitly excluded:**

- SMS and push notifications (need vendor and consent work).
- Automatic enrollment in the renewal course (could enroll people who changed role; needs legal review).
- Custom reminder schedules per learner.
- Manager or admin alerts for each single expiry (the weekly digest covers managers; per-event alerts risk email fatigue).
- HR system integration for org charts (existing manager data is used).
- Backfilling or correcting historical expiry dates (customer task).
- Native mobile app work (web only, desktop and mobile browsers).
- A new role or role administration.

**Future consideration (deferred):**

- Compliance analytics and trend reporting (separate milestone; needs a few months of reminder and renewal data first).
- Automatic re-enrollment.
- Per-learner reminder control, only if customers ask for it.
- Immediate lapse alerts for safety-critical roles (open question).

---

## Success Metrics (M-#)

> Most baselines have not been measured yet; capturing them is an Alpha entry criterion. Targets marked "working target" are confirmed during PRD readiness, after Alpha baselines are captured.

#### Primary outcome metric

- **M-1: Certifications lapsing without renewal:** Certifications lapsing without renewal, per customer per month → target 40% lower than baseline, within two quarters of GA
    - Measurement: Certification records

#### Adoption / usage metrics

- **M-2: Renewals started before expiry:** Renewals started before expiry as a share of learners reminded → target at least 30% (working target; confirm against the Alpha baseline), quarterly from Beta
    - Measurement: Certification records joined to reminder sends
- **M-3: Customer adoption:** Customers with reminders on for at least one certification type → target 10 of 14 requesting accounts one quarter after Beta (working target), monthly from Beta
    - Measurement: Admin settings data
- **M-4: Reminder click-through:** Click-through from reminder (email and in-app) to renewal course → target at least 10% (working target), monthly from Alpha
    - Measurement: FullStory and email tracking
- **M-5: Digest opens:** Managers opening the weekly digest → target at least 50% open rate (working target), monthly from Alpha
    - Measurement: Email open tracking
- **M-6: Admin time on expiry reports:** Admin time spent on expiry reports → target under 30 minutes a month (from about 4 hours); baseline in Alpha, measured again 1 quarter after GA
    - Measurement: Survey of the 14 requesting accounts

#### Performance / Technical metrics

- **M-7: Spam rate (guardrail):** Reminder emails marked as spam → target under 0.5%, every phase; Alpha exit gate
    - Measurement: Email provider complaint reports
- **M-8: Unsubscribe rate (guardrail):** Unsubscribe rate from reminder emails → target under 0.2% (working target), every phase
    - Measurement: Email provider reports

---

## Assumptions (A-#) and Dependencies (D-#)

Owners are working positions by team (see Decisions, item 17); named people are assigned before Stage 3.

- **D-1** Notification service (email and in-app) sends all reminders and digests. Impact: High. Status: Active, capacity unproven. Peak capacity of about 200,000 emails a day must be checked against reminder volume; a spike may be needed.
- **D-2** Transactional email template, reused for reminder and digest emails. Impact: Medium. Status: Active. No new vendor.
- **D-3** Learner, manager and training admin roles. Impact: Medium. Status: Active. No new role administration.
- **D-4** Shared design system (urgency colours), used by the dashboard view, admin settings and emails. Impact: Low. Status: Active.
- **D-5** Localisation pipeline for all new text. Impact: Low. Status: Active.
- **D-6** FullStory product analytics, instrumented before Alpha. Impact: Medium. Status: Active.
- **D-7** Legal decision on learner opt-out versus customer compliance obligations. Impact: Medium. Status: Open, Legal confirms before Beta.
- **D-8** Product Marketing confirmation of packaging (base compliance package) before GA. Impact: Low. Status: Open, confirmed before GA.
- **D-9** Two pilot customers (of the 14 requesting accounts) for Alpha. Owner: PM. Impact: Medium. Status: Open, to be named before Alpha.
- **D-10** PM-written UAT Alpha test plan, before Alpha.
- **A-1** Every certification record has an expiry date. Impact if wrong: High.
- **A-2** Every certification type links to a renewal course. Fallback: hide **Renew** and show "Contact your training admin to renew."
- **A-3** Each learner has exactly one manager in Acme Learn. Impact if wrong: High.
- **A-4** Expiry data quality belongs to the customer; Acme Learn flags suspect dates and does not correct them.
- **A-5** Planned packaging: included in the base compliance package, not sold as an upgrade (Product Marketing to confirm).
- **A-6** Web only (desktop and mobile browsers). Reminders and digests run per organization, with no sub-organization settings. Admins can keep exporting expiry reports as they do today.
- **A-7** Sandbox stack is ASP.NET Core 8, EF Core with SQLite and React 18 + Vite; the real product stack is confirmed in Solution Design (no architecture repo for Acme Learn).

---

## 📋 Optional Start by PM, Complete in Readiness

---

## Key Requirements

### Functional requirements (FR-#)

**Functional requirement (FR-1) — Learner expiry view:** The learner dashboard lists the learner's certifications expiring within 90 days, soonest first, with days left and an urgency indicator, and a **Renew** action. A detail view shows issue date, expiry date and renewal history.

**Acceptance criteria**

- **Acceptance criteria (AC-1.1):** All of the learner's certifications expiring within 90 days are listed, soonest first, each with days left and an urgency indicator in the design-system urgency colours.
- **Acceptance criteria (AC-1.2):** **Renew** opens the correct renewal course in one step.
- **Acceptance criteria (AC-1.3):** A learner with nothing expiring sees a clear "nothing expiring" state. The detail view shows issue date, expiry date and renewal history.

**Functional requirement (FR-2) — Learner reminders:** A daily job sends a reminder by email and in-app notification at 60, 30 and 7 days before expiry for certification types with reminders turned on. Each reminder covers one certification: name, expiry date, days left and one **Renew** button.

**Acceptance criteria**

- **Acceptance criteria (AC-2.1):** A reminder goes out at 60, 30 and 7 days before expiry through both email and in-app. No reminder goes out for a type with reminders off, and none for an interval that had already passed at launch.
- **Acceptance criteria (AC-2.2):** The reminder link opens the correct renewal course.
- **Acceptance criteria (AC-2.3):** The job runs every day for every customer, including organizations with 50,000+ learners.

**Functional requirement (FR-3) — Manager weekly digest:** Once a week each manager with something to report receives one email digest listing their team members' certifications that expire within 30 days or have lapsed (team member, certification, expiry date, status).

**Acceptance criteria**

- **Acceptance criteria (AC-3.1):** Each manager with something to report receives exactly one digest per week, listing only that manager's own team.
- **Acceptance criteria (AC-3.2):** Lapsed rows appear before expiring rows.
- **Acceptance criteria (AC-3.3):** No digest is sent when there is nothing to report. Digests cover direct reports only.

**Functional requirement (FR-4) — Admin reminder settings:** A training admin opens reminder settings, sees every certification type in the organization with an on/off toggle, previews the learner reminder email, and turns reminders on or off per type. Settings apply to the whole organization.

**Acceptance criteria**

- **Acceptance criteria (AC-4.1):** Every certification type in the organization is listed with an on/off control; only training admins can change it.
- **Acceptance criteria (AC-4.2):** Turning a type off stops new reminders for it. Turning a type on starts reminders for upcoming expiries and does not send reminders for intervals already passed.
- **Acceptance criteria (AC-4.3):** The preview matches the email learners receive.

**Edge cases (as decided in the Decisions section):**

- Certification renewed after a reminder was scheduled: remaining reminders for the old expiry stop and the new date drives future reminders (decided: yes).
- Learner with no manager on record: cannot appear in any digest; it is left out of digests and shown to training admins as a data-quality flag.
- Deactivated learner or learner who changed role: deactivated learners get no reminders; a role change does not affect reminders.
- Certification type with no linked renewal course: hide **Renew** and show "Contact your training admin to renew.".
- Expiry date in the past at launch: shows as lapsed in the manager digest; the learner gets no reminder.
- Expiry within 7 days at launch or when a type is turned on: earlier intervals are skipped; no catch-up reminder is sent.
- Reminder type turned off between intervals: unsent reminders stop; in-app notifications already sent stay.
- Several certifications reaching an interval the same day: one email each in this milestone (combining is deferred).
- Notification service failure or backlog: the job retries failed sends and catches up missed days (details in Solution Design).

### Nonfunctional requirements (NFR)

- **Availability:** The daily reminder job runs every day for every customer; failed sends are retried and missed days are caught up on the next run (details in Solution Design).
- **Performance:** Handles organizations with 50,000+ learners. Reminder volume must fit within the notification service's peak capacity of about 200,000 emails a day, shared with the rest of the platform (to be verified; a spike may be needed).
- **Security and privacy:** Existing roles only. Learners see only their own certifications, managers only their own team in the digest, and only training admins change settings. Every setting and send is scoped per organization. Learners cannot opt out of reminder emails in this milestone (see Decisions).
- **Accessibility:** All new UI and email text meets the product's standard accessibility bar. Localisation applies to all new text.
- **Supportability:** Released behind feature flags, removed 30 days after full rollout. Support trained and help articles published before Beta. Customer Success and support get read-only send status.

---

## UX/UI

> Mocks: none yet. The Stage 2 prototype (clickable mock) will be linked here.

Surfaces: learner dashboard expiry view and detail view, admin reminder settings page with email preview, reminder email, and manager weekly digest email. Urgency colours come from the shared design system.

---

## Decisions (answers to the former open questions)

Answered in the PM, PO and TO roles for this dry run. All are **PROPOSED** until the real team confirms them; items 1, 11, 12, 14, 22 and 23 match `docs/decisions.md`. Items that need real data or an external party are working positions with a validation step.

| # | Question | Decision | Role | Rationale / validation |
|---|---|---|---|---|
| 1 | Are 60/30/7-day intervals right for every type? | Yes, fixed 60/30/7 for all types in this milestone. | PM | Simplest to ship. Alpha checks whether short-lived types need others; custom schedules stay out of scope. |
| 2 | Alert managers or admins the moment a certification lapses? | No. The weekly digest lists lapsed rows first. Immediate alerts stay deferred. | PM | Per-event alerts risk email fatigue. Revisit for safety-critical roles if Alpha customers ask. |
| 3 | Can learners opt out of reminder emails? | No opt-out in this milestone. Legal confirms before Beta. | PM | Customers have compliance obligations. Watch complaints through the guardrails (M-7, M-8). |
| 4 | Should deactivated or role-changed learners still get reminders? | Deactivated: no reminders. Role change: no effect on reminders. | PO | A deactivated user cannot act on a reminder. Role does not change certification ownership. |
| 5 | Is the fixed 90-day dashboard window right? | Yes, fixed at 90 days. No customer setting. | PO | Covers the 60-day first reminder with margin. Revisit in Alpha. |
| 6 | Is peak reminder volume within ~200,000 emails a day? | Unproven. Estimate volume per customer in Solution Design, spread sends across the day, and ask the notification team for headroom before Alpha. | TO | Largest customers have 50,000+ learners and each certification can trigger three reminders. |
| 7 | What happens to a learner with no manager? | The certification is left out of digests; training admins see a data-quality flag. The learner still gets reminders. | PO | Avoids guessing a recipient. |
| 8 | Do managers' managers get indirect reports? | No. Direct reports only. | PO | Matches the one-manager-per-learner assumption. Revisit if customers ask. |
| 9 | Do Customer Success or support need send status? | Yes, read-only send status per organization. | PM | Needed for "did the learner get the email?" tickets. Outside today's build slice. |
| 10 | Should a renewal stop reminders for the old expiry date? | Yes. The new expiry date drives future reminders. | PM | Otherwise learners are reminded about something already renewed. |
| 11 | What defines a "suspect" expiry date? | Missing, already past at import, or more than 10 years out. The system flags, never changes. Training admins see the flag. In today's slice, missing dates are left out of the learner view and no flag is shown. | PO | Customer owns data quality. Matches decisions.md item 3. |
| 12 | Send day and time, and time zone basis? | Reminders at 09:00 and the digest on Monday at 08:00, both in the organization's time zone. "Days left" counts in that time zone; a certification is valid through the end of its expiry day. | PM / TO | Matches decisions.md item 1. Uses `OrgClock.Today` with `Organization.TimeZoneId`. |
| 13 | Combine same-day reminders into one email? | No. One certification per email this milestone; combining is deferred. | PM / UX | Current UX pattern. Revisit if complaint rates are high. |
| 14 | Fallback when a type has no linked renewal course? | Hide **Renew** and show "Contact your training admin to renew." | PO | Matches decisions.md item 2. |
| 15 | Catch-up reminder when already inside 7 days at launch or when a type is turned on? | No. Intervals already passed are skipped; later ones still send. | PM | Keeps the forward-only rule simple and avoids a burst at launch. |
| 16 | Retry and catch-up when the notification service fails or lags? | Retry with backoff for up to 24 hours. A missed daily run is caught up on the next run, only for intervals not yet passed. A failed digest is retried the same day, then skipped for that week. | TO | Avoids both missed and duplicate sends. Final design in Solution Design. |
| 17 | Who owns the dependencies? | Working owners by team: notification service (notification team), email template (email/design owner), certification records and manager data (platform data team), roles (identity team), design system, localisation, FullStory (analytics). PM owns Legal, Product Marketing and pilot customers. | TO / PM | Team names are working positions; assign named people before Stage 3. |
| 18 | Targets for metrics without one? | Working targets, confirmed after Alpha baselines: M-2 at least 30%; M-3 10 of 14 requesting accounts one quarter after Beta; M-4 at least 10%; M-5 at least 50%; M-8 under 0.2%. | PM | Placeholders, to be checked against real Alpha baselines. |
| 19 | Packaging? | Included in the base compliance package, not an upgrade. Product Marketing confirms before GA. | PM | Keeps adoption simple. |
| 20 | Target PI, sector, Jira key? | Target PI: the one before the Q2 renewal cycle. Sector: Commercial. Jira key: created when the initiative is registered. | PM | The milestone is a test fixture, so no real key exists. |
| 21 | Tech stack and architecture context? | Sandbox: ASP.NET Core 8 minimal API, EF Core with SQLite, React 18 + Vite + TypeScript. The real product stack is confirmed by the TO in Solution Design. | TO | See the repo CLAUDE.md. |
| 22 | Where does renewal history come from? | Earlier certification records of the same type for the same learner, newest first. | PO | Matches decisions.md item 4. |
| 23 | Email preview in admin settings? | Still required (FR-4), but outside today's build slice because it depends on the email template. | PO | Matches decisions.md item 5. |
