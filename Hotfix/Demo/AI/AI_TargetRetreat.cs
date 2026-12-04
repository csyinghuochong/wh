using UnityEngine;

namespace ET
{

    [AIHandler]
    public class AI_TargetRetreat : AAIHandler
    {
        public override bool Check(AIComponent aiComponent, LDAI ldai)
        {
            Unit unit = aiComponent.GetParent<Unit>();
            if (aiComponent.TargetZhuiJi == Vector3.zero)
            {
                return false;
            }
            float distance = PositionHelper.Distance2D(aiComponent.TargetZhuiJi, unit.Position);
            return aiComponent.IsRetreat == 0 && distance >= aiComponent.ChaseRange;
        }

        public override async ETTask Execute(AIComponent aiComponent, LDAI ldai, ETCancellationToken cancellationToken)
        {
            Unit unit = aiComponent.GetParent<Unit>();
            unit.GetComponent<BuffManagerComponent>().OnBattleLeave();
            if (unit.IsBoss() || (unit.Type == UnitType.Monster && aiComponent.SceneTypeEnum == MapTypeEnum.TeamDungeon))
            {
                unit.GetComponent<NumericComponent>().ApplyValue(NumericType.BossInCombat, 0, true, true);
            }
            if (unit.IsBoss())
            {
                unit.GetComponent<UnitLifeComponent>()?.OnKillZhaoHuan(null);
                unit.GetComponent<AttackRecordComponent>().ClearBeAttack();
            }
            aiComponent.TargetID = 0;
            aiComponent.IsRetreat = TimeHelper.ServerNow();
            unit.Stop(0);
            await ETTask.CompletedTask;
        }
    }
}
