# Epic template

Use this structure for every epic. Fill every section. Remove guidance text. Remove non-functional categories that don't apply.

---

**Title:** [Action] [capability] for [product or feature]
(Actions: Create, Enable, Add, Update, Enhance, Integrate, Migrate. Example: "Enable bulk approval of completions for District Admin Portal".)

## Summary

[What we're building, for whom, and why. 2 to 3 sentences.]

**User outcome:** [Actor does … → sees …]
**Covers:** [requirement in words (FR-n)], [requirement in words (NFR-n)]
**Links:** Initiative · PRD · Solution design (if any) · Wireframes (if any)

## Actors

| Actor | Persona (if a person) | Can | Can't |
|---|---|---|---|
| [Person or system] | [Persona] | [Actions] | [What they must not be able to do] |

## Process flows

One flow per actor action.

### Flow 1: [Actor]: [action]

**Trigger:** [What the actor does, or what event starts it]
**Precondition:** [What must already be true]

**Steps**
1. [Actor does …] → [system does …]
2. …

**Alternate paths**
1. [Other valid way through, e.g. bulk, delegated, year-end]

**Errors**
1. [What goes wrong] → [what the actor sees]

**Postcondition:** [What's true when done]

### Flow 2: [Actor]: [action]

[Same headings]

## Business rules

| ID | Rule | Applies to | Example |
|---|---|---|---|
| BR-1 | [Rule] | [Flow n, step n] | [Concrete example, including what the user sees when it fails] |

## Non-functional requirements

Consider every category. Keep only those that apply. Each one kept needs an acceptance criterion under "All flows".

| Category | Requirement for this epic | From |
|---|---|---|
| Performance | | |
| Security and access | | |
| Audit | | |
| Availability | | |
| Accessibility | | |
| Admin and support | | |

## Dependencies

Only what must be done before this epic can start or be released.

| Depends on | Type | Why |
|---|---|---|
| [Epic title or external item] | Hard / Soft / Integration | [One line] |

## Acceptance criteria

Given / When / Then, grouped by flow. Write the flow name once as a heading; each criterion only says what it tests. Number AC-1, AC-2 … in one sequence across all groups.

### Flow 1: [Actor]: [action]

1. AC-1 (Step 1): Given … when … then …
2. AC-2 (Alternate path 1): Given … when … then …
3. AC-3 (Error 1): Given … when … then … [including what the actor sees]
4. AC-4 (BR-n, [rule name]): Given … when … then … [rules that apply only to this flow, including the invalid case]

### Flow 2: [Actor]: [action]

[Same pattern; numbering continues.]

### All flows

Only what applies to every flow:

1. Permissions: what each actor can't do
2. Business rules that apply everywhere
3. Data and status: status changes, defaults, records created before this change
4. Non-functional: one per non-functional requirement kept

Check: each flow has criteria for its steps, every alternate path, every error, and what an actor can't do in that flow. "All flows" is not a catch-all.

## Open questions

Only if the epic is created before review. Remove when empty.

1. [Question in plain words] — Confirm with dev / Parked
