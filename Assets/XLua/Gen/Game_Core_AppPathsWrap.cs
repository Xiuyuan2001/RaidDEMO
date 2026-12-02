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
    public class GameCoreAppPathsWrap 
    {
        public static void __Register(RealStatePtr L)
        {
			ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			System.Type type = typeof(Game.Core.AppPaths);
			Utils.BeginObjectRegister(type, L, translator, 0, 0, 0, 0);
			
			
			
			
			
			
			Utils.EndObjectRegister(type, L, translator, null, null,
			    null, null, null);

		    Utils.BeginClassRegister(type, L, __CreateInstance, 5, 5, 0);
			Utils.RegisterFunc(L, Utils.CLS_IDX, "NormalizeLuaRelativePath", _m_NormalizeLuaRelativePath_xlua_st_);
            
			
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "LuaSubDirectory", Game.Core.AppPaths.LuaSubDirectory);
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "BundleSubDirectory", Game.Core.AppPaths.BundleSubDirectory);
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "SaveSubDirectory", Game.Core.AppPaths.SaveSubDirectory);
            
			Utils.RegisterFunc(L, Utils.CLS_GETTER_IDX, "HotfixLuaRoot", _g_get_HotfixLuaRoot);
            Utils.RegisterFunc(L, Utils.CLS_GETTER_IDX, "StreamingLuaRoot", _g_get_StreamingLuaRoot);
            Utils.RegisterFunc(L, Utils.CLS_GETTER_IDX, "HotfixBundleRoot", _g_get_HotfixBundleRoot);
            Utils.RegisterFunc(L, Utils.CLS_GETTER_IDX, "StreamingBundleRoot", _g_get_StreamingBundleRoot);
            Utils.RegisterFunc(L, Utils.CLS_GETTER_IDX, "SaveRoot", _g_get_SaveRoot);
            
			
			
			Utils.EndClassRegister(type, L, translator);
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int __CreateInstance(RealStatePtr L)
        {
            return LuaAPI.luaL_error(L, "Game.Core.AppPaths does not have a constructor!");
        }
        
		
        
		
        
        
        
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_NormalizeLuaRelativePath_xlua_st_(RealStatePtr L)
        {
		    try {
            
            
            
                
                {
                    string _moduleName = LuaAPI.lua_tostring(L, 1);
                    
                        var gen_ret = Game.Core.AppPaths.NormalizeLuaRelativePath( _moduleName );
                        LuaAPI.lua_pushstring(L, gen_ret);
                    
                    
                    
                    return 1;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        
        
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_HotfixLuaRoot(RealStatePtr L)
        {
		    try {
            
			    LuaAPI.lua_pushstring(L, Game.Core.AppPaths.HotfixLuaRoot);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_StreamingLuaRoot(RealStatePtr L)
        {
		    try {
            
			    LuaAPI.lua_pushstring(L, Game.Core.AppPaths.StreamingLuaRoot);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_HotfixBundleRoot(RealStatePtr L)
        {
		    try {
            
			    LuaAPI.lua_pushstring(L, Game.Core.AppPaths.HotfixBundleRoot);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_StreamingBundleRoot(RealStatePtr L)
        {
		    try {
            
			    LuaAPI.lua_pushstring(L, Game.Core.AppPaths.StreamingBundleRoot);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_SaveRoot(RealStatePtr L)
        {
		    try {
            
			    LuaAPI.lua_pushstring(L, Game.Core.AppPaths.SaveRoot);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }
        
        
        
		
		
		
		
    }
}
