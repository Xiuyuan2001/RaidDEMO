-- 全局解耦事件总线：支持一次性订阅、按目标对象批量退订、派发期安全增删与异常隔离
local Class = require("core.Class")
local BaseService = require("core.BaseService")

local EventBus = Class("EventBus", BaseService)

function EventBus:Ctor()
    -- 等价于 EventBus.super:Ctor("EventBus" )-> BaseService:Ctor("EventBus")
    EventBus.super.Ctor(self, "EventBus")
    self._nextId = 0        -- 用于生成唯一的订阅 ID
    self._listeners = {}    -- [事件名] = { {id, handler, target, once, removed}, ... }
end

function EventBus:Subscribe(eventName, handler, target)
    return self:_AddListener(eventName, handler, target, false)
end

function EventBus:SubscribeOnce(eventName, handler, target)
    return self:_AddListener(eventName, handler, target, true)
end

-- 向EvnetBus注册一个eventName事件，handlder为回调函数，target为回调函数的self对象，once表示是否只触发一次
function EventBus:_AddListener(eventName, handler, target, once)
    assert(type(eventName) == "string" and #eventName > 0, "[EventBus] 事件名必须为非空字符串")
    assert(type(handler) == "function", "[EventBus] 回调必须为函数")

    local list = self._listeners[eventName]
    if not list then
        list = {}
        self._listeners[eventName] = list
    end

    self._nextId = self._nextId + 1
    local id = self._nextId

    list[#list + 1] = {
        id = id,
        handler = handler,
        target = target,
        once = once,
        removed = false,
    }

    return id
end

-- 从EventBus退订一个事件
-- idOrHandler可以是订阅时返回的id，也可以是handler函数，target为handler的self对象
function EventBus:Unsubscribe(eventName, idOrHandler, target)
    local list = self._listeners[eventName]
    if not list then
        return
    end

    for i = #list, 1, -1 do
        local entry = list[i]
        local match = false
        -- 如果 idOrHandler 是数字，则按 id 匹配；否则按 handler 和 target 匹配
        -- 只要匹配上一个 就移除此订阅项
        if type(idOrHandler) == "number" then
            match = (entry.id == idOrHandler)
        else
            match = (entry.handler == idOrHandler and (target == nil or entry.target == target))
        end

        if match then
            entry.removed = true
            table.remove(list, i)       -- 从列表中移除该订阅项
        end
    end
end

-- 从 EventBus 退订某个 目标对象 的所有事件
function EventBus:UnsubscribeTarget(target)
    if target == nil then
        return
    end

    for _, list in pairs(self._listeners) do
        for i = #list, 1, -1 do
            if list[i].target == target then
                list[i].removed = true
                table.remove(list, i)
            end
        end
    end
end

-- 触发事件 - ... 代表可变参数，传递给回调函数
function EventBus:Emit(eventName, ...)
    local list = self._listeners[eventName]
    if not list or #list == 0 then
        return
    end

    -- 拷贝当前快照，保证回调内继续订阅或退订不会破坏遍历
    -- TODO：这里可以优化为使用双缓冲列表，避免每次都创建新表 - 考虑开销
    local snapshot = {}
    for i = 1, #list do
        snapshot[i] = list[i]
    end

    for i = 1, #snapshot do
        local entry = snapshot[i]
        if not entry.removed then
            if entry.once then
                self:Unsubscribe(eventName, entry.id)
            end

            local ok, err
            if entry.target ~= nil then
                ok, err = xpcall(entry.handler, debug.traceback, entry.target, ...)
            else
                ok, err = xpcall(entry.handler, debug.traceback, ...)
            end

            if not ok then
                print("[EventBus] 事件回调异常 (" .. eventName .. "): " .. tostring(err))
            end
        end
    end
end

function EventBus:Clear()
    self._listeners = {}
end

function EventBus:OnShutdown()
    self:Clear()
    EventBus.super.OnShutdown(self)
end

return EventBus
