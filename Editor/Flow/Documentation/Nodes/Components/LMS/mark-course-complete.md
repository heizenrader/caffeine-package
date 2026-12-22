---
sidebar_position: 2
---

# Mark Course Complete

Finishes the course, with the latest score and pass or fail your course has set. Use it at the moment your course is done — the last task finished, the final quiz submitted — so a course opened from an LMS reports *complete*. The course keeps running: the node doesn't end it.

**Category:** Action. In the add menu it sits under **Actions > LMS**. It is offered to every organization.

## The score and pass or fail

[Set Score](/docs/Flow/Nodes/Components/LMS/set-score) and [Set Pass or Fail](/docs/Flow/Nodes/Components/LMS/set-pass-or-fail) say how the learner did, as often as you like while the course runs. When Mark Course Complete runs, the latest of each becomes the course's result. With neither, the course is reported complete and EducationXR works out the rest, as described below.

## When it counts

The result is sent to the LMS **the moment the node runs**, so it isn't lost if the app closes, crashes or the headset's battery runs out before the learner leaves. If the device is offline, the app keeps trying while the course is open, and sends it again with the report that says the course ended. Only a course launched from an LMS sends it, or a course your organization has connected to its own learning record store when a signed-in learner opens it from the library: the pass or fail and the score go to that record store, and the first result counts. In any other session (previewing in the editor, testing with Build and Run, or a library course that isn't connected) the node records nothing that leaves the device. Either way the flow always continues through its exit.

The node's result is the course's result in the LMS: its pass/fail and score are what the LMS gets, instead of the result EducationXR works out from the course's graded quizzes. Leaving the course later never lowers it.

The node overrides the course's **When is this course finished?** setting: a course that has a Mark Course Complete node is complete only when that node runs, whatever the setting says. **After it runs, nothing later in the course changes the result:** not another Set Score or Set Pass or Fail, and not this node running again in the same session. Place the node where the course is really done (after a retake, not before it); a learner who wants another attempt opens the course from the LMS again.

:::caution Minimum app version
Learners need EducationXR **[minimum version, filled in at release]** or later. On an older app the course stops at this node, as it does with any node the app doesn't know yet.
:::

## What each LMS gets

LMSs take courses in different ways, and each way gets what these nodes send at its own moment. The info icon on the node shows this table too, with the rows the node sends highlighted.

| | SCORM 1.2 | SCORM 2004 | LTI 1.3 | cmi5 |
|---|---|---|---|---|
| **Score** | Right away | Right away | Right away | At Mark Course Complete or when they leave, only with a pass or fail |
| **Passed or failed** | At Mark Course Complete, or when they leave | Right away | Not sent. LTI only takes a score | At Mark Course Complete, or when they leave |
| **Complete** | Right away | Right away | Right away, as 100% if there's no score and they didn't fail | Right away |

Complete is sent when Mark Course Complete runs. Without that node, it's sent when they finish the course and leave.

Not sure which one your LMS uses? Ask your LMS admin, or add both a score and a pass or fail to cover them all.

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

## Result

The **Result** menu says what the node finishes the course with. Only the boxes the choice needs are shown.

| Result | What the course finishes with |
|---|---|
| **Complete only** (a new node) | The latest [Set Score](/docs/Flow/Nodes/Components/LMS/set-score) and [Set Pass or Fail](/docs/Flow/Nodes/Components/LMS/set-pass-or-fail), if the course has set them. |
| **Complete with pass/fail** | Passed or failed, as set here, and the latest Set Score. |
| **Complete with score** | The score set here, and the latest Set Pass or Fail. |
| **Complete with pass/fail and score** | Both, as set here. |

What is set here always wins over an earlier Set Score or Set Pass or Fail. The line at the bottom of the node says what the course will finish with, for example *Finishes the course as passed. A score set earlier still counts.*

Changing the choice clears what it hides: the value that was typed or picked, and any wire into it. Undo brings everything back in one step. A node made before the menu shows the choice that matches what it holds, and works as before.

| Port | Type | Description |
|---|---|---|
| success | Bool | **Pass/fail.** A menu: *Passed* or *Failed*. |
| score | Float | **Score (0-100).** Type the score, from 0 to 100. |

A wired row says *from the wire*, and the wire's value is sent (for Pass/fail, true is passed and false is failed).

## Fields

| Field | Type | Description |
|---|---|---|
| passFail | Enum | **Pass/fail** when its port has no wire: *NotSent* (none of its own), *Passed* or *Failed*. |
| score | Float | **Score** when its port has no wire. Blank (not a number) is no score. |

:::note Courses made before EducationXR [version, filled in at release]
The node's fields changed in that version. A course built with an earlier version sends no pass/fail, and may send the score it held before, until the node is set again and the course is published again.
:::

## When a value is missing or not valid

A score must be a number from 0 to 100. If the typed score is outside that range, or the choice has a score and none is typed, its box is outlined in red and the node says so in words. The same goes for a pass/fail whose wire was taken away. A wired score can only be checked when the course runs.

A score that isn't valid is left out, and one warning appears in the console for that node. The course is still marked complete, with the latest Set Score if there is one.

## Good to know

- Completion goes only through this node. The [Send Learning Record](/docs/Flow/Nodes/Components/LMS/send-learning-record) node can't send *completed*, *passed* or *failed*.
- Without this node, EducationXR works out the pass/fail and score from the course's graded quizzes. With it, the pass/fail and score it finishes with are used as they are; when there is a score but no pass/fail, the pass/fail still comes from the quizzes.

## See also

- [Set Score](/docs/Flow/Nodes/Components/LMS/set-score) and [Set Pass or Fail](/docs/Flow/Nodes/Components/LMS/set-pass-or-fail): the result this node finishes the course with
- [Exit Course](/docs/Flow/Nodes/Course/exit-course) — end the course
- [Send Learning Record](/docs/Flow/Nodes/Components/LMS/send-learning-record) — report what learners do inside the course
