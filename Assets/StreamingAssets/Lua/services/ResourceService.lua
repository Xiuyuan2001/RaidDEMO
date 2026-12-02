-- 资源与对象池 Lua 代理服务：统一桥接 C# ResourceService 与 PoolManager
local Class = require("core.Class")
local BaseService = require("core.BaseService")

local ResourceService = Class("ResourceService", BaseService)

function ResourceService:Ctor()
    ResourceService.super.Ctor(self, "Resource")
end

function ResourceService:LoadAsset(assetPath)
    local res = CS.Game.Core.EngineFacade.Resource
    if not res then
        return nil
    end
    return res:LoadAsset(assetPath)
end

function ResourceService:Instantiate(assetPath, parent)
    local res = CS.Game.Core.EngineFacade.Resource
    if not res then
        return nil
    end
    return res:InstantiatePrefab(assetPath, parent)
end

function ResourceService:SpawnFromPool(assetPath, x, y, z)
    return CS.Game.Core.EngineFacade.SpawnFromPool(assetPath, x or 0, y or 0, z or 0)
end

function ResourceService:DespawnToPool(assetPath, gameObject)
    CS.Game.Core.EngineFacade.DespawnToPool(assetPath, gameObject)
end

function ResourceService:GetPoolInactiveCount(assetPath)
    local pool = CS.Game.Core.EngineFacade.Pool
    if not pool then
        return 0
    end
    return pool:GetInactiveCount(assetPath)
end

function ResourceService:UnloadUnused()
    local res = CS.Game.Core.EngineFacade.Resource
    if res then
        res:UnloadUnused()
    end
end

return ResourceService
