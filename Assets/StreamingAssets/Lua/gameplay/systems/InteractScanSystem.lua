-- ECS 系统 3：交互目标扫描与择优系统
-- 扫描 Interactor 半径内全部可用 Interactable，结合距离与角色朝向夹角综合评分选出最佳目标；
-- 目标切换时设置新旧实体 View 组件的高亮脏标记，并派发 INTERACT_TARGET_CHANGED 通知 HUD。
local Class = require("core.Class")
local SystemBase = require("gameplay.ecs.SystemBase")

local InteractScanSystem = Class("InteractScanSystem", SystemBase)

--- 判断可交互物当前是否满足可交互边界条件（启用中、冷却结束且有剩余次数）
local function isInteractableAvailable(interactable)
    return interactable.enabled
        and interactable.remainingCooldown <= 0
        and interactable.usesLeft ~= 0
end

function InteractScanSystem:Ctor()
    InteractScanSystem.super.Ctor(self, "InteractScanSystem")
end

function InteractScanSystem:OnUpdate(dt)
    local world = self:GetWorld()
    local interactors = self:Query("Transform", "Interactor")
    local targets = self:Query("Transform", "Interactable")

    for i = 1, #interactors do
        local actor = interactors[i]
        local actorTf = actor.components.Transform
        local interactor = actor.components.Interactor

        -- 与 Unity 左手系 Y 轴旋转一致：yaw=0 朝向 +Z，yaw=90 朝向 +X
        local rad = math.rad(actorTf.yaw)
        local forwardX = math.sin(rad)
        local forwardZ = math.cos(rad)
        local radius = interactor.radius
        local radiusSq = radius * radius

        local bestEntity = nil
        local bestScore = -1

        for j = 1, #targets do
            local target = targets[j]
            local interactable = target.components.Interactable
            if isInteractableAvailable(interactable) then
                local targetTf = target.components.Transform
                local dx = targetTf.x - actorTf.x
                local dz = targetTf.z - actorTf.z
                local distSq = dx * dx + dz * dz

                if distSq <= radiusSq then
                    local dist = math.sqrt(distSq)
                    local distScore = 1 - (dist / radius)
                    local dot = 1
                    if dist > 0.0001 then
                        dot = (dx / dist) * forwardX + (dz / dist) * forwardZ
                    end
                    local angleScore = (dot + 1) * 0.5
                    local score = distScore + angleScore * interactor.angleWeight

                    if score > bestScore then
                        bestScore = score
                        bestEntity = target
                    end
                end
            end
        end

        local bestId = bestEntity and bestEntity.id or nil
        if bestId ~= interactor.currentTargetId then
            -- 取消旧目标高亮脏标记
            if interactor.currentTargetId ~= nil then
                local prevEntity = world:GetEntity(interactor.currentTargetId)
                if prevEntity and prevEntity.components.View then
                    prevEntity.components.View.highlighted = false
                    prevEntity.components.View.dirtyHighlight = true
                end
            end

            -- 标记新目标高亮脏标记
            if bestEntity and bestEntity.components.View then
                bestEntity.components.View.highlighted = true
                bestEntity.components.View.dirtyHighlight = true
            end

            interactor.currentTargetId = bestId

            if bestEntity then
                local comp = bestEntity.components.Interactable
                self:Emit("INTERACT_TARGET_CHANGED", {
                    entityId = bestEntity.id,
                    configId = comp.configId,
                    interactType = comp.interactType,
                    promptText = comp.promptText,
                    duration = comp.duration,
                })
            else
                self:Emit("INTERACT_TARGET_CHANGED", nil)
            end
        end
    end
end

return InteractScanSystem
