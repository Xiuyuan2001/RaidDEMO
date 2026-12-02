#if USE_UNI_LUA
using LuaAPI = UniLua.Lua;
using RealStatePtr = UniLua.ILuaState;
using LuaCSFunction = UniLua.CSharpFunctionDelegate;
#else
using LuaAPI = XLua.LuaDLL.Lua;
using RealStatePtr = System.IntPtr;
using LuaCSFunction = XLua.LuaDLL.lua_CSFunction;
#endif

using System;
using System.Collections.Generic;
using System.Reflection;


namespace XLua.CSObjectWrap
{
    public class XLua_Gen_Initer_Register__
	{
        
        
        static void wrapInit0(LuaEnv luaenv, ObjectTranslator translator)
        {
        
            translator.DelayWrapLoader(typeof(Game.Core.AppPaths), GameCoreAppPathsWrap.__Register);
        
        
            translator.DelayWrapLoader(typeof(Game.Core.SaveIO), GameCoreSaveIOWrap.__Register);
        
        
            translator.DelayWrapLoader(typeof(Game.Core.ResourceService), GameCoreResourceServiceWrap.__Register);
        
        
            translator.DelayWrapLoader(typeof(Game.Core.PoolManager), GameCorePoolManagerWrap.__Register);
        
        
            translator.DelayWrapLoader(typeof(Game.Core.InputService), GameCoreInputServiceWrap.__Register);
        
        
            translator.DelayWrapLoader(typeof(Game.Core.CameraService), GameCoreCameraServiceWrap.__Register);
        
        
            translator.DelayWrapLoader(typeof(Game.Core.AudioService), GameCoreAudioServiceWrap.__Register);
        
        
            translator.DelayWrapLoader(typeof(Game.Core.VfxService), GameCoreVfxServiceWrap.__Register);
        
        
            translator.DelayWrapLoader(typeof(Game.Core.UIViewBinder), GameCoreUIViewBinderWrap.__Register);
        
        
            translator.DelayWrapLoader(typeof(Game.Core.UIRootCanvas), GameCoreUIRootCanvasWrap.__Register);
        
        
            translator.DelayWrapLoader(typeof(Game.Core.EntityView), GameCoreEntityViewWrap.__Register);
        
        
            translator.DelayWrapLoader(typeof(Game.Core.EntityViewRegistry), GameCoreEntityViewRegistryWrap.__Register);
        
        
            translator.DelayWrapLoader(typeof(Game.Core.EngineFacade), GameCoreEngineFacadeWrap.__Register);
        
        
            translator.DelayWrapLoader(typeof(UnityEngine.GameObject), UnityEngineGameObjectWrap.__Register);
        
        
            translator.DelayWrapLoader(typeof(UnityEngine.Transform), UnityEngineTransformWrap.__Register);
        
        
            translator.DelayWrapLoader(typeof(UnityEngine.RectTransform), UnityEngineRectTransformWrap.__Register);
        
        
            translator.DelayWrapLoader(typeof(UnityEngine.Vector2), UnityEngineVector2Wrap.__Register);
        
        
            translator.DelayWrapLoader(typeof(UnityEngine.Vector3), UnityEngineVector3Wrap.__Register);
        
        
            translator.DelayWrapLoader(typeof(UnityEngine.Quaternion), UnityEngineQuaternionWrap.__Register);
        
        
            translator.DelayWrapLoader(typeof(UnityEngine.Time), UnityEngineTimeWrap.__Register);
        
        
            translator.DelayWrapLoader(typeof(UnityEngine.Application), UnityEngineApplicationWrap.__Register);
        
        
        
        }
        
        static void Init(LuaEnv luaenv, ObjectTranslator translator)
        {
            
            wrapInit0(luaenv, translator);
            
            
        }
        
	    static XLua_Gen_Initer_Register__()
        {
		    XLua.LuaEnv.AddIniter(Init);
		}
		
		
	}
	
}
namespace XLua
{
	public partial class ObjectTranslator
	{
		static XLua.CSObjectWrap.XLua_Gen_Initer_Register__ s_gen_reg_dumb_obj = new XLua.CSObjectWrap.XLua_Gen_Initer_Register__();
		static XLua.CSObjectWrap.XLua_Gen_Initer_Register__ gen_reg_dumb_obj {get{return s_gen_reg_dumb_obj;}}
	}
	
	internal partial class InternalGlobals
    {
	    
	    static InternalGlobals()
		{
		    extensionMethodMap = new Dictionary<Type, IEnumerable<MethodInfo>>()
			{
			    
			};
			
			genTryArrayGetPtr = StaticLuaCallbacks.__tryArrayGet;
            genTryArraySetPtr = StaticLuaCallbacks.__tryArraySet;
		}
	}
}
