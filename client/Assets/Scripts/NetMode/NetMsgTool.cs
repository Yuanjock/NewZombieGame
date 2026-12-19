using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using Google.Protobuf;
using XLua;
using XLua.LuaDLL;
[LuaCallCSharp]
public enum MsgType
{
    HeartMsg,
    CheakAccountMsg,
    CheakAccountResponseMsg,
    RegisterAccountMsg,
    GetAllHeroDataMsg,
    GetAllHeroDataResponseMsg,
    AddHeroMsg,
    GetPlayerMoneyMsg,
    ChangePlayerMoneyMsg
}

[LuaCallCSharp]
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

    public byte[] GenerateBytesArray(MsgType type,byte[] data)
    {
        byte[] msg = null;
        switch(type)
        {
            case MsgType.HeartMsg:
                msg = CopyDataArray(10001,data);
                break;
            case MsgType.CheakAccountMsg:
                msg = CopyDataArray(10002,data);
                break;
            case MsgType.CheakAccountResponseMsg:
                msg = CopyDataArray(10003,data);
                break;
            case MsgType.RegisterAccountMsg:
                msg = CopyDataArray(10004,data);
                break;
            case MsgType.GetAllHeroDataMsg:
                msg = CopyDataArray(10006,data);
                break;
            case MsgType.GetAllHeroDataResponseMsg:
                msg = CopyDataArray(10007,data);
                break;
            case MsgType.AddHeroMsg:
                msg = CopyDataArray(10008,data);
                break;
            case MsgType.GetPlayerMoneyMsg:
                msg = CopyDataArray(10009,data);
                break;
            case MsgType.ChangePlayerMoneyMsg:
                msg = CopyDataArray(10010,data);
                break;
        }
        return msg;
    }

    public T GetMsg<T>(MsgType type) where T:class,IMessage,new()
    {
        if(dic.ContainsKey(type))
            return dic[type] as T;
        return default(T);
    }

    public byte[] MakeCheakAccountMsg(string username,string password)
    {
        CheakAccountMsg msg = GetMsg<CheakAccountMsg>(MsgType.CheakAccountMsg);
        msg.Account =username;
        msg.Password = password;
        return GenerateBytesArray(MsgType.CheakAccountMsg,msg.ToByteArray());
    }

    public byte[] MakeRegisterAccountMsg(string username,string password)
    {
        RegisterAccountMsg msg = GetMsg<RegisterAccountMsg>(MsgType.RegisterAccountMsg);
        msg.Account = username;
        msg.Password = password;
        return GenerateBytesArray(MsgType.RegisterAccountMsg,msg.ToByteArray());
    }

    public byte[] MakeGetAllHeroDataMsg(string username)
    {
        GetAllHeroDataMsg msg = GetMsg<GetAllHeroDataMsg>(MsgType.GetAllHeroDataMsg);
        msg.Account = username;
        return GenerateBytesArray(MsgType.GetAllHeroDataMsg,msg.ToByteArray());
    }

    public byte[] MakeGetPlayerMoneyMsg(string username)
    {
        GetPlayerMoneyMsg msg = GetMsg<GetPlayerMoneyMsg>(MsgType.GetPlayerMoneyMsg);
        msg.Username = username;
        msg.Money = -1;
        msg.Code = 201;
        return GenerateBytesArray(MsgType.GetPlayerMoneyMsg,msg.ToByteArray());
    }

    public byte[] MakeChangePlayerMoneyMsg(string account,int Newmoney,int Oldmoney)
    {
        ChangePlayerMoneyMsg msg = GetMsg<ChangePlayerMoneyMsg>(MsgType.ChangePlayerMoneyMsg);
        msg.Account = account;
        msg.Newmoney = Newmoney;
        msg.Oldmoney = Oldmoney;
        msg.Code = 201;
        return GenerateBytesArray(MsgType.ChangePlayerMoneyMsg,msg.ToByteArray());
    }

    public byte[] MakeAddHeroMsg(string account,int id)
    {
        AddHeroMsg msg = GetMsg<AddHeroMsg>(MsgType.AddHeroMsg);
        msg.Account = account;
        msg.Id = id;
        msg.Code = 201;
        return GenerateBytesArray(MsgType.AddHeroMsg,msg.ToByteArray());
    }
    private void CopyData(int id,byte[] data)
    {
        // BitConverter.GetBytes(id).CopyTo(ID,0);
        BinaryPrimitives.WriteInt32LittleEndian(tatolBuffs.AsSpan(index),id);
        // BitConverter.GetBytes(data.Length).CopyTo(Length,0);
        index += 4;
        BinaryPrimitives.WriteInt32LittleEndian(tatolBuffs.AsSpan(index),data.Length);
        index += 4;
        Array.Copy(data,0,tatolBuffs,index,data.Length);
        index += data.Length;
    }
    private byte[] CopyDataArray(int id,byte[] data)
    {
        int Getbuffindex = 0;
        byte[] msg = new byte[8 + data.Length];
        BinaryPrimitives.WriteInt32LittleEndian(msg.AsSpan(Getbuffindex),id);
        Getbuffindex  += 4;
        BinaryPrimitives.WriteInt32LittleEndian(msg.AsSpan(Getbuffindex),data.Length);
        Getbuffindex  += 4;
        Array.Copy(data,0,msg,Getbuffindex,data.Length);
        return msg;
    }
    
}
