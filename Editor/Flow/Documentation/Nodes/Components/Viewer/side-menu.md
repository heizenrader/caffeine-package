---
sidebar_position: 1
---

# Side Menu

Opens or closes the viewer's side menu. Use it to programmatically show or hide the side menu UI from a Flow Graph — for example, opening it at the start of a step that needs the user's attention there, or closing it when entering an immersive sequence.

**Category:** Action / Variable

## Inputs

| Port | Type | Description |
|---|---|---|
| open | Bool | `true` to open the side menu, `false` to close it. |

## Outputs

| Port | Type | Description |
|---|---|---|
| isOpen | Bool | Whether the side menu is open now, including when the learner opened or closed it themselves. Viewer versions older than the [On Side Menu Opened](/docs/Flow/Nodes/Events/on-side-menu-opened) event report only what Side Menu nodes set. |

:::note Where the menu is
The learner sees the side menu on desktop, phone and tablet. The VR viewer has no side menu for the learner, but the open/closed state is still there: in VR, `isOpen` and the side menu events follow only what Side Menu nodes in the course set. On phones, an attachment, the labels view or the players list can slide the menu away for a moment; `isOpen` keeps reporting the menu as it was.
:::

:::tip React when the learner opens or closes it
Use [On Side Menu Opened](/docs/Flow/Nodes/Events/on-side-menu-opened) and [On Side Menu Closed](/docs/Flow/Nodes/Events/on-side-menu-closed) instead of polling `isOpen`.
:::

## See also

- [On Side Menu Opened](/docs/Flow/Nodes/Events/on-side-menu-opened)
- [On Side Menu Closed](/docs/Flow/Nodes/Events/on-side-menu-closed)
- [Camera Rotation](/docs/Flow/Nodes/Components/Camera/camera-rotation)
