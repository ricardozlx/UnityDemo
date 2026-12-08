-- 此文件由 GoTableLuaGenerator 自动生成，请勿手动修改。
-- 源: Assets/AssetsPackage/UI/Prefabs/UIHome/UIHome.prefab
-- 根节点: @_trans_nav
-- 重新生成: 菜单 Tools/GoTable/生成选中

---@class UIHome_NavGoTable
---@field trans_nav UnityEngine.RectTransform
local UIHome_NavGoTable = {}

-- 组件字段直接用点访问（例如 view.trans_nav），不是数组下标；
-- 下面的 nil 赋值只用于给 IDE 提供模块字段，真正的值来自 GetGoTable/Get 返回的表。
---@type UnityEngine.RectTransform
UIHome_NavGoTable.trans_nav = nil

-- 节点来源：
--   trans_nav                <- <自身>  (@_trans_nav)

---获取该 GoTable 对应的运行时组件表
---@param target UnityEngine.Transform|UnityEngine.GameObject
---@return UIHome_NavGoTable
function UIHome_NavGoTable.Get(target)
    return GetGoTable(target)
end

return UIHome_NavGoTable
