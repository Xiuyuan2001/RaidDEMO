-- 持久化存档服务：负责版本化 JSON 存档读写与 schemaVersion 自动迁移
local Class = require("core.Class")
local BaseService = require("core.BaseService")
local Json = require("core.Json")

local SaveService = Class("SaveService", BaseService)

function SaveService:Ctor(currentSchemaVersion)
    SaveService.super.Ctor(self, "Save")
    self._schemaVersion = currentSchemaVersion or 1
    self._migrations = {}
end

function SaveService:GetSchemaVersion()
    return self._schemaVersion
end

--- 注册存档结构迁移函数（从 fromVersion 迁移至 fromVersion + 1）
function SaveService:RegisterMigration(fromVersion, migrateFn)
    assert(type(fromVersion) == "number", "[SaveService] fromVersion 必须为数字")
    assert(type(migrateFn) == "function", "[SaveService] migrateFn 必须为函数")
    self._migrations[fromVersion] = migrateFn
end

--- 加载存档：不存在时使用 defaultFactory 生成默认结构；存在旧版本时按顺序迁移
function SaveService:LoadProfile(fileName, defaultFactory)
    local SaveIO = CS.Game.Core.SaveIO
    if not SaveIO.Exists(fileName) then
        local created = defaultFactory and defaultFactory() or {}
        created.schemaVersion = self._schemaVersion
        return created, false
    end

    local raw = SaveIO.ReadText(fileName)
    if not raw or #raw == 0 then
        local fallback = defaultFactory and defaultFactory() or {}
        fallback.schemaVersion = self._schemaVersion
        return fallback, false
    end

    local ok, data = pcall(Json.Decode, raw)
    if not ok or type(data) ~= "table" then
        print("[SaveService] 存档解析失败，使用默认结构: " .. tostring(data))
        local fallback = defaultFactory and defaultFactory() or {}
        fallback.schemaVersion = self._schemaVersion
        return fallback, false
    end

    local ver = tonumber(data.schemaVersion) or 0
    local migrated = false
    while ver < self._schemaVersion do
        local fn = self._migrations[ver]
        if fn then
            data = fn(data) or data
        end
        ver = ver + 1
        data.schemaVersion = ver
        migrated = true
    end

    if migrated then
        self:SaveProfile(fileName, data)
    end

    return data, true
end

--- 原子保存存档到本地 persistentDataPath/Save
function SaveService:SaveProfile(fileName, data)
    assert(type(data) == "table", "[SaveService] 存档数据必须为 table")
    data.schemaVersion = self._schemaVersion
    local encoded = Json.Encode(data)
    return CS.Game.Core.SaveIO.WriteTextAtomic(fileName, encoded)
end

function SaveService:Exists(fileName)
    return CS.Game.Core.SaveIO.Exists(fileName)
end

function SaveService:DeleteProfile(fileName)
    return CS.Game.Core.SaveIO.Delete(fileName)
end

return SaveService
