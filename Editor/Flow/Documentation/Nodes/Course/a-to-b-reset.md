---
sidebar_position: 3
---

# Reset A to B

Re-arms a specific A-to-B interaction on a step, so the user can do it again. The object stays where it is: to put it back at its start, move it after this node (see below).

**Category:** Action

## Target

Pick the target step and A-to-B interaction from the inspector dropdowns — the binding is stored automatically on the node.

It acts only while its step is the current step; on any other step it does nothing.

:::tip Use after a failed attempt
Pair with the [A-to-B Interaction End event](/docs/Flow/Nodes/Events/a-to-b-interaction-end) — when the user's attempt didn't meet the success criteria, kick this node, then move the object back so they can try again.
:::

:::note Moving the object back
This node doesn't move the object. Place an empty GameObject where the object starts (same position and rotation), then after Reset A to B move the object onto it: [Transform Lerp](/docs/Flow/Nodes/Components/General/transform-lerp) glides it there, or set its position and rotation directly.
:::

## See also

- [Objective Completion](./objective-completion)
- [Course events](/docs/Flow/Nodes/Events/overview)
