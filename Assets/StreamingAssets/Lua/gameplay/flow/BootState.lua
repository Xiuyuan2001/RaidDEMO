-- 启动流程状态：检查当前活动场景，负责从 Boot 场景异步/平滑过渡到 Raid_Whitebox 白盒局内场景
local Class = require("core.Class")
local FlowStateBase = require("gameplay.flow.FlowStateBase")

local BootState = Class("BootState", FlowStateBase)

function BootState:Ctor()
    BootState.super.Ctor(self, "Boot")
    self._targetScene = nil
end

function BootState:OnEnter(args)
    local levelCfg = self:GetService("Config"):GetTable("whitebox_level_config")
    self._targetScene = (args and args.sceneName) or levelCfg.sceneName

    local activeScene = CS.Game.Core.EngineFacade.GetActiveSceneName()
    if activeScene == self._targetScene then
        self:GetFSM():ChangeState("Raid")
        return
    end

    -- 仅在真实运行模式下触发 Unity 场景切换，避免编辑器静态验证阶段调用 SceneManager.LoadScene
    if CS.UnityEngine.Application.isPlaying then
        print("[BootState] 开始加载白盒测试场景: " .. tostring(self._targetScene))
        CS.Game.Core.EngineFacade.LoadScene(self._targetScene)
    end
end

function BootState:OnSceneLoaded(sceneName)
    if sceneName == self._targetScene then
        print("[BootState] 场景加载完成，进入 Raid 局内状态: " .. tostring(sceneName))
        self:GetFSM():ChangeState("Raid")
    end
end

return BootState
