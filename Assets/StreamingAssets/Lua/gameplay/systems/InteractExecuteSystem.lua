-- ECS 系统 4：交互执行、长按读条与冷却系统
-- 统一推进 Interactable 冷却倒计时，区分瞬时触发（duration <= 0）与长按读条（duration > 0），
-- 处理松手/超距/失效自动中断，并在触发时将请求分发给 InteractSystem 策略处理器。
local Class = require("core.Class")
local SystemBase = require("gameplay.ecs.SystemBase")

local InteractExecuteSystem = Class("InteractExecuteSystem", SystemBase)

local function isAvailable(interactable)
    return interactable.enabled
        and interactable.remainingCooldown <= 0
        and interactable.usesLeft ~= 0
end

local function isWithinRange(actorTf, targetTf, radius)
    local dx = targetTf.x - actorTf.x
    local dz = targetTf.z - actorTf.z
    return (dx * dx + dz * dz) <= (radius * radius)
end

function InteractExecuteSystem:Ctor(interactSystem)
    InteractExecuteSystem.super.Ctor(self, "InteractExecuteSystem")
    self._interactSystem = interactSystem
end

function InteractExecuteSystem:OnUpdate(dt)
    local world = self:GetWorld()
    local input = self:GetService("Input")

    -- 1. 推进全部可交互物的冷却倒计时
    local interactables = self:Query("Interactable")
    for i = 1, #interactables do
        local comp = interactables[i].components.Interactable
        if comp.remainingCooldown > 0 then
            comp.remainingCooldown = math.max(0, comp.remainingCooldown - dt)
        end
    end

    -- 2. 处理每个交互发起者的瞬时按键与长按读条状态机
    local interactors = self:Query("Transform", "Interactor")
    for i = 1, #interactors do
        local actor = interactors[i]
        local actorTf = actor.components.Transform
        local interactor = actor.components.Interactor

        if interactor.holdingTargetId ~= nil then
            self:_UpdateHolding(world, actor, actorTf, interactor, input, dt)
        elseif interactor.currentTargetId ~= nil and input:IsInteractDown() then
            local target = world:GetEntity(interactor.currentTargetId)
            if target then
                local comp = target.components.Interactable
                if comp and isAvailable(comp) then
                    if comp.duration <= 0 then
                        self:_CompleteInteract(world, actor, interactor, target)
                    else
                        interactor.holdingTargetId = target.id
                        interactor.holdElapsed = 0
                        if input:IsInteractHeld() then
                            self:_UpdateHolding(world, actor, actorTf, interactor, input, dt)
                        else
                            self:Emit("INTERACT_PROGRESS", 0, true)
                        end
                    end
                end
            end
        end
    end
end

function InteractExecuteSystem:_UpdateHolding(world, actor, actorTf, interactor, input, dt)
    local target = world:GetEntity(interactor.holdingTargetId)
    local comp = target and target.components.Interactable or nil
    local targetTf = target and target.components.Transform or nil

    -- 任意中断边界：目标消失、不可用、离开范围或玩家松开交互键
    local valid = target ~= nil
        and comp ~= nil
        and targetTf ~= nil
        and isAvailable(comp)
        and isWithinRange(actorTf, targetTf, interactor.radius * 1.05)
        and input:IsInteractHeld()

    if not valid then
        interactor.holdingTargetId = nil
        interactor.holdElapsed = 0
        self:Emit("INTERACT_PROGRESS", 0, false)
        return
    end

    interactor.holdElapsed = interactor.holdElapsed + dt
    local ratio = math.min(1, interactor.holdElapsed / comp.duration)
    self:Emit("INTERACT_PROGRESS", ratio, true)

    if interactor.holdElapsed >= comp.duration then
        interactor.holdingTargetId = nil
        interactor.holdElapsed = 0
        self:Emit("INTERACT_PROGRESS", 0, false)
        self:_CompleteInteract(world, actor, interactor, target)
    end
end

function InteractExecuteSystem:_CompleteInteract(world, actor, interactor, target)
    local result = self._interactSystem:Execute(world, actor, target, self:GetApp())
    if result and result.ok then
        self:Emit("INTERACT_EXECUTED", result)

        -- 若交互完成后目标进入禁用或冷却态，立即清理锁定高亮与提示，避免 1 帧残留
        local comp = target.components.Interactable
        if not isAvailable(comp) and interactor.currentTargetId == target.id then
            interactor.currentTargetId = nil
            local view = target.components.View
            if view then
                view.highlighted = false
                view.dirtyHighlight = true
            end
            self:Emit("INTERACT_TARGET_CHANGED", nil)
        end
    end
end

return InteractExecuteSystem
