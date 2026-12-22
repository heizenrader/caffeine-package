---
sidebar_position: 4
---

# Stop Timeline

Ends a Timeline and takes it back to its start. What it animated goes back to how it was before it played.

**Category:** Action
**Unity reference:** [↗](https://docs.unity3d.com/ScriptReference/Playables.PlayableDirector.Stop.html)

## Inputs

| Port | Type | Description |
|---|---|---|
| director | PlayableDirector | The Playable Director that plays the Timeline. |

:::note Stopping isn't finishing
[On Timeline Finished](/docs/Flow/Nodes/Events/on-timeline-finished) doesn't fire when you stop a Timeline before its end. Wire what should happen next to this node's `exit`.
:::

## See also

- [Pause Timeline](./pause-timeline) — freeze it where it is instead
- [Play Timeline](./play-timeline)
