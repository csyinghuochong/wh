using System;
using UnityEngine;

namespace ET
{

    [AIHandler]
    public class AI_Attack: AAIHandler
    {

        public override bool Check(AIComponent aiComponent, LDAI ldai)
        {
            if (aiComponent.IsRetreat != 0)
            {
                return false;
            }

            Unit target = aiComponent.UnitComponent.Get(aiComponent.TargetID);
            if (target == null || target.IsDisposed || !target.IsCanBeAttack())
            {
                // 保留失效目标 ID 给优先执行的回撤节点判断，不能继续把尸体判为攻击站位。
                return false;
            }

            if (!AIChaseStandHelper.IsInAttackPosition(aiComponent, target))
            {
                return false;
            }

            // 攻击节点先于追击判断，直接进入攻击距离时也必须推进进战状态。
            Unit unit = aiComponent.Unit;
            unit.GetComponent<BuffManagerComponent>().OnBattleEnter();
            if (unit.IsBoss())
            {
                unit.GetComponent<NumericComponent>().ApplyValue(NumericType.BossInCombat, 1, true, true);
            }

            return true;
        }

        /// <summary>切入攻击先停追击；之后每200ms校验目标、站位、技能和施法权限，只有全部满足才出手。</summary>
        public override async ETTask Execute(AIComponent aiComponent, LDAI ldai, ETCancellationToken cancellationToken)
        {
            Unit unit = aiComponent.GetParent<Unit>();
            SkillManagerComponent skillManagerComponent = unit.GetComponent<SkillManagerComponent>();
            // 切入攻击时同步停止，避免取消追击协程后客户端仍沿旧路径移动。
            unit.Stop();

            for (int i = 0; i < 100000; ++i)
            {
                if (i > 0 && !await TimerComponent.Instance.WaitAsync(200, cancellationToken))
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
                    // 目标在两次 AI 检查之间死亡时立即退出攻击循环，后续由回撤/跟随节点接管。
                    aiComponent.Interrupt();
                    unit.Stop();
                    return;
                }

                int skillId = aiComponent.GetCastSkillId();
                if (skillId == 0 || !AIChaseStandHelper.IsInAttackPosition(aiComponent, target)
                    || skillManagerComponent.IsCanUseSkill(skillId) != ErrorCode.ERR_Success)
                {
                    continue;
                }

                LDSkill_Battle ldSkill = LDSkill_BattleCategory.Instance.Get(skillId);
                Vector3 direction = target.Position - unit.Position;
                C2M_SkillCmd cmd = aiComponent.c2M_SkillCmd;
                cmd.TargetID = target.Id;
                cmd.SkillID = skillId;
                if (ldSkill.NeedTarget == SkillNeedTargetType.NoTarget_0)
                {
                    cmd.TargetAngle = 0;
                    cmd.TargetDistance = 0;
                }
                else
                {
                    float angle = Mathf.Rad2Deg(Mathf.Atan2(direction.x, direction.z));
                    cmd.TargetAngle = Mathf.FloorToInt(angle);
                    cmd.TargetDistance = PositionHelper.Distance2D(unit.Position, target.Position);
                }

                aiComponent.LastAttackTime = TimeHelper.ServerNow();
                // 已开始吟唱时由吟唱完成流程出手，瞬发技能在此直接执行。
                if (!skillManagerComponent.TryBeginMonsterSing(cmd))
                {
                    skillManagerComponent.OnUseSkill(cmd, true);
                }
            }
        }
    }
}
