using UnityEngine;

namespace ET
{
	[ActorMessageHandler]
	public class C2M_PathfindingRequestHandler : AMActorLocationHandler<Unit, C2M_PathfindingRequest>
	{
		protected override async ETTask Run(Unit unit, C2M_PathfindingRequest message)
		{
            // 技能位移期间忽略主动寻路；不能回发停步打断正在执行的位移路径。
            if (unit.IsSkillDisplacing())
            {
                return;
            }
            SkillManagerComponent skillManagerComponent = unit.GetComponent<SkillManagerComponent>();
            if (skillManagerComponent.HaveSkillType(SkillHelp.Skill_Other_ChongJi_1))
            {
                return;
            }

            MapComponent mapComponent = unit.DomainScene().GetComponent<MapComponent>();
            if (message.SceneId != mapComponent.SceneId)
            {
                return;
            }

            //else
            //{
            //    unit.GetComponent<BuffManagerComponent>()?.AddBuffRecord(0, 0);
            //}

            if (unit.GetComponent<StateComponent>().CanMove() != ErrorCode.ERR_Success)
            {
                unit.SendStop(0);
                return;
            }

            unit.GetComponent<MoveComponent>().SyncPosition();
            unit.GetComponent<SkillPassiveComponent>().OnPlayerMove();
            unit.GetComponent<BuffManagerComponent>()?.AddBuffRecord(0, 0);
            if (mapComponent.MapTypeEnum == MapTypeEnum.Happy
             || mapComponent.MapTypeEnum == MapTypeEnum.PetTianTi
             || mapComponent.MapTypeEnum == MapTypeEnum.PetDungeon)
            {
                return;
            }
   
            if (message.Distance > 0f)
            {
                Quaternion rotation = Quaternion.Euler(0, message.Direction, 0);
				Vector3 target = unit.Position + rotation * Vector3.forward * message.Distance;
                unit.GetComponent<DBSaveComponent>().NoFindPath = 0;
                skillManagerComponent.InterruptSing(0, true);
                unit.FindPathMoveToAsync(target, null, message.YaoGan, message.SpeedRate).Coroutine();
            }
			else
            {
                Vector3 target = new Vector3(message.X, message.Y, message.Z);
                unit.GetComponent<DBSaveComponent>().NoFindPath = 0;
                skillManagerComponent.InterruptSing(0, true);

                unit.FindPathMoveToAsync(target, null, message.YaoGan, message.SpeedRate).Coroutine();
            }

            await ETTask.CompletedTask;
        }
	}
}