---
sidebar_position: 3
---

# Capsule Cast

Sweeps a capsule in a direction and returns details about the first collider it touches. A capsule is close to the shape of a standing person, so use it to find out whether there is room to move: a wall at knee height and a beam at head height both count.

**Category:** Action / Variable
**Unity reference:** [↗](https://docs.unity3d.com/ScriptReference/Physics.CapsuleCast.html)

## Inputs

| Port | Type | Description |
|---|---|---|
| point1      | Vector3 | World-space center of the round end at one end of the capsule. |
| point2      | Vector3 | World-space center of the round end at the other end. |
| radius      | Float   | Radius of the capsule. Defaults to 0.5. |
| direction   | Vector3 | Direction the capsule travels. Doesn't need to be normalized. Defaults to straight down. |
| maxDistance | Float   | How far the capsule travels. Defaults to 1. |

## Outputs

| Port | Type | Description |
|---|---|---|
| hit           | Bool       | `true` when the capsule touched a collider. |
| hitGameObject | GameObject | The GameObject of the collider that was hit, or `null` on a miss. |
| collider      | Collider   | The collider that was hit, or `null`. |
| distance      | Float      | How far the capsule travelled before it touched something. |
| normal        | Vector3    | Surface normal at the point of contact. |
| point         | Vector3    | World-space point of contact. |
| rigidBody     | Rigidbody  | The Rigidbody attached to the hit collider, or `null` if it has none. |
| hitTransform  | Transform  | The Transform of the collider that was hit. |

## Inspector parameters

| Field | Type | Description |
|---|---|---|
| layerMask | LayerMask | The layers the capsule can hit. It passes through everything else. Defaults to every layer except Ignore Raycast. |
| queryTriggerInteraction | Enum&lt;QueryTriggerInteraction&gt; | Whether triggers should be detected — `UseGlobal` (project default), `Collide`, or `Ignore`. |

:::tip Placing the two points
The points are the centers of the round ends, not the tips. For a person 1.8 m tall with a radius of 0.3, standing at a position, use that position plus 0.3 m up for `point1` and plus 1.5 m up for `point2`.
:::

:::warning Start clear of what you want to hit
A collider the capsule already overlaps where it starts is not reported. If the capsule reaches the floor, raise `point1` a little so it doesn't touch it.
:::

## See also

- [Sphere Cast](./sphere-cast) — sweep a ball
- [Physics Raycast](./physics-raycast) — a thin ray
- [Is In Layer Mask](/docs/Flow/Nodes/Logic/is-in-layer-mask) — find out what kind of object was hit
