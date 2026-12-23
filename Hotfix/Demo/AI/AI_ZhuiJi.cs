using System;
using UnityEngine;

namespace ET
{

    [AIHandler]
    public class AI_ZhuiJi : AAIHandler
    {
        private const float RepathDistance = 0.5f;
        private const float EndpointUpdateDistance = 0.05f;
        private const int CheckIntervalMs = 100;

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

        /// <summary>每100ms先检查攻击接管和停步条件，再更新站位；目标移动或旧路径即将结束时接续新路径。</summary>
        public override async ETTask Execute(AIComponent aiComponent, LDAI ldai, ETCancellationToken cancellationToken)
        {
            Unit unit = aiComponent.GetParent<Unit>();
            MoveComponent moveComponent = unit.GetComponent<MoveComponent>();

            long pathTargetId = 0;
            Vector3 pathTargetPosition = Vector3.zero;

            for (int i = 0; i < 10000; i++)
            {
                if (i > 0 && !await TimerComponent.Instance.WaitAsync(CheckIntervalMs, cancellationToken))
                {
                    return;
                }
                if (unit.IsDisposed || cancellationToken.IsCancel())
                {
                    return;
                }

                Unit target = aiComponent.UnitComponent.Get(aiComponent.TargetID);
                if (target == null || target.IsDisposed || !target.IsCanBeAttack())
                {
                    // 不继续向尸体或旧位置寻路，下一次 AI 检查进入回撤/跟随。
                    aiComponent.Interrupt();
                    unit.Stop();
                    return;
                }

                bool inAttackPosition = AIChaseStandHelper.IsInAttackPosition(aiComponent, target);
                bool canMove = aiComponent.IsCanZhuiJi() == ErrorCode.ERR_Success;
                bool moving = !moveComponent.IsArrived();

                // 到达攻击站位就由原 AI 调度接管并停步，避免先停追击、等500ms检查时目标已跑出范围。
                // AIDelay按原定时器扣减，此处不额外消耗等待时间；控制导致的停步仍走下面的原分支。
                if (unit.Type == UnitType.Monster && canMove && inAttackPosition && aiComponent.AIDelay <= 0)
                {
                    aiComponent.Check();
                    if (unit.IsDisposed || cancellationToken.IsCancel())
                    {
                        return;
                    }
                }

                bool shouldStop = !canMove || inAttackPosition;
                if (moving && shouldStop)
                {
                    unit.Stop(canMove ? MoveStopType.Normal : MoveStopType.SyncPosition);
                }
                if (shouldStop)
                {
                    continue;
                }

                Vector3 standPos = AIChaseStandHelper.GetStandPosition(aiComponent, target,
                    pathTargetId == target.Id ? pathTargetPosition : (Vector3?)null);
                float destMoved = PositionHelper.Distance2D(standPos, aiComponent.TargetZhuiJi);
                // 保留常规0.5米更新阈值；快到终点时只要落点有实质变化，就提前两个检查周期接续。
                bool nearEnd = unit.Type == UnitType.Monster && moving && PositionHelper.Distance2D(unit.Position, moveComponent.FinalTarget)
                    <= unit.GetSpeedNow() * (CheckIntervalMs * 2 * 0.001f);
                float updateDistance = nearEnd ? EndpointUpdateDistance : RepathDistance;
                if (moving && pathTargetId == target.Id && destMoved <= updateDistance)
                {
                    continue;
                }

                aiComponent.TargetZhuiJi = standPos;
                pathTargetId = target.Id;
                pathTargetPosition = target.Position;
                unit.FindPathMoveToAsync(standPos, cancellationToken, false).Coroutine();
            }
        }
    }


}
