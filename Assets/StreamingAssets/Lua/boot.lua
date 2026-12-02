-- 游戏 Lua 启动入口脚本（负责输出版本信息、装配 GameApp 并向 C# 暴露主循环与场景切换钩子）
local luaVersion = _VERSION or "unknown"
print("[BootLua] 入口加载成功 | Lua 版本: " .. tostring(luaVersion))

local info = require("game_info")
print("[BootLua] 配置模块生效 | 标签: " .. tostring(info.tag) .. " | 版本: " .. tostring(info.version))

-- 挂载全局 Class 便捷引用，同时各模块亦可显式 require("core.Class")
Class = require("core.Class")

local GameApp = require("core.GameApp")
local app = GameApp.New()
app:Init()      -- 初始化 ECS 管线、服务注册表、全局事件总线、Lua 协程调度器等核心模块（这些模块统一注册在 GameApp/ServiceContainer 中）

-- 供全局及测试访问的唯一应用实例
GameAppInstance = app

-- 向 C# LuaBootstrap 暴露统一生命周期与场景加载入口
function OnGameStart()
    app:Start()
end

function OnGameSceneLoaded(sceneName)
    app:OnSceneLoaded(sceneName)
end

function OnGameUpdate(dt)
    app:Update(dt)
end

function OnGameFixedUpdate(fixedDt)
    app:FixedUpdate(fixedDt)
end

function OnGameLateUpdate(dt)
    app:LateUpdate(dt)
end

function OnGameShutdown()
    app:Shutdown()
end
