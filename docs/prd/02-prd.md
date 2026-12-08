---
version: 1.0
stage_2_complete: pending
stage_3_complete: pending
stage_4_complete: pending
stage_5_complete: pending
initiative_key: ACME-CERT-EXPIRY
product: Acme Learn
target_pi: TBD
sector: Commercial (assumed - TBD)
milestone_source: "Milestone Document - Certification Expiry Reminders.docx (local file, not in Confluence)"
milestone_title: "Milestone Document: Certification Expiry Reminders"
confluence_url: TBD
created_at: 2026-12-08
last_synced: 2026-12-08
---

# PRD: Certification Expiry Reminders

## Milestone Reference

**Source:** Milestone Document: Certification Expiry Reminders (Kunal Gawatre, Dec 8, 2026, Draft)

This PRD sets out the product requirements for turning stored certification expiry dates into action. Learners see what is about to expire and are reminded before it lapses. Managers get one weekly view of their team. Admins choose which certification types send reminders.

> **Note:** The Milestone Document is a test fixture for the agentic initiative planning workflow dry run. There is no Clarity milestone, Jira initiative or client commitment behind it. This PRD was generated before the clarifying questions were answered, at the requester's choice. Unresolved items are marked **TBD** and listed in Section 6.

---

## Product Context

**Product:** Acme Learn (fictional learning platform)
**Tech Stack:** TBD. Product context was skipped, and no architecture repo is configured for this product.
**Key Integrations:** The existing notification service (email and in-app) and the existing transactional email template. Product analytics come from FullStory.
**Constraints:** See Section 3.
**Architecture Repo:** None

*Technical details will be settled in Stage 3 (Solution Design).*

---

## 1. USE CASES

| Business Use Case | Value to User (Why?) | How We Are Solving | High Level Acceptance Criteria |
|-------------------|---------------------|--------------------|---------------------------------|
| A learner sees which of their certifications expire soon so they can renew them in time. | Learners stop finding out about a lapse when they are turned away from a job or shift. The dashboard shows what to do next. | 1. Learner opens their dashboard.<br>2. An expiry view lists certifications expiring in the next 90 days, soonest first, with days left and an urgency indicator.<br>3. Learner selects **Renew** to open the linked renewal course.<br>4. Learner can open a detail view with issue date, expiry date and renewal history. | - All certifications expiring within 90 days are listed, soonest first.<br>- Each row shows the days left and an urgency indicator in the design-system urgency colours.<br>- **Renew** opens the correct renewal course in one step.<br>- A learner with nothing expiring sees a clear "nothing expiring" state.<br>- The detail view shows issue date, expiry date and renewal history. |
| A learner is reminded before a certification expires so it does not lapse unnoticed. | Learners are told in time, through channels they already use, with one obvious action. | 1. A daily job finds certifications reaching 60, 30 or 7 days before expiry, for certification types with reminders turned on.<br>2. The learner receives an email and an in-app notification for each interval.<br>3. Each reminder covers one certification: name, expiry date, days left and one **Renew** button.<br>4. The link opens the linked renewal course. | - A reminder goes out at 60, 30 and 7 days before expiry through both email and in-app.<br>- No reminder goes out for a certification type that has reminders turned off.<br>- The reminder link opens the correct renewal course.<br>- The job runs every day for every customer, including organizations with 50,000+ learners.<br>- No reminder is sent for an interval that had already passed at launch. |
| A manager gets one weekly summary of their team's expiring and lapsed certifications so they can follow up before an audit. | Managers stop learning about compliance gaps during audits, and do not need to build a report themselves. | 1. Once a week, the system collects each manager's team members with certifications expiring within 30 days or already lapsed.<br>2. The manager receives one email digest: a short table with team member, certification, expiry date and status.<br>3. Lapsed rows are listed first.<br>4. Managers with nothing to report receive no email. | - Each manager with something to report receives exactly one digest per week.<br>- The digest lists only that manager's own team.<br>- Lapsed rows appear before expiring rows.<br>- No digest is sent when there is nothing to report.<br>- Coverage of indirect reports: **TBD**. |
| A training admin chooses which certification types send reminders, so learners only hear about certifications the organization requires. | Admins control what goes out to learners and stop building expiry spreadsheets by hand (about 4 hours a month today). | 1. Admin opens the reminder settings.<br>2. The page lists the organization's certification types, each with an on/off toggle.<br>3. Admin previews the reminder email learners will receive.<br>4. Admin turns reminders on or off for each type. | - Every certification type in the organization is listed with an on/off control.<br>- Turning a type off stops new reminders for it.<br>- Turning a type on starts reminders for that type's upcoming expiries. It does not send reminders for intervals that have already passed.<br>- The preview matches the email learners receive.<br>- Settings apply to the whole organization. |

---

## 2. SCOPE CONSIDERATIONS

### Additional Scope Details

- **Reminder schedule:** Fixed intervals of 60, 30 and 7 days before expiry, the same for every certification type at this milestone. Whether short-lived certifications need different intervals is **TBD** (Alpha validation).
- **Channels:** Every reminder goes out by both email and in-app notification. The notification service decides how each is delivered.
- **Dashboard window:** Fixed at 90 days for this milestone. No customer setting unless Alpha shows one is needed.
- **Digest content rule:** The digest includes certifications expiring within 30 days or already lapsed. Lapsed rows come first. No email goes out when there is nothing to report.
- **Digest timing:** The send day and time, and the time zone they are based on, are **TBD**.
- **Reminder time of day and time zone:** How "days before expiry" is calculated across time zones is **TBD**.
- **Forward-only behaviour:** Reminders apply to future expiries only. At launch, or when a type is turned on, no reminders are sent for intervals that have already passed or for certifications that have already lapsed.
- **Admin control scope:** The on/off setting is per certification type and per organization. There are no sub-organization or per-learner settings.
- **Permission model:** Uses the existing learner, manager and training admin roles. Learners see only their own certifications. Managers see only their own team in the digest. Only training admins can change reminder settings.
- **Suspect expiry dates:** The system flags suspect dates and does not change them. What counts as "suspect" (missing, already in the past at import, implausibly far in the future), and who sees the flag, is **TBD**.
- **Learner opt-out:** Whether learners can unsubscribe from reminder emails, given customers' compliance obligations, is **TBD** (needs Legal and customer input).
- **Accessibility and localisation:** All new UI and email text meets the product's standard accessibility bar and goes through localisation.

### Out of Scope

**Explicitly Excluded:**
- SMS and push notifications. They need vendor and consent work.
- Automatic enrollment in the renewal course. It could enroll people who have changed role and needs a legal review.
- Custom reminder schedules per learner.
- Manager or admin alerts for each single expiry. The weekly digest covers managers, and per-event alerts risk email fatigue.
- HR system integration for org charts. The manager data already in Acme Learn is used.
- Backfilling or correcting historical expiry dates. Data cleanup is a customer task.
- Native mobile app work. The web is the surface, on desktop and mobile browsers.
- A new role or role administration.

**Future Consideration (Deferred):**
- Compliance analytics and trend reporting. This is a separate milestone and needs a few months of reminder and renewal data first.
- Automatic re-enrollment.
- Per-learner reminder control, only if customers ask for it.
- Immediate lapse alerts for safety-critical roles (open question; see Section 6).

### Edge Cases

Handling marked **TBD** was not settled before generation.

- **Certification renewed after a reminder was scheduled:** Remaining reminders for the old expiry date should stop, and the new date drives future reminders. Confirm with the team (**TBD**).
- **Learner with no manager on record:** The certification cannot appear in any digest. Whether it goes to an admin or is left out is **TBD**.
- **Deactivated learner or learner who changed role:** Whether they still get reminders is **TBD**.
- **Certification type with no linked renewal course:** The assumption says every type is linked. The fallback for a missing link (hide **Renew**, or show a message) is **TBD**.
- **Expiry date in the past at launch:** The certification shows as lapsed in the manager digest. The learner gets no reminder (forward-only rule).
- **Expiry within 7 days at launch or when a type is turned on:** Earlier intervals are skipped. Whether a single catch-up reminder is sent is **TBD**.
- **Reminder type turned off between intervals:** Reminders not yet sent for that type stop. In-app notifications already sent stay.
- **Learner with several certifications reaching an interval on the same day:** Each reminder covers one certification, so the learner gets several emails. Whether to combine them is **TBD**.
- **Notification service failure or backlog on a given day:** Retry and catch-up behaviour is **TBD** (Solution Design).

---

## 3. DEPENDENCIES & CONSTRAINTS

### Dependencies

| Dependency | Type | Owner | Impact | Status | Notes |
|------------|------|-------|--------|--------|-------|
| Notification service (email and in-app) | Integration | TBD | High | Active - capacity TBD | Sends all reminders and digests. Peak capacity of about 200,000 emails a day must be checked against reminder volume; a spike may be needed. |
| Transactional email template | Integration | TBD | Med | Active | Reused for reminder and digest emails. No new vendor. |
| Certification records (expiry date and linked renewal course) | Data | TBD | High | Assumed | Every record must have an expiry date, and every type must link to a renewal course. |
| Manager relationships | Data | TBD | High | Assumed | Each learner is assumed to have exactly one manager in Acme Learn. |
| Learner, manager and training admin roles | Platform | TBD | Med | Active | No new role administration. |
| Shared design system (urgency colours) | Library | TBD | Low | Active | Used by the dashboard view, admin settings and emails. |
| Localisation pipeline | Process | TBD | Low | Active | All new text goes through localisation. |
| FullStory product analytics | Integration | TBD | Med | Active | Usage and funnel metrics. Must be instrumented before Alpha. |
| Legal | Team | Legal | Med | TBD | Decides on learner opt-out versus customer compliance obligations. |
| Product Marketing | Team | Product Marketing | Low | TBD | Confirms packaging (base compliance package) before GA. |
| Pilot customers (2 of the 14 requesting accounts) | Customer | PM | Med | TBD | Alpha participants. |

### Constraints

**Technical:**
- All email and in-app delivery goes through the existing notification service. No new vendors or channels.
- Peak sending capacity is about 200,000 emails a day, shared with the rest of the platform's email.
- Reminders run every day for every customer. Weekly digests run for every manager with something to report.
- Web only: desktop and mobile browsers.
- Release behind feature flags. Flags are removed 30 days after full rollout.
- Tech stack and architecture are **TBD** (no architecture repo).

**Business:**
- The largest customers have 50,000+ learners.
- Settings, reminders and digests are scoped per organization. There are no sub-organization settings.
- Expiry data quality belongs to the customer. Acme Learn flags suspect dates and does not correct them.
- Planned packaging: included in the base compliance package, not sold as an upgrade (Product Marketing to confirm).
- Admins can keep exporting expiry reports the way they do today. No existing workflow is removed.

**Timeline:**
- Critical date: before the Q2 renewal cycle.
- Target PI: **TBD**.
- A UAT Alpha test plan must be written by the PM before Alpha.

---

## 4. SUCCESS METRICS

Success means fewer certifications lapse, not that reminders go out. Most baselines have not been measured yet; capturing them is an Alpha entry criterion.

| Metric | Target | Measurement Method | Timeline |
|--------|--------|-------------------|----------|
| Certifications lapsing without renewal, per customer per month | 40% lower than baseline | Certification records | Within two quarters of GA |
| Renewals started before expiry, as a share of learners reminded | TBD (baseline in Alpha) | Certification records joined to reminder sends | Quarterly from Beta |
| Customers with reminders on for at least one certification type | TBD | Admin settings data | Monthly from Beta |
| Click-through from reminder (email and in-app) to renewal course | TBD | FullStory and email tracking | Monthly from Alpha |
| Managers opening the weekly digest | TBD | Email open tracking | Monthly from Alpha |
| Admin time spent on expiry reports | Under 30 minutes a month (from about 4 hours) | Survey of the 14 requesting accounts | Baseline in Alpha, again 1 quarter after GA |
| Reminder emails marked as spam (guardrail) | Under 0.5% | Email provider complaint reports | Every phase; Alpha exit gate |
| Unsubscribe rate from reminder emails (guardrail) | TBD | Email provider reports | Every phase |

**Note:** Targets marked TBD are confirmed during PRD readiness, after Alpha baselines are captured.

---

## 5. ROLLOUT APPROACH

### Deployment Strategy

**Approach:** Phased rollout behind feature flags, with a pilot of 2 customers.

**Rationale:** This is a new capability for existing customers, with low GTM effort (release notes, an in-product announcement and help center articles). Phasing lets us confirm that email volume and spam rates are safe on a real reminder cycle before turning it on for every customer. There is no migration. Reminders start for future expiries only, so no learner gets a burst of reminders for certifications that lapsed before launch.

### Phases

**Phase 1 - Internal:** Entry: feature complete against the use cases and test strategy executed. Exit: the internal test org receives reminders and digests end to end, with no blocking defects.

**Phase 2 - UAT / Alpha:** Entry: UAT Alpha test plan written by the PM, 2 pilot customers from the 14 requesting accounts briefed, analytics in place and baselines captured. Exit: a full 60/30/7-day cycle completed for pilot learners, spam rate under 0.5%, and no severity-1 defects open. Note that one full cycle takes at least 60 days.

**Phase 3 - Beta:** Entry: Alpha feedback addressed, help articles published and support trained. Exit: all 14 requesting accounts are on, metrics are trending toward target, and support tickets are in the normal range.

**Phase 4 - GA:** Entry: Beta exit met and packaging confirmed. Available to all customers. Flags are removed 30 days after full rollout.

---

## 6. OPEN QUESTIONS / TO BE DETERMINED

| Question | Owner | Target Date | Notes |
|----------|-------|-------------|-------|
| Are 60/30/7-day intervals right for every type, or do short-lived certifications need different ones? | PM | Alpha | Validate with Alpha candidates. |
| Do some customers need managers or admins alerted the moment a certification lapses? | PM | Before Stage 3 | Out of scope today; may be required for safety-critical roles. |
| Can learners opt out of reminder emails, and does that conflict with customer compliance obligations? | PM + Legal | Before Stage 3 | Needs Legal and two customers. |
| Should deactivated or role-changed learners still get reminders? | PM | Before Stage 2 | |
| Is the fixed 90-day dashboard window right, or should customers configure it? | PM | Alpha | Fixed for this milestone unless Alpha says otherwise. |
| Is peak reminder volume within the notification service's ~200,000 emails a day? | TO / Architect | Stage 3 | A spike may be needed. |
| What happens to a learner with no manager on record? | PM | Before Stage 2 | Clarifying question not answered. |
| Do managers' managers get indirect reports in the digest? | PM | Before Stage 2 | Clarifying question not answered. |
| Do Customer Success or support staff need to see reminder and digest send status? | PM | Before Stage 2 | Clarifying question not answered. |
| Should a renewal stop the reminders still due for the old expiry date? | PM | Before Stage 2 | Proposed: yes. |
| What defines a "suspect" expiry date, and who sees the flag? | PM | Before Stage 2 | |
| Digest send day and time, reminder send time, and time zone basis | PM | Before Stage 2 | |
| Combine same-day reminders for several certifications into one email? | PM / UX | Stage 2 | The UX pattern today is one certification per email. |
| Fallback when a certification type has no linked renewal course | PM | Before Stage 2 | |
| Send a catch-up reminder when a certification is already inside 7 days at launch, or when its type is turned on? | PM | Before Stage 2 | Today the earlier intervals are simply skipped. |
| Retry and catch-up behaviour when the notification service fails or falls behind on a given day | TO / Architect | Stage 3 | Affects both the daily reminders and the weekly digest. |
| Owners for 8 of the 11 dependencies (notification service, email template, certification records, manager data, roles, design system, localisation, FullStory) | PM / TO | Before Stage 3 | See the Dependencies table in Section 3. |
| Targets for 5 of the 8 success metrics (renewals before expiry, customer adoption, reminder click-through, digest opens, unsubscribe rate) | PM | End of Alpha | Set once baselines are captured. See Section 4. |
| Confirm packaging in the base compliance package | Product Marketing | Before GA | |
| Target PI, sector and Jira initiative key | PM | Before Stage 4 | None exists; the milestone is a test fixture. |
| Product architecture context (tech stack, integrations, constraints) | TO | Stage 3 | No architecture repo for Acme Learn. |

---

## Next Steps

**Stage 2: Prototype Generation** - The TO/PO/PM team loads this PRD into the prototype prompt to create a clickable mock. Any changes are logged and the PRD is updated.

**Stage 3: Solution Design** - The TO runs the solution design plugin to create the technical solution design.

**Stage 4: Epic Breakdown** - The PRD, prototype and solution design go into the epic generator to create Jira epics and stories.

**Stage 5: Execution** - Development, QA and release follow the rollout plan.

**Operational details:** Customer communications, training schedules and support runbooks are tracked in the Jira Initiative.

---

## Document Metadata

**Initiative Key:** ACME-CERT-EXPIRY (local placeholder; no Jira initiative)
**Product:** Acme Learn | **Sector:** Commercial (assumed) | **Target PI:** TBD
**Jira:** N/A
**Milestone Source:** Milestone Document: Certification Expiry Reminders (.docx)
**Architecture Repo:** None
**Created:** 2026-12-08 by Claude AI Assistant
**Last Synced:** 2026-12-08
