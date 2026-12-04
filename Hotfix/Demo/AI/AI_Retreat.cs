using System.Collections.Generic;
using UnityEngine;

namespace ET
{
    [AIHandler]
    public class AI_Retreat : AAIHandler
    {

        public override bool Check(AIComponent aiComponent, LDAI ldai)
        {
            // 返回途中保持当前节点，避免重新索敌或切回攻击。
            if (aiComponent.IsRetreat != 0)
            {
                return true;
            }

            Unit unit = aiComponent.Unit;
            float bornDistance = PositionHelper.Distance2D(unit.GetBornPostion(), unit.Position);
            if (aiComponent.LoseAggro > 0 && bornDistance > aiComponent.LoseAggro)
            {
                return true;
            }

            if (aiComponent.TargetID == 0 && !unit.GetComponent<BuffManagerComponent>().IsInBattle)
            {
                // 没有进入战斗的怪物继续正常巡逻，不反复触发回撤。
                return false;
            }

            Unit target = aiComponent.UnitComponent.Get(aiComponent.TargetID);
            bool invalidTarget = target == null || target.IsDisposed;
            if (!invalidTarget)
            {
                NumericComponent targetNumeric = target.GetComponent<NumericComponent>();
                invalidTarget = targetNumeric.GetAsLong(NumericType.HP_Current_8) <= 0 || targetNumeric.GetAsInt(NumericType.Now_Dead) != 0;
            }

            if (invalidTarget)
            {
                aiComponent.OnTargetLost(aiComponent.TargetID);
                return aiComponent.IsRetreat != 0;
            }

            return aiComponent.ChaseRange > 0
                && PositionHelper.Distance2D(unit.Position, target.Position) > aiComponent.ChaseRange;
        }

        public override async ETTask Execute(AIComponent aiComponent, LDAI ldai, ETCancellationToken cancellationToken)
        {
            Unit unit = aiComponent.GetParent<Unit>();
            unit.GetComponent<BuffManagerComponent>().OnBattleLeave();
            bool haveStealth = false;
            // 所有怪物正常脱战；只有 Boss 的专用战斗数值用于副本入口等联动。
            if (unit.IsBoss())
            {
                unit.GetComponent<NumericComponent>().ApplyValue(NumericType.BossInCombat, 0, true, true);
                unit.GetComponent<UnitLifeComponent>()?.OnKillZhaoHuan(null);
                unit.GetComponent<AttackRecordComponent>().ClearBeAttack();
                haveStealth = AIGetTargetHelp.GetNearestStealth(unit);
            }
           
            //boss 检测， 回撤的一瞬间周围有隐身单位， 至少五秒后才回血
            //5秒后才回血，如果节点被打断不回血。

            aiComponent.TargetID = 0;
            aiComponent.IsRetreat = TimeHelper.ServerNow()+ (haveStealth ? TimeHelper.Second * 5 : 0);
            SkillManagerComponent skillManagerComponent = unit.GetComponent<SkillManagerComponent>();
            skillManagerComponent.ClearMonsterSing();
            skillManagerComponent.OnFinish(true);
            unit.Stop(0);
            List<Unit> units = UnitHelper.GetUnitList(unit.DomainScene(), UnitType.Player);
            for (int i = 0; i < units.Count; i++)
            {
                units[i].GetComponent<BuffManagerComponent>().OnRetreatRemoveBuff(unit.Id);
            }
            Vector3 bornVector3 = unit.GetBornPostion();

            NumericComponent numericComponent = unit.GetComponent<NumericComponent>();
            bool retreatSpeedAdded = unit.Type == UnitType.Monster
                && PositionHelper.Distance2D(bornVector3, unit.Position) >= 0.5f;
            // 回跑距离内临时增加固定移速，到达出生点就恢复，不等待脱战回血延时。
            try
            {
                if (retreatSpeedAdded)
                {
                    numericComponent.ChangeAttrFixed(null, NumericType.Speed_Current_15, 200, 0);
                }

                while (true)
                {
                    if (unit.GetComponent<StateComponent>().CanMove()== ErrorCode.ERR_Success)
                    {
                        unit.FindPathMoveToAsync(bornVector3, cancellationToken, false).Coroutine();
                    }
                    bool timeRet = await TimerComponent.Instance.WaitAsync(1000, cancellationToken);
                    if (unit.IsDisposed)
                    {
                        return;
                    }
                    if (!timeRet)
                    {
                        // 被击退等行为打断后，下次 AI 检查仍继续返回；中断时不回血。
                        return;
                    }

                    bool arrived = PositionHelper.Distance2D(bornVector3, unit.Position) < 0.5f;
                    if (arrived && retreatSpeedAdded)
                    {
                        retreatSpeedAdded = false;
                        numericComponent.ChangeAttrFixed(null, NumericType.Speed_Current_15, -200, 0);
                    }

                    long serverNow = TimeHelper.ServerNow();
                    if (arrived && serverNow > aiComponent.IsRetreat)
                    {
                        if (aiComponent.SceneTypeEnum != MapTypeEnum.TeamDungeon && numericComponent.GetAsInt(NumericType.Now_Dead) == 0)
                        {
                            long maxHp = numericComponent.GetAsLong(NumericType.HP_Max_10);
                            numericComponent.ApplyValue(NumericType.HP_Current_8, maxHp);
                        }
                        aiComponent.IsRetreat = 0;
                    }

                    if (aiComponent.IsRetreat == 0)
                    {
                        return;
                    }
                }
            }
            finally
            {
                // 取消回跑、停止 AI 或异常退出都撤销本次加速，重新回跑不会叠加。
                if (retreatSpeedAdded && !unit.IsDisposed)
                {
                    numericComponent.ChangeAttrFixed(null, NumericType.Speed_Current_15, -200, 0);
                }
            }
        }
    }
}
