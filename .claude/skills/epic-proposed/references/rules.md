# Shared rules

Both skills follow these rules. Read this file before starting.

## Writing rules

1. **Don't guess.** If the inputs don't answer something, ask. If no one knows, mark it (UNKNOWN in the plan; "Confirm with dev" or parked in an epic). Never fill a gap with an assumption.
2. **Keep it concise.** Plain words. Short statements. One idea per line. Don't repeat the PRD. Humans and Claude read the same output and must understand it the same way.
3. **Words before IDs.** Never use an ID on its own. Write "Admins can approve up to 100 at once (FR-7)", not "FR-7". Name epics by title, not number.
4. **Number everything that gets discussed.** Epics, flows, steps, alternate paths, errors, rules, dependencies, acceptance criteria and open questions use numbered lists, never bullets, so people can say "Flow 2, step 3" on a call.
5. **Keep the PRD's requirement numbers.** If the PRD calls it FR-7, every document calls it FR-7. No new numbering.
6. **Don't depend on the name "intake".** Teams call the original request different things (intake, brief, request, one-pager). Call it "the initiative's original request" and ask where it is when you need it.
7. **Keep the plan and the epics in sync.** If an epic is split, merged or changed in scope while it's being written, update the implementation plan too. The plan and Jira must always list the same epics.
8. **Don't create anything new in Jira.** Use existing statuses (Backlog is the default) and fields. No new labels or statuses.

## Asking questions

1. Ask only what the inputs don't already answer.
2. Ask one question at a time. Show what you already know so people only fill the gap.
3. Each question ends one of three ways:
   1. **Answered:** use it.
   2. **Confirm with dev:** about current behaviour or code. Ask again at team review.
   3. **Parked / UNKNOWN:** no one knows yet. List it as an open question.
   4. **Not enough information:** the PRD leaves it open (parked question, pending code check). Carry on; mark the affected epic or section "Not enough information: [what's missing]" and list it as an open question. The only hard stop is having no PRD at all.
4. **Ask about gaps; don't work around them.** For example: a use case with no actor, a requirement with no use case, a flow you can't build because no persona does a step, an actor who isn't a PRD persona, a flow with no trigger or end, or a likely missing use case.
5. **Where answers go:**
   1. A new or changed use case or requirement goes back to the PRD. Say so; don't silently change scope.
   2. A new actor or persona goes back to the PRD and the initiative's original request.

## Vertical slice check

Every epic must pass all of these. Split or merge any that fail, and say why.

1. **User outcome:** write what a real user can do when the epic is done, as "Actor does … → sees …". One per epic, for the actor who gets the main value. If the only way to show it needs developer tools (API calls, test tokens, logs), it's a layer, not a slice.
2. **Complete:** includes every layer needed for that action to work end to end: screens, services, data, access, validation.
3. **One owner:** one engineer can build it in one repo without waiting on another epic that is still being built.
4. **Would we ship it alone?** If it depends on another epic, would the team release the earlier one by itself? If not, combine them.
5. **Infrastructure goes with the feature it serves.** Keep it separate only if two or more epics need it.
6. **No separate testing, documentation, monitoring or release epics.**

Split when the work is for different actors or workflows that each have value on their own.

Warning signs: a first epic that is "just infrastructure"; titles like "Build the API" or "Build the UI"; a chain where no epic has a user outcome until the last one; one epic per solution design section.

## Clarity check

Before showing any output, re-read it and fix what fails. Anything you can't fix becomes a question.

1. Could someone who wasn't in the room understand it (and, for an epic, build and test it) from this alone?
2. Every step names who does it, what they do and what happens: "Admin clicks Approve → status shows Approved", not "approval is processed".
3. No vague words: "quickly", "appropriate", "as needed", "etc.", "and so on".
4. One name per thing. If it's "completion" in one place, it isn't "submission" in another.
5. No unexplained terms or bare IDs.
6. Concise: nothing repeated from the PRD, one idea per line.

## Dependency types

1. **Hard:** can't start until the other is done.
2. **Soft:** can start, but works better or needs less rework if the other comes first.
3. **Integration:** built at the same time; joined up and tested together before release.
