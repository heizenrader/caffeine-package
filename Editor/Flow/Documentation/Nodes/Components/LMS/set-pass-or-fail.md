---
sidebar_position: 4
---

# Set Pass or Fail

Tells the LMS the course was opened from whether the learner passed or failed. Use it as many times as you like while the course runs, for example again after a retake: the latest one counts until the course is complete.

**Category:** Action. In the add menu it sits under **Actions > LMS**. The add menu and node search offer it only when your organization has the LMS on (it is offered when that can't be checked, for instance while you're signed out). A course that already has the node keeps it, and it works as before.

## When it counts

Passed or failed goes to the LMS when it changes, while the course is still running, if your LMS takes it then. The table below says which do. This node doesn't finish the course: use [Mark Course Complete](/docs/Flow/Nodes/Components/LMS/mark-course-complete) for that. When Mark Course Complete runs, the course finishes with the latest pass or fail, and from then on Set Pass or Fail changes nothing.

If the learner leaves before the course is complete, the latest pass or fail is sent with the report that says they left. How an LMS shows the result of a course that isn't complete is up to the LMS.

Only a course launched from an LMS sends it as it changes. A course opened from the library that your organization has connected to its own learning record store sends nothing until Mark Course Complete runs; the result it sends then has the latest pass or fail. In any other session (previewing in the editor, testing with Build and Run, or a library course that isn't connected) nothing is sent. Either way the flow always continues through its exit.

:::tip Add a score too
Some LMSs only take a score, so add [Set Score](/docs/Flow/Nodes/Components/LMS/set-score) too.
:::

:::caution Minimum app version
Learners need EducationXR **[minimum version, filled in at release]** or later. On an older app the course stops at this node, as it does with any node the app doesn't know yet.
:::

## What each LMS gets

LMSs take courses in different ways, and each way gets what these nodes send at its own moment. The info icon on the node shows this table too, with the pass or fail's row highlighted.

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
| passed | Bool | **Result.** Pick *Passed* or *Failed*, or wire the port to use a value from elsewhere in your graph: the row then says *from the wire*, and the wire's value is sent (true is passed, false is failed). |

## See also

- [Set Score](/docs/Flow/Nodes/Components/LMS/set-score): send the learner's score
- [Mark Course Complete](/docs/Flow/Nodes/Components/LMS/mark-course-complete): finish the course with the latest pass or fail
