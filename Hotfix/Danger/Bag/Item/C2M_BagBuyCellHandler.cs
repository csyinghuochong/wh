using System;
using System.Collections.Generic;

namespace ET
{
    [ActorMessageHandler]
    public class C2M_BagBuyCellHandler : AMActorLocationRpcHandler<Unit, C2M_BagBuyCellRequest, M2C_BagBuyCellResponse>
    {
        protected override async ETTask Run(Unit unit, C2M_BagBuyCellRequest request, M2C_BagBuyCellResponse response, Action reply)
        {
            int loc = (int)ItemLocType.ItemLocBag;
            if (request.OperateType != loc)
            {
                response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_Invalid_Data);
                reply();
                return;
            }

            // 先校验扩容上限，再按已扩容格数取本次费用；扣费成功后才增加一格。
            BagComponentServer bagComponentServer = unit.GetComponent<BagComponentServer>();
            int addedCells = BagCellNumHelper.Get(bagComponentServer.AddedCellNum, loc);
            response.Error = BagCellNumHelper.GetBuyCellCost(addedCells, out RewardItem cost);
            if (response.Error != ErrorCode.ERR_Success)
            {
                reply();
                return;
            }

            List<RewardItem> costs = new List<RewardItem> { cost };
            if (!bagComponentServer.OnCostItemData(costs, ItemLocType.ItemLocBag, ItemGetWay.CostItem))
            {
                response.Error = LDWord_PromptCategory.Instance.GetWordId(WordPromptKey.Prompt_Common_NoItem);
                reply();
                return;
            }

            BagCellNumHelper.Add(bagComponentServer.AddedCellNum, loc);
            response.AddedCellNum = BagCellNumHelper.ToProto(bagComponentServer.AddedCellNum);
            reply();
            await ETTask.CompletedTask;
        }
    }
}
