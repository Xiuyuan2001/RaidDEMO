-- 策略化交互分发中心：按 interactType 将交互请求路由到具体策略处理器，
-- 并在交互成功后统一播放空间音效与对象池特效，避免交互逻辑写死在 if/else 分支中。
local Class = require("core.Class")

local InteractSystem = Class("InteractSystem")

function InteractSystem:Ctor()
    self._handlers = {}
end

--- 注册交互类型对应的策略处理器（例如 supply_crate / terminal_toggle / pickup）
function InteractSystem:RegisterHandler(interactType, handler)
    self._handlers[interactType] = handler
end

--- 执行交互：校验处理器与配置边界，调用对应策略并在成功后触发音画表现
function InteractSystem:Execute(world, actorEntity, targetEntity, app)
    local interactable = targetEntity.components.Interactable
    local handler = self._handlers[interactable.interactType]
    if not handler then
        return { ok = false, message = "未注册的交互类型: " .. tostring(interactable.interactType) }
    end

    local cfg = app:GetService("Config"):GetById("interactable_config", interactable.configId)
    if not cfg then
        return { ok = false, message = "未找到交互物配置: " .. tostring(interactable.configId) }
    end

    local result = handler:Execute(world, actorEntity, targetEntity, cfg, app)
    if result and result.ok then
        -- 仅在目标具备坐标且配置了表现路径时触发空间音效与脉冲特效
        local tf = targetEntity.components.Transform
        local audio = app:GetService("Audio")
        if tf then
            if cfg.sfxPath and #cfg.sfxPath > 0 then
                audio:PlaySfxAt(cfg.sfxPath, tf.x, tf.y, tf.z, 0.85)
            end
            if cfg.vfxPath and #cfg.vfxPath > 0 then
                audio:PlayVfx(cfg.vfxPath, tf.x, tf.y + 0.08, tf.z, 0.55)
            end
        end
    end

    return result
end

return InteractSystem
