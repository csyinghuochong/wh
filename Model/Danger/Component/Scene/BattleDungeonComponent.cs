using System;

using System.Collections.Generic;

namespace ET
{
    public class BattleDungeonComponent : Entity, IAwake
    {
        // 以战场实例为生命周期，离场重进保留本场统计，实例销毁时一同释放。
        public Dictionary<long, BattlePlayerInfo> Players = new Dictionary<long, BattlePlayerInfo>();
        public int CampKillNumber_1;
        public int CampKillNumber_2;
        public bool SendReward;

        public long BattleOpenTime = 0;
        public M2C_BattleInfoResult m2C_BattleInfoResult = new M2C_BattleInfoResult();  
    }
}
