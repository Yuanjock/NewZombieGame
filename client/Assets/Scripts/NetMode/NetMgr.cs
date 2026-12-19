using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;

using Google.Protobuf;
using UnityEngine.SceneManagement;
using XLua;
[LuaCallCSharp]
public class NetMgr : SingletonMono<NetMgr>
{
    private Socket socket;
    //数据缓存
    private byte[] buffer =new byte[1024];
    private byte[] sendAll = new byte[2048];
    private int sendAllIndex = 0;
    //分包数据缓存
    private List<byte> cache = new List<byte>();
    private SocketAsyncEventArgs connect;
    private SocketAsyncEventArgs _receive;
    private SocketAsyncEventArgs _send;
    private IPEndPoint remote;
    private readonly System.Object _loackReceiveQueue = new object();
    private readonly System.Object _loackSendQueue = new object();
    //接收消息队列
    private Queue<byte[]> receiveQueue = new Queue<byte[]>();
    private int receiveCount;
    private byte[] receiveData;//用于获取单条数据
    //发送消息队列
    private Queue<byte[]> sendQueue = new Queue<byte[]>();
    private int sendCount;
    private long time = 0;
    private MsgHandlerMgr msgHandlerMgr = new MsgHandlerMgr();
    public bool isConnect;
    
    public bool NotFristConnect;

    void Start()
    {
        //Init();
        socket.ConnectAsync(connect);
        socket.ReceiveAsync(_receive);
        InvokeRepeating("SendBaseMsg",2f,2f);
    }

    public void Init()
    {
        socket = new Socket(AddressFamily.InterNetwork,SocketType.Stream,ProtocolType.Tcp);
        remote = new IPEndPoint(IPAddress.Parse("127.0.0.1"),8080);
        connect = new SocketAsyncEventArgs();
        //设置远端
        connect.RemoteEndPoint = remote;
        connect.Completed += Connect;

        _receive = new SocketAsyncEventArgs();
        _receive.SetBuffer(buffer,0,buffer.Length);
        _receive.Completed+= Receive;
        _send = new SocketAsyncEventArgs();
        EventCenter.Instance.RegisterEvent<long>(EventType.UpdateHeart,UpdateTime);
        msgHandlerMgr.Init();

    }

    public void Dispose()
    {
        this.socket.Shutdown(SocketShutdown.Both);
        this.socket.Close();
        socket = null;
        connect = null;
        _receive = null;
        _send = null;
        buffer = null;
        sendAll = null;
        remote = null;
        cache = null;
        lock(_loackReceiveQueue)
        {
            receiveQueue.Clear();
            receiveQueue = null;
        }
        lock(_loackSendQueue)
        {
            sendQueue.Clear();
            sendQueue = null;
        }
        isConnect = false;
        NotFristConnect = true;
        EventCenter.Instance.UnRegisterEvent<long>(EventType.UpdateHeart,UpdateTime);
    }
    private void UpdateTime(long time)
    {
        this.time = time/1000;
        //print(this.time);
    }
    private void Connect(object sender, SocketAsyncEventArgs e)
    {
        if(e.SocketError == SocketError.Success)
        {
            print("远端连接成功");
            this.isConnect = true;
                //连接成开始接受消息
            this.NotFristConnect = true;
            this .time = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() / 1000 ;
           
        }
        else
        {
            print("远端连接失败");
            this.NotFristConnect = true;
            this.isConnect = false;
            connect = null;
            //this.socket.Shutdown(SocketShutdown.Both);
            this.socket.Close();
            this.socket = null;
        }
        
    }

    private void Receive(object sender, SocketAsyncEventArgs e)
    {
        if(e.SocketError == SocketError.Success&& e.BytesTransferred > 0)
        {
            //处理数据
            byte[] data = new byte[e.BytesTransferred];
            //将数据复制出来
            Array.Copy(e.Buffer,e.Offset,data,0,e.BytesTransferred);
            //加入分包缓存
            cache.AddRange(data);
            DealMsg();//将完整数据塞入收消息队列交给主线程处理
            
            _receive.SetBuffer(0,buffer.Length);
            socket.ReceiveAsync(_receive);
        }
    }
    //处理数据  处理分包粘包
    private void DealMsg()
    {
        int Head = 8;
        Byte[] cacheData = cache.ToArray();
        int dataoffset = 0;
        int totalLenght = cacheData.Length;
        while(cacheData.Length - dataoffset>= Head)
        {
            //int ID = BinaryPrimitives.ReadInt32LittleEndian(cacheData.AsSpan(dataoffset)); 
            int Length = BinaryPrimitives.ReadInt32LittleEndian(cacheData.AsSpan(dataoffset + 4 ));
            //如果只有部分消息直接退出
            if(cacheData.Length - dataoffset < Head +Length)
                break;
            //提取消息
            byte[] data = new byte[Head+Length];
            Array.Copy(cacheData,dataoffset,data,0,data.Length);
            //将数据放入队列
            lock(_loackReceiveQueue)
            {
                receiveQueue.Enqueue(data);
            }
            //移除已经处理过的数据
            dataoffset += Head + Length;
        }
        if(dataoffset > 0)
            cache.RemoveRange(0,dataoffset);
    }
    //处理具体数据包
    private void ReceiveData(byte[] data)
    {
        //解析数据全部交给handler
        int ID = BinaryPrimitives.ReadInt32LittleEndian(data.AsSpan(0));
        msgHandlerMgr.Find(ID,data);
    }

    //发送数据
    private void Send(byte[] msg,int Length = 0)
    {
        if(Length == 0)
            _send.SetBuffer(msg,0,msg.Length);
        else
            _send.SetBuffer(msg,0,Length);
        socket.SendAsync(_send);
    }

    private void SendBaseMsg()
    {
       
        HeartMsg heartMsg = NetMsgTool.Instance.GetMsg<HeartMsg>(MsgType.HeartMsg);
        heartMsg.Time = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        NetMsgTool.Instance.GenerateBytes(MsgType.HeartMsg,heartMsg.ToByteArray());
        byte[] msg = new byte[NetMsgTool.Instance.Index];
        Array.Copy(NetMsgTool.Instance.tatolBuffs,0,msg,0,msg.Length);
        if(isConnect && _send != null)
        {
            //加入发送消息队列统一处理
            lock(_loackSendQueue)
            {
                sendQueue.Enqueue(msg);
            }
        }
    }

    public void SendMsg(byte[] data)
    {
        if(isConnect && _send != null)
        {
            //加入发送消息队列统一处理
            lock(_loackSendQueue)
            {
                sendQueue.Enqueue(data);
            }
        }
    }

    void Update()
    {
        if(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()/1000 - time > 10&& isConnect)
        {
            isConnect = false;
            //这里处理超时重连
            if(socket.Connected)
            {
                socket.Shutdown(SocketShutdown.Both);
            }
            socket.Close();
            socket = null;
            CancelInvoke("SendBaseMsg");
            if(SceneFSM.Instance.CurrentState == SceneState.None &&
            SceneManager.GetActiveScene().name != "BeginScene")
            {
                UIMgr.Instance.ClearAll(() =>
                {
                    SceneManager.LoadScene("BeginScene");
                });
            }
            print("超时");
            return;
        }
       
        lock(_loackReceiveQueue)
        {
            receiveCount = receiveQueue.Count;
        }
        if(receiveCount != 0)
        {
            //获取数据然后处理
            lock(_loackReceiveQueue)
            {
                while(receiveQueue.Count>0)
                {
                    receiveData = receiveQueue.Dequeue();
                    ReceiveData(receiveData);//解析数据
                }
                receiveData = null;
            } 
        }
        //发送数据把所有的数据整合成一个大包发一次
        lock(_loackSendQueue)
        {
            sendCount = sendQueue.Count;
        }
        if(sendCount != 0)
        {
            //整合队列里的所有数据成一个大包
            lock(_loackSendQueue)
            {
                while(sendQueue.Count>0)
                {
                    byte[] msg = sendQueue.Dequeue();
                    //如果数据长度超过2048那就先发再接着合拼
                    if(sendAllIndex>=sendAll.Length)
                    {
                        Send(sendAll,sendAllIndex);
                        sendAllIndex = 0;
                    }
                    Array.Copy(msg,0,sendAll,sendAllIndex,msg.Length);
                    sendAllIndex += msg.Length; 
                }
            }
            if(sendAllIndex != 0)
            {
                Send(sendAll,sendAllIndex);
                sendAllIndex = 0;
            }
        }
       
        
    }
}
