using UnityEngine;

namespace ET
{

	[ActorMessageHandler]
    public class C2M_SingingUpdateHandler : AMActorLocationHandler<Unit, C2M_SingingUpdate>
    {
		protected override async ETTask Run(Unit unit, C2M_SingingUpdate message)
		{
            string stateValue = message.StateValue;
			if (message.StateOperateType == 1 && message.StateType == SingingUpdateKind.Singing)
			{
                // 吟唱由客户端推进；这里只校验消息参数、同步朝向和起手硬直，再转发给其它客户端。
                string[] stateParts = message.StateValue?.Split('_');
                if (stateParts == null || stateParts.Length != 2
                    || !int.TryParse(stateParts[0], out int skillId) || !LDSkill_BattleCategory.Instance.Contain(skillId)
                    || !int.TryParse(stateParts[1], out int targetAngle) || targetAngle < -360 || targetAngle > 360)
                {
                    return;
                }

                int castSkillId = LDSkillHelper.GetBuffReplacedSkillId(unit, skillId);
                LDSkill_Battle ldSkill = LDSkill_BattleCategory.Instance.Get(castSkillId);

                // 抬手开始就下马，先同步坐骑状态，再广播吟唱；不等读条完成后的施法请求。
                unit.GetComponent<MountComponentServer>().Dismount();
                // 客户端入施法范围后已本地停步；服务端先取消旧追击路径，再广播吟唱，避免稍后普通停步回包补位。
                unit.StopForSkill(castSkillId);
                unit.Rotation = Quaternion.Euler(0, targetAngle, 0);
                // 收到抬手开始计时；正常出手沿用此结束时间，打断在移除分支立即清除。
                LDSkillHelper.BeginSingingRigidity(unit, ldSkill);
                // 请求保留原技能，广播实际技能，使其它客户端的读条、起手动作与特效一致。
                stateValue = $"{castSkillId}_{targetAngle}";
            }
            else if (message.StateOperateType == 2 && message.StateType == SingingUpdateKind.Singing)
            {
                LDSkillHelper.EndSingingRigidity(unit, true);
            }

            MessageHelper.Broadcast(unit, new M2C_SingingUpdate()
			{
				UnitId = unit.Id,
				StateType = message.StateType,
				StateOperateType = message.StateOperateType,
				StateTime = message.StateTime,
				StateValue = stateValue,
			});
			
			await ETTask.CompletedTask;
		}
	}
}
