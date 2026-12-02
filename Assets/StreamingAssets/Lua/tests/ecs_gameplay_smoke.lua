-- 第二层纯 ECS 移动与交互玩法全量验收自测脚本
-- 覆盖：只读配置表、ECSWorld 查询缓存、移动/冲刺/体力/转向、交互扫描择优、瞬时与长按中断/冷却、3 类策略处理器、UIBase+InteractHudPanel 与 FlowFSM
local Class = require("core.Class")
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
local FlowFSM = require("gameplay.flow.FlowFSM")
local FlowStateBase = require("gameplay.flow.FlowStateBase")
local InteractHudPanel = require("ui.InteractHudPanel")

local M = {}

local function approx(a, b, eps)
    return math.abs(a - b) <= (eps or 0.001)
end

--- 在测试期间临时替换 InputService 方法并在结束时可靠恢复
local function withMockInput(app, mockState, fn)
    local input = app:GetService("Input")
    local origMove = input.GetMoveAxis
    local origSprint = input.IsSprintHeld
    local origAim = input.TryGetAimWorldPoint
    local origDown = input.IsInteractDown
    local origHeld = input.IsInteractHeld

    input.GetMoveAxis = function()
        return mockState.mx or 0, mockState.mz or 0
    end
    input.IsSprintHeld = function()
        return mockState.sprint == true
    end
    input.TryGetAimWorldPoint = function()
        if mockState.hasAim then
            return true, mockState.aimX or 0, 0, mockState.aimZ or 0
        end
        return false, 0, 0, 0
    end
    input.IsInteractDown = function()
        return mockState.interactDown == true
    end
    input.IsInteractHeld = function()
        return mockState.interactHeld == true
    end

    local ok, err = pcall(fn)

    input.GetMoveAxis = origMove
    input.IsSprintHeld = origSprint
    input.TryGetAimWorldPoint = origAim
    input.IsInteractDown = origDown
    input.IsInteractHeld = origHeld

    if not ok then
        error(err, 0)
    end
end

local function createMockBinder()
    local binder = {
        active = {},
        texts = {},
        fills = {},
        clicksCleared = 0,
    }
    function binder:GetObject(key) return nil end
    function binder:GetGameObject(key) return nil end
    function binder:SetActive(key, visible) self.active[key] = visible end
    function binder:SetText(key, text) self.texts[key] = text end
    function binder:SetFillAmount(key, ratio) self.fills[key] = ratio end
    function binder:BindClick(key, cb) end
    function binder:UnbindClick(key) end
    function binder:ClearClicks() self.clicksCleared = self.clicksCleared + 1 end
    return binder
end

local function testConfigsReadOnly(app)
    local cfg = app:GetService("Config")
    local charCfg = cfg:GetById("character_config", "scout")
    local crateCfg = cfg:GetById("interactable_config", "supply_crate")
    local termCfg = cfg:GetById("interactable_config", "security_terminal")
    local pickupCfg = cfg:GetById("interactable_config", "ground_pickup")
    local levelCfg = cfg:GetTable("whitebox_level_config")

    assert(charCfg and charCfg.moveSpeed > 0, "character_config 缺失 scout")
    assert(crateCfg and crateCfg.duration > 0 and crateCfg.maxUses == 1, "interactable_config 补给箱配置异常")
    assert(termCfg and termCfg.cooldown > 0 and termCfg.maxUses < 0, "interactable_config 终端配置异常")
    assert(pickupCfg and pickupCfg.duration == 0 and pickupCfg.maxUses == 1, "interactable_config 拾取物配置异常")
    assert(levelCfg.sceneName == "Raid_Whitebox" and #levelCfg.interactables == 7, "whitebox_level_config 场景或交互物数量异常")

    local writeOk = pcall(function()
        charCfg.moveSpeed = 999
    end)
    assert(not writeOk, "只读配置表未拦截非法修改")
    print("[Layer2Test] PASS: 3 份玩法只读配置加载与写入保护")
end

local function testECSWorldAndQueryCache(app)
    local world = ECSWorld.New(app)
    local e1 = world:CreateEntity("Player")
    local e2 = world:CreateEntity("Crate")
    world:AddComponent(e1, "Transform", Components.Transform(0, 0, 0, 0))
    world:AddComponent(e1, "Motor", Components.Motor({ moveSpeed = 6 }))
    world:AddComponent(e2, "Transform", Components.Transform(2, 0, 0, 0))

    local q1 = world:Query("Transform", "Motor")
    local q2 = world:Query("Transform", "Motor")
    assert(#q1 == 1 and q1[1].id == e1.id, "ECSWorld Query 匹配结果错误")
    assert(q1 == q2, "ECSWorld 稳态帧 Query 未命中缓存")

    world:RemoveComponent(e1, "Motor")
    local q3 = world:Query("Transform", "Motor")
    assert(#q3 == 0, "ECSWorld RemoveComponent 后缓存未失效")

    world:DestroyEntity(e2.id)
    assert(world:GetEntityCount() == 1 and world:GetEntity(e2.id) == nil, "ECSWorld DestroyEntity 失败")
    world:Shutdown()
    print("[Layer2Test] PASS: ECSWorld 实体组件管理与轻量查询缓存")
end

local function testMovementAndStamina(app)
    local cfg = app:GetService("Config"):GetById("character_config", "scout")
    local bus = app:GetService("EventBus")
    local mockInput = { mx = 0, mz = 1, sprint = false, hasAim = false }

    local lastStamina = nil
    local subId = bus:Subscribe("PLAYER_STAMINA_CHANGED", function(val)
        lastStamina = val
    end)

    withMockInput(app, mockInput, function()
        local world = ECSWorld.New(app)
        world:AddSystem(PlayerInputSystem.New())
        world:AddSystem(MotorMoveSystem.New())

        local player = world:CreateEntity("Player")
        world:AddComponent(player, "PlayerTag", Components.PlayerTag())
        local tf = world:AddComponent(player, "Transform", Components.Transform(0, 0, 0, 0))
        local motor = world:AddComponent(player, "Motor", Components.Motor(cfg))

        -- 1. 普通行走 0.5 秒
        world:Update(0.5)
        assert(approx(tf.z, cfg.moveSpeed * 0.5, 0.01), "普通行走位移不匹配")
        assert(approx(motor.stamina, cfg.maxStamina, 0.01), "普通行走不应消耗体力")

        -- 2. 冲刺 0.5 秒
        local zBeforeSprint = tf.z
        mockInput.sprint = true
        world:Update(0.5)
        local expectedSprintDelta = cfg.moveSpeed * cfg.sprintMultiplier * 0.5
        assert(approx(tf.z - zBeforeSprint, expectedSprintDelta, 0.01), "冲刺位移倍率不匹配")
        assert(approx(motor.stamina, cfg.maxStamina - cfg.staminaDrainRate * 0.5, 0.01), "冲刺体力消耗不匹配")
        assert(lastStamina ~= nil and approx(lastStamina, motor.stamina, 0.01), "未派发 PLAYER_STAMINA_CHANGED 事件")

        -- 3. 停止冲刺后延迟窗口内不恢复，超过延迟窗口后开始恢复
        mockInput.sprint = false
        mockInput.mz = 0
        local staminaAfterSprint = motor.stamina
        world:Update(cfg.staminaRecoverDelay * 0.5)
        assert(approx(motor.stamina, staminaAfterSprint, 0.01), "体力恢复延迟窗口未生效")
        world:Update(cfg.staminaRecoverDelay)
        world:Update(0.5)
        assert(motor.stamina > staminaAfterSprint, "体力超过延迟窗口后未恢复")

        -- 4. 鼠标瞄准 +X 方向，角色朝向平滑转向 90 度
        mockInput.hasAim = true
        mockInput.aimX = tf.x + 10
        mockInput.aimZ = tf.z
        for _ = 1, 10 do
            world:Update(0.1)
        end
        assert(approx(tf.yaw, 90, 1.5), "鼠标瞄准平滑转向角度异常: " .. tostring(tf.yaw))

        world:Shutdown()
    end)

    bus:Unsubscribe("PLAYER_STAMINA_CHANGED", subId)
    print("[Layer2Test] PASS: PlayerInputSystem + MotorMoveSystem 移动/冲刺/体力/瞄准转向")
end

local function testInteractScanScoring(app)
    local bus = app:GetService("EventBus")
    local pickupCfg = app:GetService("Config"):GetById("interactable_config", "ground_pickup")

    local latestTarget = nil
    local changeCount = 0
    local subId = bus:Subscribe("INTERACT_TARGET_CHANGED", function(info)
        latestTarget = info
        changeCount = changeCount + 1
    end)

    local world = ECSWorld.New(app)
    world:AddSystem(InteractScanSystem.New())

    local player = world:CreateEntity("Player")
    local ptf = world:AddComponent(player, "Transform", Components.Transform(0, 0, 0, 0))
    local interactor = world:AddComponent(player, "Interactor", Components.Interactor(2.6, 0.65))

    -- 目标 A 在正后方 1.5m，目标 B 在正前方 1.5m
    local targetA = world:CreateEntity("BackTarget")
    world:AddComponent(targetA, "Transform", Components.Transform(0, 0, -1.5, 0))
    world:AddComponent(targetA, "Interactable", Components.Interactable("ground_pickup", pickupCfg))
    local viewA = world:AddComponent(targetA, "View", Components.View("", "active"))

    local targetB = world:CreateEntity("FrontTarget")
    world:AddComponent(targetB, "Transform", Components.Transform(0, 0, 1.5, 0))
    world:AddComponent(targetB, "Interactable", Components.Interactable("ground_pickup", pickupCfg))
    local viewB = world:AddComponent(targetB, "View", Components.View("", "active"))

    world:Update(0.016)
    assert(interactor.currentTargetId == targetB.id, "等距目标应优先选择角色面朝方向目标 B")
    assert(viewB.highlighted and viewB.dirtyHighlight, "新目标高亮脏标记未设置")
    assert(latestTarget ~= nil and latestTarget.entityId == targetB.id, "INTERACT_TARGET_CHANGED 未正确派发")

    -- 角色转身朝向 -Z，应切换为目标 A 并取消 B 的高亮
    ptf.yaw = 180
    world:Update(0.016)
    assert(interactor.currentTargetId == targetA.id, "转身后面朝目标应切换为目标 A")
    assert(not viewB.highlighted and viewB.dirtyHighlight, "旧目标高亮未取消")
    assert(viewA.highlighted and viewA.dirtyHighlight, "切换后新目标未设置高亮")

    -- 远离所有目标
    ptf.x = 50
    world:Update(0.016)
    assert(interactor.currentTargetId == nil and latestTarget == nil and changeCount == 3, "远离范围后目标未清空")

    world:Shutdown()
    bus:Unsubscribe("INTERACT_TARGET_CHANGED", subId)
    print("[Layer2Test] PASS: InteractScanSystem 距离+朝向综合择优与高亮脏标记")
end

local function testInteractExecuteAndHandlers(app)
    local cfgMgr = app:GetService("Config")
    local bus = app:GetService("EventBus")
    local crateCfg = cfgMgr:GetById("interactable_config", "supply_crate")
    local termCfg = cfgMgr:GetById("interactable_config", "security_terminal")
    local pickupCfg = cfgMgr:GetById("interactable_config", "ground_pickup")

    local executedEvents = {}
    local progressEvents = {}
    local subExec = bus:Subscribe("INTERACT_EXECUTED", function(res)
        executedEvents[#executedEvents + 1] = res
    end)
    local subProg = bus:Subscribe("INTERACT_PROGRESS", function(ratio, active)
        progressEvents[#progressEvents + 1] = { ratio = ratio, active = active }
    end)

    local mockInput = { interactDown = false, interactHeld = false }

    withMockInput(app, mockInput, function()
        local interactSystem = InteractSystem.New()
        interactSystem:RegisterHandler("supply_crate", SupplyCrateHandler.New())
        interactSystem:RegisterHandler("terminal_toggle", TerminalToggleHandler.New())
        interactSystem:RegisterHandler("pickup", PickupHandler.New())

        local world = ECSWorld.New(app)
        world:AddSystem(InteractScanSystem.New())
        world:AddSystem(InteractExecuteSystem.New(interactSystem))

        local player = world:CreateEntity("Player")
        local ptf = world:AddComponent(player, "Transform", Components.Transform(0, 0, 0, 0))
        local interactor = world:AddComponent(player, "Interactor", Components.Interactor(2.6, 0.65))

        -- 1. 地面拾取物（瞬时触发 + 一次消耗）
        local pickup = world:CreateEntity("Pickup")
        world:AddComponent(pickup, "Transform", Components.Transform(0, 0, 1.0, 0))
        local pickupComp = world:AddComponent(pickup, "Interactable", Components.Interactable("ground_pickup", pickupCfg))
        local pickupView = world:AddComponent(pickup, "View", Components.View("", "active"))

        mockInput.interactDown = true
        mockInput.interactHeld = true
        world:Update(0.016)
        assert(pickupComp.usesLeft == 0 and not pickupComp.enabled, "Pickup 处理器未扣减次数并禁用")
        assert(pickupView.visualState == "collected" and pickupView.dirtyVisualState, "Pickup 视觉状态未切换为 collected")
        assert(#executedEvents == 1 and executedEvents[1].interactType == "pickup", "Pickup 未派发 INTERACT_EXECUTED")

        -- 2. 安防终端（瞬时开关翻转 + 冷却拦截 + 冷却后二次翻转）
        local terminal = world:CreateEntity("Terminal")
        world:AddComponent(terminal, "Transform", Components.Transform(10, 0, 0, 0))
        local termComp = world:AddComponent(terminal, "Interactable", Components.Interactable("security_terminal", termCfg))
        local termView = world:AddComponent(terminal, "View", Components.View("", "off"))
        ptf.x, ptf.z = 9.0, 0

        mockInput.interactDown = true
        mockInput.interactHeld = false
        world:Update(0.016)
        assert(termComp.isToggled == true and termComp.remainingCooldown > 0, "Terminal 首次切换或冷却启动失败")
        assert(termView.visualState == "on", "Terminal 开启态视觉状态错误")

        -- 冷却中再次按下应被忽略
        world:Update(0.3)
        assert(termComp.isToggled == true, "Terminal 冷却期间不应再次切换")

        -- 冷却结束后可再次切换回关闭态
        mockInput.interactDown = false
        world:Update(0.8)
        assert(termComp.remainingCooldown == 0, "Terminal 冷却倒计时未归零")
        mockInput.interactDown = true
        world:Update(0.016)
        assert(termComp.isToggled == false and termView.visualState == "off", "Terminal 冷却结束后二次翻转失败")

        -- 3. 补给箱（长按读条 -> 松手自动中断 -> 完整长按完成）
        local crate = world:CreateEntity("Crate")
        world:AddComponent(crate, "Transform", Components.Transform(20, 0, 0, 0))
        local crateComp = world:AddComponent(crate, "Interactable", Components.Interactable("supply_crate", crateCfg))
        local crateView = world:AddComponent(crate, "View", Components.View("", "closed"))
        ptf.x, ptf.z = 19.0, 0

        -- 开始长按 0.5 秒（总需 1.2 秒）
        mockInput.interactDown = true
        mockInput.interactHeld = true
        world:Update(0.5)
        assert(interactor.holdingTargetId == crate.id and approx(interactor.holdElapsed, 0.5, 0.01), "长按读条未正常启动推进")

        -- 中途松手，读条自动中断重置
        mockInput.interactDown = false
        mockInput.interactHeld = false
        world:Update(0.1)
        assert(interactor.holdingTargetId == nil and interactor.holdElapsed == 0, "松手后长按读条未自动中断")
        assert(crateComp.enabled and crateComp.usesLeft == 1, "中断后补给箱不应被消耗")

        -- 重新长按 0.4s x 3 = 1.2s 完成开启
        mockInput.interactDown = true
        mockInput.interactHeld = true
        world:Update(0.4)
        mockInput.interactDown = false
        world:Update(0.4)
        world:Update(0.4)
        assert(crateComp.usesLeft == 0 and not crateComp.enabled, "补给箱完成长按后未扣减次数并禁用")
        assert(crateView.visualState == "opened" and crateView.dirtyVisualState, "补给箱开启后视觉状态未切换为 opened")
        assert(#executedEvents == 4 and executedEvents[4].interactType == "supply_crate", "补给箱完成未派发 INTERACT_EXECUTED")
        assert(#progressEvents >= 4, "长按过程未派发 INTERACT_PROGRESS")

        world:Shutdown()
    end)

    bus:Unsubscribe("INTERACT_EXECUTED", subExec)
    bus:Unsubscribe("INTERACT_PROGRESS", subProg)
    print("[Layer2Test] PASS: InteractExecuteSystem 瞬时/长按中断/冷却与 3 类策略处理器")
end

local function testInteractHudPanel(app)
    local bus = app:GetService("EventBus")
    local binder = createMockBinder()
    local panel = InteractHudPanel.New("TestInteractHud", app)
    panel:InternalCreate(nil, binder)
    panel:InternalOpen({ stamina = 100, maxStamina = 100 })

    assert(binder.active.PromptRoot == false and binder.active.ToastRoot == false, "HUD 打开后默认隐显态错误")
    assert(approx(binder.fills.StaminaFill, 1.0, 0.01), "HUD 初始体力条比例错误")

    bus:Emit("PLAYER_STAMINA_CHANGED", 50, 100)
    assert(approx(binder.fills.StaminaFill, 0.5, 0.01) and binder.texts.StaminaText == "体力 50 / 100", "HUD 体力刷新失败")

    bus:Emit("INTERACT_TARGET_CHANGED", { promptText = "长按搜刮补给箱" })
    assert(binder.active.PromptRoot == true and binder.texts.PromptLabelText == "长按搜刮补给箱", "HUD 交互提示刷新失败")

    bus:Emit("INTERACT_PROGRESS", 0.75, true)
    assert(binder.active.ProgressRoot == true and approx(binder.fills.ProgressFill, 0.75, 0.01), "HUD 长按读条刷新失败")

    bus:Emit("INTERACT_EXECUTED", { message = "已拾取: 加密硬盘" })
    assert(binder.active.ToastRoot == true and binder.texts.ToastText == "已拾取: 加密硬盘", "HUD Toast 显示失败")

    -- 推进 Timer 2.5 秒，验证 UIBase:After 托管定时器自动隐藏 Toast
    app:Update(2.5)
    assert(binder.active.ToastRoot == false, "HUD Toast 超时未自动隐藏")

    -- 关闭界面后事件应已由 UIBase 自动退订
    panel:InternalClose()
    bus:Emit("PLAYER_STAMINA_CHANGED", 10, 100)
    assert(approx(binder.fills.StaminaFill, 0.5, 0.01), "InteractHudPanel 关闭后未自动退订事件")
    panel:InternalDestroy()
    print("[Layer2Test] PASS: InteractHudPanel 继承 UIBase 事件/定时器托管与刷新闭环")
end

local function testFlowFSM(app)
    local fsm = FlowFSM.New()
    fsm:OnInit(app)

    local log = {}
    local StateA = Class("StateA", FlowStateBase)
    function StateA:OnEnter() log[#log + 1] = "enter_A" end
    function StateA:OnSceneLoaded(name)
        log[#log + 1] = "scene_" .. name
        self:GetFSM():ChangeState("B")
    end
    function StateA:OnExit() log[#log + 1] = "exit_A" end

    local StateB = Class("StateB", FlowStateBase)
    function StateB:OnEnter() log[#log + 1] = "enter_B" end

    fsm:RegisterState("A", StateA.New("A"))
    fsm:RegisterState("B", StateB.New("B"))
    fsm:ChangeState("A")
    fsm:OnSceneLoaded("Raid_Whitebox")

    assert(fsm:GetCurrentStateName() == "B", "FlowFSM 场景回调驱动状态切换失败")
    assert(#log == 4 and log[1] == "enter_A" and log[2] == "scene_Raid_Whitebox" and log[3] == "exit_A" and log[4] == "enter_B", "FlowFSM 生命周期顺序异常")
    fsm:OnShutdown()
    print("[Layer2Test] PASS: FlowFSM 状态流转与场景加载回调分发")
end

function M.RunAll()
    local app = GameAppInstance
    assert(app ~= nil and app:IsRunning(), "GameApp 尚未启动")

    testConfigsReadOnly(app)
    testECSWorldAndQueryCache(app)
    testMovementAndStamina(app)
    testInteractScanScoring(app)
    testInteractExecuteAndHandlers(app)
    testInteractHudPanel(app)
    testFlowFSM(app)

    print("[Layer2Test] ALL 7 ECS GAMEPLAY SUITES PASSED")
end

return M
