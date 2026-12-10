using System;
using UnityEngine;

namespace ET
{

    [AIHandler]
    public class AI_ZhuiJi : AAIHandler
    {
        private const float RepathDistance = 0.5f;

        public override bool Check(AIComponent aiComponent, LDAI ldai)
        {
            if (aiComponent.TargetID == 0 || aiComponent.IsRetreat !=0)
            {
                return false;
            }
            Unit target = aiComponent.UnitComponent.Get(aiComponent.TargetID);
            if (target == null || target.IsDisposed || !target.IsCanBeAttack())
            {
                // 失效目标由回撤节点清理；这里保留 ID，避免直接回到巡逻而留在交战位置。
                return false;
            }
            // 受击切换目标会跳过巡逻索敌；有效目标开始追击（含已在攻击距离内）即进入战斗。
            Unit unit = aiComponent.GetParent<Unit>();
            unit.GetComponent<BuffManagerComponent>().OnBattleEnter();
            if (unit.IsBoss())
            {
                unit.GetComponent<NumericComponent>().ApplyValue(NumericType.BossInCombat, 1, true, true);
            }
            return aiComponent.IsCanZhuiJi() == ErrorCode.ERR_Success
                && !AIChaseStandHelper.IsInAttackPosition(aiComponent, target);
        }

        public override async ETTask Execute(AIComponent aiComponent, LDAI ldai, ETCancellationToken cancellationToken)
        {
            Unit unit = aiComponent.GetParent<Unit>();
            MoveComponent moveComponent = unit.GetComponent<MoveComponent>();

            long checktime = 100;

            for (int i = 0; i < 10000; i++)
            {
                Unit target = aiComponent.UnitComponent.Get(aiComponent.TargetID);
                if (target == null || target.IsDisposed || !target.IsCanBeAttack())
                {
                    // 不继续向尸体或旧位置寻路，下一次 AI 检查进入回撤/跟随。
                    aiComponent.Interrupt();
                    unit.Stop();
                    return;
                }

                Vector3 standPos = AIChaseStandHelper.GetStandPosition(aiComponent, target);
                bool inAttackRange = AIChaseStandHelper.IsInAttackPosition(aiComponent, target);
                bool canMove = aiComponent.IsCanZhuiJi() == ErrorCode.ERR_Success;
                bool moving = !moveComponent.IsArrived();

                if (!canMove || inAttackRange)
                {
                    if (moving)
                    {
                        unit.Stop(canMove ? MoveStopType.Normal : MoveStopType.SyncPosition);
                    }
                }
                else
                {
                    float destMoved = PositionHelper.Distance2D(standPos, aiComponent.TargetZhuiJi);
                    if (!moving || destMoved > RepathDistance)
                    {
                        aiComponent.TargetZhuiJi = standPos;
                        unit.FindPathMoveToAsync(standPos, cancellationToken, false).Coroutine();
                    }
                }
                bool timeRet = await TimerComponent.Instance.WaitAsync(checktime, cancellationToken);
                if (!timeRet)
                {
                    return;
                }
            }
        }
    }


}
