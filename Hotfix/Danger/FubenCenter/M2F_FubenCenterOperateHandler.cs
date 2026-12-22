using System;

namespace ET
{

    [ActorMessageHandler]
    public class M2F_FubenCenterOperateHandler : AMActorRpcHandler<Scene, M2F_FubenCenterOperateRequest, F2M_FubenCenterOpenResponse>
    {
        protected override async ETTask Run(Scene scene, M2F_FubenCenterOperateRequest request, F2M_FubenCenterOpenResponse response, Action reply)
        {
            FubenCenterComponent fubenCenterComponent= scene.GetComponent<FubenCenterComponent>();
            if (request.OperateType == 1)
            {
                fubenCenterComponent.FubenInstanceList.Add(request.FubenInstanceId);
            }
            else
            { 
                fubenCenterComponent.FubenInstanceList.Remove(request.FubenInstanceId);
                if (request.SceneType == MapTypeEnum.Battle)
                {
                    BattleInfo battle = fubenCenterComponent.BattleInfos.Find(info => info.FubenInstanceId == request.FubenInstanceId);
                    if (battle != null)
                    {
                        battle.IsOver = true;
                    }
                }
            }

            //Log.Debug($"FubenCenterOperate {scene.DomainZone()} {request.OperateType} {request.SceneType} {fubenCenterComponent.FubenInstanceList.Count}");
            response.ServerInfo = fubenCenterComponent.ServerInfo;
            reply();
            await ETTask.CompletedTask;
        }
    }
}
