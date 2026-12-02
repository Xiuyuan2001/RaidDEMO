-- 游戏流程有限状态机服务：统一管理启动态、局内态等顶层阶段切换，并将主循环与场景加载事件转发给当前状态
local Class = require("core.Class")
local BaseService = require("core.BaseService")
local FlowStateBase = require("gameplay.flow.FlowStateBase")

local FlowFSM = Class("FlowFSM", BaseService)

function FlowFSM:Ctor()
    FlowFSM.super.Ctor(self, "Flow")
    self._states = {}               -- name - instance
    self._currentState = nil
    self._currentName = nil
end

function FlowFSM:RegisterState(stateName, stateInstance)
    assert(stateInstance:IsA(FlowStateBase), "[FlowFSM] 状态实例必须继承自 FlowStateBase: " .. tostring(stateName))
    self._states[stateName] = stateInstance
    if self._app then
        stateInstance:BindContext(self, self._app)
    end
end

function FlowFSM:OnInit(app)
    FlowFSM.super.OnInit(self, app)
    for _, state in pairs(self._states) do
        state:BindContext(self, app)
    end
end

function FlowFSM:GetCurrentStateName()
    return self._currentName
end

function FlowFSM:GetCurrentState()
    return self._currentState
end

--- 切换到目标流程状态（先完整退出当前状态，再进入新状态）
function FlowFSM:ChangeState(stateName, args)
    local nextState = self._states[stateName]
    assert(nextState ~= nil, "[FlowFSM] 未注册的流程状态: " .. tostring(stateName))

    if self._currentState then
        self._currentState:OnExit()
    end

    self._currentState = nextState
    self._currentName = stateName
    print("[FlowFSM] 切换流程状态 -> " .. stateName)
    self._currentState:OnEnter(args)
end

function FlowFSM:OnSceneLoaded(sceneName)
    if self._currentState then
        self._currentState:OnSceneLoaded(sceneName)
    end
end

function FlowFSM:OnUpdate(dt)
    if self._currentState then
        self._currentState:OnUpdate(dt)
    end
end

function FlowFSM:OnFixedUpdate(fixedDt)
    if self._currentState then
        self._currentState:OnFixedUpdate(fixedDt)
    end
end

function FlowFSM:OnLateUpdate(dt)
    if self._currentState then
        self._currentState:OnLateUpdate(dt)
    end
end

function FlowFSM:OnShutdown()
    if self._currentState then
        self._currentState:OnExit()
        self._currentState = nil
        self._currentName = nil
    end
    self._states = {}
    FlowFSM.super.OnShutdown(self)
end

return FlowFSM
