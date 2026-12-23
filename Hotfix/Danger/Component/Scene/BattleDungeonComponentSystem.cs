using System;
using System.Collections.Generic;

namespace ET
{
    [Timer(TimerType.BattleSceneTimer)]
    public class BattleFlagTimer : ATimer<BattleDungeonComponent>
    {
        public override void Run(BattleDungeonComponent self)
        {
            try
            {
                self.TickFlags();
            }
            catch (Exception e)
            {
                Log.Error(e);
            }
        }
    }

    [ObjectSystem]
    public class BattleDungeonComponentAwakeSystem : AwakeSystem<BattleDungeonComponent>
    {

        public override void Awake(BattleDungeonComponent self)
        {
            self.CampKillNumber_1 = 0;
            self.CampKillNumber_2 = 0;
            self.CampScore_1 = 0;
            self.CampScore_2 = 0;
            self.SendReward = false;
            self.Players.Clear();
            self.FlagProgresses.Clear();
            self.FlagScoreTimes.Clear();
            self.FlagTimerId = 0;
        }
    }

    [ObjectSystem]
    public class BattleDungeonComponentDestroySystem : DestroySystem<BattleDungeonComponent>
    {
        public override void Destroy(BattleDungeonComponent self)
        {
            TimerComponent.Instance.Remove(ref self.FlagTimerId);
        }
    }

    public static class BattleDungeonComponentSystem
    {
        /// <summary>场景旗子创建完成后登记初始中立进度；整场共用一个定时器，每个旗点独立推进。</summary>
        public static void StartFlagTimer(this BattleDungeonComponent self)
        {
            if (self.FlagTimerId != 0 || self.SendReward)
            {
                return;
            }

            foreach (Unit unit in self.DomainScene().GetComponent<UnitComponent>().GetAll())
            {
                if (unit.IsDisposed || unit.Type != UnitType.Interaction || unit.ConfigId != BattleHelper.InteractionQiZiId)
                {
                    continue;
                }
                self.FlagProgresses[unit.Id] = 0;
            }
            self.FlagTimerId = TimerComponent.Instance.NewRepeatedTimer(BattleHelper.FlagProgressInterval, TimerType.BattleSceneTimer, self);
        }

        /// <summary>每 5 秒先清理失效旗点并推进占领，再按归属结算到期积分；广播最终积分后判断胜利，同轮双方达标时阵营 1 优先。</summary>
        public static void TickFlags(this BattleDungeonComponent self)
        {
            if (self.SendReward)
            {
                return;
            }

            UnitComponent unitComponent = self.DomainScene().GetComponent<UnitComponent>();
            List<Unit> units = unitComponent.GetAll();
            bool changed = false;
            using ListComponent<long> removedFlags = ListComponent<long>.Create();
            foreach (long flagId in self.FlagProgresses.Keys)
            {
                Unit flag = unitComponent.Get(flagId);
                if (flag == null || flag.IsDisposed || flag.Type != UnitType.Interaction || flag.ConfigId != BattleHelper.InteractionQiZiId)
                {
                    removedFlags.Add(flagId);
                }
            }
            foreach (long flagId in removedFlags)
            {
                self.FlagProgresses.Remove(flagId);
                self.FlagScoreTimes.Remove(flagId);
                changed = true;
            }

            foreach (Unit flag in units)
            {
                if (flag.IsDisposed || flag.Type != UnitType.Interaction || flag.ConfigId != BattleHelper.InteractionQiZiId)
                {
                    continue;
                }

                if (!self.FlagProgresses.TryGetValue(flag.Id, out int progress))
                {
                    self.FlagProgresses.Add(flag.Id, 0);
                    changed = true;
                }

                double distance = TaskHelper.NpcSpeakDistance;
                if (double.IsNaN(distance) || double.IsInfinity(distance) || distance <= 0)
                {
                    continue;
                }

                int camp1Count = 0;
                int camp2Count = 0;
                foreach (Unit player in units)
                {
                    if (player.IsDisposed || player.Type != UnitType.Player || !self.Players.ContainsKey(player.Id)
                        || unitComponent.UnitComponents.ContainsKey(player.Id)
                        || !((player.Position - flag.Position).sqrMagnitude <= distance * distance))
                    {
                        continue;
                    }

                    NumericComponent numeric = player.GetComponent<NumericComponent>();
                    if (numeric.GetAsInt(NumericType.Now_Dead) != 0 || numeric.GetAsLong(NumericType.HP_Current_8) <= 0)
                    {
                        continue;
                    }
                    int camp = player.GetBattleCamp();
                    if (camp == CampEnum.CampPlayer_1)
                    {
                        camp1Count++;
                    }
                    else if (camp == CampEnum.CampPlayer_2)
                    {
                        camp2Count++;
                    }
                }

                if (camp1Count == camp2Count)
                {
                    continue;
                }

                int nextProgress = camp1Count > camp2Count ? progress - 1 : progress + 1;
                nextProgress = Math.Max(-BattleHelper.FlagMaxProgress, Math.Min(BattleHelper.FlagMaxProgress, nextProgress));
                if (nextProgress == progress)
                {
                    continue;
                }

                self.FlagProgresses[flag.Id] = nextProgress;
                int nextCamp = flag.GetBattleCamp();
                if (nextProgress == 0)
                {
                    nextCamp = 0;
                }
                else if (nextProgress <= -BattleHelper.FlagCaptureProgress)
                {
                    nextCamp = CampEnum.CampPlayer_1;
                }
                else if (nextProgress >= BattleHelper.FlagCaptureProgress)
                {
                    nextCamp = CampEnum.CampPlayer_2;
                }
                if (nextCamp != flag.GetBattleCamp())
                {
                    flag.GetComponent<NumericComponent>().Set(NumericType.BattleCamp, nextCamp);
                }
                changed = true;
            }

            bool scoreChanged = self.UpdateFlagScores();
            if (changed || scoreChanged)
            {
                self.BroadcastBattleInfo();
            }
            self.CheckBattleWin();
        }

        /// <summary>每旗从占领成功起独立等待 10 秒加 5 分；反推到 0 时停止并清除计时，重新占领重新计时，平人数或已推满仍持续计分。</summary>
        private static bool UpdateFlagScores(this BattleDungeonComponent self)
        {
            long now = TimeHelper.ServerNow();
            UnitComponent units = self.DomainScene().GetComponent<UnitComponent>();
            bool changed = false;
            foreach (long flagId in self.FlagProgresses.Keys)
            {
                Unit flag = units.Get(flagId);
                if (flag == null || flag.IsDisposed || flag.Type != UnitType.Interaction || flag.ConfigId != BattleHelper.InteractionQiZiId)
                {
                    self.FlagScoreTimes.Remove(flagId);
                    continue;
                }

                int camp = flag.GetBattleCamp();
                if (!BattleHelper.IsPlayerCamp(camp))
                {
                    self.FlagScoreTimes.Remove(flagId);
                    continue;
                }
                if (!self.FlagScoreTimes.TryGetValue(flagId, out long scoreTime))
                {
                    self.FlagScoreTimes.Add(flagId, now + BattleHelper.FlagScoreInterval);
                    continue;
                }
                if (now < scoreTime)
                {
                    continue;
                }

                self.FlagScoreTimes[flagId] = now + BattleHelper.FlagScoreInterval;
                if (camp == CampEnum.CampPlayer_1)
                {
                    self.CampScore_1 = (int)Math.Min(int.MaxValue, (long)self.CampScore_1 + BattleHelper.FlagScore);
                }
                else
                {
                    self.CampScore_2 = (int)Math.Min(int.MaxValue, (long)self.CampScore_2 + BattleHelper.FlagScore);
                }
                changed = true;
            }
            return changed;
        }

        private static M2C_BattleInfoResult CreateBattleInfo(this BattleDungeonComponent self)
        {
            M2C_BattleInfoResult message = self.m2C_BattleInfoResult;
            message.SceneType = MapTypeEnum.Battle;
            message.CampKill_1 = self.CampKillNumber_1;
            message.CampKill_2 = self.CampKillNumber_2;
            message.CampScore_1 = self.CampScore_1;
            message.CampScore_2 = self.CampScore_2;
            message.Flags.Clear();
            UnitComponent unitComponent = self.DomainScene().GetComponent<UnitComponent>();
            foreach (KeyValuePair<long, int> pair in self.FlagProgresses)
            {
                Unit flag = unitComponent.Get(pair.Key);
                if (flag == null || flag.IsDisposed || flag.Type != UnitType.Interaction || flag.ConfigId != BattleHelper.InteractionQiZiId)
                {
                    continue;
                }
                message.Flags.Add(new BattleFlagInfo() { FlagId = pair.Key, Progress = pair.Value, Camp = flag.GetBattleCamp() });
            }
            return message;
        }

        /// <summary>正式入场后发送双方积分、击杀及全部旗点快照，离场重进也从服务端恢复当前状态。</summary>
        public static void SendBattleInfo(this BattleDungeonComponent self, Unit player)
        {
            MessageHelper.SendToClient(player, self.CreateBattleInfo());
        }

        /// <summary>按参战登记向本场全部已落地玩家同步完整快照，不依赖旗子 AOI。</summary>
        public static void BroadcastBattleInfo(this BattleDungeonComponent self)
        {
            M2C_BattleInfoResult message = self.CreateBattleInfo();
            UnitComponent unitComponent = self.DomainScene().GetComponent<UnitComponent>();
            foreach (Unit player in unitComponent.GetAll())
            {
                if (player.IsDisposed || player.Type != UnitType.Player || !self.Players.ContainsKey(player.Id)
                    || unitComponent.UnitComponents.ContainsKey(player.Id))
                {
                    continue;
                }
                MessageHelper.SendToClient(player, message);
            }
        }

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

        /// <summary>死亡事件先增加死者次数；有效敌方玩家击杀增加个人及阵营击杀，并为击杀方阵营加 1 分，广播后立即判胜；宠物沿用主人，不增加个人贡献。</summary>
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
                self.CampScore_1 = (int)Math.Min(int.MaxValue, (long)self.CampScore_1 + 1);
            }
            else
            {
                self.CampKillNumber_2++;
                self.CampScore_2 = (int)Math.Min(int.MaxValue, (long)self.CampScore_2 + 1);
            }
            self.BroadcastBattleInfo();
            self.CheckBattleWin();
        }

        /// <summary>占旗或击杀加分后判胜：达到临时阈值即结束，同轮双方达标阵营 1 胜；停止驱动后发送一次结算，金币仅作为客户端展示。</summary>
        public static void CheckBattleWin(this BattleDungeonComponent self)
        {
            if (self.SendReward)
            {
                return;
            }

            int winCamp;
            if (self.CampScore_1 >= BattleHelper.WinScore)
            {
                winCamp = CampEnum.CampPlayer_1;
            }
            else if (self.CampScore_2 >= BattleHelper.WinScore)
            {
                winCamp = CampEnum.CampPlayer_2;
            }
            else
            {
                return;
            }

            self.OnBattleOver();
            Scene scene = self.DomainScene();
            // 沿用关闭通知，中心对已结束战场返回实例 ID 0，由现有入场流程拦截。
            TransferHelper.NoticeFubenCenter(scene, 2).Coroutine();
            UnitComponent units = scene.GetComponent<UnitComponent>();
            foreach (Unit player in units.GetAll())
            {
                if (player.IsDisposed || player.Type != UnitType.Player || units.UnitComponents.ContainsKey(player.Id)
                    || !self.Players.TryGetValue(player.Id, out BattlePlayerInfo info) || !BattleHelper.IsPlayerCamp(info.Camp))
                {
                    continue;
                }

                bool won = info.Camp == winCamp;
                M2C_FubenSettlement message = new M2C_FubenSettlement()
                {
                    BattleResult = won ? 1 : 0,
                    RewardGold = won ? BattleHelper.WinRewardGold : 0,
                };
                MessageHelper.SendToClient(player, message);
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

        /// <summary>判胜或活动关闭时停止驱动；活动提前关闭不按击杀数推断胜负，重复调用不再发送结算。</summary>
        public static void OnBattleOver(this BattleDungeonComponent self)
        {
            self.SendReward = true;
            TimerComponent.Instance.Remove(ref self.FlagTimerId);
        }
    }
}
