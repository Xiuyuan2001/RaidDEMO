-- 音频与特效表现代理服务：统一转发 BGM、SFX 与对象池 VFX 调用至 C# 底座
local Class = require("core.Class")
local BaseService = require("core.BaseService")

local AudioService = Class("AudioService", BaseService)

function AudioService:Ctor()
    AudioService.super.Ctor(self, "Audio")
end

function AudioService:PlayBgm(assetPath, volume, loop)
    local audio = CS.Game.Core.EngineFacade.Audio
    if audio then
        audio:PlayBgm(assetPath, volume or 1.0, loop ~= false)
    end
end

function AudioService:StopBgm()
    local audio = CS.Game.Core.EngineFacade.Audio
    if audio then
        audio:StopBgm()
    end
end

function AudioService:PlaySfx(assetPath, volume)
    local audio = CS.Game.Core.EngineFacade.Audio
    if audio then
        audio:PlaySfx(assetPath, volume or 1.0)
    end
end

function AudioService:PlaySfxAt(assetPath, x, y, z, volume)
    CS.Game.Core.EngineFacade.PlaySfxAt(assetPath, x or 0, y or 0, z or 0, volume or 1.0)
end

function AudioService:SetMasterVolume(volume)
    local audio = CS.Game.Core.EngineFacade.Audio
    if audio then
        audio:SetMasterVolume(volume)
    end
end

function AudioService:PlayVfx(assetPath, x, y, z, duration)
    return CS.Game.Core.EngineFacade.PlayVfx(assetPath, x or 0, y or 0, z or 0, duration or 1.5)
end

return AudioService
