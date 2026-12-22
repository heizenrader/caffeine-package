---
sidebar_position: 16
---

# Material List

A list of materials you can fill in the inspector, change at runtime, and go through with [For Each Material](/docs/Flow/Nodes/Logic/for-each-material). Reach for it when you want to choose the materials yourself, such as a set of finishes to swap between, rather than read them off one object with [Get Materials](/docs/Flow/Nodes/Components/Material/get-materials).

**Category:** Variable
**Kind:** Variable accessor (collection)

## Inputs

| Port | Type | Description |
|---|---|---|
| inputList | List&lt;Material&gt; | When connected, the connected list replaces the current contents on each kick. When unconnected, the inspector list is used. |

## Outputs

| Port | Type | Description |
|---|---|---|
| list | List&lt;Material&gt; | The current list contents. |

## Inspector parameters

| Field | Type | Description |
|---|---|---|
| List | List&lt;Material&gt; | The list contents. Edit directly in the inspector to add, remove, or reorder materials. Runtime kicks may overwrite this list when `inputList` is connected. |

:::warning These are the materials themselves
A material you drag into the list is the one in your project, not a copy. Changing it, for example with [Set Material Color](/docs/Flow/Nodes/Components/Material/set-material-color), changes **every** object that uses it, and in the editor the change stays after you leave play mode. To change only one object, read its materials with [Get Materials](/docs/Flow/Nodes/Components/Material/get-materials).
:::

## See also

- [For Each Material](/docs/Flow/Nodes/Logic/for-each-material)
- [Get Materials](/docs/Flow/Nodes/Components/Material/get-materials) — the materials on an object
- [Get Material Item](/docs/Flow/Nodes/Components/Material/get-material-item) and [Count Material Items](/docs/Flow/Nodes/Components/Material/count-material-items)
