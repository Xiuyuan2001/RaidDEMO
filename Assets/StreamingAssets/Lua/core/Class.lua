-- 通用面向对象类系统（支持单继承、构造函数、IsA / IsSubClassOf 类型检查）

local function rawAddress(tbl)
    local mt = getmetatable(tbl)
    if mt then
        setmetatable(tbl, nil)
    end
    local addr = tostring(tbl)
    if mt then
        setmetatable(tbl, mt)
    end
    return addr
end

--- 定义一个 Lua 类
--- @param className string 类名
--- @param super table|nil 父类（可选）
--- @return table 类定义表
local function Class(className, super)
    assert(type(className) == "string" and #className > 0, "[Class] 类名必须为非空字符串")
    if super ~= nil then
        assert(type(super) == "table" and super.__isClass == true, "[Class] super 必须是由 Class 创建的类")
    end

    local cls = {}
    cls.__cname = className
    cls.__isClass = true
    cls.super = super
    cls.__index = cls

    cls.__tostring = function(self)
        return string.format("<%s %s>", self.__cname or className, rawAddress(self))
    end

    if super then
        setmetatable(cls, { __index = super })
    end

    --- 创建类实例并调用 Ctor 构造函数
    function cls.New(...)
        local instance = setmetatable({}, cls)
        instance.__class = cls
        if cls.Ctor then
            cls.Ctor(instance, ...)
        end
        return instance
    end

    --- 判断当前类是否为目标类或其子类
    function cls:IsSubClassOf(targetClass)
        if type(targetClass) ~= "table" then
            return false
        end
        -- 必须使用 rawget 区分“类本身”与“实例”，否则实例会通过 __index 继承到 __isClass = true
        local current = rawget(self, "__isClass") and self or rawget(self, "__class")
        while current do
            if current == targetClass then
                return true
            end
            current = rawget(current, "super")
        end
        return false
    end

    --- 判断实例是否为目标类或其子类的实例
    function cls:IsA(targetClass)
        return cls.IsSubClassOf(self, targetClass)
    end

    return cls
end

return Class
