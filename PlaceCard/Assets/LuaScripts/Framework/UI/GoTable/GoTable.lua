--[[
    created by zlx 08.20
    GoTable 运行时：把 C# 侧的 GoTable.Items 转成 Lua 组件表。

    字段名规则：组件别名_字段名（别名统一小写），例如
      $_text_title   ->  view.text_title   (TMPro.TextMeshProUGUI)
      $_image_icon   ->  view.image_icon   (UnityEngine.UI.Image)
      @_rect_content ->  view.rect_content (UnityEngine.RectTransform，子表用 GetGoTable 继续展开)

    业务代码直接用点访问，不要用数组下标：
      local view = GetGoTable(self.transform)
      view.text_title.text = "Hello"
      view.image_icon.sprite = icon

    生成的 EmmyLua 表见 Assets/LuaScripts/UI/GoTable/*.lua，
    UGUI/TMP 的类型补全见 Assets/LuaScripts/EmmyLua。
]]

local pcall = pcall

---Unity Object 判空。
---优先使用框架全局 IsNull；未加载时用 Object.Equals(nil) 兜底
---（被 Destroy 的 Unity 对象在 xLua 里不是 nil，必须用 Equals 判断）。
---@param obj any
---@return boolean
local function _IsNull(obj)
    if obj == nil then
        return true
    end
    if type(obj) ~= "userdata" then
        return false
    end

    local ok, isNull = pcall(function()
        return obj:Equals(nil)
    end)
    return ok and isNull
end

---获取 GoTable 中所有组件组成的表。
---传入挂了 GoTable 的 Transform / GameObject / GoTable 组件均可。
---返回的是普通 Lua 字段表，业务代码直接用点访问：view.text_title、view.image_icon
---@param target UnityEngine.Transform|UnityEngine.GameObject|CS.GoTable
---@return table # 组件字段表；字段名是「组件别名_字段名」，用 view.text_Name 直接访问
function GetGoTable(target)
    local result = {}

    if _IsNull(target) then
        return result
    end

    if type(target) ~= "userdata" then
        CS.UnityEngine.Debug.LogError("[GoTable] GetGoTable 需要一个 Transform/GameObject/GoTable，实际传入：" .. type(target))
        return result
    end

    local ok, goTable = pcall(function()
        return target:GetComponent(typeof(CS.GoTable))
    end)
    if not ok or _IsNull(goTable) then
        CS.UnityEngine.Debug.LogWarning("[GoTable] 目标节点上没有 GoTable 组件：" .. tostring(target))
        return result
    end

    -- 内部以「别名_字段名」作为 string key 建表；
    -- Lua 的 view.text_Name 就是按这个 key 取值，业务代码统一用点，不要写 view["text_Name"]
    local count = goTable.ItemCount
    for i = 0, count - 1 do
        local item = goTable:GetItemAt(i)
        if item ~= nil and not _IsNull(item.component) then
            result[item.Key] = item.component
        end
    end

    return result
end

---旧名字，保留兼容。
---@deprecated 请改用 GetGoTable
GetAutoTable = GetGoTable
