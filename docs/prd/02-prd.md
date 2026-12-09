---
version: 1.1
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

This PRD sets out the product requirements for turning stored certification expiry dates into action. Learners see what is about to expire, with reminders shown on their dashboard before it lapses. Admins choose which certification types show reminders. There is no email, SMS or push, and no manager digest (scope change 2026-12-09, see Change Log).

> **Note:** The Milestone Document is a test fixture for the agentic initiative planning workflow dry run. There is no Clarity milestone, Jira initiative or client commitment behind it. This PRD was generated before the clarifying questions were answered, at the requester's choice. Unresolved items are marked **TBD** and listed in Section 6.

---

## Product Context

**Product:** Acme Learn (fictional learning platform)
**Tech Stack:** TBD. Product context was skipped, and no architecture repo is configured for this product.
**Key Integrations:** The learner dashboard. No notification service, email or SMS in this milestone. Product analytics come from FullStory.
**Constraints:** See Section 3.
**Architecture Repo:** None

*Technical details will be settled in Stage 3 (Solution Design).*

---

## 1. USE CASES

| Business Use Case | Value to User (Why?) | How We Are Solving | High Level Acceptance Criteria |
|-------------------|---------------------|--------------------|---------------------------------|
| A learner sees which of their certifications expire soon so they can renew them in time. | Learners stop finding out about a lapse when they are turned away from a job or shift. The dashboard shows what to do next. | 1. Learner opens their dashboard.<br>2. An expiry view lists certifications expiring in the next 90 days, soonest first, with days left and an urgency indicator.<br>3. Learner selects **Renew** to open the linked renewal course.<br>4. Learner can open a detail view with issue date, expiry date and renewal history. | - All certifications expiring within 90 days are listed, soonest first.<br>- Each row shows the days left and an urgency indicator in the design-system urgency colours.<br>- **Renew** opens the correct renewal course in one step.<br>- A learner with nothing expiring sees a clear "nothing expiring" state.<br>- The detail view shows issue date, expiry date and renewal history. |
| A learner is reminded on their dashboard before a certification expires so it does not lapse unnoticed. | Learners are told in time, in the place they already look, with one obvious action. | 1. The dashboard expiry view (use case 1) marks a certification when it reaches 60, 30 or 7 days before expiry, for certification types with reminders turned on.<br>2. The marked row shows the reminder interval, days left and the urgency indicator.<br>3. Each reminder covers one certification: name, expiry date, days left and one **Renew** button.<br>4. The button opens the linked renewal course. | - A reminder shows at 60, 30 and 7 days before expiry.<br>- No reminder shows for a certification type that has reminders turned off.<br>- The Renew button opens the correct renewal course.<br>- Reminder state is correct for every customer, including organizations with 50,000+ learners.<br>- No reminder shows for an interval that had already passed at launch.<br>- Whether a learner can dismiss a reminder: **TBD**. |
| **Removed 2026-12-09:** manager weekly digest. | The digest was an email, and email is out of scope. Use case number kept so references to use cases 1, 2 and 4 stay valid. | - | - |
| A training admin chooses which certification types show reminders, so learners only see reminders for certifications the organization requires. | Admins control which reminders learners see and stop building expiry spreadsheets by hand (about 4 hours a month today). | 1. Admin opens the reminder settings.<br>2. The page lists the organization's certification types, each with an on/off toggle.<br>3. Admin turns reminders on or off for each type. | - Every certification type in the organization is listed with an on/off control.<br>- Turning a type off stops new reminders for it.<br>- Turning a type on starts reminders for that type's upcoming expiries. It does not send reminders for intervals that have already passed.<br>- Settings apply to the whole organization. |

---

## 2. SCOPE CONSIDERATIONS

### Additional Scope Details

- **Reminder schedule:** Fixed intervals of 60, 30 and 7 days before expiry, the same for every certification type at this milestone. Whether short-lived certifications need different intervals is **TBD** (Alpha validation).
- **Channels:** Reminders show on the learner dashboard only. No email, SMS or push notification and no separate notification service (decision 2026-12-09).
- **Dashboard window:** Fixed at 90 days for this milestone. No customer setting unless Alpha shows one is needed.
- **Time zone basis:** How "days before expiry" is calculated across time zones is **TBD** (decision 1 in `docs/decisions.md`).
- **Forward-only behaviour:** Reminders apply to future expiries only. At launch, or when a type is turned on, no reminders are sent for intervals that have already passed or for certifications that have already lapsed.
- **Admin control scope:** The on/off setting is per certification type and per organization. There are no sub-organization or per-learner settings.
- **Permission model:** Uses the existing learner, manager and training admin roles. Learners see only their own certifications. Only training admins can change reminder settings.
- **Suspect expiry dates:** The system flags suspect dates and does not change them. What counts as "suspect" (missing, already in the past at import, implausibly far in the future), and who sees the flag, is **TBD**.
- **Accessibility and localisation:** All new UI text meets the product's standard accessibility bar and goes through localisation.

### Out of Scope

**Explicitly Excluded:**
- Email, SMS and push notifications. Reminders show on the dashboard only (decision 2026-12-09). SMS and push also need vendor and consent work.
- Automatic enrollment in the renewal course. It could enroll people who have changed role and needs a legal review.
- Custom reminder schedules per learner.
- Manager or admin alerts for each single expiry.
- HR system integration for org charts. The manager data already in Acme Learn is used.
- Backfilling or correcting historical expiry dates. Data cleanup is a customer task.
- Native mobile app work. The web is the surface, on desktop and mobile browsers.
- A new role or role administration.

**Future Consideration (Deferred):**
- Compliance analytics and trend reporting. This is a separate milestone and needs a few months of reminder and renewal data first.
- Manager weekly digest (was an email).
- Email reminders.
- Automatic re-enrollment.
- Per-learner reminder control, only if customers ask for it.
- Immediate lapse alerts for safety-critical roles (open question; see Section 6).

### Edge Cases

Handling marked **TBD** was not settled before generation.

- **Certification renewed after a reminder was scheduled:** Remaining reminders for the old expiry date should stop, and the new date drives future reminders. Confirm with the team (**TBD**).
- **Deactivated learner or learner who changed role:** Whether they still see reminders is **TBD** (a deactivated learner cannot sign in, so this may not matter).
- **Certification type with no linked renewal course:** The assumption says every type is linked. The fallback for a missing link (hide **Renew**, or show a message) is **TBD**.
- **Expiry date in the past at launch:** The certification is lapsed and is not in the expiry view. The learner gets no reminder (forward-only rule).
- **Expiry within 7 days at launch or when a type is turned on:** Earlier intervals are skipped. Whether a single catch-up reminder is sent is **TBD**.
- **Reminder type turned off between intervals:** The reminder stops showing for that type.
- **Learner with several certifications reaching an interval on the same day:** Each certification shows its own reminder row. No combining is needed.

---

## 3. DEPENDENCIES & CONSTRAINTS

### Dependencies

| Dependency | Type | Owner | Impact | Status | Notes |
|------------|------|-------|--------|--------|-------|
| Certification records (expiry date and linked renewal course) | Data | TBD | High | Assumed | Every record must have an expiry date, and every type must link to a renewal course. |
| Learner, manager and training admin roles | Platform | TBD | Med | Active | No new role administration. |
| Shared design system (urgency colours) | Library | TBD | Low | Active | Used by the dashboard view and admin settings. |
| Localisation pipeline | Process | TBD | Low | Active | All new text goes through localisation. |
| FullStory product analytics | Integration | TBD | Med | Active | Usage and funnel metrics. Must be instrumented before Alpha. |
| Product Marketing | Team | Product Marketing | Low | TBD | Confirms packaging (base compliance package) before GA. |
| Pilot customers (2 of the 14 requesting accounts) | Customer | PM | Med | TBD | Alpha participants. |

### Constraints

**Technical:**
- Reminders show on the learner dashboard only. No email, SMS or push, and no new vendors or channels.
- Reminder state must be correct for every customer, including organizations with 50,000+ learners. How it is worked out is for Solution Design.
- Web only: desktop and mobile browsers.
- Release behind feature flags. Flags are removed 30 days after full rollout.
- Tech stack and architecture are **TBD** (no architecture repo).

**Business:**
- The largest customers have 50,000+ learners.
- Settings and reminders are scoped per organization. There are no sub-organization settings.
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
| Renewals started before expiry, as a share of learners shown a reminder | TBD (baseline in Alpha) | Certification records and FullStory | Quarterly from Beta |
| Customers with reminders on for at least one certification type | TBD | Admin settings data | Monthly from Beta |
| Click-through from dashboard reminder to renewal course | TBD | FullStory | Monthly from Alpha |
| Admin time spent on expiry reports | Under 30 minutes a month (from about 4 hours) | Survey of the 14 requesting accounts | Baseline in Alpha, again 1 quarter after GA |

**Note:** Targets marked TBD are confirmed during PRD readiness, after Alpha baselines are captured.

---

## 5. ROLLOUT APPROACH

### Deployment Strategy

**Approach:** Phased rollout behind feature flags, with a pilot of 2 customers.

**Rationale:** This is a new capability for existing customers, with low GTM effort (release notes, an in-product announcement and help center articles). Phasing lets us confirm that dashboard reminders are correct and useful on a real reminder cycle before turning it on for every customer. There is no migration. Reminders start for future expiries only, so no learner gets a burst of reminders for certifications that lapsed before launch.

### Phases

**Phase 1 - Internal:** Entry: feature complete against the use cases and test strategy executed. Exit: the internal test org sees reminders on the dashboard end to end, with no blocking defects.

**Phase 2 - UAT / Alpha:** Entry: UAT Alpha test plan written by the PM, 2 pilot customers from the 14 requesting accounts briefed, analytics in place and baselines captured. Exit: a full 60/30/7-day cycle completed for pilot learners, and no severity-1 defects open. Note that one full cycle takes at least 60 days.

**Phase 3 - Beta:** Entry: Alpha feedback addressed, help articles published and support trained. Exit: all 14 requesting accounts are on, metrics are trending toward target, and support tickets are in the normal range.

**Phase 4 - GA:** Entry: Beta exit met and packaging confirmed. Available to all customers. Flags are removed 30 days after full rollout.

---

## 6. OPEN QUESTIONS / TO BE DETERMINED

| Question | Owner | Target Date | Notes |
|----------|-------|-------------|-------|
| Are 60/30/7-day intervals right for every type, or do short-lived certifications need different ones? | PM | Alpha | Validate with Alpha candidates. |
| Do some customers need managers or admins alerted the moment a certification lapses? | PM | Before Stage 3 | Out of scope today; may be required for safety-critical roles. |
| Should deactivated or role-changed learners still get reminders? | PM | Before Stage 2 | |
| Is the fixed 90-day dashboard window right, or should customers configure it? | PM | Alpha | Fixed for this milestone unless Alpha says otherwise. |
| Should a renewal stop the reminders still due for the old expiry date? | PM | Before Stage 2 | Proposed: yes. |
| What defines a "suspect" expiry date, and who sees the flag? | PM | Before Stage 2 | |
| Time zone basis for days left (decision 1) | PM | Before Stage 2 | |
| Fallback when a certification type has no linked renewal course | PM | Before Stage 2 | |
| Send a catch-up reminder when a certification is already inside 7 days at launch, or when its type is turned on? | PM | Before Stage 2 | Today the earlier intervals are simply skipped. |
| Owners for 5 of the 7 dependencies (certification records, roles, design system, localisation, FullStory) | PM / TO | Before Stage 3 | See the Dependencies table in Section 3. |
| Targets for 3 of the 5 success metrics (renewals before expiry, customer adoption, reminder click-through) | PM | End of Alpha | Set once baselines are captured. See Section 4. |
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

---

## Change Log

- **2026-12-09 (v1.1):** Scope change. Email and SMS are out; reminders show on the learner dashboard only (the expiry view is the notification). The manager weekly digest is dropped. Removed: email preview in admin settings, notification service and email template dependencies, email metrics (spam, unsubscribe, digest opens), and the open questions that only applied to email or the digest.
