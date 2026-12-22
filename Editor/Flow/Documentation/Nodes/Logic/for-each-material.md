---
sidebar_position: 18
---

# For Each Material

Goes through a list of materials, kicking `body` once for each. Exposes the current `item`, its `index`, and the total `count` while the body runs.

**Category:** Action
**Kind:** Control flow / Looping

## Inputs

| Port | Type | Description |
|---|---|---|
| list  | List&lt;Material&gt; | The list to go through. Connect from [Get Materials](/docs/Flow/Nodes/Components/Material/get-materials) or a [Material List](/docs/Flow/Nodes/Variables/material-list). |
| break | Bool                 | While true when checked at the end of an iteration, the loop exits early. Reset to `false` automatically at the start of each loop. |

## Outputs

| Port | Type | Description |
|---|---|---|
| item  | Material | The current material. Read this from nodes downstream of `body`. |
| index | Int      | The zero-based index of the current material. On a list from Get Materials, this is also its slot. |
| count | Int      | Total number of materials in `list`, empty slots included. |
| body  | Flow     | Kicks once for each material. Empty slots in the list are skipped silently. |

:::note Standard Flow output vs `body`
For Each Material fires `body` once for each material. The standard `exit` fires **once**, after the whole list has been walked (or after a `break`). Wire what you do to each material to `body`, and what comes after to `exit`.
:::

:::tip Fade over time
The loop runs all its iterations at once, in the same frame. To fade gradually, run the loop from [Update](/docs/Flow/Nodes/Events/update) or a [Timed Kick](./timed-kick) and lower the alpha a little each time. The materials have to be set to a transparent mode for the fade to show.
:::

## See also

- [Get Materials](/docs/Flow/Nodes/Components/Material/get-materials) — the materials on an object
- [Material List](/docs/Flow/Nodes/Variables/material-list) — a list you fill yourself
- [Foreach Game Object](./foreach-game-object) — the GameObject equivalent
