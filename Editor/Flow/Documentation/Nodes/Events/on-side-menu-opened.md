---
sidebar_position: 11.7
---

# On Side Menu Opened

Fires each time the viewer's side menu opens: when the learner opens it, when a [Side Menu](/docs/Flow/Nodes/Components/Viewer/side-menu) node opens it, or when the viewer opens it by itself on a phone or tablet (see below). Setting the menu to the state it already has fires nothing.

**Category:** Event (Viewer)

## Inputs

| Port | Type | Description |
|---|---|---|
| Enabled | Bool | When `false`, the event will not fire. Defaults to `true`. |

## Outputs

| Port | Type | Description |
|---|---|---|
| Flow | Flow | Kicks each time the side menu opens. |

:::tip Pair with On Side Menu Closed
Use it to make room for the menu — move a panel the menu now covers, or pause something the learner can no longer see well — and undo it in [On Side Menu Closed](./on-side-menu-closed).
:::

:::note Where it fires
- **Desktop, phone and tablet:** when the learner opens the menu or a Side Menu node opens it. On phones and tablets, also when the viewer opens it by itself.
- **VR:** there is no side menu for the learner, so it fires only when a Side Menu node in the course opens it.

On phones and tablets the viewer opens the menu by itself, and this event fires if it was closed:

- in portrait, at the start of every step;
- in portrait, when an attachment or the labels view closes;
- in either orientation, when the players list closes.

While an attachment, the labels view or the players list is up, the menu slides away for a moment. That isn't the menu closing, and neither event fires.
:::

## See also

- [On Side Menu Closed](./on-side-menu-closed)
- [Side Menu](/docs/Flow/Nodes/Components/Viewer/side-menu)
