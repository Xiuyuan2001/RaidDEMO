-- 地面物资拾取策略处理器：消耗使用次数、关闭后续交互并隐藏地面模型表现
local Class = require("core.Class")

local PickupHandler = Class("PickupHandler")

function PickupHandler:Execute(world, actorEntity, targetEntity, cfg, app)
    local interactable = targetEntity.components.Interactable
    if interactable.usesLeft == 0 then
        return { ok = false, message = "物资已被拾取" }
    end

    if interactable.usesLeft > 0 then
        interactable.usesLeft = interactable.usesLeft - 1
    end

    if interactable.usesLeft == 0 then
        interactable.enabled = false
    end

    local view = targetEntity.components.View
    if view then
        view.visualState = cfg.collectedState or "collected"
        view.dirtyVisualState = true
    end

    local itemName = cfg.itemName or "战术物资"
    return {
        ok = true,
        interactType = interactable.interactType,
        targetId = targetEntity.id,
        itemName = itemName,
        message = "已拾取: " .. itemName,
    }
end

return PickupHandler
