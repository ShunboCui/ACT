# 背包系统

[English](InventorySystem.md)

背包主界面按武器和食物分栏。点击格子会更新详情卡，打开武器详情还能看到“装备”和“强化”按钮。强化材料显示在强化页，玩家可以分别选择每组材料要消耗的数量。

## 架构与数据归属

背包采用 MVC 风格。面板保存界面状态，并在操作后显式调用刷新方法。`InventoryPanel` 和 `ItemDetailPanel` 各自创建 `InventoryController`，两者都使用同一个 `InventorySlotData.Instance`。删除、强化等操作经由 Controller 执行，面板在显示详情或检查材料库存时也会直接读取模型。

| 职责 | 类与数据 |
| --- | --- |
| 物品配置 | `PackageTable` 是 ScriptableObject，包含多条 `PackageTableItem`。每条配置定义物品的 `id`、类型、图标和模型路径。材料的 `expGain` 表示每份提供的经验，武器配置定义基础伤害和每级伤害增量。 |
| 玩家持有的物品 | `InventorySlotData.items` 保存 `InventorySlotItem` 实例。`uid` 标识玩家持有的一把武器或一组材料，`id` 指向共享配置，`num` 是持有数量，`exp` 决定等级。 |
| 背包操作 | `InventoryController` 负责按类型查询、按选中的 UID 删除物品、给武器加经验和扣除材料。`InventorySlotData` 持有物品列表，提供查配置、移除条目和存档的方法。 |
| 背包浏览 | `InventoryPanel` 保存当前选中的 UID 和待删除的 UID 列表。`InventorySlotView` 把点击传给面板，`ItemDetailCard` 显示选中物品的等级、图标和说明。 |
| 强化选材 | `ItemDetailPanel.materialUidSelectionPair` 以材料组的 UID 为键，记录本次强化已选的份数。`MaterialSlotView` 从字典读取已选数，从背包物品读取持有数。 |

### 类图

```mermaid
classDiagram
    direction TB
    InventorySlotView --> InventoryPanel : 上报点击
    InventoryPanel --> ItemDetailCard : 刷新
    ItemDetailPanel --> InventoryPanel : 读取选中 UID
    ItemDetailPanel --> ItemDetailCard : 刷新
    MaterialSlotView --> ItemDetailPanel : 调用 TrySelectMaterial
    InventoryPanel --> InventoryController
    ItemDetailPanel --> InventoryController
    ItemDetailPanel --> InventorySlotData : 查库存与存档
    InventoryController --> InventorySlotData
    InventorySlotData "1" o-- "*" InventorySlotItem : 持有物品
    InventorySlotData --> PackageTable : 加载配置
    PackageTable "1" *-- "*" PackageTableItem : 配置条目
```

主要入口见[背包面板](../Assets/Scripts/UI/Inventory/InventoryPanel.cs)、[物品详情面板](../Assets/Scripts/UI/Inventory/ItemDetailPanel.cs)、[背包控制器](../Assets/Scripts/UI/Inventory/InventoryController.cs)和[背包模型](../Assets/Scripts/UI/Inventory/InventorySlotData.cs)。

## 武器强化

打开强化页时，面板重建材料格子，并将每个格子对应的字典值初始化为 0。点击格子会调用 `TrySelectMaterial(uid)`。面板读取这组材料当前的 `num`，已选数小于库存时才在字典中加一。格子收到布尔返回值，成功时刷新数量文本。从详情页切回强化页会重建列表，并清空本次选择。

```mermaid
flowchart TD
    Open["打开武器强化页"] --> Build["创建材料格子，将已选数设为 0"]
    Build --> Action{"玩家操作"}
    Action -->|点击材料| Check{"已选数小于库存？"}
    Check -->|是| Accept["字典中对应的数量加一，返回 true"]
    Accept --> Draw["格子刷新已选数 / 持有数"]
    Draw --> Action
    Check -->|否| Reject["返回 false"]
    Reject --> Action
    Action -->|确认强化| Exp["控制器汇总所选份数 × 单份经验，给武器加经验"]
    Exp --> Spend["扣除所选份数，移除耗尽的材料组"]
    Spend --> Slots["根据剩余库存重建格子与选择字典"]
    Slots --> Details["刷新等级和武器详情卡"]
    Details --> Save["将背包保存到 PlayerPrefs"]
```

`ItemDetailPanel.ConfirmEnhance()` 先调用 `InventoryController.ConfirmWeaponEnhance()` 给武器加经验，再调用 `ConsumeMaterials()` 扣料。扣料完成后，面板为剩余的材料组生成格子，并将已选数重置为 0。武器等级按 `1 + floor(exp / 2000)` 计算。[材料点击处理](../Assets/Scripts/UI/Inventory/MaterialSlotView.cs) · [物品与经验配置](../Assets/Resources/TableData/PackageTable.asset)

例如，一把武器初始经验为 0，背包里有 5 份 Enhancement Ore 和 1 份 Fine Enhancement Ore。分别选中 2 份和 1 份时，格子显示 `2/5` 和 `1/1`。确认后武器获得 `2 × 400 + 1 × 2000 = 2800` 点经验，升到 2 级。第一格显示 `0/3`，第二种材料耗尽，对应格子消失。

## 存档与关联系统

`LoadInventory()` 优先复用已初始化的内存列表。首次加载时，如果玩家存档已经就绪，就读取 `PlayerSaveManager.CurrentSave.inventory`。否则读取 PlayerPrefs 的 `InventorySaveData`，本地也没有记录时创建空列表。`SaveInventory()` 将当前背包写入同一个本地键。[背包模型](../Assets/Scripts/UI/Inventory/InventorySlotData.cs)

抽卡界面的单抽和十连通过 `InventorySlotData` 将武器加入背包。点击装备时，详情页把选中的物品实例交给 `WeaponController`，由它把模型挂到角色身上，并在计算伤害时读取这把武器的等级。[抽卡面板](../Assets/Scripts/UI/WishPanel.cs) · [武器控制器](../Assets/Scripts/Weapon/WeaponController.cs)

## 待办问题

- [ ] 删除最后一把武器后，选中 UID 仍指向已删除的物品，刷新详情会产生空引用。武器列表为空时应清除选中项，并禁用详情入口。
- [ ] 关闭食物详情后，背包先刷新武器页，又恢复食物 UID，导致列表和详情卡显示不同分类。返回时应一起恢复食物页签及其中的选中项。
