-- 所有 Lua UI 面板的统一基类：
-- 将界面生命周期、EventBus 事件托管订阅、Timer 定时器托管以及通用 UIViewBinder 控件操作全部沉底，
-- 子类只需专注界面展示与交互响应，关闭面板时由基类统一完成退订、取消定时器与按钮解绑。
local Class = require("core.Class")

local UIBase = Class("UIBase")

--- 判断 Unity 原生对象或测试 Mock 对象是否仍有效（兼容退出运行期 Unity 先行销毁对象的场景）
local function isAlive(obj)
    if not obj then
        return false
    end
    local facade = CS and CS.Game and CS.Game.Core and CS.Game.Core.EngineFacade
    if facade and facade.IsUnityObjectAlive then
        return facade.IsUnityObjectAlive(obj)
    end
    return true
end

function UIBase:Ctor(panelName, app)
    self._panelName = panelName
    self._app = app
    self._gameObject = nil
    self._binder = nil
    self._isOpen = false
    self._isCreated = false
end

function UIBase:GetName()
    return self._panelName
end

function UIBase:IsOpen()
    return self._isOpen
end

function UIBase:GetApp()
    return self._app
end

function UIBase:GetService(name)
    return self._app:GetService(name)
end

-- =========================================================================
-- 事件与定时器托管（内部绑定 self，界面关闭时统一回收）
-- =========================================================================

--- 托管订阅全局事件：回调首参自动为 self，界面关闭时自动退订
function UIBase:Subscribe(eventName, handler)
    return self._app:GetService("EventBus"):Subscribe(eventName, handler, self)
end

--- 托管一次性事件订阅
function UIBase:SubscribeOnce(eventName, handler)
    return self._app:GetService("EventBus"):SubscribeOnce(eventName, handler, self)
end

--- 托管单次延时定时器：界面关闭时自动取消
function UIBase:After(delay, callback)
    return self._app:GetService("Timer"):After(delay, callback, self)
end

--- 托管循环定时器：界面关闭时自动取消
function UIBase:Every(interval, callback, repeatCount)
    return self._app:GetService("Timer"):Every(interval, callback, self, repeatCount)
end

--- 取消单个托管定时器
function UIBase:CancelTimer(timerId)
    if timerId ~= nil then
        self._app:GetService("Timer"):Cancel(timerId)
    end
end

-- =========================================================================
-- 通用控件操作沉底（统一经由 UIViewBinder 操作，避免子类重复样板代码）
-- =========================================================================

function UIBase:GetWidget(key)
    if not isAlive(self._binder) then
        return nil
    end
    return self._binder:GetObject(key)
end

function UIBase:GetWidgetGameObject(key)
    if not isAlive(self._binder) then
        return nil
    end
    return self._binder:GetGameObject(key)
end

function UIBase:SetActive(key, visible)
    if isAlive(self._binder) then
        self._binder:SetActive(key, visible == true)
    end
end

function UIBase:SetText(key, text)
    if isAlive(self._binder) then
        self._binder:SetText(key, tostring(text or ""))
    end
end

function UIBase:SetFillAmount(key, ratio)
    if isAlive(self._binder) then
        self._binder:SetFillAmount(key, ratio or 0)
    end
end

function UIBase:BindClick(key, callback)
    if not isAlive(self._binder) then
        return
    end
    if callback == nil then
        self._binder:UnbindClick(key)
        return
    end
    self._binder:BindClick(key, function()
        callback(self)
    end)
end

-- =========================================================================
-- 框架内部生命周期调度（由 UIManager 调用，子类不直接覆写）
-- =========================================================================

function UIBase:InternalCreate(gameObject, binder)
    if self._isCreated then
        return
    end
    self._gameObject = gameObject
    self._binder = binder
    self._isCreated = true
    self:OnCreate()
end

function UIBase:InternalOpen(args)
    if isAlive(self._gameObject) then
        self._gameObject:SetActive(true)
    end
    self._isOpen = true
    self:OnOpen(args)
end

function UIBase:InternalClose()
    if not self._isOpen then
        return
    end
    self._isOpen = false
    self:OnClose()

    -- 统一清理本面板托管的全部事件订阅、定时器与按钮点击委托，杜绝回调泄漏
    self._app:GetService("EventBus"):UnsubscribeTarget(self)
    self._app:GetService("Timer"):CancelByTarget(self)
    if isAlive(self._binder) then
        self._binder:ClearClicks()
    end

    if isAlive(self._gameObject) then
        self._gameObject:SetActive(false)
    end
end

function UIBase:InternalDestroy()
    if self._isOpen then
        self:InternalClose()
    end
    if self._isCreated then
        self:OnDestroy()
        self._isCreated = false
    end
    if isAlive(self._binder) then
        self._binder:ClearClicks()
    end
    self._binder = nil

    if isAlive(self._gameObject) then
        if CS.UnityEngine.Application.isPlaying then
            CS.UnityEngine.Object.Destroy(self._gameObject)
        else
            CS.UnityEngine.Object.DestroyImmediate(self._gameObject)
        end
    end
    self._gameObject = nil
end

-- =========================================================================
-- 子类按需覆写的生命周期钩子
-- =========================================================================

function UIBase:OnCreate()
end

function UIBase:OnOpen(args)
end

function UIBase:OnUpdate(dt)
end

function UIBase:OnClose()
end

function UIBase:OnDestroy()
end

return UIBase
