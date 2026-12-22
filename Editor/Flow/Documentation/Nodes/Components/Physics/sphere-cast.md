---
sidebar_position: 2
---

# Sphere Cast

Sweeps a sphere from an origin in a direction and returns details about the first collider it touches. It works like [Physics Raycast](./physics-raycast) with a thick ray, so it doesn't slip through gaps or miss an edge. Use it to check for ground under a player or a wall in front of them.

**Category:** Action / Variable
**Unity reference:** [↗](https://docs.unity3d.com/ScriptReference/Physics.SphereCast.html)

## Inputs

| Port | Type | Description |
|---|---|---|
| origin      | Vector3 | World-space center of the sphere at the start. |
| radius      | Float   | Radius of the sphere. Defaults to 0.5. |
| direction   | Vector3 | Direction the sphere travels. Doesn't need to be normalized. Defaults to straight down. |
| maxDistance | Float   | How far the sphere travels. Defaults to 1. |

## Outputs

| Port | Type | Description |
|---|---|---|
| hit           | Bool       | `true` when the sphere touched a collider. |
| hitGameObject | GameObject | The GameObject of the collider that was hit, or `null` on a miss. |
| collider      | Collider   | The collider that was hit, or `null`. |
| distance      | Float      | How far the sphere travelled before it touched something. |
| normal        | Vector3    | Surface normal at the point of contact. |
| point         | Vector3    | World-space point of contact. |
| rigidBody     | Rigidbody  | The Rigidbody attached to the hit collider, or `null` if it has none. |
| hitTransform  | Transform  | The Transform of the collider that was hit. |

## Inspector parameters

| Field | Type | Description |
|---|---|---|
| layerMask | LayerMask | The layers the sphere can hit. It passes through everything else. Defaults to every layer except Ignore Raycast. |
| queryTriggerInteraction | Enum&lt;QueryTriggerInteraction&gt; | Whether triggers should be detected — `UseGlobal` (project default), `Collide`, or `Ignore`. |

:::warning Start clear of what you want to hit
A collider the sphere already overlaps where it starts is not reported. For a ground check, start the sphere a little above the feet and make `maxDistance` long enough to reach the floor.
:::

:::tip Ground check
Drive the node from [FixedUpdate](/docs/Flow/Nodes/Events/fixed-update), wire the player's position plus a small height into `origin`, and read `hit`. Put the player on its own layer and leave that layer out of `layerMask`, so the sphere doesn't hit the player.
:::

## See also

- [Capsule Cast](./capsule-cast) — sweep a standing shape
- [Physics Raycast](./physics-raycast) — a thin ray
- [Is In Layer Mask](/docs/Flow/Nodes/Logic/is-in-layer-mask) — find out what kind of object was hit
