# CLAUDE.md

此文件为 Claude Code (claude.ai/code) 在此仓库中工作提供指导。

## 项目概述

基于 XLua 的 Unity 项目，所有游戏逻辑使用 Lua 编写。Lua 脚本在运行时通过 AssetBundle 加载（打包在名为 `"lua"` 的 AB 包中作为 TextAsset），而非从文件系统直接读取。

项目处于早期开发阶段，`GameMain.lua` 目前仅为桩代码。

## 启动顺序

1. C# 侧 `XluaManager.Init()` 创建 `LuaEnv` 并注册自定义 Loader
2. C# 侧调用 `Require("Common.Main")` 加载公共模块
3. `Common/Main.lua` 加载所有工具模块和 UnityEngine Lua 端绑定到全局变量
4. 加载框架类（`BaseClass`、`Singleton`、`ConstClass`、`DataClass`、`EventManager`）
5. `GameMain.lua` 作为游戏入口被加载（待实现）

## Lua OOP 系统

### BaseClass（`Framework/BaseClass`，无 .lua 后缀）

核心类系统，所有框架类的基础：

```lua
-- 定义类
local MyClass = BaseClass("MyClass", ParentClass)

-- 构造函数（obj 是实例本身）
function MyClass:__init(obj, ...)
    -- 初始化
end

-- 析构函数
function MyClass:__delete(self)
    -- 清理
end

-- 实例化
local instance = MyClass.New(...)
-- 销毁
instance:Delete()
```

关键设计：
- `ClassType.class`（类）和 `ClassType.instance`（实例）用于区分类表和实例表
- `New(...)` 递归调用父类 `__init`，从最顶层父类开始
- `Delete()` 递归调用父类 `__delete`
- 父类方法查找**不做缓存**，每次通过 `__index` 动态查找，确保热更新后父类变更能立即生效

### Singleton（`Framework/Singleton.lua`）

```lua
local MyMgr = BaseClass("MyMgr", Singleton)

function MyMgr:__init()
    -- 初始化逻辑
end

-- 使用
local mgr = MyMgr:GetInstance()  -- 首次调用自动 New()
```

- `__init` 中内置断言防止重复创建
- `GetInstance()` 在首次调用时自动 `New()`
- `Delete()` 将 `Instance` 置 nil

### ConstClass（`Framework/ConstClass.lua`）

只读静态类，用于定义常量表：

```lua
local MyConst = ConstClass("MyConst", {
    MAX_LEVEL = 100,
    DEFAULT_NAME = "Player",
}, parentConst)  -- 可选的父常量表（通过 DeepCopy 继承）
```

- 在 `Config.Debug` 模式下：读取不存在的 key 会报错，写入任何 key 都会报错（保护常量不被修改）
- Release 模式下返回普通 table，无额外开销

### DataClass（`Framework/DataClass.lua`）

结构体式的数据类：

```lua
local PlayerData = DataClass("PlayerData", {
    name = "",          -- 字符串初始化为 ""
    level = 1,
    items = {},         -- table 初始化为 {}
    onLevelUp = false,  -- 函数/回调初始化为 false（不能用 nil！）
})

local data = PlayerData.New("Hero", 5)  -- 参数传给 __init
```

规则：
- **所有字段必须初始化**，不可用 `nil`（lua 认为 `nil` 是删除该 key）
- 回调/函数用 `false` 占位
- `__init` 未覆盖的字段保持初始值
- Debug 模式下读写未定义字段会报错

## 事件系统（`Common/Tools/event.lua`）

基于 tolua 改造，使用双向链表实现：

```lua
-- 创建自定义事件
local myEvent = event("MyEvent")

-- 添加监听器
local handle = myEvent:CreateListener(callback, self)
myEvent:AddListener(handle)

-- 触发事件
myEvent(arg1, arg2)

-- 移除监听器
myEvent:RemoveListener(handle)
```

内建的 Unity 帧事件（已创建为全局变量）：
- `UpdateBeat` / `CoUpdateBeat` — Update 帧
- `LateUpdateBeat` / `CoLateUpdateBeat` — LateUpdate 帧
- `FixedUpdateBeat` / `CoFixedUpdateBeat` — FixedUpdate 帧

`Co*` 变体仅供协程使用。C# 侧需要在对应 MonoBehaviour 回调中调用 Lua 全局函数 `Update(deltaTime, unscaledDeltaTime)`、`LateUpdate()`、`FixedUpdate(fixedDeltaTime)` 来驱动这些事件。

监听器返回 `false` 会被自动移除。事件触发期间添加/移除操作会延迟到遍历结束后执行（线程安全）。

## 模块导入（`Common/Tools/import.lua`）

支持相对路径导入：

```lua
-- 相对于当前模块路径导入
local other = import(".SubModule")      -- 当前目录下的 SubModule
local util = import("..Utils")          -- 上一级目录的 Utils
local abs = import("Common.LuaUtil")    -- 绝对路径（等同于 require）
```

`reimport(name)` 强制重新加载模块（清除 `package.loaded` 缓存），用于热更新。

## 公共工具库

`Common/Main.lua` 加载后将以下全部设为全局变量：

### LuaUtil（`Common/LuaUtil.lua`）

| 函数 | 用途 |
|---|---|
| `SafePack(...)` / `SafeUnpack(tb)` | nil 安全的 pack/unpack，`n` 字段记录参数数量，成对使用 |
| `ConcatSafePack(a, b)` | 连接两个 SafePack 表 |
| `Bind(self, func, ...)` | 闭包绑定 |
| `BindCallback(...)` | 回调绑定，自动判断成员函数还是普通函数 |
| `DeepCopy(obj)` | 深拷贝，处理循环引用 |
| `Serialize(tb, flag)` | 表序列化为字符串 |
| `ToBoolean(s)` | 字符串转 boolean（"true"/"false"） |

### StringUtil（`Common/StringUtil.lua`）

扩展 `string` 表：

| 函数 | 用途 |
|---|---|
| `string.split(str, pattern, init, plain)` | 字符串分割 |
| `string.join(tb, joiner)` | 字符串连接 |
| `string.contains(str, pattern, plain)` | 是否包含 |
| `string.startswith(str, pattern, plain)` | 以某串开头 |
| `string.endswith(str, pattern, plain)` | 以某串结尾 |

`plain=true`（默认）关闭 Lua 模式匹配，做纯字符串查找。

### TableUtil（`Common/TableUtil.lua`）

扩展 `table` 表：

| 函数 | 用途 |
|---|---|
| `table.count(hashtable)` | 哈希表键值对数量 |
| `table.length(array)` | 数组长度（支持 `n` 字段手动设置） |
| `table.keys(tb)` / `table.values(tb)` | 获取所有键/值 |
| `table.merge(dest, src)` | 合并哈希表 |
| `table.insertto(dest, src, begin)` | 合并数组 |
| `table.indexof(array, value)` | 查找值索引 |
| `table.keyof(hashtable, value)` | 查找值对应的键 |
| `table.map(tb, func)` / `table.walk(tb, func)` | 遍历写 / 遍历读 |
| `table.filter(tb, func)` / `table.choose(tb, func)` | 筛选 |
| `table.dump(tb, dump_metatable, max_level)` | 格式化打印表 |
| `table.removebyvalue(array, value, removeall)` | 按值删除 |
| `table.circulator(array)` | 循环遍历器 |

### UnityEngine Lua 端实现（`Common/Tools/UnityEngine/`）

为避免频繁 C# 互调产生 GC，常用 Unity 值类型在 Lua 端重新实现：

`Vector2`、`Vector3`、`Vector4`、`Quaternion`、`Color`、`Ray`、`Bounds`、`RaycastHit`、`Touch`、`LayerMask`、`Plane`、`Mathf`、`Time`、`Object`

全部加载为同名全局变量（如 `Vector3`、`Mathf`、`Time`），用法与 Unity C# API 一致但在 Lua 侧运算，零跨语言开销。

### 第三方库（`Common/Tools/`）

- `cjson` — JSON 处理
- `lpeg` — Lua 模式匹配
- `socket` — 网络库（http、ftp、smtp 等）
- `utf8` — UTF-8 支持
- `list` — 双向链表（事件系统底层依赖）

## 待完成事项

- `Config` 全局表尚未定义（`ConstClass` 和 `DataClass` 依赖 `Config.Debug` 控制访问检查）
- `EventManager`（`Framework/EventManager`）仅为桩代码，继承 Singleton 但无实现
- `GameMain.lua` 仅有关注释头，需要实现游戏入口逻辑

## 开发注意事项

- 热更新时使用 `reimport()` 而非 `require()`，确保模块被重新加载
- `DataClass` 定义时所有字段必须给默认值，不可设 `nil`
- `SafePack` 和 `SafeUnpack` 必须成对使用，不可混用原生 `unpack`
- Debug 模式由 `Config.Debug` 控制，需在加载框架类之前设置
- Lua 脚本最终需打包进名为 `"lua"` 的 AssetBundle，模块路径取最后一段作为文件名（如 `Common.LuaUtil` → 文件名 `LuaUtil`）
