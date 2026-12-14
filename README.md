# ACT

[项目视频（抖音）](https://v.douyin.com/HaNwPpy2teU/)

## 文档

- [项目总体介绍（中文）](Docs/ProjectOverview.zh.md)
- [Project Overview](Docs/ProjectOverview.md)
- [UI 框架（中文）](Docs/UIFramework.zh.md)
- [UI Framework](Docs/UIFramework.md)
- [玩家攻击状态（中文）](Docs/PlayerAttackState.zh.md)
- [Player Attack State](Docs/PlayerAttackState.md)
- [背包系统（中文）](Docs/InventorySystem.zh.md)
- [Inventory System](Docs/InventorySystem.md)

## 开发日志

### 2026-12-14

- Implement Virtual Grid in inventory panel, dynamically update slot positions and item data based on the current scroll offset.
- Cache inventory sprites by image path and reuse existing sprites to reduce repeated resource loading.
- Introduce three inventory scroll modes for performance comparison: Original, Pooled, and Virtual. [Document benchmark results and Unity Profiler screenshots.](Docs/InventoryScrollBenchmark.md)

### 2026-12-06

- Move inventory methods from GameManager to InventorySlotData
- FIX: removing empty material method not working in enhance panel.
- Moved material selection counts out of individual slots and into a dictionary on the weapon detail panel. Each click checks the selected count against the quantity in the inventory before adding one.
- The panel returns the result of each click to the material slot. On success, the slot refreshes its selected and owned quantities.
- On confirmation, the inventory controller calculates the total EXP gain, applies it to the weapon, and consumes the selected materials. The panel rebuilds the slots and selection dictionary from the remaining inventory, so depleted stacks disappear. It then refreshes the weapon level and detail card.
- The Enhance button now appears only for weapons.

- [ ] Handle deletion of the last weapon. Clear the selected UID and disable the detail action when the weapon list becomes empty.
- [ ] Restore the food tab and its selected item when closing food details. The inventory currently switches to the weapon list while the detail card still shows the food.

### 2026-12-03

- Add player dead state.
- Forgot to initialize `PlayerDeadState` in state machine, fixed.
- Add enemy dead state. Enemy no longer moves after death.
- Combine prefabs folder.

- [ ] Remove `ComboState` number in `PlayerControl`.
- [ ] Remove `isDead` and death animation variable in `EnemyControl`.

### 2026-12-02

- Replace enemy zombie model with skeleton. Animations does not match previous bones.
- Use Codex to polish the style of buttons in main and weapon enhance menu.

### 2026-11-30

- MVC Inventory
- After loading save, inventory and player position loaded but all values are zero.
- After investigation, get/set attribute does not work for Json deserialization.

### 2026-11-29

- Load inventory data from database. Debug print current inventory items, turn into sql command with AI to migrate into MySQL database.

In Unity, a coroutine allows us to divide a process into several steps. We use `StartCoroutine` to start it, and `yield return` to pause the execution until a certain condition is met.

A coroutine doesn't run on a separate thread. It allows the main thread to continue handling other tasks while the coroutine is waiting.

In my project, after the player logs in, I use a coroutine to load the save data from the server. I wait for the loading process to finish before switching to the game scene. The save data is stored in a persistent `PlayerSaveManager`, so it can be accessed by other systems in the game scene. This ensures that the player's data is ready before the game starts.

### 2026-11-24

- Static Batching for map

### 2026-11-11

- Add quest tracker panel on game HUD.
  - Unity does not guarantee that `Awake()` on one `GameObject` will always execute before `OnEnable()` on another `GameObject`. However, for all enabled objects in a scene, both `Awake()` and `OnEnable()` will complete before the first `Start()` is executed.

### 2026-10-24

- Connect dialogue and quest modules.
  - `NextLine` button needs the image component to receive clicking ray.

### 2026-10-22

- Add `CameraTarget` to Player, adjust Cinemachine

### 2026-10-18

- Add material selection functions

### 2026-10-17

- Standardize Naming

### 2026-10-16

- Add weapon enhance material selection function
- UI animation inversed when timescale is 0. `Prefabs` → `Panels` → `Inventory` → `InventorySlotUI` → animators, change **Update Mode** to **Unscaled Time**.

