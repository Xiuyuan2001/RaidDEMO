-- 安防终端交互策略处理器：翻转开关状态、进入冷却倒计时并切换红/绿指示灯视觉状态
local Class = require("core.Class")

local TerminalToggleHandler = Class("TerminalToggleHandler")

function TerminalToggleHandler:Execute(world, actorEntity, targetEntity, cfg, app)
    local interactable = targetEntity.components.Interactable
    interactable.isToggled = not interactable.isToggled
    interactable.remainingCooldown = interactable.cooldown

    local view = targetEntity.components.View
    if view then
        view.visualState = interactable.isToggled and (cfg.onState or "on") or (cfg.offState or "off")
        view.dirtyVisualState = true
    end

    return {
        ok = true,
        interactType = interactable.interactType,
        targetId = targetEntity.id,
        isToggled = interactable.isToggled,
        message = interactable.isToggled and (cfg.onText or "终端已激活") or (cfg.offText or "终端已关闭"),
    }
end

return TerminalToggleHandler
