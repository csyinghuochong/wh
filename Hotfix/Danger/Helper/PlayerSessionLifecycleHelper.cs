using System;

namespace ET
{
    /// <summary>
    /// 会话生命周期：进游戏编排 / 登录 / 重登 / 离线 / 断线。
    /// DBSave 仍负责 UpdateCacheDB / Remove。
    /// </summary>
    public static class PlayerSessionLifecycleHelper
    {
        /// <summary>
        /// 进游戏总入口：跨天、各系统 OnLogin 扇出。
        /// </summary>
        public static void OnLogin(this Unit unit, string remoteip)
        {
            long currentTime = TimeHelper.ServerNow();
            RoleInfoComponentServer roleInfoComponentServer = unit.GetComponent<RoleInfoComponentServer>();
            roleInfoComponentServer.OnLogin(remoteip);

            RoleInfo roleInfo = roleInfoComponentServer.RoleInfo;
            PlayerDailyResetHelper.LoginCheckCrossDay(unit, currentTime);

            unit.GetComponent<BagComponentServer>().OnLogin(roleInfo.RobotId, roleInfo.Occ, roleInfo.OccTwo);
            unit.GetComponent<TaskComponentServer>().OnLogin();
            unit.GetComponent<DBSaveComponent>().OnLogin();
            unit.GetComponent<RechargeComponentServer>().OnLogin();
            unit.GetComponent<PetComponentServer>().OnLogin();
            unit.GetComponent<MountComponentServer>().OnLogin();
            unit.GetComponent<ActivityComponentServer>().OnLogin(roleInfo.Lv);
            unit.GetComponent<TitleComponentServer>().OnCheckTitle(false);
            unit.GetComponent<HomeComponentServer>().OnLogin();
            unit.GetComponent<SkillSetComponentServer>().OnLogin(roleInfo.Occ);
            // RoleDailyData 全量由客户端 LoginHelper 请求，此处只做迁移准备
            unit.GetComponent<RoleDailyDataComponentServer>().OnLogin();
            unit.GetComponent<RoleContextComponent>().OnLogin();
            unit.ResetLoginNumeric();
            roleInfoComponentServer.LastLoginTime = currentTime;
        }

        public static void CheckNumeric(this Unit unit)
        {
            NumericComponent numericComponent = unit.GetComponent<NumericComponent>();
            RoleInfoComponentServer roleInfoComponentServer = unit.GetComponent<RoleInfoComponentServer>();
            int assigned = RoleAddPointHelper.SumCurrentFreePoints(numericComponent);
            int totalPoint = RoleAddPointHelper.GetTotalPointAtLevel(roleInfoComponentServer.RoleInfo.Lv);
            if (!unit.IsRobot() && assigned > totalPoint)
            {
                Log.Warning($"属性点异常: {unit.DomainZone()} {unit.Id} assigned={assigned} total={totalPoint}");
            }
        }

        public static void ResetLoginNumeric(this Unit unit)
        {
            NumericComponent numericComponent = unit.GetComponent<NumericComponent>();
            numericComponent.Set((int)NumericType.Now_Dead, 0, false);

            DBHelper.SavePlayerComponent(unit.Id, numericComponent).Coroutine();
            numericComponent.Set((int)NumericType.HP_Current_8, numericComponent.GetAsLong((int)NumericType.HP_Max_10), false);
        }

        public static void OnReturn(this Unit unit)
        {
            NumericComponent numericComponent = unit.GetComponent<NumericComponent>();
            numericComponent.SetValueNoSync(NumericType.Now_Dead, 0);
            numericComponent.SetValueNoSync(NumericType.BossBelongID, 0);

            if (numericComponent.GetAsLong(NumericType.Now_Dead) <= 0)
            {
                long maxHp = numericComponent.GetAsLong(NumericType.HP_Max_10);
                numericComponent.SetValueNoSync(NumericType.HP_Current_8, maxHp);
            }
        }

        public static void OnResetPoint(this Unit unit)
        {
            RoleInfoComponentServer roleInfoComponentServer = unit.GetComponent<RoleInfoComponentServer>();
            if (!RoleAddPointHelper.CanResetPoint(roleInfoComponentServer.RoleInfo.Lv))
            {
                return;
            }

            RoleAddPointHelper.RecalculateAllPoints(unit);
            Function_Fight.UnitUpdateProperty_Base(unit, true, true, RoleAttributeChangeSource.Recalculate);
        }

        public static void OnLogin(DBSaveComponent self)
        {
            Unit unit = self.GetParent<Unit>();
            RoleInfoComponentServer roleInfo = unit.GetComponent<RoleInfoComponentServer>();
            AntiCheatAuditHelper.LogSession(unit, roleInfo, "登录");
            if (!unit.IsRobot())
            {
                self.LogTest();
            }

            NumericComponent numericComponent = unit.GetComponent<NumericComponent>();
            UnitGateComponent unitGateComponent = unit.GetComponent<UnitGateComponent>();
            unitGateComponent.PlayerState = PlayerState.Game;
        }

        public static void OnRelogin(DBSaveComponent self, long gateSessionId)
        {
            Unit unit = self.GetParent<Unit>();
            RoleInfoComponentServer roleInfo = unit.GetComponent<RoleInfoComponentServer>();
            AntiCheatAuditHelper.LogSession(unit, roleInfo, "二次登陆");
            UnitGateComponent unitGateComponent = unit.GetComponent<UnitGateComponent>();
            if (gateSessionId != 0)
            {
                unitGateComponent.GateSessionActorId = gateSessionId;
            }
            unitGateComponent.PlayerState = PlayerState.Game;
        }

        public static void OnOffLine(DBSaveComponent self)
        {
            Unit unit = self.GetParent<Unit>();
            RoleInfoComponentServer roleInfoComponentServer = unit.GetComponent<RoleInfoComponentServer>();
            NumericComponent numericComponent = unit.GetComponent<NumericComponent>();

            // 连接关闭时先记录所在地图的位置，再发起离线存档；不等待离线超时移除。
            MapComponent map = unit.DomainScene().GetComponent<MapComponent>();
            unit.RecordPostion(map.MapTypeEnum, map.SceneId);

            DataCollationComponent dataCollationComponent = unit.GetComponent<DataCollationComponent>();
            string oaid = dataCollationComponent.OAID;
            string lastgametime = TimeHelper.DateTimeNow().ToString();
            roleInfoComponentServer.OnOffLine();
            BuffManagerComponent buffs = unit.GetComponent<BuffManagerComponent>();
            if (buffs != null)
            {
                buffs.OnLogout();
                buffs.SaveBuffs(false);
            }
            dataCollationComponent.OnOffLine(lastgametime);
            unit.GetComponent<TaskComponentServer>()?.ClearUnionWorkOnlineTasks(false);
            UnitGateComponent unitGateComponent = unit.GetComponent<UnitGateComponent>();
            unitGateComponent.PlayerState = PlayerState.None;

            AntiCheatAuditHelper.LogSession(unit, roleInfoComponentServer, "离线");
            if (!unit.IsRobot())
            {
                self.UpdateCacheDB();
                DBHelper.UpdateLastGameTime(oaid,
                    lastgametime,
                    roleInfoComponentServer.RoleInfo.AccInfoID,
                    roleInfoComponentServer.RemoteAddress,
                    roleInfoComponentServer.RoleInfo.Lv,
                    self.OnLineTime).Coroutine();
            }
        }

        public static async ETTask<int> OnDisconnect(DBSaveComponent self)
        {
            Unit unit = self.GetParent<Unit>();
            RoleInfoComponentServer roleInfo = unit.GetComponent<RoleInfoComponentServer>();
            Scene scene = unit.DomainScene();
            int sceneTypeEnum = scene.GetComponent<MapComponent>().MapTypeEnum;
            // 返回登录、快速重登和离线超时移除共用最终存档；副本下线清除主城恢复位置。
            unit.RecordPostion(sceneTypeEnum, scene.GetComponent<MapComponent>().SceneId);

            TransferHelper.BeforeTransfer(unit, 2);
            if (!unit.IsRobot())
            {
                self.LogTest();
                try
                {
                    await self.UpdateCacheDBAsync();
                    // 最终存档成功后等待缓存清理完成，再允许旧角色退出和后续重登。
                    await DBHelper.DeleteUnitCache(UnitZoneHelper.GetHomeZone(unit), unit.Id);
                }
                catch
                {
                    // 存档或缓存清理失败时恢复邮箱和 Buff 计时，保留角色供退出流程重试。
                    if (!unit.IsDisposed)
                    {
                        unit.AddComponent<MailBoxComponent>();
                        BuffManagerComponent buffs = unit.GetComponent<BuffManagerComponent>();
                        if (buffs.m_Buffs.Count > 0)
                        {
                            buffs.AddTimer();
                        }
                    }
                    throw;
                }
                AntiCheatAuditHelper.LogSession(unit, roleInfo, "移除");
            }

            // 存档与缓存清理完成后再摘位置和销毁，失败时保留玩家实体以便重试。
            await unit.RemoveLocation();
            long unitId = unit.Id;
            unit.GetParent<UnitComponent>().Remove(unitId);
            await Game.EventSystem.PublishAsync(new EventType.PlayerDisconnect() { DomainScene = scene, UnitId = unitId });
            return ErrorCode.ERR_Success;
        }
    }
}
