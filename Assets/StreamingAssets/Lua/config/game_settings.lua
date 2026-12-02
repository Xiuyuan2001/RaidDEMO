-- 基础框架只读配置表（用于验证 ConfigManager 加载、只读保护与热更覆盖）
return {
    frameworkVersion = "1.0.0-layer1",
    camera = {
        offsetX = 0,
        offsetY = 14,
        offsetZ = -10,
        followSmoothness = 10,
        aimLookAheadMax = 2.5,
    },
    save = {
        schemaVersion = 1,
        defaultProfileFile = "profile.json",
    },
    ui = {
        defaultLayers = { "HUD", "Window", "Popup", "Toast" },
    },
}
