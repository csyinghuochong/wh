using MongoDB.Bson.Serialization.Attributes;
using System.Collections.Generic;

namespace ET
{

    
    /// <summary>
    /// 角色相关数据
    /// </summary>
    public class RoleInfoComponentServer : Entity, IAwake, IDestroy, ITransfer, IUnitCache
    {
        public RoleInfo RoleInfo = new RoleInfo();

         public string Account;
         public string Password;
          /// <summary>
          /// 登录或者零点刷新的时候会改变.主要用来体力恢复、刷新数据、签到登录天数。
          /// </summary>
        public long LastLoginTime;

        /// <summary>上次离线时间。重要跑马灯按这个时间和本次上线补播。</summary>
        public long LastOfflineTime;

        /// <summary>新角色待首次进入主城；仅初始化时置为 true，成功进城后清除并持久化。</summary>
        public bool PendingBeginnerPoint;

        /// <summary>组队机器人已成功应用 TestAccount_GM 10061；随角色持久化，重登、切图和复活均不得再次应用。</summary>
        public bool TeamRobotAccountInitialized;

        /// <summary>主城下线时的世界坐标；空值表示没有待恢复位置。登录成功进城后清除，普通回城不使用。</summary>
        public UnityEngine.Vector3? MainCityLogoutPosition;


        /// <summary>
        /// 今日在线时长
        /// </summary>
        public long TodayOnLine;

        public string RemoteAddress;

        public string UserName;


        public long UpdateCombatTime;

        /// <summary>
        /// 历史最高战力。当前战力在 RoleInfo.Combat。
        /// 121 读这个值；122 只累计它被抬高的差值。
        /// </summary>
        public int MaxCombat;

        public int RechargeBuChang; //充值补偿  目前主要用于玩家充值成功但是掉线的情况上线后给与补偿

        [BsonIgnore]
        public readonly M2C_RoleDataBroadcast m2C_RoleDataBroadcast  = new M2C_RoleDataBroadcast();
        [BsonIgnore]
        public readonly M2C_RoleDataUpdate m2C_RoleDataUpdate = new M2C_RoleDataUpdate();

        /// <summary>上次重算的直接加成（不含六维转换），仅用于属性飘字；不存档，切场景后重新建立基准。</summary>
        [BsonIgnore]
        public readonly Dictionary<int, long> DirectAttributeSnapshot = new Dictionary<int, long>();


        public List<BuffTransferData> Buffs = new List<BuffTransferData>();

    }
}
