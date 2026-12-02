-- ECS 系统 1：玩家输入采样系统
-- 读取移动轴、冲刺键与鼠标地面世界瞄准点，将原始输入意图写入本地玩家实体的 Motor 组件。
local Class = require("core.Class")
local SystemBase = require("gameplay.ecs.SystemBase")

local PlayerInputSystem = Class("PlayerInputSystem", SystemBase)

function PlayerInputSystem:Ctor()
    PlayerInputSystem.super.Ctor(self, "PlayerInputSystem")
end

function PlayerInputSystem:OnUpdate(dt)
    local input = self:GetService("Input")
    local entities = self:Query("PlayerTag", "Transform", "Motor")

    for i = 1, #entities do
        local comps = entities[i].components
        local tf = comps.Transform
        local motor = comps.Motor

        local mx, mz = input:GetMoveAxis()
        motor.inputX = mx or 0
        motor.inputZ = mz or 0
        motor.isSprinting = input:IsSprintHeld()

        local hasAim, ax, _, az = input:TryGetAimWorldPoint(tf.y)
        motor.hasAim = hasAim == true
        if motor.hasAim then
            motor.aimX = ax
            motor.aimZ = az
        end
    end
end

return PlayerInputSystem
