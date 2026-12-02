-- 所有框架与玩法服务的统一基类
local Class = require("core.Class")

local BaseService = Class("BaseService")

function BaseService:Ctor(name)
    self._name = name or self.__cname
    self._app = nil
    self._initialized = false
end

function BaseService:GetName()
    return self._name
end

function BaseService:IsInitialized()
    return self._initialized
end

function BaseService:OnInit(app)
    self._app = app
    self._initialized = true
end

function BaseService:OnUpdate(dt)
end

function BaseService:OnFixedUpdate(fixedDt)
end

function BaseService:OnLateUpdate(dt)
end

function BaseService:OnShutdown()
    self._initialized = false
    self._app = nil
end

return BaseService
