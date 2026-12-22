---
sidebar_position: 3
---

# Set Score

Sends the learner's score, from 0 to 100, to the LMS the course was opened from. Use it as many times as you like while the course runs, for example after each question or each section: the latest score counts until the course is complete.

**Category:** Action. In the add menu it sits under **Actions > LMS**. The add menu and node search offer it only when your organization has the LMS on (it is offered when that can't be checked, for instance while you're signed out). A course that already has the node keeps it, and it works as before.

## When it counts

The score goes to the LMS when it changes, while the course is still running, if your LMS takes it then. The table below says which do. This node doesn't finish the course: use [Mark Course Complete](/docs/Flow/Nodes/Components/LMS/mark-course-complete) for that. When Mark Course Complete runs, the course finishes with the latest score, and from then on Set Score changes nothing.

If the learner leaves before the course is complete, the latest score is sent with the report that says they left. How an LMS shows the score of a course that isn't complete is up to the LMS.

Only a course launched from an LMS sends it as it changes. A course opened from the library that your organization has connected to its own learning record store sends nothing until Mark Course Complete runs; the result it sends then has the latest score. In any other session (previewing in the editor, testing with Build and Run, or a library course that isn't connected) nothing is sent. Either way the flow always continues through its exit.

:::caution Minimum app version
Learners need EducationXR **[minimum version, filled in at release]** or later. On an older app the course stops at this node, as it does with any node the app doesn't know yet.
:::

## What each LMS gets

LMSs take courses in different ways, and each way gets what these nodes send at its own moment. The info icon on the node shows this table too, with the score's row highlighted.

| | SCORM 1.2 | SCORM 2004 | LTI 1.3 | cmi5 |
|---|---|---|---|---|
| **Score** | Right away | Right away | Right away | At Mark Course Complete or when they leave, only with a pass or fail |
| **Passed or failed** | At Mark Course Complete, or when they leave | Right away | Not sent. LTI only takes a score | At Mark Course Complete, or when they leave |
| **Complete** | Right away | Right away | Right away, as 100% if there's no score and they didn't fail | Right away |

Complete is sent when Mark Course Complete runs. Without that node, it's sent when they finish the course and leave.

Not sure which one your LMS uses? Ask your LMS admin, or add both a score and a pass or fail to cover them all.

## Inputs

| Port | Type | Description |
|---|---|---|
| score | Float | **Score (0-100).** Type the score, from 0 to 100, or wire the port to use a value from elsewhere in your graph: the row then says *from the wire*, and the wire's value is sent. |

## When a score is not valid

A score must be a number from 0 to 100. While the box is blank or the typed score is outside that range, its box is outlined in red and the node says so in words. A wired score can only be checked when the course runs. A score that isn't valid is not sent, the score set before it still counts, and one warning appears in the console for that node.

## Good to know

- If your points don't add up to 100, work out the percentage first: 7 points out of 10 is a score of 70.
- A score alone doesn't say passed or failed. Add [Set Pass or Fail](/docs/Flow/Nodes/Components/LMS/set-pass-or-fail) when the course decides that itself.

## See also

- [Set Pass or Fail](/docs/Flow/Nodes/Components/LMS/set-pass-or-fail): say whether the learner passed
- [Mark Course Complete](/docs/Flow/Nodes/Components/LMS/mark-course-complete): finish the course with the latest score
