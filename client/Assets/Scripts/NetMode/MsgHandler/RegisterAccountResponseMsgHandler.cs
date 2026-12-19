public class RegisterAccountResponseMsgHandler : BaseMsgHandler
{
    public override void DealMsg(byte[] msg)
    {
        RegisterAccountResponseMsg Rmsg = RegisterAccountResponseMsg.Parser.ParseFrom(msg,8,msg.Length-8);
        EventCenter.Instance.EventTrigger<int>(EventType.RegisterAccountResponseMsg,Rmsg.Code);
    }
}