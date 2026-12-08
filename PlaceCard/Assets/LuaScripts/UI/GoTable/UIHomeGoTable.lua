-- 此文件由 GoTableLuaGenerator 自动生成，请勿手动修改。
-- 源: Assets/AssetsPackage/UI/Prefabs/UIHome/UIHome.prefab
-- 根节点: UIHome
-- 重新生成: 菜单 Tools/GoTable/生成选中

---@class UIHomeGoTable
---@field text_testName UnityEngine.UI.Text
---@field trans_nav UnityEngine.RectTransform
local UIHomeGoTable = {}

-- 组件字段直接用点访问（例如 view.text_testName），不是数组下标；
-- 下面的 nil 赋值只用于给 IDE 提供模块字段，真正的值来自 GetGoTable/Get 返回的表。
---@type UnityEngine.UI.Text
UIHomeGoTable.text_testName = nil
---@type UnityEngine.RectTransform
UIHomeGoTable.trans_nav = nil

-- 节点来源：
--   text_testName            <- $_text_testName  ($_text_testName)
--   trans_nav                <- Bottom/@_trans_nav  [@ 子表边界，可用 GetGoTable 继续展开]  (@_trans_nav)

---获取该 GoTable 对应的运行时组件表
---@param target UnityEngine.Transform|UnityEngine.GameObject
---@return UIHomeGoTable
function UIHomeGoTable.Get(target)
    return GetGoTable(target)
end

return UIHomeGoTable
