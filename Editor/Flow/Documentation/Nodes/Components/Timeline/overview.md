---
sidebar_position: 0
sidebar_label: Overview
---

# Timeline Nodes

Timeline nodes control a Unity Timeline from a Flow Graph. Each takes the **Playable Director** that plays the Timeline: the component Unity adds to the GameObject when you create a Timeline on it.

**Unity reference:** [↗](https://docs.unity3d.com/ScriptReference/Playables.PlayableDirector.html)

## Nodes

| Node | Description |
|---|---|
| [Play Timeline](./play-timeline)           | Start it, or go on from where it is. |
| [Pause Timeline](./pause-timeline)         | Freeze it where it is. |
| [Resume Timeline](./resume-timeline)       | Go on after a pause. |
| [Stop Timeline](./stop-timeline)           | End it and go back to the start. |
| [Set Timeline Time](./set-timeline-time)   | Jump to a moment. |
| [Set Timeline Speed](./set-timeline-speed) | Play slower or faster. |
| [Get Timeline Info](./get-timeline-info)   | Read the time, the duration, and whether it is playing. |

To run something when a Timeline ends, use the [On Timeline Finished](/docs/Flow/Nodes/Events/on-timeline-finished) event.

:::tip Start it from your graph
Turn off **Play On Awake** on the Playable Director when a Flow Graph should decide when it starts. Otherwise it also plays as soon as its GameObject becomes active.
:::

:::note What happens at the end
**Wrap Mode** on the Playable Director decides it. *None* stops the Timeline, and what it animated goes back to how it was. *Hold* keeps the last frame. *Loop* starts over.
:::

## See also

- [On Timeline Finished](/docs/Flow/Nodes/Events/on-timeline-finished)
- [Animator nodes](/docs/Flow/Nodes/Components/Animator/overview) — control a single animated character or object
