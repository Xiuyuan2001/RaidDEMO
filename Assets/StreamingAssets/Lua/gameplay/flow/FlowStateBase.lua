-- 游戏主流程状态基类（如 BootState、RaidState）：定义统一生命周期与场景加载完成钩子
local Class = require("core.Class")

local FlowStateBase = Class("FlowStateBase")

function FlowStateBase:Ctor(stateName)
    self._name = stateName or self.__cname
    self._fsm = nil
    self._app = nil
end

function FlowStateBase:GetName()
    return self._name
end

function FlowStateBase:GetFSM()
    return self._fsm
end

function FlowStateBase:GetApp()
    return self._app
end

function FlowStateBase:GetService(serviceName)
    return self._app:GetService(serviceName)
end

function FlowStateBase:BindContext(fsm, app)
    self._fsm = fsm
    self._app = app
end

function FlowStateBase:OnEnter(args)
end

function FlowStateBase:OnUpdate(dt)
end

function FlowStateBase:OnFixedUpdate(fixedDt)
end

function FlowStateBase:OnLateUpdate(dt)
end

function FlowStateBase:OnSceneLoaded(sceneName)
end

function FlowStateBase:OnExit()
end

return FlowStateBase
