using System.Collections.Generic;

namespace ET
{
    [ObjectSystem]
    public class UnitLifeComponentAwakeSystem : AwakeSystem<UnitLifeComponent>
    {
        public override void Awake(UnitLifeComponent self)
        {
        }
    }

    public static class UnitLifeComponentSystem
    {
        public static void OnKillZhaoHuan(this UnitLifeComponent self, Unit attack)
        {
            Unit unit = self.GetParent<Unit>();
            UnitInfoComponent unitInfoComponent = unit.GetComponent<UnitInfoComponent>();
            if (unitInfoComponent == null)
            {
                Log.Debug($"unitInfoComponent == null  {unit.Type} {unit.IsDisposed}");
                return;
            }

            for (int i = unitInfoComponent.ZhaohuanIds.Count - 1; i >= 0; i--)
            {
                Unit zhaohuan = unit.GetParent<UnitComponent>().Get(unitInfoComponent.ZhaohuanIds[i]);
                if (zhaohuan == null)
                {
                    continue;
                }

                UnitLifeComponent summonLife = zhaohuan.GetComponent<UnitLifeComponent>();
                if (summonLife != null)
                {
                    summonLife.OnDead(attack != null ? attack : zhaohuan);
                }
            }

            unitInfoComponent.ZhaohuanIds.Clear();
        }

        public static void PlayDeathSkill(this UnitLifeComponent self, Unit attack)
        {
            Unit unit = self.GetParent<Unit>();
            if (unit.Type != UnitType.Monster)
            {
                return;
            }

            if (unit.ConfigId == 90000202)
            {
                Log.Warning("PlayDeathSkill: 72009045");
            }

            LDMonster ldMonster = LDMonsterCategory.Instance.Get(unit.ConfigId);
        }

        /// <summary>复活时先恢复存活状态，再同步生命与复活时间；玩家恢复最大生命的 20%（至少 1 点），其他单位仍满血复活。</summary>
        public static void OnRevive(this UnitLifeComponent self, bool bornPostion = false)
        {
            Unit unit = self.GetParent<Unit>();
            NumericComponent numericComponent = unit.GetComponent<NumericComponent>();
            long maxHp = numericComponent.GetAsLong(NumericType.HP_Max_10);
            long reviveHp = unit.Type == UnitType.Player ? System.Math.Max(1L, maxHp / 5) : maxHp;

            numericComponent.ApplyValue(NumericType.Now_Dead, 0);
            numericComponent.SetValueNoSync(NumericType.HP_Current_8, 0);
            numericComponent.ApplyChange(null, NumericType.HP_Current_8, reviveHp, 0);
            numericComponent.ApplyValue(NumericType.ReviveTime, 0);
            unit.GetComponent<SkillPassiveComponent>()?.Activeted();
            unit.GetComponent<BuffManagerComponent>()?.OnRevive();
            unit.Position = unit.GetBornPostion();
            if (unit.Type == UnitType.Monster)
            {
                unit.GetComponent<AIComponent>().Begin();
            }
        }

        public static void OnDead(this UnitLifeComponent self, Unit attack)
        {
            Unit unit = self.GetParent<Unit>();
            unit.GetComponent<MoveComponent>()?.Stop();
            unit.GetComponent<AIComponent>()?.Stop();
            unit.GetComponent<SkillPassiveComponent>()?.Stop();
            unit.GetComponent<SkillManagerComponent>()?.OnFinish(false);
            unit.GetComponent<BuffManagerComponent>()?.OnDead(attack);
            NumericComponent numericComponent = unit.GetComponent<NumericComponent>();

            if (unit.Type == UnitType.Player)
            {
                PetInfo rolePetInfo = unit.GetComponent<PetComponentServer>().GetFightPet();
                if (rolePetInfo != null)
                {
                    unit.GetParent<UnitComponent>().Remove(rolePetInfo.Id);
                    unit.GetComponent<PetComponentServer>().OnPetDead(rolePetInfo.Id);
                }

                unit.GetComponent<MountComponentServer>().Dismount();
            }

            if (unit.Type == UnitType.Player)
            {
                // 玩家死亡先取消针对死者的追击/攻击；索敌范围内有其他有效目标就切换，没有才标记回撤。
                // 不依赖最后一击的来源，避免持续伤害、其他玩家击杀后仍被怪物锁定；不在伤害回调内重入技能清理。
                List<Unit> units = UnitHelper.GetUnitList(unit.DomainScene(), UnitType.Monster);
                for (int i = 0; i < units.Count; i++)
                {
                    Unit monster = units[i];
                    monster.GetComponent<AttackRecordComponent>()?.OnRemoveAttackByUnit(unit.Id);
                    AIComponent ai = monster.GetComponent<AIComponent>();
                    if (ai == null || ai.TargetID != unit.Id)
                    {
                        continue;
                    }

                    ai.OnTargetLost(unit.Id);
                }
            }

            if (unit.Type == UnitType.Pet)
            {
                int sceneTypeEnum = unit.DomainScene().GetComponent<MapComponent>().MapTypeEnum;
            }

            if (unit.Type == UnitType.Monster)
            {
                List<Unit> units = UnitHelper.GetUnitList(unit.DomainScene(), UnitType.Player);
                for (int i = 0; i < units.Count; i++)
                {
                    units[i].GetComponent<BuffManagerComponent>().OnDeadRemoveBuffBy(unit.Id);
                }
            }

            int waitRevive = self.OnWaitRevive();
            numericComponent.ApplyValue(NumericType.Now_Dead, 1);
            Game.EventSystem.Publish(new EventType.KillEvent()
            {
                WaitRevive = waitRevive,
                UnitAttack = attack,
                UnitDefend = unit,
            });
        }

        /// <summary>0 不复活 1 等待复活</summary>
        public static int OnWaitRevive(this UnitLifeComponent self)
        {
            Unit unit = self.GetParent<Unit>();
            if (unit.Type != UnitType.Monster)
            {
                return 0;
            }

            int resurrection = 0;
            LDMonster ldMonster = LDMonsterCategory.Instance.Get(unit.ConfigId);
           
            MapComponent mapComponent = unit.DomainScene().GetComponent<MapComponent>();
            if (SeasonHelper.SeasonBossId == unit.ConfigId && mapComponent.MapTypeEnum == (int)MapTypeEnum.LocalDungeon)
            {
                LocalDungeonComponent localDungeon = unit.DomainScene().GetComponent<LocalDungeonComponent>();
                RoleInfoComponentServer roleInfoComponentServer = localDungeon.MainUnit.GetComponent<RoleInfoComponentServer>();
            }

            if (resurrection == 0)
            {
                return 0;
            }

            if (unit.MasterId > 0)
            {
                return 0;
            }

            return 0;
        }
    }
}
