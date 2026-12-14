# Inventory system

[中文版](InventorySystem.zh.md)

The inventory has weapon and food tabs. Selecting a slot updates the detail card. Opening the detail panel for a weapon also exposes the Equip and Enhance buttons. Enhancement materials appear in that panel, where the player selects how many units of each stack to spend.

## Architecture and data ownership

The inventory uses an MVC-style structure. The panels own screen state and call refresh methods explicitly. Both panels create an `InventoryController` with the same `InventorySlotData.Instance`. They use the controller for operations such as deletion and enhancement, and also read the model directly when drawing details or checking quantities.

| Responsibility | Classes and data |
| --- | --- |
| Item definitions | `PackageTable` is a ScriptableObject containing `PackageTableItem` entries. Each definition supplies an `id`, type, icon and model paths. Materials define `expGain` per unit. Weapons define base damage and damage per level. |
| Owned items | `InventorySlotData.items` contains `InventorySlotItem` instances. Each `uid` identifies one owned weapon or material stack. Its `id` selects the shared definition, `num` holds the quantity, and `exp` determines the level. |
| Inventory operations | `InventoryController` queries by type, deletes selected UIDs, applies weapon EXP and consumes materials. `InventorySlotData` owns the list, looks up definitions, removes entries and saves inventory. |
| Browsing | `InventoryPanel` holds the selected UID and the list marked for deletion. An `InventorySlotView` reports clicks to the panel. `ItemDetailCard` displays the selected item's level, icon and description. |
| Enhancement selection | `ItemDetailPanel.materialUidSelectionPair` maps a material stack's UID to the quantity selected for this enhancement. A `MaterialSlotView` displays the selected quantity from that dictionary and the owned quantity from the inventory item. |

### Class diagram

```mermaid
classDiagram
    direction TB
    InventorySlotView --> InventoryPanel : reports clicks
    InventoryPanel --> ItemDetailCard : refreshes
    ItemDetailPanel --> InventoryPanel : reads selected UID
    ItemDetailPanel --> ItemDetailCard : refreshes
    MaterialSlotView --> ItemDetailPanel : calls TrySelectMaterial
    InventoryPanel --> InventoryController
    ItemDetailPanel --> InventoryController
    ItemDetailPanel --> InventorySlotData : checks stock and saves
    InventoryController --> InventorySlotData
    InventorySlotData "1" o-- "*" InventorySlotItem : owned items
    InventorySlotData --> PackageTable : loads definitions
    PackageTable "1" *-- "*" PackageTableItem : definitions
```

For the main entry points, see the [inventory panel](../Assets/Scripts/UI/Inventory/InventoryPanel.cs), [detail panel](../Assets/Scripts/UI/Inventory/ItemDetailPanel.cs), [controller](../Assets/Scripts/UI/Inventory/InventoryController.cs) and [inventory model](../Assets/Scripts/UI/Inventory/InventorySlotData.cs).

## Weapon enhancement

Opening Enhance rebuilds the material slots and initializes each displayed stack's dictionary entry to zero. On a click, the slot calls `TrySelectMaterial(uid)`. For a displayed stack, the panel reads its current `num` and accepts the click while the selected quantity is below that limit. The slot receives the Boolean result and redraws its counter on success. Switching to Details and back to Enhance rebuilds the list and clears the pending selection.

```mermaid
flowchart TD
    Open["Open Enhance on a weapon"] --> Build["Build slots and initialize selections to zero"]
    Build --> Action{"Player action"}
    Action -->|Click a material| Check{"Selected quantity below stock?"}
    Check -->|Yes| Accept["Increment the dictionary entry and return true"]
    Accept --> Draw["Slot redraws selected / owned"]
    Draw --> Action
    Check -->|No| Reject["Return false"]
    Reject --> Action
    Action -->|Confirm| Exp["Controller sums quantity × EXP per unit and adds weapon EXP"]
    Exp --> Spend["Consume selected units and remove depleted stacks"]
    Spend --> Slots["Rebuild slots and selection counts from remaining stacks"]
    Slots --> Details["Refresh level and weapon detail card"]
    Details --> Save["Save inventory to PlayerPrefs"]
```

`ItemDetailPanel.ConfirmEnhance()` calls `InventoryController.ConfirmWeaponEnhance()` first, then `ConsumeMaterials()`. After consumption, the panel creates slots for the stacks that still exist and sets each selection to zero. Weapon level is calculated as `1 + floor(exp / 2000)`. [Material click handler](../Assets/Scripts/UI/Inventory/MaterialSlotView.cs) · [Item definitions and EXP values](../Assets/Resources/TableData/PackageTable.asset)

For example, start with a weapon at 0 EXP, five Enhancement Ore and one Fine Enhancement Ore. Select two of the first stack and one of the second. The slots show `2/5` and `1/1`. Confirming grants `2 × 400 + 1 × 2000 = 2800` EXP, raising the weapon to level 2. The first slot now shows `0/3`, and the depleted Fine Enhancement Ore slot disappears.

## Saving and related systems

`LoadInventory()` reuses the in-memory list once initialized. On the first load it uses `PlayerSaveManager.CurrentSave.inventory` if the player save has loaded. Otherwise it reads the local `InventorySaveData` key from PlayerPrefs or starts with an empty list. `SaveInventory()` writes the current inventory to that key. [Inventory model](../Assets/Scripts/UI/Inventory/InventorySlotData.cs)

Single and ten-pull wishes add owned weapons through `InventorySlotData`. Equipping passes the selected item to `WeaponController`, which attaches the model to the character and uses the owned item's level when calculating damage. [Wish panel](../Assets/Scripts/UI/WishPanel.cs) · [Weapon controller](../Assets/Scripts/Weapon/WeaponController.cs)

## Open issues

- [ ] Deleting the last weapon leaves its UID selected. The subsequent detail refresh tries to read the deleted item. Clear the selection and disable the detail action when the weapon list is empty.
- [ ] Closing food details refreshes the weapon tab and then restores the food UID. Restore the food tab and its selected item together so the list and detail card agree.
