-- 补给箱交互策略处理器：支持长按开启，扣减可用次数、切换开启态箱盖表现并返回奖励提示
local Class = require("core.Class")

local SupplyCrateHandler = Class("SupplyCrateHandler")

function SupplyCrateHandler:Execute(world, actorEntity, targetEntity, cfg, app)
    local interactable = targetEntity.components.Interactable
    if interactable.usesLeft == 0 then
        return { ok = false, message = "补给箱已空" }
    end

    if interactable.usesLeft > 0 then
        interactable.usesLeft = interactable.usesLeft - 1
    end

    if interactable.usesLeft == 0 then
        interactable.enabled = false
    end

    local view = targetEntity.components.View
    if view then
        view.visualState = cfg.openedState or "opened"
        view.dirtyVisualState = true
    end

    return {
        ok = true,
        interactType = interactable.interactType,
        targetId = targetEntity.id,
        message = cfg.rewardText or "已开启补给箱",
    }
end

return SupplyCrateHandler
