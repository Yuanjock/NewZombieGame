public class GetPlayerMoneyMsgHandler : BaseMsgHandler
{
    public override void DealMsg(byte[] msg)
    {
        GetPlayerMoneyMsg gmsg = GetPlayerMoneyMsg.Parser.ParseFrom(msg,8,msg.Length-8);
        EventCenter.Instance.EventTrigger<int>(EventType.GetPlayerMoneyMsg,gmsg.Money);
    }
}