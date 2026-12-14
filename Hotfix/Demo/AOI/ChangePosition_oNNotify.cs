using UnityEngine;

namespace ET
{
    [Event]
    public class ChangePosition_oNNotify: AEventClass<EventType.ChangePosition>
    {
        protected override void Run(object changePosition)
        {
            EventType.ChangePosition args = changePosition as EventType.ChangePosition;
            Unit unit = args.Unit;
            if (unit.IsDisposed)
            {
                return;
            }

            AOIEntity aoiEntity = unit.GetComponent<AOIEntity>();
            // AOI 注册完成前不推进格子；事件中销毁的单位也不再更新。
            if (aoiEntity == null || aoiEntity.Cell == null)
            {
                return;
            }

            int newCellX = (int) (unit.Position.x * 1000) / AOIManagerComponent.CellSize;
            int newCellY = (int) (unit.Position.z * 1000) / AOIManagerComponent.CellSize;
            // 以 AOI 实际格子为准，补回漏掉的跨格；正常同格移动仍直接返回。
            if (aoiEntity.Cell.Id == AOIHelper.CreateCellId(newCellX, newCellY))
            {
                return;
            }

            unit.Domain.GetComponent<AOIManagerComponent>().Move(aoiEntity, newCellX, newCellY);
        }
    }
}
