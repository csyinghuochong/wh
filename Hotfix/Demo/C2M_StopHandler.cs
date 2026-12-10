using System.Collections.Generic;
using UnityEngine;

namespace ET
{
	[ActorMessageHandler]
	public class C2M_StopHandler : AMActorLocationHandler<Unit, C2M_Stop>
	{
		protected override async ETTask Run(Unit unit, C2M_Stop message)
		{
            // 松开摇杆的停步包不能取消服务端技能位移。
            if (unit.IsSkillDisplacing())
            {
                return;
            }

			unit.Stop(message.StopType);
			await ETTask.CompletedTask;
		}
	}
}