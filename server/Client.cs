using Google.Protobuf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace NewZoobeServer
{
    internal class Client
    {
        private int Id;
        private Socket ClientSocket;
        private static int ID_COUNT = 0;
        private byte[] buffer = new byte[1024];
        //数据缓存区
        private List<byte> dataBuffer = new List<byte>();
        private int cachNum;

        //最近一次心跳时间（服务器收到心跳时的UTC毫秒时间戳）
        public long LastHeartTime { get; private set; }

        public int ID { get { return Id; } }
        public Client(Socket socket)
        {
            this.Id = ID_COUNT++;
            this.ClientSocket = socket;
            //连接建立即开始计时，客户端需在10秒内发来第一个心跳
            LastHeartTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            //接收消息
            ClientSocket.BeginReceive(buffer, cachNum, buffer.Length, SocketFlags.None, ReceiveData, null);
        }

        private void ReceiveData(IAsyncResult result)
        {
            try
            {
                cachNum = ClientSocket.EndReceive(result);
                if (cachNum > 0)
                {
                    byte[] data = new byte[cachNum];
                    Array.Copy(buffer, 0, data, 0, cachNum);
                    dataBuffer.AddRange(data);
                    cachNum = 0;
                    //处理消息
                    DealMsg();
                    //继续接收消息
                    ClientSocket.BeginReceive(buffer, cachNum, buffer.Length, SocketFlags.None, ReceiveData, null);
                }
                else
                {
                    //EndReceive返回0表示客户端主动关闭了连接
                    Console.WriteLine($"客户端{Id}主动断开连接");
                    Server.Instance.RemoveClient(this);
                    Console.WriteLine($"客户端{Id}退出，当前在线人数：{Server.Instance.OnlineCount}");
                }
            }
            catch(SocketException e)
            {
                Console.WriteLine("客户端接受消息失败"+e.ErrorCode+e.Message);
                Server.Instance.RemoveClient(this);
                Console.WriteLine($"客户端{Id}异常退出，当前在线人数：{Server.Instance.OnlineCount}");
            }
            catch(ObjectDisposedException)
            {
                //连接已因心跳超时被服务器主动关闭
            }
        }

        private void DealMsg()
        {
            int Head = 8;
            Byte[] cacheData = dataBuffer.ToArray();
            int dataoffset = 0;
            int totalLenght = cacheData.Length;
            while (cacheData.Length - dataoffset >= Head)
            {
                int ID = BitConverter.ToInt32(cacheData, dataoffset);
                int Length = BitConverter.ToInt32(cacheData, dataoffset + 4);
                //如果只有部分消息直接退出
                if (cacheData.Length - dataoffset < Head + Length)
                    break;
                //提取消息
                byte[] data = new byte[Length];
                Array.Copy(cacheData, dataoffset + Head, data, 0, Length);
                //进行下一步处理
                ReceiveData(ID, data);
                //移除已经处理过的数据
                dataoffset += Head + Length;
            }
            if (dataoffset > 0)
                dataBuffer.RemoveRange(0, dataoffset);
        }

        private void ReceiveData(int id, byte[] data)
        {
            Object msg = null;
            switch (id)
            {
                case 10001:
                    msg = HeartMsg.Parser.ParseFrom(data);
                    if (msg != null)
                    {
                        HeartMsg heartMsg = msg as HeartMsg;
                        //以服务器收到心跳的时刻刷新存活时间（不依赖客户端时钟）
                        LastHeartTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                        //心跳只回复给发送者本人
                        SendData("");
                    }
                    break;
                case 10002:
                    msg = CheakAccountMsg.Parser.ParseFrom(data);
                    if (msg != null)
                    {
                        CheakAccountMsg cheakAccountMsg = msg as CheakAccountMsg;
                        Console.WriteLine("账号验证消息" + cheakAccountMsg.Account+
                            " "+ cheakAccountMsg.Password);
                        //去 data.txt 中读取并校验账号密码
                        int code = AccountManager.Instance.Login(
                            cheakAccountMsg.Account, cheakAccountMsg.Password);
                        //打印服务端回复的登录状态码
                        Console.WriteLine($"服务端回复登录状态码：{code}");
                        //登录成功打印在线人数
                        if (code == AccountManager.Success)
                            Console.WriteLine($"客户端{Id}登入，当前在线人数：{Server.Instance.OnlineCount}");
                        //校验结果只回复给当前客户端
                        SendData("code", code);
                    }
                    break;
                case 10004:
                    msg = RegisterAccountMsg.Parser.ParseFrom(data);
                    if (msg != null)
                    {
                        RegisterAccountMsg registerAccountMsg = msg as RegisterAccountMsg;
                        Console.WriteLine("注册账号消息" + registerAccountMsg.Account +
                            " " + registerAccountMsg.Password);
                        //将账号写入 data.txt
                        int code = AccountManager.Instance.Register(
                            registerAccountMsg.Account, registerAccountMsg.Password);
                        //打印服务端回复的注册状态码
                        Console.WriteLine($"服务端回复注册状态码：{code}");
                        SendData("Recode", code);
                    }
                    break;
                case 10006:
                    msg = GetAllHeroDataMsg.Parser.ParseFrom(data);
                    if (msg != null)
                    {
                        GetAllHeroDataMsg getAllHeroDataMsg = msg as GetAllHeroDataMsg;
                        Console.WriteLine("获取角色数据消息，账号：" + getAllHeroDataMsg.Account);
                        //按账号从 data.txt 中读取用户数据
                        UserData userData = AccountManager.Instance.GetUserData(getAllHeroDataMsg.Account);
                        //把拥有的角色id列表回传给请求的客户端
                        SendHeroData(userData);
                    }
                    break;
                case 10008:
                    msg = AddHeroMsg.Parser.ParseFrom(data);
                    if (msg != null)
                    {
                        AddHeroMsg addHeroMsg = msg as AddHeroMsg;
                        Console.WriteLine($"添加角色消息：账号={addHeroMsg.Account} 角色id={addHeroMsg.Id} 请求状态码={addHeroMsg.Code}");
                        //给对应账号添加角色id并写入 data.txt
                        bool success = AccountManager.Instance.AddRole(addHeroMsg.Account, addHeroMsg.Id);
                        //回复结果：成功200，账号不存在402
                        int code = success ? AccountManager.Success : AccountManager.AccountNotFound;
                        Console.WriteLine($"服务端回复添加角色状态码：{code}");
                        SendAddHeroResult(addHeroMsg.Account, addHeroMsg.Id, code);
                    }
                    break;
                case 10009:
                    msg = GetPlayerMoneyMsg.Parser.ParseFrom(data);
                    if (msg != null)
                    {
                        GetPlayerMoneyMsg getMoneyMsg = msg as GetPlayerMoneyMsg;
                        Console.WriteLine($"获取金币消息：账号={getMoneyMsg.Username} 请求状态码={getMoneyMsg.Code}");
                        //按账号读取当前金币
                        UserData moneyUser = AccountManager.Instance.GetUserData(getMoneyMsg.Username);
                        //回复：成功带当前金币200，账号不存在402
                        int getMoneyCode = moneyUser != null ? AccountManager.Success : AccountManager.AccountNotFound;
                        int money = moneyUser != null ? moneyUser.Gold : 0;
                        Console.WriteLine($"服务端回复获取金币状态码：{getMoneyCode} 金币={money}");
                        SendGetMoneyResult(getMoneyMsg.Username, money, getMoneyCode);
                    }
                    break;
                case 10010:
                    msg = ChangePlayerMoneyMsg.Parser.ParseFrom(data);
                    if (msg != null)
                    {
                        ChangePlayerMoneyMsg changeMoneyMsg = msg as ChangePlayerMoneyMsg;
                        Console.WriteLine($"改变金币消息：账号={changeMoneyMsg.Account} 新金币={changeMoneyMsg.Newmoney}" +
                            $" 旧金币={changeMoneyMsg.Oldmoney} 请求状态码={changeMoneyMsg.Code}");
                        //乐观锁更新：Oldmoney与服务器当前金币一致才写入
                        int changeMoneyCode = AccountManager.Instance.UpdateGold(
                            changeMoneyMsg.Account, changeMoneyMsg.Oldmoney, changeMoneyMsg.Newmoney);
                        //回复结果：成功200，账号不存在402，旧金币不一致404
                        Console.WriteLine($"服务端回复改变金币状态码：{changeMoneyCode}");
                        SendChangeMoneyResult(changeMoneyMsg.Account,
                            changeMoneyMsg.Newmoney, changeMoneyMsg.Oldmoney, changeMoneyCode);
                    }
                    break;
            }


        }

        //关闭客户端连接（心跳超时/断线时由Server调用）
        public void Close()
        {
            try
            {
                ClientSocket.Shutdown(SocketShutdown.Both);
            }
            catch (SocketException)
            {
            }
            catch (ObjectDisposedException)
            {
                return;
            }
            try
            {
                ClientSocket.Close();
            }
            catch (SocketException)
            {
            }
        }

        public void SendData(string data, int code = AccountManager.Success)
        {
            try
            {
                if (data == "code")
                {
                    CheakAccountResponseMsg cheakAccountResponseMsg = NetMsgTool.Instance.GetMsg<CheakAccountResponseMsg>(MsgType.CheakAccountResponseMsg);
                    cheakAccountResponseMsg.Code = code;
                    NetMsgTool.Instance.GenerateBytes(MsgType.CheakAccountResponseMsg, cheakAccountResponseMsg.ToByteArray());
                    ClientSocket.BeginSend(NetMsgTool.Instance.tatolBuffs, 0, NetMsgTool.Instance.Index, SocketFlags.None, SendCallback, null);
                }
                else if (data == "Recode")
                {
                    RegisterAccountResponseMsg registerAccountResponseMsg = NetMsgTool.Instance.GetMsg<RegisterAccountResponseMsg>(MsgType.RegisterAccountResponseMsg);
                    registerAccountResponseMsg.Code = code;
                    NetMsgTool.Instance.GenerateBytes(MsgType.RegisterAccountResponseMsg, registerAccountResponseMsg.ToByteArray());
                    ClientSocket.BeginSend(NetMsgTool.Instance.tatolBuffs, 0, NetMsgTool.Instance.Index, SocketFlags.None, SendCallback, null);
                }
                else
                {
                    HeartMsg heartMsg = NetMsgTool.Instance.GetMsg<HeartMsg>(MsgType.HeartMsg);
                    heartMsg.Time = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                    NetMsgTool.Instance.GenerateBytes(MsgType.HeartMsg, heartMsg.ToByteArray());
                    ClientSocket.BeginSend(NetMsgTool.Instance.tatolBuffs, 0, NetMsgTool.Instance.Index, SocketFlags.None, SendCallback, null);
                }


            }
            catch (SocketException e)
            {
                Console.WriteLine("客户端发送消息失败" + e.ErrorCode + e.Message);
            }
            catch (ObjectDisposedException)
            {
                //连接已关闭
            }
        }

        private void SendCallback(IAsyncResult result)
        {
            try
            {
                int bytesSent = ClientSocket.EndSend(result);
            }
            catch (SocketException e)
            {
                Console.WriteLine("客户端发送消息失败" + e.ErrorCode + e.Message);
            }
            catch (ObjectDisposedException)
            {
                //连接已关闭
            }
        }

        //发送角色数据响应：把用户拥有的角色id列表回传给该客户端
        public void SendHeroData(UserData userData)
        {
            try
            {
                GetAllHeroDataResponseMsg responseMsg = NetMsgTool.Instance.GetMsg<GetAllHeroDataResponseMsg>(MsgType.GetAllHeroDataResponseMsg);
                //复用的消息对象必须先清空，否则上一次的角色列表会叠加
                responseMsg.Data.Clear();
                if (userData != null)
                {
                    foreach (int roleId in userData.OwnRoleIds)
                        responseMsg.Data.Add(roleId);
                    Console.WriteLine($"回复角色数据：账号={userData.Account} 角色id=[{string.Join(",", userData.OwnRoleIds)}]");
                }
                else
                {
                    Console.WriteLine("回复角色数据：账号不存在，返回空角色列表");
                }
                NetMsgTool.Instance.GenerateBytes(MsgType.GetAllHeroDataResponseMsg, responseMsg.ToByteArray());
                ClientSocket.BeginSend(NetMsgTool.Instance.tatolBuffs, 0, NetMsgTool.Instance.Index, SocketFlags.None, SendCallback, null);
            }
            catch (SocketException e)
            {
                Console.WriteLine("客户端发送消息失败" + e.ErrorCode + e.Message);
            }
            catch (ObjectDisposedException)
            {
                //连接已关闭
            }
        }

        //回复添加角色结果：复用AddHeroMsg，客户端凭Code区分（201请求、200成功）
        public void SendAddHeroResult(string account, int roleId, int code)
        {
            try
            {
                AddHeroMsg addHeroMsg = NetMsgTool.Instance.GetMsg<AddHeroMsg>(MsgType.AddHeroMsg);
                addHeroMsg.Account = account;
                addHeroMsg.Id = roleId;
                addHeroMsg.Code = code;
                NetMsgTool.Instance.GenerateBytes(MsgType.AddHeroMsg, addHeroMsg.ToByteArray());
                ClientSocket.BeginSend(NetMsgTool.Instance.tatolBuffs, 0, NetMsgTool.Instance.Index, SocketFlags.None, SendCallback, null);
            }
            catch (SocketException e)
            {
                Console.WriteLine("客户端发送消息失败" + e.ErrorCode + e.Message);
            }
            catch (ObjectDisposedException)
            {
                //连接已关闭
            }
        }

        //回复获取金币结果：复用GetPlayerMoneyMsg，客户端凭Code区分（201请求、200成功）
        public void SendGetMoneyResult(string username, int money, int code)
        {
            try
            {
                GetPlayerMoneyMsg getMoneyMsg = NetMsgTool.Instance.GetMsg<GetPlayerMoneyMsg>(MsgType.GetPlayerMoneyMsg);
                getMoneyMsg.Username = username;
                getMoneyMsg.Money = money;
                getMoneyMsg.Code = code;
                NetMsgTool.Instance.GenerateBytes(MsgType.GetPlayerMoneyMsg, getMoneyMsg.ToByteArray());
                ClientSocket.BeginSend(NetMsgTool.Instance.tatolBuffs, 0, NetMsgTool.Instance.Index, SocketFlags.None, SendCallback, null);
            }
            catch (SocketException e)
            {
                Console.WriteLine("客户端发送消息失败" + e.ErrorCode + e.Message);
            }
            catch (ObjectDisposedException)
            {
                //连接已关闭
            }
        }

        //回复改变金币结果：复用ChangePlayerMoneyMsg，客户端凭Code区分（201请求、200成功）
        public void SendChangeMoneyResult(string account, int newMoney, int oldMoney, int code)
        {
            try
            {
                ChangePlayerMoneyMsg changeMoneyMsg = NetMsgTool.Instance.GetMsg<ChangePlayerMoneyMsg>(MsgType.ChangePlayerMoneyMsg);
                changeMoneyMsg.Account = account;
                changeMoneyMsg.Newmoney = newMoney;
                changeMoneyMsg.Oldmoney = oldMoney;
                changeMoneyMsg.Code = code;
                NetMsgTool.Instance.GenerateBytes(MsgType.ChangePlayerMoneyMsg, changeMoneyMsg.ToByteArray());
                ClientSocket.BeginSend(NetMsgTool.Instance.tatolBuffs, 0, NetMsgTool.Instance.Index, SocketFlags.None, SendCallback, null);
            }
            catch (SocketException e)
            {
                Console.WriteLine("客户端发送消息失败" + e.ErrorCode + e.Message);
            }
            catch (ObjectDisposedException)
            {
                //连接已关闭
            }
        }
    }
}
