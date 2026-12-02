-- 2.5D 俯视角输入代理服务：面向 Lua 暴露零结构体分配的输入采样接口
local Class = require("core.Class")
local BaseService = require("core.BaseService")

local InputService = Class("InputService", BaseService)

function InputService:Ctor()
    InputService.super.Ctor(self, "Input")
end

function InputService:GetMoveAxis()
    return CS.Game.Core.EngineFacade.GetMoveAxis()
end

function InputService:TryGetAimWorldPoint(groundY)
    return CS.Game.Core.EngineFacade.TryGetAimWorldPoint(groundY or 0)
end

function InputService:IsFireHeld()
    local input = CS.Game.Core.EngineFacade.Input
    return input ~= nil and input:IsFireHeld() or false
end

function InputService:IsFireDown()
    local input = CS.Game.Core.EngineFacade.Input
    return input ~= nil and input:IsFireDown() or false
end

function InputService:IsReloadDown()
    local input = CS.Game.Core.EngineFacade.Input
    return input ~= nil and input:IsReloadDown() or false
end

function InputService:IsInteractDown()
    return CS.Game.Core.EngineFacade.IsInteractDown()
end

function InputService:IsInteractHeld()
    return CS.Game.Core.EngineFacade.IsInteractHeld()
end

function InputService:IsInventoryToggleDown()
    local input = CS.Game.Core.EngineFacade.Input
    return input ~= nil and input:IsInventoryToggleDown() or false
end

function InputService:IsSprintHeld()
    return CS.Game.Core.EngineFacade.IsSprintHeld()
end

return InputService
