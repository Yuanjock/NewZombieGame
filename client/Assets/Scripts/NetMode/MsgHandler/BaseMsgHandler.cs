using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class BaseMsgHandler
{
    public abstract void DealMsg(byte[] msg);
}
