using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using Google.Protobuf;
public enum MsgType
{
    HeartMsg,
    CheakAccountMsg,
    CheakAccountResponseMsg,
    RegisterAccountMsg,
    RegisterAccountResponseMsg,
    GetAllHeroDataMsg,
    GetAllHeroDataResponseMsg,
    AddHeroMsg,
    GetPlayerMoneyMsg,
    ChangePlayerMoneyMsg
}


public class NetMsgTool
{
    private static NetMsgTool instance  = new NetMsgTool();
    public static NetMsgTool Instance => instance;
    private NetMsgTool(){}
    private int bufferLength = 512;
    private Dictionary<MsgType,IMessage> dic;
    public byte[] tatolBuffs;
    private int index = 0;
    public int Index
    {
        get
        {
            return index;
        }
    }


    //初始化
    public void init()
    {
        tatolBuffs = new byte[bufferLength];
        dic = new Dictionary<MsgType, IMessage>()
        {
            {MsgType.HeartMsg,new HeartMsg()},
            {MsgType.CheakAccountMsg,new CheakAccountMsg()},
            {MsgType.CheakAccountResponseMsg,new CheakAccountResponseMsg()},
            {MsgType.RegisterAccountMsg,new RegisterAccountMsg()},
            { MsgType.RegisterAccountResponseMsg,new RegisterAccountResponseMsg()},
            {MsgType.GetAllHeroDataMsg,new GetAllHeroDataMsg()},
            {MsgType.GetAllHeroDataResponseMsg,new GetAllHeroDataResponseMsg()},
            {MsgType.AddHeroMsg,new AddHeroMsg()},
            {MsgType.GetPlayerMoneyMsg,new GetPlayerMoneyMsg()},
            {MsgType.ChangePlayerMoneyMsg,new ChangePlayerMoneyMsg()}
        };
    }

    public int GenerateBytes(MsgType type,byte[] data)
    {
        if(tatolBuffs == null)
            return 0;
        if(index != 0)
            index = 0;
        switch(type)
        {
            case MsgType.HeartMsg:
                CopyData(10001,data);
                break;
            case MsgType.CheakAccountMsg:
                CopyData(10002,data);
                break;
            case MsgType.CheakAccountResponseMsg:
                CopyData(10003,data);
                break;
            case MsgType.RegisterAccountMsg:
                CopyData(10004,data);
                break;
            case MsgType.RegisterAccountResponseMsg:
                CopyData(10005,data);
                break;
            case MsgType.GetAllHeroDataMsg:
                CopyData(10006,data);
                break;
            case MsgType.GetAllHeroDataResponseMsg:
                CopyData(10007,data);
                break;
            case MsgType.AddHeroMsg:
                CopyData(10008,data);
                break;
            case MsgType.GetPlayerMoneyMsg:
                CopyData(10009,data);
                break;
            case MsgType.ChangePlayerMoneyMsg:
                CopyData(10010,data);
                break;
        }
        return Index;
    }

    public T GetMsg<T>(MsgType type) where T:class,IMessage,new()
    {
        if(dic.ContainsKey(type))
            return dic[type] as T;
        return default(T);
    }
    private void CopyData(int id,byte[] data)
    {
        //消息超出缓冲区时自动扩容，防止repeated字段过长导致越界
        int need = 8 + data.Length;
        if (tatolBuffs.Length < need)
            tatolBuffs = new byte[need];
        // BitConverter.GetBytes(id).CopyTo(ID,0);
        BinaryPrimitives.WriteInt32LittleEndian(tatolBuffs.AsSpan(index),id);
        // BitConverter.GetBytes(data.Length).CopyTo(Length,0);
        index += 4;
        BinaryPrimitives.WriteInt32LittleEndian(tatolBuffs.AsSpan(index),data.Length);
        index += 4;
        Array.Copy(data,0,tatolBuffs,index,data.Length);
        index += data.Length;
    }
    
}
