-- 局内交互与体力 HUD 面板（继承 UIBase，挂在 HUD 渲染层）：
-- 通过 UIBase 沉底托管的事件、定时器与控件接口刷新交互提示、长按读条、体力条与反馈 Toast，
-- 关闭面板时由 UIBase 自动完成退订与定时取消。
local Class = require("core.Class")
local UIBase = require("ui.UIBase")

local InteractHudPanel = Class("InteractHudPanel", UIBase)

local TOAST_DISPLAY_SECONDS = 2.2

function InteractHudPanel:OnCreate()
    self._toastTimerId = nil
    self._currentTarget = nil
    self._lastToastText = ""
    self._lastProgress = 0
    self._lastStamina = 100
    self._lastMaxStamina = 100
end

function InteractHudPanel:OnOpen(args)
    -- 初始重置提示、读条与 Toast 隐藏态
    self._currentTarget = nil
    self:SetActive("PromptRoot", false)
    self:SetActive("ProgressRoot", false)
    self:SetActive("ToastRoot", false)
    self:SetFillAmount("ProgressFill", 0)

    local stamina = args and args.stamina or 100
    local maxStamina = args and args.maxStamina or 100
    self:_OnStaminaChanged(stamina, maxStamina)

    -- 全部事件通过 UIBase:Subscribe 托管订阅，面板关闭时自动退订
    self:Subscribe("INTERACT_TARGET_CHANGED", self._OnTargetChanged)
    self:Subscribe("INTERACT_PROGRESS", self._OnInteractProgress)
    self:Subscribe("INTERACT_EXECUTED", self._OnInteractExecuted)
    self:Subscribe("PLAYER_STAMINA_CHANGED", self._OnStaminaChanged)
end

function InteractHudPanel:_OnTargetChanged(targetInfo)
    self._currentTarget = targetInfo
    if not targetInfo then
        self:SetActive("PromptRoot", false)
        self:SetActive("ProgressRoot", false)
        self:SetFillAmount("ProgressFill", 0)
        return
    end

    self:SetActive("PromptRoot", true)
    self:SetText("PromptKeyText", "F")
    self:SetText("PromptLabelText", targetInfo.promptText)
    self:SetActive("ProgressRoot", false)
    self:SetFillAmount("ProgressFill", 0)
end

function InteractHudPanel:_OnInteractProgress(ratio, active)
    self._lastProgress = ratio or 0
    self:SetActive("ProgressRoot", active == true)
    self:SetFillAmount("ProgressFill", self._lastProgress)
end

function InteractHudPanel:_OnInteractExecuted(result)
    if not result or not result.message or #result.message == 0 then
        return
    end

    self._lastToastText = result.message
    self:SetActive("ToastRoot", true)
    self:SetText("ToastText", result.message)

    -- 刷新 Toast 自动隐藏定时器，重复触发时先取消旧定时器避免提前隐藏
    self:CancelTimer(self._toastTimerId)
    self._toastTimerId = self:After(TOAST_DISPLAY_SECONDS, function(s)
        s._toastTimerId = nil
        s:SetActive("ToastRoot", false)
    end)
end

function InteractHudPanel:_OnStaminaChanged(stamina, maxStamina)
    local safeMax = (maxStamina and maxStamina > 0) and maxStamina or 100
    local safeVal = stamina or 0
    self._lastStamina = safeVal
    self._lastMaxStamina = safeMax

    local ratio = safeVal / safeMax
    self:SetFillAmount("StaminaFill", ratio)
    self:SetText("StaminaText", string.format("体力 %d / %d", math.floor(safeVal + 0.5), math.floor(safeMax + 0.5)))
end

function InteractHudPanel:OnClose()
    self._toastTimerId = nil
    self._currentTarget = nil
end

return InteractHudPanel
