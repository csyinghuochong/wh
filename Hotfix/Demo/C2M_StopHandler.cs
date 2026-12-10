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

            // 松开摇杆的停步包不能取消服务端技能位移，也不能伪造技能位移完成。
            if (unit.IsSkillDisplacing())
            {
                return;
            }

			unit.Stop(stopType);
			await ETTask.CompletedTask;
		}
	}
}