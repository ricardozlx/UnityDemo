--[[
    created by zlx 08.18
    UI基类,所有对应Unity侧的UI组件的类需要继承这个类
]]

local UIBaseComponent = BaseClass("UIBaseComponent", Component)

function UIBaseComponent:__init()
    -- 窗口view层脚本
	self.view = nil
    -- 脚本绑定的transform
	self.transform = nil
	-- transform对应的gameObject
	self.gameObject = nil
	-- trasnform对应的RectTransform
	self.rectTransform = nil
    -- 名字：Unity中获取Transform的名字是有GC的，而Lua侧组件大量使用了名字，所以这里缓存下
	self.__name = nil
end

return UIBaseComponent
