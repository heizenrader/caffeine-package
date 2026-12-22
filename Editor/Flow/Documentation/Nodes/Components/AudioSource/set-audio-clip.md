---
sidebar_position: 2
---

# Set Audio Clip

Sets the Audio Clip on an Audio Source. Use one Audio Source for several sounds, such as a narration line for each step, and choose the clip from your graph.

**Category:** Action
**Unity reference:** [↗](https://docs.unity3d.com/ScriptReference/AudioSource-clip.html)

## Inputs

| Port | Type | Description |
|---|---|---|
| audiosource | AudioSource | The Audio Source to change. |
| clip        | AudioClip   | The clip to give it. Leave it empty to clear the clip. |

:::tip Play it afterwards
Setting a clip doesn't play it. Wire `exit` into AudioSource Play to hear it, also when the Audio Source was already playing another clip.
:::

## See also

- [AudioSource nodes](./overview) — play, pause and stop
