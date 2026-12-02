-- 纯 ECS 世界容器：负责实体注册与销毁、组件增删与轻量查询缓存，以及 System 确定顺序管线调度
local Class = require("core.Class")
local Entity = require("gameplay.ecs.Entity")
local SystemBase = require("gameplay.ecs.SystemBase")

local ECSWorld = Class("ECSWorld")

function ECSWorld:Ctor(app)
    self._app = app
    self._nextEntityId = 0
    self._entitiesById = {} -- [entityId] = Entity
    self._entityList = {}   -- 按创建顺序存储实体，保证 Query 与系统迭代顺序完全确定
    self._queryCache = {}   -- ["CompA|CompB"] = { entity1, entity2, ... }  -- 快速查询已注册组件组合的实体列表，避免每帧重复扫描
    self._systems = {}      -- 按注册顺序执行的 System 管线
end

--- 创建新实体 + tag + 分配递增整数 ID
function ECSWorld:CreateEntity(tag)
    self._nextEntityId = self._nextEntityId + 1
    local entity = Entity.New(self._nextEntityId, tag)
    self._entitiesById[entity.id] = entity
    self._entityList[#self._entityList + 1] = entity
    self._queryCache = {}
    return entity
end

--- 销毁指定实体并使查询缓存失效
function ECSWorld:DestroyEntity(entityId)
    local entity = self._entitiesById[entityId]
    if not entity then
        return false
    end

    self._entitiesById[entityId] = nil
    for i = #self._entityList, 1, -1 do
        if self._entityList[i].id == entityId then
            table.remove(self._entityList, i)
            break
        end
    end

    self._queryCache = {}
    return true
end

function ECSWorld:GetEntity(entityId)
    return self._entitiesById[entityId]
end

function ECSWorld:GetEntityCount()
    return #self._entityList
end

--- 为实体挂载纯数据组件并刷新查询缓存
function ECSWorld:AddComponent(entity, compName, compData)
    entity.components[compName] = compData
    self._queryCache = {}
    return compData
end

--- 移除实体上的指定组件并刷新查询缓存
function ECSWorld:RemoveComponent(entity, compName)
    if entity.components[compName] ~= nil then
        entity.components[compName] = nil
        self._queryCache = {}
    end
end

function ECSWorld:GetComponent(entity, compName)
    return entity.components[compName]
end

function ECSWorld:HasComponent(entity, compName)
    return entity.components[compName] ~= nil
end

--- 按组件名组合查询匹配实体列表；稳态帧直接命中缓存，避免每帧重复扫描与表分配
function ECSWorld:Query(...)
    local count = select("#", ...)
    if count == 0 then
        return self._entityList
    end

    -- 将  ... 传入的组件名组合拼接成唯一 key，作为查询缓存的索引
    local key = table.concat({ ... }, "|")
    local cached = self._queryCache[key]
    if cached then
        return cached
    end

    -- 如果缓存未命中，则扫描所有实体，匹配拥有指定组件组合的实体
    local names = { ... }
    local result = {}
    for i = 1, #self._entityList do
        local entity = self._entityList[i]
        local comps = entity.components
        local matched = true
        for j = 1, count do
            if comps[names[j]] == nil then
                matched = false
                break
            end
        end
        if matched then
            result[#result + 1] = entity
        end
    end

    -- 嵌套表保存
    self._queryCache[key] = result
    return result
end

--- 注册 System 到确定执行管线尾部（_systems）并立即执行 OnInit
function ECSWorld:AddSystem(system)
    assert(system:IsA(SystemBase), "[ECSWorld] 注册的 System 必须继承自 SystemBase")
    self._systems[#self._systems + 1] = system
    system:OnInit(self, self._app)
    return system
end

function ECSWorld:Update(dt)
    for i = 1, #self._systems do
        self._systems[i]:OnUpdate(dt)
    end
end

function ECSWorld:FixedUpdate(fixedDt)
    for i = 1, #self._systems do
        self._systems[i]:OnFixedUpdate(fixedDt)
    end
end

function ECSWorld:LateUpdate(dt)
    for i = 1, #self._systems do
        self._systems[i]:OnLateUpdate(dt)
    end
end

--- 逆序销毁全部 System 并清空实体表
function ECSWorld:Shutdown()
    for i = #self._systems, 1, -1 do
        self._systems[i]:OnDestroy()
    end
    self._systems = {}
    self._entitiesById = {}
    self._entityList = {}
    self._queryCache = {}
end

return ECSWorld
