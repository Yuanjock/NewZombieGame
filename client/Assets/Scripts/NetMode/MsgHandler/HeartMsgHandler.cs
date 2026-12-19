using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeartMsgHandler : BaseMsgHandler
{
    public override void DealMsg(byte[] msg)
    {
        HeartMsg Hmsg = HeartMsg.Parser.ParseFrom(msg,8,msg.Length-8);
        EventCenter.Instance.EventTrigger<long>(EventType.UpdateHeart,Hmsg.Time);
    }
}
