-- ECS 系统 2：角色移动、体力与朝向系统
-- 根据 Motor 输入意图计算冲刺体力消耗与延迟恢复，驱动 C# EntityView 贴地碰撞移动（离线测试时自动退化为纯数值积分），
-- 平滑插值角色朝向并更新俯视角相机瞄准前瞻，在体力变化时向 UI 派发 PLAYER_STAMINA_CHANGED 事件。
local Class = require("core.Class")
local SystemBase = require("gameplay.ecs.SystemBase")

local MotorMoveSystem = Class("MotorMoveSystem", SystemBase)

local atan2 = math.atan2 or math.atan

--- 计算从 currentYaw 到 targetYaw 的最短带符号角度差（范围 [-180, 180)）
local function shortestAngleDelta(currentYaw, targetYaw)
    return ((targetYaw - currentYaw + 180) % 360) - 180
end

function MotorMoveSystem:Ctor()
    MotorMoveSystem.super.Ctor(self, "MotorMoveSystem")
end

function MotorMoveSystem:OnUpdate(dt)
    if dt <= 0 then
        return
    end

    local camera = self:GetService("Camera")
    local entities = self:Query("Transform", "Motor")

    for i = 1, #entities do
        local entity = entities[i]
        local comps = entity.components
        local tf = comps.Transform
        local motor = comps.Motor

        -- 1. 归一化水平移动方向
        local ix = motor.inputX
        local iz = motor.inputZ
        local magSq = ix * ix + iz * iz
        local hasMoveInput = magSq > 0.0001
        local dirX, dirZ = 0, 0
        if hasMoveInput then
            local mag = math.sqrt(magSq)
            if mag > 1 then
                dirX = ix / mag
                dirZ = iz / mag
            else
                dirX = ix
                dirZ = iz
            end
        end

        -- 2. 计算冲刺体力消耗与延迟恢复
        local prevStamina = motor.stamina
        local canSprint = motor.isSprinting and hasMoveInput and motor.stamina > 0
        local speed = motor.moveSpeed

        if canSprint then
            speed = motor.moveSpeed * motor.sprintMultiplier
            motor.stamina = math.max(0, motor.stamina - motor.drainRate * dt)
            motor.recoverCooldown = motor.recoverDelay
        else
            if motor.recoverCooldown > 0 then
                motor.recoverCooldown = math.max(0, motor.recoverCooldown - dt)
            elseif motor.stamina < motor.maxStamina then
                motor.stamina = math.min(motor.maxStamina, motor.stamina + motor.recoverRate * dt)
            end
        end

        -- 3. 执行水平位移（存在已生成场景视图时交由 C# CharacterController 碰撞贴地移动）
        motor.vx = dirX * speed
        motor.vz = dirZ * speed
        local dx = motor.vx * dt
        local dz = motor.vz * dt

        local view = comps.View
        if view and view.spawned then
            local moved, nx, ny, nz = CS.Game.Core.EngineFacade.MoveEntity(entity.id, dx, dz, dt)
            if moved then
                tf.x = nx
                tf.y = ny
                tf.z = nz
            end
        else
            tf.x = tf.x + dx
            tf.z = tf.z + dz
        end

        -- 4. 平滑旋转朝向（优先朝向鼠标世界瞄准点，无瞄准点时朝向移动方向）
        local targetYaw = nil
        if motor.hasAim then
            local adx = motor.aimX - tf.x
            local adz = motor.aimZ - tf.z
            if (adx * adx + adz * adz) > 0.0025 then
                targetYaw = math.deg(atan2(adx, adz))
            end
        elseif hasMoveInput then
            targetYaw = math.deg(atan2(dirX, dirZ))
        end

        if targetYaw ~= nil then
            local delta = shortestAngleDelta(tf.yaw, targetYaw)
            local alpha = 1 - math.exp(-motor.turnSpeed * dt)
            tf.yaw = (tf.yaw + delta * alpha) % 360
        end

        -- 5. 更新俯视角相机瞄准前瞻偏移
        local camFollow = comps.CameraFollow
        if camFollow and motor.hasAim then
            camera:SetAimLookAhead(motor.aimX, tf.y, motor.aimZ, camFollow.lookAheadMax)
        end

        -- 6. 玩家体力变化或首帧同步时向 UI 广播事件
        if comps.PlayerTag and (not motor._staminaInitialized or math.abs(motor.stamina - prevStamina) > 0.001) then
            motor._staminaInitialized = true
            self:Emit("PLAYER_STAMINA_CHANGED", motor.stamina, motor.maxStamina)
        end
    end
end

return MotorMoveSystem
