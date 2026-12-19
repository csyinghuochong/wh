using System;
using System.Collections.Generic;

namespace ET
{
    /// <summary>
    /// 查找装备所在拍卖行那一页
    /// </summary>
    [ActorMessageHandler]
    public class C2Consign_FindHandler: AMActorRpcHandler<Scene, C2Consign_FindRequest, Consign2C_FindResponse>
    {
        protected override async ETTask Run(Scene scene, C2Consign_FindRequest request, Consign2C_FindResponse response, Action reply)
        {
            ConsignSceneComponent paiMaiComponent = scene.GetComponent<ConsignSceneComponent>();
            ConsignItemInfo paiMaiItemInfo = paiMaiComponent.FindShangJiaItem(request.BelongId, request.ConsignItemInfoId, out List<ConsignItemInfo> belongList);
            if (paiMaiItemInfo == null || belongList == null || ConsignHelper.IsConsignExpired(paiMaiItemInfo))
            {
                response.Page = 0;
                reply();
                return;
            }

            // 与公开货架使用相同的可见范围和分页大小，跳过已过期但仍待退回的商品。
            List<ConsignItemInfo> visible = paiMaiComponent.GetPublicShangJiaItems(belongList);
            int index = visible.IndexOf(paiMaiItemInfo);
            response.Page = index < 0 ? 0 : index / ConsignHelper.ListPageSize + 1;
            reply();
            await ETTask.CompletedTask;
        }
    }
}
