---
sidebar_position: 22
---

# On Timeline Finished

Fires when a Timeline plays to its end. Use it to go on once an animated sequence is over: show the next instruction, unlock a button, or load the next step.

**Category:** Event
**Component / Source:** Playable Director

## Inputs

| Port | Type | Description |
|---|---|---|
| Enabled  | Bool             | When `false`, the event will not fire. |
| director | PlayableDirector | The Playable Director that plays the Timeline. |

## Outputs

| Port | Type | Description |
|---|---|---|
| Flow | Flow | Kicks once each time the Timeline reaches its end. |

## Notes & gotchas

| Wrap Mode on the Playable Director | When it fires |
|---|---|
| None | When the Timeline ends. |
| Hold | When it reaches its last frame. |
| Loop | Never: a looping Timeline has no end. |

:::note Stopping isn't finishing
The event doesn't fire when the Timeline is stopped before its end, for example with [Stop Timeline](/docs/Flow/Nodes/Components/Timeline/stop-timeline).
:::

## See also

- [Play Timeline](/docs/Flow/Nodes/Components/Timeline/play-timeline)
- [Timeline nodes](/docs/Flow/Nodes/Components/Timeline/overview)
