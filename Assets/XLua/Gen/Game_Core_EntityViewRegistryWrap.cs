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
    public class GameCoreEntityViewRegistryWrap 
    {
        public static void __Register(RealStatePtr L)
        {
			ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			System.Type type = typeof(Game.Core.EntityViewRegistry);
			Utils.BeginObjectRegister(type, L, translator, 0, 10, 1, 0);
			
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SpawnView", _m_SpawnView);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "DestroyView", _m_DestroyView);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "HasView", _m_HasView);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "GetViewTransform", _m_GetViewTransform);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "MoveEntity", _m_MoveEntity);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetPosition", _m_SetPosition);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetYaw", _m_SetYaw);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetHighlight", _m_SetHighlight);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetVisualState", _m_SetVisualState);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ClearAll", _m_ClearAll);
			
			
			Utils.RegisterFunc(L, Utils.GETTER_IDX, "ActiveCount", _g_get_ActiveCount);
            
			
			
			Utils.EndObjectRegister(type, L, translator, null, null,
			    null, null, null);

		    Utils.BeginClassRegister(type, L, __CreateInstance, 1, 0, 0);
			
			
            
			
			
			
			Utils.EndClassRegister(type, L, translator);
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int __CreateInstance(RealStatePtr L)
        {
            
			try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
				if(LuaAPI.lua_gettop(L) == 2 && translator.Assignable<Game.Core.ResourceService>(L, 2))
				{
					Game.Core.ResourceService _resourceService = (Game.Core.ResourceService)translator.GetObject(L, 2, typeof(Game.Core.ResourceService));
					
					var gen_ret = new Game.Core.EntityViewRegistry(_resourceService);
					translator.Push(L, gen_ret);
                    
					return 1;
				}
				
			}
			catch(System.Exception gen_e) {
				return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
			}
            return LuaAPI.luaL_error(L, "invalid arguments to Game.Core.EntityViewRegistry constructor!");
            
        }
        
		
        
		
        
        
        
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SpawnView(RealStatePtr L)
        {
		    try {
            
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
            
            
                Game.Core.EntityViewRegistry gen_to_be_invoked = (Game.Core.EntityViewRegistry)translator.FastGetCSObj(L, 1);
            
            
                
                {
                    int _entityId = LuaAPI.xlua_tointeger(L, 2);
                    string _prefabPath = LuaAPI.lua_tostring(L, 3);
                    UnityEngine.Vector3 _position;translator.Get(L, 4, out _position);
                    float _yaw = (float)LuaAPI.lua_tonumber(L, 5);
                    
                        var gen_ret = gen_to_be_invoked.SpawnView( _entityId, _prefabPath, _position, _yaw );
                        LuaAPI.lua_pushboolean(L, gen_ret);
                    
                    
                    
                    return 1;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_DestroyView(RealStatePtr L)
        {
		    try {
            
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
            
            
                Game.Core.EntityViewRegistry gen_to_be_invoked = (Game.Core.EntityViewRegistry)translator.FastGetCSObj(L, 1);
            
            
                
                {
                    int _entityId = LuaAPI.xlua_tointeger(L, 2);
                    
                    gen_to_be_invoked.DestroyView( _entityId );
                    
                    
                    
                    return 0;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_HasView(RealStatePtr L)
        {
		    try {
            
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
            
            
                Game.Core.EntityViewRegistry gen_to_be_invoked = (Game.Core.EntityViewRegistry)translator.FastGetCSObj(L, 1);
            
            
                
                {
                    int _entityId = LuaAPI.xlua_tointeger(L, 2);
                    
                        var gen_ret = gen_to_be_invoked.HasView( _entityId );
                        LuaAPI.lua_pushboolean(L, gen_ret);
                    
                    
                    
                    return 1;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_GetViewTransform(RealStatePtr L)
        {
		    try {
            
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
            
            
                Game.Core.EntityViewRegistry gen_to_be_invoked = (Game.Core.EntityViewRegistry)translator.FastGetCSObj(L, 1);
            
            
                
                {
                    int _entityId = LuaAPI.xlua_tointeger(L, 2);
                    
                        var gen_ret = gen_to_be_invoked.GetViewTransform( _entityId );
                        translator.Push(L, gen_ret);
                    
                    
                    
                    return 1;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_MoveEntity(RealStatePtr L)
        {
		    try {
            
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
            
            
                Game.Core.EntityViewRegistry gen_to_be_invoked = (Game.Core.EntityViewRegistry)translator.FastGetCSObj(L, 1);
            
            
                
                {
                    int _entityId = LuaAPI.xlua_tointeger(L, 2);
                    float _dx = (float)LuaAPI.lua_tonumber(L, 3);
                    float _dz = (float)LuaAPI.lua_tonumber(L, 4);
                    float _dt = (float)LuaAPI.lua_tonumber(L, 5);
                    float _newX;
                    float _newY;
                    float _newZ;
                    
                        var gen_ret = gen_to_be_invoked.MoveEntity( _entityId, _dx, _dz, _dt, out _newX, out _newY, out _newZ );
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
        static int _m_SetPosition(RealStatePtr L)
        {
		    try {
            
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
            
            
                Game.Core.EntityViewRegistry gen_to_be_invoked = (Game.Core.EntityViewRegistry)translator.FastGetCSObj(L, 1);
            
            
                
                {
                    int _entityId = LuaAPI.xlua_tointeger(L, 2);
                    float _x = (float)LuaAPI.lua_tonumber(L, 3);
                    float _y = (float)LuaAPI.lua_tonumber(L, 4);
                    float _z = (float)LuaAPI.lua_tonumber(L, 5);
                    
                    gen_to_be_invoked.SetPosition( _entityId, _x, _y, _z );
                    
                    
                    
                    return 0;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetYaw(RealStatePtr L)
        {
		    try {
            
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
            
            
                Game.Core.EntityViewRegistry gen_to_be_invoked = (Game.Core.EntityViewRegistry)translator.FastGetCSObj(L, 1);
            
            
                
                {
                    int _entityId = LuaAPI.xlua_tointeger(L, 2);
                    float _yaw = (float)LuaAPI.lua_tonumber(L, 3);
                    
                    gen_to_be_invoked.SetYaw( _entityId, _yaw );
                    
                    
                    
                    return 0;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetHighlight(RealStatePtr L)
        {
		    try {
            
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
            
            
                Game.Core.EntityViewRegistry gen_to_be_invoked = (Game.Core.EntityViewRegistry)translator.FastGetCSObj(L, 1);
            
            
                
                {
                    int _entityId = LuaAPI.xlua_tointeger(L, 2);
                    bool _highlighted = LuaAPI.lua_toboolean(L, 3);
                    
                    gen_to_be_invoked.SetHighlight( _entityId, _highlighted );
                    
                    
                    
                    return 0;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetVisualState(RealStatePtr L)
        {
		    try {
            
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
            
            
                Game.Core.EntityViewRegistry gen_to_be_invoked = (Game.Core.EntityViewRegistry)translator.FastGetCSObj(L, 1);
            
            
                
                {
                    int _entityId = LuaAPI.xlua_tointeger(L, 2);
                    string _stateName = LuaAPI.lua_tostring(L, 3);
                    
                    gen_to_be_invoked.SetVisualState( _entityId, _stateName );
                    
                    
                    
                    return 0;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ClearAll(RealStatePtr L)
        {
		    try {
            
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
            
            
                Game.Core.EntityViewRegistry gen_to_be_invoked = (Game.Core.EntityViewRegistry)translator.FastGetCSObj(L, 1);
            
            
                
                {
                    
                    gen_to_be_invoked.ClearAll(  );
                    
                    
                    
                    return 0;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        
        
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_ActiveCount(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			
                Game.Core.EntityViewRegistry gen_to_be_invoked = (Game.Core.EntityViewRegistry)translator.FastGetCSObj(L, 1);
                LuaAPI.xlua_pushinteger(L, gen_to_be_invoked.ActiveCount);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }
        
        
        
		
		
		
		
    }
}
