---
sidebar_position: 1
---

# Play Timeline

Plays a Timeline. It starts from the beginning, or goes on from where it is if it was paused or moved with [Set Timeline Time](./set-timeline-time).

**Category:** Action
**Unity reference:** [↗](https://docs.unity3d.com/ScriptReference/Playables.PlayableDirector.Play.html)

## Inputs

| Port | Type | Description |
|---|---|---|
| director | PlayableDirector | The Playable Director that plays the Timeline. |

:::tip Play from the start every time
Put [Stop Timeline](./stop-timeline) before this node. It brings the Timeline back to its start.
:::

## See also

- [Pause Timeline](./pause-timeline) and [Stop Timeline](./stop-timeline)
- [On Timeline Finished](/docs/Flow/Nodes/Events/on-timeline-finished) — run something when it ends
