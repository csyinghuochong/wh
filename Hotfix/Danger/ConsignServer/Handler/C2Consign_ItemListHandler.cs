using System;

namespace ET
{

    //查询指定道具当前所有上架记录。
    [ActorMessageHandler]
    public class C2Consign_ItemListHandler : AMActorRpcHandler<Scene, C2Consign_ItemListRequest, Consign2C_ItemListResponse>
    {
        protected override async ETTask Run(Scene scene, C2Consign_ItemListRequest request, Consign2C_ItemListResponse response, Action reply)
        {
            ConsignSceneComponent consignScene = scene.GetComponent<ConsignSceneComponent>();
            response.ConsignList = consignScene.GetShangJiaItemsByItem(request.ItemType, request.ItemId);
            reply();
            await ETTask.CompletedTask;
        }
    }
}
