using System.Collections.Generic;
using UnityEngine;

namespace ET
{
	[ActorMessageHandler]
	public class C2M_StopHandler : AMActorLocationHandler<Unit, C2M_Stop>
	{
		protected override async ETTask Run(Unit unit, C2M_Stop message)
		{
            MoveStopType stopType = (MoveStopType)message.StopType;
            if (stopType != MoveStopType.Normal && stopType != MoveStopType.Interrupted && stopType != MoveStopType.SyncPosition)
            {
                return;
            }

            // 保留BUFF的控制判定；松开摇杆只停止普通移动，不取消独立位移分量。
            if (unit.GetComponent<StateComponent>().StateTypeGet(StateTypeEnum.SkillDisplacement))
            {
                return;
            }

			unit.Stop(stopType);
			await ETTask.CompletedTask;
		}
	}
}