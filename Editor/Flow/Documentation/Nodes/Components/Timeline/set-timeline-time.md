---
sidebar_position: 5
---

# Set Timeline Time

Jumps a Timeline to a moment. It works while the Timeline plays, when it is paused, and before it starts: the scene shows that moment right away, and the Timeline plays only if it was already playing.

**Category:** Action
**Unity reference:** [↗](https://docs.unity3d.com/ScriptReference/Playables.PlayableDirector-time.html)

## Inputs

| Port | Type | Description |
|---|---|---|
| director | PlayableDirector | The Playable Director that plays the Timeline. |
| time | Float | The moment to jump to, in seconds from the start. A negative time is taken as 0. |

:::tip Let the learner scrub
Drive this node from a slider to let the learner move through the Timeline by hand. Multiply the slider's value (0 to 1) by `duration` from [Get Timeline Info](./get-timeline-info).
:::

## See also

- [Play Timeline](./play-timeline) — play on from that moment
- [Get Timeline Info](./get-timeline-info)
