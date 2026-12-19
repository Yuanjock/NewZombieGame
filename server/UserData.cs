using System;
using System.Collections.Generic;

namespace NewZoobeServer
{
    /// <summary>
    /// 玩家账号数据，持久化到 data.txt 中（每行一个 JSON 对象）。
    /// 未来需要扩展数据时，直接在本类中增加属性即可：
    /// 旧文件中缺少的新字段反序列化时会自动取默认值，不影响已有账号读取。
    /// </summary>
    [Serializable]
    public class UserData
    {
        //玩家唯一ID
        public int Id { get; set; }
        //账号
        public string Account { get; set; }
        //密码
        public string Password { get; set; }
        //拥有的角色ID列表
        public List<int> OwnRoleIds { get; set; } = new List<int>();
        //金币，新用户默认150
        public int Gold { get; set; } = 150;

        // ====== 未来扩展示例（需要时取消注释/继续添加）======
        //public string NickName { get; set; }
        //public int Level { get; set; }
        //public long LastLoginTime { get; set; }
    }
}
