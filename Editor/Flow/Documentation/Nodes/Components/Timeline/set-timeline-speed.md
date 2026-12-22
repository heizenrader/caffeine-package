---
sidebar_position: 6
---

# Set Timeline Speed

Plays a Timeline slower or faster.

**Category:** Action

## Inputs

| Port | Type | Description |
|---|---|---|
| director | PlayableDirector | The Playable Director that plays the Timeline. |
| speed | Float | 1 is normal, 0.5 is half speed, 2 is twice as fast. 0 freezes it. A Timeline can't play backwards, so a negative speed is taken as 0. Defaults to 1. |

:::note The speed lasts until it stops
When the Timeline stops, at its end or with [Stop Timeline](./stop-timeline), its speed goes back to 1. Set the speed again each time you play it.
:::

## See also

- [Play Timeline](./play-timeline)
- [Pause Timeline](./pause-timeline)
