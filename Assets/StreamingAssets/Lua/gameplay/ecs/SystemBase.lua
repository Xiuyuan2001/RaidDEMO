-- ECS 系统抽象基类：沉底 World/App/Service 访问、事件派发与组件组合查询，
-- 所有具体业务 System 均继承此类并只操作纯数据 Component。
local Class = require("core.Class")

local SystemBase = Class("SystemBase")

function SystemBase:Ctor(name)
    self._name = name or self.__cname
    self._world = nil
    self._app = nil
end

function SystemBase:GetName()
    return self._name
end

function SystemBase:GetWorld()
    return self._world
end

function SystemBase:GetApp()
    return self._app
end

--- 直接从 GameApp 获取基础框架服务（信任框架初始化契约）
function SystemBase:GetService(serviceName)
    return self._app:GetService(serviceName)
end

--- 通过全局 EventBus 派发玩法事件
function SystemBase:Emit(eventName, ...)
    self._app:GetService("EventBus"):Emit(eventName, ...)
end

--- 查询当前 ECSWorld 中同时包含指定组件集合的实体数组
function SystemBase:Query(...)
    return self._world:Query(...)
end

function SystemBase:OnInit(world, app)
    self._world = world
    self._app = app
end

function SystemBase:OnUpdate(dt)
end

function SystemBase:OnFixedUpdate(fixedDt)
end

function SystemBase:OnLateUpdate(dt)
end

function SystemBase:OnDestroy()
    self._world = nil
    self._app = nil
end

return SystemBase
