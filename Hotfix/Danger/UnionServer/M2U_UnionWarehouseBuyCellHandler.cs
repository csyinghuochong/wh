using System;

namespace ET
{
    [ActorMessageHandler]
    public class M2U_UnionWarehouseBuyCellHandler : AMActorRpcHandler<Scene, M2U_UnionWarehouseBuyCellRequest, U2M_UnionWarehouseBuyCellResponse>
    {
        protected override async ETTask Run(Scene scene, M2U_UnionWarehouseBuyCellRequest request, U2M_UnionWarehouseBuyCellResponse response, Action reply)
        {
            // 与仓库存取共用公会操作锁；预检不改数据，提交时重验会长和费用对应的格数。
            using (await CoroutineLockComponent.Instance.Wait(CoroutineLockType.UnionOperate, request.UnionId))
            {
                DBUnionInfo data = await scene.GetComponent<UnionSceneComponent>().GetDBUnionInfo(request.UnionId);
                if (data == null || data.UnionInfo.LeaderId != request.UnitId
                        || UnionHelper.GetUnionPlayerInfo(data.UnionInfo.UnionPlayerList, request.UnitId) == null)
                {
                    response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Operation_Fail);
                    reply();
                    return;
                }

                UnionInfo info = data.UnionInfo;
                response.AddedCellNum = info.WarehouseAddedCellNum;
                response.Error = BagCellNumHelper.GetBuyCellCost(info.WarehouseAddedCellNum, out RewardItem cost);
                if (response.Error != ErrorCode.ERR_Success)
                {
                    reply();
                    return;
                }

                response.Cost = cost;
                if (request.Preview)
                {
                    reply();
                    return;
                }

                if (request.AddedCellNum != info.WarehouseAddedCellNum)
                {
                    response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
                    reply();
                    return;
                }

                info.WarehouseAddedCellNum++;
                await DBHelper.SaveComponent(scene.DomainZone(), request.UnionId, data);
                response.AddedCellNum = info.WarehouseAddedCellNum;
                reply();
            }
        }
    }
}
