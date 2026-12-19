public class AddHeroMsgHandler : BaseMsgHandler
{
    public override void DealMsg(byte[] msg)
    {
        AddHeroMsg amsg = AddHeroMsg.Parser.ParseFrom(msg,8,msg.Length-8);
        EventCenter.Instance.EventTrigger<int>(EventType.AddHeroMsg,amsg.Id);
    }
}