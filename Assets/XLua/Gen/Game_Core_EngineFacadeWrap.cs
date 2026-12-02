#if USE_UNI_LUA
using LuaAPI = UniLua.Lua;
using RealStatePtr = UniLua.ILuaState;
using LuaCSFunction = UniLua.CSharpFunctionDelegate;
#else
using LuaAPI = XLua.LuaDLL.Lua;
using RealStatePtr = System.IntPtr;
using LuaCSFunction = XLua.LuaDLL.lua_CSFunction;
#endif

using XLua;
using System.Collections.Generic;


namespace XLua.CSObjectWrap
{
    using Utils = XLua.Utils;
    public class GameCoreEngineFacadeWrap 
    {
        public static void __Register(RealStatePtr L)
        {
			ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			System.Type type = typeof(Game.Core.EngineFacade);
			Utils.BeginObjectRegister(type, L, translator, 0, 0, 0, 0);
			
			
			
			
			
			
			Utils.EndObjectRegister(type, L, translator, null, null,
			    null, null, null);

		    Utils.BeginClassRegister(type, L, __CreateInstance, 31, 9, 0);
			Utils.RegisterFunc(L, Utils.CLS_IDX, "Initialize", _m_Initialize_xlua_st_);
            Utils.RegisterFunc(L, Utils.CLS_IDX, "TickUpdate", _m_TickUpdate_xlua_st_);
            Utils.RegisterFunc(L, Utils.CLS_IDX, "TickLateUpdate", _m_TickLateUpdate_xlua_st_);
            Utils.RegisterFunc(L, Utils.CLS_IDX, "Shutdown", _m_Shutdown_xlua_st_);
            Utils.RegisterFunc(L, Utils.CLS_IDX, "GetMoveAxis", _m_GetMoveAxis_xlua_st_);
            Utils.RegisterFunc(L, Utils.CLS_IDX, "TryGetAimWorldPoint", _m_TryGetAimWorldPoint_xlua_st_);
            Utils.RegisterFunc(L, Utils.CLS_IDX, "IsSprintHeld", _m_IsSprintHeld_xlua_st_);
            Utils.RegisterFunc(L, Utils.CLS_IDX, "IsInteractDown", _m_IsInteractDown_xlua_st_);
            Utils.RegisterFunc(L, Utils.CLS_IDX, "IsInteractHeld", _m_IsInteractHeld_xlua_st_);
            Utils.RegisterFunc(L, Utils.CLS_IDX, "BindMainCamera", _m_BindMainCamera_xlua_st_);
            Utils.RegisterFunc(L, Utils.CLS_IDX, "SetCameraFollowEntity", _m_SetCameraFollowEntity_xlua_st_);
            Utils.RegisterFunc(L, Utils.CLS_IDX, "SetCameraOffset", _m_SetCameraOffset_xlua_st_);
            Utils.RegisterFunc(L, Utils.CLS_IDX, "SetCameraSmoothness", _m_SetCameraSmoothness_xlua_st_);
            Utils.RegisterFunc(L, Utils.CLS_IDX, "SetCameraAimLookAhead", _m_SetCameraAimLookAhead_xlua_st_);
            Utils.RegisterFunc(L, Utils.CLS_IDX, "AddCameraShake", _m_AddCameraShake_xlua_st_);
            Utils.RegisterFunc(L, Utils.CLS_IDX, "SpawnEntityView", _m_SpawnEntityView_xlua_st_);
            Utils.RegisterFunc(L, Utils.CLS_IDX, "DestroyEntityView", _m_DestroyEntityView_xlua_st_);
            Utils.RegisterFunc(L, Utils.CLS_IDX, "ClearEntityViews", _m_ClearEntityViews_xlua_st_);
            Utils.RegisterFunc(L, Utils.CLS_IDX, "MoveEntity", _m_MoveEntity_xlua_st_);
            Utils.RegisterFunc(L, Utils.CLS_IDX, "SetEntityPosition", _m_SetEntityPosition_xlua_st_);
            Utils.RegisterFunc(L, Utils.CLS_IDX, "SetEntityYaw", _m_SetEntityYaw_xlua_st_);
            Utils.RegisterFunc(L, Utils.CLS_IDX, "SetEntityHighlight", _m_SetEntityHighlight_xlua_st_);
            Utils.RegisterFunc(L, Utils.CLS_IDX, "SetEntityVisualState", _m_SetEntityVisualState_xlua_st_);
            Utils.RegisterFunc(L, Utils.CLS_IDX, "SpawnFromPool", _m_SpawnFromPool_xlua_st_);
            Utils.RegisterFunc(L, Utils.CLS_IDX, "DespawnToPool", _m_DespawnToPool_xlua_st_);
            Utils.RegisterFunc(L, Utils.CLS_IDX, "PlayVfx", _m_PlayVfx_xlua_st_);
            Utils.RegisterFunc(L, Utils.CLS_IDX, "PlaySfxAt", _m_PlaySfxAt_xlua_st_);
            Utils.RegisterFunc(L, Utils.CLS_IDX, "GetUILayerRoot", _m_GetUILayerRoot_xlua_st_);
            Utils.RegisterFunc(L, Utils.CLS_IDX, "GetActiveSceneName", _m_GetActiveSceneName_xlua_st_);
            Utils.RegisterFunc(L, Utils.CLS_IDX, "LoadScene", _m_LoadScene_xlua_st_);
            
			
            
			Utils.RegisterFunc(L, Utils.CLS_GETTER_IDX, "Resource", _g_get_Resource);
            Utils.RegisterFunc(L, Utils.CLS_GETTER_IDX, "Pool", _g_get_Pool);
            Utils.RegisterFunc(L, Utils.CLS_GETTER_IDX, "Input", _g_get_Input);
            Utils.RegisterFunc(L, Utils.CLS_GETTER_IDX, "Camera", _g_get_Camera);
            Utils.RegisterFunc(L, Utils.CLS_GETTER_IDX, "Audio", _g_get_Audio);
            Utils.RegisterFunc(L, Utils.CLS_GETTER_IDX, "Vfx", _g_get_Vfx);
            Utils.RegisterFunc(L, Utils.CLS_GETTER_IDX, "UIRoot", _g_get_UIRoot);
            Utils.RegisterFunc(L, Utils.CLS_GETTER_IDX, "EntityViews", _g_get_EntityViews);
            Utils.RegisterFunc(L, Utils.CLS_GETTER_IDX, "IsInitialized", _g_get_IsInitialized);
            
			
			
			Utils.EndClassRegister(type, L, translator);
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int __CreateInstance(RealStatePtr L)
        {
            return LuaAPI.luaL_error(L, "Game.Core.EngineFacade does not have a constructor!");
        }
        
		
        
		
        
        
        
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_Initialize_xlua_st_(RealStatePtr L)
        {
		    try {
            
            
            
                
                {
                    
                    Game.Core.EngineFacade.Initialize(  );
                    
                    
                    
                    return 0;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_TickUpdate_xlua_st_(RealStatePtr L)
        {
		    try {
            
            
            
                
                {
                    float _dt = (float)LuaAPI.lua_tonumber(L, 1);
                    
                    Game.Core.EngineFacade.TickUpdate( _dt );
                    
                    
                    
                    return 0;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_TickLateUpdate_xlua_st_(RealStatePtr L)
        {
		    try {
            
            
            
                
                {
                    float _dt = (float)LuaAPI.lua_tonumber(L, 1);
                    
                    Game.Core.EngineFacade.TickLateUpdate( _dt );
                    
                    
                    
                    return 0;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_Shutdown_xlua_st_(RealStatePtr L)
        {
		    try {
            
            
            
                
                {
                    
                    Game.Core.EngineFacade.Shutdown(  );
                    
                    
                    
                    return 0;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_GetMoveAxis_xlua_st_(RealStatePtr L)
        {
		    try {
            
            
            
                
                {
                    float _x;
                    float _y;
                    
                    Game.Core.EngineFacade.GetMoveAxis( out _x, out _y );
                    LuaAPI.lua_pushnumber(L, _x);
                        
                    LuaAPI.lua_pushnumber(L, _y);
                        
                    
                    
                    
                    return 2;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_TryGetAimWorldPoint_xlua_st_(RealStatePtr L)
        {
		    try {
            
            
            
                
                {
                    float _groundY = (float)LuaAPI.lua_tonumber(L, 1);
                    float _x;
                    float _y;
                    float _z;
                    
                        var gen_ret = Game.Core.EngineFacade.TryGetAimWorldPoint( _groundY, out _x, out _y, out _z );
                        LuaAPI.lua_pushboolean(L, gen_ret);
                    LuaAPI.lua_pushnumber(L, _x);
                        
                    LuaAPI.lua_pushnumber(L, _y);
                        
                    LuaAPI.lua_pushnumber(L, _z);
                        
                    
                    
                    
                    return 4;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_IsSprintHeld_xlua_st_(RealStatePtr L)
        {
		    try {
            
            
            
                
                {
                    
                        var gen_ret = Game.Core.EngineFacade.IsSprintHeld(  );
                        LuaAPI.lua_pushboolean(L, gen_ret);
                    
                    
                    
                    return 1;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_IsInteractDown_xlua_st_(RealStatePtr L)
        {
		    try {
            
            
            
                
                {
                    
                        var gen_ret = Game.Core.EngineFacade.IsInteractDown(  );
                        LuaAPI.lua_pushboolean(L, gen_ret);
                    
                    
                    
                    return 1;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_IsInteractHeld_xlua_st_(RealStatePtr L)
        {
		    try {
            
            
            
                
                {
                    
                        var gen_ret = Game.Core.EngineFacade.IsInteractHeld(  );
                        LuaAPI.lua_pushboolean(L, gen_ret);
                    
                    
                    
                    return 1;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BindMainCamera_xlua_st_(RealStatePtr L)
        {
		    try {
            
            
            
                
                {
                    
                        var gen_ret = Game.Core.EngineFacade.BindMainCamera(  );
                        LuaAPI.lua_pushboolean(L, gen_ret);
                    
                    
                    
                    return 1;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetCameraFollowEntity_xlua_st_(RealStatePtr L)
        {
		    try {
            
            
            
                
                {
                    int _entityId = LuaAPI.xlua_tointeger(L, 1);
                    
                        var gen_ret = Game.Core.EngineFacade.SetCameraFollowEntity( _entityId );
                        LuaAPI.lua_pushboolean(L, gen_ret);
                    
                    
                    
                    return 1;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetCameraOffset_xlua_st_(RealStatePtr L)
        {
		    try {
            
            
            
                
                {
                    float _x = (float)LuaAPI.lua_tonumber(L, 1);
                    float _y = (float)LuaAPI.lua_tonumber(L, 2);
                    float _z = (float)LuaAPI.lua_tonumber(L, 3);
                    
                    Game.Core.EngineFacade.SetCameraOffset( _x, _y, _z );
                    
                    
                    
                    return 0;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetCameraSmoothness_xlua_st_(RealStatePtr L)
        {
		    try {
            
            
            
                
                {
                    float _smoothness = (float)LuaAPI.lua_tonumber(L, 1);
                    
                    Game.Core.EngineFacade.SetCameraSmoothness( _smoothness );
                    
                    
                    
                    return 0;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetCameraAimLookAhead_xlua_st_(RealStatePtr L)
        {
		    try {
            
            
            
                
                {
                    float _x = (float)LuaAPI.lua_tonumber(L, 1);
                    float _y = (float)LuaAPI.lua_tonumber(L, 2);
                    float _z = (float)LuaAPI.lua_tonumber(L, 3);
                    float _maxDistance = (float)LuaAPI.lua_tonumber(L, 4);
                    
                    Game.Core.EngineFacade.SetCameraAimLookAhead( _x, _y, _z, _maxDistance );
                    
                    
                    
                    return 0;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddCameraShake_xlua_st_(RealStatePtr L)
        {
		    try {
            
            
            
                
                {
                    float _intensity = (float)LuaAPI.lua_tonumber(L, 1);
                    float _duration = (float)LuaAPI.lua_tonumber(L, 2);
                    
                    Game.Core.EngineFacade.AddCameraShake( _intensity, _duration );
                    
                    
                    
                    return 0;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SpawnEntityView_xlua_st_(RealStatePtr L)
        {
		    try {
            
            
            
                
                {
                    int _entityId = LuaAPI.xlua_tointeger(L, 1);
                    string _prefabPath = LuaAPI.lua_tostring(L, 2);
                    float _x = (float)LuaAPI.lua_tonumber(L, 3);
                    float _y = (float)LuaAPI.lua_tonumber(L, 4);
                    float _z = (float)LuaAPI.lua_tonumber(L, 5);
                    float _yaw = (float)LuaAPI.lua_tonumber(L, 6);
                    
                        var gen_ret = Game.Core.EngineFacade.SpawnEntityView( _entityId, _prefabPath, _x, _y, _z, _yaw );
                        LuaAPI.lua_pushboolean(L, gen_ret);
                    
                    
                    
                    return 1;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_DestroyEntityView_xlua_st_(RealStatePtr L)
        {
		    try {
            
            
            
                
                {
                    int _entityId = LuaAPI.xlua_tointeger(L, 1);
                    
                    Game.Core.EngineFacade.DestroyEntityView( _entityId );
                    
                    
                    
                    return 0;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ClearEntityViews_xlua_st_(RealStatePtr L)
        {
		    try {
            
            
            
                
                {
                    
                    Game.Core.EngineFacade.ClearEntityViews(  );
                    
                    
                    
                    return 0;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_MoveEntity_xlua_st_(RealStatePtr L)
        {
		    try {
            
            
            
                
                {
                    int _entityId = LuaAPI.xlua_tointeger(L, 1);
                    float _dx = (float)LuaAPI.lua_tonumber(L, 2);
                    float _dz = (float)LuaAPI.lua_tonumber(L, 3);
                    float _dt = (float)LuaAPI.lua_tonumber(L, 4);
                    float _newX;
                    float _newY;
                    float _newZ;
                    
                        var gen_ret = Game.Core.EngineFacade.MoveEntity( _entityId, _dx, _dz, _dt, out _newX, out _newY, out _newZ );
                        LuaAPI.lua_pushboolean(L, gen_ret);
                    LuaAPI.lua_pushnumber(L, _newX);
                        
                    LuaAPI.lua_pushnumber(L, _newY);
                        
                    LuaAPI.lua_pushnumber(L, _newZ);
                        
                    
                    
                    
                    return 4;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetEntityPosition_xlua_st_(RealStatePtr L)
        {
		    try {
            
            
            
                
                {
                    int _entityId = LuaAPI.xlua_tointeger(L, 1);
                    float _x = (float)LuaAPI.lua_tonumber(L, 2);
                    float _y = (float)LuaAPI.lua_tonumber(L, 3);
                    float _z = (float)LuaAPI.lua_tonumber(L, 4);
                    
                    Game.Core.EngineFacade.SetEntityPosition( _entityId, _x, _y, _z );
                    
                    
                    
                    return 0;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetEntityYaw_xlua_st_(RealStatePtr L)
        {
		    try {
            
            
            
                
                {
                    int _entityId = LuaAPI.xlua_tointeger(L, 1);
                    float _yaw = (float)LuaAPI.lua_tonumber(L, 2);
                    
                    Game.Core.EngineFacade.SetEntityYaw( _entityId, _yaw );
                    
                    
                    
                    return 0;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetEntityHighlight_xlua_st_(RealStatePtr L)
        {
		    try {
            
            
            
                
                {
                    int _entityId = LuaAPI.xlua_tointeger(L, 1);
                    bool _highlighted = LuaAPI.lua_toboolean(L, 2);
                    
                    Game.Core.EngineFacade.SetEntityHighlight( _entityId, _highlighted );
                    
                    
                    
                    return 0;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetEntityVisualState_xlua_st_(RealStatePtr L)
        {
		    try {
            
            
            
                
                {
                    int _entityId = LuaAPI.xlua_tointeger(L, 1);
                    string _stateName = LuaAPI.lua_tostring(L, 2);
                    
                    Game.Core.EngineFacade.SetEntityVisualState( _entityId, _stateName );
                    
                    
                    
                    return 0;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SpawnFromPool_xlua_st_(RealStatePtr L)
        {
		    try {
            
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
            
            
            
                
                {
                    string _assetPath = LuaAPI.lua_tostring(L, 1);
                    float _x = (float)LuaAPI.lua_tonumber(L, 2);
                    float _y = (float)LuaAPI.lua_tonumber(L, 3);
                    float _z = (float)LuaAPI.lua_tonumber(L, 4);
                    
                        var gen_ret = Game.Core.EngineFacade.SpawnFromPool( _assetPath, _x, _y, _z );
                        translator.Push(L, gen_ret);
                    
                    
                    
                    return 1;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_DespawnToPool_xlua_st_(RealStatePtr L)
        {
		    try {
            
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
            
            
            
                
                {
                    string _assetPath = LuaAPI.lua_tostring(L, 1);
                    UnityEngine.GameObject _instance = (UnityEngine.GameObject)translator.GetObject(L, 2, typeof(UnityEngine.GameObject));
                    
                    Game.Core.EngineFacade.DespawnToPool( _assetPath, _instance );
                    
                    
                    
                    return 0;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_PlayVfx_xlua_st_(RealStatePtr L)
        {
		    try {
            
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
            
            
            
                
                {
                    string _assetPath = LuaAPI.lua_tostring(L, 1);
                    float _x = (float)LuaAPI.lua_tonumber(L, 2);
                    float _y = (float)LuaAPI.lua_tonumber(L, 3);
                    float _z = (float)LuaAPI.lua_tonumber(L, 4);
                    float _duration = (float)LuaAPI.lua_tonumber(L, 5);
                    
                        var gen_ret = Game.Core.EngineFacade.PlayVfx( _assetPath, _x, _y, _z, _duration );
                        translator.Push(L, gen_ret);
                    
                    
                    
                    return 1;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_PlaySfxAt_xlua_st_(RealStatePtr L)
        {
		    try {
            
            
            
                
                {
                    string _assetPath = LuaAPI.lua_tostring(L, 1);
                    float _x = (float)LuaAPI.lua_tonumber(L, 2);
                    float _y = (float)LuaAPI.lua_tonumber(L, 3);
                    float _z = (float)LuaAPI.lua_tonumber(L, 4);
                    float _volume = (float)LuaAPI.lua_tonumber(L, 5);
                    
                    Game.Core.EngineFacade.PlaySfxAt( _assetPath, _x, _y, _z, _volume );
                    
                    
                    
                    return 0;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_GetUILayerRoot_xlua_st_(RealStatePtr L)
        {
		    try {
            
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
            
            
            
                
                {
                    string _layerName = LuaAPI.lua_tostring(L, 1);
                    
                        var gen_ret = Game.Core.EngineFacade.GetUILayerRoot( _layerName );
                        translator.Push(L, gen_ret);
                    
                    
                    
                    return 1;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_GetActiveSceneName_xlua_st_(RealStatePtr L)
        {
		    try {
            
            
            
                
                {
                    
                        var gen_ret = Game.Core.EngineFacade.GetActiveSceneName(  );
                        LuaAPI.lua_pushstring(L, gen_ret);
                    
                    
                    
                    return 1;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_LoadScene_xlua_st_(RealStatePtr L)
        {
		    try {
            
            
            
                
                {
                    string _sceneName = LuaAPI.lua_tostring(L, 1);
                    
                    Game.Core.EngineFacade.LoadScene( _sceneName );
                    
                    
                    
                    return 0;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        
        
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_Resource(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			    translator.Push(L, Game.Core.EngineFacade.Resource);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_Pool(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			    translator.Push(L, Game.Core.EngineFacade.Pool);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_Input(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			    translator.Push(L, Game.Core.EngineFacade.Input);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_Camera(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			    translator.Push(L, Game.Core.EngineFacade.Camera);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_Audio(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			    translator.Push(L, Game.Core.EngineFacade.Audio);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_Vfx(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			    translator.Push(L, Game.Core.EngineFacade.Vfx);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_UIRoot(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			    translator.Push(L, Game.Core.EngineFacade.UIRoot);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_EntityViews(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			    translator.Push(L, Game.Core.EngineFacade.EntityViews);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsInitialized(RealStatePtr L)
        {
		    try {
            
			    LuaAPI.lua_pushboolean(L, Game.Core.EngineFacade.IsInitialized);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }
        
        
        
		
		
		
		
    }
}
