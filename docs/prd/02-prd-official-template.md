**Jira Link:** N/A (no Jira initiative; local placeholder key ACME-CERT-EXPIRY)

**Document Owner:** PM

**Last Updated:** 2026-12-09

**Kanban Status:** Draft

> **Scope note 2026-12-11:** Only E1 (learner expiry view) and E2 (admin reminder settings) are built in the dry run. E3, the dashboard reminder marker (US-2, AC-2.x, decisions 24 and 25), is **out of scope**. Its text stays in this PRD for reference and must not be built or tested.

> **Scope change 2026-12-09 (dashboard only):** Email and SMS are out of scope. Reminders show on the learner dashboard only; the expiry view is the notification. The manager weekly digest is dropped. This document was rewritten from the version in the Vaibhav branch, which still described email reminders and the manager digest. Items that were removed keep their numbers (marked "Removed") so references stay valid.

---

## ⭐ Critical PM Input Sections

---

## Executive Summary

Acme Learn stores certification expiry dates but does nothing with them. Learners find out about a lapse when they are turned away from a job or shift, managers find compliance gaps during audits, and training admins build expiry spreadsheets by hand (about 4 hours a month).

Certification Expiry Reminders turns stored expiry dates into action, on the learner dashboard:

- Learners see what is about to expire, and a reminder marker on the dashboard at 60, 30 and 7 days before expiry.
- Training admins choose which certification types show reminders.

Desired outcome: fewer certifications lapse without renewal.

There is no email, SMS or push, and no manager digest in this milestone.

> Source: Milestone Document "Certification Expiry Reminders" (Kunal Gawatre, 2026-12-08, Draft). The milestone is a test fixture for the agentic initiative planning dry run. No Clarity milestone, Jira initiative or client commitment exists behind it. Unresolved items are marked **TBD**.

## Problem

Expiry data exists but is passive. Nobody is told in time to act.

- Learners learn about a lapse only when they are turned away from a job or shift.
- Managers discover compliance gaps during audits. A manager view is not part of this milestone (deferred).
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
- **P-2: Manager:** Needs visibility of their team's certification status. **Not served in this milestone** (the weekly digest was dropped); deferred.
- **P-3: Training Admin:** Controls which certification types show reminders. Success: learners only see reminders for certifications the organization requires, and expiry spreadsheets are no longer needed.

## User Stories (US-#)

- **US-1:** As a Learner (P-1), I want to see which of my certifications expire in the next 90 days, soonest first, with days left and an urgency indicator, so that I can renew them in time.
- **US-2:** As a Learner (P-1), I want to see a reminder marker on my dashboard at 60, 30 and 7 days before a certification expires, with one **Renew** action, so that it does not lapse unnoticed.
- **US-3:** Removed (manager weekly digest, dropped 2026-12-09).
- **US-4:** As a Training Admin (P-3), I want to turn reminders on or off for each certification type, so that learners only see reminders for certifications the organization requires.

---

## Proposed Solution

### In scope

> Delivered as a phased rollout behind feature flags. Detailed requirements are in Key Requirements.

- **Learner expiry view:** Dashboard view listing certifications expiring within a fixed 90-day window, soonest first, with days left, urgency indicator and **Renew** link. Detail view with issue date, expiry date and renewal history. "Nothing expiring" empty state.
- **Learner reminders (dashboard only):** A row in the expiry view carries a reminder marker once the certification reaches 60, 30 or 7 days before expiry, for types with reminders on. Each reminder covers one certification and has one **Renew** action. There is no email, SMS, push or separate notification list.
- **Admin reminder settings:** Per-certification-type on/off toggle, organization-wide. No email preview.
- **Reminder behaviour rules:**
  - Fixed 60/30/7-day intervals for every certification type.
  - Forward-only: no reminders for intervals already passed or certifications already lapsed at launch or when a type is turned on.
  - Existing learner and training admin roles. Learners see only their own certifications; only training admins change settings.
  - The system flags suspect expiry dates and does not change them (a certification with no expiry date, or an expiry date that is in the past at import or more than 10 years out; see Decisions).
  - All new UI text meets the product's accessibility bar and goes through localisation.

### Not in scope

**Explicitly excluded:**

- Email, SMS and push notifications. Reminders show on the dashboard only (decision 2026-12-09). SMS and push also need vendor and consent work.
- Manager weekly digest (it was an email).
- Automatic enrollment in the renewal course (could enroll people who changed role; needs legal review).
- Custom reminder schedules per learner.
- Manager or admin alerts for each single expiry.
- HR system integration for org charts.
- Backfilling or correcting historical expiry dates (customer task).
- Native mobile app work (web only, desktop and mobile browsers).
- A new role or role administration.

**Future consideration (deferred):**

- Manager view of team certification status (the dropped digest, or a dashboard).
- Email reminders.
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

- **M-2: Renewals started before expiry:** Renewals started before expiry as a share of learners shown a reminder → target at least 30% (working target; confirm against the Alpha baseline), quarterly from Beta
    - Measurement: Certification records and FullStory
- **M-3: Customer adoption:** Customers with reminders on for at least one certification type → target 10 of 14 requesting accounts one quarter after Beta (working target), monthly from Beta
    - Measurement: Admin settings data
- **M-4: Reminder click-through:** Click-through from the dashboard reminder to the renewal course → target at least 10% (working target), monthly from Alpha
    - Measurement: FullStory
- **M-5: Admin time on expiry reports:** Admin time spent on expiry reports → target under 30 minutes a month (from about 4 hours); baseline in Alpha, measured again 1 quarter after GA
    - Measurement: Survey of the 14 requesting accounts

#### Performance / Technical metrics

- Removed: the email spam-rate and unsubscribe-rate guardrails and the digest open rate (no email in this milestone).

---

## Assumptions (A-#) and Dependencies (D-#)

Owners are working positions by team (see Decisions, item 17); named people are assigned before Stage 3.

- **D-1** Removed (notification service; no email or notification delivery in this milestone).
- **D-2** Removed (transactional email template).
- **D-3** Learner and training admin roles. Impact: Medium. Status: Active. No new role administration.
- **D-4** Shared design system (urgency colours), used by the dashboard view and admin settings. Impact: Low. Status: Active.
- **D-5** Localisation pipeline for all new text. Impact: Low. Status: Active.
- **D-6** FullStory product analytics, instrumented before Alpha. Impact: Medium. Status: Active.
- **D-7** Removed (Legal decision on learner opt-out; applied to email).
- **D-8** Product Marketing confirmation of packaging (base compliance package) before GA. Impact: Low. Status: Open, confirmed before GA.
- **D-9** Two pilot customers (of the 14 requesting accounts) for Alpha. Owner: PM. Impact: Medium. Status: Open, to be named before Alpha.
- **D-10** PM-written UAT Alpha test plan, before Alpha.
- **A-1** Every certification record has an expiry date, except the suspect records the system leaves out of the learner view. Impact if wrong: High.
- **A-2** Every certification type links to a renewal course. Fallback: hide **Renew** and show "Contact your training admin to renew."
- **A-3** Removed (one manager per learner; it only mattered for the digest).
- **A-4** Expiry data quality belongs to the customer; Acme Learn flags suspect dates and does not correct them.
- **A-5** Planned packaging: included in the base compliance package, not sold as an upgrade (Product Marketing to confirm).
- **A-6** Web only (desktop and mobile browsers). Settings and reminders are per organization, with no sub-organization settings. Admins can keep exporting expiry reports as they do today.
- **A-7** Sandbox stack is ASP.NET Core 10, EF Core with SQLite and React 18 + Vite; the real product stack is confirmed in Solution Design (no architecture repo for Acme Learn).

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

**Functional requirement (FR-2) — Learner reminders on the dashboard:** The expiry view marks a certification when it reaches 60, 30 or 7 days before expiry, for certification types with reminders turned on. Each reminder covers one certification: name, expiry date, days left and one **Renew** action.

**Acceptance criteria**

- **Acceptance criteria (AC-2.1):** A reminder marker shows at 60, 30 and 7 days before expiry. The marker shows the tightest interval already reached: "60-day" for 31 to 60 days left, "30-day" for 8 to 30, "7-day" for 7 or fewer (decision 25). No marker shows above 60 days, for a type with reminders off, or for an interval that had already passed at launch.
- **Acceptance criteria (AC-2.2):** The reminder's Renew action opens the correct renewal course.
- **Acceptance criteria (AC-2.3):** Reminder state is correct for every customer, including organizations with 50,000+ learners. How it is worked out is for Solution Design.
- **Acceptance criteria (AC-2.4):** No email, SMS or push is sent. A marker cannot be dismissed. It disappears when the certification is renewed or lapses (decision 24).

**Functional requirement (FR-3):** Removed (manager weekly digest, dropped 2026-12-09).

**Functional requirement (FR-4) — Admin reminder settings:** A training admin opens reminder settings, sees every certification type in the organization with an on/off toggle, and turns reminders on or off per type. Settings apply to the whole organization.

**Acceptance criteria**

- **Acceptance criteria (AC-4.1):** Every certification type in the organization is listed with an on/off control; only training admins can change it.
- **Acceptance criteria (AC-4.2):** Turning a type off stops new reminders for it. Turning a type on starts reminders for upcoming expiries and does not show reminders for intervals already passed.
- **Acceptance criteria (AC-4.3):** Removed (email preview).

**Edge cases (as decided in the Decisions section):**

- Certification renewed after a reminder showed: the old reminder disappears and the new expiry date drives future reminders (decided: yes).
- Deactivated learner: cannot sign in, so sees no reminders. A role change does not affect reminders.
- Certification type with no linked renewal course: hide **Renew** and show "Contact your training admin to renew.".
- Expiry date in the past at launch: the certification is lapsed, is not in the expiry view, and no reminder shows.
- Expiry within 7 days at launch or when a type is turned on: earlier intervals are skipped; no catch-up reminder.
- Reminder type turned off between intervals: the marker stops showing for that type.
- Several certifications reaching an interval the same day: each shows its own reminder marker; no combining is needed.

### Nonfunctional requirements (NFR)

- **Performance:** Handles organizations with 50,000+ learners. The dashboard view stays responsive for a learner with many certifications.
- **Security and privacy:** Existing roles only. Learners see only their own certifications, and only training admins change settings. Every setting is scoped per organization.
- **Accessibility:** All new UI text meets the product's standard accessibility bar, and urgency is never shown by colour alone. Localisation applies to all new text.
- **Supportability:** Released behind feature flags, removed 30 days after full rollout. Support trained and help articles published before Beta.

---

## UX/UI

> Mocks: a throwaway clickable prototype is in `docs/prototype/index.html` (brief in `docs/prototype-brief.md`).

Surfaces: learner dashboard expiry view with reminder markers, certification detail view, and admin reminder settings page. Urgency colours come from the shared design system.

---

## Decisions (answers to the former open questions)

Answered in the PM, PO and TO roles for this dry run. Items 1, 11, 12, 14 and 22 match `docs/decisions.md` items 1 to 4. Item 23 matches `docs/decisions.md` item 5 (email preview removed). Items that need real data or an external party are working positions with a validation step. Item numbers are kept from the earlier version; removed items are marked.

| # | Question | Decision | Role | Rationale / validation |
|---|---|---|---|---|
| 1 | Are 60/30/7-day intervals right for every type? | Yes, fixed 60/30/7 for all types in this milestone. | PM | Simplest to ship. Alpha checks whether short-lived types need others; custom schedules stay out of scope. |
| 2 | Alert managers or admins the moment a certification lapses? | No. There are no manager features in this milestone. Immediate alerts stay deferred. | PM | Revisit for safety-critical roles if Alpha customers ask. |
| 3 | Can learners opt out of reminder emails? | Removed. There is no email. | PM | Dashboard reminders have no opt-out. |
| 4 | Should deactivated or role-changed learners still see reminders? | Deactivated: no reminders (they cannot sign in). Role change: no effect on reminders. | PO | A deactivated user cannot act on a reminder. Role does not change certification ownership. |
| 5 | Is the fixed 90-day dashboard window right? | Yes, fixed at 90 days. No customer setting. | PO | Covers the 60-day first reminder with margin. Revisit in Alpha. |
| 6 | Is peak reminder volume within ~200,000 emails a day? | Removed. There is no email. | TO | - |
| 7 | What happens to a learner with no manager? | Removed. Manager data is not used. | PO | - |
| 8 | Do managers' managers get indirect reports? | Removed (digest dropped). | PO | - |
| 9 | Do Customer Success or support need send status? | Removed. Nothing is sent. | PM | - |
| 10 | Should a renewal stop reminders for the old expiry date? | Yes. The new expiry date drives future reminders. | PM | Otherwise learners are reminded about something already renewed. |
| 11 | What defines a "suspect" expiry date? | Missing, already past at import, or more than 10 years out. The system flags, never changes. In today's slice, missing dates are left out of the learner view and no flag is shown. | PO | Customer owns data quality. Matches decisions.md item 3. |
| 12 | Time zone basis for "days left" and reminders? | "Days left" and the reminder band count in the organization's time zone; a certification is valid through the end of its expiry day. | PM / TO | Matches decisions.md item 1. Uses `OrgClock.Today` with `Organization.TimeZoneId`. No send time applies. |
| 13 | Combine same-day reminders into one email? | Removed. There is no email. Each certification shows its own marker. | PM / UX | - |
| 14 | Fallback when a type has no linked renewal course? | Hide **Renew** and show "Contact your training admin to renew." | PO | Matches decisions.md item 2. |
| 15 | Catch-up reminder when already inside 7 days at launch or when a type is turned on? | No. Intervals already passed are skipped; later ones still show. | PM | Keeps the forward-only rule simple. |
| 16 | Retry and catch-up when the notification service fails or lags? | Removed. There is no notification service. | TO | - |
| 17 | Who owns the dependencies? | Working owners by team: roles (identity team), design system, localisation, FullStory (analytics). Certification records (platform data team). PM owns Product Marketing and pilot customers. | TO / PM | Team names are working positions; assign named people before Stage 3. |
| 18 | Targets for metrics without one? | Working targets, confirmed after Alpha baselines: M-2 at least 30%; M-3 10 of 14 requesting accounts one quarter after Beta; M-4 at least 10%. | PM | Placeholders, to be checked against real Alpha baselines. |
| 19 | Packaging? | Included in the base compliance package, not an upgrade. Product Marketing confirms before GA. | PM | Keeps adoption simple. |
| 20 | Target PI, sector, Jira key? | Target PI: the one before the Q2 renewal cycle. Sector: Commercial. Jira key: created when the initiative is registered. | PM | The milestone is a test fixture, so no real key exists. |
| 21 | Tech stack and architecture context? | Sandbox: ASP.NET Core 10 minimal API, EF Core with SQLite, React 18 + Vite + TypeScript. The real product stack is confirmed by the TO in Solution Design. | TO | See the repo CLAUDE.md. |
| 22 | Where does renewal history come from? | Earlier certification records of the same type for the same learner, newest first. | PO | Matches decisions.md item 4. |
| 23 | Email preview in admin settings? | Removed. Email is out of scope; reminders show on the dashboard only. | PO | Matches decisions.md item 5 (DECIDED 2026-12-09). |
| 24 | Dismissing a dashboard reminder? | No. The marker disappears when the certification is renewed or lapses. | PM / UX | Smallest design, no extra storage. Revisit in Alpha. DECIDED 2026-12-09. |
| 25 | Which marker shows between intervals? | The tightest interval already reached: 60-day for 31 to 60 days left, 30-day for 8 to 30, 7-day for 7 or fewer. | PM | Matches the prototype and the forward-only rule. DECIDED 2026-12-09. |
