---
sidebar_position: 1
---

# Send Learning Record

Records one thing the learner did — an answer, a choice, a score — in your LMS's learning record store (LRS). Use it to report what happens *inside* a course, such as which option a learner picked or how they scored on one question, in addition to the completion and pass/fail the LMS already tracks.

Each record is sent as an xAPI statement. You describe what happened once; EducationXR sends it in the format your LMS takes, so the same node keeps working as more formats are supported.

**Category:** Action. The add menu and node search offer it only when your organization has the LMS on (it is offered when that can't be checked, for instance while you're signed out). A course that already has the node keeps it, and it works as before.

## When it sends

The node sends when the course was launched from an LMS that has a learning record store connected, or when your organization has connected the course to its own learning record store and a signed-in learner opens it from the library. In any other session (previewing in the editor, testing with Build and Run, or a library course that isn't connected) nothing is recorded. Either way the node never stops your flow: the flow always continues through its exit.

:::caution Minimum app version
Learners need EducationXR **[minimum version, filled in at release]** or later. On an older app the course stops at this node, as it does with any node the app doesn't know yet.
:::

## What is sent

Each run sends one statement with these parts:

| Part | Where it comes from |
|---|---|
| **Verb**: what happened | **The learner** menu, under *What happened*. |
| **Activity**: what it happened to | **ID**, and optionally **Name**, under *About*. If you leave ID blank, the statement is about the step that is running. |
| **Success** (optional) | The **Success** menu: *Not sent*, *Yes* or *No*. |
| **Score** (optional) | The **Score** menu and its rows. |
| **Response** (optional) | **Answer given**. Blank: no response is sent. |
| **Time** | The moment the node ran. |
| **Who and which launch** | Filled in for you. You never set the learner. |

The statement describes something *within* the course. It never changes the launch's completion, pass/fail result or grade, and it doesn't appear in Caffeine analytics.

## The node

The node has three sections, and a line at the bottom that says what one run sends, for example *Sends: answered "Question 3", success, 7 points (0 to 10), answer "B".*

| Row | Port | Type | Description |
|---|---|---|---|
| **The learner** | | | The verb, from the list below. Defaults to *Experienced*. The last item, **Other: a verb's web address…**, shows a **Web address** box for a verb of your own (xAPI only: other record formats have a fixed list of verbs). |
| **Name** | activityName | String | A readable name for the activity, up to 128 characters, with no control or invisible formatting characters. Optional. |
| **ID** | activityId | String | Names the activity. Letters, digits and `.` `_` `~` `-` only, up to 64 characters. Blank: the statement is about the running step. |
| **Success** | success | Bool | *Not sent*, *Yes* or *No*: whether the learner got it right. |
| **Score** | | | *No score*, *Points out of a range* (Points, Lowest and Highest) or *Points and a −1 to 1 value* (Points and Scaled). |
| **Points** | scoreRaw | Float | The score. Every score number must be an ordinary number no larger than 1,000,000,000 either way. |
| **Lowest** | scoreMin | Float | The lowest possible score. Must be below Highest, with Points between them. |
| **Highest** | scoreMax | Float | The highest possible score. |
| **Scaled** | scoreScaled | Float | The score as a value from −1 to 1. |
| **Answer given** | response | String | What the learner answered, up to 1,000 characters (longer text is cut). Blank: not sent. |

Every port shows wherever its row applies. Wire one to use a value from elsewhere in your graph: the row then says *from the wire*, and the wire's value is sent instead of what is typed.

## Fields

`verb` (the picked verb) and `customVerb` (a web address of your own, used instead), `succeeded` (*NotSent*, *Yes* or *No*, read when the Success port has no wire), `scoreMode` (*None*, *RawWithRange* or *RawWithScaled*) and the typed values of the ports above. A blank Name, ID or Answer given is left out.

:::note Courses made before EducationXR [version, filled in at release]
The node's fields changed in that version. A course built with an earlier version sends no success and no answer from this node until the node is set again and the course is published again.
:::

## Verbs

Pick one of these, or choose **Other: a verb's web address…** to use your own:

*Experienced*, *Attempted*, *Answered*, *Interacted*, *Progressed*, *Responded*, *Commented*, *Shared*, *Asked*, *Attended*, *Mastered*, *Scored*, *Preferred*.

A custom verb is a full web address starting with `http://` or `https://`, with a path that ends in the verb's word (for example `https://example.com/verbs/watched`), at most 256 characters. The learning record store shows that last word as the verb's name.

### Reserved verbs

The launch itself reports these, from the learner's real progress, so a course can't send them:

*initialized*, *launched*, *completed*, *passed*, *failed*, *terminated*, *satisfied*, *abandoned*, *waived* and *voided*.

This includes a custom address that ends in one of these words in any capitalisation, such as `https://example.com/verbs/Completed`. A word that merely contains one, such as `completed-quiz`, is fine.

## When a statement is not valid

If the values you typed can't make a valid statement, the node says so in words, in place of the line that says what it sends (for example *Nothing would be sent: Points must be from Lowest to Highest (0 to 10).*), and outlines the box to fix in red. Values that arrive through a wire can only be checked when the course runs. A statement that isn't valid is not sent, and one warning appears in the console for that node; the flow carries on.

## Good to know

- A statement is sent in the background and normally appears in your learning record store a short while after the node runs. If the LMS is briefly unreachable, it is held and tried again.
- A single launch accepts about 500 statements in all, including the ones the launch records itself. Statements beyond that are dropped. The app also sends at most 500 from one run of the course, and after that warns once in the console.
- A statement carries the time from the learner's device. If the device's clock is off by more than a few minutes, the LMS may not record it.
- Statements sent after the launch has ended — completed, failed or expired — are not recorded.

:::tip Report results, not every click
Send a statement at the moments that matter — an answer submitted, a decision made, a score earned — rather than on every interaction, so your records stay easy to read.
:::

## See also

- [Analytic](/docs/Flow/Nodes/Components/Analytics/analytic) — emit a Caffeine analytic event, which is separate from learning records
