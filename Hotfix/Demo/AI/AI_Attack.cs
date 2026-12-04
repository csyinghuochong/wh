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

        public override async ETTask Execute(AIComponent aiComponent, LDAI ldai, ETCancellationToken cancellationToken)
        {
            Unit unit = aiComponent.GetParent<Unit>();
            SkillManagerComponent skillManagerComponent = unit.GetComponent<SkillManagerComponent>();
            // 切入攻击时同步停止，避免取消追击协程后客户端仍沿旧路径移动。
            unit.Stop(0);

            for (int i = 0; i < 100000; ++i)
            {
                Unit target = aiComponent.UnitComponent.Get(aiComponent.TargetID);
                if (target == null || target.IsDisposed || !target.IsCanBeAttack())
                {
                    // 目标在两次 AI 检查之间死亡时立即退出攻击循环，后续由回撤/跟随节点接管。
                    aiComponent.Interrupt();
                    unit.Stop(0);
                    return;
                }

                int skillId = aiComponent.GetCastSkillId();
                if (skillId != 0 && AIChaseStandHelper.IsInAttackPosition(aiComponent, target)
                    && skillManagerComponent.IsCanUseSkill(skillId) == ErrorCode.ERR_Success)
                {
                    LDSkill_Battle ldSkill = LDSkill_BattleCategory.Instance.Get(skillId);
                    Vector3 direction = target.Position - unit.Position;
                    
                    C2M_SkillCmd cmd = aiComponent.c2M_SkillCmd;
                    //触发技能
                    cmd.TargetID = target.Id;
                    cmd.SkillID = skillId;

                    if (ldSkill.NeedTarget == SkillNeedTargetType.NoTarget_0)  //自身点
                    {
                        cmd.TargetAngle = 0;
                        cmd.TargetDistance = 0;
                    }
                    else
                    {
                        float ange = Mathf.Rad2Deg(Mathf.Atan2(direction.x, direction.z));
                        cmd.TargetAngle = Mathf.FloorToInt(ange);
                        cmd.TargetDistance = PositionHelper.Distance2D(unit.Position, target.Position);
                    }

                    long serverNow = TimeHelper.ServerNow();
                    aiComponent.LastAttackTime = serverNow;
                    // true=已起条/正在读条，到点由 OnMonsterSingComplete 出手；false=瞬发，立刻 OnUseSkill
                    if (!skillManagerComponent.TryBeginMonsterSing(cmd))
                    {
                        skillManagerComponent.OnUseSkill(cmd, true);
                    }
                }

                // 因为协程可能被中断，任何协程都要传入cancellationToken，判断如果是中断则要返回
                bool timeRet = await TimerComponent.Instance.WaitAsync(200, cancellationToken);
                if (!timeRet)
                {
                    return;
                }
            }
        }
    }
}
