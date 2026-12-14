using System;
using System.Collections.Generic;
using UnityEngine;

namespace ET
{
    [ActorMessageHandler]
    public class C2M_StopResultHandler : AMActorLocationHandler<Unit, C2M_StopResult>
    {
        protected override async ETTask Run(Unit unit, C2M_StopResult message)
        {
            // 位移前发出的坐标确认不能把角色拉回旧位置或提前结束位移。
            if (unit.GetComponent<StateComponent>().StateTypeGet(StateTypeEnum.SkillDisplacement))
            {
                return;
            }
            if (unit.GetComponent<MoveComponent>().IsDisplacing)
            {
                // 不用客户端停步坐标覆盖仍在推进的位移；只清普通路径并回传服务器当前位置。
                unit.GetComponent<MoveComponent>().UpdateDisplacement();
                unit.Stop();
                return;
            }

            Vector3 curpos = new Vector3(message.X, message.Y, message.Z);
            float dis = Vector3.Distance(curpos, unit.Position);
            //Console.WriteLine($"dis： {dis}   x1_x2:{unit.Position.x} {message.X}  z1_z2:{unit.Position.z}  {message.Z}");
            if (dis > 1f)
            {
                //unit.GetComponent<MoveComponent>().MoveToAsync
                unit.Position = curpos;     
            }
            unit.StopResult(curpos, 0);
            await ETTask.CompletedTask;
        }
    }
}