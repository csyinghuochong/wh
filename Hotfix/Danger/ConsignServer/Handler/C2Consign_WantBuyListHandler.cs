using System;
using System.Collections.Generic;

namespace ET
{
    [ActorMessageHandler]
    public class C2Consign_WantBuyListHandler : AMActorRpcHandler<Scene, C2Consign_WantBuyListRequest, Consign2C_WantBuyListResponse>
    {
        protected override async ETTask Run(Scene scene, C2Consign_WantBuyListRequest request, Consign2C_WantBuyListResponse response, Action reply)
        {
            ConsignSceneComponent consignScene = scene.GetComponent<ConsignSceneComponent>();
            // 查询前完成到期移除和退款；本人的列表仅检查含本人求购的分桶。
            if (request.UserId > 0)
            {
                foreach (DBConsignWantBuy db in new List<DBConsignWantBuy>(consignScene.WantBuyByItemKey.Values))
                {
                    if (db.WantBuyInfos.Exists(info => info.UserId == request.UserId))
                    {
                        await consignScene.CheckWantBuyOverTime(db);
                    }
                }
            }
            else
            {
                DBConsignWantBuy db = consignScene.GetWantBuyDB(request.ItemType, request.ItemId);
                if (db != null)
                {
                    await consignScene.CheckWantBuyOverTime(db);
                }
            }

            response.WantBuyInfo = request.UserId > 0
                    ? consignScene.GetWantBuyList(request.UserId)
                    : consignScene.GetWantBuyList(request.ItemType, request.ItemId);
            reply();
            await ETTask.CompletedTask;
        }
    }
}
