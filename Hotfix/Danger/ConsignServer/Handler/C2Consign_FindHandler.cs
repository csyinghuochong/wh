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
            if (request.UserId <= 0)
            {
                response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
                reply();
                return;
            }
            ConsignSceneComponent paiMaiComponent = scene.GetComponent<ConsignSceneComponent>();
            ConsignItemInfo paiMaiItemInfo = paiMaiComponent.FindShangJiaItem(request.BelongId, request.ConsignItemInfoId, out List<ConsignItemInfo> belongList);
            if (paiMaiItemInfo == null || belongList == null || ConsignHelper.IsConsignExpired(paiMaiItemInfo))
            {
                response.Page = 0;
                reply();
                return;
            }

            // 与该玩家的公开购买列表共用过滤结果，排除本人商品后再计算所在页。
            List<ConsignItemInfo> visible = paiMaiComponent.GetPublicShangJiaItems(belongList, request.UserId);
            int index = visible.IndexOf(paiMaiItemInfo);
            response.Page = index < 0 ? 0 : index / ConsignHelper.ListPageSize + 1;
            reply();
            await ETTask.CompletedTask;
        }
    }
}
