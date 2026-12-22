---
sidebar_position: 7
---

# Get Timeline Info

Returns where a Timeline is, how long it is, and whether it is playing.

**Category:** Variable
**Kind:** Property

## Inputs

| Port | Type | Description |
|---|---|---|
| director | PlayableDirector | The Playable Director that plays the Timeline. |

## Outputs

| Port | Type | Description |
|---|---|---|
| time      | Float | Seconds from the start. 0 when it is stopped. |
| duration  | Float | Length of the Timeline in seconds. |
| isPlaying | Bool  | `true` while it plays. `false` when it is paused, stopped, or holding its last frame. |

Without a director, the outputs are 0, 0 and `false`.

:::tip Progress bar
Divide `time` by `duration` to get a value from 0 to 1 for a slider or a fill image.
:::

## See also

- [Set Timeline Time](./set-timeline-time)
- [On Timeline Finished](/docs/Flow/Nodes/Events/on-timeline-finished) — know the moment it ends
