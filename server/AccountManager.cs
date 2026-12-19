using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

namespace NewZoobeServer
{
    /// <summary>
    /// 账号数据管理：注册写入、登录校验。
    /// 数据文件为 JSON Lines 格式（每行一个 UserData 的 JSON），
    /// 追加写入方便，后续 UserData 增加字段也能兼容旧数据。
    /// </summary>
    internal class AccountManager
    {
        private static AccountManager instance = new AccountManager();
        public static AccountManager Instance => instance;

        //账号数据文件路径
        private const string DataPath = @"E:\zzlt\data.txt";
        //第一个账号的起始ID
        private const int StartId = 10000;
        //新用户默认拥有的角色ID
        private const int DefaultRoleId = 1;
        //新用户默认金币数量
        private const int DefaultGold = 150;

        //文件读写锁（注册/登录可能来自不同客户端的IOCP线程）
        private readonly object fileLock = new object();

        private AccountManager() { }

        //响应码
        public const int Success = 200;          //成功
        public const int AccountExist = 401;     //注册失败：账号已存在
        public const int AccountNotFound = 402;  //登录失败：账号不存在
        public const int PasswordError = 403;    //登录失败：密码错误
        public const int OldMoneyMismatch = 404; //改变金币失败：旧金币与服务器数据不一致（乐观锁校验）

        /// <summary>
        /// 注册账号，成功则写入 data.txt。
        /// </summary>
        public int Register(string account, string password)
        {
            if (string.IsNullOrEmpty(account) || string.IsNullOrEmpty(password))
                return AccountExist;

            lock (fileLock)
            {
                List<UserData> allData = LoadAll();
                foreach (UserData data in allData)
                {
                    if (data.Account == account)
                    {
                        Console.WriteLine($"注册失败，账号已存在：{account}");
                        return AccountExist;
                    }
                }

                UserData newData = new UserData
                {
                    Id = GetNextId(allData),
                    Account = account,
                    Password = password,
                    //新注册用户默认拥有角色1
                    OwnRoleIds = new List<int> { DefaultRoleId }
                };
                AppendUser(newData);
                Console.WriteLine($"注册成功：id={newData.Id} account={account}");
                return Success;
            }
        }

        /// <summary>
        /// 登录校验：从 data.txt 中查找账号并校验密码。
        /// </summary>
        public int Login(string account, string password)
        {
            lock (fileLock)
            {
                List<UserData> allData = LoadAll();
                foreach (UserData data in allData)
                {
                    if (data.Account == account)
                    {
                        if (data.Password == password)
                        {
                            Console.WriteLine($"登录成功：id={data.Id} account={account}");
                            return Success;
                        }
                        Console.WriteLine($"登录失败，密码错误：{account}");
                        return PasswordError;
                    }
                }
                Console.WriteLine($"登录失败，账号不存在：{account}");
                return AccountNotFound;
            }
        }

        /// <summary>
        /// 数据迁移：为所有还没有角色的老用户补上默认角色1，并把结果写回 data.txt。
        /// 在服务器启动时调用，已拥有角色的用户不会被改动。
        /// </summary>
        public void EnsureDefaultRoles()
        {
            lock (fileLock)
            {
                List<UserData> allData = LoadAll();
                List<UserData> changedUsers = new List<UserData>();
                foreach (UserData data in allData)
                {
                    //旧数据没有该字段反序列化后为null或空，补上默认角色
                    if (data.OwnRoleIds == null || data.OwnRoleIds.Count == 0)
                    {
                        data.OwnRoleIds = new List<int> { DefaultRoleId };
                        changedUsers.Add(data);
                    }
                }

                if (changedUsers.Count == 0)
                {
                    Console.WriteLine("角色数据检查完成：所有用户均已拥有默认角色，无需迁移");
                    return;
                }

                SaveAll(allData);
                foreach (UserData data in changedUsers)
                {
                    Console.WriteLine($"数据迁移：用户 id={data.Id} account={data.Account} 已补上默认角色{DefaultRoleId}");
                }
                Console.WriteLine($"数据迁移完成，共更新{changedUsers.Count}个用户，全部用户数：{allData.Count}");
            }
        }

        /// <summary>
        /// 金币数据迁移：为还没有金币字段的老用户补上默认金币150并写回 data.txt。
        /// 通过检查原始JSON行中是否存在"Gold"字段来判断，
        /// 这样已花光金币(Gold=0)的老用户不会被误重置，迁移只执行一次。
        /// </summary>
        public void EnsureDefaultGold()
        {
            lock (fileLock)
            {
                if (!File.Exists(DataPath))
                {
                    Console.WriteLine("金币数据检查完成：暂无用户数据，无需迁移");
                    return;
                }

                List<UserData> allData = new List<UserData>();
                List<UserData> changedUsers = new List<UserData>();
                string[] lines = File.ReadAllLines(DataPath);
                foreach (string line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue;
                    UserData data;
                    try
                    {
                        data = JsonSerializer.Deserialize<UserData>(line);
                    }
                    catch (JsonException)
                    {
                        //跳过损坏的单行数据，与LoadAll保持一致
                        continue;
                    }
                    if (data == null || string.IsNullOrEmpty(data.Account))
                        continue;

                    //检查原始行是否带有Gold字段，缺字段的老用户才补默认值
                    bool hasGold = false;
                    try
                    {
                        using (JsonDocument doc = JsonDocument.Parse(line))
                        {
                            hasGold = doc.RootElement.TryGetProperty("Gold", out _);
                        }
                    }
                    catch (JsonException)
                    {
                    }
                    if (!hasGold)
                    {
                        data.Gold = DefaultGold;
                        changedUsers.Add(data);
                    }
                    allData.Add(data);
                }

                if (changedUsers.Count == 0)
                {
                    Console.WriteLine("金币数据检查完成：所有用户均已拥有金币数据，无需迁移");
                    return;
                }

                SaveAll(allData);
                foreach (UserData data in changedUsers)
                {
                    Console.WriteLine($"数据迁移：用户 id={data.Id} account={data.Account} 已补上默认金币{DefaultGold}");
                }
                Console.WriteLine($"金币数据迁移完成，共更新{changedUsers.Count}个用户，全部用户数：{allData.Count}");
            }
        }

        /// <summary>
        /// 按账号查询用户数据，找不到返回null。
        /// </summary>
        public UserData GetUserData(string account)
        {
            lock (fileLock)
            {
                foreach (UserData data in LoadAll())
                {
                    if (data.Account == account)
                        return data;
                }
                return null;
            }
        }

        /// <summary>
        /// 给指定账号添加一个角色id并写回 data.txt（重复添加自动忽略）。
        /// 返回false表示账号不存在。
        /// </summary>
        public bool AddRole(string account, int roleId)
        {
            lock (fileLock)
            {
                List<UserData> allData = LoadAll();
                foreach (UserData data in allData)
                {
                    if (data.Account == account)
                    {
                        if (data.OwnRoleIds == null)
                            data.OwnRoleIds = new List<int>();
                        if (!data.OwnRoleIds.Contains(roleId))
                        {
                            data.OwnRoleIds.Add(roleId);
                            SaveAll(allData);
                            Console.WriteLine($"添加角色成功：账号={account} 角色id={roleId} 当前角色=[{string.Join(",", data.OwnRoleIds)}]");
                        }
                        else
                        {
                            Console.WriteLine($"账号={account} 已拥有角色id={roleId}，无需重复添加");
                        }
                        return true;
                    }
                }
                Console.WriteLine($"添加角色失败：账号不存在 {account}");
                return false;
            }
        }

        /// <summary>
        /// 乐观锁方式更新金币：先校验客户端带来的oldGold是否与存档中的当前金币一致，
        /// 一致才覆盖为newGold并写回 data.txt，防止并发修改互相覆盖。
        /// 返回结果码：200成功 / 402账号不存在 / 404旧金币不一致。
        /// </summary>
        public int UpdateGold(string account, int oldGold, int newGold)
        {
            lock (fileLock)
            {
                List<UserData> allData = LoadAll();
                foreach (UserData data in allData)
                {
                    if (data.Account == account)
                    {
                        //乐观锁校验：客户端提交的旧金币必须与服务器当前金币一致
                        if (data.Gold != oldGold)
                        {
                            Console.WriteLine($"金币更新失败（乐观锁）：账号={account} 客户端旧金币={oldGold} 服务器当前金币={data.Gold}");
                            return OldMoneyMismatch;
                        }
                        data.Gold = newGold;
                        SaveAll(allData);
                        Console.WriteLine($"金币更新成功：账号={account} 金币={oldGold}->{newGold}");
                        return Success;
                    }
                }
                Console.WriteLine($"金币更新失败：账号不存在 {account}");
                return AccountNotFound;
            }
        }

        //读取全部账号数据（调用方需持有 fileLock）
        private List<UserData> LoadAll()
        {
            List<UserData> result = new List<UserData>();
            try
            {
                if (!File.Exists(DataPath))
                    return result;

                string[] lines = File.ReadAllLines(DataPath);
                foreach (string line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue;
                    try
                    {
                        UserData data = JsonSerializer.Deserialize<UserData>(line);
                        if (data != null && !string.IsNullOrEmpty(data.Account))
                            result.Add(data);
                    }
                    catch (JsonException e)
                    {
                        //跳过损坏的单行数据，不影响其他账号
                        Console.WriteLine("data.txt存在无法解析的数据行，已跳过：" + e.Message);
                    }
                }
            }
            catch (IOException e)
            {
                Console.WriteLine("读取账号数据文件失败：" + e.Message);
            }
            return result;
        }

        //追加一条账号数据（调用方需持有 fileLock）
        private void AppendUser(UserData data)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(DataPath));
                string line = JsonSerializer.Serialize(data);
                File.AppendAllText(DataPath, line + Environment.NewLine);
            }
            catch (IOException e)
            {
                Console.WriteLine("写入账号数据文件失败：" + e.Message);
            }
        }

        //全量重写账号数据文件（调用方需持有 fileLock），用于数据迁移
        private void SaveAll(List<UserData> allData)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(DataPath));
                StringBuilder sb = new StringBuilder();
                foreach (UserData data in allData)
                {
                    sb.AppendLine(JsonSerializer.Serialize(data));
                }
                File.WriteAllText(DataPath, sb.ToString());
            }
            catch (IOException e)
            {
                Console.WriteLine("重写账号数据文件失败：" + e.Message);
            }
        }

        //根据已有数据计算下一个自增ID（调用方需持有 fileLock）
        private int GetNextId(List<UserData> allData)
        {
            int maxId = StartId - 1;
            foreach (UserData data in allData)
            {
                if (data.Id > maxId)
                    maxId = data.Id;
            }
            return maxId + 1;
        }
    }
}
