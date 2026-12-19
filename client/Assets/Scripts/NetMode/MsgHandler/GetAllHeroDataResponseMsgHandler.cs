using System.Collections.Generic;

public class GetAllHeroDataResponseMsgHandler : BaseMsgHandler
{
    public override void DealMsg(byte[] msg)
    {
        GetAllHeroDataResponseMsg gmsg = GetAllHeroDataResponseMsg.Parser.ParseFrom(msg,
        8,msg.Length - 8);
        EventCenter.Instance.EventTrigger<List<int>>(EventType.GetAllHeroDataResponseMsg,new List<int>(gmsg.Data));
    }
}