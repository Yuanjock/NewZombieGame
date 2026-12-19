using Google.Protobuf;
using System;

namespace NewZoobeServer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //先做数据迁移：为所有老用户补上默认角色1和默认金币150，再开启网络监听
            AccountManager.Instance.EnsureDefaultRoles();
            AccountManager.Instance.EnsureDefaultGold();
            Server.Instance.Start("127.0.0.1", 8080, 50);
            NetMsgTool.Instance.init();
            while (true)
            {
                string input = Console.ReadLine();
                if (input == "exit")
                {
                    break;
                }
                else if (input == "send")
                {
                    Server.Instance.Send("1");
                }
            }
        }
    }
}
