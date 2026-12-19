using System.Collections.Generic;
using System.Diagnostics;

public class MsgHandlerMgr
{
    private Dictionary<int,BaseMsgHandler> dic;

    public void Init()
    {
        dic = new Dictionary<int, BaseMsgHandler>()
        {
            {10001,new HeartMsgHandler()},
            {10003,new CheakAccountResponseMsgHandler()},
            {10005,new RegisterAccountResponseMsgHandler()},
            {10007,new GetAllHeroDataResponseMsgHandler()},
            {10008,new AddHeroMsgHandler()},
            {10009,new GetPlayerMoneyMsgHandler()},
            {10010,new ChangePlayerMoneyMsgHandler()}
        };
    }

    public void Find(int id,byte[] msg)
    {
        if(!dic.ContainsKey(id))
            UnityEngine.Debug.Log("not find id "+ id);
        else
            dic[id].DealMsg(msg);
    }
}