-- 数据驱动 UI 管理器：负责界面注册表、四级渲染层级管理与 UIBase 统一生命周期调度
local Class = require("core.Class")
local BaseService = require("core.BaseService")
local UIBase = require("ui.UIBase")

local UIManager = Class("UIManager", BaseService)

UIManager.Layers = {
    HUD = "HUD",
    Window = "Window",
    Popup = "Popup",
    Toast = "Toast",
}

function UIManager:Ctor()
    UIManager.super.Ctor(self, "UI")
    self._registry = {}
    self._instances = {}
    self._openOrder = {}
end

--- 注册界面元数据（界面名、继承自 UIBase 的子类、预制体路径、所属渲染层级）
function UIManager:RegisterPanel(panelName, panelClass, prefabPath, layerName)
    assert(panelClass:IsSubClassOf(UIBase), "[UIManager] 界面类必须继承自 UIBase: " .. tostring(panelName))

    self._registry[panelName] = {
        name = panelName,
        cls = panelClass,
        prefabPath = prefabPath,
        layer = layerName or UIManager.Layers.Window,
    }
end

--- 打开界面（首次打开时实例化预制体并绑定 UIViewBinder，后续复用实例）
function UIManager:Open(panelName, args)
    local meta = self._registry[panelName]
    assert(meta ~= nil, "[UIManager] 未注册的界面: " .. tostring(panelName))

    local panel = self._instances[panelName]
    if not panel then
        panel = meta.cls.New(panelName, self._app)
        local go = nil
        local binder = nil
        if meta.prefabPath and #meta.prefabPath > 0 then
            local layerRoot = CS.Game.Core.EngineFacade.GetUILayerRoot(meta.layer)
            go = self._app:GetService("Resource"):Instantiate(meta.prefabPath, layerRoot)
            if go then
                binder = go:GetComponent(typeof(CS.Game.Core.UIViewBinder))
            end
        end
        panel:InternalCreate(go, binder)
        self._instances[panelName] = panel
    end

    if not panel:IsOpen() then
        self._openOrder[#self._openOrder + 1] = panelName
    end

    panel:InternalOpen(args)
    return panel
end

--- 关闭指定界面并触发 UIBase 统一清理
function UIManager:Close(panelName)
    local panel = self._instances[panelName]
    if not panel or not panel:IsOpen() then
        return
    end

    panel:InternalClose()
    for i = #self._openOrder, 1, -1 do
        if self._openOrder[i] == panelName then
            table.remove(self._openOrder, i)
            break
        end
    end
end

--- 按渲染层级批量关闭全部已打开界面
function UIManager:CloseLayer(layerName)
    local toClose = {}
    for i = 1, #self._openOrder do
        local name = self._openOrder[i]
        local meta = self._registry[name]
        if meta and meta.layer == layerName then
            toClose[#toClose + 1] = name
        end
    end
    for i = #toClose, 1, -1 do
        self:Close(toClose[i])
    end
end

function UIManager:IsOpen(panelName)
    local panel = self._instances[panelName]
    return panel ~= nil and panel:IsOpen() or false
end

function UIManager:GetPanel(panelName)
    return self._instances[panelName]
end

function UIManager:OnUpdate(dt)
    for i = 1, #self._openOrder do
        local panel = self._instances[self._openOrder[i]]
        if panel and panel:IsOpen() then
            panel:OnUpdate(dt)
        end
    end
end

function UIManager:OnShutdown()
    for i = #self._openOrder, 1, -1 do
        local panel = self._instances[self._openOrder[i]]
        if panel then
            panel:InternalClose()
        end
    end
    for _, panel in pairs(self._instances) do
        panel:InternalDestroy()
    end
    self._instances = {}
    self._openOrder = {}
    self._registry = {}
    UIManager.super.OnShutdown(self)
end

return UIManager
