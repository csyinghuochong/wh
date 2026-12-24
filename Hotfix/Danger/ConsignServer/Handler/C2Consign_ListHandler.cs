using System;
using System.Collections.Generic;

namespace ET
{
    [ActorMessageHandler]
    public class C2Consign_ListHandler: AMActorRpcHandler<Scene, C2Consign_ListRequest, Consign2C_ListResponse>
    {
        protected override async ETTask Run(Scene scene, C2Consign_ListRequest request, Consign2C_ListResponse response, Action reply)
        {
            if (request.UserId <= 0)
            {
                response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
                reply();
                return;
            }

            ConsignSceneComponent paiMaiComponent = scene.GetComponent<ConsignSceneComponent>();
            if (request.ListType == ConsignHelper.ListTypeTarget)
            {
                List<ConsignItemInfo> targetList = paiMaiComponent.GetTargetShangJiaItems(request.UserId);
                paiMaiComponent.FillListPage(targetList, request.Page, response);
                reply();
                return;
            }

            int belongId = request.BelongId2;
            if (belongId <= 0)
            {
                response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                reply();
                return;
            }

            DBConsignInfo dBPaiMainInfo = paiMaiComponent.GetPaiMaiDBByBelongId(belongId);
            if (dBPaiMainInfo == null)
            {
                paiMaiComponent.FillListPage(new List<ConsignItemInfo>(), request.Page, response);
                reply();
                return;
            }

            List<ConsignItemInfo> publicList = paiMaiComponent.GetPublicShangJiaItems(dBPaiMainInfo.PaiMaiItemInfos, request.UserId);
            paiMaiComponent.FillListPage(publicList, request.Page, response);
            reply();
            await ETTask.CompletedTask;
        }
    }
}
