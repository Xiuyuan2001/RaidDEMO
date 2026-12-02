-- 服务定位与生命周期容器：按注册顺序初始化，按逆序销毁，并统一转发主循环 Tick
local Class = require("core.Class")

local ServiceContainer = Class("ServiceContainer")

function ServiceContainer:Ctor()
    self._map = {}              -- [name] = service
    self._ordered = {}          -- 按注册顺序存储服务实例，便于按顺序初始化、按逆序销毁
end

function ServiceContainer:Register(name, service)
    assert(type(name) == "string" and #name > 0, "[ServiceContainer] 服务名不能为空")
    assert(service ~= nil, "[ServiceContainer] 服务实例不能为空: " .. name)
    assert(self._map[name] == nil, "[ServiceContainer] 禁止重复注册服务: " .. name)

    self._map[name] = service
    self._ordered[#self._ordered + 1] = service
    return service
end

function ServiceContainer:Get(name)
    return self._map[name]
end

function ServiceContainer:Has(name)
    return self._map[name] ~= nil
end

function ServiceContainer:InitAll(app)
    for i = 1, #self._ordered do
        local svc = self._ordered[i]
        if svc.OnInit then
            svc:OnInit(app)
        end
    end
end

function ServiceContainer:UpdateAll(dt)
    for i = 1, #self._ordered do
        local svc = self._ordered[i]
        if svc.OnUpdate then
            svc:OnUpdate(dt)
        end
    end
end

function ServiceContainer:FixedUpdateAll(fixedDt)
    for i = 1, #self._ordered do
        local svc = self._ordered[i]
        if svc.OnFixedUpdate then
            svc:OnFixedUpdate(fixedDt)
        end
    end
end

function ServiceContainer:LateUpdateAll(dt)
    for i = 1, #self._ordered do
        local svc = self._ordered[i]
        if svc.OnLateUpdate then
            svc:OnLateUpdate(dt)
        end
    end
end

function ServiceContainer:ShutdownAll()
    for i = #self._ordered, 1, -1 do
        local svc = self._ordered[i]
        if svc.OnShutdown then
            svc:OnShutdown()
        end
    end
    self._map = {}
    self._ordered = {}
end

return ServiceContainer
