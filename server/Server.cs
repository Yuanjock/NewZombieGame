using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading;

namespace NewZoobeServer
{
    internal class Server
    {
        private static Server instance = new Server();
        public static Server Instance  => instance;

        private Socket serverSocket;

        private Dictionary<int,Client> dic = new Dictionary<int, Client>();
        //字典访问锁（Accept/接收回调/Timer扫描运行在不同线程）
        private readonly object dicLock = new object();

        //心跳超时时间：10秒
        private const long HeartTimeoutMs = 10 * 1000;
        //超时检测间隔：1秒
        private const int CheckIntervalMs = 1000;
        private Timer heartCheckTimer;

        private Server()
        {
        }


        public void Start(string ip, int port, int maxNum)
        {
            serverSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            IPEndPoint endPoint = new IPEndPoint(IPAddress.Parse(ip), port);
            serverSocket.Bind(endPoint);
            serverSocket.Listen(maxNum);
            Console.WriteLine($"服务器启动成功，监听{ip}:{port}");
            serverSocket.BeginAccept(AcceptCallback, null);

            //启动心跳超时检测：每秒扫描一次，超过10秒未发心跳的客户端自动剔除
            heartCheckTimer = new Timer(CheckHeartTimeout, null, CheckIntervalMs, CheckIntervalMs);
        }

        private void AcceptCallback(IAsyncResult result)
        {
            try
            {
                Socket clientSockt = serverSocket.EndAccept(result);
                Client client = new Client(clientSockt);
                int onlineCount;
                lock (dicLock)
                {
                    dic[client.ID] = client;
                    onlineCount = dic.Count;
                }
                Console.WriteLine($"客户端{client.ID}连接成功，当前在线人数：{onlineCount}");
                serverSocket.BeginAccept(AcceptCallback, null);
            }
            catch (SocketException e)
            {
                Console.WriteLine("服务器接受客户端连接失败" + e.ErrorCode + e.Message);
            }
        }

        //心跳超时扫描
        private void CheckHeartTimeout(object state)
        {
            long nowMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            List<Client> timeoutClients = new List<Client>();
            lock (dicLock)
            {
                foreach (Client client in dic.Values)
                {
                    if (nowMs - client.LastHeartTime > HeartTimeoutMs)
                        timeoutClients.Add(client);
                }
            }

            foreach (Client client in timeoutClients)
            {
                RemoveClient(client);
                Console.WriteLine($"客户端{client.ID}心跳超时（超过10秒），已自动下线，当前在线人数：{OnlineCount}");
            }
        }

        //当前在线人数
        public int OnlineCount
        {
            get
            {
                lock (dicLock)
                {
                    return dic.Count;
                }
            }
        }

        //从在线字典中移除客户端并关闭连接
        public void RemoveClient(Client client)
        {
            bool removed = false;
            lock (dicLock)
            {
                if (dic.ContainsKey(client.ID))
                {
                    dic.Remove(client.ID);
                    removed = true;
                }
            }
            if (removed)
                client.Close();
        }

        public void Send(string data)
        {
            List<Client> clients;
            lock (dicLock)
            {
                clients = dic.Values.ToList();
            }
            foreach (var client in clients)
            {
                client.SendData(data);
            }
        }
    }
}
