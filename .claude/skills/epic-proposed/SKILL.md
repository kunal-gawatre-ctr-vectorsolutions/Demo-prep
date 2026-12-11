---
name: epic-proposed
description: (Proposed - pilot) Write ready-to-build epics from a PRD (and implementation plan, if there is one) using the team's epic template - actors, process flows, business rules, non-functional requirements, dependencies and Given/When/Then acceptance criteria - then create them in Jira. Use after the implementation plan, or on its own for small work. Can be run by a PO; no code access needed.
---

# Epic

Write each epic in full using [the epic template](references/epic-template.md), then create it in Jira. See [the example epic](references/example-epic.md) for the expected level of detail and length.

This skill does **not** decide the list of epics, their order, people or estimates. The `implementation-plan-proposed` skill does that. If there is no plan (for example, small work), this skill proposes the epic list itself.

Before starting, read [shared rules](references/rules.md). Follow them throughout.

## Inputs

1. **PRD — required.** Ask for the link or file. Stop only if there is no PRD. It doesn't have to be finished: list what's still open (parked questions, pending code checks) in plain words, then carry on. Mark any section that depends on an open item "Not enough information: [what's missing]" and list it in the epic's open questions.
2. **Implementation plan — if there is one.** Use each epic's title, user outcome, requirements covered and dependencies.
3. **Solution design — optional.** Technical limits that affect behaviour. Link to it; don't copy it.
4. **Wireframes — optional.** Flow steps and what the actor sees, including error messages. If there are none, don't invent screen detail; ask or use the PRD.
5. **Code repository — optional.** If the person running the skill has access, use it to double-check current behaviour. The PRD's code check already covers it, so don't require it.

## Start: ask two questions

1. "How do you want to work?"
   1. **All epics, one at a time (recommended).** Work through every epic in the plan in order. You can stop after any epic and resume later, or pick only some. Rules and actors shared across epics are asked about once and written the same way in each.
   2. **One epic only.** Pick a single epic.
2. "When do you want to review?"
   1. **Review here, then create in Jira (recommended).** Gaps are caught before anyone starts work.
   2. **Create in Jira now, review there later.** Epics go into Backlog with open questions listed at the bottom.

If there is no implementation plan: propose a numbered list of epics (title, user outcome, requirements covered), run the vertical slice check, and ask the team to confirm, rename, merge or split before writing.

## Steps (for each epic)

1. **Draft section by section** in template order: title, user outcome, summary and Covers line, actors, process flows, business rules, non-functional requirements, dependencies, acceptance criteria.
2. **Ask questions as you go,** only where the inputs don't answer. One at a time.
3. **Vertical slice check** again (see shared rules). Writing the detail can show an epic is too big. If an epic needs to be split, merged or changed in scope, say so, get the team's agreement, and update the implementation plan too (ask where it's saved). The plan and Jira must always list the same epics.
4. **Run the checks** below.
5. **Clarity check** (see shared rules). Fix what fails.
6. **Team review** (if reviewing here). Show the full epic. Resolve every "Confirm with dev" item. Ask: "Anything to change before it goes to Jira?"
7. **Create in Jira** in Backlog: description in the template format, linked to the parent initiative, dependencies linked, team / dates / PI label set if known. If not yet reviewed, list open questions at the bottom of the epic. Use the Atlassian tools if available; if not, give the user the finished epic to paste.
8. **Next epic,** or stop and say where to resume.

When all epics are done, run the cross-epic check: every PRD requirement, including non-functional, is in at least one epic or marked not affected; shared rules and actors read the same in every epic.

## Questions to ask

Examples, by section:

1. **Actors:** "Who else takes part? Any system or scheduled job?" · "What must the district admin not be able to do?"
2. **Process flows:** "What starts this?" · "What must already be true before it starts?" · "Is there another way through, such as bulk or year-end?" · "What can go wrong, and what does the user see?"
3. **Business rules:** "What's an example of this rule passing, and failing?" · "Does 'approved completions are skipped in bulk approve' apply in every flow?"
4. **Non-functional:** "The PRD says bulk approve must finish within 5 seconds (NFR-2). Does it apply to this epic?"
5. **Data and status:** "What happens to completions submitted before this release?" (often "Confirm with dev") · "What's the default status?"
6. **Acceptance criteria:** "Flow 1 (Employee responds to a trade), step 3 has no acceptance criterion yet. What proves it works?"

## Gaps to ask about

Stop and ask; don't work around them:

1. **Can't build a flow:** "Step 3 needs someone to review the evidence, but none of the PRD's personas does that. Who is it?"
2. **Actor not in the PRD:** "The flow needs a 'school admin', who isn't one of the PRD's personas. Add them, or is this the district admin?"
3. **Flow with no trigger or end:** "What starts this flow, and what's true when it's finished?"
4. **Likely missing use case or path:** "Teachers submit completions. Can they withdraw one before it's reviewed?"

## Checks (each epic)

1. Vertical slice check passes.
2. Every actor has a flow.
3. Acceptance criteria are grouped by flow, then "All flows". Each flow has criteria for its steps, every alternate path, every error, and what an actor can't do in that flow. Every business rule has a criterion, including the invalid case. "All flows" holds only what applies to every flow.
4. Every business rule has an example.
5. Every non-functional requirement kept has an acceptance criterion. Categories that don't apply are removed.
6. Data and status changes are covered, including records created before the change.
7. Every requirement in the Covers line is covered by at least one acceptance criterion.
8. No parked questions or open "Confirm with dev" items (or, if reviewing in Jira later, they are listed in the epic).
9. Clarity check passes.

## Not in this skill

1. Epic list, order, people and estimates (`implementation-plan-proposed` skill). No estimates in epics.
2. Test scenarios (test skill, which reads the epic's acceptance criteria).
3. Technical design (solution design and execution plan).
4. The "Why it's needed" explanations from the Confluence template. Never put them in an epic.
