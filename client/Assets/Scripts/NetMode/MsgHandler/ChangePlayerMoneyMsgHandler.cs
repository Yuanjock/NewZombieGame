using System.Collections.Generic;

public class ChangePlayerMoneyMsgHandler : BaseMsgHandler
{
    public override void DealMsg(byte[] msg)
    {
       ChangePlayerMoneyMsg cmsg = ChangePlayerMoneyMsg.Parser.ParseFrom(msg,
       8,msg.Length - 8);
       EventCenter.Instance.EventTrigger<List<int>>(EventType.ChangePlayerMoneyMsg,
       new List<int>(){cmsg.Newmoney,cmsg.Oldmoney,cmsg.Code});
    }
}