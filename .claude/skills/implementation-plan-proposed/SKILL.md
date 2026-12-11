---
name: implementation-plan-proposed
description: (Proposed - pilot) Turn a PRD into an implementation plan - the confirmed list of epics, their order and dependencies, who builds them, and rough estimates. Use during the 5ITB meeting, once the PRD is ready to move forward and before writing epics. Does not write epic content (use the epic skill for that).
---

# Implementation Plan

Turn a PRD into a confirmed list of epics, the order they are built in, who builds them, and rough estimates. Run it live in the 5ITB meeting so PM, PO, TO, QO and Architect see the epic list and confirm it together.

This skill does **not** write epic content. The `epic-proposed` skill does that next.

Before starting, read [shared rules](references/rules.md). Follow them throughout.

## Inputs

1. **PRD — required.** Ask for the link or file. Stop only if there is no PRD. It doesn't have to be finished: list what's still open (parked questions, pending code checks, unconfirmed sections) in plain words, then carry on. Mark anything that depends on an open item "Not enough information: [what's missing]" and add it to open questions.
2. **Solution design — optional.** Use it for systems, repos, teams and constraints. Link to it; don't copy it.
3. **Wireframes — optional.** Use them to understand each epic's user outcome.
4. **Code repository — optional.** If you have access, use it to see which repos and teams are affected.

With no solution design, ask the TO and Architect in the meeting, and check the code repository if you can. Anything still unknown is written as "UNKNOWN — resolve before execution".

## Steps

1. **Check the PRD.** List anything still open, in plain words, and carry on. List its use cases and requirements (functional and non-functional) using the PRD's own IDs.
2. **Propose epics.** Group use cases and requirements into epics. For each: title (`[Action] [capability] for [product or feature]`), user outcome, and the PRD requirements it covers (words first, then IDs).
3. **Vertical slice check** on each epic (see shared rules). Split or merge any that fail, and say why.
4. **Coverage check.** Every PRD requirement, including non-functional, is in at least one epic or marked not affected. Pass or fail. Ask about any that aren't placed.
5. **Confirm the list.** Show the numbered epic list. The group confirms, renames, merges or splits.
6. **Dependencies.** Between epics and outside the team (other teams, accounts, legal or compliance sign-off). Type each one Hard, Soft or Integration, with a one-line reason.
7. **People and timing.** Who builds each epic, when they are free, and any clash with other initiatives.
8. **Estimates.** Rough days or weeks per epic, confidence (high, medium, low), the main uncertainty, and the total against the target date. If the total misses the date, ask: cut scope, add people, or move the date?
9. **Understanding check.** Ask the Initiative Champion: "Is anything in this plan unclear before you take it on?" Keep going until the answer is no.
10. **Clarity check** (see shared rules). Fix what fails.
11. **Save and hand over.** Ask where to save the plan (for example, a Confluence page or a file). Save it using [the plan template](references/plan-template.md). Then tell the user the next step is the `epic-proposed` skill. The plan is the handoff: the epic skill reads it, and updates it if an epic is later split, merged or changed.

## Questions to ask

Ask only what the inputs don't answer, one at a time. Examples:

1. **Splitting:** "Would we ship 'Enable bulk approval' without 'Add completion statuses'?" · "What can a user do when this epic is done that they can't do today?" · "This epic touches two repos. Can one engineer build it, or should it split?"
2. **Coverage:** "Admins can approve up to 100 completions at once (FR-7) isn't in any epic yet. Which epic, or is it out of scope?"
3. **Dependencies:** "Can 'Enable bulk approval' start before 'Add completion statuses' is done?" · "Does this depend on another team, an account set-up or a legal review?"
4. **People and timing:** "Who owns this repo?" · "Who can build this epic, and when are they free?"
5. **Estimates:** "Roughly how many days or weeks, and how confident are you?"

## Gaps to ask about

Stop and ask; don't work around them:

1. **Use case with no actor:** "'Export completions to the state' has no actor in the PRD. Who does it, or is it a scheduled job?"
2. **Requirement with no use case,** or the reverse.
3. **Likely missing use case:** "Admins can approve, but the PRD doesn't say whether an approval can be undone. Is that needed?"
4. **Epic with no clear user outcome:** "I can't say what a user can do when this epic is done. What's the outcome?"

New use cases or requirements go back to the PRD. New actors or personas go back to the PRD and the initiative's original request.

## Not in this skill

1. Epic content: actors, flows, rules, acceptance criteria (`epic-proposed` skill).
2. Test scenarios (test skill).
3. Technical design (solution design and execution plan).
4. Estimates never go into epics; they stay in the plan.
