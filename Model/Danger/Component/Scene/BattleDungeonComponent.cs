using System;

using System.Collections.Generic;

namespace ET
{
    public class BattleDungeonComponent : Entity, IAwake, IDestroy
    {
        // 以战场实例为生命周期，离场重进保留本场统计，实例销毁时一同释放。
        public Dictionary<long, BattlePlayerInfo> Players = new Dictionary<long, BattlePlayerInfo>();
        // 旗子运行时 UnitId -> 占领进度；每个旗点独立推进，归属仍保存在旗子的 BattleCamp。
        public Dictionary<long, int> FlagProgresses = new Dictionary<long, int>();
        // 旗子运行时 UnitId -> 下次计分的服务端时间戳（毫秒）；变为中立时移除。
        public Dictionary<long, long> FlagScoreTimes = new Dictionary<long, long>();
        public long FlagTimerId;
        public int CampScore_1;
        public int CampScore_2;
        public int CampKillNumber_1;
        public int CampKillNumber_2;
        public bool SendReward;

        public long BattleOpenTime = 0;
        public M2C_BattleInfoResult m2C_BattleInfoResult = new M2C_BattleInfoResult();  
    }
}
