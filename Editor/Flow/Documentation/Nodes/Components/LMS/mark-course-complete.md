---
sidebar_position: 2
---

# Mark Course Complete

Records the course as complete, and optionally whether the learner passed and their score. Use it at the moment your course is done — the last task finished, the final quiz submitted — so a course opened from an LMS reports *complete*. The course keeps running: the node doesn't end it.

**Category:** Action. In the add menu it sits under **Actions**, beside Exit Course.

## When it counts

The result is sent to the LMS **the moment the node runs**, so it isn't lost if the app closes, crashes or the headset's battery runs out before the learner leaves. If the device is offline, the app keeps trying while the course is open, and sends it again with the report that says the course ended. Only a course launched from an LMS sends it, or a course your organization has connected to its own learning record store when a signed-in learner opens it from the library: the pass or fail and the score go to that record store, and the first result counts. In any other session (previewing in the editor, testing with Build and Run, or a library course that isn't connected) the node records nothing that leaves the device. Either way the flow always continues through its exit.

The node's result is the course's result in the LMS: its pass/fail and score are what the LMS gets, instead of the result EducationXR works out from the course's graded quizzes. Leaving the course later never lowers it.

The node overrides the course's **When is this course finished?** setting: a course that has a Mark Course Complete node is complete only when that node runs, whatever the setting says. **Only the first run counts:** if the node runs again in the same session, its pass/fail and score are not sent. Place the node where the course is really done (after a retake, not before it); a learner who wants another attempt opens the course from the LMS again.

:::caution Minimum app version
Learners need EducationXR **[minimum version, filled in at release]** or later. On an older app the course stops at this node, as it does with any node the app doesn't know yet.
:::

## When is this course finished?

Every course on an LMS has this setting. Your organization's LMS administrator sets it in the EducationXR admin: open the course's LMS page (**Open LMS integration** on the course's LMS card, or Integrations > LMS > Courses) and find **Scoring & results**, where each connection that delivers the course has it beside its score and pass setting. It decides when a course opened from an LMS reports *complete* rather than *incomplete*, and changing it needs no republish. The app reports what happened in the learner's session, and EducationXR decides with the setting. A Mark Course Complete node always overrides it: if the course has one, only that node completes the course.

| Setting | The course is complete when |
|---|---|
| **Automatic** (default) | A course with several steps: when the learner arrives at the last step from another step. A one-step course with objectives or an **Exit Course** node: when all its objectives are done, or when it ends through its Exit Course node. A one-step course with neither, such as an open-world experience: as soon as it's opened. |
| **Mark Course Complete node only** | A Mark Course Complete node runs. |
| **When all objectives are done** | Every objective in every step has been done (each counts once done, even if its step is visited again). A course with no objectives never completes this way. |
| **When the last step is reached** | The last step loads, however the learner got there. A one-step course completes as soon as it opens. |
| **When it's opened** | The learner opens the course. Suits open-world experiences with nothing to finish. |

Under the setting, the admin says what will complete *this* course, and warns when nothing can. (Courses saved with the setting in the editor, where it used to be, keep working: the editor's answer is no longer read, so set the same answer in the admin.)

## Inputs

Both ports always show. Nothing beyond *complete* is sent until you pick or type it.

| Port | Type | Description |
|---|---|---|
| success | Bool | **Pass/fail.** A menu: *Not sent* (EducationXR decides pass or fail from the course's graded quizzes when the node runs, as it does without this node), *Passed* or *Failed*. |
| score | Float | **Score (0-100).** Type the score, from 0 to 100. Blank: no score is sent. |

Wire either port to use a value from elsewhere in your graph: the row then says *from the wire*, and the wire's value is sent (for Pass/fail, true is passed and false is failed).

A line at the bottom of the node says what the course's result will be, for example *Course result: complete, passed, score 90.*

## Fields

| Field | Type | Description |
|---|---|---|
| passFail | Enum | **Pass/fail** when its port has no wire: *NotSent*, *Passed* or *Failed*. |
| score | Float | **Score** when its port has no wire. Blank (not a number) is no score. |

:::note Courses made before EducationXR [version, filled in at release]
The node's fields changed in that version. A course built with an earlier version sends no pass/fail, and may send the score it held before, until the node is set again and the course is published again.
:::

## When a score is not valid

A score must be a number from 0 to 100. If the typed score is outside that range, its box is outlined in red and the node says so in words. A wired score can only be checked when the course runs. A score that isn't valid is left out (the course is still marked complete), and one warning appears in the console for that node.

## Good to know

- Completion goes only through this node. The [Send Learning Record](/docs/Flow/Nodes/Components/LMS/send-learning-record) node can't send *completed*, *passed* or *failed*.
- Without this node, EducationXR works out the pass/fail and score from the course's graded quizzes. With it, the node's pass/fail and score are used as they are; when the node sends a score but no pass/fail, the pass/fail still comes from the quizzes.

## See also

- [Exit Course](/docs/Flow/Nodes/Course/exit-course) — end the course
- [Send Learning Record](/docs/Flow/Nodes/Components/LMS/send-learning-record) — report what learners do inside the course
