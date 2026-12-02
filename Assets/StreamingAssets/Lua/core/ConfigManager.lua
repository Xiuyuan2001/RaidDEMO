-- 只读静态配置中心：从 config.<tableName> 加载配置表并递归加只读保护，天然支持热更目录覆盖
-- 统一加载配置表、缓存配置、提供只读保护
local Class = require("core.Class")
local BaseService = require("core.BaseService")

local ConfigManager = Class("ConfigManager", BaseService)

local function makeReadOnly(tbl, path)
    if type(tbl) ~= "table" then
        return tbl
    end

    local frozen = {}
    -- 递归冻结子表
    for k, v in pairs(tbl) do
        frozen[k] = makeReadOnly(v, path .. "." .. tostring(k))
    end

    return setmetatable({}, {
        __index = frozen,               -- 设置index元方法，访问时返回冻结后的表
        __newindex = function(_, key)   -- 通过 nexindex 禁止修改
            error(string.format("[ConfigManager] 禁止运行时修改只读配置: %s.%s", path, tostring(key)), 2)
        end,
        __pairs = function()
            return pairs(frozen)
        end,
        __len = function()
            return #frozen
        end,
        __metatable = false,
    })
end

function ConfigManager:Ctor()
    ConfigManager.super.Ctor(self, "Config")    -- 继承自 BaseService，服务名为 "Config"
    self._cache = {}                    -- 缓存已加载的配置表 - (name - table)
    self._loadedModules = {}            -- 记录已加载的模块名，用于热更重载时清理 package.loaded
end

--- 获取整张只读配置表
function ConfigManager:GetTable(tableName)
    assert(type(tableName) == "string" and #tableName > 0, "[ConfigManager] 配置表名不能为空")

    local cached = self._cache[tableName]
    -- 如果缓存中已有该配置表，直接返回
    if cached ~= nil then
        return cached
    end

    -- 懒加载 配置表：从 config.<tableName> 模块加载；
    -- 路径为 StreamingAssets/Lua/config/<tableName>.lua
    local moduleName = "config." .. tableName
    local rawData = require(moduleName)         -- 根据路径获得原始配置表
    assert(type(rawData) == "table", "[ConfigManager] 配置表必须返回 table: " .. moduleName)

    local readOnlyTable = makeReadOnly(rawData, tableName)
    self._cache[tableName] = readOnlyTable
    self._loadedModules[tableName] = moduleName
    return readOnlyTable
end

--- 按主键 ID 查询配置记录 - 根据 id 在表中查询 返回具体的条目
function ConfigManager:GetById(tableName, id)
    local tbl = self:GetTable(tableName)
    return tbl[id]
end

--- 热更重载：清理已加载配置缓存以便重新从热更目录读取 
-- 根据loadedModules清理package.loaded，清空缓存，然后重载
function ConfigManager:ReloadAll()
    for _, moduleName in pairs(self._loadedModules) do
        package.loaded[moduleName] = nil
    end
    self._cache = {}
    self._loadedModules = {}
end

function ConfigManager:OnShutdown()
    self._cache = {}
    self._loadedModules = {}
    ConfigManager.super.OnShutdown(self)        -- 调用父类的 OnShutdown 方法，清理服务状态
end

return ConfigManager
