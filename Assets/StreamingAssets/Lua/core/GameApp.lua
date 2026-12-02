-- Lua 顶层应用根对象：统一装配并驱动第一层基础框架服务与第二层流程状态机
local Class = require("core.Class")
local ServiceContainer = require("core.ServiceContainer")
local EventBus = require("core.EventBus")
local TimerManager = require("core.TimerManager")
local ConfigManager = require("core.ConfigManager")
local SaveService = require("services.SaveService")
local ResourceService = require("services.ResourceService")
local InputService = require("services.InputService")
local CameraService = require("services.CameraService")
local AudioService = require("services.AudioService")
local UIManager = require("ui.UIManager")
local FlowFSM = require("gameplay.flow.FlowFSM")
local BootState = require("gameplay.flow.BootState")
local RaidState = require("gameplay.flow.RaidState")

local GameApp = Class("GameApp")

function GameApp:Ctor()
    self._services = ServiceContainer.New()
    self._running = false
    self._started = false
end

function GameApp:Init()
    if self._running then
        return
    end

    -- 按基础依赖顺序注册第一层全部框架服务与流程状态机
    self._services:Register("EventBus", EventBus.New())
    self._services:Register("Timer", TimerManager.New())
    self._services:Register("Config", ConfigManager.New())
    self._services:Register("Save", SaveService.New(1))
    self._services:Register("Resource", ResourceService.New())
    self._services:Register("Input", InputService.New())
    self._services:Register("Camera", CameraService.New())
    self._services:Register("Audio", AudioService.New())
    self._services:Register("UI", UIManager.New())

    local flow = self._services:Register("Flow", FlowFSM.New())
    flow:RegisterState("Boot", BootState.New())
    flow:RegisterState("Raid", RaidState.New())

    self._services:InitAll(self)
    self._running = true

    local settings = self:GetService("Config"):GetTable("game_settings")
    print("[GameApp] 框架与玩法服务初始化完成 | 版本: " .. tostring(settings.frameworkVersion))
end

--- 在 C# LuaBootstrap 完成全部委托与 SceneManager.sceneLoaded 绑定后启动主流程
function GameApp:Start()
    if not self._running or self._started then
        return
    end

    self._started = true
    if CS.UnityEngine.Application.isPlaying then
        self:GetService("Flow"):ChangeState("Boot")
    end
end

function GameApp:OnSceneLoaded(sceneName)
    if not self._running then
        return
    end
    self:GetService("Flow"):OnSceneLoaded(sceneName)
end

function GameApp:GetService(name)
    return self._services:Get(name)
end

function GameApp:IsRunning()
    return self._running
end

function GameApp:Update(dt)
    if not self._running then
        return
    end
    self._services:UpdateAll(dt)
end

function GameApp:FixedUpdate(fixedDt)
    if not self._running then
        return
    end
    self._services:FixedUpdateAll(fixedDt)
end

function GameApp:LateUpdate(dt)
    if not self._running then
        return
    end
    self._services:LateUpdateAll(dt)
end

function GameApp:Shutdown()
    if not self._running then
        return
    end
    self._running = false
    self._started = false
    self._services:ShutdownAll()
    print("[GameApp] 框架与玩法服务已按逆序完成释放")
end

return GameApp
