-- 2.5D 俯视角相机代理服务：初始化时从只读配置读取默认参数并同步至 C# CameraService
local Class = require("core.Class")
local BaseService = require("core.BaseService")

local CameraService = Class("CameraService", BaseService)

function CameraService:Ctor()
    CameraService.super.Ctor(self, "Camera")
end

function CameraService:OnInit(app)
    CameraService.super.OnInit(self, app)
    local settings = app:GetService("Config"):GetTable("game_settings")
    local c = settings.camera
    self:SetOffset(c.offsetX, c.offsetY, c.offsetZ)
    self:SetSmoothness(c.followSmoothness)
end

--- 切场景后重新绑定当前活动主相机
function CameraService:BindMainCamera()
    return CS.Game.Core.EngineFacade.BindMainCamera()
end

function CameraService:SetFollowTarget(transform)
    local cam = CS.Game.Core.EngineFacade.Camera
    if cam then
        cam:SetFollowTarget(transform)
    end
end

--- 直接绑定相机跟随指定逻辑实体 ID 对应的视图
function CameraService:SetFollowEntity(entityId)
    return CS.Game.Core.EngineFacade.SetCameraFollowEntity(entityId)
end

function CameraService:SetOffset(x, y, z)
    CS.Game.Core.EngineFacade.SetCameraOffset(x, y, z)
end

function CameraService:SetSmoothness(smoothness)
    CS.Game.Core.EngineFacade.SetCameraSmoothness(smoothness)
end

function CameraService:SetAimLookAhead(x, y, z, maxDistance)
    CS.Game.Core.EngineFacade.SetCameraAimLookAhead(x, y, z, maxDistance or 2.0)
end

function CameraService:AddShake(intensity, duration)
    CS.Game.Core.EngineFacade.AddCameraShake(intensity, duration)
end

return CameraService
