local BaseCrtl = {}

BaseCrtl.__index = BaseCrtl
BaseCrtl.viewData = {};

--初始化控制器  用来获取面板然后绑定事件
function BaseCrtl:Init()
    print("yeee")
end
function BaseCrtl:SetView(viewdata)
    self.viewData = viewdata
    self:Init()
end

--显示面板
function BaseCrtl:OnShow()
end
--隐藏面板
function BaseCrtl:OnHide()
    
end
--关闭面板注销相应事件
function BaseCrtl:OnClose()
    
end

--创建一个继承BaseCtrl的表 
function BaseCrtl:New()
    local obj = {}
    --obj.__index = obj
    setmetatable(obj,self)
    return obj
end

return BaseCrtl