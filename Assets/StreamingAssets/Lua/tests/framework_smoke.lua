-- 第一层基础框架全量验收自测脚本（覆盖 Class.lua、服务容器、事件、定时器、配置、存档、UI 与 C# 底座桥接）
local Class = require("core.Class")
local UIBase = require("ui.UIBase")
local UIManager = require("ui.UIManager")

local M = {}

local function testClassOOP()
    local EntityBase = Class("EntityBase")
    function EntityBase:Ctor(id)
        self.id = id
    end
    function EntityBase:Describe()
        return "Entity#" .. tostring(self.id)
    end

    local PlayerEntity = Class("PlayerEntity", EntityBase)
    function PlayerEntity:Ctor(id, name)
        PlayerEntity.super.Ctor(self, id)
        self.name = name
    end
    function PlayerEntity:Describe()
        return PlayerEntity.super.Describe(self) .. ":" .. self.name
    end

    local p = PlayerEntity.New(101, "Scout")
    assert(p:IsA(PlayerEntity) and p:IsA(EntityBase), "Class.IsA 继承判定失败")
    assert(PlayerEntity:IsSubClassOf(EntityBase), "Class.IsSubClassOf 判定失败")
    assert(p:Describe() == "Entity#101:Scout", "Class 方法重写或 super 调用失败")
    print("[FrameworkTest] PASS: Class.lua 面向对象继承与多态")
end

local function testEventBus(app)
    local bus = app:GetService("EventBus")
    local count = 0
    local onceCount = 0
    local target = { sum = 0 }

    bus:Subscribe("TEST_PING", function(self, delta)
        self.sum = self.sum + delta
        count = count + 1
    end, target)

    bus:SubscribeOnce("TEST_PING", function()
        onceCount = onceCount + 1
    end)

    bus:Emit("TEST_PING", 5)
    bus:Emit("TEST_PING", 7)
    assert(count == 2 and target.sum == 12, "EventBus 普通订阅计数错误")
    assert(onceCount == 1, "EventBus SubscribeOnce 执行次数错误")

    bus:UnsubscribeTarget(target)
    bus:Emit("TEST_PING", 10)
    assert(target.sum == 12, "EventBus UnsubscribeTarget 未生效")
    print("[FrameworkTest] PASS: EventBus 订阅、一次性触发与按目标退订")
end

local function testTimerManager(app)
    local timer = app:GetService("Timer")
    local afterHit = 0
    local everyHit = 0

    timer:After(0.5, function()
        afterHit = afterHit + 1
    end)

    timer:Every(0.25, function()
        everyHit = everyHit + 1
    end, nil, 3)

    app:Update(0.25)
    assert(afterHit == 0 and everyHit == 1, "Timer 0.25s 状态错误")
    app:Update(0.25)
    assert(afterHit == 1 and everyHit == 2, "Timer 0.50s 状态错误")
    app:Update(0.25)
    assert(afterHit == 1 and everyHit == 3, "Timer 0.75s 状态错误")
    app:Update(0.25)
    assert(everyHit == 3, "Timer 有限次循环未自动结束")
    print("[FrameworkTest] PASS: TimerManager 延时与有限循环")
end

local function testConfigReadOnly(app)
    local cfg = app:GetService("Config")
    local settings = cfg:GetTable("game_settings")
    assert(settings.frameworkVersion == "1.0.0-layer1", "Config 读取值不匹配")
    assert(settings.camera.offsetY == 14, "Config 嵌套读取不匹配")

    local writeOk = pcall(function()
        settings.camera.offsetY = 99
    end)
    assert(not writeOk, "ConfigManager 只读保护未拦截非法写入")
    print("[FrameworkTest] PASS: ConfigManager 只读配置加载与写入保护")
end

local function testSaveService(app)
    local save = app:GetService("Save")
    local testFile = "_framework_smoke_test.json"
    save:DeleteProfile(testFile)

    -- 先写入旧版 schemaVersion = 0 存档，验证自动迁移
    CS.Game.Core.SaveIO.WriteTextAtomic(testFile, '{"schemaVersion":0,"gold":50,"items":["medkit","ammo_556"]}')
    save:RegisterMigration(0, function(data)
        data.gold = (data.gold or 0) + 100
        data.migratedFlag = true
        return data
    end)

    local loaded, existed = save:LoadProfile(testFile)
    assert(existed == true, "SaveService 未识别已存在存档")
    assert(loaded.schemaVersion == 1, "SaveService schemaVersion 迁移失败")
    assert(loaded.gold == 150 and loaded.migratedFlag == true, "SaveService 迁移逻辑未生效")
    assert(#loaded.items == 2 and loaded.items[1] == "medkit", "SaveService 数组解析异常")

    save:DeleteProfile(testFile)
    assert(not save:Exists(testFile), "SaveService 清理测试存档失败")
    print("[FrameworkTest] PASS: SaveService 原子读写与 schemaVersion 自动迁移")
end

local function testUIManager(app)
    local ui = app:GetService("UI")
    local bus = app:GetService("EventBus")

    local DemoPanel = Class("DemoPanel", UIBase)
    function DemoPanel:OnCreate()
        self.createdCount = (self.createdCount or 0) + 1
        self.receivedEvents = 0
        self.timerTicks = 0
    end
    function DemoPanel:OnOpen(args)
        self.lastArg = args and args.msg or ""
        -- 使用 UIBase 沉底托管的事件订阅与定时器
        self:Subscribe("UI_DEMO_EVT", function(s)
            s.receivedEvents = s.receivedEvents + 1
        end)
        self:Every(0.1, function(s)
            s.timerTicks = s.timerTicks + 1
        end)
    end
    function DemoPanel:OnUpdate(dt)
        self.updatedTime = (self.updatedTime or 0) + dt
    end

    ui:RegisterPanel("DemoPopup", DemoPanel, nil, UIManager.Layers.Popup)
    local panel = ui:Open("DemoPopup", { msg = "hello-layer1" })
    assert(ui:IsOpen("DemoPopup") and panel.lastArg == "hello-layer1", "UIManager 打开界面失败")

    bus:Emit("UI_DEMO_EVT")
    app:Update(0.1)
    assert(panel.receivedEvents == 1, "UIBase 托管事件监听未触发")
    assert(panel.timerTicks == 1, "UIBase 托管定时器未触发")
    assert(panel.updatedTime >= 0.09, "UI 界面 OnUpdate 未驱动")

    ui:CloseLayer(UIManager.Layers.Popup)
    assert(not ui:IsOpen("DemoPopup"), "UIManager 按层级关闭失败")

    -- 关闭后托管事件与托管定时器均应已自动清理
    bus:Emit("UI_DEMO_EVT")
    app:Update(0.2)
    assert(panel.receivedEvents == 1, "UIBase 关闭后事件未自动退订")
    assert(panel.timerTicks == 1, "UIBase 关闭后定时器未自动取消")
    print("[FrameworkTest] PASS: UIBase 沉底托管与 UIManager 分层开关自动清理")
end

local function testEngineServices(app)
    local input = app:GetService("Input")
    local camera = app:GetService("Camera")
    local audio = app:GetService("Audio")
    local resource = app:GetService("Resource")

    local mx, my = input:GetMoveAxis()
    assert(type(mx) == "number" and type(my) == "number", "InputService GetMoveAxis 桥接失败")
    camera:SetOffset(0, 15, -11)
    camera:AddShake(0.2, 0.1)
    audio:SetMasterVolume(0.8)
    assert(resource:GetPoolInactiveCount("missing_key") == 0, "PoolManager 查询失败")

    -- 验证 C# UIRootCanvas 四层级创建与查询
    local hudRoot = CS.Game.Core.EngineFacade.GetUILayerRoot("HUD")
    local toastRoot = CS.Game.Core.EngineFacade.GetUILayerRoot("Toast")
    assert(hudRoot ~= nil and toastRoot ~= nil, "UIRootCanvas 层级初始化失败")
    print("[FrameworkTest] PASS: EngineFacade / Input / Camera / Audio / Pool / UIRoot 桥接")
end

function M.RunAll()
    local app = GameAppInstance
    assert(app ~= nil and app:IsRunning(), "GameApp 尚未启动")

    testClassOOP()
    testEventBus(app)
    testTimerManager(app)
    testConfigReadOnly(app)
    testSaveService(app)
    testUIManager(app)
    testEngineServices(app)

    print("[FrameworkTest] ALL 7 SUITES PASSED")
end

return M
