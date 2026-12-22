---
sidebar_position: 11.8
---

# On Side Menu Closed

Fires each time the viewer's side menu closes: when the learner closes it, when a [Side Menu](/docs/Flow/Nodes/Components/Viewer/side-menu) node closes it, or when the learner enters AR on a phone or tablet. Setting the menu to the state it already has fires nothing.

**Category:** Event (Viewer)

## Inputs

| Port | Type | Description |
|---|---|---|
| Enabled | Bool | When `false`, the event will not fire. Defaults to `true`. |

## Outputs

| Port | Type | Description |
|---|---|---|
| Flow | Flow | Kicks each time the side menu closes. |

:::tip Pair with On Side Menu Opened
Use it to take back the space the menu frees — widen a view, move a panel back, resume something you paused in [On Side Menu Opened](./on-side-menu-opened).
:::

:::note Where it fires
- **Desktop, phone and tablet:** when the learner closes the menu, when a Side Menu node closes it, and on phones and tablets when the learner enters AR.
- **VR:** there is no side menu for the learner, so it fires only when a Side Menu node in the course closes it.

While an attachment, the labels view or the players list is up, the menu slides away for a moment. That isn't the menu closing, and neither event fires. On phones the viewer sometimes opens the menu by itself; see [On Side Menu Opened](./on-side-menu-opened).
:::

## See also

- [On Side Menu Opened](./on-side-menu-opened)
- [Side Menu](/docs/Flow/Nodes/Components/Viewer/side-menu)
