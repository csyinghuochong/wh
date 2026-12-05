using UnityEngine;

namespace ET
{

	[ActorMessageHandler]
    public class C2M_SingingUpdateHandler : AMActorLocationHandler<Unit, C2M_SingingUpdate>
    {
		protected override async ETTask Run(Unit unit, C2M_SingingUpdate message)
		{
			if (message.StateOperateType == 1 && message.StateType == SingingUpdateKind.Singing)
			{
                // 起手消息沿用“技能ID_朝向角度（度）”，校验后同步服务器朝向并转发给所有客户端。
                string[] stateParts = message.StateValue?.Split('_');
                if (stateParts == null || stateParts.Length != 2
                    || !int.TryParse(stateParts[0], out int skillId) || !LDSkill_BattleCategory.Instance.Contain(skillId)
                    || !int.TryParse(stateParts[1], out int targetAngle) || targetAngle < -360 || targetAngle > 360)
                {
                    return;
                }

                LDSkill_Battle ldSkill = LDSkill_BattleCategory.Instance.Get(skillId);
                if (!LDSkillHelper.IsSingCast(ldSkill) || unit.GetComponent<StateComponent>().SingingSkillId != 0
                    || unit.GetComponent<SkillManagerComponent>().IsCanUseSkill(skillId) != ErrorCode.ERR_Success)
                {
                    return;
                }

                // 客户端入施法范围后已本地停步；服务端先取消旧追击路径，再广播吟唱，避免稍后普通停步回包补位。
                unit.Stop(skillId);
                unit.Rotation = Quaternion.Euler(0, targetAngle, 0);
                // 收到抬手开始计时；正常出手沿用此结束时间，打断在移除分支立即清除。
                LDSkillHelper.BeginSingingRigidity(unit, ldSkill);
            }
            else if (message.StateOperateType == 2 && message.StateType == SingingUpdateKind.Singing)
            {
                if (unit.GetComponent<StateComponent>().SingingSkillId == 0)
                {
                    return;
                }

                LDSkillHelper.EndSingingRigidity(unit, true);
            }

            MessageHelper.Broadcast(unit, new M2C_SingingUpdate()
			{
				UnitId = unit.Id,
				StateType = message.StateType,
				StateOperateType = message.StateOperateType,
				StateTime = message.StateTime,
				StateValue = message.StateValue,
			});
			
			await ETTask.CompletedTask;
		}
	}
}
