---
sidebar_position: 23
---

# Hover Event

Fires when the user points at the GameObject's collider without selecting it — with the laser in VR, or the mouse on PC. Use it to show an outline, a hint or a label before the user makes a choice.

**Category:** Event
**Component / Source:** Built-in (requires a collider on the GameObject)

## Inputs

| Port | Type | Description |
|---|---|---|
| Enabled  | Bool     | When `false`, the event will not fire. |
| collider | Collider | The collider to watch. If left unconnected, defaults to the collider configured on the inspector field. |

## Outputs

| Port | Type | Description |
|---|---|---|
| Flow | Flow | Kicks when the moment picked in `eventType` happens on the collider. |

## Inspector parameters

| Field | Type | Description |
|---|---|---|
| eventType | Enum&lt;HoverEventType&gt; | Which moment to fire on: `OnHoverEnter` (the pointer arrives), `OnHoverExit` (it leaves), or `OnHoverStay` (every frame while it is there). Defaults to `OnHoverEnter`. |

## Notes & gotchas

:::tip Show and hide
Use two Hover Events on the same collider: `OnHoverEnter` to turn the outline on, and `OnHoverExit` to turn it off.
:::

:::note Both hands
When both lasers point at the object, it counts as one hover: enter fires when the first one arrives, and exit when the last one leaves.
:::

:::warning Phones and tablets have no hover
A finger is only there while it touches. Don't hide anything the learner needs behind a hover: show it on [Select Event](./select-event) too.
:::

:::note Objects that turn off
If the object is disabled while the user points at it, `OnHoverExit` doesn't fire. Turn the outline off yourself when you disable the object.
:::

## See also

- [Select Event](./select-event) — the user clicks or selects it
