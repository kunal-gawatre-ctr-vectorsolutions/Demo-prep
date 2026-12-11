# Example epic

An illustrative example showing the expected detail and length. It is not a real initiative.

---

**Title:** Enable bulk approval of completions for District Admin Portal

## Summary

District admins approve teacher completions one at a time, which takes hours at year-end. This epic lets them select many completions and approve them in one step.

**User outcome:** District admin selects 20 completions and approves them → all 20 show Approved.
**Covers:** Approve a single completion (FR-2), Approve up to 100 completions at once (FR-7), Bulk approve finishes within 5 seconds (NFR-2), Every approval is recorded (NFR-4)
**Links:** Initiative · PRD · Wireframes

## Actors

| Actor | Persona (if a person) | Can | Can't |
|---|---|---|---|
| District admin | District admin | Approve, reject with a reason | Approve completions outside their district; edit a teacher's evidence |
| Teacher | Teacher | See the status of their own completions | Approve anything |

## Process flows

### Flow 1: District admin: approve a completion

**Trigger:** Admin clicks Approve on a Submitted completion.
**Precondition:** The completion is Submitted and belongs to a teacher in the admin's district.

**Steps**
1. Admin clicks Approve → system asks to confirm.
2. Admin confirms → system sets status to Approved and records who and when.
3. System shows "Approved" on the completion.

**Alternate paths**
1. Admin clicks Reject → system asks for a reason → admin enters it → status is Rejected and the teacher is notified.

**Errors**
1. Another admin already reviewed it → admin sees "Already reviewed by [name] on [date]". Nothing changes.

**Postcondition:** The completion is Approved (or Rejected) and the decision is recorded.

### Flow 2: District admin: bulk approve completions

**Trigger:** Admin selects completions and clicks Approve selected.
**Precondition:** At least one Submitted completion is selected.

**Steps**
1. Admin selects up to 100 completions → system shows "Approve n selected".
2. Admin clicks Approve selected → system asks to confirm.
3. Admin confirms → system approves each Submitted completion and records who and when.
4. System shows "n approved, n skipped" with the skipped ones listed.

**Alternate paths**
1. Admin selects all on the page → same as step 1 for every completion shown.

**Errors**
1. Some were reviewed by someone else meanwhile → they are skipped and listed with who reviewed them.
2. Admin selects more than 100 → admin sees "Select up to 100 at a time". Nothing is approved.

**Postcondition:** Every selected Submitted completion is Approved; skipped ones are listed.

### Flow 3: Teacher: see approval status

**Trigger:** Teacher opens My completions.
**Precondition:** Teacher has at least one submitted completion.

**Steps**
1. Teacher opens My completions → system shows each completion with its status and the date of the decision.

**Errors**
1. Teacher opens a link to another teacher's completion → teacher sees "You don't have access".

**Postcondition:** Teacher sees the current status of their own completions.

## Business rules

| ID | Rule | Applies to | Example |
|---|---|---|---|
| BR-1 | Only an admin in the teacher's district can approve or reject | Flow 1 step 1, Flow 2 step 2 | An admin from another district sees no Approve button |
| BR-2 | A rejection needs a reason | Flow 1 alternate path 1 | Clicking Reject with no reason shows "Add a reason before rejecting" |
| BR-3 | Only Submitted completions can be approved | Flow 2 step 3 | An Approved completion in the selection is skipped |
| BR-4 | Every decision records who and when | Flow 1 step 2, Flow 2 step 3 | The completion shows "Approved by Sam Lee, 12 May" |

## Non-functional requirements

| Category | Requirement for this epic | From |
|---|---|---|
| Performance | Bulk approve of up to 100 completions finishes within 5 seconds | Bulk approve finishes within 5 seconds (NFR-2) |
| Security and access | Only admins in the teacher's district can see or act on a completion | BR-1 |
| Audit | Every decision records who and when, visible to admins and support | Every approval is recorded (NFR-4) |

## Dependencies

| Depends on | Type | Why |
|---|---|---|
| Add completion statuses for District Admin Portal | Hard | Approve needs the Approved status to exist |

## Acceptance criteria

### Flow 1: District admin: approve a completion

1. AC-1 (Step 2): Given a Submitted completion in my district, when I approve and confirm, then its status is Approved.
2. AC-2 (Alternate path 1): Given a Submitted completion, when I reject with a reason, then its status is Rejected and the teacher is notified.
3. AC-3 (Error 1): Given someone else already reviewed it, when I approve, then I see who reviewed it and nothing changes.
4. AC-4 (BR-2, rejection needs a reason): Given I reject with no reason, when I submit, then I see "Add a reason before rejecting".

### Flow 2: District admin: bulk approve completions

1. AC-5 (Step 3): Given 5 selected Submitted completions, when I approve selected and confirm, then all 5 are Approved.
2. AC-6 (Alternate path 1): Given 25 on the page, when I select all and approve, then all 25 are Approved.
3. AC-7 (Error 1): Given 2 of 5 selected were reviewed meanwhile, when I approve selected, then 3 are approved and the 2 are listed as skipped.
4. AC-8 (Error 2): Given 101 selected, when I click Approve selected, then I see "Select up to 100 at a time" and nothing is approved.
5. AC-9 (BR-3, only Submitted can be approved): Given an Approved completion is selected, when I approve selected, then it is skipped.

### Flow 3: Teacher: see approval status

1. AC-10 (Step 1): Given my completion was approved, when I open My completions, then I see Approved with the date.
2. AC-11 (Error 1): Given a link to another teacher's completion, when I open it, then I see "You don't have access".

### All flows

1. AC-12 (BR-1, only district admins approve): Given an admin from another district, when they open the completion, then there is no Approve or Reject button.
2. AC-13 (Teacher can't approve): Given a teacher, when they open their own completion, then there is no Approve button.
3. AC-14 (BR-4, decision recorded): Given an approval, when it is saved, then who and when are shown to the admin and teacher.
4. AC-15 (Existing records): Given a completion submitted before this release, when I open it, then it shows as Submitted and can be approved.
5. AC-16 (Performance, NFR-2): Given 100 selected completions, when I approve selected, then all are processed within 5 seconds.
6. AC-17 (Audit, NFR-4): Given an approval, when support opens the completion history, then the approver and time are shown.
