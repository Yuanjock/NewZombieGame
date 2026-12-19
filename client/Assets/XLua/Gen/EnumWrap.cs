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
    
    public class EventTypeWrap
    {
		public static void __Register(RealStatePtr L)
        {
		    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		    Utils.BeginObjectRegister(typeof(EventType), L, translator, 0, 0, 0, 0);
			Utils.EndObjectRegister(typeof(EventType), L, translator, null, null, null, null, null);
			
			Utils.BeginClassRegister(typeof(EventType), L, null, 16, 0, 0);

            
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "None", EventType.None);
            
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "UpdateHeart", EventType.UpdateHeart);
            
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "CheakAccountResponseMsg", EventType.CheakAccountResponseMsg);
            
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "RegisterAccountResponseMsg", EventType.RegisterAccountResponseMsg);
            
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "GetAllHeroDataResponseMsg", EventType.GetAllHeroDataResponseMsg);
            
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "AddHeroMsg", EventType.AddHeroMsg);
            
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "GetPlayerMoneyMsg", EventType.GetPlayerMoneyMsg);
            
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "ChangePlayerMoneyMsg", EventType.ChangePlayerMoneyMsg);
            
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "PlayerDataChange", EventType.PlayerDataChange);
            
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "UpdateSelectUI", EventType.UpdateSelectUI);
            
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "PlayerRoleInit", EventType.PlayerRoleInit);
            
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "StartCreateMonster", EventType.StartCreateMonster);
            
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "UpdateBattleUIHP", EventType.UpdateBattleUIHP);
            
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "UpdateBattleUIWaves", EventType.UpdateBattleUIWaves);
            
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "GameOver", EventType.GameOver);
            

			Utils.RegisterFunc(L, Utils.CLS_IDX, "__CastFrom", __CastFrom);
            
            Utils.EndClassRegister(typeof(EventType), L, translator);
        }
		
		[MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int __CastFrom(RealStatePtr L)
		{
			ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			LuaTypes lua_type = LuaAPI.lua_type(L, 1);
            if (lua_type == LuaTypes.LUA_TNUMBER)
            {
                translator.PushEventType(L, (EventType)LuaAPI.xlua_tointeger(L, 1));
            }
			
            else if(lua_type == LuaTypes.LUA_TSTRING)
            {

			    if (LuaAPI.xlua_is_eq_str(L, 1, "None"))
                {
                    translator.PushEventType(L, EventType.None);
                }
				else if (LuaAPI.xlua_is_eq_str(L, 1, "UpdateHeart"))
                {
                    translator.PushEventType(L, EventType.UpdateHeart);
                }
				else if (LuaAPI.xlua_is_eq_str(L, 1, "CheakAccountResponseMsg"))
                {
                    translator.PushEventType(L, EventType.CheakAccountResponseMsg);
                }
				else if (LuaAPI.xlua_is_eq_str(L, 1, "RegisterAccountResponseMsg"))
                {
                    translator.PushEventType(L, EventType.RegisterAccountResponseMsg);
                }
				else if (LuaAPI.xlua_is_eq_str(L, 1, "GetAllHeroDataResponseMsg"))
                {
                    translator.PushEventType(L, EventType.GetAllHeroDataResponseMsg);
                }
				else if (LuaAPI.xlua_is_eq_str(L, 1, "AddHeroMsg"))
                {
                    translator.PushEventType(L, EventType.AddHeroMsg);
                }
				else if (LuaAPI.xlua_is_eq_str(L, 1, "GetPlayerMoneyMsg"))
                {
                    translator.PushEventType(L, EventType.GetPlayerMoneyMsg);
                }
				else if (LuaAPI.xlua_is_eq_str(L, 1, "ChangePlayerMoneyMsg"))
                {
                    translator.PushEventType(L, EventType.ChangePlayerMoneyMsg);
                }
				else if (LuaAPI.xlua_is_eq_str(L, 1, "PlayerDataChange"))
                {
                    translator.PushEventType(L, EventType.PlayerDataChange);
                }
				else if (LuaAPI.xlua_is_eq_str(L, 1, "UpdateSelectUI"))
                {
                    translator.PushEventType(L, EventType.UpdateSelectUI);
                }
				else if (LuaAPI.xlua_is_eq_str(L, 1, "PlayerRoleInit"))
                {
                    translator.PushEventType(L, EventType.PlayerRoleInit);
                }
				else if (LuaAPI.xlua_is_eq_str(L, 1, "StartCreateMonster"))
                {
                    translator.PushEventType(L, EventType.StartCreateMonster);
                }
				else if (LuaAPI.xlua_is_eq_str(L, 1, "UpdateBattleUIHP"))
                {
                    translator.PushEventType(L, EventType.UpdateBattleUIHP);
                }
				else if (LuaAPI.xlua_is_eq_str(L, 1, "UpdateBattleUIWaves"))
                {
                    translator.PushEventType(L, EventType.UpdateBattleUIWaves);
                }
				else if (LuaAPI.xlua_is_eq_str(L, 1, "GameOver"))
                {
                    translator.PushEventType(L, EventType.GameOver);
                }
				else
                {
                    return LuaAPI.luaL_error(L, "invalid string for EventType!");
                }

            }
			
            else
            {
                return LuaAPI.luaL_error(L, "invalid lua type for EventType! Expect number or string, got + " + lua_type);
            }

            return 1;
		}
	}
    
    public class MsgTypeWrap
    {
		public static void __Register(RealStatePtr L)
        {
		    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		    Utils.BeginObjectRegister(typeof(MsgType), L, translator, 0, 0, 0, 0);
			Utils.EndObjectRegister(typeof(MsgType), L, translator, null, null, null, null, null);
			
			Utils.BeginClassRegister(typeof(MsgType), L, null, 10, 0, 0);

            
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "HeartMsg", MsgType.HeartMsg);
            
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "CheakAccountMsg", MsgType.CheakAccountMsg);
            
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "CheakAccountResponseMsg", MsgType.CheakAccountResponseMsg);
            
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "RegisterAccountMsg", MsgType.RegisterAccountMsg);
            
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "GetAllHeroDataMsg", MsgType.GetAllHeroDataMsg);
            
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "GetAllHeroDataResponseMsg", MsgType.GetAllHeroDataResponseMsg);
            
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "AddHeroMsg", MsgType.AddHeroMsg);
            
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "GetPlayerMoneyMsg", MsgType.GetPlayerMoneyMsg);
            
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "ChangePlayerMoneyMsg", MsgType.ChangePlayerMoneyMsg);
            

			Utils.RegisterFunc(L, Utils.CLS_IDX, "__CastFrom", __CastFrom);
            
            Utils.EndClassRegister(typeof(MsgType), L, translator);
        }
		
		[MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int __CastFrom(RealStatePtr L)
		{
			ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			LuaTypes lua_type = LuaAPI.lua_type(L, 1);
            if (lua_type == LuaTypes.LUA_TNUMBER)
            {
                translator.PushMsgType(L, (MsgType)LuaAPI.xlua_tointeger(L, 1));
            }
			
            else if(lua_type == LuaTypes.LUA_TSTRING)
            {

			    if (LuaAPI.xlua_is_eq_str(L, 1, "HeartMsg"))
                {
                    translator.PushMsgType(L, MsgType.HeartMsg);
                }
				else if (LuaAPI.xlua_is_eq_str(L, 1, "CheakAccountMsg"))
                {
                    translator.PushMsgType(L, MsgType.CheakAccountMsg);
                }
				else if (LuaAPI.xlua_is_eq_str(L, 1, "CheakAccountResponseMsg"))
                {
                    translator.PushMsgType(L, MsgType.CheakAccountResponseMsg);
                }
				else if (LuaAPI.xlua_is_eq_str(L, 1, "RegisterAccountMsg"))
                {
                    translator.PushMsgType(L, MsgType.RegisterAccountMsg);
                }
				else if (LuaAPI.xlua_is_eq_str(L, 1, "GetAllHeroDataMsg"))
                {
                    translator.PushMsgType(L, MsgType.GetAllHeroDataMsg);
                }
				else if (LuaAPI.xlua_is_eq_str(L, 1, "GetAllHeroDataResponseMsg"))
                {
                    translator.PushMsgType(L, MsgType.GetAllHeroDataResponseMsg);
                }
				else if (LuaAPI.xlua_is_eq_str(L, 1, "AddHeroMsg"))
                {
                    translator.PushMsgType(L, MsgType.AddHeroMsg);
                }
				else if (LuaAPI.xlua_is_eq_str(L, 1, "GetPlayerMoneyMsg"))
                {
                    translator.PushMsgType(L, MsgType.GetPlayerMoneyMsg);
                }
				else if (LuaAPI.xlua_is_eq_str(L, 1, "ChangePlayerMoneyMsg"))
                {
                    translator.PushMsgType(L, MsgType.ChangePlayerMoneyMsg);
                }
				else
                {
                    return LuaAPI.luaL_error(L, "invalid string for MsgType!");
                }

            }
			
            else
            {
                return LuaAPI.luaL_error(L, "invalid lua type for MsgType! Expect number or string, got + " + lua_type);
            }

            return 1;
		}
	}
    
    public class TutorialTestEnumWrap
    {
		public static void __Register(RealStatePtr L)
        {
		    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		    Utils.BeginObjectRegister(typeof(Tutorial.TestEnum), L, translator, 0, 0, 0, 0);
			Utils.EndObjectRegister(typeof(Tutorial.TestEnum), L, translator, null, null, null, null, null);
			
			Utils.BeginClassRegister(typeof(Tutorial.TestEnum), L, null, 3, 0, 0);

            
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "E1", Tutorial.TestEnum.E1);
            
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "E2", Tutorial.TestEnum.E2);
            

			Utils.RegisterFunc(L, Utils.CLS_IDX, "__CastFrom", __CastFrom);
            
            Utils.EndClassRegister(typeof(Tutorial.TestEnum), L, translator);
        }
		
		[MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int __CastFrom(RealStatePtr L)
		{
			ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			LuaTypes lua_type = LuaAPI.lua_type(L, 1);
            if (lua_type == LuaTypes.LUA_TNUMBER)
            {
                translator.PushTutorialTestEnum(L, (Tutorial.TestEnum)LuaAPI.xlua_tointeger(L, 1));
            }
			
            else if(lua_type == LuaTypes.LUA_TSTRING)
            {

			    if (LuaAPI.xlua_is_eq_str(L, 1, "E1"))
                {
                    translator.PushTutorialTestEnum(L, Tutorial.TestEnum.E1);
                }
				else if (LuaAPI.xlua_is_eq_str(L, 1, "E2"))
                {
                    translator.PushTutorialTestEnum(L, Tutorial.TestEnum.E2);
                }
				else
                {
                    return LuaAPI.luaL_error(L, "invalid string for Tutorial.TestEnum!");
                }

            }
			
            else
            {
                return LuaAPI.luaL_error(L, "invalid lua type for Tutorial.TestEnum! Expect number or string, got + " + lua_type);
            }

            return 1;
		}
	}
    
    public class TutorialDerivedClassTestEnumInnerWrap
    {
		public static void __Register(RealStatePtr L)
        {
		    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		    Utils.BeginObjectRegister(typeof(Tutorial.DerivedClass.TestEnumInner), L, translator, 0, 0, 0, 0);
			Utils.EndObjectRegister(typeof(Tutorial.DerivedClass.TestEnumInner), L, translator, null, null, null, null, null);
			
			Utils.BeginClassRegister(typeof(Tutorial.DerivedClass.TestEnumInner), L, null, 3, 0, 0);

            
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "E3", Tutorial.DerivedClass.TestEnumInner.E3);
            
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "E4", Tutorial.DerivedClass.TestEnumInner.E4);
            

			Utils.RegisterFunc(L, Utils.CLS_IDX, "__CastFrom", __CastFrom);
            
            Utils.EndClassRegister(typeof(Tutorial.DerivedClass.TestEnumInner), L, translator);
        }
		
		[MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int __CastFrom(RealStatePtr L)
		{
			ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			LuaTypes lua_type = LuaAPI.lua_type(L, 1);
            if (lua_type == LuaTypes.LUA_TNUMBER)
            {
                translator.PushTutorialDerivedClassTestEnumInner(L, (Tutorial.DerivedClass.TestEnumInner)LuaAPI.xlua_tointeger(L, 1));
            }
			
            else if(lua_type == LuaTypes.LUA_TSTRING)
            {

			    if (LuaAPI.xlua_is_eq_str(L, 1, "E3"))
                {
                    translator.PushTutorialDerivedClassTestEnumInner(L, Tutorial.DerivedClass.TestEnumInner.E3);
                }
				else if (LuaAPI.xlua_is_eq_str(L, 1, "E4"))
                {
                    translator.PushTutorialDerivedClassTestEnumInner(L, Tutorial.DerivedClass.TestEnumInner.E4);
                }
				else
                {
                    return LuaAPI.luaL_error(L, "invalid string for Tutorial.DerivedClass.TestEnumInner!");
                }

            }
			
            else
            {
                return LuaAPI.luaL_error(L, "invalid lua type for Tutorial.DerivedClass.TestEnumInner! Expect number or string, got + " + lua_type);
            }

            return 1;
		}
	}
    
}