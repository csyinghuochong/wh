using System.Collections;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace ET
{
    public static class MoveHelper
    {

        // 可以多次调用，多次调用的话会取消上一次的协程
        public static async ETTask<int> FindPathMoveToAsync(this Unit unit, Vector3 target, ETCancellationToken cancellationToken = null, bool yaogan = false, int speedrate = 100, int moveFlags = 0, long faceTargetId = 0, bool isSkillMove = false)
        {
            ///以防止怪物再引力波的作用下不移动
            int moveError = unit.GetComponent<StateComponent>().ServerCanMove(isSkillMove);
            if (moveError != ErrorCode.ERR_Success)
            {
                return -1;
            }

            MapComponent mapComponent = unit.Domain.GetComponent<MapComponent>();
            using (ListComponent<Vector3> list = ListComponent<Vector3>.Create())
            {
                mapComponent.SearchPath(unit, target, list);
                List<Vector3> path = list;
                if (path.Count == 0)
                {
                    //if (unit.Type == UnitType.Player)
                    //{
                    //    Log.Debug($"玩家寻路失败： {unit.DomainZone()} {unit.Id} mapid: {mapComponent.SceneId}  x:{target.x}  y:{target.y} z:{target.z}");
                    //}
                    return -1;
                }
                if (path.Count < 2 && yaogan)
                {
                    unit.SendStop(MoveStopType.Interrupted);
                    return -1;
                }
                if (path.Count < 2 && !yaogan)
                {
                    list.Clear();
                    list.Add(unit.Position + (target - unit.Position) * 0.5f);
                    list.Add(target);
                    path = list;
                }
                if (path.Count >= 1000)
                {
                    unit.SendStop(MoveStopType.Interrupted);
                    return -1;
                }

                // 广播寻路路径
                M2C_PathfindingRequest m2CPathfindingResult = new M2C_PathfindingRequest();
                m2CPathfindingResult.Id = unit.Id;
                for (int i = 0; i < list.Count; ++i)
                {
                    Vector3 vector3 = list[i];
                    m2CPathfindingResult.Xs.Add(vector3.x);
                    m2CPathfindingResult.Ys.Add(vector3.y);
                    m2CPathfindingResult.Zs.Add(vector3.z);
                }
                m2CPathfindingResult.SpeedRate = speedrate;
                m2CPathfindingResult.MoveFlags = moveFlags;
                m2CPathfindingResult.FaceTargetId = faceTargetId;
                m2CPathfindingResult.SceneId = mapComponent.SceneId;
                if (path.Count < 2)
                {
                    LogHelper.LogWarning("path.Count < 2");
                }

                if (mapComponent.MapTypeEnum == MapTypeEnum.MainCityScene)
                {
                    MessageHelper.BroadcastMainCity(unit, m2CPathfindingResult);
                }
                else
                {
                    MessageHelper.Broadcast(unit, m2CPathfindingResult);
                }
                
                float speed = unit.GetSpeedNow();
                MoveComponent moveComponent = unit.GetComponent<MoveComponent>();
                bool ret = await moveComponent.MoveToAsync(path, speed * (speedrate * 0.01f), 0, cancellationToken);
                if (ret) // 如果返回false，说明被其它移动取消了，这时候不需要通知客户端stop
                {
                    TryFaceTargetOnArrive(unit, moveFlags, faceTargetId);
                    unit.SendStop();
                    return 0;
                }
                return -1;
            }
        }

        private static void TryFaceTargetOnArrive(Unit unit, int moveFlags, long faceTargetId)
        {
            if ((moveFlags & PathMoveFlags.FaceTargetOnArrive) == 0 || faceTargetId <= 0)
            {
                return;
            }

            Unit faceTarget = unit.GetParent<UnitComponent>()?.Get(faceTargetId);
            if (faceTarget == null || faceTarget.IsDisposed)
            {
                return;
            }

            FaceUnitToward(unit, faceTarget.Position);
        }

        private static void FaceUnitToward(Unit unit, Vector3 worldPoint)
        {
            Vector3 dir = worldPoint - unit.Position;
            dir.y = 0f;
            if (dir.sqrMagnitude <= 1e-6f)
            {
                return;
            }

            // 技能明确要求的到达朝向，不受玩家主动转向限制影响。
            unit.Rotation = Quaternion.LookRotation(dir.normalized, Vector3.up);
        }


        public static async ETTask FindPathResultToAsync(this Unit unit, List<Vector3> positonsss)
        {
            float speed = unit.GetSpeedNow();
            bool ret = await unit.GetComponent<MoveComponent>().MoveToAsync(positonsss, speed);
            if (ret) // 如果返回false，说明被其它移动取消了，这时候不需要通知客户端stop
            {
                //Console.WriteLine($"PathResultToAsync  unit.SendStop(0):  {TimeHelper.ServerNow()}");
                //unit.SendStop(0);
            }
            await ETTask.CompletedTask;
        }

        // 可以多次调用，多次调用的话会取消上一次的协程
        public static async ETTask<int> BulletMoveToAsync(this Unit unit, Vector3 target)
        {
            float speed = unit.GetComponent<NumericComponent>().GetAsFloat(NumericType.Numeric_Error);
            if (speed < 0.01)
            {
                unit.SendStop(MoveStopType.Interrupted);
                return -1;
            }

            using var list = ListComponent<Vector3>.Create();
            list.Clear();
            list.Add(unit.Position);
            list.Add(unit.Position + (target - unit.Position) * 0.5f);
            list.Add(target);

            MapComponent mapComponent = unit.Domain.GetComponent<MapComponent>();
            // 广播寻路路径
            Vector3 lastvector = new Vector3(-100f, -100f, -100f);
            M2C_PathfindingRequest m2CPathfindingResult = new M2C_PathfindingRequest();
            m2CPathfindingResult.Id = unit.Id;
            for (int i = 0; i < list.Count; ++i)
            {
                Vector3 vector3 = list[i];
                m2CPathfindingResult.Xs.Add(vector3.x);
                m2CPathfindingResult.Ys.Add(vector3.y);
                m2CPathfindingResult.Zs.Add(vector3.z);
            }
            m2CPathfindingResult.SpeedRate = 100;
            m2CPathfindingResult.SceneId = mapComponent.SceneId;
            MessageHelper.Broadcast(unit, m2CPathfindingResult);
            MoveComponent moveComponent = unit.GetComponent<MoveComponent>();
            bool ret = await moveComponent.MoveToAsync(list, speed, 0, null);
            if (ret) // 如果返回false，说明被其它移动取消了，这时候不需要通知客户端stop
            {
                unit.SendStop();
                return 0;
            }
            return -1;
        }

        public static void StopResult(this Unit unit, Vector3 position, int error)
        {
            unit.GetComponent<MoveComponent>().Stop();
            unit.Position = position;
            M2C_StopResult m2CStop = new  M2C_StopResult();
            m2CStop.Error = error;
            m2CStop.Id = unit.Id;
            m2CStop.X = position.x;
            m2CStop.Y = position.y;
            m2CStop.Z = position.z;

            m2CStop.A = unit.Rotation.x;
            m2CStop.B = unit.Rotation.y;
            m2CStop.C = unit.Rotation.z;
            m2CStop.W = unit.Rotation.w;
            MessageHelper.Broadcast(unit, m2CStop);
        }

        public static void Stop(this Unit unit, MoveStopType stopType = MoveStopType.Normal)
        {
            unit.GetComponent<MoveComponent>().Stop();
            unit.SendStop(stopType);
        }

        /// <summary>技能起手停步；技能身份单独传递，客户端按该技能处理移动等待。</summary>
        public static void StopForSkill(this Unit unit, int skillId)
        {
            unit.GetComponent<MoveComponent>().Stop();
            unit.SendStop(new M2C_Stop
            {
                StopType = (int)MoveStopType.Skill,
                SkillId = skillId,
            });
        }

        /// <summary>技能位移成功且最终朝向设置完成后调用；瞬移和路径位移共用此入口，本机镜头按结束转向配置对齐。</summary>
        public static void FinishSkillDisplacement(this Unit unit, bool faceTarget, long displacementEndTime = 0)
        {
            unit.SendStop(new M2C_Stop
            {
                StopType = (int)MoveStopType.SkillDisplacement,
                FaceTargetOnArrive = faceTarget,
                DisplacementEndTime = displacementEndTime,
            });
        }

        public static void SendStop(this Unit unit, MoveStopType stopType = MoveStopType.Normal)
        {
            unit.SendStop(new M2C_Stop { StopType = (int)stopType });
        }

        /// <summary>统一填充最终位置和旋转；调用入口只负责各自的停步语义。</summary>
        private static void SendStop(this Unit unit, M2C_Stop message)
        {
            message.Id = unit.Id;
            message.X = unit.Position.x;
            message.Y = unit.Position.y;
            message.Z = unit.Position.z;
            message.A = unit.Rotation.x;
            message.B = unit.Rotation.y;
            message.C = unit.Rotation.z;
            message.W = unit.Rotation.w;
            MessageHelper.Broadcast(unit, message);
        }
    }
}
