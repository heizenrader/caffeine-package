---
sidebar_position: 19
---

# Is In Layer Mask

Checks whether a GameObject is on one of the layers you pick, and tells you which layer it is on. Use it to treat surfaces differently, for example to let the player climb only what is on a Climbable layer.

**Category:** Logic
**Kind:** Pure data / Predicate

## Inputs

| Port | Type | Description |
|---|---|---|
| gameObject | GameObject | The object to check. |

## Outputs

| Port | Type | Description |
|---|---|---|
| isInMask | Bool | `true` if the object is on one of the layers picked in `layerMask`. `false` if there is no object. |
| layer    | Int  | The number of the layer the object is on (0 to 31). -1 if there is no object. |

## Inspector parameters

| Field | Type | Description |
|---|---|---|
| layerMask | LayerMask | The layers to check for. Pick as many as you need from the dropdown. |

:::tip Checking what a cast hit
Wire `hitGameObject` from [Sphere Cast](/docs/Flow/Nodes/Components/Physics/sphere-cast), [Capsule Cast](/docs/Flow/Nodes/Components/Physics/capsule-cast) or [Physics Raycast](/docs/Flow/Nodes/Components/Physics/physics-raycast) into `gameObject` to find out what kind of surface it was. If you only ever care about some layers, set the cast's own `layerMask` instead, and it passes through everything else.
:::

## See also

- [Branch](./branch) — act on the answer
- [Sphere Cast](/docs/Flow/Nodes/Components/Physics/sphere-cast)
- [Compare Tag](/docs/Flow/Nodes/Components/GameObject/compare-tag) — tell objects apart by tag
