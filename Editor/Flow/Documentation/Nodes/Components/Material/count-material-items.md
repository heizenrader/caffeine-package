---
sidebar_position: 10
---

# Count Material Items

Returns the number of materials in a material list.

**Category:** Variable
**Kind:** Property

## Inputs

| Port | Type | Description |
|---|---|---|
| list | List&lt;Material&gt; | The list to count. |

## Outputs

| Port | Type | Description |
|---|---|---|
| count | Int | The number of materials. Returns 0 if the input is null or unconnected. |

## See also

- [Get Materials](./get-materials) — has its own `count` for the materials on a Renderer
- [Get Material Item](./get-material-item) — read one material by index
- [Material List](/docs/Flow/Nodes/Variables/material-list) — a list you fill yourself
