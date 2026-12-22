---
sidebar_position: 8
---

# Get Materials

Returns every Material on a Renderer as a list, and how many there are. Use it when an object has more than one material and you want to change all of them, for example to fade the whole object.

**Category:** Variable
**Kind:** Property

## Inputs

| Port | Type | Description |
|---|---|---|
| renderer | Renderer | The Renderer to read from. |

## Outputs

| Port | Type | Description |
|---|---|---|
| materials | List&lt;Material&gt; | The renderer's materials, in slot order. `null` if the renderer is null. |
| count     | Int                  | How many material slots the renderer has. 0 if the renderer is null. |

:::tip Fade a whole object
Wire `materials` into [For Each Material](/docs/Flow/Nodes/Logic/for-each-material), and `item` from there into [Set Material Color](./set-material-color) with a color whose alpha goes down. Every material on the object fades, however many it has.

Fading only shows on materials set to a transparent mode. On an opaque material the alpha is ignored and the object stays solid.
:::

:::note Only this object changes
The materials in the list belong to this one object. Changing them leaves other objects that use the same material as they were.
:::

:::warning `materials` is null in the editor (not in play mode)
To prevent leaking instanced materials into the saved scene, the list is only filled at runtime, as with [Get Material](./get-material). `count` works in both.
:::

## See also

- [For Each Material](/docs/Flow/Nodes/Logic/for-each-material) — do something with every material
- [Get Material Item](./get-material-item) — read one material from the list
- [Get Material](./get-material) — read one slot of a Renderer
