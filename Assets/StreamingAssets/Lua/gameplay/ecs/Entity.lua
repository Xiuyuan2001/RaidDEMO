-- 纯 ECS 实体定义：仅作为轻量 ID、标签与组件映射容器，不包含任何业务逻辑方法
local Class = require("core.Class")

local Entity = Class("Entity")

function Entity:Ctor(id, tag)
    self.id = id
    self.tag = tag or ""
    self.components = {}
end

return Entity
