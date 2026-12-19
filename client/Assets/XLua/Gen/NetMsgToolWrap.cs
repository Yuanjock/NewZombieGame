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
    public class NetMsgToolWrap 
    {
        public static void __Register(RealStatePtr L)
        {
			ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			System.Type type = typeof(NetMsgTool);
			Utils.BeginObjectRegister(type, L, translator, 0, 9, 2, 1);
			
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "init", _m_init);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "GenerateBytes", _m_GenerateBytes);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "GenerateBytesArray", _m_GenerateBytesArray);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "MakeCheakAccountMsg", _m_MakeCheakAccountMsg);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "MakeRegisterAccountMsg", _m_MakeRegisterAccountMsg);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "MakeGetAllHeroDataMsg", _m_MakeGetAllHeroDataMsg);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "MakeGetPlayerMoneyMsg", _m_MakeGetPlayerMoneyMsg);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "MakeChangePlayerMoneyMsg", _m_MakeChangePlayerMoneyMsg);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "MakeAddHeroMsg", _m_MakeAddHeroMsg);
			
			
			Utils.RegisterFunc(L, Utils.GETTER_IDX, "Index", _g_get_Index);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "tatolBuffs", _g_get_tatolBuffs);
            
			Utils.RegisterFunc(L, Utils.SETTER_IDX, "tatolBuffs", _s_set_tatolBuffs);
            
			
			Utils.EndObjectRegister(type, L, translator, null, null,
			    null, null, null);

		    Utils.BeginClassRegister(type, L, __CreateInstance, 1, 1, 0);
			
			
            
			Utils.RegisterFunc(L, Utils.CLS_GETTER_IDX, "Instance", _g_get_Instance);
            
			
			
			Utils.EndClassRegister(type, L, translator);
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int __CreateInstance(RealStatePtr L)
        {
            return LuaAPI.luaL_error(L, "NetMsgTool does not have a constructor!");
        }
        
		
        
		
        
        
        
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_init(RealStatePtr L)
        {
		    try {
            
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
            
            
                NetMsgTool gen_to_be_invoked = (NetMsgTool)translator.FastGetCSObj(L, 1);
            
            
                
                {
                    
                    gen_to_be_invoked.init(  );
                    
                    
                    
                    return 0;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_GenerateBytes(RealStatePtr L)
        {
		    try {
            
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
            
            
                NetMsgTool gen_to_be_invoked = (NetMsgTool)translator.FastGetCSObj(L, 1);
            
            
                
                {
                    MsgType _type;translator.Get(L, 2, out _type);
                    byte[] _data = LuaAPI.lua_tobytes(L, 3);
                    
                        var gen_ret = gen_to_be_invoked.GenerateBytes( _type, _data );
                        LuaAPI.xlua_pushinteger(L, gen_ret);
                    
                    
                    
                    return 1;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_GenerateBytesArray(RealStatePtr L)
        {
		    try {
            
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
            
            
                NetMsgTool gen_to_be_invoked = (NetMsgTool)translator.FastGetCSObj(L, 1);
            
            
                
                {
                    MsgType _type;translator.Get(L, 2, out _type);
                    byte[] _data = LuaAPI.lua_tobytes(L, 3);
                    
                        var gen_ret = gen_to_be_invoked.GenerateBytesArray( _type, _data );
                        LuaAPI.lua_pushstring(L, gen_ret);
                    
                    
                    
                    return 1;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_MakeCheakAccountMsg(RealStatePtr L)
        {
		    try {
            
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
            
            
                NetMsgTool gen_to_be_invoked = (NetMsgTool)translator.FastGetCSObj(L, 1);
            
            
                
                {
                    string _username = LuaAPI.lua_tostring(L, 2);
                    string _password = LuaAPI.lua_tostring(L, 3);
                    
                        var gen_ret = gen_to_be_invoked.MakeCheakAccountMsg( _username, _password );
                        LuaAPI.lua_pushstring(L, gen_ret);
                    
                    
                    
                    return 1;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_MakeRegisterAccountMsg(RealStatePtr L)
        {
		    try {
            
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
            
            
                NetMsgTool gen_to_be_invoked = (NetMsgTool)translator.FastGetCSObj(L, 1);
            
            
                
                {
                    string _username = LuaAPI.lua_tostring(L, 2);
                    string _password = LuaAPI.lua_tostring(L, 3);
                    
                        var gen_ret = gen_to_be_invoked.MakeRegisterAccountMsg( _username, _password );
                        LuaAPI.lua_pushstring(L, gen_ret);
                    
                    
                    
                    return 1;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_MakeGetAllHeroDataMsg(RealStatePtr L)
        {
		    try {
            
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
            
            
                NetMsgTool gen_to_be_invoked = (NetMsgTool)translator.FastGetCSObj(L, 1);
            
            
                
                {
                    string _username = LuaAPI.lua_tostring(L, 2);
                    
                        var gen_ret = gen_to_be_invoked.MakeGetAllHeroDataMsg( _username );
                        LuaAPI.lua_pushstring(L, gen_ret);
                    
                    
                    
                    return 1;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_MakeGetPlayerMoneyMsg(RealStatePtr L)
        {
		    try {
            
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
            
            
                NetMsgTool gen_to_be_invoked = (NetMsgTool)translator.FastGetCSObj(L, 1);
            
            
                
                {
                    string _username = LuaAPI.lua_tostring(L, 2);
                    
                        var gen_ret = gen_to_be_invoked.MakeGetPlayerMoneyMsg( _username );
                        LuaAPI.lua_pushstring(L, gen_ret);
                    
                    
                    
                    return 1;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_MakeChangePlayerMoneyMsg(RealStatePtr L)
        {
		    try {
            
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
            
            
                NetMsgTool gen_to_be_invoked = (NetMsgTool)translator.FastGetCSObj(L, 1);
            
            
                
                {
                    string _account = LuaAPI.lua_tostring(L, 2);
                    int _Newmoney = LuaAPI.xlua_tointeger(L, 3);
                    int _Oldmoney = LuaAPI.xlua_tointeger(L, 4);
                    
                        var gen_ret = gen_to_be_invoked.MakeChangePlayerMoneyMsg( _account, _Newmoney, _Oldmoney );
                        LuaAPI.lua_pushstring(L, gen_ret);
                    
                    
                    
                    return 1;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_MakeAddHeroMsg(RealStatePtr L)
        {
		    try {
            
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
            
            
                NetMsgTool gen_to_be_invoked = (NetMsgTool)translator.FastGetCSObj(L, 1);
            
            
                
                {
                    string _account = LuaAPI.lua_tostring(L, 2);
                    int _id = LuaAPI.xlua_tointeger(L, 3);
                    
                        var gen_ret = gen_to_be_invoked.MakeAddHeroMsg( _account, _id );
                        LuaAPI.lua_pushstring(L, gen_ret);
                    
                    
                    
                    return 1;
                }
                
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            
        }
        
        
        
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_Instance(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			    translator.Push(L, NetMsgTool.Instance);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_Index(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			
                NetMsgTool gen_to_be_invoked = (NetMsgTool)translator.FastGetCSObj(L, 1);
                LuaAPI.xlua_pushinteger(L, gen_to_be_invoked.Index);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_tatolBuffs(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			
                NetMsgTool gen_to_be_invoked = (NetMsgTool)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushstring(L, gen_to_be_invoked.tatolBuffs);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }
        
        
        
        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _s_set_tatolBuffs(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			
                NetMsgTool gen_to_be_invoked = (NetMsgTool)translator.FastGetCSObj(L, 1);
                gen_to_be_invoked.tatolBuffs = LuaAPI.lua_tobytes(L, 2);
            
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 0;
        }
        
		
		
		
		
    }
}
