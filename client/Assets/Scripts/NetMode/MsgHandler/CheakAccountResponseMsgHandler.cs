public class CheakAccountResponseMsgHandler : BaseMsgHandler
{
    public override void DealMsg(byte[] msg)
    {
        CheakAccountResponseMsg Cmsg = CheakAccountResponseMsg.Parser.ParseFrom(msg,8,msg.Length - 8);
        EventCenter.Instance.EventTrigger<int>(EventType.CheakAccountResponseMsg,Cmsg.Code);
    }
}