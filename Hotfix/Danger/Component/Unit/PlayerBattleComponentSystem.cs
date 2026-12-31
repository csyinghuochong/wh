using System;
using System.Collections.Generic;

namespace ET
{
    [ObjectSystem]
    public class PlayerBattleComponentAwakeSystem : AwakeSystem<PlayerBattleComponent>
    {
        public override void Awake(PlayerBattleComponent self)
        {
            self.Timer = 0;
        }
    }

    [ObjectSystem]
    public class PlayerBattleComponentDestroySystem : DestroySystem<PlayerBattleComponent>
    {
        public override void Destroy(PlayerBattleComponent self)
        {
            self.Pause();
        }
    }

    [Timer(TimerType.PlayerBattleTimer)]
    public class PlayerBattleTimer : ATimer<PlayerBattleComponent>
    {
        public override void Run(PlayerBattleComponent self)
        {
            try
            {
                self.Check();
            }
            catch (Exception e)
            {
                Log.Error($"Player battle timer error: {self.Id}\n{e}");
            }
        }
    }

    public static class PlayerBattleComponentSystem
    {
        private const long LeaveDelayMs = 2000;

        /// <summary>实际扣血统一入口，直接伤害与 DOT 共用；造成和承受伤害的玩家刷新 2 秒期限，同队联动只由怪物目标入口判断。</summary>
        public static void OnDamage(Unit attacker, Unit target)
        {
            if (attacker == null || target == null || attacker == target)
            {
                return;
            }

            Unit attackPlayer = ResolvePlayer(attacker);
            Unit targetPlayer = ResolvePlayer(target);
            RefreshPlayer(attackPlayer);
            RefreshPlayer(targetPlayer);
        }

        /// <summary>成功施法或实际选中作用目标时，向战斗中的友军施放技能使施法者进战；群体治疗逐个使用实际选中的友军。</summary>
        public static void OnSkillTarget(Unit caster, LDSkill_Battle skill, Unit target)
        {
            if (skill.Target_Type != LDSkillTargetType.Ally_2
                && skill.Target_Type != LDSkillTargetType.SelfAndAlly_3
                && skill.Target_Type != LDSkillTargetType.All_9)
            {
                return;
            }

            Unit player = ResolvePlayer(caster);
            Unit ally = ResolvePlayer(target);
            if (player == null || ally == null || player == ally || !IsInBattle(ally)
                || !LDSkillHelper.IsValidTarget(caster, target, skill)
                || (!player.IsSameTeam(ally) && player.GetBattleCamp() != ally.GetBattleCamp()))
            {
                return;
            }

            RefreshPlayer(player);
        }

        /// <summary>怪物每次 AI 推进后刷新有效追击/攻击目标；持续追击也续期，同队范围只按该怪物的 AI_Param2 判断。</summary>
        public static void OnMonsterTarget(AIComponent ai)
        {
            Unit monster = ai.Unit;
            if (ai.IsDisposed || ai.IsGmStopped || ai.IsRetreat != 0 || monster == null || monster.IsDisposed
                || monster.Type != UnitType.Monster || ai.TargetID == 0 || !IsAlive(monster))
            {
                return;
            }

            Unit target = ai.UnitComponent.Get(ai.TargetID);
            if (target == null || target.IsDisposed || target.Type != UnitType.Player
                || !IsAlive(target) || !monster.IsCanAttackUnit(target))
            {
                return;
            }

            RefreshPlayer(target);
            RefreshNearbyTeam(monster, target);
        }

        /// <summary>只查询当前期限，不刷新状态；回血和辅助技能判定不会互相延长战斗。</summary>
        public static bool IsInBattle(Unit source)
        {
            Unit player = ResolvePlayer(source);
            return player != null && IsAlive(player)
                && player.GetComponent<NumericComponent>().GetAsLong(NumericType.PlayerBattleEndTime) > TimeHelper.ServerNow();
        }

        /// <summary>切图前只暂停本地到期回调，期限继续随 NumericComponent 传送；回滚或到达后由 Restore 续接。</summary>
        public static void Pause(this PlayerBattleComponent self)
        {
            TimerComponent.Instance?.Remove(ref self.Timer);
        }

        /// <summary>恢复已有进战期限，不重复触发进战 Buff；期限已过则补一次脱战事件。</summary>
        public static void Restore(this PlayerBattleComponent self)
        {
            self.Pause();
            Unit player = self.GetParent<Unit>();
            NumericComponent numeric = player.GetComponent<NumericComponent>();
            if (!IsAlive(player))
            {
                self.OnDead();
                return;
            }

            long endTime = numeric.GetAsLong(NumericType.PlayerBattleEndTime);
            if (endTime <= 0)
            {
                return;
            }

            player.GetComponent<BuffManagerComponent>().IsInBattle = true;
            self.ScheduleOrLeave(endTime);
        }

        /// <summary>死亡立即停止期限；死亡 Buff 清理由死亡入口负责，不额外触发脱战清除。</summary>
        public static void OnDead(this PlayerBattleComponent self)
        {
            self.Pause();
            Unit player = self.GetParent<Unit>();
            player.GetComponent<BuffManagerComponent>().IsInBattle = false;
            player.GetComponent<NumericComponent>().ApplyValue(NumericType.PlayerBattleEndTime, 0);
        }

        /// <summary>一次性回调到点后重读最新期限；期间有伤害/辅助/追击续期就重新排队，否则统一脱战。</summary>
        public static void Check(this PlayerBattleComponent self)
        {
            self.Pause();
            Unit player = self.GetParent<Unit>();
            if (!IsAlive(player))
            {
                self.OnDead();
                return;
            }

            self.ScheduleOrLeave(player.GetComponent<NumericComponent>().GetAsLong(NumericType.PlayerBattleEndTime));
        }

        private static void ScheduleOrLeave(this PlayerBattleComponent self, long endTime)
        {
            if (endTime > TimeHelper.ServerNow())
            {
                self.Timer = TimerComponent.Instance.NewOnceTimer(endTime, TimerType.PlayerBattleTimer, self);
                return;
            }

            Unit player = self.GetParent<Unit>();
            player.GetComponent<NumericComponent>().ApplyValue(NumericType.PlayerBattleEndTime, 0);
            player.GetComponent<BuffManagerComponent>().OnBattleLeave();
        }

        private static void RefreshPlayer(Unit player)
        {
            if (player == null || !IsAlive(player))
            {
                return;
            }

            PlayerBattleComponent battle = player.GetComponent<PlayerBattleComponent>();
            NumericComponent numeric = player.GetComponent<NumericComponent>();
            long endTime = TimeHelper.ServerNow() + LeaveDelayMs;
            numeric.ApplyValue(NumericType.PlayerBattleEndTime, endTime);
            player.GetComponent<BuffManagerComponent>().OnBattleEnter();
            // 进战 Buff 回调可能导致死亡或移除组件；只为仍存活的当前实例安排脱战。
            if (!battle.IsDisposed && battle.Timer == 0 && IsInBattle(player))
            {
                battle.Timer = TimerComponent.Instance.NewOnceTimer(endTime, TimerType.PlayerBattleTimer, battle);
            }
        }

        private static void RefreshNearbyTeam(Unit monster, Unit engagedPlayer)
        {
            if (monster.IsDisposed || !IsAlive(monster) || engagedPlayer.IsDisposed || !IsAlive(engagedPlayer))
            {
                return;
            }

            long teamId = engagedPlayer.GetTeamId();
            int range = LDMonsterCategory.Instance.Get(monster.ConfigId).AI_Param2;
            if (teamId == 0 || range <= 0)
            {
                return;
            }

            double rangeSquared = (double)range * range;
            List<Unit> units = monster.GetParent<UnitComponent>().GetAll();
            for (int i = units.Count - 1; i >= 0; i--)
            {
                // 进战 Buff 可同步移除单位，不沿用已越界的下标。
                if (i >= units.Count)
                {
                    continue;
                }
                Unit member = units[i];
                if (member.IsDisposed || member.Type != UnitType.Player || member == engagedPlayer || member.GetTeamId() != teamId)
                {
                    continue;
                }

                double dx = member.Position.x - monster.Position.x;
                double dz = member.Position.z - monster.Position.z;
                if (dx * dx + dz * dz > rangeSquared)
                {
                    continue;
                }

                RefreshPlayer(member);
            }
        }

        private static Unit ResolvePlayer(Unit source)
        {
            if (source == null || source.IsDisposed)
            {
                return null;
            }
            if (source.Type == UnitType.Player)
            {
                return source;
            }

            Unit player = source.GetParent<UnitComponent>()?.Get(source.MasterId);
            return player != null && !player.IsDisposed && player.Type == UnitType.Player ? player : null;
        }

        private static bool IsAlive(Unit unit)
        {
            if (unit.IsDisposed)
            {
                return false;
            }
            NumericComponent numeric = unit.GetComponent<NumericComponent>();
            return numeric.GetAsInt(NumericType.Now_Dead) == 0 && numeric.GetAsLong(NumericType.HP_Current_8) > 0;
        }
    }
}
