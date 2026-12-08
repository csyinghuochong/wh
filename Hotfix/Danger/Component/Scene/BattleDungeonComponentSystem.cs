using System.Collections.Generic;

namespace ET
{

    [ObjectSystem]
    public class BattleDungeonComponentAwakeSystem : AwakeSystem<BattleDungeonComponent>
    {

        public override void Awake(BattleDungeonComponent self)
        {
            self.CampKillNumber_1 = 0;
            self.CampKillNumber_2 = 0;
            self.SendReward = false;
            self.Players.Clear();
        }
    }

    public static class BattleDungeonComponentSystem
    {
        /// <summary>玩家落地后登记参战信息；本场再次进入仅刷新身份，不重置统计。</summary>
        public static BattlePlayerInfo RegisterPlayer(this BattleDungeonComponent self, Unit player)
        {
            if (!self.Players.TryGetValue(player.Id, out BattlePlayerInfo info))
            {
                info = new BattlePlayerInfo() { UnitId = player.Id };
                self.Players.Add(player.Id, info);
            }

            RoleInfo role = player.GetComponent<RoleInfoComponentServer>().RoleInfo;
            info.Name = role.Name;
            info.Occ = role.Occ;
            info.Level = role.Lv;
            info.Camp = player.GetBattleCamp();
            return info;
        }

        private static Unit GetPlayer(this BattleDungeonComponent self, Unit source)
        {
            if (source == null || source.IsDisposed || source.DomainScene() != self.DomainScene())
            {
                return null;
            }

            Unit player = source.Type == UnitType.Player ? source : self.DomainScene().GetComponent<UnitComponent>().Get(source.MasterId);
            if (player == null || player.IsDisposed || player.Type != UnitType.Player || !self.Players.ContainsKey(player.Id))
            {
                return null;
            }

            return player;
        }

        /// <summary>由服务端生命值事件推进：敌方玩家实际扣血计伤害，己方玩家实际回血计治疗，宠物沿用主人。</summary>
        public static void OnHpChange(this BattleDungeonComponent self, Unit target, Unit source, long oldHp, long newHp)
        {
            if (self.SendReward || target.Type != UnitType.Player || !self.Players.ContainsKey(target.Id))
            {
                return;
            }

            Unit player = self.GetPlayer(source);
            if (player == null || !BattleHelper.IsPlayerCamp(player.GetBattleCamp()) || !BattleHelper.IsPlayerCamp(target.GetBattleCamp()))
            {
                return;
            }

            BattlePlayerInfo info = self.Players[player.Id];
            if (oldHp > newHp && player.GetBattleCamp() != target.GetBattleCamp())
            {
                info.Damage += oldHp - newHp;
            }
            if (newHp > oldHp && player.GetBattleCamp() == target.GetBattleCamp())
            {
                info.Heal += newHp - oldHp;
            }
        }

        /// <summary>客户端读条完成后调用；不计读条时长，只接受本场存活玩家在配置交互距离内占领旗子。</summary>
        public static int CaptureFlag(this BattleDungeonComponent self, Unit player, long flagId, int expectedCamp)
        {
            int error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
            if (self.SendReward || !BattleHelper.IsBattleScene(self.DomainScene().GetComponent<MapComponent>())
                || self.GetPlayer(player) != player || !BattleHelper.IsPlayerCamp(player.GetBattleCamp()))
            {
                return error;
            }

            NumericComponent numeric = player.GetComponent<NumericComponent>();
            if (numeric.GetAsInt(NumericType.Now_Dead) != 0 || numeric.GetAsLong(NumericType.HP_Current_8) <= 0)
            {
                return error;
            }

            Unit flag = self.DomainScene().GetComponent<UnitComponent>().Get(flagId);
            if (flag == null || flag.IsDisposed || flag.Type != UnitType.Interaction
                || !LDInteractionCategory.Instance.Contain(flag.ConfigId))
            {
                return LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
            }

            // 本阶段以战场场景内配置的 Interaction 作为旗子，不允许其他场景或临时交互物被占领。
            int creatureId = flag.GetComponent<UnitInfoComponent>().Scene_Creature;
            if (!LDScene_CreatureCategory.Instance.Contain(creatureId))
            {
                return error;
            }
            LDScene_Creature creature = LDScene_CreatureCategory.Instance.Get(creatureId);
            if (creature.Scene_Id != BattleHelper.BattleSceneId || creature.Type != UnitType.Interaction
                || creature.Match_Id != flag.ConfigId || creature.Type_Create == 2)
            {
                return error;
            }

            int camp = flag.GetBattleCamp();
            if ((expectedCamp != 0 && !BattleHelper.IsPlayerCamp(expectedCamp))
                || camp != expectedCamp || camp == player.GetBattleCamp())
            {
                return error;
            }

            double distance = LDInteractionCategory.Instance.Get(flag.ConfigId).Distance;
            if (double.IsNaN(distance) || double.IsInfinity(distance) || distance <= 0
                || (player.Position - flag.Position).sqrMagnitude > distance * distance)
            {
                return error;
            }

            flag.GetComponent<NumericComponent>().Set(NumericType.BattleCamp, player.GetBattleCamp());
            return ErrorCode.ERR_Success;
        }

        /// <summary>死亡事件先增加死者次数；有效敌方玩家击杀再增加个人及阵营击杀，不推断贡献或奖励。</summary>
        public static void OnKillEvent(this BattleDungeonComponent self, Unit defend, Unit attack)
        {
            if (self.SendReward || defend.Type != UnitType.Player || !self.Players.TryGetValue(defend.Id, out BattlePlayerInfo deadInfo))
            {
                return;
            }
            deadInfo.DeathCount++;
            Unit player = self.GetPlayer(attack);
            if (player == null || !BattleHelper.IsPlayerCamp(player.GetBattleCamp())
                || !BattleHelper.IsPlayerCamp(defend.GetBattleCamp()) || player.GetBattleCamp() == defend.GetBattleCamp())
            {
                return;
            }
            self.Players[player.Id].KillCount++;
            if (player.GetBattleCamp() == CampEnum.CampPlayer_1)
            {
                self.CampKillNumber_1++;
            }
            else
            {
                self.CampKillNumber_2++;
            }
            List<Unit> units = self.DomainScene().GetComponent<UnitComponent>().GetAll();
            M2C_BattleInfoResult m2C_Battle = self.m2C_BattleInfoResult;
            m2C_Battle.SceneType = MapTypeEnum.Battle;
            m2C_Battle.CampKill_1 = self.CampKillNumber_1;
            m2C_Battle.CampKill_2 = self.CampKillNumber_2;
            for (int i = 0; i < units.Count; i++)
            {
                if (units[i].Type != UnitType.Player)
                {
                    continue;
                }

                MessageHelper.SendToClient(units[i], m2C_Battle);
            }

        }

        public static void SendReward(this BattleDungeonComponent self, List<long> Camp1Player, List<long> Camp2Player)
        {
            if (self.SendReward)
            {
                return;
            }
            self.SendReward = true;
            int winCamp = 1;
            if (self.CampKillNumber_1 > self.CampKillNumber_2)
            {
                winCamp = CampEnum.CampPlayer_1;
            }
            if (self.CampKillNumber_2 > self.CampKillNumber_1)
            {
                winCamp = CampEnum.CampPlayer_2;
            }
            LDGlobalValue ldGlobalValue = LDGlobalValueCategory.Instance.Get(56);
            List<long> winPlayers = winCamp == 1 ? Camp1Player: Camp2Player;
        
            long serverTime = TimeHelper.ServerNow();
            for (int i = 0; i < winPlayers.Count; i++)
            {
                MailInfo mailInfo = new MailInfo();
                mailInfo.Status = 0;
            }
        }

        /// <summary>
        /// 踢出还在副本的玩家
        /// </summary>
        /// <param name="self"></param>
        public static async ETTask KickOutPlayer(this BattleDungeonComponent self)
        {
            TransferArgs args = new TransferArgs(sceneType: MapTypeEnum.MainCityScene, sceneId: 0);
            List<Unit> units = self.DomainScene().GetComponent<UnitComponent>().GetAll();
            for (int i = 0; i < units.Count; i++)
            {
                if (units[i].Type != UnitType.Player)
                {
                    continue;
                }
                if (units[i].IsDisposed || units[i].IsRobot())
                {
                    continue;
                }
                await TransferHelper.TransferUnit(units[i], args);
            }
            await ETTask.CompletedTask;
        }

        public static  void OnBattleOver(this BattleDungeonComponent self, List<long> Camp1Player, List<long> Camp2Player)
        {
            self.SendReward(Camp1Player, Camp2Player);
        }
    }
}
