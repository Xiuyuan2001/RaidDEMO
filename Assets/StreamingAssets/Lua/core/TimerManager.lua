-- 帧驱动定时器管理器：支持延时单次执行、固定间隔循环执行与按目标对象批量取消
local Class = require("core.Class")
local BaseService = require("core.BaseService")

local TimerManager = Class("TimerManager", BaseService)

function TimerManager:Ctor()
    TimerManager.super.Ctor(self, "Timer")
    self._nextId = 0
    self._timers = {}
    self._pendingAdd = {}
    self._isUpdating = false
end

--- 延时执行一次
function TimerManager:After(delay, callback, target)
    return self:_Add(delay, callback, target, 1)
end

--- 按间隔循环执行（repeatCount <= 0 或 nil 表示无限循环）
function TimerManager:Every(interval, callback, target, repeatCount)
    local count = (repeatCount == nil or repeatCount <= 0) and -1 or repeatCount
    return self:_Add(interval, callback, target, count)
end

function TimerManager:_Add(interval, callback, target, repeatCount)
    assert(type(callback) == "function", "[TimerManager] 定时回调必须为函数")
    local safeInterval = math.max(0, tonumber(interval) or 0)

    self._nextId = self._nextId + 1
    local timer = {
        id = self._nextId,
        interval = safeInterval,
        elapsed = 0,
        callback = callback,
        target = target,
        remainingRuns = repeatCount,
        cancelled = false,
    }

    if self._isUpdating then
        self._pendingAdd[#self._pendingAdd + 1] = timer
    else
        self._timers[#self._timers + 1] = timer
    end

    return timer.id
end

function TimerManager:Cancel(timerId)
    for i = 1, #self._timers do
        if self._timers[i].id == timerId then
            self._timers[i].cancelled = true
            return
        end
    end
    for i = 1, #self._pendingAdd do
        if self._pendingAdd[i].id == timerId then
            self._pendingAdd[i].cancelled = true
            return
        end
    end
end

function TimerManager:CancelByTarget(target)
    if target == nil then
        return
    end
    for i = 1, #self._timers do
        if self._timers[i].target == target then
            self._timers[i].cancelled = true
        end
    end
    for i = 1, #self._pendingAdd do
        if self._pendingAdd[i].target == target then
            self._pendingAdd[i].cancelled = true
        end
    end
end

function TimerManager:OnUpdate(dt)
    local step = tonumber(dt) or 0
    if step < 0 then
        step = 0
    end

    self._isUpdating = true
    for i = 1, #self._timers do
        local timer = self._timers[i]
        if not timer.cancelled then
            timer.elapsed = timer.elapsed + step
            if timer.elapsed >= timer.interval then
                timer.elapsed = timer.elapsed - timer.interval

                local ok, err
                if timer.target ~= nil then
                    ok, err = xpcall(timer.callback, debug.traceback, timer.target)
                else
                    ok, err = xpcall(timer.callback, debug.traceback)
                end

                if not ok then
                    print("[TimerManager] 定时回调异常: " .. tostring(err))
                end

                if timer.remainingRuns > 0 then
                    timer.remainingRuns = timer.remainingRuns - 1
                    if timer.remainingRuns == 0 then
                        timer.cancelled = true
                    end
                end
            end
        end
    end
    self._isUpdating = false

    -- 清理已取消或已完成的定时器
    for i = #self._timers, 1, -1 do
        if self._timers[i].cancelled then
            table.remove(self._timers, i)
        end
    end

    -- 合并回调期间新增的定时器
    for i = 1, #self._pendingAdd do
        if not self._pendingAdd[i].cancelled then
            self._timers[#self._timers + 1] = self._pendingAdd[i]
        end
    end
    self._pendingAdd = {}
end

function TimerManager:OnShutdown()
    self._timers = {}
    self._pendingAdd = {}
    TimerManager.super.OnShutdown(self)
end

return TimerManager
