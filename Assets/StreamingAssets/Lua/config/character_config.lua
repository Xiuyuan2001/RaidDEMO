-- 角色属性只读配置表（移动速度、冲刺倍率、体力消耗恢复、交互半径与相机前瞻参数）
return {
    scout = {
        id = "scout",
        displayName = "侦察干员",
        prefabPath = "Prefabs/Player_Scout",
        moveSpeed = 6.5,
        sprintMultiplier = 1.55,
        turnSpeed = 14.0,
        maxStamina = 100.0,
        staminaDrainRate = 28.0,
        staminaRecoverRate = 18.0,
        staminaRecoverDelay = 0.8,
        interactRadius = 2.6,
        interactAngleWeight = 0.65,
        cameraLookAheadMax = 2.5,
    },
}
