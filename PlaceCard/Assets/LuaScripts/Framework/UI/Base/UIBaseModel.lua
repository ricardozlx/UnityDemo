--[[
-- creared by zlx 08.19
-- UI模型层基类：该界面相关数据
-- 界面Model层对于View层是只读不写的，一定不要在View层写Model
-- 界面Model层不依赖Ctrl层和View层，意思是说拿掉这这两层代码，Model依旧能完好运行
-- 界面Model层数据只影响UI，不影响游戏逻辑，游戏逻辑不能从Model层取数据，意思是没有界面，游戏依旧能跑
]]

local UIBaseModel = BaseClass("UIBaseModel")

-- 初始化
function UIBaseModel:OnCreate()
    
end

function UIBaseModel:OnDestroy()
    
end