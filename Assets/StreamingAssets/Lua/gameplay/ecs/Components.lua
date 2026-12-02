-- 纯 ECS 组件数据工厂：所有组件均为纯数据表，不包含 Update 或任何业务方法，
-- 便于系统解耦遍历、快照序列化与运行状态重置。
local Components = {}

--- 空间变换组件（世界坐标与绕 Y 轴朝向角）
function Components.Transform(x, y, z, yaw)
    return {
        x = x or 0,
        y = y or 0,
        z = z or 0,
        yaw = yaw or 0,
    }
end

--- 角色移动与体力组件（由 PlayerInputSystem 写入意图，由 MotorMoveSystem 计算速度与体力）
function Components.Motor(cfg)
    local maxStamina = cfg.maxStamina or 100
    return {
        moveSpeed = cfg.moveSpeed or 6.0,
        sprintMultiplier = cfg.sprintMultiplier or 1.5,
        turnSpeed = cfg.turnSpeed or 14.0,
        maxStamina = maxStamina,
        stamina = maxStamina,
        drainRate = cfg.staminaDrainRate or 25.0,
        recoverRate = cfg.staminaRecoverRate or 18.0,
        recoverDelay = cfg.staminaRecoverDelay or 0.8,
        recoverCooldown = 0,
        isSprinting = false,
        inputX = 0,
        inputZ = 0,
        vx = 0,
        vz = 0,
        aimX = 0,
        aimZ = 0,
        hasAim = false,
        _staminaInitialized = false,
    }
end

--- 玩家标记组件（用于筛选本地玩家实体）
function Components.PlayerTag()
    return {}
end

--- 俯视角相机前瞻跟随参数组件
function Components.CameraFollow(lookAheadMax)
    return {
        lookAheadMax = lookAheadMax or 2.5,
    }
end

--- 场景表现同步组件（由各业务系统写状态与脏标记，由 ViewSyncSystem 集中同步至 C#）
function Components.View(prefabPath, initialVisualState)
    return {
        prefabPath = prefabPath or "",
        spawned = false,
        highlighted = false,
        dirtyHighlight = false,
        visualState = initialVisualState or "",
        dirtyVisualState = (initialVisualState ~= nil and #initialVisualState > 0),
        _lastSyncedYaw = nil,
    }
end

--- 可交互物数据组件（由配置初始化，由 InteractExecuteSystem 与策略处理器更新状态）
function Components.Interactable(configId, cfg)
    return {
        configId = configId,
        interactType = cfg.interactType,
        promptText = cfg.promptText or "交互",
        duration = cfg.duration or 0,
        cooldown = cfg.cooldown or 0,
        remainingCooldown = 0,
        usesLeft = cfg.maxUses or 1, -- < 0 表示无限次使用
        isToggled = false,
        enabled = true,
    }
end

--- 交互发起者组件（存储扫描范围、朝向权重、当前锁定目标与长按读条状态）
function Components.Interactor(radius, angleWeight)
    return {
        radius = radius or 2.5,
        angleWeight = angleWeight or 0.65,
        currentTargetId = nil,
        holdingTargetId = nil,
        holdElapsed = 0,
    }
end

return Components
