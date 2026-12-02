-- 局内白盒玩法状态：装配纯 ECSWorld、5 个确定顺序 System、策略化交互处理器、关卡实体与交互 HUD
local Class = require("core.Class")
local FlowStateBase = require("gameplay.flow.FlowStateBase")
local ECSWorld = require("gameplay.ecs.ECSWorld")
local Components = require("gameplay.ecs.Components")
local InteractSystem = require("gameplay.interact.InteractSystem")
local SupplyCrateHandler = require("gameplay.interact.SupplyCrateHandler")
local TerminalToggleHandler = require("gameplay.interact.TerminalToggleHandler")
local PickupHandler = require("gameplay.interact.PickupHandler")
local PlayerInputSystem = require("gameplay.systems.PlayerInputSystem")
local MotorMoveSystem = require("gameplay.systems.MotorMoveSystem")
local InteractScanSystem = require("gameplay.systems.InteractScanSystem")
local InteractExecuteSystem = require("gameplay.systems.InteractExecuteSystem")
local ViewSyncSystem = require("gameplay.systems.ViewSyncSystem")
local InteractHudPanel = require("ui.InteractHudPanel")
local UIManager = require("ui.UIManager")

local RaidState = Class("RaidState", FlowStateBase)

local HUD_PANEL_NAME = "InteractHud"

function RaidState:Ctor()
    RaidState.super.Ctor(self, "Raid")
    self._world = nil
    self._interactSystem = nil
    self._playerEntityId = nil
end

function RaidState:GetWorld()
    return self._world
end

function RaidState:GetPlayerEntity()
    if not self._world or not self._playerEntityId then
        return nil
    end
    return self._world:GetEntity(self._playerEntityId)
end

function RaidState:OnEnter(args)
    local app = self:GetApp()
    local cfgMgr = self:GetService("Config")
    local levelCfg = cfgMgr:GetTable("whitebox_level_config")

    -- 1. 重新绑定新场景中的主相机
    self:GetService("Camera"):BindMainCamera()

    -- 2. 构建策略化交互分发器并注册 3 类基础处理器
    self._interactSystem = InteractSystem.New()
    self._interactSystem:RegisterHandler("supply_crate", SupplyCrateHandler.New())
    self._interactSystem:RegisterHandler("terminal_toggle", TerminalToggleHandler.New())
    self._interactSystem:RegisterHandler("pickup", PickupHandler.New())

    -- 3. 创建纯 ECSWorld 并严格按既定管线顺序挂载 5 个 System
    self._world = ECSWorld.New(app)
    self._world:AddSystem(PlayerInputSystem.New())
    self._world:AddSystem(MotorMoveSystem.New())
    self._world:AddSystem(InteractScanSystem.New())
    self._world:AddSystem(InteractExecuteSystem.New(self._interactSystem))
    local viewSyncSystem = self._world:AddSystem(ViewSyncSystem.New())

    -- 4. 根据只读关卡配置生成玩家实体与全部可交互物实体
    self:_SpawnPlayer(cfgMgr, levelCfg.playerSpawn)
    self:_SpawnInteractables(cfgMgr, levelCfg.interactables)

    -- 5. 注册并打开 HUD 面板（挂载到 HUD 层）
    local ui = self:GetService("UI")
    ui:RegisterPanel(HUD_PANEL_NAME, InteractHudPanel, levelCfg.hudPrefabPath, UIManager.Layers.HUD)
    local player = self:GetPlayerEntity()
    local motor = player.components.Motor
    ui:Open(HUD_PANEL_NAME, {
        stamina = motor.stamina,
        maxStamina = motor.maxStamina,
    })

    -- 6. 首帧立即同步实体视图与相机跟随目标，避免进场景后首帧闪烁
    viewSyncSystem:OnUpdate(0)

    print(string.format(
        "[RaidState] 白盒局内 ECS 世界装配完成 | 玩家实体 #%d | 总实体数: %d",
        self._playerEntityId,
        self._world:GetEntityCount()
    ))
end

function RaidState:_SpawnPlayer(cfgMgr, spawnCfg)
    local charCfg = cfgMgr:GetById("character_config", spawnCfg.characterId)
    assert(charCfg ~= nil, "[RaidState] 未找到角色配置: " .. tostring(spawnCfg.characterId))

    local world = self._world
    local player = world:CreateEntity("Player")
    world:AddComponent(player, "PlayerTag", Components.PlayerTag())
    world:AddComponent(player, "Transform", Components.Transform(spawnCfg.x, spawnCfg.y, spawnCfg.z, spawnCfg.yaw))
    world:AddComponent(player, "Motor", Components.Motor(charCfg))
    world:AddComponent(player, "CameraFollow", Components.CameraFollow(charCfg.cameraLookAheadMax))
    world:AddComponent(player, "Interactor", Components.Interactor(charCfg.interactRadius, charCfg.interactAngleWeight))
    world:AddComponent(player, "View", Components.View(charCfg.prefabPath, nil))

    self._playerEntityId = player.id
end

function RaidState:_SpawnInteractables(cfgMgr, list)
    local world = self._world
    for i = 1, #list do
        local item = list[i]
        local cfg = cfgMgr:GetById("interactable_config", item.configId)
        if cfg then
            local entity = world:CreateEntity(item.configId)
            world:AddComponent(entity, "Transform", Components.Transform(item.x, item.y, item.z, item.yaw))
            world:AddComponent(entity, "Interactable", Components.Interactable(item.configId, cfg))
            world:AddComponent(entity, "View", Components.View(cfg.prefabPath, cfg.initialState))
        else
            print("[RaidState] 警告：跳过未知交互物配置 " .. tostring(item.configId))
        end
    end
end

function RaidState:OnUpdate(dt)
    if self._world then
        self._world:Update(dt)
    end
end

function RaidState:OnFixedUpdate(fixedDt)
    if self._world then
        self._world:FixedUpdate(fixedDt)
    end
end

function RaidState:OnLateUpdate(dt)
    if self._world then
        self._world:LateUpdate(dt)
    end
end

function RaidState:OnExit()
    local ui = self:GetService("UI")
    if ui:IsOpen(HUD_PANEL_NAME) then
        ui:Close(HUD_PANEL_NAME)
    end

    if self._world then
        self._world:Shutdown()
        self._world = nil
    end

    self._interactSystem = nil
    self._playerEntityId = nil
end

return RaidState
