-- ECS 系统 5：引擎表现集中同步系统
-- 位于 ECS 管线末端，集中将 View 组件的预制体实例化、角色朝向、高亮状态与多状态节点切换同步到 C# EntityViewRegistry，
-- 确保所有跨语言渲染与表现调用收敛在单一系统内。
local Class = require("core.Class")
local SystemBase = require("gameplay.ecs.SystemBase")

local ViewSyncSystem = Class("ViewSyncSystem", SystemBase)

function ViewSyncSystem:Ctor()
    ViewSyncSystem.super.Ctor(self, "ViewSyncSystem")
end

function ViewSyncSystem:OnUpdate(dt)
    local entities = self:Query("Transform", "View")

    for i = 1, #entities do
        local entity = entities[i]
        local comps = entity.components
        local tf = comps.Transform
        local view = comps.View

        -- 1. 首次创建实体场景预制体，并为本地玩家绑定俯视角相机跟随
        if not view.spawned and view.prefabPath and #view.prefabPath > 0 then
            local ok = CS.Game.Core.EngineFacade.SpawnEntityView(
                entity.id,
                view.prefabPath,
                tf.x,
                tf.y,
                tf.z,
                tf.yaw
            )
            if ok then
                view.spawned = true
                view._lastSyncedYaw = tf.yaw
                if comps.PlayerTag then
                    self:GetService("Camera"):SetFollowEntity(entity.id)
                end
            end
        end

        -- 2. 按脏标记增量同步朝向、高亮与视觉状态，避免每帧无意义跨语言调用
        if view.spawned then
            if view._lastSyncedYaw ~= tf.yaw then
                CS.Game.Core.EngineFacade.SetEntityYaw(entity.id, tf.yaw)
                view._lastSyncedYaw = tf.yaw
            end

            if view.dirtyHighlight then
                CS.Game.Core.EngineFacade.SetEntityHighlight(entity.id, view.highlighted)
                view.dirtyHighlight = false
            end

            if view.dirtyVisualState then
                CS.Game.Core.EngineFacade.SetEntityVisualState(entity.id, view.visualState)
                view.dirtyVisualState = false
            end
        end
    end
end

function ViewSyncSystem:OnDestroy()
    CS.Game.Core.EngineFacade.ClearEntityViews()
    ViewSyncSystem.super.OnDestroy(self)
end

return ViewSyncSystem
