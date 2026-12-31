using System;
using UnityEngine;

namespace ET
{
    // 保留原角色，只有 Location 确认切换成功后才销毁。
    public sealed class UnitTransferSource : IDisposable
    {
        private readonly Unit unit;
        private readonly UnitComponent owner;
        private readonly MapComponent map;
        private readonly int viewDistance;
        private UnitComponent holding;

        public long UnitId { get; }
        public long InstanceId { get; }
        public long SceneInstanceId { get; }

        public UnitTransferSource(Unit unit)
        {
            this.unit = unit;
            this.owner = unit.GetParent<UnitComponent>();
            this.map = unit.DomainScene().GetComponent<MapComponent>();
            // 登录时的 GateMap 没有地图和 AOI。
            this.viewDistance = unit.GetComponent<AOIEntity>()?.ViewDistance ?? 0;
            this.UnitId = unit.Id;
            this.InstanceId = unit.InstanceId;
            this.SceneInstanceId = unit.DomainScene().InstanceId;
            if (this.map != null)
            {
                // 摘除AOI和转移归属前终止两种移动，避免旧场景定时器继续改坐标或发送位移确认。
                unit.GetComponent<MoveComponent>().StopImmediately();
            }
            TimerComponent.Instance.Remove(ref unit.GetComponent<DBSaveComponent>().Timer);
            unit.GetComponent<SkillPassiveComponent>().Stop();
            unit.GetComponent<PlayerBattleComponent>()?.Pause();
        }

        public void Detach()
        {
            this.holding = this.owner.AddChild<UnitComponent>();
            this.unit.RemoveComponent<AOIEntity>();
            this.owner.AoI.Remove(this.UnitId);
            this.owner.Units.Remove(this.unit);
            this.holding.AddChild(this.unit);
        }

        /// <summary>目标提交失败时恢复原角色；客户端尚未收到切图通知，无需重建场景。</summary>
        public async ETTask Restore()
        {
            if (this.unit.InstanceId != this.InstanceId)
            {
                this.holding?.Dispose();
                this.holding = null;
                return;
            }

            if (this.holding != null)
            {
                // 超时回滚时，等待同场景的临时目标角色完成失败清理。
                while (this.unit.Parent == this.holding && this.owner.Get(this.UnitId) != null)
                {
                    await TimerComponent.Instance.WaitFrameAsync();
                    if (this.unit.InstanceId != this.InstanceId)
                    {
                        this.holding.Dispose();
                        this.holding = null;
                        return;
                    }
                }
                if (this.unit.Parent == this.holding)
                {
                    this.owner.AddChild(this.unit);
                    this.owner.Add(this.unit);
                }
                this.holding.Dispose();
                this.holding = null;
            }

            if (this.unit.GetComponent<MailBoxComponent>() == null)
            {
                this.unit.AddComponent<MailBoxComponent>();
            }

            if (this.map == null)
            {
                return;
            }

            this.unit.GetComponent<DBSaveComponent>().Activeted();
            this.unit.GetComponent<SkillPassiveComponent>().Activeted();
            this.unit.GetComponent<PlayerBattleComponent>().Restore();
            BuffManagerComponent buffs = this.unit.GetComponent<BuffManagerComponent>();
            if (buffs != null)
            {
                // 失败回滚继续原 Buff 的计时，不使用已按目标地图筛选的快照。
                this.unit.GetComponent<RoleInfoComponentServer>().Buffs.Clear();
                if (buffs.m_Buffs.Count > 0)
                {
                    buffs.AddTimer();
                }
            }

            if (this.viewDistance > 0 && this.unit.GetComponent<AOIEntity>() == null)
            {
                this.unit.AddComponent<AOIEntity, int, Vector3>(this.viewDistance, this.unit.Position);
            }
            TransferHelper.AfterTransfer(this.unit);
        }

        public void Dispose()
        {
            if (this.holding != null)
            {
                this.holding.Dispose();
                this.holding = null;
                return;
            }

            if (this.unit.InstanceId == this.InstanceId)
            {
                this.owner.Remove(this.UnitId);
            }
        }
    }
}
