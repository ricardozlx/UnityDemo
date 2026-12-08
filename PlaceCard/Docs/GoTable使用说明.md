# GoTable 使用说明

GoTable 用「节点命名约定」代替 `transform.Find("a/b/c")` 的字符串硬编码：
C# 侧把节点与组件序列化成一张表，Lua 侧用 `GetGoTable` 在运行时取回一张组件表，
并由生成器产出 EmmyLua 注解，让 Lua 代码对 UGUI / TMP 也有字段和方法补全。

---

## 0. 使用约定

- GoTable **只挂在预制体资产（.prefab）上**；不支持普通场景对象和场景实例。
- 场景对象、场景实例、嵌套预制体：Inspector 正常显示节点列表，只把刷新/生成按钮置灰；请到对应的预制体资产操作。
- 编辑入口是 **Prefab Mode**（或 Project 里的 prefab 资产）；保存自动刷新 + 自动更新 Lua 也只覆盖 Prefab Mode 的保存。
- 预制体可以嵌套别的预制体，但**嵌套预制体约定不做任何修改**：
  外层扫描到嵌套预制体实例根就停止，不进入其内部、不自动补 GoTable、不刷新、不生成 Lua。
  需要改嵌套预制体时，单独打开那个嵌套预制体资产。

---

## 1. 命名规则

```text
前缀_组件别名_字段名
```

| 前缀 | 示例 | 含义 |
|---|---|---|
| `$` | `$_image_headIcon` | 导出该节点上的组件，**继续**向下扫描子节点 |
| `@` | `@_trans_activity` | 导出该节点上的组件，**停止**下钻；节点上挂 `GoTable`，子树归它自己的表 |

规则：

- 需要被 GoTable 引用的组件，节点名必须加 `@` / `$` 前缀；不加前缀的节点不进入 GoTable。
- `@` 节点必须挂 `GoTable`；漏挂时刷新/保存会自动补一个。
- 组件别名与全称的对应关系见 [GoTable 组件别名表](GoTable组件别名表.md)。
- 组件别名不区分大小写，写进 Lua 表时统一转成小写。
- 字段名使用 **camelCase**，例如 `headIcon`、`activity`、`title`。
- **禁止用数字命名**：节点名、组件别名、字段名都不要出现数字。
- 字段名不需要再带组件类型前缀，类型由中间的别名表达。

示例：

```text
@_trans_activity
$_image_headIcon
$_text_title
@_rect_content
```

> 组件别名表当前是待填写版本；填写完成后会同步更新 `GoTableTypeRegistry`。

---

## 2. 扫描范围

以挂 `GoTable` 的节点为根：

1. **根节点自身**：如果根节点名带 `@` / `$` 前缀，同样会导出；不带前缀的窗口根节点不导出（`self.transform` 本来就能拿到）。
2. **所有 `$` 节点**：导出后继续向下扫描，因此 `$` 可以嵌套多层普通节点。
3. **每条分支上遇到的第一个 `@` 节点**：导出到父表后停止下钻，再往里属于那个 `@` 节点自己的 `GoTable`。
4. **嵌套预制体实例根**：只作为边界，不进入其内部；如果它名字带 `@` / `$`，只读取该节点本身，不补 GoTable、不刷新。

```text
BagView                     (GoTable，根节点无前缀，不导出自己)
├── $_image_bg              -> image_bg
├── @_rect_content          -> rect_content（并停止；它的子节点归 Content 自己的表）
│   ├── $_text_title        -> 出现在 Content 的表里
│   └── $_button_ok         -> 出现在 Content 的表里
├── $_text_tips             -> text_tips
└── ItemCell                (挂 GoTable 但没有 @ 前缀：是边界，父表不导出)
    └── $_image_icon        -> 出现在 ItemCell 自己的表里
```

注意：

- 无前缀但挂了 `GoTable` 的嵌套节点是「表边界」：父表既不导出也不下钻。
- `$` 节点上同时挂 `GoTable` 也按边界处理，它的子树不再属于父表。

---

## 3. 表名

自动表名规则：从**当前预制体根**开始（例如页面预制体的 `UIHome`；根没挂 GoTable 时也会把根名作为前缀），把每一级 GoTable 节点的字段名/节点名转成帕斯卡命名，用 `_` 连接，最后追加 `GoTable`。GoTable 只用于预制体资产，所以正常情况下根就是当前打开的 prefab 根。

| 节点层级 | 自动表名 |
|---|---|
| `UIHome`（Prefab 根） | `UIHomeGoTable` |
| `UIHome / @_rect_content` | `UIHome_ContentGoTable` |
| `UIHome` 作为嵌套页面预制体（在 UIHome 自己的 Prefab Mode 生成） | `UIHomeGoTable`（不会带上外层 MainView） |
| `BagView / @_rect_itemCell` | `BagView_ItemCellGoTable` |

为什么带前缀：项目的 Lua CustomLoader 只按**文件名**取模块，不同目录的同名文件会互相覆盖。把视图根名拼进表名可以保证全局唯一。

- 可在 Inspector 的「表名覆盖」里手动改名；改完重新生成即可。
- 批量生成时会检查表名冲突，冲突的表会被拒绝并报错。
- 生成文件路径：`Assets/LuaScripts/UI/GoTable/<表名>.lua`。
- 页面预制体被别的界面嵌套时，表名仍锚定在它自己的 prefab 根（`UIHome`），不会变成 `MainView_UIHomeGoTable`；嵌套预制体本身不在父 prefab 里处理，单独打开它生成。

---

## 4. 编辑器工作流

1. 按约定给节点命名、挂组件；`@` 节点没挂 `GoTable` 也会自动补。
2. 选中根节点，在 Inspector 里点 **刷新节点列表**（或菜单 `Tools/GoTable/刷新选中`）。
3. 改完预制体后，再点一次刷新；节点列表会显示：
   - 每个节点的前缀、Lua 字段名、组件类型、相对路径；
   - `失效`：节点或组件丢了；
   - `待刷新`：节点名改过，但表里还是旧字段；
   - 层级内还有几个嵌套 GoTable。
4. 点 **生成 Lua**（或 `Tools/GoTable/生成选中`）。生成前会自动刷新一次，保证文件对应当前预制体。
5. 需要单独检查配置时，用 `Tools/GoTable/检查选中`，错误/警告会打到 Console，不会修改数据。

> 「刷新节点列表」支持 Undo；Prefab Mode 会正确标脏。只支持预制体资产（Prefab Mode 或 Project 里的 prefab），场景对象/实例不在支持范围。

### 4.1 Prefab 保存前自动刷新 + 自动更新 Lua（默认开启）

- **保存前**：Prefab Mode 的 **Auto Save** 和 **Ctrl+S** 都会触发 `PrefabStage.prefabSaving`；hook 对当前 prefab 内开启「保存前自动刷新」的 GoTable 执行 `Refresh`，刷新结果随本次保存写入。
- **保存后**：`PrefabStage.prefabSaved` 触发时，对开启「同时更新 Lua 文件」的表重新生成 Lua；内容没变不会重写文件。
- **根节点也会处理**：页面预制体根 `UIHome` 自己也挂 GoTable 时，hook 用 `GetComponentsInChildren<GoTable>(true)` 从根开始收集，包含 `UIHome` 本身。
- Inspector 里有两个开关：「保存前自动刷新」和「同时更新 Lua 文件」，默认都开启；关掉第一个，第二个也不生效。
- 刷新有错误时只刷新、不自动写 Lua，避免把坏表写进文件（错误会进 Console）。
- 只覆盖 **Prefab Mode**；保存场景 / 在 Project 里保存预制体资产不会自动刷新或生成 Lua。
- **嵌套预制体整体跳过**：外层扫描停在嵌套预制体实例根，不进入其内部、不刷新、不生成 Lua；请打开那个嵌套预制体资产保存。
- GoTable 只用于预制体资产；普通场景对象和场景实例不支持。
- 自动刷新 + 生成都在 Prefab Mode 的这一次保存里完成，不需要再点「生成 Lua」。

> 保存时自动刷新会跟随节点改名改变 Lua 字段名/文件；如果还在调整结构、不想名字变来变去，可以临时关闭。

---

## 5. Lua 侧使用

`GetGoTable` 定义在 `Assets/LuaScripts/Framework/UI/GoTable/GoTable.lua`，
`Global.lua` 已经 `require` 它；如果你的启动流程不经过 Global，请自行加载：

```lua
require "Framework.UI.GoTable.GoTable"
```

### 5.1 取表

```lua
local view = GetGoTable(self.transform)
view.text_title.text = "Hello"     -- 直接用点
view.image_icon.sprite = icon      -- 直接用点
```

- 传入的必须是**挂了 GoTable 的节点**（Transform / GameObject 都行，也接受 GoTable 组件本身）。
- 返回表的**字段名**为 `别名_字段名`，值是组件；**直接用点访问**，例如 `view.text_title`，不要用 `view["text_title"]` 或数组下标。
- 空节点/没有 GoTable 时返回空表并打 warning。
- 每次调用都会新建一张表，建议在 View 初始化时取一次并缓存到成员。
- 旧的 `GetAutoTable` 保留为别名。

> Lua 里 `view.text_title` 与 `view["text_title"]` 在运行时等价，但 GoTable 的字段都是合法标识符，
> 约定**统一写点**，生成文件也按点字段生成，IDE 才能正常补全。

### 5.2 推荐写法（有补全）

给变量写 `---@type`，IDE 会从生成文件解析出字段类型：

```lua
---@type BagViewGoTable
local view = GetGoTable(self.transform)
view.text_title:SetText("Hello")                -- TMP 方法/字段补全
view.image_icon.sprite = icon                   -- Image 字段补全
view.button_close.onClick:AddListener(function() self:OnClose() end)
```

生成文件里还带了一个静态 `Get`，返回类型是明确的，适合习惯 `require` 的写法
（前提是生成文件会像其他 Lua 模块一样被打包并 `require` 得到）：

```lua
local BagViewGoTable = require "BagViewGoTable"

local view = BagViewGoTable.Get(self.transform) -- 自动推断为 BagViewGoTable
view.text_title.text = "Hello"
```

### 5.3 嵌套 @ 子表

`@` 节点在父表里是它自己的组件（通常是 `RectTransform`），需要子表时再取一次：

```lua
---@type BagView_ItemCellGoTable
local cell = GetGoTable(view.rect_itemCell)
cell.image_icon.color = CS.UnityEngine.Color.red
```

生成的 Lua 文件里，`@` 字段的来源注释会标 `[@ 子表边界，可用 GetGoTable 继续展开]`。

---

## 6. Lua 侧为什么能补全 UGUI

Lua 运行时没有 UGUI 类型，只有 xLua 的 C# userdata。方案分两层：

1. **生成器**把每个字段标注成**实际的 C# 组件类型**，并生成点字段声明：

   ```lua
   ---@class BagViewGoTable
   ---@field text_title TMPro.TextMeshProUGUI
   ---@field image_icon UnityEngine.UI.Image
   ---@field rect_content UnityEngine.RectTransform
   local BagViewGoTable = {}

   -- 组件字段直接用点访问
   ---@type TMPro.TextMeshProUGUI
   BagViewGoTable.text_title = nil
   ```

   `---@field` 给实例补全；`BagViewGoTable.text_title = nil` 给模块本身补全。
   两者都是**点字段**，不是索引。

2. **EmmyLua 存根**（`Assets/LuaScripts/EmmyLua/*.lua`）声明这些类型的常用字段和方法：

   - `UnityEngineCore.lua`：Object / Component / Transform / RectTransform / CanvasGroup / Vector2/3 / Color 等；
   - `UnityEngineUI.lua`：Graphic / Text / Image / Button / Toggle / Slider / ScrollRect / InputField / LayoutGroup 等；
   - `UnityEngineEvents.lua`：UnityEvent 及 AddListener/RemoveListener；
   - `TMPro.lua`：TMP_Text / TextMeshProUGUI / TMP_InputField / TMP_Dropdown 等。

存根只用于 IDE 索引，不会参与运行，也不会被 `require`。写法与运行时一致：

```lua
view.text_title.text = "Hi"          -- 字段用 .
view.text_title:SetText("Hi")        -- 方法用 :
btn.onClick:AddListener(fn)          -- UnityEvent 也是字段
```

自定义 C# 组件如果需要补全，照着现有存根在 `Assets/LuaScripts/EmmyLua/` 里加一个 `---@class 完整命名空间.类型名` 即可。

---

## 7. 常见报错

| 日志 | 原因 / 处理 |
|---|---|
| `@ 节点漏挂 GoTable` | 刷新/保存会自动补；节点名按 `@_别名_字段名` 写即可 |
| `未注册的组件别名 'xxx'` | 在 [GoTable 组件别名表](GoTable组件别名表.md) 里补上别名，并同步更新注册表 |
| `节点缺少组件 'xxx'` | 节点上没有该别名对应的组件，检查组件类型或节点 |
| `字段名重复：'text_title'` | 两个节点生成了同一个 `别名_字段名`，改字段名 |
| 节点名不符合规范 | 检查是否写成 `@_别名_字段名` / `$_别名_字段名`；不符合的节点会被跳过 |
| Inspector 显示 `待刷新` | 节点改过名，点「刷新节点列表」 |
| 保存预制体会刷新 GoTable / Lua 吗？ | Prefab Mode 下会（默认开启）：写盘前刷新 items，写盘后更新 Lua；场景保存不会自动处理。 |
| 场景对象 / 场景实例支持吗？ | 不支持；Inspector 正常显示，只是刷新/生成按钮置灰；请打开对应的预制体资产。 |
| 嵌套预制体会被修改吗？ | 不会；嵌套预制体的 Inspector 也正常显示，但刷新/生成按钮置灰；外层不会进入其内部。 |

---

## 8. 文件清单

| 文件 | 说明 |
|---|---|
| `Assets/Scripts/FrameWork/UI/GoTable.cs` | 数据 + 扫描 + 运行时 API |
| `Assets/Scripts/FrameWork/UI/GoTableUtility.cs` | 节点名解析、相对路径、别名/表名等工具函数 |
| `Assets/Scripts/FrameWork/UI/GoTableTypeRegistry.cs` | 组件别名注册表、组件解析、Lua 类型名 |
| `Assets/Editor/UI/GoTable/GoTableInspector.cs` | 自定义 Inspector（节点列表 / 刷新 / 生成 / 保存前自动刷新与更新 Lua 开关） |
| `Assets/Editor/UI/GoTable/GoTableEditor.cs` | 菜单、批量刷新/生成、脏标记 |
| `Assets/Editor/UI/GoTable/GoTableLuaGenerator.cs` | EmmyLua 表生成 |
| `Assets/Editor/UI/GoTable/GoTableSaveHook.cs` | Prefab Mode 保存前自动刷新 + 保存后自动更新 Lua |
| `Assets/LuaScripts/Framework/UI/GoTable/GoTable.lua` | `GetGoTable` 运行时 |
| `Assets/LuaScripts/EmmyLua/*.lua` | UGUI / TMP 的类型存根（仅 IDE） |
| `Assets/LuaScripts/UI/GoTable/*.lua` | 生成的表（自动生成，勿手改） |

> 生成的是 `.lua` 文件；打包进 `"lua"` AB 包时需要保证它被作为 `TextAsset` 读取（当前工程的 AB 打包流程尚未实现，可后续加 `.lua` 的 ScriptedImporter 或在打包脚本里转成 TextAsset）。
