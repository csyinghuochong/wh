using System;
using UnityEngine;

namespace ET
{

    [AIHandler]
    public class AI_Follow : AAIHandler
    {

        public override bool Check(AIComponent aiComponent, LDAI ldai)
        {
            Unit unit = aiComponent.GetParent<Unit>();
            long masterid = unit.MasterId;
            Unit master = aiComponent.UnitComponent.Get(masterid);
            if (master == null || master.IsDisposed || aiComponent.AISkillIDList.Count == 0)
            {
                aiComponent.TargetID = 0;
                return true;
            }

            float distance = PositionHelper.Distance2D(unit.Position, master.Position);
            AttackRecordComponent attackRecordComponent = master.GetComponent<AttackRecordComponent>();
            if ((aiComponent.LoseAggro > 0 && distance > aiComponent.LoseAggro)
                || (aiComponent.IsRetreat != 0 && distance > 1.5f))
            {
                aiComponent.TargetID = 0;
                aiComponent.IsRetreat = TimeHelper.ServerNow();
                return true;
            }
            aiComponent.IsRetreat = 0;

            // 跟随/回撤距离仍走原配置；嘲讽期间保留已切换的目标，不读取主人的仇恨。
            if (unit.GetComponent<StateComponent>().StateTypeGet(StateTypeEnum.Mock))
            {
                Unit mockTarget = aiComponent.UnitComponent.Get(aiComponent.TargetID);
                bool valid = mockTarget != null && !mockTarget.IsDisposed && unit.IsCanAttackUnit(mockTarget);
                return !valid;
            }

            Unit enemyUnit = GetAttackTarget(aiComponent, master, attackRecordComponent.PetLockId)
                ?? GetAttackTarget(aiComponent, master, attackRecordComponent.AttackingId)
                ?? GetAttackTarget(aiComponent, master, attackRecordComponent.BeAttackId)
                ?? GetAttackTarget(aiComponent, master, aiComponent.TargetID);
            aiComponent.TargetID = enemyUnit?.Id ?? 0;
            return enemyUnit == null;
        }

        // 用追击节点的攻击站位检查主人距离，避免宠物回撤后再次追出界。远程宠物能在界内出手时保留目标。
        private static Unit GetAttackTarget(AIComponent ai, Unit master, long id)
        {
            if (id == 0)
            {
                return null;
            }

            Unit target = ai.UnitComponent.Get(id);
            if (target == null || target.IsDisposed || !ai.Unit.IsCanAttackUnit(target))
            {
                return null;
            }

            if (ai.Unit.Type == UnitType.Pet && ai.LoseAggro > 0
                && PositionHelper.Distance2D(master.Position, AIChaseStandHelper.GetStandPosition(ai, target)) > ai.LoseAggro)
            {
                return null;
            }
            return target;
        }

        public static Vector3 GetFollowPosition(Unit unit, Unit master)
        {
            Vector3 dir = unit.Position - master.Position;
            if (unit.Type == UnitType.Pet)
            {
                dir.y = 0f;
                return master.Position + dir.normalized;
            }

            float ange = Mathf.Rad2Deg(Mathf.Atan2(dir.x, dir.z));
            float addg = unit.Id % 10 * (unit.Id % 2 == 0 ? 5 : -5);
            addg += RandomHelper.RandFloat() * 5f;
            Quaternion rotation = Quaternion.Euler(0, ange + addg, 0);
            Vector3 tar = master.Position + rotation * Vector3.forward;
            return tar;
        }

        public override async ETTask Execute(AIComponent aiComponent, LDAI ldai, ETCancellationToken cancellationToken)
        {
            Unit unit = aiComponent.GetParent<Unit>();
            long masterid = unit.MasterId;
            NumericComponent numericComponent = unit.GetComponent<NumericComponent>();
            MoveComponent move = unit.GetComponent<MoveComponent>();
            Vector3 lastMasterPosition = Vector3.zero;
            float lastDistance = 0f;
            unit.Stop();

            if (aiComponent.IsRetreat != 0)
            {
                SkillManagerComponent skillManager = unit.GetComponent<SkillManagerComponent>();
                skillManager.ClearMonsterSing();
                skillManager.OnFinish(true);
            }

            while (true)
            {
                Unit master = aiComponent.UnitComponent.Get(masterid);
                if (master == null || master.IsDisposed)
                {
                    unit.Stop();
                    return;
                }

                // 未骑乘用宠物配置速度，骑乘时用坐骑速度 + 10。
                if (unit.Type == UnitType.Pet)
                {
                    MountInfo ride = master.Type == UnitType.Player ? master.GetComponent<MountComponentServer>().GetRideMount() : null;
                    int speed = ride == null ? LDPetCategory.Instance.Get(unit.ConfigId).Speed : MountHelper.GetSpeedByLv(ride.MountLv) + 10;
                    if (numericComponent.GetAsLong(NumericType.Speed_Fixed_16) != speed)
                    {
                        numericComponent.Set(NumericType.Speed_Fixed_16, speed);
                    }
                }

                int errorCode = unit.GetComponent<StateComponent>().CanMove();
                float distance = PositionHelper.Distance2D(unit.Position, master.Position);

                if (aiComponent.IsRetreat > 0 && distance < 1.5f)
                {
                    aiComponent.IsRetreat = 0;
                }

                if (distance <= 1.5f || errorCode != ErrorCode.ERR_Success)
                {
                    lastDistance = 0f;
                    if (!move.IsArrived())
                    {
                        unit.Stop(errorCode == ErrorCode.ERR_Success ? MoveStopType.Normal : MoveStopType.SyncPosition);
                    }
                }
                // 主人没移动时让宠物走完原路径。若走完仍未靠近，等主人移动后再寻路，避免在导航边界反复折返。
                else if (unit.Type != UnitType.Pet || lastDistance == 0f
                    || PositionHelper.Distance2D(lastMasterPosition, master.Position) > 0.5f
                    || (move.IsArrived() && distance < lastDistance))
                {
                    lastMasterPosition = master.Position;
                    lastDistance = distance;
                    Vector3 nextTarget = GetFollowPosition(unit, master);
                    unit.FindPathMoveToAsync(nextTarget, cancellationToken, false).Coroutine();
                }
                bool result = await TimerComponent.Instance.WaitAsync(200, cancellationToken);
                if (!result)
                {
                    return;
                }

            }
        }

        public  async ETTask Execute_2(AIComponent aiComponent, LDAI ldai, ETCancellationToken cancellationToken)
        {
            Unit unit = aiComponent.GetParent<Unit>();
            long masterid = unit.MasterId;
            Unit master = aiComponent.UnitComponent.Get(masterid);

            while (true)
            {
                long nowspeed = 60000;
                if (master != null && !master.IsDisposed)
                {
                    nowspeed = master.GetComponent<NumericComponent>().GetAsLong(NumericType.Numeric_Error);
                }
                int errorCode = unit.GetComponent<StateComponent>().CanMove();
                float distacne = PositionHelper.Distance2D(unit.Position, master.Position);

                if (aiComponent.IsRetreat > 0 && distacne < 1.5f)
                {
                    aiComponent.IsRetreat = 0;
                }

                if (errorCode == ErrorCode.ERR_Success && distacne > 1.5f)
                {
                    nowspeed = (long)(nowspeed * distacne / 2f);
                }
                else
                {
                    nowspeed = 0;
                }

                //宠物移动速度限制
                if (nowspeed >= 100000)
                {
                    nowspeed = 100000;
                }

                if (nowspeed > 0)
                {
                    Vector3 nextTarget = GetFollowPosition(unit, master);
                    unit.GetComponent<NumericComponent>().Set(NumericType.Numeric_Error, nowspeed);
                    unit.FindPathMoveToAsync(nextTarget, cancellationToken, false).Coroutine();
                }
                bool result = await TimerComponent.Instance.WaitAsync(200, cancellationToken);
                if (!result)
                {
                    aiComponent.IsRetreat = 0;
                    break;
                }

            }
        }
    }
}
