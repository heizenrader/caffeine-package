---
sidebar_position: 9
---

# Get Material Item

Returns the material at an index in a material list.

**Category:** Variable
**Kind:** Property

## Inputs

| Port | Type | Description |
|---|---|---|
| list  | List&lt;Material&gt; | The list to read from. |
| index | Int                  | Zero-based index to read. |

## Outputs

| Port | Type | Description |
|---|---|---|
| item | Material | The material at `index`. `null` if the index is out of range or the list is unconnected. |

## See also

- [Count Material Items](./count-material-items) — how many there are
- [For Each Material](/docs/Flow/Nodes/Logic/for-each-material) — walk every material instead of one
- [Get Materials](./get-materials) — produce a list from a Renderer
