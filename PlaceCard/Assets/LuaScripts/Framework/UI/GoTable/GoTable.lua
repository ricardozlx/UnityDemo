--[[
-- created by zlx 08.20
-- GoTable相关的方法
]]


---获取当前trans依附物体的GoTable
---注意：trans 必须挂有 GoTable 组件且已 Refresh；表字段为 别名_字段名（如 Text_title）
---@param trans UnityEngine.Transform
---@return table GoTable
function GetAutoTable(trans)
    local result = {}
    local gotableCom = trans:GetComponent(typeof(CS.GoTable))
    if(not IsNull(gotableCom)) then
        -- Items 是 IReadOnlyList<GoTableItem>，本 fork 的 XLua 只为其注册了 __pairs，必须用 pairs 遍历
        for _, value in pairs(gotableCom.Items) do
            local name = value.typeAlias .. "_" .. value.fieldName
            result[name] = value.component
        end
    end
    return result
end