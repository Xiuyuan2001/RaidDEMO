-- 白盒测试关卡只读配置表：声明目标场景名、玩家出生点与场景可交互物分布
return {
    sceneName = "Raid_Whitebox",
    hudPrefabPath = "Prefabs/UI/UI_InteractHud",
    playerSpawn = {
        characterId = "scout",
        x = 0.0,
        y = 0.0,
        z = 0.0,
        yaw = 0.0,
    },
    interactables = {
        { configId = "ground_pickup", x = 0.0, y = 0.0, z = 4.0, yaw = 0.0 },
        { configId = "supply_crate", x = 3.5, y = 0.0, z = 3.5, yaw = 225.0 },
        { configId = "security_terminal", x = -3.5, y = 0.0, z = 3.5, yaw = 135.0 },
        { configId = "supply_crate", x = -4.5, y = 0.0, z = 9.5, yaw = 180.0 },
        { configId = "security_terminal", x = 9.5, y = 0.0, z = 0.0, yaw = 270.0 },
        { configId = "ground_pickup", x = 4.5, y = 0.0, z = -3.5, yaw = 45.0 },
        { configId = "ground_pickup", x = -4.5, y = 0.0, z = -3.5, yaw = 315.0 },
    },
}
